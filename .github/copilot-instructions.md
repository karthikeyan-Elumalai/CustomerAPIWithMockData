# GitHub Copilot Instructions

This workspace contains a .NET 8 Web API project for customer management with complete CRUD operations.

## Project Overview
- **Type**: ASP.NET Core Web API
- **Target Framework**: .NET 8
- **Architecture**: Layered (Presentation → Service → Data)
- **Testing**: xUnit with Moq

## Key Commands
- Build: `dotnet build`
- Run: `dotnet run` (in src/CustomerAPI.API)
- Test: `dotnet test`
- Swagger: https://localhost:7001/swagger/index.html

## Project Structure
```
src/
  ├── CustomerAPI.API/        # Web API endpoints
  └── CustomerAPI.Core/       # Business logic & models
tests/
  └── CustomerAPI.Tests/      # Unit tests
docs/
  └── API_DOCUMENTATION.md    # Detailed API docs
```

## Main Components
1. **Customer Model**: Entity with validation
2. **CustomerService**: CRUD operations using mock data
3. **CustomersController**: REST endpoints
4. **MockDataProvider**: In-memory data storage
5. **Unit Tests**: 18+ tests covering service and controller layers

## Current Status
✓ Basic project structure created
✓ All models and services implemented
✓ API controller with 6 endpoints
✓ Comprehensive unit tests
✓ Documentation complete

## Next Steps (Optional)
- [ ] Database integration (replace MockDataProvider)
- [ ] Authentication/Authorization
- [ ] Pagination for large datasets
- [ ] Docker containerization
- [ ] Logging configuration
- [ ] Performance optimization
