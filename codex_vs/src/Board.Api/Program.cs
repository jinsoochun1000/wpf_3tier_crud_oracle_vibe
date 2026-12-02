using System.Threading.RateLimiting;
using Board.Api;
using Board.Contracts;
using Board.Core;
using Board.Data;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: false).AddEnvironmentVariables();
builder.Host.UseSerilog((context, log) => log.ReadFrom.Configuration(context.Configuration).WriteTo.Console());
var connection = builder.Configuration.GetConnectionString("Oracle")
    ?? throw new InvalidOperationException("Oracle 연결 설정이 없습니다. scripts/Configure-Development.ps1을 실행하세요.");
builder.Services.AddDbContext<BoardDbContext>(o => o.UseOracle(connection,
    oracle => oracle.UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion21)));
builder.Services.AddScoped<IBoardRepository, BoardRepository>();
builder.Services.AddSingleton<PasswordService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<PostService>();
builder.Services.AddSingleton<IValidator<CreatePostRequest>, CreatePostValidator>();
builder.Services.AddAuthentication(BearerTokenDefaults.AuthenticationScheme).AddBearerToken(o =>
    o.BearerTokenExpiration = TimeSpan.FromHours(1));
builder.Services.AddAuthorization();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddRateLimiter(o =>
{
    o.AddPolicy("login", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
    o.OnRejected = async (context, ct) =>
    {
        context.HttpContext.Response.StatusCode = 429;
        await Results.Problem(statusCode: 429, title: "로그인 시도가 너무 많습니다. 잠시 후 다시 시도하세요.")
            .ExecuteAsync(context.HttpContext);
    };
});
var app = builder.Build();
if (args.Contains("--seed-user"))
{
    await using var scope = app.Services.CreateAsyncScope();
    await SeedUser.RunAsync(scope.ServiceProvider, app.Configuration);
    return;
}
app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseSerilogRequestLogging();
app.UseStatusCodePages(async context =>
{
    var response = context.HttpContext.Response;
    await Results.Problem(statusCode: response.StatusCode, title: response.StatusCode switch
    {
        401 => "로그인이 필요하거나 세션이 만료되었습니다.",
        403 => "이 작업을 수행할 권한이 없습니다.",
        404 => "요청한 리소스를 찾을 수 없습니다.",
        _ => "요청을 처리할 수 없습니다."
    }).ExecuteAsync(context.HttpContext);
});
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.MapControllers();
app.Run();
