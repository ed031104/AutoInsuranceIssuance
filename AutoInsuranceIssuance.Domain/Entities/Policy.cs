using System.ComponentModel.DataAnnotations;

namespace AutoInsuranceIssuance.Domain.Entities;

public class Policy
{
    public int Id { get; init; }

    [Required] public string Number { get; init; }

    [Required] public DateTime DateOfIssue { get; init; }

    [Required] public decimal SumInsured { get; init; }

    [Required] public decimal TotalPremium { get; private set; }

    [Required] public int CustomerId { get; init; }

    public Customer Customer { get; init; } = null!;

    [Required] public int VehicleId { get; init; }

    public Vehicle Vehicle { get; init; } = null!;

    public ICollection<Coverage> Coverages { get; init; } = new List<Coverage>();

    public void AssignCoverages(IEnumerable<Coverage> coverages)
    {
        ArgumentNullException.ThrowIfNull(coverages, nameof(coverages));
        var coverageList = coverages.ToList();
        Coverages.Clear();

        foreach (var coverage in coverageList)
        {
            Coverages.Add(coverage);
        }
    }

    public void CalculateTotalPremium()
    {
        TotalPremium = Coverages.Sum(c => c.Ammount);
    }

    private Policy()
    {
    }

    #region constructors

    private Policy(string number, Customer customer, Vehicle vehicle, DateTime dateOfIssue, decimal sumInsured,
        decimal totalPremium)
    {
        ArgumentException.ThrowIfNullOrEmpty(number, nameof(number));

        Number = number;
        Customer = customer;
        Vehicle = vehicle;
        DateOfIssue = dateOfIssue;
        SumInsured = sumInsured < 0 ? throw new ArgumentOutOfRangeException(nameof(sumInsured)) : sumInsured;
        TotalPremium = totalPremium < 0 ? throw new ArgumentOutOfRangeException(nameof(totalPremium)) : totalPremium;
    }

    public static Policy Create(string number, Customer customer, Vehicle vehicle, DateTime dateOfIssue,
        decimal sumInsured, decimal totalPremium)
    {
        return new Policy(number, customer, vehicle, dateOfIssue, sumInsured, totalPremium);
    }

    #endregion
}