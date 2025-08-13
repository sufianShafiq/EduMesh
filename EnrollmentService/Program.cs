using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

// Create a builder for the Enrollment Service web application
var builder = WebApplication.CreateBuilder(args);

// Register services required for minimal APIs and Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register HttpClient to enable calling other services
builder.Services.AddHttpClient();

var app = builder.Build();

// Enable Swagger/OpenAPI middleware.  The Swagger UI makes it easy to explore endpoints.
app.UseSwagger();
app.UseSwaggerUI();

// In-memory list of enrollments linking students to courses
var enrollments = new List<Enrollment>
{
    new() { Id = 1, StudentId = 1, CourseId = 1 },
    new() { Id = 2, StudentId = 2, CourseId = 2 }
};

// Root endpoint returns a greeting
app.MapGet("/", () => "Hello from Enrollment Service!");

// Endpoint to return all enrollments
app.MapGet("/enrollments", () => enrollments);

// Endpoint to return detailed enrollment information by calling Student and Course services
app.MapGet("/enrollments/details", async (IHttpClientFactory httpClientFactory) =>
{
    var client = httpClientFactory.CreateClient();
    var results = new List<object>();

    foreach (var enrollment in enrollments)
    {
        // Call the StudentService and CourseService for detailed information
        var student = await client.GetFromJsonAsync<Student>($"https://localhost:58574/students/{enrollment.StudentId}");
        var course = await client.GetFromJsonAsync<Course>($"https://localhost:58575/courses/{enrollment.CourseId}");
        results.Add(new { enrollment.Id, Student = student, Course = course });
    }

    return results;
});

app.Run();

// Define simple models for enrollment, student and course used by this service
record Enrollment
{
    public int Id { get; init; }
    public int StudentId { get; init; }
    public int CourseId { get; init; }
}

record Student
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
}

record Course
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
}