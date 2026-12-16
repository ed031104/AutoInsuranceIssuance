
using AutoInsuranceIssuance.Domain.Entities;

namespace AutoInsuranceIssuance.Application.Abstractions.Persistence;

public interface IPolicyRepository
{
    /// <summary>Retrieves a policy by its policy number.</summary>
    /// <param name="policyNumber">The policy number to search for.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The policy matching the specified policy number.</returns>
    Task<Policy> GetPolicy(
        string policyNumber,
        CancellationToken cancellationToken = default
    );

    /// <summary>Retrieves a policy by its numeric policy number.</summary>
    /// <param name="policyNumber">The numeric policy number to search for.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The policy matching the specified policy number.</returns>
    Task<Policy> GetPolicy(
        int policyNumber,
        CancellationToken cancellationToken = default
    );

    /// <summary>Retrieves all policies.</summary>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>A collection of policies.</returns>
    Task<IEnumerable<Policy>> GetPolicies(CancellationToken cancellationToken = default);

    /// <summary>Creates a policy.</summary>
    /// <param name="policy">The policy to create.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The created policy.</returns>
    Task<Policy> CreatePolicy(
        Policy policy,
        CancellationToken cancellationToken = default
    );

    /// <summary>Updates an existing policy.</summary>
    /// <param name="policy">The policy with the updated values.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The updated policy.</returns>
    Task<Policy> UpdatePolicy(
        Policy policy,
        CancellationToken cancellationToken = default
    );
}