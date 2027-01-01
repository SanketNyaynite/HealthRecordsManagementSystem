# Medicool – Health Records Management System

Medicool is a personal health records management application built with **C#, ASP.NET Core Blazor, Entity Framework Core, and SQLite**.

The goal of this project is to provide a centralized place to organize personal medical records, review laboratory results, track health information, and manage medical appointments through a simple web interface.

## Features

### Dashboard
- Overview of uploaded medical documents and lab results.
- Recently added medical records.
- Quick navigation to the main application modules.

### Health Profile
- Store basic health profile information.
- Maintain date of birth, sex at birth, and height.
- Use saved profile information in other health-related features.

### Medical Documents
- Upload PDF and image documents.
- Organize records by category, provider, and date.
- Search, view, download, and delete uploaded documents.
- Store uploaded files outside the public web directory.

### Doctor Case Notes
- Maintain a searchable library of uploaded consultation and visit-summary PDFs.
- Filter records by year, provider, and visit type.
- Associate optional visit-cost information with a document.
- Preserve the original uploaded document as the reference record.

### Lab Reports
- Upload laboratory reports in supported PDF and image formats.
- Extract text from supported PDFs.
- Identify potential laboratory results from extracted text.
- Review and edit extracted values before saving them.

### Lab Results
- Add laboratory results manually or import reviewed results from uploaded reports.
- View reference ranges and identify results outside those ranges.
- Distinguish manually entered results from imported results.
- Edit or delete individual results.
- Clear the results workspace without deleting the original uploaded reports.

### Weight Tracking and BMI
- Record and maintain weight history.
- Calculate BMI using recorded weight and profile height.
- View historical entries and BMI classifications.

### Appointments
- Create, edit, search, and delete appointments.
- Maintain appointment dates, providers, locations, reminders, and notes.
- Track appointment status.

### Health Resources
- Access links to external health and wellness educational resources.

### User Management
- Authentication using ASP.NET Core Identity.
- Admin and User roles.
- Admin-controlled user creation and management.
- Restricted access to administrative functionality.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Application development |
| ASP.NET Core | Backend and application framework |
| Blazor Web App | Interactive user interface |
| Entity Framework Core | Database access and ORM |
| SQLite | Database |
| ASP.NET Core Identity | Authentication and role management |
| Bootstrap 5 | Responsive UI styling |
| Chart.js | Dashboard visualizations |
| HTML and CSS | Layout and styling |

## Project Structure

```text
HealthRecordsManagementSystem/
│
├── Components/
│   ├── Layout/
│   └── Pages/
│
├── Data/
│   ├── ApplicationDbContext.cs
│   └── IdentitySeeder.cs
│
├── Models/
│
├── Services/
│   ├── PdfExtractionService.cs
│   └── LabResultParser.cs
│
├── Pages/
│   └── Account/
│
├── App_Data/
│   └── MedicalDocuments/
│
├── Migrations/
│
├── wwwroot/
│
├── appsettings.json
└── Program.cs
```

## Getting Started

### Prerequisites

- Visual Studio 2022
- .NET 9 SDK
- ASP.NET and web development workload

### Run the Application

1. Clone the repository:

   ```bash
   git clone https://github.com/YOUR-USERNAME/YOUR-REPOSITORY.git
   ```

2. Open the solution in Visual Studio 2022.

3. Restore NuGet packages.

4. Configure the database connection in `appsettings.json`.

5. Configure the initial administrator credentials using User Secrets rather than committing credentials to source control.

6. Apply Entity Framework Core migrations:

   ```powershell
   Update-Database
   ```

7. Run the application using Visual Studio or:

   ```bash
   dotnet run
   ```

## Security Considerations

Medicool includes several security-oriented implementation choices:

- Authentication and role-based authorization.
- User-specific filtering of medical records.
- Server-side assignment of record ownership.
- Private storage for uploaded medical documents.
- File type, size, and content validation.
- Authenticated document download endpoints.
- Secure authentication cookie settings.

**Important:** This is a personal software project and is not represented as HIPAA-compliant or certified for production healthcare use. A real deployment would require additional security controls, including encryption at rest, protected backups, audit logging, access reviews, secure hosting, and appropriate operational safeguards.

## Current Limitations

- Laboratory report parsing is a prototype and does not reliably support every laboratory report format.
- Scanned PDFs and image-based reports may require OCR, which is not currently implemented.
- Extracted laboratory values must be reviewed against the original report before saving.
- The application is designed as a small personal records-management project, not a clinical decision-support system.

## Future Improvements

- Secure database and document backup and restore.
- User data export.
- Additional security and usability improvements.
- More robust laboratory report extraction.
- Improved reporting and printable summaries.

## Disclaimer

Medicool is intended for personal record organization and educational software development. It does not provide medical diagnoses, treatment recommendations, or emergency medical services. Always consult a qualified healthcare professional for medical decisions.
