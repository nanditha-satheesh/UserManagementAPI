# User Management API

A production-ready RESTful API built with **ASP.NET Core 10 (LTS)** for managing user data with complete CRUD operations, validation, middleware, and OpenAPI documentation.

---

## 📋 Project Overview

This project demonstrates a well-structured, beginner-friendly ASP.NET Core Web API that follows industry best practices. It includes:

- **Full CRUD Operations** for user management
- **Data Validation** using Data Annotations
- **Dependency Injection** with service layer architecture
- **Custom Middleware** for logging and exception handling
- **Swagger UI + Scalar/OpenAPI** documentation for easy API testing
- **Async/Await** patterns for optimal performance
- **Proper HTTP Status Codes** (200, 201, 400, 404, 500)

---

## ✨ Features

✅ **RESTful API Design** - Clean, intuitive endpoints following REST conventions  
✅ **Service Layer Pattern** - Separation of concerns with IUserService interface  
✅ **In-Memory Data Storage** - Simple List-based storage for development/demo  
✅ **Model Validation** - Required fields, email format, age range validation  
✅ **Global Exception Handling** - Consistent error responses across all endpoints  
✅ **Request/Response Logging** - Track all API calls with execution time  
✅ **CORS Support** - Ready for frontend integration  
✅ **Swagger UI** - Industry-standard interactive API documentation and testing
✅ **Scalar UI** - Modern OpenAPI documentation and testing alternative
✅ **Thread-Safe Operations** - Concurrent request handling  
✅ **Production-Ready Code** - Comments, logging, and best practices  

---

## 🛠️ Technologies Used

- **.NET 10 (LTS)** - Latest long-term support version
- **ASP.NET Core Web API** - Framework for building HTTP services
- **C# 13** - Latest C# language features
- **Swagger UI** and **Scalar UI** - Interactive API documentation tools
- **OpenAPI** - API specification standard
- **Data Annotations** - Model validation attributes
- **Dependency Injection** - Built-in DI container
- **Async/Await** - Asynchronous programming patterns

---

## 📁 Project Structure

```
UserManagementAPI/
│
├── Controllers/
│   └── UsersController.cs          # API endpoints for user operations
│
├── Models/
│   └── User.cs                      # User entity with validation
│
├── Services/
│   ├── IUserService.cs              # Service interface
│   └── UserService.cs               # Service implementation
│
├── Middleware/
│   ├── LoggingMiddleware.cs         # Request/response logging
│   └── ExceptionMiddleware.cs       # Global error handling
│
├── Program.cs                       # Application configuration & startup
├── appsettings.json                 # Configuration settings
├── UserManagementAPI.csproj         # Project file
└── README.md                        # This file
```

---

## 🚀 Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) installed
- Code editor (Visual Studio 2022, VS Code, or Rider)
- Git (for version control)

### Installation & Running

1. **Clone or download the project**

```bash
git clone https://github.com/nanditha-satheesh/UserManagementAPI.git
cd UserManagementAPI
```

2. **Restore dependencies**

```bash
dotnet restore
```

3. **Build the project**

```bash
dotnet build
```

4. **Run the application**

```bash
dotnet run
```

5. **Access the API**

- **Swagger UI**: https://localhost:7204/swagger
- **Scalar UI**: https://localhost:7204/scalar/v1
- **OpenAPI Spec**: https://localhost:7204/openapi/v1.json
- **Base API URL**: https://localhost:7204/api/users

---

## 📡 API Endpoints

### Base URL: `/api/users`

| Method | Endpoint | Description | Status Codes |
|--------|----------|-------------|--------------|
| GET | `/api/users` | Get all users | 200 OK |
| GET | `/api/users/{id}` | Get user by ID | 200 OK, 404 Not Found |
| POST | `/api/users` | Create new user | 201 Created, 400 Bad Request |
| PUT | `/api/users/{id}` | Update user | 200 OK, 400 Bad Request, 404 Not Found |
| DELETE | `/api/users/{id}` | Delete user | 200 OK, 404 Not Found |

---

## 📝 Sample API Requests

### 1. GET All Users

```http
GET https://localhost:7XXX/api/users
```

