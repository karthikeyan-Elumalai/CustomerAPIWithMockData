namespace CustomerAPI.Core.Models;

/// <summary>
/// Data transfer object for creating a new customer
/// </summary>
public class CreateCustomerRequest
{
    /// <summary>
    /// Customer's first name
    /// </summary>
    public required string FirstName { get; set; }

    /// <summary>
    /// Customer's last name
    /// </summary>
    public required string LastName { get; set; }

    /// <summary>
    /// Customer's email address
    /// </summary>
    public required string Email { get; set; }

    /// <summary>
    /// Customer's phone number
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Customer's street address
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// Customer's city
    /// </summary>
    public string? City { get; set; }

    /// <summary>
    /// Customer's state/province
    /// </summary>
    public string? State { get; set; }

    /// <summary>
    /// Customer's postal code
    /// </summary>
    public string? PostalCode { get; set; }
}

/// <summary>
/// Data transfer object for updating an existing customer
/// </summary>
public class UpdateCustomerRequest
{
    /// <summary>
    /// Customer's first name
    /// </summary>
    public string? FirstName { get; set; }

    /// <summary>
    /// Customer's last name
    /// </summary>
    public string? LastName { get; set; }

    /// <summary>
    /// Customer's email address
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Customer's phone number
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Customer's street address
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// Customer's city
    /// </summary>
    public string? City { get; set; }

    /// <summary>
    /// Customer's state/province
    /// </summary>
    public string? State { get; set; }

    /// <summary>
    /// Customer's postal code
    /// </summary>
    public string? PostalCode { get; set; }
}
