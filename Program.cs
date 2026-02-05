using Microsoft.EntityFrameworkCore;
using WebApi.Models;
using WebApi.Services;

// builder is an instance of WebApplicationBuilder class
var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

//openapi/v1.json
// Registers the open api services
builder.Services.AddOpenApi();
//  Registers Controller services
builder.Services.AddControllers();
// Registers database services
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});
// Services
builder.Services.AddScoped<ICustomerService, CustomerService>();


Console.WriteLine($"Environment: {builder.Environment.EnvironmentName}");
Console.WriteLine($"Connection String: {connectionString}");

// Accessing LogLevel configuration
var defaultLogLevel = builder.Configuration["Logging:LogLevel:Default"];
var aspNetLogLevel = builder.Configuration["Logging:LogLevel:Microsoft.AspNetCore"];
Console.WriteLine($"Default Log Level: {defaultLogLevel}");
Console.WriteLine($"ASP.NET Core Log Level: {aspNetLogLevel}");



// BUILDS the app with all configured services
var app = builder.Build(); 

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    Console.WriteLine("In Development Environment");
    app.MapOpenApi();
}
app.UseHttpsRedirection();

app.MapControllers();

app.Run();
