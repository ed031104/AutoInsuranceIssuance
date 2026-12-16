using System.ComponentModel.DataAnnotations;

namespace AutoInsuranceIssuance.Domain.Entities;

public class Coverage
{
    [Required] public int Id { get; init; }
    [Required] public string Name { get; init; }
    [Required] public string Description { get; init; }
    [Required] public decimal Ammount { get; init; }
    [Required] public bool IsActive { get; init; } = true;
    public ICollection<Policy> Policies { get; init; } = new List<Policy>();

    private Coverage()
    {
    }

    public Coverage(string name, string description, decimal ammount, int? id = null!, bool isActive = true)
    {
        if (id is not null)
        {
            Id = id.Value;
        }

        Name = name;
        Description = description;
        Ammount = ammount < 0 ? throw new ArgumentOutOfRangeException(nameof(ammount)) : ammount;
        IsActive = isActive;
    }
}