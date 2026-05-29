# Terminal Commands Guide

This document contains all the commands needed to build, run, test, and deploy the User Management API.

---

## 📦 Initial Project Setup (If starting from scratch)

### Create New Project
```bash
# Create a new Web API project
dotnet new webapi -n UserManagementAPI -f net10.0

# Navigate to project directory
cd UserManagementAPI

# Open in VS Code (optional)
code .
```

---

## 🔧 Build & Run Commands

### Restore NuGet Packages
```bash
dotnet restore
```

### Clean Build Artifacts
```bash
dotnet clean
```

### Build the Project
```bash
dotnet build
```

### Run the Application
```bash
dotnet run
```

### Run with Specific Profile
```bash
# Run with HTTPS
dotnet run --launch-profile https

# Run with HTTP only
dotnet run --launch-profile http
```

### Watch Mode (Auto-restart on file changes)
```bash
dotnet watch run
```

---

## 🧪 Testing Commands

### Build and Run
```bash
# Build first
dotnet build

# If build succeeds, run
dotnet run
```

### Check for Compilation Errors
```bash
dotnet build --no-restore
```

### Verify Project Structure
```bash
# List all files (Windows PowerShell)
Get-ChildItem -Recurse -File | Select-Object FullName

# List all files (Linux/Mac)
find . -type f -not -path "*/obj/*" -not -path "*/bin/*"
```

---

## 📋 Package Management

### Add NuGet Packages
```bash
# Swagger UI
dotnet add package Swashbuckle.AspNetCore --version 7.2.0

# OpenAPI
dotnet add package Microsoft.AspNetCore.OpenApi --version 10.0.8
```

### List Installed Packages
```bash
dotnet list package
```

### Update Package
```bash
dotnet add package Swashbuckle.AspNetCore --version <new-version>
```

### Remove Package
```bash
dotnet remove package <PackageName>
```

---

## 🐛 Debugging & Logging

### Run with Detailed Logging
```bash
dotnet run --verbosity detailed
```

### Check .NET Version
```bash
dotnet --version
```

### List Installed SDKs
```bash
dotnet --list-sdks
```

### List Installed Runtimes
```bash
dotnet --list-runtimes
```

---

## 🌐 API Testing Commands (using curl)

### GET All Users
```bash
curl -X GET "https://localhost:7204/api/users" -k
```

### GET User by ID
```bash
curl -X GET "https://localhost:7204/api/users/1" -k
```

### POST Create User
```bash
curl -X POST "https://localhost:7204/api/users" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Test User",
    "email": "test@example.com",
    "age": 25
  }' -k
```

### PUT Update User
```bash
curl -X PUT "https://localhost:7204/api/users/1" \
  -H "Content-Type: application/json" \
  -d '{
    "id": 1,
    "name": "Updated User",
    "email": "updated@example.com",
    "age": 30
  }' -k
```

### DELETE User
```bash
curl -X DELETE "https://localhost:7204/api/users/1" -k
```

---

## 📤 Git & GitHub Commands

### Initialize Git Repository
```bash
# Initialize git
git init

# Add all files
git add .

# First commit
git commit -m "Initial commit: Complete User Management API"
```

### Connect to GitHub
```bash
# Add remote repository (replace YOUR_USERNAME)
git remote add origin https://github.com/YOUR_USERNAME/UserManagementAPI.git

# Verify remote
git remote -v

# Rename branch to main
git branch -M main

# Push to GitHub
git push -u origin main
```

### Subsequent Updates
```bash
# Check status
git status

# Add changes
git add .

# Commit changes
git commit -m "Your commit message"

# Push changes
git push
```

### Create .gitignore (if not exists)
```bash
# Windows PowerShell
New-Item .gitignore

# Linux/Mac
touch .gitignore
```

---

## 🔍 Project Information

### Display Project Info
```bash
dotnet --info
```

### List Project References
```bash
dotnet list reference
```

### Display Project Dependencies
```bash
dotnet list package --include-transitive
```

---

## 🚀 Publishing Commands

### Publish for Production
```bash
# Publish for Windows
dotnet publish -c Release -r win-x64 --self-contained

# Publish for Linux
dotnet publish -c Release -r linux-x64 --self-contained

# Publish for macOS
dotnet publish -c Release -r osx-x64 --self-contained
```

### Create Deployment Package
```bash
dotnet publish -c Release -o ./publish
```

---

## 🐳 Docker Commands (Optional)

### Create Dockerfile
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["UserManagementAPI.csproj", "./"]
RUN dotnet restore
COPY . .
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "UserManagementAPI.dll"]
```

### Build Docker Image
```bash
docker build -t usermanagementapi:latest .
```

### Run Docker Container
```bash
docker run -d -p 8080:80 -p 8443:443 --name userapi usermanagementapi:latest
```

---

## 📊 Performance & Analysis

### Run with Performance Profiling
```bash
dotnet run --configuration Release
```

### Check Assembly Information
```bash
dotnet --info
```

---

## 🛠️ Troubleshooting Commands

### Clear NuGet Cache
```bash
dotnet nuget locals all --clear
```

### Restore and Rebuild
```bash
dotnet clean
dotnet restore
dotnet build
```

### Check for Outdated Packages
```bash
dotnet list package --outdated
```

### Force Package Restore
```bash
dotnet restore --force
```

---

## 📱 Quick Start Summary

```bash
# 1. Navigate to project
cd UserManagementAPI

# 2. Restore packages
dotnet restore

# 3. Build project
dotnet build

# 4. Run application
dotnet run

# 5. Open browser to Swagger UI
# https://localhost:7204/swagger
```

---

## 🎯 One-Line Commands

### Build and Run
```bash
dotnet build && dotnet run
```

### Clean, Restore, Build, Run
```bash
dotnet clean && dotnet restore && dotnet build && dotnet run
```

### Git Push in One Go
```bash
git add . && git commit -m "Update" && git push
```

---

## 📋 Environment Variables

### Set Environment Variable (Windows PowerShell)
```powershell
$env:ASPNETCORE_ENVIRONMENT="Development"
```

### Set Environment Variable (Linux/Mac)
```bash
export ASPNETCORE_ENVIRONMENT=Development
```

### Run with Custom Environment
```bash
dotnet run --environment Production
```

---

## ✅ Pre-Submission Checklist Commands

```bash
# 1. Clean and build
dotnet clean && dotnet build

# 2. Run and verify
dotnet run

# 3. Check git status
git status

# 4. Add all files
git add .

# 5. Commit
git commit -m "Final version for submission"

# 6. Push to GitHub
git push
```

---

**Happy Coding! 🚀**
