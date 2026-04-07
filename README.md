# LeaveFlow — Employee Leave Management System

This is the backend API for **LeaveFlow**, an employee leave management system.  
It provides endpoints to create, read, update, delete, approve, and reject leave requests. Built with **ASP.NET Core 8** and **Entity Framework Core**.

---

## Quick Start

### Prerequisites
### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
- SQL Server / LocalDB
- (Optional) [Postman](https://www.postman.com/) or any REST client

### 1. Clone the repository
git clone [https://github.com/BeckhamBkm/EmployeeLeaveManagementBackend]
cd leavemanagement

### 2. Start the backend
cd backend
dotnet restore
dotnet ef database update
dotnet run

Backend runs on:
https://localhost:7261

## Backend API

Base URL:
https://localhost:7261

### API Endpoints

| Method | Endpoint                          | Description              |
|--------|----------------------------------|--------------------------|
| GET    | /LeaveRequests                   | Get all leave requests   |
| GET    | /LeaveRequests/{id}              | Get a single request     |
| POST   | /LeaveRequests                   | Create a new request     |
| PUT    | /LeaveRequests/{id}              | Update a request         |
| DELETE | /LeaveRequests/{id}              | Delete a request         |
| PATCH  | /LeaveRequests/{id}/approve      | Approve a request        |
| PATCH  | /LeaveRequests/{id}/reject       | Reject a request         |

---

## Data Model (Example)

{
  "id": 1,
  "employeeId": "1",
  "employeeName": "Joao Cancelo",
  "department": "Finance",
  "leaveType": "Annual",
  "startDate": "2025-06-01",
  "endDate": "2025-06-05",
  "reason": "Family vacation",
  "status": "Pending",
  "createdAt": "2025-05-15T08:00:00Z",
  "updatedAt": null,
  "approvedBy": null,
  "comments": null
}


## Project Structure
EmployeeLeaveManagementSystem/
├── Controllers/
│   └── LeaveRequestsController.cs
├── Data/
│   ├── ApplicationDbContext.cs
│   └── Migrations/
├── Models/
│   └── LeaveRequest.cs
├── Services/
│   └── LeaveRequestService.cs
├── Program.cs
├── appsettings.json
└── EmployeeLeaveManagementSystem.csproj

---

## Configuratio
## 🔒 CORS Configuration (.NET)

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigin", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

---

## Future Improvements

- Authentication & Authorization (JWT)
- Role-based access (Admin vs Employee)
- Email notifications
- File attachments (e.g., medical documents)
- Analytics dashboard

---

## Author

Bokang Modise  
Full-Stack Developer (C#, .NET, Angular)

---

## License

MIT License
