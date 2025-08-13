# EduMesh

EduMesh is a .NET 8 microservices-based project designed for managing educational data in a modular and scalable way. 
It consists of three independent services that interact with each other through RESTful APIs.

## Services

### 1. CourseService
Handles all course-related operations such as creating, updating, listing, and deleting courses.

### 2. EnrollmentService
Manages student enrollments in courses, linking students to their selected courses.

### 3. StudentService
Maintains student records including registration, profile updates, and retrieval of student details.

## Features
- Built with **.NET 8** and **Minimal APIs**
- Each service runs independently and can be scaled separately
- **Swagger UI** enabled for all services to explore and test APIs
- RESTful communication between services

## Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [Visual Studio Code](https://code.visualstudio.com/)

### Running the Services
1. Open the solution file `EduMesh.sln` in Visual Studio or VS Code.
2. Set multiple startup projects to run **CourseService**, **EnrollmentService**, and **StudentService** together.
3. Build and run the solution.

### Accessing Swagger UI
Once the services are running, access Swagger documentation at:
- CourseService: `https://localhost:<port>/swagger`
- EnrollmentService: `https://localhost:<port>/swagger`
- StudentService: `https://localhost:<port>/swagger`

## Project Structure
```
EduMesh/
 ├── CourseService/
 ├── EnrollmentService/
 ├── StudentService/
 └── EduMesh.sln
```

## License
This project is open-source and available under the MIT License.
