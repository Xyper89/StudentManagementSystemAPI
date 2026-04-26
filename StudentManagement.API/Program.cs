using Microsoft.AspNetCore.Mvc;
using StudentManagement.API.Filters;
using StudentManagement.API.Middleware;
using StudentManagement.API.Models;
using StudentManagement.Core.Interfaces;
using StudentManagement.Core.Repositories;
using StudentManagement.Core.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Information);

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ApiValidationFilter>();
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new Exception("DefaultConnection is missing in appsettings.json");
}

builder.Services.AddScoped<IStudentRepository>(_ =>
    new StudentRepository(connectionString));

builder.Services.AddScoped<IStudentService, StudentService>();

var app = builder.Build();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = 400;

        var exception = context.Features
            .Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()
            ?.Error;

        if (exception is System.Text.Json.JsonException ||
            exception is FormatException)
        {
            await context.Response.WriteAsJsonAsync(new ApiErrorResponse
            {
                Success = false,
                Message = "Validation failed",
                Errors = new List<string>
                {
                    "Invalid input type (e.g. age must be a number, course must be text)"
                }
            });

            return;
        }

        context.Response.StatusCode = 500;

        await context.Response.WriteAsJsonAsync(new ApiErrorResponse
        {
            Success = false,
            Message = "Server error",
            Errors = new List<string>
            {
                "Unexpected error occurred"
            }
        });
    });
});

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();