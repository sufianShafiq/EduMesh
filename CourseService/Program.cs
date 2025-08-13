using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Collections.Generic;
using System.Linq;

// Create a builder for the Course Service web application
var builder = WebApplication.CreateBuilder(args);

// Register services required for minimal APIs and Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();

// Enable Swagger/OpenAPI middleware.  The Swagger UI makes it easy to explore endpoints.
app.UseSwagger();
app.UseSwaggerUI();

// In-memory collection of courses. Replace with a database in a real app.
var courses = new List<Course>
{
    new() { Id = 1, Title = "Mathematics" },
    new() { Id = 2, Title = "History" }
};

// Root endpoint returns a greeting
app.MapGet("/", () => "Hello from Course Service!");

// Endpoint to return all courses
app.MapGet("/courses", () => courses);

// Endpoint to return a single course by id
app.MapGet("/courses/{id:int}", (int id) =>
{
    var course = courses.FirstOrDefault(c => c.Id == id);
    return course is null ? Results.NotFound() : Results.Ok(course);
});

app.Run();

// Define a simple model for a course
record Course
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
}