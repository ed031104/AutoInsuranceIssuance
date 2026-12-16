namespace AutoInsuranceIssuance.Application.Common;

public enum ErrorCode
{
    None,
    CustomerNotFound,
    VehicleNotFound,
    CoverageNotFound,
    
    PolicyNotFound,
    PolicyDuplicate,
    PolicyEmptyCoverages,
    PolicyCreationFailed,
    InternalServerError,
    InvalidPolicyId
}