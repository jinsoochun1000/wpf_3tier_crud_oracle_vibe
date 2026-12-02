using BoardApp.Api.Data;
using BoardApp.Api.Data.Repositories;
using BoardApp.Api.Services;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// 0. 민감정보(DB 연결 문자열, 시딩 비밀번호)는 Git 제외 대상인 appsettings.Local.json 또는 환경변수로 주입
//    우선순위: appsettings.json < appsettings.{Env}.json < appsettings.Local.json < 환경변수 < 명령줄 인수
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);
builder.Configuration.AddEnvironmentVariables();
builder.Configuration.AddCommandLine(args);

// 1. Serilog Setup
builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}"));

// 2. Database Context (Oracle EF Core)
var connectionString = builder.Configuration.GetConnectionString("OracleConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Connection string 'OracleConnection' is not configured. " +
        "Set it in src/BoardApp.Api/appsettings.Local.json or the ConnectionStrings__OracleConnection environment variable.");
}

builder.Services.AddDbContext<BoardDbContext>(options =>
{
    options.UseOracle(connectionString);
});

// 3. Register Repositories & Services
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IPostRepository, PostRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPostService, PostService>();

// 4. FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// 5. Problem Details
builder.Services.AddProblemDetails();

// 6. Controllers & JSON serialization
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
        options.JsonSerializerOptions.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
    });

// 7. OpenAPI / Scalar
builder.Services.AddOpenApi();

var app = builder.Build();

// 8. Auto-initialize Database / Seed default user (Seed:Username / Seed:Password)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        var dbContext = services.GetRequiredService<BoardDbContext>();
        await DbInitializer.InitializeAsync(dbContext, app.Configuration, logger);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Failed to initialize DB on startup");
    }
}

// 9. Pipeline Configuration
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("Board API Reference")
               .WithTheme(ScalarTheme.Mars);
    });
}

app.UseExceptionHandler();
app.UseSerilogRequestLogging();

app.UseRouting();
app.MapControllers();

app.Run();
