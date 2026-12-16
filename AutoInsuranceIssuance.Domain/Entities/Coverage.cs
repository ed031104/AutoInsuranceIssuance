namespace AutoInsuranceIssuance.Domain.Entities;

public class Coverage
{
    public int Id { get; init; }
    public string Name { get; init; }
    public string Description { get; init; }
    public decimal Ammount { get; init; }
    public ICollection<Policy> Policies { get; init; } = new List<Policy>();

    private Coverage()
    {
    }

    public Coverage(string name, string description, decimal ammount, int? id = null!)
    {
        if (id is not null)
        {
            Id = id.Value;
        }

        Name = name;
        Description = description;
        Ammount = ammount < 0 ? throw new ArgumentOutOfRangeException(nameof(ammount)) : ammount;
    }
}