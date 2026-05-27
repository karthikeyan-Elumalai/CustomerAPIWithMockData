namespace CustomerAPI.Tests;

using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using CustomerAPI.API.Controllers;
using CustomerAPI.Core.Services;
using CustomerAPI.Core.Models;

/// <summary>
/// Unit tests for CustomersController
/// </summary>
public class CustomersControllerTests
{
    private readonly Mock<ICustomerService> _mockCustomerService;
    private readonly Mock<ILogger<CustomersController>> _mockLogger;
    private readonly CustomersController _controller;

    public CustomersControllerTests()
    {
        _mockCustomerService = new Mock<ICustomerService>();
        _mockLogger = new Mock<ILogger<CustomersController>>();
        _controller = new CustomersController(_mockCustomerService.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task GetAllCustomers_ReturnsOkWithCustomers()
    {
        // Arrange
        var customers = new List<Customer>
        {
            new Customer { Id = 1, FirstName = "John", LastName = "Doe", Email = "john@example.com", IsActive = true, CreatedDate = DateTime.UtcNow },
            new Customer { Id = 2, FirstName = "Jane", LastName = "Smith", Email = "jane@example.com", IsActive = true, CreatedDate = DateTime.UtcNow }
        };
        _mockCustomerService.Setup(s => s.GetAllCustomersAsync()).ReturnsAsync(customers);

        // Act
        var result = await _controller.GetAllCustomers();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(200, okResult.StatusCode);
        var returnedCustomers = Assert.IsAssignableFrom<IEnumerable<Customer>>(okResult.Value);
        Assert.Equal(2, returnedCustomers.Count());
    }

    [Fact]
    public async Task GetCustomerById_WithValidId_ReturnsOkWithCustomer()
    {
        // Arrange
        var customerId = 1;
        var customer = new Customer
        {
            Id = customerId,
            FirstName = "John",
            LastName = "Doe",
            Email = "john@example.com",
            IsActive = true,
            CreatedDate = DateTime.UtcNow
        };
        _mockCustomerService.Setup(s => s.GetCustomerByIdAsync(customerId)).ReturnsAsync(customer);

        // Act
        var result = await _controller.GetCustomerById(customerId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(200, okResult.StatusCode);
        var returnedCustomer = Assert.IsType<Customer>(okResult.Value);
        Assert.Equal(customerId, returnedCustomer.Id);
    }

    [Fact]
    public async Task GetCustomerById_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var customerId = 999;
        _mockCustomerService.Setup(s => s.GetCustomerByIdAsync(customerId)).ReturnsAsync((Customer?)null);

        // Act
        var result = await _controller.GetCustomerById(customerId);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    [Fact]
    public async Task CreateCustomer_WithValidRequest_ReturnsCreatedAtAction()
    {
        // Arrange
        var request = new CreateCustomerRequest
        {
            FirstName = "Test",
            LastName = "User",
            Email = "test@example.com"
        };
        var createdCustomer = new Customer
        {
            Id = 1,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            IsActive = true,
            CreatedDate = DateTime.UtcNow
        };
        _mockCustomerService.Setup(s => s.CreateCustomerAsync(request)).ReturnsAsync(createdCustomer);

        // Act
        var result = await _controller.CreateCustomer(request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(CustomersController.GetCustomerById), createdResult.ActionName);
        Assert.Equal(createdCustomer.Id, ((Customer)createdResult.Value!).Id);
    }

    [Fact]
    public async Task CreateCustomer_WithInvalidData_ReturnsBadRequest()
    {
        // Arrange
        var request = new CreateCustomerRequest
        {
            FirstName = "",
            LastName = "User",
            Email = "test@example.com"
        };
        _mockCustomerService.Setup(s => s.CreateCustomerAsync(request))
            .ThrowsAsync(new ArgumentException("First name is required"));

        // Act
        var result = await _controller.CreateCustomer(request);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task UpdateCustomer_WithValidData_ReturnsOkWithUpdatedCustomer()
    {
        // Arrange
        var customerId = 1;
        var request = new UpdateCustomerRequest { FirstName = "Updated" };
        var updatedCustomer = new Customer
        {
            Id = customerId,
            FirstName = "Updated",
            LastName = "Doe",
            Email = "john@example.com",
            IsActive = true,
            CreatedDate = DateTime.UtcNow,
            ModifiedDate = DateTime.UtcNow
        };
        _mockCustomerService.Setup(s => s.UpdateCustomerAsync(customerId, request)).ReturnsAsync(updatedCustomer);

        // Act
        var result = await _controller.UpdateCustomer(customerId, request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(200, okResult.StatusCode);
    }

    [Fact]
    public async Task UpdateCustomer_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var customerId = 999;
        var request = new UpdateCustomerRequest { FirstName = "Updated" };
        _mockCustomerService.Setup(s => s.UpdateCustomerAsync(customerId, request)).ReturnsAsync((Customer?)null);

        // Act
        var result = await _controller.UpdateCustomer(customerId, request);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    [Fact]
    public async Task DeleteCustomer_WithValidId_ReturnsNoContent()
    {
        // Arrange
        var customerId = 1;
        _mockCustomerService.Setup(s => s.DeleteCustomerAsync(customerId)).ReturnsAsync(true);

        // Act
        var result = await _controller.DeleteCustomer(customerId);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteCustomer_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var customerId = 999;
        _mockCustomerService.Setup(s => s.DeleteCustomerAsync(customerId)).ReturnsAsync(false);

        // Act
        var result = await _controller.DeleteCustomer(customerId);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task SearchByEmail_WithValidEmail_ReturnsOkWithCustomers()
    {
        // Arrange
        var email = "john";
        var customers = new List<Customer>
        {
            new Customer { Id = 1, FirstName = "John", LastName = "Doe", Email = "john@example.com", IsActive = true, CreatedDate = DateTime.UtcNow }
        };
        _mockCustomerService.Setup(s => s.SearchByEmailAsync(email)).ReturnsAsync(customers);

        // Act
        var result = await _controller.SearchByEmail(email);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(200, okResult.StatusCode);
    }
}
