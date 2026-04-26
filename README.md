# VeterinarySystem

A clinical management system for veterinary practices built with ASP.NET Core MVC, Entity Framework Core, and MySQL. The system replaces manual processes (paper schedules, spreadsheets) with a structured internal application that enforces business rules, prevents scheduling conflicts, maintains clinical records, and sends automated email notifications.

---

## Table of Contents

1. [Overview](#overview)
2. [Architecture](#architecture)
3. [Modules](#modules)
4. [Technology Stack](#technology-stack)
5. [Prerequisites](#prerequisites)
6. [Getting Started](#getting-started)
7. [Configuration](#configuration)
8. [Database](#database)
9. [Project Structure](#project-structure)
10. [Business Rules](#business-rules)
11. [Email Notifications](#email-notifications)
12. [Reports](#reports)

---

## Overview

The system addresses the following operational problems identified in the clinic:

- Overlapping medical appointments
- Absence of structured clinical history per patient
- Lack of medication tracking
- Disorganized veterinarian assignment
- Data loss due to manual record-keeping
- Difficulty generating operational reports

---

## Architecture

The solution follows a layered architecture with clear separation of concerns across four projects:

```
VeterinarySystem/
  VeterinarySystem.Core/          Domain layer: entities, enums
  VeterinarySystem.Infrastructure/ Data layer: EF Core DbContext, migrations
  VeterinarySystem.Application/   Business logic: services, validators
  VeterinarySystem.Web/           Presentation layer: MVC controllers, views
```

All business rules are enforced in the Application layer. Controllers delegate to services and never contain domain logic directly.

---

## Modules

### 1. Owners and Pets

Register and manage pet owners (name, national ID, phone, email) and their associated pets (name, species, breed, age, weight). An owner may have multiple pets. Duplicate owners by document or email are rejected.

### 2. Veterinarians

Register veterinarians with their specialty and working hours. Duplicate entries by name and specialty combination are rejected. Appointments can only be scheduled within a veterinarian's defined working window.

### 3. Medical Appointments

Schedule appointments linking a pet, its owner, and a veterinarian to a specific date and time range. The system validates:

- No veterinarian time overlap
- No pet time overlap
- End time after start time
- Appointment date must be today or in the future
- Maximum two active (Scheduled) appointments per pet
- Three no-shows by an owner triggers a seven-day scheduling block

Status transitions: Scheduled -> Attended / Cancelled / NoShow

### 4. Treatments and Medications

Once an appointment is marked as Attended, a treatment record (diagnosis, observations) can be attached and associated with one or more medications (name, dose, frequency). Medication stock is decremented on assignment. Out-of-stock medications cannot be prescribed.

### 5. Clinical History

Query the full clinical history for any pet: all appointments, diagnoses, and prescribed medications, ordered chronologically.

### 6. Notifications

Automated HTML emails are sent via SMTP on:

- Appointment creation
- Appointment cancellation
- Treatment assignment

### 7. Reports

LINQ-powered reports available from the Reports module:

- Veterinarians with the most appointments
- Most frequently attended pets
- Most prescribed medications
- System-wide no-show rate

---

## Technology Stack

| Layer | Technology |
|---|---|
| Language | C# 12 / .NET 8 |
| Framework | ASP.NET Core MVC |
| ORM | Entity Framework Core 8 |
| Database | MySQL 8.x |
| MySQL Driver | Pomelo.EntityFrameworkCore.MySql |
| Email | System.Net.Mail (SMTP) |
| Frontend | Razor Views, Bootstrap 5 |

---

## Prerequisites

- .NET 8 SDK
- MySQL 8.0 or later
- A valid SMTP account (Gmail App Password or equivalent)

---

## Getting Started

**1. Clone the repository**

```bash
git clone https://github.com/your-org/VeterinarySystem.git
cd VeterinarySystem
```

**2. Configure the database connection**

Edit `VeterinarySystem.Web/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=3306;Database=veterinary_db;User=root;Password=your_password;"
}
```

**3. Configure SMTP**

```json
"Smtp": {
  "Host": "smtp.gmail.com",
  "Port": 587,
  "Username": "your_email@gmail.com",
  "Password": "your_app_password",
  "FromAddress": "your_email@gmail.com",
  "FromName": "Veterinary System",
  "EnableSsl": true
}
```

**4. Create the database (option A - EF Core migrations)**

```bash
cd VeterinarySystem.Web
dotnet ef database update
```

**5. Create the database (option B - SQL script)**

```bash
mysql -u root -p < database/create_database.sql
```

**6. Run the application**

```bash
dotnet run --project VeterinarySystem.Web
```
```bash
dotnet ef migrations add MigrationName
Update Db

dotnet ef database update
```
Navigate to `https://localhost:5001`.

---

## Configuration

All runtime configuration is stored in `appsettings.json`. Sensitive values (passwords, SMTP credentials) should be moved to environment variables or a secrets manager in production environments.

| Key | Description |
|---|---|
| `ConnectionStrings:DefaultConnection` | Full MySQL connection string |
| `Smtp:Host` | SMTP server hostname |
| `Smtp:Port` | SMTP port (typically 587 for TLS) |
| `Smtp:Username` | SMTP authentication username |
| `Smtp:Password` | SMTP authentication password or app password |
| `Smtp:EnableSsl` | Enable STARTTLS |

---

## Database

The entity-relationship model is defined in `VeterinarySystem.Infrastructure/Data/VeterinaryDbContext.cs` and enforced through EF Core Fluent API configuration.

**Schema summary:**

- `Owners` — unique constraints on Document and Email
- `Pets` — foreign key to Owners with restrict-on-delete
- `Veterinarians` — unique constraint on (Name, Specialty)
- `Appointments` — foreign keys to Pets, Owners, Veterinarians; indexed on (VeterinarianId, Date) and (PetId, Date)
- `Treatments` — one-to-one with Appointments; cascade-on-delete
- `Medications` — standalone catalog with stock tracking
- `TreatmentMedications` — junction table linking Treatments and Medications

The raw SQL creation script with indexes, constraints, and seed data is located at `database/create_database.sql`.

---

## Project Structure

```
VeterinarySystem/
  database/
    create_database.sql
  VeterinarySystem.Core/
    Entities/
      Owner.cs
      Pet.cs
      Veterinarian.cs
      Appointment.cs
      Treatment.cs        (includes Medication, TreatmentMedication)
    Enums/
      AppointmentStatus.cs  (includes Species)
  VeterinarySystem.Infrastructure/
    Data/
      VeterinaryDbContext.cs
  VeterinarySystem.Application/
    Services/
      OwnerPetService.cs
      VeterinarianService.cs
      AppointmentService.cs
      TreatmentService.cs
      ReportService.cs
      EmailService.cs
  VeterinarySystem.Web/
    Controllers/
      OwnersController.cs
      AppointmentsController.cs
      ReportsController.cs
    Views/
      Owners/  Pets/  Appointments/  Treatments/  Reports/
    Program.cs
    appsettings.json
```

---

## Business Rules

| Rule | Location |
|---|---|
| No duplicate owner by document or email | OwnerService.CreateAsync |
| No duplicate veterinarian by name + specialty | VeterinarianService.CreateAsync |
| No veterinarian schedule overlap | AppointmentService.CreateAsync |
| No pet schedule overlap | AppointmentService.CreateAsync |
| Appointment must be on a future date | AppointmentService.CreateAsync |
| End time must be after start time | AppointmentService.CreateAsync |
| Appointment must be within vet working hours | AppointmentService.CreateAsync |
| Max 2 active appointments per pet | AppointmentService.CreateAsync |
| 3 no-shows block owner for 7 days | AppointmentService.MarkNoShowAsync |
| Treatments only on Attended appointments | TreatmentService.CreateAsync |
| Medication must have stock > 0 to prescribe | TreatmentService.CreateAsync |
| Cannot delete owner with pets | OwnerService.DeleteAsync |
| Cannot delete pet with appointment history | PetService.DeleteAsync |

---

## Email Notifications

Email delivery is non-blocking. If the SMTP server is unavailable, the error is logged and the operation continues. To test locally without a real SMTP server, configure a service such as Mailhog or Mailtrap and point `Smtp:Host` accordingly.

---

## Reports

All reports are generated with LINQ directly against the EF Core `DbContext`. No raw SQL is used. Reports are accessible under `/Reports` and include:

- Top 10 veterinarians by appointment count
- Top 10 most-attended pets
- Top 10 most-prescribed medications
- Overall no-show rate (percentage of total appointments)
