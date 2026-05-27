namespace CustomerAPI.Core.Services;

using CustomerAPI.Core.Models;
using CustomerAPI.Core.Data;

/// <summary>
/// Service implementation for customer operations
/// Uses in-memory mock data for storage
/// </summary>
public class CustomerService : ICustomerService
{
    private readonly MockDataProvider _mockDataProvider;

    /// <summary>
    /// Initialize the customer service
    /// </summary>
    public CustomerService()
    {
        _mockDataProvider = new MockDataProvider();
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
    {
        return await Task.FromResult(_mockDataProvider.GetAllCustomers());
    }

    /// <inheritdoc/>
    public async Task<Customer?> GetCustomerByIdAsync(int id)
    {
        return await Task.FromResult(_mockDataProvider.GetCustomerById(id));
    }

    /// <inheritdoc/>
    public async Task<Customer> CreateCustomerAsync(CreateCustomerRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FirstName))
            throw new ArgumentException("First name is required");
        
        if (string.IsNullOrWhiteSpace(request.LastName))
            throw new ArgumentException("Last name is required");
        
        if (string.IsNullOrWhiteSpace(request.Email))
            throw new ArgumentException("Email is required");

        var customer = new Customer
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            Address = request.Address,
            City = request.City,
            State = request.State,
            PostalCode = request.PostalCode,
            CreatedDate = DateTime.UtcNow,
            IsActive = true
        };

        return await Task.FromResult(_mockDataProvider.AddCustomer(customer));
    }

    /// <inheritdoc/>
    public async Task<Customer?> UpdateCustomerAsync(int id, UpdateCustomerRequest request)
    {
        var customer = _mockDataProvider.GetCustomerById(id);
        if (customer == null)
            return null;

        if (!string.IsNullOrWhiteSpace(request.FirstName))
            customer.FirstName = request.FirstName;
        
        if (!string.IsNullOrWhiteSpace(request.LastName))
            customer.LastName = request.LastName;
        
        if (!string.IsNullOrWhiteSpace(request.Email))
            customer.Email = request.Email;
        
        if (request.PhoneNumber != null)
            customer.PhoneNumber = request.PhoneNumber;
        
        if (request.Address != null)
            customer.Address = request.Address;
        
        if (request.City != null)
            customer.City = request.City;
        
        if (request.State != null)
            customer.State = request.State;
        
        if (request.PostalCode != null)
            customer.PostalCode = request.PostalCode;

        customer.ModifiedDate = DateTime.UtcNow;

        return await Task.FromResult(customer);
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteCustomerAsync(int id)
    {
        return await Task.FromResult(_mockDataProvider.DeleteCustomer(id));
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Customer>> SearchByEmailAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return await Task.FromResult(Enumerable.Empty<Customer>());

        var results = _mockDataProvider.GetAllCustomers()
            .Where(c => c.Email.Contains(email, StringComparison.OrdinalIgnoreCase));
        
        return await Task.FromResult(results);
    }
}
