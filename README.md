# Pollyglot

Pollyglot is a web-based language school management system built with ASP.NET Core MVC and Entity Framework Core.  
The solution is divided into an administrative panel (Intranet) and a public client-facing portal (PortalWWW), both sharing a common domain and data layer.

The project demonstrates multi-project architecture, relational data modeling, CRUD operations, dashboard analytics, session-based state management, and separation of concerns across layers.

---

## Architecture Overview

The solution consists of three projects:

### 1. Pollyglot.Data
Class library containing:
- Domain entities
- Entity Framework Core DbContext (`PollyglotContext`)
- Relationship configuration
- Design-time DbContext factory
- Migrations (if generated)

This project is referenced by both web applications.

### 2. Pollyglot.Intranet
Administrative panel for internal management:
- Full CRUD operations
- Dashboard with aggregated statistics
- Sidebar navigation layout
- Data management for all core entities

### 3. Pollyglot.PortalWWW
Public-facing portal:
- Course offer listing
- Filtering and browsing
- Session-based shopping cart
- Order confirmation flow (without database persistence)

---

## Technology Stack

- .NET 8
- ASP.NET Core MVC
- Razor Views
- Entity Framework Core 8
- SQL Server
- Bootstrap (UI styling)
- jQuery
- Dependency Injection
- Session State

---

## Core Features

### Administrative Panel (Intranet)

The system supports full CRUD operations for:

- Students (`Uczen`)
- Teachers (`Lektor`)
- Courses (`Kurs`)
- Groups (`Grupa`)
- Lessons (`Zajecie`)
- Attendance (`Obecnosc`)
- Grades (`Ocena`)
- Payments (`Platnosc`)
- Dictionaries (Languages, Course Types, Classrooms, Textbooks)

Each module includes:
- List view
- Details view
- Create
- Edit
- Delete

### Dashboard

The dashboard provides aggregated real-time statistics:

- Active students count
- Teachers count
- Groups count
- Lessons scheduled today
- Lessons scheduled this month
- Payment summaries
- Upcoming lessons list

Data aggregation is implemented using LINQ queries over EF Core.

### Public Portal (PortalWWW)

The portal includes:

- Informational pages
- Course offer listing (joined with Language and Course Type)
- Filtering and searching functionality
- Session-based cart
- Order confirmation page

The cart stores selected courses in session and demonstrates state handling in ASP.NET Core without persisting orders to the database.

---

## Domain Model

The system includes:

### Core Entities

- `Uczen` (Student)
- `Lektor` (Teacher)
- `Kurs` (Course)
- `Grupa` (Group)
- `Zajecie` (Lesson)
- `Platnosc` (Payment)

### Dictionary Entities

- `Jezyk` (Language)
- `RodzajKursu` (Course Type)
- `Podrecznik` (Textbook)
- `Sala` (Classroom)

### Relationship Entities

- `GrupaUczen` (Group ↔ Student many-to-many)
- `LektorJezyk` (Teacher ↔ Language many-to-many)
- `UczenKurs` (Student ↔ Course with additional metadata)

The model includes:
- One-to-many relationships
- Many-to-many relationships via join entities
- Foreign key constraints
- Navigation properties
- EF Core configuration

---

## Project Structure

Pollyglot.sln
README.md

Pollyglot.Data/
Data/
Migrations/
PollyglotContext.cs
PollyglotContextFactory.cs

Pollyglot.Intranet/
Controllers/
Views/
Models/
wwwroot/
Program.cs
appsettings.json

Pollyglot.PortalWWW/
Controllers/
Views/
Models/
wwwroot/
Program.cs
appsettings.json


---

## Configuration

Both web applications use a SQL Server connection string defined in:

- `Pollyglot.Intranet/appsettings.json`
- `Pollyglot.PortalWWW/appsettings.json`

Example:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=PollyglotDB;Trusted_Connection=True;TrustServerCertificate=True;"
}