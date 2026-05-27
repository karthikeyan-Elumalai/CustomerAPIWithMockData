# Customer API

A comprehensive RESTful API for managing customer details with full CRUD operations, built with .NET 8 Web API.

## Features

- **Complete CRUD Operations**: Create, Read, Update, Delete customer records
- **Search Functionality**: Search customers by email address
- **In-Memory Mock Data**: Pre-populated with sample customer data
- **Comprehensive Unit Tests**: 18+ test cases covering service and controller layers
- **Swagger/OpenAPI Documentation**: Interactive API documentation
- **Structured Error Handling**: Proper HTTP status codes and error messages
- **XML Documentation**: Detailed code documentation for all public APIs
- **CORS Support**: Cross-Origin Resource Sharing enabled
- **Logging**: Built-in logging for API operations

## Project Structure

```
CustomerAPI/
├── src/
│   ├── CustomerAPI.API/              # Web API project
│   │   ├── Controllers/
│   │   │   └── CustomersController.cs
│   │   ├── Program.cs
│   │   ├── appsettings.json
│   │   └── appsettings.Development.json
│   └── CustomerAPI.Core/             # Core business logic
│       ├── Models/
│       │   ├── Customer.cs
│       │   └── CustomerDto.cs
│       ├── Services/
│       │   ├── ICustomerService.cs
│       │   └── CustomerService.cs
│       └── Data/
│           └── MockDataProvider.cs
├── tests/
│   └── CustomerAPI.Tests/            # Unit tests
│       ├── CustomerServiceTests.cs
│       └── CustomersControllerTests.cs
├── docs/                             # Documentation
│   └── API_DOCUMENTATION.md
└── CustomerAPI.sln                   # Solution file
```

## Prerequisites

- .NET 8 SDK or higher
- Visual Studio 2022, VS Code, or any .NET compatible IDE

## Installation

1. Clone the repository or extract the project files
2. Open the solution in your IDE
3. Restore NuGet packages:
   ```bash
   dotnet restore
   ```

## Running the Application

### Using Terminal
```bash
# Navigate to the API project directory
cd src/CustomerAPI.API

# Run the application
dotnet run

# The API will be available at https://localhost:7001
```

### Using Visual Studio
1. Right-click the `CustomerAPI.API` project
2. Select "Set as Startup Project"
3. Press F5 or click the "Run" button

## API Endpoints

### Base URL
```
https://localhost:7001/api/customers
```

### Available Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/` | Get all customers |
| GET | `/{id}` | Get customer by ID |
| POST | `/` | Create new customer |
| PUT | `/{id}` | Update customer |
| DELETE | `/{id}` | Delete customer |
| GET | `/search/email?email={email}` | Search by email |

## API Request/Response Examples

### Get All Customers
**Request:**
```
GET /api/customers
```

**Response:**
```json
[
  {
    "id": 1,
    "firstName": "John",
    "lastName": "Doe",
    "email": "john.doe@example.com",
    "phoneNumber": "555-0101",
    "address": "123 Main St",
    "city": "New York",
    "state": "NY",
    "postalCode": "10001",
    "createdDate": "2024-02-15T10:30:00Z",
    "modifiedDate": null,
    "isActive": true
  }
]
```

### Get Customer by ID
**Request:**
```
GET /api/customers/1
```

**Response:**
```json
{
  "id": 1,
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.doe@example.com",
  "phoneNumber": "555-0101",
  "address": "123 Main St",
  "city": "New York",
  "state": "NY",
  "postalCode": "10001",
  "createdDate": "2024-02-15T10:30:00Z",
  "modifiedDate": null,
  "isActive": true
}
```

### Create Customer
**Request:**
```
POST /api/customers
Content-Type: application/json

{
  "firstName": "Alice",
  "lastName": "Johnson",
  "email": "alice.johnson@example.com",
  "phoneNumber": "555-0200",
  "address": "789 Oak Street",
  "city": "San Francisco",
  "state": "CA",
  "postalCode": "94102"
}
```

**Response:** (201 Created)
```json
{
  "id": 6,
  "firstName": "Alice",
  "lastName": "Johnson",
  "email": "alice.johnson@example.com",
  "phoneNumber": "555-0200",
  "address": "789 Oak Street",
  "city": "San Francisco",
  "state": "CA",
  "postalCode": "94102",
  "createdDate": "2024-02-20T14:22:00Z",
  "modifiedDate": null,
  "isActive": true
}
```

### Update Customer
**Request:**
```
PUT /api/customers/1
Content-Type: application/json

{
  "firstName": "Jonathan",
  "email": "jonathan.doe@example.com"
}
```

