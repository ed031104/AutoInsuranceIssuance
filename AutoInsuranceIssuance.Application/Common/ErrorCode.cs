namespace AutoInsuranceIssuance.Application.Common;

public enum ErrorCode
{
    None,
    BusinessRuleViolation,
    
    CustomerNotFound,
    CustomerAlreadyExists,
    DuplicateCustomer,
    
    VehicleNotFound,
    DuplicateVehicle,
    
    CoverageNotFound,
    DucplicateCoverage,
    
    PolicyNotFound,
    PolicyDuplicate,
    PolicyCreationFailed,
    InternalServerError,
    InvalidPolicyId,
    InvalidInput,
    PolicyEmptyCoverages
}