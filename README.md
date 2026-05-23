# Employee Leave Management Module

This is a full-stack Employee Leave Management application built with ASP.NET Core Razor Pages and PostgreSQL.

## Features Implemented
- **Secure Mock Authentication:** Login tracking for Employee (Alice) and Manager (Bob)[cite: 1].
- **Dynamic Leave Balances:** Displays entitlement breakdown by leave type (Annual, Sick, Unpaid)[cite: 1].
- **Conflict Validation Engine:** Prevents overlapping approved or pending leave requests[cite: 1].
- **Transactional Approvals:** Processing changes requests and updates balances inside an atomic database transaction[cite: 1].
- **Lightweight Export:** Generates custom real-time comma-separated report downloads (CSV)[cite: 1].

## Prerequisites
- .NET 8.0 SDK / Visual Studio 2026
- PostgreSQL Server instance running locally

## How to Setup and Run
1. Open the project solution (`LeaveManagement.sln`) inside Visual Studio 2026.
2. Open `appsettings.json` and update the connection string with your local PostgreSQL credentials:
```json
   "ConnectionStrings": {
     "DefaultConnection": "Host=localhost;Database=LeaveManagementDB;Username=your_username;Password=your_password"
   }