**Response:** (200 OK)
```json
{
  "id": 1,
  "firstName": "Jonathan",
  "lastName": "Doe",
  "email": "jonathan.doe@example.com",
  "phoneNumber": "555-0101",
  "address": "123 Main St",
  "city": "New York",
  "state": "NY",
  "postalCode": "10001",
  "createdDate": "2024-02-15T10:30:00Z",
  "modifiedDate": "2024-02-20T14:25:00Z",
  "isActive": true
}
```

### Delete Customer
**Request:**
```
DELETE /api/customers/1
```

**Response:** (204 No Content)

### Search by Email
**Request:**
```
GET /api/customers/search/email?email=john
```

**Response:**
```json
[
  {
    "id": 1,
    "firstName": "John",
    "lastName": "Doe",
    "email": "john.doe@example.com",
    ...
  }
]
```

## Running Unit Tests

### Using Terminal
```bash
# Navigate to test project directory
cd tests/CustomerAPI.Tests

# Run all tests
dotnet test

# Run tests with verbose output
dotnet test --verbosity detailed

# Run specific test class
dotnet test --filter ClassName=CustomerServiceTests
```

### Using Visual Studio
1. Open Test Explorer (Test → Test Explorer)
2. Right-click on test class or test method
3. Select "Run"

## Test Coverage

The project includes 18+ comprehensive unit tests:

### CustomerService Tests (11 tests)
- ✓ GetAllCustomersAsync returns customers
- ✓ GetCustomerByIdAsync with valid ID returns customer
- ✓ GetCustomerByIdAsync with invalid ID returns null
- ✓ CreateCustomerAsync creates customer successfully
- ✓ CreateCustomerAsync validates required fields
- ✓ UpdateCustomerAsync updates customer
- ✓ UpdateCustomerAsync returns null for invalid ID
- ✓ DeleteCustomerAsync deletes customer
- ✓ DeleteCustomerAsync returns false for invalid ID
- ✓ SearchByEmailAsync finds matching customers
- ✓ SearchByEmailAsync returns empty for no matches

### CustomersController Tests (7 tests)
- ✓ GetAllCustomers returns 200 with customers
- ✓ GetCustomerById returns 200 for valid ID
- ✓ GetCustomerById returns 404 for invalid ID
- ✓ CreateCustomer returns 201 Created
- ✓ CreateCustomer returns 400 for invalid data
- ✓ UpdateCustomer returns 200 with updated customer
- ✓ DeleteCustomer returns 204 No Content
- ✓ SearchByEmail returns matching customers

## Swagger/OpenAPI Documentation

Once the application is running, access the interactive API documentation:

```
https://localhost:7001/swagger/index.html
```

This provides:
- Interactive API exploration
- Request/response examples
- Try-it-out functionality
- Schema definitions

## Mock Data

The application comes pre-populated with 5 sample customers:

1. **John Doe** - john.doe@example.com
2. **Jane Smith** - jane.smith@example.com
3. **Robert Johnson** - robert.johnson@example.com
4. **Sarah Williams** - sarah.williams@example.com
5. **Michael Brown** - michael.brown@example.com

All data is stored in-memory using the `MockDataProvider` class. Data will reset on application restart.

## Architecture

### Layered Architecture
```
Presentation Layer (API)
        ↓
Business Logic Layer (Services)
        ↓
Data Layer (Mock Data Provider)
```

### Key Classes

- **Customer**: Entity model representing customer data
- **ICustomerService**: Service interface defining customer operations
- **CustomerService**: Service implementation with business logic
- **MockDataProvider**: In-memory data storage with thread-safe operations
- **CustomersController**: API endpoint handler
- **CreateCustomerRequest**: DTO for customer creation
- **UpdateCustomerRequest**: DTO for customer updates

## Error Handling

The API returns appropriate HTTP status codes:

| Status Code | Meaning |
|------------|---------|
| 200 | OK - Request successful |
| 201 | Created - Resource created successfully |
| 204 | No Content - Successful deletion |
| 400 | Bad Request - Invalid input data |
| 404 | Not Found - Resource not found |
| 500 | Internal Server Error - Server error |

## Logging

The application uses .NET's built-in logging framework:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

Logs are written to the console and can be configured in `appsettings.json`.

## Future Enhancements

- [ ] Implement database persistence (SQL Server, PostgreSQL, etc.)
- [ ] Add authentication and authorization
- [ ] Implement pagination for large result sets
- [ ] Add advanced filtering and sorting
- [ ] Implement caching strategies
- [ ] Add background jobs for data processing
- [ ] Implement API rate limiting
- [ ] Add comprehensive integration tests
- [ ] Docker containerization
- [ ] CI/CD pipeline setup

## Contributing

1. Create a feature branch
2. Make your changes
3. Add tests for new functionality
4. Ensure all tests pass
5. Commit and push your changes

## License

This project is open-source and available under the MIT License.

## Support

For issues, questions, or contributions, please refer to the project documentation or contact the support team.
