namespace Finance.Api.Common.Errors;

public static class ErrorExtensions
{
    public static IResult ToProblem(this Error error) => error switch
    {
        { Type: ErrorType.Validation, Details: not null } => TypedResults.ValidationProblem(error.Details),
        _ => TypedResults.Problem(
            title: error.Code,
            detail: error.Message,
            statusCode: error.Type switch
            {
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status500InternalServerError
            })
    };
}