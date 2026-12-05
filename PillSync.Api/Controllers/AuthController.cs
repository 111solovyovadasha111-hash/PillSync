using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using PillSync.Api.Data;
using PillSync.Api.Models;
using PillSync.Api.Models.Dtos;
using PillSync.Api.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace PillSync.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IConfiguration _configuration;
    private readonly AppDbContext _context;
    private readonly IEmailSender _emailSender;
    private readonly IPasswordHasher<RegistrationCode> _codeHasher;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        UserManager<AppUser> userManager,
        IConfiguration configuration,
        AppDbContext context,
        IEmailSender emailSender,
        IPasswordHasher<RegistrationCode> codeHasher,
        ILogger<AuthController> logger)
    {
        _userManager = userManager;
        _configuration = configuration;
        _context = context;
        _emailSender = emailSender;
        _codeHasher = codeHasher;
        _logger = logger;
    }

    [HttpPost("send-registration-code")]
    public async Task<IActionResult> SendRegistrationCode(
        [FromBody] SendRegistrationCodeDto dto)
    {
        var email = dto.Email.Trim();
        var normalizedEmail = email.ToUpperInvariant();

        // Не раскрываем, зарегистрирован ли такой адрес.
        if (await _userManager.FindByEmailAsync(email) is not null)
        {
            return Ok(new
            {
                Message = "Если адрес можно использовать для регистрации, код отправлен."
            });
        }

        var now = DateTime.UtcNow;

        var challenge = await _context.RegistrationCodeChallenges
            .SingleOrDefaultAsync(x => x.NormalizedEmail == normalizedEmail);

        if (challenge is not null &&
            now - challenge.LastSentAtUtc < TimeSpan.FromSeconds(60))
        {
            return StatusCode(429, "Подождите минуту перед повторной отправкой кода.");
        }

        var code = RandomNumberGenerator
            .GetInt32(0, 100_000)
            .ToString("D5");

        if (challenge is null)
        {
            challenge = new RegistrationCode
            {
                NormalizedEmail = normalizedEmail
            };

            _context.RegistrationCodeChallenges.Add(challenge);
        }

        challenge.CodeHash = _codeHasher.HashPassword(challenge, code);
        challenge.CreatedAtUtc = now;
        challenge.LastSentAtUtc = now;
        challenge.ExpiresAtUtc = now.AddMinutes(10);
        challenge.FailedAttempts = 0;
        challenge.IsUsed = false;

        await _context.SaveChangesAsync();

        try
        {
            await _emailSender.SendRegistrationCodeAsync(email, code);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось отправить код регистрации по email.");

            _context.RegistrationCodeChallenges.Remove(challenge);
            await _context.SaveChangesAsync();

            return StatusCode(503, "Не удалось отправить письмо. Попробуйте позже.");
        }

        return Ok(new
        {
            Message = "Если адрес можно использовать для регистрации, код отправлен."
        });
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var email = dto.Email.Trim();
        var normalizedEmail = email.ToUpperInvariant();

        var challenge = await _context.RegistrationCodeChallenges
            .SingleOrDefaultAsync(x => x.NormalizedEmail == normalizedEmail);

        if (challenge is null ||
            challenge.IsUsed ||
            challenge.ExpiresAtUtc <= DateTime.UtcNow)
        {
            return BadRequest("Код не найден или истёк. Запросите новый.");
        }

        if (challenge.FailedAttempts >= 5)
        {
            return BadRequest("Превышено число попыток. Запросите новый код.");
        }

        var verification = _codeHasher.VerifyHashedPassword(
            challenge,
            challenge.CodeHash,
            dto.Code);

        if (verification == PasswordVerificationResult.Failed)
        {
            challenge.FailedAttempts++;

            if (challenge.FailedAttempts >= 5)
            {
                challenge.IsUsed = true;
            }

            await _context.SaveChangesAsync();
            return BadRequest("Неверный код.");
        }

        if (await _userManager.FindByEmailAsync(email) is not null)
        {
            return Conflict("Для этой почты уже есть аккаунт.");
        }

        var user = new AppUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }

        _context.RegistrationCodeChallenges.Remove(challenge);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            Message = "Пользователь успешно зарегистрирован. Теперь войдите."
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);

        if (user == null)
        {
            return Unauthorized("Неверный email или пароль.");
        }

        var isPasswordValid =
            await _userManager.CheckPasswordAsync(user, dto.Password);

        if (!isPasswordValid)
        {
            return Unauthorized("Неверный email или пароль.");
        }

        var token = GenerateJwtToken(user);
        return Ok(new { Token = token });
    }

    private string GenerateJwtToken(AppUser user)
    {
        // Берем настройки из appsettings.json (те самые, что мы добавляли вчера)
        var jwtKey = _configuration["Jwt:Key"] ?? throw new Exception("JWT Key не найден");
        var jwtIssuer = _configuration["Jwt:Issuer"] ?? "PillSync";
        var jwtAudience = _configuration["Jwt:Audience"] ?? "PillSync";

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // В токен кладем ID пользователя (ClaimTypes.NameIdentifier)
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id), // Вот тут ID, который мы будем брать из JWT!
            new Claim(ClaimTypes.Email, user.Email!)
        };

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7), // Токен живет 7 дней
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}