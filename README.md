# Student Management API

## What Changed
- Converted the project from a Console Application to an ASP.NET Core Web API
- Added REST API endpoints for managing students (CRUD operations)
- Implemented controllers, services, and repositories for better architecture
- Added DTOs to handle request and response data
- Added middleware for global exception handling
- Integrated Swagger for API testing and documentation

## Issues Encountered
- Had problems with project references where some parts of the project (API, Core, etc.) were not linking properly, causing errors when running the project.
- Encountered an issue in the database where the Student ID was jumping (example: from 20 to 1020), for unknown reason.
- Faced input validation errors where wrong or missing inputs were not being handled correctly at first.
- Had conflicts in some files because of similar or duplicate names, which caused build errors.
- Experienced errors with data types and return types between layers, especially between service and controller, so I had to adjust and match them properly.

## How to Run the Project

1. Clone the repository
   git clone https://github.com/Xyper89/StudentManagementSystemAPI.git

2. Open the project in Visual Studio

3. Restore dependencies
   dotnet restore

4. Run the project
   dotnet run

5. Open Swagger UI
   https://localhost:7211/swagger

## Sample Test Cases

### 1. Add Student
POST /api/students

Request Body:
{
  "name": "YourName",
  "age": 18,
  "course": "BSIT",
  "yearLevel": 1
}

Expected Response:
{
  "success": true,
  "message": "Student added successfully.",
  "data": null
}

### 2. Search Student
GET /api/students/1

Response:
{
  "success": true,
  "message": "Student retrieved successfully.",
  "data": {
    "studentID": 1,
    "name": "Dane",
    "age": 18,
    "course": "BSIT",
    "yearLevel": 1
  }
}

### 3. Update Student
PUT /api/students/1

Request Body:
{
  "name": "Marione James",
  "age": 21,
  "course": "BSIT",
  "yearLevel": 4
}
Response:
{
  "success": true,
  "message": "Student updated successfully.",
  "data": null
}

### 4. Delete Student
DELETE /api/students/1

Response: 
{
  "success": true,
  "message": "Student ID 1 deleted successfully.",
  "data": null
}
