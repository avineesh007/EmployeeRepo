using StudentManagement.Application.Interfaces;
using StudentManagement.Application.Services;
using StudentManagement.Infrastructure.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<IStudentRepository>(_ => new JsonStudentRepository(Path.Combine(builder.Environment.ContentRootPath, "App_Data", "students.json")));
builder.Services.AddScoped<IStudentService, StudentService>();
var app = builder.Build();
app.UseExceptionHandler();
app.MapControllers();
app.Run();

public partial class Program;
