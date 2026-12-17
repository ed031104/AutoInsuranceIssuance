namespace AutoInsuranceIssuance.Application.Common;

public enum ErrorCode
{
    None,
    BusinessRuleViolation,
    
    CustomerNotFound,
    CustomerAlreadyExists,
    DuplicateCustomer,
    CustomerHasPolicies,
    
    VehicleNotFound,
    DuplicateVehicle,
    VehicleHasPolicies,
    
    CoverageNotFound,
    DucplicateCoverage,
    CoverageHasPolicies,
    
    PolicyNotFound,
    PolicyDuplicate,
    PolicyCreationFailed,
    InternalServerError,
    InvalidPolicyId,
    InvalidInput,
    PolicyEmptyCoverages
}