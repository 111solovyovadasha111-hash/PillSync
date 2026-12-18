using Microsoft.EntityFrameworkCore;
using PillSync.Api.Extensions;
using PillSync.Api.Filters;
using PillSync.Api.Services;
using PillSync.Data;

var builder = WebApplication.CreateBuilder(args);

// Настройка базы данных
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(
    builder.Configuration.GetConnectionString("DefaultConnection")));

// Настройка контроллеров и глобальных фильтров
builder.Services
    .AddControllers(options => options.Filters.Add<AiUnavailableExceptionFilter>())
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(
        new System.Text.Json.Serialization.JsonStringEnumConverter()));

// Регистрация всех сервисов (Swagger, Identity, JWT, AI, бизнес-логика)
builder.Services.AddAllAppServices(builder.Configuration);

// Настройка CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

builder.Services.AddHealthChecks();

//builder.Services.Configure<SmtpOptions>(
//    builder.Configuration.GetSection("Smtp"));

//builder.Services.AddTransient<IEmailSender, SmtpEmailSender>();

var app = builder.Build();

// Настройка конвейера
app.UseAppPipeline();

app.Run();