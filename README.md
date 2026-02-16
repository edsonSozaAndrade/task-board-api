# Lateral - Task Management API

## 🚀 Quick Start - Installation Steps

### Change Connection String
Edit `Lateral.APIRest/appsettings.json`:


---

## 📁 Project Structure

The project is organized into the following layers:
```
Lateral.API/ 
├── 📂 Lateral.Domain/← Domain Layer    (Entities, Enums, Interfaces) 
│   ├── Entities/ 
│   │   ├── ProjectTask.cs              (Project task entity) 
│   │   └── UserTask.cs                 (User entity) 
│   ├── Enums/ 
│   │   ├── TaskStatus.cs               (States: NotStarted, InProgress, Completed, OnHold, Cancelled) 
│   │   └── TaskPriority.cs             (Priorities: Low, Medium, High, Critical) 
│   └── Repositories/ 
│       ├── ITaskRepository.cs          (Task repository interface) 
│       └── IUserRepository.cs          (User repository interface) 
├── 📂 Lateral.Application/             ← Application Layer (Services, DTOs) 
│   ├── Services/ 
│   │   ├── ProjectTaskService.cs       (Task business logic) 
│   │   ├── IProjectTaskService.cs      (Task service interface) 
│   │   ├── UserTaskService.cs          (User business logic) 
│   │   └── IUserTaskService.cs         (User service interface) 
│   └── Dtos/ 
│       ├── TaskDto.cs                  (Task response) 
│       ├── CreateTaskDto.cs            (Create task request) 
│       ├── UpdateTaskStatusDto.cs      (Update task status request) 
│       ├── UserDto.cs                  (User response) 
│       ├── CreateUserDto.cs            (Create user request) 
│       └── UpdateUserDto.cs            (Update user request) 
├── 📂 Lateral.Infrastructure/          ← Infrastructure Layer (Database, Repositories) 
│   └── Persistence/ 
│      ├── DbContext.cs                 (Entity Framework DbContext) 
│      ├── TaskRepository.cs            (Task repository implementation) 
│      └── UserRepository.cs            (User repository implementation) 
├── 📂 Lateral.APIRest/                ← Presentation Layer (Controllers, Configuration) 
│   ├── Controllers/ 
│   │   ├── TasksController.cs          (Task HTTP endpoints) 
│   │   └── UsersController.cs          (User HTTP endpoints) 
│   ├── Program.cs                      (Application startup configuration) 
│   └── appsettings.json                (Connection string and logging settings) 
│── 📂 Lateral.Tests/                   ← Unit and Integration Tests 
├   │── Fixtures/ 
│   │    ├── ProjectTaskFixture.cs      (Test data generators for tasks) 
│   │    └── UserTaskFixture.cs         (Test data generators for users) 
│   │── Services/ 
│        ├── ProjectTaskServiceTests.cs 
│        └── UserTaskServiceTests.cs 

```
---

## ✨ Features

✅ Create, read, and update tasks  
✅ Change task status with predefined states  
✅ Create and assign users to tasks  
✅ Task priority levels (Low, Medium, High, Critical)  
✅ Due date tracking with completion timestamps  
✅ User email validation and uniqueness  
✅ Task creator and assignee tracking  
✅ Comprehensive unit and integration tests  
✅ Clean Architecture with separation of concerns  
✅ Entity Framework Core with SQL Server  

---

## 🔮 What's Left Out / Future Improvements

| Feature | Status | Why Not Included |
|---------|--------|-----------------|
| **Input Validation** | ❌ |  DTOs need `[Required]`, `[EmailAddress]` attributes |
| **Global Exception Handling** | ❌ | Need custom middleware for consistent error responses |
| **Logging System** | ❌ |  No `ILogger` implementation across services |
| **Pagination** | ❌ | `GetAllAsync()` returns unlimited collections |
| **Task Deletion** | ❌ | `DeleteAsync` not implemented in repositories |
| **N+1 Query Optimization** | ❌ | Performance issues with large datasets |
| **CORS Restrictions** | ❌ |  Currently allows all origins (`AllowAnyOrigin`) |
| **Mapper Abstraction** | ❌ |  Duplicate MapToDto logic in services |
| **Authentication (JWT)** | ❌ | No bearer token validation |
| **Authorization (Roles)** | ❌ | No role-based access control |
| **API Documentation** | ❌ |  Missing Swagger attribute annotations |
| **Soft Deletes** | ❌ | Permanent deletion of records |
| **Audit Trail** | ❌ | No `CreatedBy`, `UpdatedBy` tracking |
| **Task Search/Filter** | ❌ | Would improve user experience |
| **Drag and Drop** | ❌ | Nice to have for frontend |
| **Real-time Updates** | ❌ | Requires WebSocket/SignalR |

---

## 🔌 Backend API Endpoints

### Tasks
```
GET    /api/Tasks              → List all tasks
POST   /api/Tasks              → Create new task
PUT    /api/Tasks/:id/status   → Update task status
```
### Users
```
GET    /api/Users              → List all users
POST   /api/Users              → Create new user
```