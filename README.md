# EduMesh

EduMesh is a sample microservices-based application built with **.NET 8**.  The project is organised as a Visual Studio solution (`EduMesh.sln`) containing three independent ASP.NET Core Web API services:

| Service            | Purpose                                                                             |
|--------------------|--------------------------------------------------------------------------------------|
| **StudentService** | Exposes APIs to manage student records.  The root path returns a greeting; `GET /students` returns a list of students and `GET /students/{id}` returns a single student. |
| **CourseService**  | Provides APIs for managing course information.  The root path returns a greeting; `GET /courses` returns a list of courses and `GET /courses/{id}` returns a single course. |
| **EnrollmentService** | Handles relationships between students and courses.  `GET /enrollments` returns a list of enrollments while `GET /enrollments/details` calls both the Student and Course services to assemble detailed information for each enrollment. |

## Prerequisites

To build and run these microservices locally you will need the **.NET 8 SDK** installed.  You can download the latest SDK from the official [.NET download page](https://dotnet.microsoft.com/download).

Verify the installation by running:

```bash
dotnet --version
```

The command should output a version starting with `8.`.

## Getting started

Each microservice is an independent ASP.NET Core Web API.  You can run them individually or all together.  Because the services interact with each other, it's a good idea to run all three concurrently on predictable ports.  By default ASP.NET Core assigns the following HTTP ports:

* **StudentService** → port **5000**
* **CourseService** → port **5001**
* **EnrollmentService** → port **5002**

To run all services at once, open three terminal windows or tabs and start each service from its directory:

```bash
cd StudentService && dotnet run    # listens on http://localhost:5000
```

```bash
cd CourseService && dotnet run     # listens on http://localhost:5001
```

```bash
cd EnrollmentService && dotnet run # listens on http://localhost:5002
```

You can then call the following endpoints to see the interactions:

* `GET http://localhost:5000/students` – returns the list of students.
* `GET http://localhost:5001/courses` – returns the list of courses.
* `GET http://localhost:5002/enrollments` – returns the list of enrollments.
* `GET http://localhost:5002/enrollments/details` – demonstrates cross‑service communication by retrieving student and course data from the other services and combining them.

You can also explore and test all endpoints with **Swagger**.  Each service exposes an interactive Swagger UI at `/swagger` on its base URL.  For example, if StudentService is running on port 5000, open `http://localhost:5000/swagger` in your browser to see the available endpoints and try them out.  The same pattern applies to CourseService and EnrollmentService.

> **Tip**: if your services run on different ports you can edit the URLs used in `EnrollmentService/Program.cs` accordingly.  Look for the lines beginning with `http://localhost:5000` and `http://localhost:5001`.

## Solution structure

```
EduMesh/          — Visual Studio solution folder
│
├── EduMesh.sln   — Solution file referencing all microservice projects
│
├── StudentService/
│   ├── StudentService.csproj  — Project file for the student service
│   └── Program.cs            — Entry point and minimal API definition
│
├── CourseService/
│   ├── CourseService.csproj   — Project file for the course service
│   └── Program.cs             — Entry point and minimal API definition
│
└── EnrollmentService/
    ├── EnrollmentService.csproj — Project file for the enrollment service
    └── Program.cs               — Entry point and minimal API definition
```

## Extending the services

This sample provides minimal endpoints as a starting point.  To build real functionality:

* **Add models and controllers** to expose CRUD operations (for example, `StudentController` to manage students).
* Configure **Entity Framework Core** or another ORM to persist data.
* Add **OpenAPI/Swagger** support by calling `builder.Services.AddEndpointsApiExplorer()` and `builder.Services.AddSwaggerGen()` in each service’s `Program.cs`.
* Use **Docker** or **Kubernetes** to orchestrate the services in a containerised environment.

Feel free to adapt the project structure to fit your organisation’s needs.