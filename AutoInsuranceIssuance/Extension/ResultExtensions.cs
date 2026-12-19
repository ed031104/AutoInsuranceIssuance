using AutoInsuranceIssuance.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace AutoInsuranceIssuance.extension;

public static class ResultExtensions
{
    public static ActionResult ToProblemDetails<T>(this ResultT<T> resultT)
    {
        if (resultT.IsSuccess || resultT.Error is null)
            throw new InvalidOperationException("can't convert a successful result to an error.");

        var statusCode = GetTypeError(resultT.Error.Type);

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = Enum.GetName(resultT.Error.Code),
            Detail = resultT.Error.Description
        };

        return new ObjectResult(problemDetails)
        {
            StatusCode = statusCode
        };
    }


    public static ActionResult ToProblemDetails(this Result resultT)
    {
        if (resultT.IsSuccess || resultT.Error is null)
            throw new InvalidOperationException("can't convert a successful result to an error.");

        var statusCode = GetTypeError(resultT.Error.Type);

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = Enum.GetName(resultT.Error.Code),
            Detail = resultT.Error.Description
        };

        return new ObjectResult(problemDetails)
        {
            StatusCode = statusCode
        };
    }

    public static int GetTypeError(Errortype type)
    {
        return type switch
        {
            Errortype.Validation => StatusCodes.Status400BadRequest,
            Errortype.BadRequest => StatusCodes.Status400BadRequest,
            Errortype.Forbidden => StatusCodes.Status403Forbidden,
            Errortype.NotFound => StatusCodes.Status404NotFound,
            Errortype.Conflict => StatusCodes.Status409Conflict,
            Errortype.BusinessRule => StatusCodes.Status422UnprocessableEntity,
            _ => StatusCodes.Status500InternalServerError
        };
    }
}