**Response (200 OK):**
```json
[
  {
    "id": 1,
    "name": "John Doe",
    "email": "john.doe@example.com",
    "age": 30
  },
  {
    "id": 2,
    "name": "Jane Smith",
    "email": "jane.smith@example.com",
    "age": 25
  }
]
```

---

### 2. GET User by ID

```http
GET https://localhost:7XXX/api/users/1
```

**Response (200 OK):**
```json
{
  "id": 1,
  "name": "John Doe",
  "email": "john.doe@example.com",
  "age": 30
}
```

**Response (404 Not Found):**
```json
{
  "message": "User with ID 99 not found"
}
```

---

### 3. POST Create User

```http
POST https://localhost:7XXX/api/users
Content-Type: application/json

{
  "name": "Alice Williams",
  "email": "alice.williams@example.com",
  "age": 28
}
```

**Response (201 Created):**
```json
{
  "id": 4,
  "name": "Alice Williams",
  "email": "alice.williams@example.com",
  "age": 28
}
```

**Response (400 Bad Request - Validation Error):**
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Email": [
      "Invalid email format"
    ],
    "Age": [
      "Age must be between 1 and 150"
    ]
  }
}
```

---

### 4. PUT Update User

```http
PUT https://localhost:7XXX/api/users/1
Content-Type: application/json

{
  "id": 1,
  "name": "John Updated",
  "email": "john.updated@example.com",
  "age": 31
}
```

**Response (200 OK):**
```json
{
  "id": 1,
  "name": "John Updated",
  "email": "john.updated@example.com",
  "age": 31
}
```

---

### 5. DELETE User

```http
DELETE https://localhost:7XXX/api/users/1
```

**Response (200 OK):**
```json
{
  "message": "User deleted successfully"
}
```

---

## ✅ Data Validation Rules

The `User` model includes the following validation:

| Field | Validation Rules |
|-------|-----------------|
| **Name** | Required, 2-100 characters |
| **Email** | Required, valid email format, max 150 characters |
| **Age** | Required, between 1 and 150 |

---

## 🔍 Middleware Logging Examples

The API includes custom logging middleware that tracks all requests:

### Console Output Example:

```
[2024-01-15 10:30:45] INFO: Incoming Request: GET /api/users from 127.0.0.1
[2024-01-15 10:30:45] INFO: Fetching all users
[2024-01-15 10:30:45] INFO: Completed Request: GET /api/users - Status: 200 - Duration: 12ms

[2024-01-15 10:31:02] INFO: Incoming Request: POST /api/users from 127.0.0.1
[2024-01-15 10:31:02] INFO: Creating new user: Alice Williams
[2024-01-15 10:31:02] INFO: User created successfully with ID: 4
[2024-01-15 10:31:02] INFO: Completed Request: POST /api/users - Status: 201 - Duration: 8ms
```

---

## 🧪 Testing with Swagger

1. **Start the application** using `dotnet run`
2. **Open browser** and navigate to: https://localhost:7204/swagger (Swagger UI) or https://localhost:7204/scalar/v1 (Scalar UI)
3. **Try out endpoints** using the interactive UI:
   - Click on any endpoint (GET, POST, PUT, DELETE)
   - Click "Try it out"
   - Enter parameters or request body
   - Click "Execute"
   - View the response

### Swagger UI Features:
- ✅ Interactive testing of all endpoints
- ✅ Auto-generated request/response examples
- ✅ Schema documentation for models
- ✅ Try out validation scenarios
- ✅ Download OpenAPI specification

---

## 🤖 GitHub Copilot Usage Examples

This project was developed with assistance from **GitHub Copilot**, demonstrating how AI can accelerate development:

### 1. CRUD Method Generation
**Prompt**: "Generate async CRUD methods for UserService"  
**Copilot helped with**: Complete implementation of GetAllUsersAsync, CreateUserAsync, UpdateUserAsync, and DeleteUserAsync with proper async/await patterns.

### 2. Validation Attributes
**Prompt**: "Add data annotations for email and age validation"  
**Copilot suggested**: EmailAddress attribute, Range attribute, and proper error messages.

### 3. Middleware Pattern
**Prompt**: "Create custom logging middleware"  
**Copilot generated**: Complete middleware class with RequestDelegate pattern, async InvokeAsync method, and extension method for registration.

### 4. Exception Handling
**Prompt**: "Implement global exception handler middleware"  
**Copilot provided**: Try-catch pattern, JSON error responses, and environment-aware error details.

### 5. Controller Actions
**Prompt**: "Generate REST API controller with proper status codes"  
**Copilot created**: All CRUD actions with correct HTTP verbs, status codes, and ActionResult types.

### 6. Debugging Support
**Copilot assisted with**:
- Suggesting thread-safe operations for in-memory storage
- Recommending proper HTTP status codes for different scenarios
- Identifying missing null checks and validation

---

## 📤 GitHub Submission Instructions

### 1. Initialize Git Repository

```bash
# Navigate to project directory
cd UserManagementAPI

