using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using dotnet_api.Models;
using Microsoft.Extensions.DependencyInjection; // Needed for AddSwaggerGen

var builder = WebApplication.CreateBuilder(args);

// Add services for Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "Simple Users API",
        Version = "v1",
        Description = "A tiny in-memory users API for learning and testing"
    });
});

var app = builder.Build();

// Enable middleware to serve generated Swagger as JSON and the Swagger UI
app.UseSwagger();
// Serve static files from wwwroot so we can provide a custom CSS for Swagger UI
app.UseStaticFiles();

app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Simple Users API v1");
    c.RoutePrefix = "swagger"; // serve UI at /swagger
    // Inject external stylesheet served from wwwroot/swagger-ui/custom.css
    c.InjectStylesheet("/swagger-ui/custom.css");
});

var users = new List<User>();
var nextId = 1;

app.MapGet("/api/users", () => users)
    .WithName("GetUsers");

app.MapPost("/api/users", (User input) =>
{
    if (string.IsNullOrWhiteSpace(input.Name) || string.IsNullOrWhiteSpace(input.Email))
        return Results.BadRequest(new { error = "name and email required" });

    input.Id = nextId++;
    users.Add(input);
    return Results.Created($"/api/users/{input.Id}", input);
})
    .WithName("CreateUser");

app.MapGet("/api/users/{id:int}", (int id) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);
    return user is not null ? Results.Ok(user) : Results.NotFound();
})
    .WithName("GetUserById");

app.MapPut("/api/users/{id:int}", (int id, User input) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);
    if (user is null) return Results.NotFound();
    if (!string.IsNullOrWhiteSpace(input.Name)) user.Name = input.Name;
    if (!string.IsNullOrWhiteSpace(input.Email)) user.Email = input.Email;
    return Results.Ok(user);
})
    .WithName("UpdateUser");

app.MapDelete("/api/users/{id:int}", (int id) =>
{
    var idx = users.FindIndex(u => u.Id == id);
    if (idx == -1) return Results.NotFound();
    var deleted = users[idx];
    users.RemoveAt(idx);
    return Results.Ok(deleted);
})
    .WithName("DeleteUser");

app.Run();