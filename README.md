# WARP_Project

ASP.NET Core 9 Web API backend for the **Faculty** academic platform (`edu-platform-frontend`) and **Faculty Admin Panel** (`Faculty_AdmeinPanel`), backed by PostgreSQL + Entity Framework Core and QuestPDF reporting.

## Tech Stack

- **.NET 9 / ASP.NET Core Web API**
- **PostgreSQL** + **Entity Framework Core 9** (`Npgsql.EntityFrameworkCore.PostgreSQL`)
- **QuestPDF** (Community License) for PDF report generation
- **OpenAPI** (`Microsoft.AspNetCore.OpenApi`)

## Project Structure

```text
WARP_Project/
├── Controllers/
│   ├── TeacherController.cs     # /Teachers CRUD + ILike search
│   ├── StudentController.cs     # /Students CRUD + ILike search
│   ├── NoteController.cs        # /Notes CRUD + date filtering
│   ├── CommentsController.cs    # /Comments read & create
│   └── ReportsController.cs     # /Reports summary, QuestPDF export & article views
├── DTO/
│   ├── Interfaces/              # ITeacher, IStudent, INote, IComments, IRaport
│   ├── Reports/                 # FacultyReportDto & view request DTOs
│   ├── Subject/                 # Subject, Note & Comments models/DTOs
│   └── UsersEntity/             # Teacher & Student entities + Response DTOs
├── Migrations/                  # EF Core PostgreSQL migrations
└── Services/
    ├── Context/DataBaseContext.cs
    ├── Notes/                   # NoteService, CommentsService
    ├── Reports/Reports.cs       # QuestPDF document builder & view tracking
    └── UsersService/            # TeacherService, StudentService, PasswordService
```

## API Endpoints

### Teachers (`/Teachers`)
- `GET /Teachers` — List all teachers (`TeacherResponse`, password hashes excluded)
- `GET /Teachers/{id}` — Get teacher by ID
- `GET /Teachers/search/{target}` — Case-insensitive search by name, surname, or email
- `POST /Teachers` — Create teacher (generates password via `PasswordService`)
- `PUT /Teachers/{id}` — Update teacher profile
- `DELETE /Teachers/{id}` — Delete teacher

### Students (`/Students`)
- `GET /Students` — List all students (`StudentResponse`, password hashes excluded)
- `GET /Students/{id}` — Get student by ID
- `GET /Students/search/{target}` — Case-insensitive search by name, surname, email, or group
- `POST /Students` — Create student (generates password via `PasswordService`)
- `PUT /Students/{id}` — Update student profile
- `DELETE /Students/{id}` — Delete student

### Lecture Notes (`/Notes`)
- `GET /Notes` — List all lecture notes
- `GET /Notes/by-date/{date}` — Filter notes by `YYYY-MM-DD`
- `POST /Notes` — Publish a new lecture note
- `DELETE /Notes/{id}` — Delete lecture note

### Comments (`/Comments`)
- `GET /Comments` — List all comments (newest first)
- `GET /Comments/{id}` — Get comment by ID
- `GET /Comments/by-teacher/{teacherId}` — Comments for a teacher
- `GET /Comments/by-student/{studentId}` — Comments by a student
- `POST /Comments` — Create a new comment (`comments_Context`, `teacher_Id`, `student_Id`)

### Reports (`/Reports`)
- `GET /Reports/summary` — JSON summary: total teachers, total students, articles per teacher, and student article views
- `GET /Reports/faculty-pdf` — Download generated QuestPDF report (`application/pdf`)
- `POST /Reports/faculty-pdf/save` — Save PDF report to `ReportsDirectory/`
- `POST /Reports/articles/{noteId}/view` — Record a unique student article view (`{ "studentId": 1 }`)

## Getting Started

1. Configure your PostgreSQL connection string under `ConnectionStrings:pg` in `WARP_Project/appsettings.Development.json` (or via `dotnet user-secrets`).
2. Apply EF Core migrations:
   ```bash
   cd WARP_Project
   dotnet ef database update
   ```
3. Run the API (`http://localhost:5057`):
   ```bash
   dotnet run --launch-profile http
   ```
4. OpenAPI specification (Development): `http://localhost:5057/openapi/v1.json`.
