# Employee Access Portal

A web-based Employee Management System built using **ASP.NET Web Forms (VB.NET)**, **SQL Server**, **ADO.NET**, **jQuery**, and **Bootstrap 5**.

The application provides secure login and complete employee management with search, pagination, sorting, validation, and exception logging.

---

## Technologies Used

- ASP.NET Web Forms
- VB.NET
- SQL Server
- ADO.NET
- jQuery
- Bootstrap 5
- NLog (Exception Logging)

---

## Features

### Authentication

- User Login
- User Logout
- Session Management
- Unauthorized user redirection

---

### Employee Management (CRUD)

- Add Employee
- Edit Employee
- Delete Employee
- View Employee List

---

### Search

- Live Search
- Search by:
  - Full Name
  - Email
  - Department
  - Job Title
- Debounce implemented to reduce unnecessary API calls

---

### Sorting

Supports ascending and descending sorting on:

- Employee ID
- Full Name
- Email
- Department
- Job Title
- Date Joined

Visual sorting indicators are shown on column headers.

---

### Pagination

Server-side pagination implemented.

Features:

- Previous / Next buttons
- Page numbers
- Dynamic page size

Available page sizes:

- 5
- 10
- 25
- 50

Also displays:

```
Showing X to Y of Z employees
```

---

### Validation

Client-side validation using JavaScript.

Validations include:

- Required fields
- Email format
- Duplicate Email check before Save
- Maximum character limits

---

### UI Features

- Bootstrap Responsive Design
- Modal Popup for Add/Edit
- Delete Confirmation Modal
- Loading Spinner while fetching data
- Error Message Display
- Hover Sort Icons

---

### Security

- Session Validation
- HTML Encoding to prevent XSS
- Parameterized SQL Queries
- SQL Injection Prevention

---

### Exception Logging

Implemented using **NLog**.

Logged Information:

- Exception Message
- Stack Trace
- Date & Time

Logs are stored inside:

```
Logs/
```

Example:

```
Logs/log-2026-08-03.txt
```

---

## Project Structure

```
Employee Access Portal
│
├── App_Code
│   ├── DAL
│   ├── Models
│
├── Pages
│   ├── Login.aspx
│   ├── EmployeeList.aspx
│   ├── Logout.aspx
│
├── Handlers
│   ├── SearchEmployees.ashx
│   ├── SaveEmployee.ashx
│   ├── UpdateEmployee.ashx
│   ├── DeleteEmployee.ashx
│   ├── GetEmployee.ashx
│
├── Logs
│
├── NLog.config
│
└── Web.config
```

---

## Database

SQL Server Database

### Employee Table

Contains:

- EmployeeID
- FullName
- Email
- Department
- JobTitle
- DateJoined

---

### Users Table

Used for Login Authentication.

---

## Running the Project

### Step 1

Clone the repository.

```
git clone <repository-url>
```

### Step 2

Open the solution in Visual Studio.

### Step 3

Restore NuGet Packages.

### Step 4

Update the SQL Server connection string inside:

```
Web.config
```

### Step 5

Run the SQL scripts to create:

- Users Table
- Employees Table

### Step 6

Run the application.

---

## Future Improvements

- JWT Authentication
- Role Based Authorization
- Export to Excel
- Import from Excel
- Email Notifications
- Audit Logs
- Unit Testing
- Repository Pattern
- Entity Framework Migration
- Dashboard with Charts

---

## Screenshots

You can add screenshots here.

Example:

```
Login Page

Employee List

Add Employee

Edit Employee
```

---

## Author

**Harsh Kandu**

```
ASP.NET Web Forms | VB.NET | SQL Server | ADO.NET
```
