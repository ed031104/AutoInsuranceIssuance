using System.ComponentModel.DataAnnotations;

namespace AutoInsuranceIssuance.Domain.Entities;

public class Vehicle
{
    public int Id { get; init; }

    [Required] public string Plate { get; init; }

    [Required] public string Brand { get; init; }

    [Required] public string Model { get; init; }

    [Required]
    [MaxLength(4)]
    public string Year { get; init; }

    public decimal CommercialValue { get; init; }

    [Required] public bool IsActive { get; init; } = true;

    public ICollection<Policy> Policies { get; init; } = new List<Policy>();

    private Vehicle()
    {
    }

    public Vehicle(string plate, string brand, string model, string year, decimal commercialValue, bool isActive = true,
        int? id = null)
    {
        if (id is not null)
        {
            Id = (int)id;
        }

        Plate = plate;
        Brand = brand;
        Model = model;
        Year = year;
        CommercialValue = commercialValue < 0
            ? throw new ArgumentOutOfRangeException(nameof(commercialValue))
            : commercialValue;
        IsActive = isActive;
    }
}