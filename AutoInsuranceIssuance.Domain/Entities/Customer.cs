using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;

namespace AutoInsuranceIssuance.Domain.Entities;

public class Customer
{
    public int Id { get; init; }

    [Required] public string Name { get; init; }

    [Required] public string Identification { get; init; }

    [Required] public string Email { get; init; }

    [Required] public bool IsActive { get; init; } = true;

    public ICollection<Policy> Policies { get; init; } = new List<Policy>();


    private Customer()
    {
    }

    public Customer(int id, string name, string identification, string email, bool isActive = true)
    {
        Id = id;
        Name = name;
        Identification = identification;
        Email = email;
        IsActive = isActive;
    }
}