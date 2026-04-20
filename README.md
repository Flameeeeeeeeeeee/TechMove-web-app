# TechMoveWebApp

TechMoveWebApp is an ASP.NET Core MVC web application developed for a university project.  
The system simulates a logistics business environment where internal staff manage clients, contracts, and service requests.

The application includes authentication, role-based access, file uploads, business workflow rules, currency conversion through an consumption of an external API, unit testing, and automated GitHub Actions testing.
Youtube Demo: https://youtu.be/pLkAHWtbayc?si=G8Vb5M4oJ_m5f__G
---

# Features

## Authentication & Roles
- ASP.NET Core Identity login system
- Role-based access control
- Admin users
- Staff users
- Client accounts

## Client Management
- Create and manage client records
- Store client contact details and region

## Contract Management
- Staff can create contracts linked to clients
- Contracts begin with **Draft** status
- Contract statuses:
  - Draft
  - Active
  - On Hold
  - Expired
- Upload signed agreement PDFs
- Download uploaded agreements
- Unique file naming using GUID to prevent overwrites

## Service Request Workflow
- Staff create service requests linked to active contracts
- Requests blocked for invalid contracts
- Request statuses:
  - Pending
  - In Progress
  - Completed

## Currency API Integration
- External exchange rate API consumed using `HttpClient`
- Converts USD amounts to ZAR automatically
- Stores:
  - Foreign Amount
  - Exchange Rate
  - Local Cost

## Search / Filter (LINQ)
Admins and staff can filter contracts using LINQ by:
- Date range
- Status

## Getting Started & Testing

The application includes pre-seeded data so core business workflows can be tested immediately.

### Default Administrative Access

**Email:** admin@techmove.com  
**Password:** AdminPassword123!

### Recommended Testing Workflow

1. **Log in as Administrator**  
   Use the admin credentials above to access the system.

2. **Create Test Data**  
   From the admin dashboard:
   - Create a new **Client**
   - Create a new **Staff** account

3. **Log in as Staff**  
   Log out of the admin account and sign in using the newly created staff credentials.

4. **Create a Contract**  
   Navigate to the Contracts section and create a new contract linked to the client created earlier.  
   Set the contract status to **Active**.

5. **Create a Service Request**  
   Once the contract is active, create a Service Request linked to that contract to verify workflow rules and system integration.

### What This Tests

- Role-based login and access control  
- Admin user management features  
- Client creation functionality  
- Contract creation and status validation  
- Service request workflow restrictions  
- End-to-end business process flow

## Testing
Separate xUnit test project includes:

- Currency calculation tests
- File validation tests
- Edge case tests

## Unit Test Results

![Unit Tests Passing](images/unit-tests.png)

## GitHub Actions CI
Automated workflow:
- Restore packages
- Build solution
- Run unit tests on push

---

# Technologies Used

- ASP.NET Core MVC
- C#
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- Bootstrap 5
- xUnit
- GitHub Actions

---

# Project Structure

```text
TechMoveWebApp/
│── bin/
│── Controllers/
│── Data/
│── DTOs/
│── Migrations/
│── Models/
│── obj/
│── Properties/
│── Services/
│── Views/
│── wwwroot/
│── appsettings.Development.json
│── appsettings.json
│── Program.cs
│── TechMoveWebApp.csproj
│── TechMoveWebApp.csproj.user

TechMoveWebApp.Tests/

