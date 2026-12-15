using System.ComponentModel.DataAnnotations;

namespace AutoInsuranceIssuance.Domain.Entities;

public class Customer
{
    public int Id {get; init;}
    
    [Required]
    public string Name {get; init;}
    
    [Required]
    public string Identification {get; init;}
    
    [Required]
    public string Email {get; init;}
    
    private Customer()
    {
    }
    
    public Customer(int id, string name, string identification, string email)
    {
        Id = id;
        Name = name;
        Identification = identification;
        Email = email;
    }
}