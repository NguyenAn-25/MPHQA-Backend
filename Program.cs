using System.Net;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Microsoft.AspNetCore.HttpOverrides;
using DotNetSkeleton.Shared.Configurations;
using DotNetSkeleton.Shared.Extensions;
using DotNetSkeleton.Shared.Api;
using DotNetSkeleton.Modules.AuthModule.Extensions;
using DotNetSkeleton.Modules.JobModule.Extensions;
using DotNetSkeleton.Modules.SkillModule.Extensions;
using DotNetSkeleton.Modules.ProfileModule.Extensions;
using DotNetSkeleton.Modules.NotificationModule.Extensions;
using DotNetSkeleton.Modules.ExampleModule.Extensions;
using DotNetSkeleton.Modules.WalletModule.Extensions;
using DotNetSkeleton.Modules.ReportModule.Extensions;
using DotNetSkeleton.Modules.MessagingModule.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownProxies.Add(IPAddress.Loopback);
    options.KnownProxies.Add(IPAddress.IPv6Loopback);
});

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddAuthModule(builder.Configuration);
builder.Services.AddJobModule();
builder.Services.AddSkillModule();
builder.Services.AddProfileModule();
builder.Services.AddNotificationModule();
builder.Services.AddWalletModule();
builder.Services.AddReportModule();
builder.Services.AddMessagingModule();
builder.Services.AddSignalR();
builder.Services
    .AddSharedApi()
    .AddSwaggerDocs()
    .AddDatabase(builder.Configuration);
builder.Services.AddFrontendCors(builder.Configuration);

builder.Services.AddSeeders();

builder.Services.AddExampleModule();

var app = builder.Build();

app.UseForwardedHeaders();
app.UseExceptionHandler();

//config swagger
app.UseSwaggerDocs();

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("Frontend");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// SignalR cho phần chat realtime
app.MapHub<DotNetSkeleton.Modules.MessagingModule.Hubs.ConnectionHub>("/hubs/connection");

// Apply pending migrations and run registered seeders in every environment.
// Fixture seeders enforce their own environment and configuration checks.
await app.SeedDatabaseAsync();

app.MapGet("/", (HttpContext context) =>
{
    return Results.Ok(ApiResponse<string>.Succeed("Chào, tôi là dotnet", traceId: context.TraceIdentifier));
});

app.MapGet("/test-db", async (HttpContext context, IConfiguration config) =>
{
    var connectionString = config.GetConnectionString("Default");
    await using var conn = new NpgsqlConnection(connectionString);
    await conn.OpenAsync(context.RequestAborted);
    return Results.Ok(ApiResponse<string>.Succeed("Kết nối Postgres thành công!", traceId: context.TraceIdentifier));
});

app.Run();


// var summaries = new[]
// {
//     "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
// };

// app.MapGet("/weatherforecast", () =>
// {
//     var forecast = Enumerable.Range(1, 5).Select(index =>
//         new WeatherForecast
//         (
//             DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
//             Random.Shared.Next(-20, 55),
//             summaries[Random.Shared.Next(summaries.Length)]
//         ))
//         .ToArray();
//     return forecast;
// })
// .WithName("GetWeatherForecast")
// .WithOpenApi();

// record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
// {
//     public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
// }
