using System.ComponentModel.DataAnnotations;

namespace AutoInsuranceIssuance.Domain.Entities;

public class Policy
{
    public int id {get; init;}
    
    [Required]
    public string Number {get; init;}
    
    [Required]
    public Customer Customer  {get; init;}
    
    [Required]
    public Vehicle Vehicle  {get; init;}
    
    [Required]
    public DateTime DateOfIssue {get; init;}
    
    [Required]
    public decimal SumInsured  {get; init;}
    
    [Required]
    public decimal TotalPremium  {get; init;}

    private Policy()
    {
    }
    
    private Policy(string number, Customer customer, Vehicle vehicle, DateTime dateOfIssue, decimal sumInsured, decimal totalPremium)
    {
        ArgumentException.ThrowIfNullOrEmpty(number, nameof(number));
        
        Number = number;
        Customer = customer;
        Vehicle = vehicle;
        DateOfIssue = dateOfIssue;
        SumInsured = sumInsured < 0 ? throw new ArgumentOutOfRangeException(nameof(sumInsured)) : sumInsured;
        TotalPremium = totalPremium < 0 ? throw new ArgumentOutOfRangeException(nameof(totalPremium)) : totalPremium;
    }
    
    public static Policy Create(string number, Customer customer, Vehicle vehicle, DateTime dateOfIssue, decimal sumInsured, decimal totalPremium)
    {
        return new Policy(number, customer, vehicle, dateOfIssue, sumInsured, totalPremium);
    }
}