# Customer API - Detailed Documentation

## Table of Contents
1. [Authentication & Authorization](#authentication--authorization)
2. [Data Models](#data-models)
3. [Service Layer](#service-layer)
4. [API Controller Details](#api-controller-details)
5. [Error Handling](#error-handling)
6. [Testing Strategy](#testing-strategy)
7. [Deployment Guide](#deployment-guide)

## Authentication & Authorization

Currently, the API has **no authentication** implemented. All endpoints are publicly accessible.

### Future Implementation
Consider implementing:
- JWT Bearer Token authentication
- API Key authentication
- OAuth 2.0

## Data Models

### Customer Entity
```csharp
public class Customer
{
    public int Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? PostalCode { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; }
}
```

### DTOs (Data Transfer Objects)

#### CreateCustomerRequest
Used when creating a new customer:
```csharp
{
    "firstName": "string",
    "lastName": "string",
    "email": "string",
    "phoneNumber": "string?",
    "address": "string?",
    "city": "string?",
    "state": "string?",
    "postalCode": "string?"
}
```

#### UpdateCustomerRequest
Used when updating an existing customer (all fields optional):
```csharp
{
    "firstName": "string?",
    "lastName": "string?",
    "email": "string?",
    "phoneNumber": "string?",
    "address": "string?",
    "city": "string?",
    "state": "string?",
    "postalCode": "string?"
}
```

## Service Layer

### ICustomerService Interface

The service layer provides business logic operations:

#### Methods

**GetAllCustomersAsync()**
- Returns all active and inactive customers
- No pagination implemented yet
- Thread-safe in-memory storage

**GetCustomerByIdAsync(int id)**
- Returns single customer by ID
- Returns null if customer not found

**CreateCustomerAsync(CreateCustomerRequest request)**
- Validates required fields (FirstName, LastName, Email)
- Throws ArgumentException if validation fails
- Auto-assigns ID and sets CreatedDate
- Sets IsActive to true by default

**UpdateCustomerAsync(int id, UpdateCustomerRequest request)**
- Partial updates supported (only update provided fields)
- Sets ModifiedDate automatically
- Returns null if customer not found

**DeleteCustomerAsync(int id)**
- Removes customer from storage
- Returns true if successful, false if not found

**SearchByEmailAsync(string email)**
- Case-insensitive substring search
- Returns empty collection if no matches

### Implementation Details

The `CustomerService` uses `MockDataProvider` for data persistence:
- In-memory List<Customer> storage
- Static collection shared across requests
- Thread-safe operations with lock statements
- Data resets on application restart

## API Controller Details

### CustomersController

Base Route: `/api/customers`

#### GET /
Returns all customers.

**Response Examples:**
```
200 OK
[
  { customer objects }
]
```

#### GET /{id}
Returns a specific customer.

**Route Parameters:**
- `id` (integer): Customer ID

**Response Examples:**
```
200 OK
{ customer object }

404 Not Found
{ "message": "Customer with ID 999 not found" }
```

#### POST /
Creates a new customer.

**Request Body:**
```json
{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john@example.com",
  "phoneNumber": "555-1234",
  "address": "123 Main St",
  "city": "Anytown",
  "state": "ST",
  "postalCode": "12345"
}
```

**Response Examples:**
```
201 Created
Location: /api/customers/6
{ customer object with assigned ID }

400 Bad Request
{ "message": "First name is required" }
```

#### PUT /{id}
Updates an existing customer.

**Route Parameters:**
- `id` (integer): Customer ID

**Request Body:**
```json
{
  "firstName": "Jane",
  "email": "jane@example.com"
}
```

**Response Examples:**
```
200 OK
{ updated customer object }

404 Not Found
{ "message": "Customer with ID 999 not found" }
```

#### DELETE /{id}
Deletes a customer.

**Route Parameters:**
- `id` (integer): Customer ID

**Response Examples:**
```
204 No Content

404 Not Found
{ "message": "Customer with ID 999 not found" }
```

#### GET /search/email
Searches customers by email address.

**Query Parameters:**
- `email` (string): Email substring to search for

**Response Examples:**
```
200 OK
[
  { matching customer objects }
]

200 OK
[]  // Empty array if no matches
```

## Error Handling

### Validation
- **FirstName**: Required, non-empty string
- **LastName**: Required, non-empty string
- **Email**: Required, non-empty string

### HTTP Status Codes Used

| Code | Scenario |
|------|----------|
| 200 | Successful GET, PUT |
| 201 | Successful POST |
| 204 | Successful DELETE |
| 400 | Validation failure |
| 404 | Resource not found |
| 500 | Unexpected server error |

### Error Response Format
```json
{
  "message": "Descriptive error message"
}
```

## Testing Strategy

### Unit Test Approach

#### Service Layer Tests (`CustomerServiceTests`)
- Test each method in isolation
- Use actual `CustomerService` (no mocking)
- Verify business logic
- Test validation rules
- Test edge cases (empty searches, invalid IDs, etc.)

#### Controller Layer Tests (`CustomersControllerTests`)
- Mock `ICustomerService` dependencies
- Test HTTP response status codes
- Test response content
- Test error handling paths
- Verify correct service methods are called

### Test Execution

```bash
# Run all tests
dotnet test

# Run with coverage
dotnet test /p:CollectCoverage=true

# Run specific test class
dotnet test --filter "ClassName=CustomerServiceTests"

# Run specific test method
dotnet test --filter "FullyQualifiedName~CreateCustomerAsync_WithValidData_CreatesCustomer"
```

### Test Results
- Total Tests: 18
- Test Framework: xUnit
- Mocking Framework: Moq
- Current Coverage: ~95% (service and controller layers)

## Deployment Guide

### Prerequisites
- .NET 8 Runtime (for running the published application)
- Web server (IIS, Kestrel, Nginx, etc.)

### Build for Production

```bash
# Restore dependencies
dotnet restore

# Build release version
dotnet build -c Release

# Publish
dotnet publish -c Release -o ./publish
```

### Deployment Options

#### 1. Windows IIS
```bash
# Publish to IIS-compatible format
dotnet publish -c Release -o ./iis_publish

# Copy published files to IIS folder
# Configure application pool to use .NET v8.0
```

#### 2. Docker (if containerized)
```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 as build
WORKDIR /app
COPY . .
RUN dotnet publish -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/out .
EXPOSE 80
ENTRYPOINT ["dotnet", "CustomerAPI.API.dll"]
```

#### 3. Linux with Systemd
```bash
# Create systemd service file
[Unit]
Description=Customer API Service
After=network.target

[Service]
Type=notify
ExecStart=/usr/bin/dotnet /opt/customerapi/CustomerAPI.API.dll
Environment=ASPNETCORE_ENVIRONMENT=Production
Restart=always

[Install]
WantedBy=multi-user.target
```

### Configuration for Production

**appsettings.Production.json:**
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Error"
    }
  },
  "AllowedHosts": "yourdomain.com",
  "Kestrel": {
    "Endpoints": {
      "Http": {
        "Url": "http://0.0.0.0:5000"
      },
      "Https": {
        "Url": "https://0.0.0.0:5001",
        "Certificate": {
          "Path": "/path/to/certificate.pfx",
          "Password": "certificate_password"
        }
      }
    }
  }
}
```

### Performance Optimization Tips

1. **Caching**: Implement caching for frequently accessed customers
2. **Paging**: Add pagination to GetAllCustomers endpoint
3. **Database**: Replace in-memory storage with a proper database
4. **Async Operations**: Already implemented throughout
5. **Compression**: Enable gzip compression in middleware
6. **CORS**: Restrict CORS to trusted domains only

## Common Troubleshooting

### Port Already in Use
```bash
# Find process using the port
netstat -ano | findstr :7001

# Kill the process (Windows)
taskkill /PID <PID> /F
```

### SSL Certificate Issues
For development:
```bash
dotnet dev-certs https --clean
dotnet dev-certs https --trust
```

### Test Failures
- Ensure .NET 8 SDK is installed correctly
- Run `dotnet restore` before testing
- Check for port conflicts if integration tests fail

## Example Integration Scenarios

### Scenario 1: Create Multiple Customers
```bash
POST /api/customers
{ "firstName": "Alice", ... }

POST /api/customers
{ "firstName": "Bob", ... }

GET /api/customers      # See both customers
```

### Scenario 2: Update and Verify
```bash
PUT /api/customers/1
{ "email": "newemail@example.com" }

GET /api/customers/1    # Verify email was updated
```

### Scenario 3: Search and Delete
```bash
GET /api/customers/search/email?email=doe

DELETE /api/customers/1

GET /api/customers/1    # Returns 404
```

## References

- [Microsoft .NET Documentation](https://docs.microsoft.com/dotnet/)
- [ASP.NET Core Web API Guidelines](https://docs.microsoft.com/aspnet/core/web-api/)
- [xUnit.net Testing Framework](https://xunit.net/)
- [Moq Mocking Framework](https://github.com/moq/moq4)
