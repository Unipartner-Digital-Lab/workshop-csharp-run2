# Release Notes

## Version 1.0

| Item | Date |
|------|------|
| **Created** | 2026-03-17 |
| **Last Updated** | 2026-03-17 |

### Release Summary

This is version 1.0 of the application, ready for the Generali Workshop. A complete ASP.NET Core Web API built with C# 14 / .NET 10, featuring user management, authentication, and role-based access control for an educational enrollment system.

### Features

- **User Authentication & Authorization**
  - JWT Bearer token-based authentication
  - User registration with role assignment (Student, Instructor, Administrator)
  - Secure password hashing with PasswordHasher<User>
  - Role-based access control (RBAC) for protected endpoints

- **User Management**
  - Create, read, update, and delete user profiles
  - Admin-only endpoints for user management
  - Search and filter users by name, email, or role
  - Pagination support for user listings
  - Role assignment and modification

- **Database & Data Persistence**
  - SQLite database with Entity Framework Core
  - Automated database migrations on application startup
  - Seed data with sample users, courses, and enrollments
  - Support for educational entities: Users, Courses, Classes, Enrollments

- **Educational Domain Model**
  - User entity with role-based differentiation
  - Course management structure
  - Class organization under courses
  - Student enrollment tracking with status management
  - Enrollment status tracking (Active, Completed, Dropped)

- **API Documentation**
  - OpenAPI/Swagger documentation with Scalar UI
  - Comprehensive API endpoint documentation
  - DTOs for request/response contracts
  - Proper HTTP status codes and error handling

- **Development Infrastructure**
  - .NET 10 with modern C# 14 features
  - Dependency injection and service-oriented architecture
  - Configuration management for JWT and database settings
  - MSTest integration test framework
  - Smoke tests for API health checks

### Status

✅ Ready for deployment to the Generali Workshop
