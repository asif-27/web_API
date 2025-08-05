using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add Swagger/OpenAPI services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "User API",
        Version = "v1",
        Description = "Minimal API example with Swagger"
    });
});

var app = builder.Build();

// Enable Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ✅ Redirect root "/" to Swagger
app.MapGet("/", () => Results.Redirect("/swagger"));

// Simple in-memory list to store users
List<User> users = new();

// GET all users
app.MapGet("/api/user", () =>
{
    return Results.Ok(users);
});

// POST a new user
app.MapPost("/api/user", (User user) =>
{
    users.Add(user);
    return Results.Created($"/api/user/{user.Email}", user);
});

app.Run();

public class User
{
    public string Name { get; set; }
    public string Email { get; set; }

    public User(string name, string email)
    {
        Name = name;
        Email = email;
    }

    public User() { }
}
