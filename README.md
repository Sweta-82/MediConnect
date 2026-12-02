# MediConnect – Healthcare Resource Availability Platform

MediConnect is an ASP.NET Core MVC web application designed to centralize and streamline access to critical healthcare resources. The platform connects patients and general users with real-time hospital bed availability, blood bank inventory across all eight blood groups, emergency medical resources, doctor directories, and appointment scheduling, supported by role-based administrative management.

**Live Deployment:** [https://mediconnect-0i15.onrender.com/](https://mediconnect-0i15.onrender.com/)  
**Source Repository:** [https://github.com/Sweta-82/MediConnect](https://github.com/Sweta-82/MediConnect)

---

## Table of Contents

1. [Introduction](#1-introduction)
2. [Problem Statement](#2-problem-statement)
3. [Project Objectives](#3-project-objectives)
4. [Key Features](#4-key-features)
5. [Technology Stack](#5-technology-stack)
6. [Project Architecture](#6-project-architecture)
7. [Complete Project Folder Structure](#7-complete-project-folder-structure)
8. [Modules Description](#8-modules-description)
9. [Database Design](#9-database-design)
10. [API and Controller Documentation](#10-api-and-controller-documentation)
11. [Authentication and Security](#11-authentication-and-security)
12. [Application Workflow](#12-application-workflow)
13. [Installation and Setup](#13-installation-and-setup)
14. [Environment Configuration](#14-environment-configuration)
15. [Docker and Deployment](#15-docker-and-deployment)
16. [Screenshots](#16-screenshots)
17. [Testing](#17-testing)
18. [Future Scope](#18-future-scope)
19. [Conclusion](#19-conclusion)
20. [Author and Project Information](#20-author-and-project-information)

---

## 1. Introduction

Accessing timely medical infrastructure during routine care or medical emergencies requires accurate visibility into hospital capacity, blood stock, emergency services, and specialist availability. In many healthcare ecosystems, this data remains fragmented across individual hospital desks or manual phone inquiries.

MediConnect addresses this gap by providing a unified web platform built on the ASP.NET Core Model-View-Controller (MVC) framework. Authorized administrators maintain facility capacity, blood inventory, emergency equipment/services, and doctor schedules, while registered users and visitors can query resource availability, locate specialists, and schedule appointments through a single interface.

---

## 2. Problem Statement

Patients, caregivers, and emergency responders face recurring operational challenges when coordinating medical care:

- **Difficulty Finding Available Hospital Beds:** Lack of centralized visibility into general, ICU, or emergency ward bed occupancy leads to delays in patient admission and unnecessary transfers between facilities.
- **Lack of Centralized Blood Stock Information:** Patients requiring urgent transfusions often struggle to verify unit availability across specific ABO and Rh blood groups (`A+`, `A-`, `B+`, `B-`, `AB+`, `AB-`, `O+`, `O-`).
- **Delayed Access to Emergency Resource Information:** Critical emergency services such as ambulance availability, oxygen support, trauma units, and diagnostic readiness are frequently difficult to locate quickly.
- **Difficulty Discovering Doctors and Managing Appointments:** Absence of an integrated specialist directory and structured booking workflow complicates consultation scheduling and status tracking.

---

## 3. Project Objectives

The primary engineering and functional objectives of MediConnect are:

- Build a centralized, database-driven healthcare resource repository using ASP.NET Core MVC and Entity Framework Core.
- Provide accurate tracking of total and available hospital beds across registered healthcare facilities.
- Maintain structured blood bank inventory records categorized by blood bank and all eight standard blood groups.
- Enable rapid discovery of emergency medical resources and contact details.
- Facilitate specialist discovery by department/specialization and provide an end-to-end appointment booking and tracking workflow.
- Enforce strict role-based access control separating public/patient operations from administrative resource management.

---

## 4. Key Features

### Public and Registered User Features
- **User Registration and Login:** Account creation and authentication backed by ASP.NET Core Identity.
- **Hospital Bed Availability Search:** Browse registered hospitals with location details, contact numbers, total bed capacity, and currently available beds.
- **Blood Bank Stock Lookup:** View blood unit availability across blood banks categorized by blood group (`A+`, `A-`, `B+`, `B-`, `AB+`, `AB-`, `O+`, `O-`).
- **Emergency Resources Directory:** Access categorized emergency medical services (e.g., Ambulance, Oxygen Cylinders, Emergency Helplines, Trauma Care) with availability status and contact details.
- **Doctor Directory:** Search and filter medical practitioners by specialization, qualification, experience, hospital affiliation, and consultation schedule.
- **Appointment Management:** Book appointments with doctors, select preferred dates/time slots, and track appointment approval status (`Pending`, `Confirmed`, `Completed`, `Cancelled`).
- **User Profile Management:** View and update personal account details and review personal appointment history.

### Administrative Features
- **Admin Dashboard:** Centralized administrative overview summarizing total hospitals, bed counts, blood stock records, doctors, emergency resources, and pending appointments.
- **Hospital Management (CRUD):** Add, update, and remove hospital records and adjust available/total bed counts.
- **Blood Bank Management (CRUD):** Manage blood bank centers and update unit counts for each blood group.
- **Emergency Resource Management (CRUD):** Register and update emergency resources, availability status, and operational contacts.
- **Doctor Management (CRUD):** Onboard doctors, assign hospital affiliations, and configure availability schedules.
- **Appointment Administration:** Review user appointment requests and update booking statuses.

---

## 5. Technology Stack

| Layer / Category | Technology | Purpose |
| :--- | :--- | :--- |
| **Framework** | ASP.NET Core MVC (.NET 8.0) | Server-side web application framework implementing the MVC architectural pattern |
| **Language** | C# 12 | Primary backend programming language for controllers, models, and business logic |
| **ORM** | Entity Framework Core (EF Core) | Object-Relational Mapping, LINQ querying, and schema migrations |
| **Database** | SQL Server / Azure SQL Database | Relational data persistence for users, hospitals, blood stock, doctors, and appointments |
| **Authentication** | ASP.NET Core Identity | User registration, password hashing, cookie authentication, and role management |
| **Frontend Views** | Razor Views (`.cshtml`), HTML5, CSS3 | Server-rendered dynamic UI templates |
| **UI Styling & Scripts** | Bootstrap 5, JavaScript, jQuery | Responsive grid layout, form validation, and client-side interactivity |
| **Containerization** | Docker | Multi-stage container build for consistent production deployment |
| **Cloud Hosting** | Render (Web Service) & Azure SQL | Cloud container hosting and managed relational database service |

---

## 6. Project Architecture

MediConnect follows the **ASP.NET Core Model-View-Controller (MVC)** architectural pattern, enforcing separation of concerns across data representation, user interface rendering, and request handling:

- **Models:** Represent domain entities (`Hospital`, `BloodBank`, `EmergencyResource`, `Doctor`, `Appointment`, `ApplicationUser`) and ViewModels used for form binding and data validation via Data Annotations.
- **Views:** Razor templates (`.cshtml`) responsible for rendering HTML interfaces, displaying resource tables/cards, and submitting anti-forgery-protected forms.
- **Controllers:** Handle incoming HTTP requests, enforce `[Authorize]` policies, interact with `ApplicationDbContext` via Entity Framework Core, and return Views or redirects.
- **Data Layer (`ApplicationDbContext`):** Inherits from `IdentityDbContext<ApplicationUser>` to manage both ASP.NET Core Identity tables and healthcare domain tables within a unified transactional context.

```mermaid
flowchart TD
    Client[Web Browser / Client] -->|HTTP / HTTPS Request| Middleware[ASP.NET Core Middleware Pipeline]
    Middleware -->|Routing & Auth Check| Controller[MVC Controllers]
    Controller -->|Entity Operations| DbContext[ApplicationDbContext / EF Core]
    DbContext -->|SQL Queries| Database[(SQL Server / Azure SQL Database)]
    Database -->|Result Sets| DbContext
    DbContext -->|Domain Entities| Controller
    Controller -->|Model / ViewModel| View[Razor Views .cshtml]
    View -->|Rendered HTML/CSS/JS| Client
```

---

## 7. Complete Project Folder Structure

```text
MediConnect/
|
|-- Controllers/
|   |-- AccountController.cs            # Handles user registration, login, logout, and profile management
|   |-- AdminController.cs              # Admin dashboard and administrative resource/appointment oversight
|   |-- AppointmentsController.cs       # Appointment booking, user history, and status updates
|   |-- BloodBanksController.cs         # Blood bank listing and blood group inventory CRUD operations
|   |-- DoctorsController.cs            # Doctor directory, search, and specialist management
|   |-- EmergencyResourcesController.cs # Emergency services and resource availability management
|   |-- HomeController.cs               # Landing page, privacy page, and global error handling
|   |-- HospitalsController.cs          # Hospital directory and bed availability management
|
|-- Data/
|   |-- ApplicationDbContext.cs         # EF Core database context inheriting from IdentityDbContext
|   |-- DbInitializer.cs                # Seeds default Admin/User roles, initial admin account, and sample data
|
|-- Migrations/
|   |-- *_InitialCreate.cs              # EF Core schema migration definitions and model snapshots
|
|-- Models/
|   |-- ApplicationUser.cs              # Extended IdentityUser with user profile attributes
|   |-- Appointment.cs                  # Entity representing patient-doctor appointment bookings
|   |-- BloodBank.cs                    # Entity representing blood bank facilities and 8 blood group stock counts
|   |-- Doctor.cs                       # Entity representing medical specialists and hospital affiliations
|   |-- EmergencyResource.cs            # Entity representing emergency equipment, ambulances, and helplines
|   |-- ErrorViewModel.cs               # Model for displaying request error diagnostics
|   |-- Hospital.cs                     # Entity representing hospitals with total and available bed counts
|
|-- Properties/
|   |-- launchSettings.json             # Local development server profiles, ports, and environment variables
|
|-- Views/
|   |-- Account/                        # Login, Register, Profile, and AccessDenied Razor views
|   |-- Admin/                          # Admin Dashboard and administrative management views
|   |-- Appointments/                   # Appointment booking form, user bookings list, and admin approval views
|   |-- BloodBanks/                     # Blood stock availability table and Create/Edit/Delete views
|   |-- Doctors/                        # Doctor directory cards, details, and Create/Edit/Delete views
|   |-- EmergencyResources/             # Emergency resource listing and Create/Edit/Delete views
|   |-- Home/                           # Index (homepage) and Privacy views
|   |-- Hospitals/                      # Hospital bed availability listing and Create/Edit/Delete views
|   |-- Shared/
|   |   |-- _Layout.cshtml              # Master layout template with navigation bar and footer
|   |   |-- _LoginPartial.cshtml        # Conditional authentication navigation links (Login/Register/Logout)
|   |   |-- _ValidationScriptsPartial.cshtml # Client-side jQuery validation scripts
|   |   |-- Error.cshtml                # Global error display view
|   |-- _ViewImports.cshtml             # Global Razor tag helpers and namespace imports
|   |-- _ViewStart.cshtml               # Sets default master layout for all Razor views
|
|-- wwwroot/
|   |-- css/
|   |   |-- site.css                    # Custom application stylesheets
|   |-- js/
|   |   |-- site.js                     # Custom client-side JavaScript helpers
|   |-- lib/                            # Client-side libraries (Bootstrap, jQuery, jQuery Validation)
|
|-- .dockerignore                       # Excludes build artifacts and local secrets from Docker context
|-- .gitignore                          # Excludes bin/, obj/, user secrets, and IDE files from Git
|-- Dockerfile                          # Multi-stage Docker build configuration for ASP.NET Core runtime
|-- MediConnect.csproj                  # .NET project file specifying target framework and NuGet packages
|-- Program.cs                          # Application entry point, DI container registration, and middleware setup
|-- appsettings.json                    # Base application configuration and connection string placeholders
|-- appsettings.Production.json         # Production-specific logging and runtime configuration overrides
|-- README.md                           # Project documentation
```

---

## 8. Modules Description

### Authentication and Account Module
Manages user onboarding, credential verification, session persistence, and role assignment using ASP.NET Core Identity (`ApplicationUser` and `IdentityRole`). Supports distinct `Admin` and `User` roles and provides profile viewing/editing capabilities.

### Hospital Module
Tracks healthcare facilities along with their geographic location, contact information, total bed capacity, and real-time available bed count. Public users can view availability, while administrators perform creation, bed count updates, and record deletion.

### Blood Bank Module
Maintains blood bank records and unit stock across all eight ABO/Rh blood types (`A+`, `A-`, `B+`, `B-`, `AB+`, `AB-`, `O+`, `O-`). Enables users to identify facilities holding required blood groups and allows administrators to update inventory levels.

### Emergency Resources Module
Catalogs urgent medical infrastructure such as ambulance services, oxygen cylinders, blood emergency helplines, and trauma units. Displays resource type, location, availability status, and direct emergency contact numbers.

### Doctor Module
Provides a structured directory of doctors including specialization, qualifications, years of experience, consultation schedule, and hospital affiliation. Supports filtering by specialty or facility and administrative CRUD management.

### Appointment Module
Connects registered users with doctors by enabling appointment booking with preferred dates and notes. Users can track their bookings and cancel pending requests, while administrators can review, confirm, or complete scheduled appointments.

### Admin Module
Provides a dedicated administrative workspace (`AdminController`) protected by `[Authorize(Roles = "Admin")]`. Aggregates platform-wide metrics (hospitals, available beds, blood bank units, active doctors, emergency resources, and appointments) and provides direct navigation to management workflows.

---

## 9. Database Design

MediConnect uses Entity Framework Core Code-First with `ApplicationDbContext` (inheriting from `IdentityDbContext<ApplicationUser>`).

### Core Entities and Schema

| Table Name | Primary Key | Foreign Keys | Key Columns |
| :--- | :--- | :--- | :--- |
| **AspNetUsers** (`ApplicationUser`) | `Id` (string / GUID) | — | `FullName`, `Email`, `UserName`, `PasswordHash`, `PhoneNumber`, `SecurityStamp`, `LockoutEnd` |
| **AspNetRoles** | `Id` (string / GUID) | — | `Name` (`Admin`, `User`), `NormalizedName` |
| **Hospitals** | `Id` (int) | — | `Name`, `Address`, `City`, `ContactNumber`, `TotalBeds`, `AvailableBeds`, `LastUpdated` |
| **BloodBanks** | `Id` (int) | — | `Name`, `Address`, `City`, `ContactNumber`, `APositive`, `ANegative`, `BPositive`, `BNegative`, `ABPositive`, `ABNegative`, `OPositive`, `ONegative`, `LastUpdated` |
| **EmergencyResources** | `Id` (int) | — | `ResourceName`, `Category`, `HospitalOrProvider`, `Location`, `ContactNumber`, `IsAvailable`, `Description` |
| **Doctors** | `Id` (int) | `HospitalId` (int, nullable/FK) | `FullName`, `Specialization`, `Qualification`, `ExperienceYears`, `AvailableDays`, `AvailableTime`, `ContactNumber`, `HospitalId` |
| **Appointments** | `Id` (int) | `UserId` (string FK), `DoctorId` (int FK) | `UserId`, `DoctorId`, `AppointmentDate`, `TimeSlot`, `Reason`, `Status`, `CreatedAt` |

### Relationships

- **Hospital to Doctors (`1 : Many`):** One `Hospital` can have multiple affiliated `Doctor` records via `Doctor.HospitalId`.
- **ApplicationUser to Appointments (`1 : Many`):** One registered `ApplicationUser` can book multiple `Appointment` records via `Appointment.UserId`.
- **Doctor to Appointments (`1 : Many`):** One `Doctor` can be associated with multiple `Appointment` records via `Appointment.DoctorId`.
- **BloodBank & EmergencyResource:** Independent domain entities queried directly by location, blood group stock, or availability status.

### Entity-Relationship Diagram

```mermaid
erDiagram
    APPLICATION_USER ||--o{ APPOINTMENT : books
    DOCTOR ||--o{ APPOINTMENT : receives
    HOSPITAL ||--o{ DOCTOR : employs

    APPLICATION_USER {
        string Id PK
        string FullName
        string Email
        string PhoneNumber
        string PasswordHash
    }

    HOSPITAL {
        int Id PK
        string Name
        string City
        string Address
        string ContactNumber
        int TotalBeds
        int AvailableBeds
        datetime LastUpdated
    }

    DOCTOR {
        int Id PK
        string FullName
        string Specialization
        string Qualification
        int ExperienceYears
        string AvailableDays
        string AvailableTime
        int HospitalId FK
    }

    APPOINTMENT {
        int Id PK
        string UserId FK
        int DoctorId FK
        datetime AppointmentDate
        string TimeSlot
        string Reason
        string Status
        datetime CreatedAt
    }

    BLOOD_BANK {
        int Id PK
        string Name
        string City
        string ContactNumber
        int APositive
        int ANegative
        int BPositive
        int BNegative
        int ABPositive
        int ABNegative
        int OPositive
        int ONegative
    }

    EMERGENCY_RESOURCE {
        int Id PK
        string ResourceName
        string Category
        string Location
        string ContactNumber
        bool IsAvailable
    }
```

---

## 10. API and Controller Documentation

MediConnect uses server-rendered ASP.NET Core MVC controllers returning Razor views (`IActionResult`) rather than a separate JSON REST API.

| Controller | Action | HTTP Method | Route Pattern | Purpose | Authorization |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **HomeController** | `Index` | `GET` | `/` or `/Home/Index` | Renders platform landing page and quick resource summary | Public (`AllowAnonymous`) |
| **HomeController** | `Privacy` | `GET` | `/Home/Privacy` | Displays privacy policy information | Public (`AllowAnonymous`) |
| **HomeController** | `Error` | `GET` | `/Home/Error` | Displays unhandled exception diagnostics | Public (`AllowAnonymous`) |
| **AccountController** | `Register` | `GET`, `POST` | `/Account/Register` | Displays registration form and creates new user accounts | Public (`AllowAnonymous`) |
| **AccountController** | `Login` | `GET`, `POST` | `/Account/Login` | Authenticates user credentials and issues auth cookie | Public (`AllowAnonymous`) |
| **AccountController** | `Logout` | `POST` | `/Account/Logout` | Signs out the authenticated user and clears session cookie | Authenticated (`[Authorize]`) |
| **AccountController** | `Profile` | `GET`, `POST` | `/Account/Profile` | Views and updates the authenticated user's profile details | Authenticated (`[Authorize]`) |
| **AdminController** | `Index` / `Dashboard` | `GET` | `/Admin` or `/Admin/Dashboard` | Displays platform-wide resource statistics and management links | Admin Only (`[Authorize(Roles = "Admin")]`) |
| **HospitalsController** | `Index` | `GET` | `/Hospitals` | Lists hospitals with total and available bed counts | Public (`AllowAnonymous`) |
| **HospitalsController** | `Details` | `GET` | `/Hospitals/Details/{id}` | Displays detailed hospital information and affiliated doctors | Public (`AllowAnonymous`) |
| **HospitalsController** | `Create` / `Edit` / `Delete` | `GET`, `POST` | `/Hospitals/{Action}/{id?}` | Creates, updates, or deletes hospital and bed records | Admin Only (`[Authorize(Roles = "Admin")]`) |
| **BloodBanksController** | `Index` | `GET` | `/BloodBanks` | Displays blood banks and unit counts for all 8 blood groups | Public (`AllowAnonymous`) |
| **BloodBanksController** | `Create` / `Edit` / `Delete` | `GET`, `POST` | `/BloodBanks/{Action}/{id?}` | Manages blood bank facilities and blood stock quantities | Admin Only (`[Authorize(Roles = "Admin")]`) |
| **EmergencyResourcesController** | `Index` | `GET` | `/EmergencyResources` | Lists emergency resources, availability status, and contacts | Public (`AllowAnonymous`) |
| **EmergencyResourcesController** | `Create` / `Edit` / `Delete` | `GET`, `POST` | `/EmergencyResources/{Action}/{id?}` | Creates, updates, or removes emergency resource entries | Admin Only (`[Authorize(Roles = "Admin")]`) |
| **DoctorsController** | `Index` | `GET` | `/Doctors` | Lists doctors with specialization and schedule filtering | Public (`AllowAnonymous`) |
| **DoctorsController** | `Details` | `GET` | `/Doctors/Details/{id}` | Displays specialist credentials and consultation schedule | Public (`AllowAnonymous`) |
| **DoctorsController** | `Create` / `Edit` / `Delete` | `GET`, `POST` | `/Doctors/{Action}/{id?}` | Adds, updates, or removes doctor records | Admin Only (`[Authorize(Roles = "Admin")]`) |
| **AppointmentsController** | `Index` / `MyAppointments` | `GET` | `/Appointments` | Lists user's own appointments (or all appointments for Admin) | Authenticated (`[Authorize]`) |
| **AppointmentsController** | `Book` / `Create` | `GET`, `POST` | `/Appointments/Create` | Submits a new appointment booking request for a selected doctor | Authenticated (`[Authorize]`) |
| **AppointmentsController** | `UpdateStatus` / `Cancel` | `POST` | `/Appointments/{Action}/{id}` | Confirms/completes (Admin) or cancels (User/Admin) an appointment | Authenticated / Admin |

---

## 11. Authentication and Security

MediConnect enforces security controls provided by ASP.NET Core and ASP.NET Core Identity:

- **Password Hashing:** User passwords are never stored in plain text. ASP.NET Core Identity hashes passwords using PBKDF2 with HMAC-SHA256/SHA512 and per-user cryptographic salts before persistence.
- **Cookie Authentication:** Authenticated sessions use HTTP-only, secure authentication cookies managed by `IdentityConstants.ApplicationScheme`, mitigating cross-site scripting (XSS) cookie theft.
- **Role-Based Authorization:** Access to administrative endpoints (`Create`, `Edit`, `Delete`, and `AdminController`) is restricted via `[Authorize(Roles = "Admin")]`. Unauthorized requests are redirected to `/Account/AccessDenied`.
- **Account Lockout Protection:** Identity lockout policies temporarily lock user accounts after repeated failed login attempts to mitigate brute-force credential attacks.
- **Security Stamp Validation:** Changing passwords or critical account security attributes rotates the user's `SecurityStamp`, invalidating stale authentication cookies across active sessions.
- **CSRF Protection:** State-changing `POST` actions enforce anti-forgery token validation via `[ValidateAntiForgeryToken]` and Razor form tag helpers.
- **Input Validation:** Both server-side model validation (`ModelState.IsValid` with Data Annotations such as `[Required]`, `[StringLength]`, `[Range]`, `[EmailAddress]`) and client-side jQuery validation prevent malformed data submission.

---

## 12. Application Workflow

### User Workflow
1. **Browse Resources:** Visitors access the homepage and inspect public directories for Hospital Bed Availability, Blood Bank Stock, Emergency Resources, and Doctors.
2. **Register & Authenticate:** A visitor creates an account via `/Account/Register` (assigned the `User` role) and signs in via `/Account/Login`.
3. **Locate Specialist & Book Appointment:** The authenticated user selects a doctor from `/Doctors`, navigates to appointment booking, chooses a date/time slot, and submits the request.
4. **Track & Manage Bookings:** The user monitors appointment approval status (`Pending`, `Confirmed`, `Completed`, `Cancelled`) and updates personal details from their profile/appointments view.

### Admin Workflow
1. **Admin Authentication:** An administrator logs in using credentials associated with the `Admin` role.
2. **Dashboard Review:** The admin accesses `/Admin` to inspect total hospitals, available beds, blood stock summaries, emergency resources, and pending appointment requests.
3. **Resource Maintenance:** The admin adds new hospitals, updates available bed counts, adjusts blood unit quantities across the 8 blood groups, updates emergency resource statuses, and manages doctor listings.
4. **Appointment Processing:** The admin reviews incoming patient appointment requests and updates their status to `Confirmed`, `Completed`, or `Cancelled`.

---

## 13. Installation and Setup

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (LocalDB, SQL Server Express, SQL Server Developer Edition, or Azure SQL Database)
- Git CLI
- Visual Studio 2022, JetBrains Rider, or Visual Studio Code

### Step-by-Step Local Setup

1. **Clone the Repository**
   ```bash
   git clone https://github.com/Sweta-82/MediConnect.git
   cd MediConnect
   ```

2. **Restore NuGet Dependencies**
   ```bash
   dotnet restore
   ```

3. **Configure the Database Connection String**
   Update `appsettings.json` (or configure .NET User Secrets) with your local SQL Server instance:
   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\\mssqllocaldb;Database=MediConnectDb;Trusted_Connection=True;MultipleActiveResultSets=true"
   ```

4. **Apply Entity Framework Core Migrations**
   Ensure the `dotnet-ef` CLI tool is installed, then update the database schema:
   ```bash
   dotnet tool install --global dotnet-ef
   dotnet ef database update
   ```

5. **Run the Application**
   ```bash
   dotnet run
   ```
   Open a browser and navigate to `https://localhost:5001` or `http://localhost:5000` (exact ports are defined in `Properties/launchSettings.json`).

---

## 14. Environment Configuration

Sensitive configuration values must be supplied via environment variables or .NET User Secrets rather than committed to source control.

### Required Configuration Keys

| Key | Environment Variable Equivalent | Description |
| :--- | :--- | :--- |
| `ConnectionStrings:DefaultConnection` | `ConnectionStrings__DefaultConnection` | SQL Server / Azure SQL connection string |
| `ASPNETCORE_ENVIRONMENT` | `ASPNETCORE_ENVIRONMENT` | Runtime environment (`Development` or `Production`) |
| `ASPNETCORE_URLS` | `ASPNETCORE_URLS` | Listening URL and port (e.g., `http://+:8080` in container runtime) |

### Safe Configuration Example (`appsettings.json`)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=<SERVER_ADDRESS>;Database=<DATABASE_NAME>;User Id=<DB_USER>;Password=<DB_PASSWORD>;Encrypt=True;TrustServerCertificate=False;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

---

## 15. Docker and Deployment

MediConnect includes a `Dockerfile` configured for multi-stage container builds and cloud deployment.

### Container Build Architecture
1. **Build Stage (`mcr.microsoft.com/dotnet/sdk:8.0`):** Copies `MediConnect.csproj`, restores NuGet packages, copies source files, and compiles the application in `Release` configuration.
2. **Publish Stage:** Publishes trimmed application binaries without development artifacts.
3. **Runtime Stage (`mcr.microsoft.com/dotnet/aspnet:8.0`):** Copies published output into a lightweight ASP.NET Core runtime image and exposes port `8080`.

### Building and Running Locally with Docker

```bash
docker build -t mediconnect:latest .
docker run -d -p 8080:8080 \
  -e ASPNETCORE_ENVIRONMENT=Production \
  -e ConnectionStrings__DefaultConnection="Server=<SERVER_ADDRESS>;Database=<DATABASE_NAME>;User Id=<DB_USER>;Password=<DB_PASSWORD>;Encrypt=True;TrustServerCertificate=False;" \
  --name mediconnect-app \
  mediconnect:latest
```

### Cloud Deployment Architecture (Render + Azure SQL Database)
- **Application Hosting (Render):** Render builds the repository directly from the root `Dockerfile` on push to the `main` branch and serves HTTPS traffic at `https://mediconnect-0i15.onrender.com/`.
- **Database Hosting (Azure SQL Database):** Production relational data is persisted in a managed Azure SQL Database instance, connected securely via the `ConnectionStrings__DefaultConnection` environment variable configured in the Render dashboard.

---

## 16. Screenshots

> Note: Replace the placeholders below with captured application screenshots stored in a dedicated `docs/screenshots/` folder when updating repository media assets.

| Screen / Module | Description | Placeholder |
| :--- | :--- | :--- |
| **Homepage** | Main landing view introducing MediConnect services and quick navigation | `[Screenshot Placeholder: Homepage]` |
| **Login Page** | User authentication interface with validation and account lockout support | `[Screenshot Placeholder: Login Page]` |
| **Registration Page** | New user account registration form | `[Screenshot Placeholder: Registration Page]` |
| **User Dashboard / Profile** | Authenticated user profile and personal appointment overview | `[Screenshot Placeholder: User Dashboard]` |
| **Admin Dashboard** | Administrative summary of hospitals, beds, blood banks, doctors, and appointments | `[Screenshot Placeholder: Admin Dashboard]` |
| **Hospital Availability** | Hospital directory displaying total beds and real-time available beds | `[Screenshot Placeholder: Hospital Availability]` |
| **Blood Bank** | Blood bank inventory table across all eight ABO/Rh blood groups | `[Screenshot Placeholder: Blood Bank]` |
| **Emergency Resources** | Directory of ambulances, oxygen facilities, and emergency helplines | `[Screenshot Placeholder: Emergency Resources]` |
| **Doctors** | Searchable specialist directory with qualifications and consultation schedules | `[Screenshot Placeholder: Doctors]` |
| **Appointments** | Appointment booking interface and booking status tracking table | `[Screenshot Placeholder: Appointments]` |

---

## 17. Testing

The repository currently focuses on the core web application project (`MediConnect.csproj`) without a separate automated xUnit/NUnit test project included in the solution tree. Verification is performed through:

- **Manual Functional & End-to-End Testing:** Verifying registration, login, role-based route protection (`Admin` vs. `User`), CRUD operations across Hospitals, Blood Banks, Emergency Resources, and Doctors, and end-to-end appointment booking workflows.
- **Schema & Migration Verification:** Validating Entity Framework Core migrations and database seeding (`DbInitializer`) against local SQL Server and production Azure SQL environments.
- **Container Build Verification:** Validating clean compilation and startup via `docker build` and Render deployment pipelines.

---

## 18. Future Scope

The following enhancements represent planned architectural and functional extensions beyond the current implementation:

- **Real-Time Hospital & Blood Bank Integration:** Expose authenticated REST APIs or webhook endpoints allowing hospital management systems (HMS) to push automated bed and blood unit updates in real time.
- **Automated Emergency Notifications:** Integrate SMS and email notification services (e.g., Twilio, SendGrid) for appointment confirmations and urgent blood shortage alerts.
- **Enhanced Appointment Scheduling:** Add conflict detection for overlapping time slots, doctor calendar blocking, and automated appointment reminders.
- **Geolocation and Distance Filtering:** Integrate mapping APIs to sort hospitals, blood banks, and emergency resources by proximity to the user's location.
- **Analytics and Reporting Module:** Provide downloadable CSV/PDF utilization reports on bed occupancy trends and regional blood group demand for administrators.
- **Automated Test Suite:** Introduce an xUnit integration and unit test project using EF Core InMemory/Testcontainers to automate controller and authorization testing in CI/CD pipelines.

---

## 19. Conclusion

MediConnect provides a structured, secure, and extensible foundation for healthcare resource discovery and coordination. Built with ASP.NET Core MVC, Entity Framework Core, and ASP.NET Core Identity, the platform consolidates hospital bed availability, blood bank inventory, emergency services, doctor directories, and appointment workflows into a single cohesive web application ready for local or containerized cloud deployment.

---

