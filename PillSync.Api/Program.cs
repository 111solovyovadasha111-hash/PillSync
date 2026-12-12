using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using PillSync.Ai;
using PillSync.Models;
using PillSync.Api.Services;
using System.Net.Http.Headers;
using System.Text;
using PillSync.Ai.Products;
using PillSync.Data;
using PillSync.Data.Repositories;
using PillSync.Data.Repositories.Cache;
using PillSync.Api.Filters;


var builder = WebApplication.CreateBuilder(args);

// 1. Контроллеры
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(
        new System.Text.Json.Serialization.JsonStringEnumConverter()));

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

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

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
builder.Services.AddScoped<IOwnedMedicationLoader, OwnedMedicationLoader>();
builder.Services.AddScoped<IMedicationIntakeService, MedicationIntakeService>();

builder.Services.AddControllers(options =>
{
    options.Filters.Add<AiUnavailableExceptionFilter>();
});
builder.Services.AddOptions<YandexAiOptions>()
    .BindConfiguration(YandexAiOptions.SectionName)
    .Validate(o => !o.UseSearch
                   || (!string.IsNullOrWhiteSpace(o.ApiKey) && !string.IsNullOrWhiteSpace(o.FolderId)),
        "YandexAi:ApiKey и YandexAi:FolderId обязательны при UseSearch=true")
    .ValidateOnStart();

// ---------- YandexGPT: только правило приёма относительно еды и вердикт по продукту ----------
builder.Services.AddHttpClient<ILlmCompletion, YandexFoundationModelsClient>((sp, http) =>
{
    var o = sp.GetRequiredService<IOptions<YandexAiOptions>>().Value;
    http.BaseAddress = new Uri(o.BaseUrl);
    http.Timeout = TimeSpan.FromSeconds(o.TimeoutSeconds);
    http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Api-Key", o.ApiKey);
    http.DefaultRequestHeaders.Add("x-folder-id", o.FolderId);
});

// ---------- Search API: один транспорт для пар, еды и продуктов ----------
builder.Services.AddHttpClient<ISearchApiClient, SearchApiClient>((sp, http) =>
{
    var o = sp.GetRequiredService<IOptions<YandexAiOptions>>().Value;
    http.BaseAddress = new Uri(o.SearchBaseUrl);
    http.Timeout = TimeSpan.FromSeconds(o.TimeoutSeconds);
    http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Api-Key", o.ApiKey);
});

// ---------- Правила ----------
builder.Services.AddScoped<IPairInteractionChecker, PairInteractionChecker>();
builder.Services.AddScoped<IMealRelationResolver, SearchMealRelationResolver>();
builder.Services.AddScoped<IProductCheckService, ProductCheckService>();

// ---------- Выбор реализации IYandexAiClient ----------
builder.Services.AddScoped<GroundedInteractionClient>();
builder.Services.AddScoped<MockYandexAiClient>();
builder.Services.AddScoped<IYandexAiClient>(sp =>
    sp.GetRequiredService<IOptions<YandexAiOptions>>().Value.UseSearch
        ? sp.GetRequiredService<GroundedInteractionClient>()
        : sp.GetRequiredService<MockYandexAiClient>());

builder.Services.AddScoped<IMedicationService, MedicationService>();
builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<IScheduleService, ScheduleService>();
builder.Services.AddScoped<IProfileService, ProfileService>();

builder.Services.AddScoped<
    IPasswordHasher<RegistrationCode>,
    PasswordHasher<RegistrationCode>>();

//-------------Регистрация репоз---------------- Амалия
builder.Services.AddScoped<IMedicationRepository, MedicationRepository>();
builder.Services.AddScoped<IAnalysisRepository, AnalysisRepository>();
builder.Services.AddScoped<ILabMeasurementRepository, LabMeasurementRepository>();
builder.Services.AddScoped<IDoseEventRepository, DoseEventRepository>();
builder.Services.AddScoped<IRegistrationCodeRepository, RegistrationCodeRepository>();
builder.Services.AddScoped<IMealRuleCache, MealRuleCacheRepository>();
builder.Services.AddScoped<IPairInteractionCache, PairInteractionCacheRepository>();
builder.Services.AddScoped<IProductInteractionCache, ProductInteractionCacheRepository>();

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