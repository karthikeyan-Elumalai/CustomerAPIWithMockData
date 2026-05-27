namespace CustomerAPI.Core.Models;

/// <summary>
/// Represents a customer entity
/// </summary>
public class Customer
{
    /// <summary>
    /// Unique identifier for the customer
    /// </summary>
    public int Id { get; set; }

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

    /// <summary>
    /// Date the customer record was created
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// Date the customer record was last modified
    /// </summary>
    public DateTime? ModifiedDate { get; set; }

    /// <summary>
    /// Indicates if the customer is active
    /// </summary>
    public bool IsActive { get; set; }
}
