namespace CustomerAPI.API.Controllers;

using Microsoft.AspNetCore.Mvc;
using CustomerAPI.Core.Services;
using CustomerAPI.Core.Models;

/// <summary>
/// API endpoints for customer management
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;
    private readonly ILogger<CustomersController> _logger;

    /// <summary>
    /// Initialize the customers controller
    /// </summary>
    public CustomersController(ICustomerService customerService, ILogger<CustomersController> logger)
    {
        _customerService = customerService;
        _logger = logger;
    }

    /// <summary>
    /// Get all customers
    /// </summary>
    /// <returns>List of all customers</returns>
    /// <response code="200">Returns the list of customers</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Customer>>> GetAllCustomers()
    {
        _logger.LogInformation("Getting all customers");
        var customers = await _customerService.GetAllCustomersAsync();
        return Ok(customers);
    }

    /// <summary>
    /// Get a specific customer by ID
    /// </summary>
    /// <param name="id">Customer ID</param>
    /// <returns>Customer details if found</returns>
    /// <response code="200">Returns the customer</response>
    /// <response code="404">Customer not found</response>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Customer>> GetCustomerById(int id)
    {
        _logger.LogInformation("Getting customer with ID: {CustomerId}", id);
        
        var customer = await _customerService.GetCustomerByIdAsync(id);
        if (customer == null)
        {
            _logger.LogWarning("Customer with ID {CustomerId} not found", id);
            return NotFound(new { message = $"Customer with ID {id} not found" });
        }

        return Ok(customer);
    }

    /// <summary>
    /// Create a new customer
    /// </summary>
    /// <param name="request">Customer creation details</param>
    /// <returns>Newly created customer</returns>
    /// <response code="201">Customer created successfully</response>
    /// <response code="400">Invalid request data</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Customer>> CreateCustomer([FromBody] CreateCustomerRequest request)
    {
        _logger.LogInformation("Creating new customer: {Email}", request.Email);

        try
        {
            var customer = await _customerService.CreateCustomerAsync(request);
            return CreatedAtAction(nameof(GetCustomerById), new { id = customer.Id }, customer);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("Invalid customer data: {Message}", ex.Message);
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Update an existing customer
    /// </summary>
    /// <param name="id">Customer ID</param>
    /// <param name="request">Updated customer details</param>
    /// <returns>Updated customer</returns>
    /// <response code="200">Customer updated successfully</response>
    /// <response code="404">Customer not found</response>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Customer>> UpdateCustomer(int id, [FromBody] UpdateCustomerRequest request)
    {
        _logger.LogInformation("Updating customer with ID: {CustomerId}", id);

        var customer = await _customerService.UpdateCustomerAsync(id, request);
        if (customer == null)
        {
            _logger.LogWarning("Customer with ID {CustomerId} not found for update", id);
            return NotFound(new { message = $"Customer with ID {id} not found" });
        }

        return Ok(customer);
    }

    /// <summary>
    /// Delete a customer
    /// </summary>
    /// <param name="id">Customer ID</param>
    /// <returns>No content</returns>
    /// <response code="204">Customer deleted successfully</response>
    /// <response code="404">Customer not found</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteCustomer(int id)
    {
        _logger.LogInformation("Deleting customer with ID: {CustomerId}", id);

        var result = await _customerService.DeleteCustomerAsync(id);
        if (!result)
        {
            _logger.LogWarning("Customer with ID {CustomerId} not found for deletion", id);
            return NotFound(new { message = $"Customer with ID {id} not found" });
        }

        return NoContent();
    }

    /// <summary>
    /// Search customers by email
    /// </summary>
    /// <param name="email">Email to search for</param>
    /// <returns>Customers matching the email</returns>
    /// <response code="200">Returns matching customers</response>
    [HttpGet("search/email")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Customer>>> SearchByEmail([FromQuery] string email)
    {
        _logger.LogInformation("Searching customers by email: {Email}", email);
        
        var customers = await _customerService.SearchByEmailAsync(email);
        return Ok(customers);
    }
}