# Initialize git
git init

# Add all files
git add .

# Commit changes
git commit -m "Initial commit: Complete User Management API with CRUD operations"
```

### 2. Create GitHub Repository

1. Go to [GitHub.com](https://github.com)
2. Click the **"+"** icon → **"New repository"**
3. Name: `UserManagementAPI`
4. Description: `ASP.NET Core 10 REST API for user management`
5. Choose **Public** repository
6. **DO NOT** initialize with README (we already have one)
7. Click **"Create repository"**

### 3. Push Code to GitHub

```bash
# Add remote repository
git remote add origin https://github.com/nanditha-satheesh/UserManagementAPI.git

# Rename branch to main (if needed)
git branch -M main

# Push code
git push -u origin main
```

### 4. Verify Upload

1. Refresh your GitHub repository page
2. Verify all files are present
3. Check that README.md displays properly
4. Add topics/tags: `aspnet-core`, `web-api`, `csharp`, `dotnet`, `rest-api`

---

## 📋 Assignment Submission Checklist

Before submitting your assignment, verify:

- ✅ All CRUD operations work correctly (GET, POST, PUT, DELETE)
- ✅ Data validation is implemented and tested
- ✅ Swagger UI is accessible and functional
- ✅ Middleware logs appear in console
- ✅ Proper HTTP status codes are returned
- ✅ Service layer with dependency injection is implemented
- ✅ Code includes clear comments
- ✅ README.md is complete and professional
- ✅ Project builds without errors (`dotnet build`)
- ✅ Project runs successfully (`dotnet run`)
- ✅ All template files (WeatherForecast) removed
- ✅ Code pushed to GitHub public repository
- ✅ Repository URL submitted for grading

---

## 🔧 Troubleshooting

### Port Already in Use
If you get a port conflict error, modify `Properties/launchSettings.json` to use different ports.

### Swagger UI Not Loading
Ensure you're running in Development mode. Check `launchSettings.json` has `"ASPNETCORE_ENVIRONMENT": "Development"`.

### Build Errors
Run `dotnet restore` to ensure all packages are installed.

### Cannot Connect to API
Check the console output for the actual HTTPS port being used.

---

## 📚 Learning Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [REST API Best Practices](https://restfulapi.net/)
- [Swagger/OpenAPI](https://swagger.io/specification/)
- [Dependency Injection in .NET](https://docs.microsoft.com/dotnet/core/extensions/dependency-injection)

---

## 👨‍💻 Development

**Created with**:
- ASP.NET Core 10 (LTS)
- GitHub Copilot AI assistance
- Best practices and design patterns

**Perfect for**:
- Learning ASP.NET Core Web API
- Understanding REST API design
- Practicing CRUD operations
- Portfolio projects
- Academic assignments

---

## 📄 License

This project is created for educational purposes. Feel free to use and modify as needed.

---

## 🎯 Next Steps (Optional Enhancements)

Consider adding these features for further learning:

- [ ] Entity Framework Core with SQL Server
- [ ] JWT Authentication & Authorization
- [ ] Pagination for GET all users
- [ ] Search and filtering capabilities
- [ ] Unit tests with xUnit
- [ ] Docker containerization
- [ ] Azure deployment
- [ ] API versioning

---

## 👤 Author

**Name**: Nanditha Satheesh  
**Email**: nandithasatheesh25@gmail.com  
**GitHub**: [@nanditha-satheesh](https://github.com/nanditha-satheesh)  
**Repository**: [UserManagementAPI](https://github.com/nanditha-satheesh/UserManagementAPI)

---

**Happy Coding! 🚀**

If you have any questions, feel free to open an issue on GitHub.
