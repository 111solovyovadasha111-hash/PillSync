using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PillSync.Data;
using PillSync.Models;
using PillSync.DTO;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using PillSync.Api.Services;

namespace PillSync.Api.Handlers;

/// <summary>
/// Обработчик операций аутентификации и регистрации.
/// </summary>
public class AuthHandler
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IConfiguration _configuration;
    private readonly AppDbContext _context;
    private readonly IEmailSender _emailSender;
    private readonly IPasswordHasher<RegistrationCode> _codeHasher;
    private readonly ILogger<AuthHandler> _logger;

    public AuthHandler(
        UserManager<AppUser> userManager,
        IConfiguration configuration,
        AppDbContext context,
        IEmailSender emailSender,
        IPasswordHasher<RegistrationCode> codeHasher,
        ILogger<AuthHandler> logger)
    {
        _userManager = userManager;
        _configuration = configuration;
        _context = context;
        _emailSender = emailSender;
        _codeHasher = codeHasher;
        _logger = logger;
    }

    /// <summary>
    /// Отправка кода регистрации на email.
    /// </summary>
    public async Task<(bool Success, string? Message)> SendRegistrationCodeAsync(SendRegistrationCodeDto dto)
    {
        var email = dto.Email.Trim();
        var normalizedEmail = email.ToUpperInvariant();

        if (await _userManager.FindByEmailAsync(email) is not null)
        {
            return (true, "Если адрес можно использовать для регистрации, код отправлен.");
        }

        var now = DateTime.UtcNow;

        var challenge = await _context.RegistrationCodeChallenges
            .SingleOrDefaultAsync(x => x.NormalizedEmail == normalizedEmail);

        if (challenge is not null && now - challenge.LastSentAtUtc < TimeSpan.FromSeconds(60))
        {
            return (false, "Подождите минуту перед повторной отправкой кода.");
        }

        var code = RandomNumberGenerator.GetInt32(0, 100_000).ToString("D5");

        if (challenge is null)
        {
            challenge = new RegistrationCode { NormalizedEmail = normalizedEmail };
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
            return (false, "Не удалось отправить письмо. Попробуйте позже.");
        }

        return (true, "Если адрес можно использовать для регистрации, код отправлен.");
    }

    /// <summary>
    /// Регистрация нового пользователя.
    /// </summary>
    public async Task<(bool Success, string? Error)> RegisterAsync(RegisterDto dto)
    {
        var email = dto.Email.Trim();
        var normalizedEmail = email.ToUpperInvariant();

        var challenge = await _context.RegistrationCodeChallenges
            .SingleOrDefaultAsync(x => x.NormalizedEmail == normalizedEmail);

        if (challenge is null || challenge.IsUsed || challenge.ExpiresAtUtc <= DateTime.UtcNow)
            return (false, "Код не найден или истёк. Запросите новый.");

        if (challenge.FailedAttempts >= 5)
            return (false, "Превышено число попыток. Запросите новый код.");

        var verification = _codeHasher.VerifyHashedPassword(challenge, challenge.CodeHash, dto.Code);
        if (verification == PasswordVerificationResult.Failed)
        {
            challenge.FailedAttempts++;
            if (challenge.FailedAttempts >= 5) challenge.IsUsed = true;
            await _context.SaveChangesAsync();
            return (false, "Неверный код.");
        }

        if (await _userManager.FindByEmailAsync(email) is not null)
            return (false, "Для этой почты уже есть аккаунт.");

        var user = new AppUser { UserName = email, Email = email, EmailConfirmed = true };
        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
            return (false, string.Join(", ", result.Errors.Select(e => e.Description)));

        _context.RegistrationCodeChallenges.Remove(challenge);
        await _context.SaveChangesAsync();

        return (true, null);
    }

    /// <summary>
    /// Вход в систему и выдача JWT-токена.
    /// </summary>
    public async Task<(string? Token, string? Error)> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null) return (null, "Неверный email или пароль.");

        var isPasswordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
        if (!isPasswordValid) return (null, "Неверный email или пароль.");

        var token = GenerateJwtToken(user);
        return (token, null);
    }

    private string GenerateJwtToken(AppUser user)
    {
        var jwtKey = _configuration["Jwt:Key"] ?? throw new Exception("JWT Key не найден");
        var jwtIssuer = _configuration["Jwt:Issuer"] ?? "PillSync";
        var jwtAudience = _configuration["Jwt:Audience"] ?? "PillSync";

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Email, user.Email!)
        };

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddDays(365),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}