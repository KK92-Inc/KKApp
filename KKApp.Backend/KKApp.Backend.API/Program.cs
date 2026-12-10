// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using Serilog;
using KKApp.Backend.API.Extensions;

// ============================================================================

var builder = WebApplication.CreateBuilder(args);

builder.AddCache();
builder.AddDatabase();
builder.AddCoreServices();
builder.AddLogging();
builder.AddMessageBus();
builder.AddOpenAPI();
builder.AddApiRateLimiting();
builder.AddScheduler();
builder.AddScopes();
builder.AddIdentityIntegration();
builder.Services.AddAuthorization();

var app = builder.Build();
app.MapOpenApi();
app.UseStatusCodePages();
app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.UseSerilogRequestLogging();
app.UseResponseCompression();

app.MapControllers().RequireAuthorization();
app.Run();

// var builder = WebApplication.CreateBuilder(args);
// builder.Services.AddOpenApi();
// builder.Services.AddHealthChecks();

// var app = builder.Build();
// app.MapHealthChecks("/health");

// // Configure the HTTP request pipeline.
// if (app.Environment.IsDevelopment())
// {
//     app.MapOpenApi();
// }

// builder.Services.AddSingleton(TimeProvider.System);
// // builder.Services.AddSingleton<SoftDeleteInterceptor>();
// // builder.Services.AddSingleton<SavingChangesInterceptor>();

// app.UseHttpsRedirection();
// app.Run();

// var summaries = new[]
// {
//     "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
// };

// app.MapGet("/weatherforecast", () =>
// {
//     var forecast =  Enumerable.Range(1, 5).Select(index =>
//         new WeatherForecast
//         (
//             DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
//             Random.Shared.Next(-20, 55),
//             summaries[Random.Shared.Next(summaries.Length)]
//         ))
//         .ToArray();
//     return forecast;
// })
// .WithName("GetWeatherForecast");


// record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
// {
//     public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
// }
