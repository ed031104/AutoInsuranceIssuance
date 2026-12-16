using System.ComponentModel.DataAnnotations;

namespace AutoInsuranceIssuance.Domain.Entities;

public class Policy
{
    public int Id { get; init; }

    [Required] public string Number { get; init; }

    [Required] public DateTime DateOfIssue { get; init; }

    [Required] public decimal SumInsured { get; init; }

    [Required] public decimal TotalPremium { get; private set; }

    [Required] public bool IsActive { get; private set; } = true;

    [Required] public int CustomerId { get; init; }

    public Customer Customer { get; init; } = null!;

    [Required] public int VehicleId { get; init; }

    public Vehicle Vehicle { get; init; } = null!;

    public ICollection<Coverage> Coverages { get; init; } = new List<Coverage>();

    public void Cancel()
    {
        IsActive = false;
    }
    public void CalculateTotalPremium(IEnumerable<Coverage> coverages)
    {
        AssignCoverages(coverages);
        TotalPremium = Coverages.Sum(c => c.Ammount);
    }

    private void AssignCoverages(IEnumerable<Coverage> coverages)
    {
        ArgumentNullException.ThrowIfNull(coverages, nameof(coverages));
        var coverageList = coverages.ToList();
        Coverages.Clear();

        foreach (var coverage in coverageList)
        {
            Coverages.Add(coverage);
        }
    }

    #region constructors

    public Policy()
    {
    }

    private Policy(string number, Customer customer, Vehicle vehicle, DateTime dateOfIssue, decimal sumInsured,
        bool isActive = true)
    {
        ArgumentException.ThrowIfNullOrEmpty(number, nameof(number));

        Number = number;
        Customer = customer;
        Vehicle = vehicle;
        DateOfIssue = dateOfIssue;
        SumInsured = sumInsured < 0 ? throw new ArgumentOutOfRangeException(nameof(sumInsured)) : sumInsured;
        IsActive = isActive;
    }

    public static Policy Create(string number, Customer customer, Vehicle vehicle, DateTime dateOfIssue,
        decimal sumInsured, bool isActive = true)
    {
        return new Policy(number, customer, vehicle, dateOfIssue, sumInsured, isActive);
    }

    #endregion
}