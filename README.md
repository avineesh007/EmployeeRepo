# Student Management REST API

ASP.NET Core Web API for JSON-backed student management.

## Endpoints

- `POST /api/students`
- `GET /api/students`
- `GET /api/students/{studentId}`
- `PUT /api/students/{studentId}`
- `DELETE /api/students/{studentId}`

Student request payloads contain `studentId`, `name`, `email`, and `class`. Data is stored in `App_Data/students.json` at runtime.
