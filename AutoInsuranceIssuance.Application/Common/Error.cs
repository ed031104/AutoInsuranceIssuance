namespace AutoInsuranceIssuance.Application.Common;

public sealed record Error(string Code, string Description, Errortype Type)
{
    public static Error Validation(string code, string description) => new(code, description, Errortype.Validation);
    public static Error NotFound(string code, string description) => new(code, description, Errortype.NotFound);
    public static Error Conflict(string code, string description) => new(code, description, Errortype.Conflict);
    public static Error BusinessRule(string code, string description) => new(code, description, Errortype.BusinessRule);
}