using Microsoft.OpenApi;
using StudentManagement.Application.Interfaces;
using StudentManagement.Application.Services;
using StudentManagement.Infrastructure.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Student Management API",
        Version = "v1",
        Description = "REST API for managing student records."
    });
});

builder.Services.AddProblemDetails();
builder.Services.AddSingleton<IStudentRepository>(_ => new JsonStudentRepository(Path.Combine(builder.Environment.ContentRootPath, "App_Data", "students.json")));
builder.Services.AddScoped<IStudentService, StudentService>();
var app = builder.Build();
app.UseExceptionHandler();
// Swagger UI is enabled in Development. The OpenAPI JSON endpoint is /swagger/v1/swagger.json.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Student Management API v1");

        // Open Swagger UI at the application root URL
        options.RoutePrefix = string.Empty;
    });
}

app.MapControllers();
app.Run();

public partial class Program;
