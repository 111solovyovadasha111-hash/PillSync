using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using PillSync.Api.Ai;
using PillSync.Api.Data;
using PillSync.Api.Data.Cache;
using PillSync.Api.Models;
using PillSync.Api.Services;
using System.Net.Http.Headers;
using System.Text;
using PillSync.Api.Data.Cache;


var builder = WebApplication.CreateBuilder(args);

// 1. Контроллеры
builder.Services.AddControllers();

// 2. Identity
builder.Services.AddIdentityCore<AppUser>(options =>
    {
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 6;

        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"));

    // Вот эта строчка отключает блокирующую ошибку EF Core 9:
    options.ConfigureWarnings(w =>
        w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
});

// 3. Swagger
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Вставь сюда свой JWT токен (без слова Bearer)."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new List<string>()
        }
    });
});

// 4. Health
builder.Services.AddHealthChecks();

// 5. JWT
var jwtKey = builder.Configuration["Jwt:Key"];

if (string.IsNullOrWhiteSpace(jwtKey))
{
    if (!builder.Environment.IsDevelopment())
    {
        throw new InvalidOperationException("Критическая ошибка: Jwt:Key не задан в конфигурации! Приложение не может безопасно работать.");
    }

    jwtKey = "DEV_ONLY_SECRET_KEY_CHANGE_ME_1234567890_ABCDEF";
}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "PillSync",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "PillSync",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

// 6. CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

// 7. Дашин код (AI)
builder.Services.Configure<YandexAiOptions>(
    builder.Configuration.GetSection(YandexAiOptions.SectionName));

var ai = builder.Configuration.GetSection(YandexAiOptions.SectionName).Get<YandexAiOptions>() ?? new();

if (ai.UseSearch && (string.IsNullOrWhiteSpace(ai.ApiKey) || string.IsNullOrWhiteSpace(ai.FolderId)))
    throw new InvalidOperationException(
        "YandexAi:ApiKey и YandexAi:FolderId обязательны при UseSearch=true");

builder.Services.AddMemoryCache();
builder.Services.AddScoped<IPairInteractionCache, PairInteractionCache>();
builder.Services.AddScoped<IMealRuleCache, MealRuleCache>();
builder.Services.AddScoped<IProductInteractionCache, ProductInteractionCacheRepository>();
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(
        new System.Text.Json.Serialization.JsonStringEnumConverter()));

// YandexGPT: используется только для извлечения правила приёма относительно еды
builder.Services.AddHttpClient<YandexFoundationModelsClient>((sp, http) =>
{
    var o = sp.GetRequiredService<IOptions<YandexAiOptions>>().Value;
    http.BaseAddress = new Uri(o.BaseUrl);
    http.Timeout = TimeSpan.FromSeconds(o.TimeoutSeconds);
    http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Api-Key", o.ApiKey);
    http.DefaultRequestHeaders.Add("x-folder-id", o.FolderId);
});
builder.Services.AddScoped<ILlmCompletion>(sp => sp.GetRequiredService<YandexFoundationModelsClient>());
builder.Services.AddScoped<IProductCheckService, ProductCheckService>();
// Search API для проверки пар препаратов
builder.Services.AddHttpClient<IGroundedSearchClient, YandexGenSearchClient>((sp, http) =>
{
    var o = sp.GetRequiredService<IOptions<YandexAiOptions>>().Value;
    http.BaseAddress = new Uri("https://searchapi.api.cloud.yandex.net/");
    http.Timeout = TimeSpan.FromSeconds(30);
    http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Api-Key", o.ApiKey);
});

builder.Services.AddScoped<IMealRelationResolver, SearchMealRelationResolver>();

builder.Services.AddScoped<MockYandexAiClient>();
builder.Services.AddScoped<IYandexAiClient>(sp =>
{
    if (ai.UseSearch) 
    {
        return new GroundedInteractionClient(
            sp.GetRequiredService<IGroundedSearchClient>(),
            sp.GetRequiredService<ILogger<GroundedInteractionClient>>());
    }
    return sp.GetRequiredService<MockYandexAiClient>();
});

builder.Services.AddScoped<IMedicationService, MedicationService>();
builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<ScheduleService>();
builder.Services.AddScoped<IProfileService, ProfileService>();

builder.Services.AddScoped<
    IPasswordHasher<RegistrationCode>,
    PasswordHasher<RegistrationCode>>();

builder.Services.Configure<SmtpOptions>(
    builder.Configuration.GetSection("Smtp"));

builder.Services.AddTransient<IEmailSender, SmtpEmailSender>();

var app = builder.Build();

app.UseMiddleware<PillSync.Api.Middleware.ErrorHandlerMiddleware>();

// Конвейер
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();