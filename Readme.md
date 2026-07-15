# Smart Society Management System

A full-stack, role-based residential society management web application built with **ASP.NET Core MVC (.NET 8)**, **Entity Framework Core**, and **SQL Server**. The system supports three distinct user roles — **Admin**, **Resident**, and **Security Staff** — each with a tailored dashboard and access permissions.

---

## Features

### Authentication & Security
- Session-based login/logout with hashed passwords (`PasswordHasher<T>`)
- Forgot Password / Reset Password flow with expiring, single-use tokens
- Role-based access control enforced at both UI and controller level
- Custom `[AuthorizeSession]` action filter supporting role restrictions

### Admin Module
- Live Dashboard with real-time counts (Residents, Flats, Visitors, Pending Complaints, Monthly Maintenance Collected, Recent Notices)
- Flat Management (full CRUD)
- Resident Management (full CRUD) with optional login provisioning for residents
- Visitor Management with Approve / Reject / Exit workflow
- Complaint Management with status workflow (Pending → In Progress → Resolved) and staff assignment
- Notice Board (Add / Edit / Delete / View, with Urgent priority flag)
- Event Booking with Approve / Reject workflow (Clubhouse / Hall)
- Maintenance Billing with Paid/Pending tracking and downloadable PDF receipts
- Reports module — export Resident, Visitor, Complaint, and Maintenance data to **PDF** and **Excel**
- User Profile management with picture upload and password change

### Resident Module
- Personal dashboard showing own flat details, maintenance dues, and recent notices
- Raise and track own complaints
- Request and track own facility bookings
- View society notices (read-only)

### Security Staff Module
- Focused dashboard for visitor entry/exit management
- Approve, reject, and log visitor exits

---

## Tech Stack

**Backend:** ASP.NET Core MVC (.NET 8), C#, Entity Framework Core (Code First)
**Frontend:** Razor Views, Bootstrap 5, Font Awesome, jQuery
**Database:** SQL Server (Developer Edition)
**Architecture:** Clean Architecture, Repository Pattern, Dependency Injection, Async/Await
**Libraries:** QuestPDF (PDF generation), ClosedXML (Excel export)

---

## Project Structure

```
SmartSocietyManagementSystem
│
├── Controllers/        MVC Controllers (one per module)
├── Models/              EF Core entity classes
├── ViewModels/          Form-specific data-transfer classes
├── Views/                Razor views, organized by controller
├── Data/                 ApplicationDbContext (EF Core)
├── Repositories/         Data access implementations
├── Interfaces/           Repository contracts
├── Helpers/               Password hashing, PDF/Excel generation
├── Filters/               Custom AuthorizeSession action filter
├── Migrations/           EF Core migration history
├── wwwroot/               Static files (CSS, JS, uploaded images)
├── Program.cs             Application entry point & service registration
└── appsettings.json      Configuration (connection strings, etc.)
```

---

## Database Schema

| Table | Purpose |
|---|---|
| `Roles` | Admin / Resident / Security role definitions |
| `Users` | Login accounts (linked to a Role) |
| `Flats` | Flat/unit inventory |
| `Residents` | Resident records (optionally linked to a User account) |
| `Visitors` | Visitor logs with approval workflow |
| `Complaints` | Resident complaints with status workflow |
| `Notices` | Society announcements |
| `Bookings` | Facility booking requests |
| `MaintenancePayments` | Maintenance billing records |

Relationships are enforced via foreign keys with appropriate cascade rules, and seed data populates the initial Roles and a default Admin account.

---

## Getting Started

### Prerequisites
- .NET 8 SDK
- SQL Server (Developer Edition or equivalent)
- SQL Server Management Studio (optional, for inspecting the database)

### Setup

1. Clone/copy the project and open it in your editor of choice.

2. Update the connection string in `appsettings.json` to match your SQL Server instance:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=YOUR_SERVER;Database=SmartSocietyDB;Trusted_Connection=True;TrustServerCertificate=True"
   }
   ```

3. Apply migrations to create the database:
   ```bash
   dotnet ef database update
   ```

4. Run the application:
   ```bash
   dotnet run
   ```

5. Open a browser to the URL shown in the terminal (e.g., `http://localhost:5279`).

### Default Login

| Role | Email | Password |
|---|---|---|
| Admin | admin@smartsociety.com | Admin@123 |

Resident and Security accounts are created by the Admin through the application (Residents via the "Create Login" option when adding a resident; Security accounts currently require a direct database insert — see project notes).

---

## Known Limitations / Future Enhancements

- Password reset links are displayed on-screen for demo purposes rather than emailed (no external email service is configured)
- Security Staff account creation does not yet have a dedicated Admin UI
- Complaint "Assigned To" is a free-text field rather than a linked Staff record — a full Staff module with its own login/portal is a natural next step
- No automated test suite yet
- Bulk maintenance bill generation (billing all residents at once) is not implemented — bills are generated one at a time

---

## License

This is a personal learning/portfolio project.