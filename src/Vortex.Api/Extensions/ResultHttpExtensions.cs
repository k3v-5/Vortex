using System;
using Microsoft.AspNetCore.Http;
using Vortex.Common.Results;

namespace Vortex.Api.Extensions;

public static class ResultHttpExtensions
{
    public static IResult ToHttpResult<T>(this Result<T> result)
    {
        if (result.IsSuccess)
        {
            return Results.Ok(result.Value);
        }

        var code = (result.ErrorCode ?? string.Empty).Trim().ToUpperInvariant();
        var body = new { error = result.Error, errorCode = result.ErrorCode };

        if (code is "NOT_FOUND" || code.EndsWith("_NOT_FOUND", StringComparison.Ordinal))
        {
            return Results.NotFound(body);
        }

        if (code is "FORBIDDEN" or "ACCESS_DENIED" or "AUTH-403" or "AUTH_COMPANY_ACCESS_DENIED" or "PERMISSION_DENIED" or "TENANT_MISMATCH" or "CROSS_TENANT_FORBIDDEN")
        {
            return Results.Json(body, statusCode: StatusCodes.Status403Forbidden);
        }

        if (code is "CONFLICT" or "DUPLICATE")
        {
            return Results.Conflict(body);
        }

        return Results.BadRequest(body);
    }
}
