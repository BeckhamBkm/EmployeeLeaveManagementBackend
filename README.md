# LeaveFlow — Employee Leave Management System

A system for managing employee leave requests, connected to an ASP.NET Core Web API backend.

Built as part of my exploration of full-stack development using Angular and .NET.

---

## Quick Start

### Prerequisites
- Node.js v18+ (v22 recommended)
- npm v9+
- Angular CLI v18
- .NET 8 SDK

### 1. Clone the repository
git clone https://github.com/BeckhamBkm/EmployeeLeaveManagement.git
cd leavemanagement

### 2. Start the backend
cd backend
dotnet restore
dotnet ef database update
dotnet run

Backend runs on:
https://localhost:7261

### 3. Start the frontend
cd frontend
npm install
ng serve

Open in browser:
http://localhost:4200

---

## Backend API

Base URL:
https://localhost:7261

Configured in:
src/environments/environment.ts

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

**LeaveType values:** Annual | Sick | Family Responsibility  
**Status values:** Pending | Approved | Rejected

---

## Features

- **Dashboard**: Displays total requests, pending/approved/rejected counts, and recent activity
- **Leave List**: Search, filter, sort, and paginate leave requests with delete functionality
- **Create Request**: Form with validation and automatic working-days calculation
- **Edit Request**: Pre-filled form with ability to update status and admin fields
- **Detail View**: Full request details with approve/reject actions and comments
- **Responsive UI**: Mobile-friendly layout with sidebar navigation

---

## Project Structure

src/
├── app/
│   ├── components/
│   │   ├── dashboard/
│   │   ├── leave-list/
│   │   ├── leave-form/
│   │   ├── leave-detail/
│   │   └── navbar/
│   ├── models/
│   │   └── leave-request.model.ts
│   ├── services/
│   │   └── leave-request.service.ts
│   ├── app.routes.ts
│   ├── app.config.ts
│   └── app.component.ts
├── environments/
│   └── environment.ts
├── styles.scss
├── main.ts
└── index.html

---

## Configuration

Update the API URL in:

src/environments/environment.ts

export const environment = {
  production: false,
  apiUrl: 'https://localhost:7261'
};

---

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