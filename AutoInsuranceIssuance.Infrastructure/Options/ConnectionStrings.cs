using System.ComponentModel.DataAnnotations;

namespace AutoInsuranceIssuance.Infrastructure.Options;

public sealed class ConnectionStrings
{
    public const string SectionName = "ConnectionStrings";
    [Required] public string DefaultConnection { get; init; } = string.Empty;
}