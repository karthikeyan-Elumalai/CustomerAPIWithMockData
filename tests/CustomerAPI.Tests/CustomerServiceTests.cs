namespace CustomerAPI.Tests;

using Xunit;
using Moq;
using CustomerAPI.Core.Services;
using CustomerAPI.Core.Models;
using CustomerAPI.Core.Data;

/// <summary>
/// Unit tests for CustomerService
/// </summary>
public class CustomerServiceTests
{
    public CustomerServiceTests()
    {
        MockDataProvider.ResetMockData();
    }

    [Fact]
    public async Task GetAllCustomersAsync_ReturnsCustomers()
    {
        // Arrange
        var service = new CustomerService();

        // Act
        var result = await service.GetAllCustomersAsync();

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.True(result.Count() >= 5, "Should have at least 5 mock customers");
    }

    [Fact]
    public async Task GetCustomerByIdAsync_WithValidId_ReturnsCustomer()
    {
        // Arrange
        var service = new CustomerService();

        // Act
        var result = await service.GetCustomerByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("John", result.FirstName);
    }

    [Fact]
    public async Task GetCustomerByIdAsync_WithInvalidId_ReturnsNull()
    {
        // Arrange
        var service = new CustomerService();

        // Act
        var result = await service.GetCustomerByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateCustomerAsync_WithValidData_CreatesCustomer()
    {
        // Arrange
        var service = new CustomerService();
        var request = new CreateCustomerRequest
        {
            FirstName = "Test",
            LastName = "User",
            Email = "test@example.com",
            PhoneNumber = "555-0123",
            Address = "123 Test St",
            City = "Test City",
            State = "TS",
            PostalCode = "12345"
        };

        // Act
        var result = await service.CreateCustomerAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Id > 0);
        Assert.Equal("Test", result.FirstName);
        Assert.Equal("User", result.LastName);
        Assert.Equal("test@example.com", result.Email);
        Assert.True(result.IsActive);
        Assert.NotEqual(DateTime.MinValue, result.CreatedDate);
    }

    [Fact]
    public async Task CreateCustomerAsync_WithoutFirstName_ThrowsException()
    {
        // Arrange
        var service = new CustomerService();
        var request = new CreateCustomerRequest
        {
            FirstName = "",
            LastName = "User",
            Email = "test@example.com"
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateCustomerAsync(request));
    }

    [Fact]
    public async Task CreateCustomerAsync_WithoutLastName_ThrowsException()
    {
        // Arrange
        var service = new CustomerService();
        var request = new CreateCustomerRequest
        {
            FirstName = "Test",
            LastName = "",
            Email = "test@example.com"
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateCustomerAsync(request));
    }

    [Fact]
    public async Task CreateCustomerAsync_WithoutEmail_ThrowsException()
    {
        // Arrange
        var service = new CustomerService();
        var request = new CreateCustomerRequest
        {
            FirstName = "Test",
            LastName = "User",
            Email = ""
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateCustomerAsync(request));
    }

    [Fact]
    public async Task UpdateCustomerAsync_WithValidData_UpdatesCustomer()
    {
        // Arrange
        var service = new CustomerService();
        var updateRequest = new UpdateCustomerRequest
        {
            FirstName = "Updated",
            LastName = "Name",
            Email = "updated@example.com"
        };

        // Act
        var result = await service.UpdateCustomerAsync(1, updateRequest);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Updated", result.FirstName);
        Assert.Equal("Name", result.LastName);
        Assert.Equal("updated@example.com", result.Email);
        Assert.NotNull(result.ModifiedDate);
    }

    [Fact]
    public async Task UpdateCustomerAsync_WithInvalidId_ReturnsNull()
    {
        // Arrange
        var service = new CustomerService();
        var updateRequest = new UpdateCustomerRequest
        {
            FirstName = "Updated"
        };

        // Act
        var result = await service.UpdateCustomerAsync(999, updateRequest);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteCustomerAsync_WithValidId_DeletesCustomer()
    {
        // Arrange
        var service = new CustomerService();
        var createRequest = new CreateCustomerRequest
        {
            FirstName = "ToDelete",
            LastName = "Customer",
            Email = "delete@example.com"
        };
        var customer = await service.CreateCustomerAsync(createRequest);

        // Act
        var result = await service.DeleteCustomerAsync(customer.Id);

        // Assert
        Assert.True(result);
        var deleted = await service.GetCustomerByIdAsync(customer.Id);
        Assert.Null(deleted);
    }

    [Fact]
    public async Task DeleteCustomerAsync_WithInvalidId_ReturnsFalse()
    {
        // Arrange
        var service = new CustomerService();

        // Act
        var result = await service.DeleteCustomerAsync(999);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task SearchByEmailAsync_WithMatchingEmail_ReturnsCustomers()
    {
        // Arrange
        var service = new CustomerService();

        // Act
        var result = await service.SearchByEmailAsync("john");

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.All(result, c => Assert.Contains("john", c.Email, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task SearchByEmailAsync_WithNoMatches_ReturnsEmpty()
    {
        // Arrange
        var service = new CustomerService();

        // Act
        var result = await service.SearchByEmailAsync("nonexistent");

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task SearchByEmailAsync_WithEmptyString_ReturnsEmpty()
    {
        // Arrange
        var service = new CustomerService();

        // Act
        var result = await service.SearchByEmailAsync("");

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }
}
