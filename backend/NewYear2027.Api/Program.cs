using System.Threading.RateLimiting;
using Azure.Communication.Email;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using NewYear2027.Api.Data;
using NewYear2027.Api.Endpoints;
using NewYear2027.Api.Middleware;
using NewYear2027.Api.Services;

var builder = WebApplication.CreateBuilder(args);
var dotenvPath = Path.Combine(builder.Environment.ContentRootPath, ".env");
if (File.Exists(dotenvPath))
{
    DotNetEnv.Env.Load(dotenvPath);
    builder.Configuration.AddEnvironmentVariables();
}

var connectionString = builder.Configuration.GetConnectionString("NewYear2027")
    ?? throw new InvalidOperationException("Connection string 'NewYear2027' is not configured.");
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

builder.Services.AddOpenApi();
builder.Services.AddValidation();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(
    connectionString,
    sqlServer => sqlServer.EnableRetryOnFailure()));
builder.Services.AddSingleton(serviceProvider =>
{
    var emailConnectionString = builder.Configuration["AzureCommunicationServices:ConnectionString"]
        ?? throw new InvalidOperationException(
            "Azure Communication Services email connection string is not configured.");
    return new EmailClient(emailConnectionString);
});
builder.Services.AddScoped<IRsvpEmailSender, AzureCommunicationEmailSender>();
builder.Services.AddScoped<IRsvpService, RsvpService>();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.ContentType = "application/problem+json";
        await context.HttpContext.Response.WriteAsJsonAsync(new
        {
            type = "https://tools.ietf.org/html/rfc6585#section-4",
            title = "Too many requests",
            status = StatusCodes.Status429TooManyRequests,
            detail = "Please wait before submitting another RSVP.",
        }, cancellationToken);
    };
    options.AddPolicy("rsvp", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true,
            }));
});

if (allowedOrigins.Length > 0)
{
    builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
        policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));
}

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseRateLimiter();

if (allowedOrigins.Length > 0)
{
    app.UseCors();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/api/health", () => TypedResults.Ok(new { status = "ok" }))
    .WithName("GetApiHealth")
    .WithSummary("Check API availability");
app.MapRsvpEndpoints();

app.Run();

public partial class Program;
