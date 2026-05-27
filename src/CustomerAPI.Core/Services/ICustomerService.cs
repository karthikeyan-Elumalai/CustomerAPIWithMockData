namespace CustomerAPI.Core.Services;

using CustomerAPI.Core.Models;

/// <summary>
/// Service interface for customer operations
/// </summary>
public interface ICustomerService
{
    /// <summary>
    /// Get all customers
    /// </summary>
    /// <returns>List of all customers</returns>
    Task<IEnumerable<Customer>> GetAllCustomersAsync();

    /// <summary>
    /// Get a customer by ID
    /// </summary>
    /// <param name="id">Customer ID</param>
    /// <returns>Customer if found, null otherwise</returns>
    Task<Customer?> GetCustomerByIdAsync(int id);

    /// <summary>
    /// Create a new customer
    /// </summary>
    /// <param name="request">Customer creation details</param>
    /// <returns>Newly created customer</returns>
    Task<Customer> CreateCustomerAsync(CreateCustomerRequest request);

    /// <summary>
    /// Update an existing customer
    /// </summary>
    /// <param name="id">Customer ID</param>
    /// <param name="request">Updated customer details</param>
    /// <returns>Updated customer if found, null otherwise</returns>
    Task<Customer?> UpdateCustomerAsync(int id, UpdateCustomerRequest request);

    /// <summary>
    /// Delete a customer
    /// </summary>
    /// <param name="id">Customer ID</param>
    /// <returns>True if deleted, false if not found</returns>
    Task<bool> DeleteCustomerAsync(int id);

    /// <summary>
    /// Search customers by email
    /// </summary>
    /// <param name="email">Email to search for</param>
    /// <returns>Customers matching the email</returns>
    Task<IEnumerable<Customer>> SearchByEmailAsync(string email);
}
