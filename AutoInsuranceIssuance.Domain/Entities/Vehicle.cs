using System.ComponentModel.DataAnnotations;

namespace AutoInsuranceIssuance.Domain.Entities;

public class Vehicle
{
    public int Id { get; init; }
    
    [Required]
    public string Name { get; init; }
    
    [Required]
    public string Model {get; init;}
    
    public string Year{get; init;}
    
    public decimal CommercialValue {get; init;}
    
    public ICollection<Policy> Policies {get; init;} = new List<Policy>();
    
    private Vehicle()
    {
    }

    public Vehicle(int id, string name, string model, string year, decimal commercialValue)
    {
        
        Id = id;
        Name = name;
        Model = model;
        Year = year;
        CommercialValue = commercialValue < 0 ? throw new ArgumentOutOfRangeException(nameof(commercialValue)) : commercialValue;
    }
}