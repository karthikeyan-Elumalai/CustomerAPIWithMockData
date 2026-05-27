namespace CustomerAPI.Core.Data;

using CustomerAPI.Core.Models;

/// <summary>
/// Mock data provider with in-memory customer storage
/// </summary>
public class MockDataProvider
{
    private static readonly object _lock = new();
    private static List<Customer> _customers = new();
    private static int _nextId = 1;

    /// <summary>
    /// Initialize mock data provider with sample data
    /// </summary>
    public MockDataProvider()
    {
        lock (_lock)
        {
            if (_customers.Count == 0)
            {
                InitializeMockData();
            }
        }
    }

    /// <summary>
    /// Reset mock data to the initial state.
    /// Useful for test isolation.
    /// </summary>
    public static void ResetMockData()
    {
        lock (_lock)
        {
            InitializeMockData();
        }
    }

    /// <summary>
    /// Initialize with mock customer data
    /// </summary>
    private static void InitializeMockData()
    {
        _nextId = 1;
        _customers = new List<Customer>
        {
            new Customer
            {
                Id = _nextId++,
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@example.com",
                PhoneNumber = "555-0101",
                Address = "123 Main St",
                City = "New York",
                State = "NY",
                PostalCode = "10001",
                CreatedDate = DateTime.UtcNow.AddDays(-30),
                IsActive = true
            },
            new Customer
            {
                Id = _nextId++,
                FirstName = "Jane",
                LastName = "Smith",
                Email = "jane.smith@example.com",
                PhoneNumber = "555-0102",
                Address = "456 Oak Ave",
                City = "Los Angeles",
                State = "CA",
                PostalCode = "90001",
                CreatedDate = DateTime.UtcNow.AddDays(-20),
                IsActive = true
            },
            new Customer
            {
                Id = _nextId++,
                FirstName = "Robert",
                LastName = "Johnson",
                Email = "robert.johnson@example.com",
                PhoneNumber = "555-0103",
                Address = "789 Pine Rd",
                City = "Chicago",
                State = "IL",
                PostalCode = "60601",
                CreatedDate = DateTime.UtcNow.AddDays(-10),
                IsActive = true
            },
            new Customer
            {
                Id = _nextId++,
                FirstName = "Sarah",
                LastName = "Williams",
                Email = "sarah.williams@example.com",
                PhoneNumber = "555-0104",
                Address = "321 Elm St",
                City = "Houston",
                State = "TX",
                PostalCode = "77001",
                CreatedDate = DateTime.UtcNow.AddDays(-5),
                IsActive = true
            },
            new Customer
            {
                Id = _nextId++,
                FirstName = "Michael",
                LastName = "Brown",
                Email = "michael.brown@example.com",
                PhoneNumber = "555-0105",
                Address = "654 Maple Dr",
                City = "Phoenix",
                State = "AZ",
                PostalCode = "85001",
                CreatedDate = DateTime.UtcNow,
                IsActive = true
            }
        };
    }

    /// <summary>
    /// Get all customers
    /// </summary>
    public IEnumerable<Customer> GetAllCustomers()
    {
        lock (_lock)
        {
            return _customers.ToList();
        }
    }

    /// <summary>
    /// Get customer by ID
    /// </summary>
    public Customer? GetCustomerById(int id)
    {
        lock (_lock)
        {
            return _customers.FirstOrDefault(c => c.Id == id);
        }
    }

    /// <summary>
    /// Add a new customer
    /// </summary>
    public Customer AddCustomer(Customer customer)
    {
        lock (_lock)
        {
            customer.Id = _nextId++;
            _customers.Add(customer);
            return customer;
        }
    }

    /// <summary>
    /// Delete a customer
    /// </summary>
    public bool DeleteCustomer(int id)
    {
        lock (_lock)
        {
            var customer = _customers.FirstOrDefault(c => c.Id == id);
            if (customer != null)
            {
                _customers.Remove(customer);
                return true;
            }
            return false;
        }
    }
}
