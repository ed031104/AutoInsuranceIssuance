namespace AutoInsuranceIssuance.Application.Common;

public sealed record Error(ErrorCode Code, string Description, Errortype Type)
{
    public static Error Validation(ErrorCode code, string description) => new(code, description, Errortype.Validation);
    public static Error NotFound(ErrorCode code, string description) => new(code, description, Errortype.NotFound);
    public static Error Conflict(ErrorCode code, string description) => new(code, description, Errortype.Conflict);
    public static Error BusinessRule(ErrorCode code, string description) => new(code, description, Errortype.BusinessRule);
}