using Microsoft.AspNetCore.Mvc;
using TatumBank.BLL.Common;

namespace TatumBank.Api.Extensions;
public static class ResultExtensions
{
    public static IActionResult ToActionResult<T>(this Result<T> result) =>
        new ObjectResult(result) { StatusCode = StatusCodeFor(result.Kind) };

    private static int StatusCodeFor(ResultKind kind) => kind switch
    {
        ResultKind.Ok => 200,
        ResultKind.Created => 201,
        ResultKind.Accepted => 202,
        ResultKind.Validation => 400,
        ResultKind.Unauthorized => 401,
        ResultKind.Forbidden => 403,
        ResultKind.NotFound => 404,
        ResultKind.Conflict => 409,
        ResultKind.Unprocessable => 422,
        _ => 500
    };
}