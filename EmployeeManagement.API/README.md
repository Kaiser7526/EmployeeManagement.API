# Employee Management API

A clean and scalable ASP.NET Core Web API built to demonstrate real-world backend development practices.

This project implements CRUD operations with pagination, sorting, filtering, validation, and centralized exception handling.

---

## 🚀 Features

- Create, Read, Update, Delete (CRUD) operations
- Pagination for large datasets
- Dynamic sorting
- Flexible filtering
- DTO-based request & response handling
- Model validation using data annotations
- Centralized exception handling middleware
- Entity Framework Core (Code First)

---

## 🛠 Tech Stack

- ASP.NET Core Web API (.NET 8)
- Entity Framework Core
- SQL Server
- Swagger / OpenAPI
- LINQ
- Dependency Injection

---

## 📁 Project Structure
EmployeeManagement.API
│
├── Controllers # API endpoints
├── Services # Business logic
├── Models # Entity models
├── DTOs # Data Transfer Objects
├── Helpers # Pagination, Sorting, Filtering
├── Middleware # Global exception handling
├── Data # DbContext
└── README.md


---

## 📌 API Endpoints

### Employees

| Method | Endpoint | Description |
|------|---------|------------|
| GET | `/api/employees` | Get employees (pagination, sorting, filtering) |
| GET | `/api/employees/{id}` | Get employee by ID |
| POST | `/api/employees` | Create new employee |
| PUT | `/api/employees/{id}` | Update employee |
| DELETE | `/api/employees/{id}` | Delete employee |

---

## 🔎 Query Parameters

### Pagination
?pageNumber=1&pageSize=10

### Sorting
?sortBy=salary&sortOrder=desc

### Filtering
?department=IT
&isActive=true
&minSalary=30000
&maxSalary=80000
&search=kaiser

All parameters are optional and composable.

---

## 🧪 Validation & Error Handling

- Model validation using data annotations
- Automatic 400 responses via `[ApiController]`
- Centralized exception handling using custom middleware
- Consistent JSON error responses

---

## ▶️ How to Run the Project

1. Clone the repository
2. Open solution in Visual Studio
3. Update connection string in `appsettings.json`
4. Run migrations:
   Add-Migration InitialCreate
   Update-Database

5. Run the project
6. Open Swagger/Postman:
	https://localhost:<port>/swagger


---

## 💡 Design Principles Followed

- Clean Architecture
- Separation of Concerns
- Dependency Injection
- Async/Await for database operations
- Secure API design using DTOs

---

## 👤 Author

**Kaiser Zahoor**  
.NET Developer  

---

## 📄 License

This project is for learning and demonstration purposes.
