using AutoInsuranceIssuance.Domain.Entities;

namespace AutoInsuranceIssuance.Application.Abstractions.Persistence;

public interface IPolicyRepository
{
    /// <summary>Retrieves a policy by its policy number.</summary>
    /// <param name="policyNumber">The policy number to search for.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The policy matching the specified policy number.</returns>
    Task<Policy?> GetPolicy(
        string policyNumber,
        CancellationToken cancellationToken = default
    );

    /// <summary>Retrieves a policy by its numeric policy number.</summary>
    /// <param name="policyNumber">The numeric policy number to search for.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The policy matching the specified policy number.</returns>
    Task<Policy?> GetPolicy(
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

    /// <summary>Cancels a policy by its policy number.</summary>
    /// <param name="id">The policy number of the policy to cancel.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The canceled policy.</returns>
    /// <remarks> This method marks the policy as canceled in the database. It does not delete the policy record but updates its status to indicate that it is no longer active. </remarks>
    Task<Policy> CancelPolicy(int id, CancellationToken cancellationToken = default);
    
    /// <summary>Generates a unique policy number.</summary>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>A unique policy number as a string.</returns>
    /// <remarks> This method generates a unique policy number based on the current date and time, ensuring that each generated number is unique and sequential. The format of the policy number is "POL-yyyy-xxxxxx", where "yyyy" represents the current year and "xxxxxx" is a zero-padded sequence number. </remarks>
    Task<string> GeneratePolicyNumberAsync(CancellationToken cancellationToken = default);
}