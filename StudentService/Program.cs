using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Collections.Generic;
using System.Linq;

// Create a builder for the Student Service web application
var builder = WebApplication.CreateBuilder(args);

// Register services required for minimal APIs and Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();

// Enable Swagger/OpenAPI middleware.  The Swagger UI makes it easy to explore endpoints.
app.UseSwagger();
app.UseSwaggerUI();

// In-memory collection of students. In a real application you could use a database instead.
var students = new List<Student>
{
    new() { Id = 1, Name = "Alice" },
    new() { Id = 2, Name = "Bob" }
};

// Root endpoint just returns a greeting so you know the service is running
app.MapGet("/", () => "Hello from Student Service!");

// Endpoint to return all students
app.MapGet("/students", () => students);

// Endpoint to return a single student by id
app.MapGet("/students/{id:int}", (int id) =>
{
    var student = students.FirstOrDefault(s => s.Id == id);
    return student is null ? Results.NotFound() : Results.Ok(student);
});

app.Run();

// Define a simple model for a student
record Student
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
}