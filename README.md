# Employee Portal

ASP.NET Core web application for internal employee management: leave requests, leave summaries, HR approval workflow, and role-based dashboards (Employee, HR, Admin).

## Tech stack

- **.NET** (ASP.NET Core MVC)
- **Entity Framework Core** (SQL Server / SQLite)
- **ASP.NET Core Identity** (authentication, roles: Employee, HR, Admin)
- **Razor views** with a dark-themed dashboard layout and sidebar navigation

## Solution structure

| Project | Description |
|--------|-------------|
| **EmployeePortal.Web** | MVC web app: controllers, views, Identity UI, startup. |
| **EmployeePortal.Web.ViewModels** | View models for leave requests, dashboard, filters, etc. |
| **EmployeePortal.Services.Data** | Business logic: `LeaveRequestService`, `LeaveSummaryService`. |
| **EmployeePortal.Data** | EF Core DbContext, repositories, migrations. |
| **EmployeePortal.Data.Models** | Domain models (optional/merged with Data in some setups). |

## Main features

### Employees

- **Dashboard** – remaining annual leave, quick links to leave and summary.
- **My leave requests** – list own requests (all statuses), create new, cancel (pending/approved).
- **Leave summary** – total/used days per leave type and year (current and previous).
- **Create request** – choose leave type, start/end date; validation for overlap and available days.

### HR / Admin

- **HR dashboard** – pending count, on-leave-today count, latest pending requests with “Review” link.
- **Pending requests** – filterable list (employee name, leave type, date range); approve or reject with optional comment.
- **Request details** – single request view with Approve/Reject actions.
- **Currently on leave** – list of employees on leave on a chosen date (default: today).

### Leave logic

- **Summaries** – per user, year and leave type; created on demand when viewing leave or on approve (no login-time creation).
- **Proportional days** – for partial year (hire/leave date); full year uses `DefaultDaysPerYear` of the leave type.
- **Carryover** – only for types with `CountsTowardAnnualLeave`; max 5 days from previous year. Other types (e.g. maternity) have no 5-day cap.
- **Approval** – ensures summary exists, checks available days, then increments `UsedDays` and sets status to Approved.

## Roles

- **Employee** – submit and cancel own leave requests; view own summary and dashboard.
- **HR** – same as Employee plus: view all pending requests, approve/reject, view “currently on leave,” filter pending by name/type/date.
- **Admin** – same as HR (intended future: manage roles, e.g. Employee ↔ HR, and manage leave types).

## How to run

1. Set the startup project to **EmployeePortal.Web**.
2. Configure connection string (e.g. in `appsettings.json` or User Secrets) for SQL Server or SQLite.
3. Apply migrations: `dotnet ef database update` (from the Data project or solution root, depending on your setup).
4. Run the app and open the URL in the browser. Use Register/Login; assign roles (HR, Admin) via your chosen mechanism (e.g. seed data or admin UI when implemented).

## Key services (usage summary)

### LeaveRequestService

- **ApproveAsync** – HR approves pending request; ensures summary, checks days, increments UsedDays.
- **CancelAsync** – Employee cancels own Pending/Approved request; if Approved, decrements UsedDays.
- **GetCreateLeaveRequestAsync** – Data for “New request” form and HR leave-type dropdown.
- **GetAllRequestsAsync(userId)** – All requests for one employee (for “My requests”).
- **RejectAsync** – HR rejects pending request and saves comment.
- **EditLeaveRequestAsync** – Employee edits pending request (overlap and available days checked).
- **CreateLeaveRequestAsync** – Create new Pending request with validations.
- **GetAllPendingRequestsAsync()** – All Pending requests (for HR dashboard count and “latest N”).
- **GetByIdAsync(id)** – Single request for HR Details screen.
- **GetCurrentlyOnLeaveAsync(date)** – Employees on leave on that date (for HR “Currently on leave” and dashboard).
- **GetPendingForHrAsync(filter)** – Filtered Pending list for HR Pending page (name, type, from/to date).

### LeaveSummaryService

- **EnsureSummaryForUserYearAndTypeAsync** – One summary per user/year/type; proportional days and carryover when creating.
- **EnsureSummariesForUserAndYearAsync** – Summaries for all active leave types for user/year; skips years before hire.
- **EnsureSummariesForYearForAllEmployeesAsync** – For all active employees for a year (e.g. yearly background job).
- **EnsureYearlySummariesAsync** – Wrapper for current year (backward compatibility).
- **GetSummariesForUserAsync** – All summaries for a user (Summary view and dashboard remaining days).

## License

Private / internal use as applicable.
