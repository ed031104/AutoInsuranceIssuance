using AutoInsuranceIssuance.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace AutoInsuranceIssuance.extension;

public static class ResultExtensions
{
    public static ActionResult ToProblemDetails<T>(this Result<T> result)
    {
        if (result.IsSuccess || result.Error is null)
            throw new InvalidOperationException("No se puede convertir un resultado exitoso en error.");

        var statusCode = result.Error.Type switch
        {
            Errortype.Validation => StatusCodes.Status400BadRequest,
            Errortype.NotFound => StatusCodes.Status404NotFound,
            Errortype.Conflict => StatusCodes.Status409Conflict,
            Errortype.BusinessRule => StatusCodes.Status422UnprocessableEntity,
            _ => StatusCodes.Status500InternalServerError
        };

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = result.Error.Code,
            Detail = result.Error.Description
        };

        return new ObjectResult(problemDetails)
        {
            StatusCode = statusCode
        };
    }
}