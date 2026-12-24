using UserManagementAPI.Middleware;
using UserManagementAPI.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<IUserService, InMemoryUserService>();

var app = builder.Build();
app.UseExceptionHandler();
app.UseMiddleware<RequestLoggingMiddleware>();
app.MapGet("/", () => Results.Ok(new { message = "User Management API", endpoint = "/api/users" }));
app.MapControllers();
app.Run();
