using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Extensions;

internal static class EndpointTenantResolver
{
    internal static int ResolveStrictCompanyId(
        int? queryCompanyId,
        int? headerCompanyId,
        int? bodyCompanyId,
        ITenantContext tenantContext)
    {
        if (tenantContext.CurrentCompanyId > 0)
        {
            if (headerCompanyId.HasValue && headerCompanyId.Value > 0 && headerCompanyId.Value != tenantContext.CurrentCompanyId)
                return 0;

            if (queryCompanyId.HasValue && queryCompanyId.Value > 0 && queryCompanyId.Value != tenantContext.CurrentCompanyId)
                return 0;

            if (bodyCompanyId.HasValue && bodyCompanyId.Value > 0 && bodyCompanyId.Value != tenantContext.CurrentCompanyId)
                return 0;

            return tenantContext.CurrentCompanyId;
        }

        if (headerCompanyId.HasValue && queryCompanyId.HasValue && headerCompanyId.Value != queryCompanyId.Value)
            return 0;

        int? explicitScope = queryCompanyId is > 0
            ? queryCompanyId
            : (headerCompanyId is > 0 ? headerCompanyId : null);

        if (explicitScope.HasValue)
        {
            if (bodyCompanyId.HasValue && bodyCompanyId.Value > 0 && bodyCompanyId.Value != explicitScope.Value)
                return 0;

            return explicitScope.Value;
        }

        return 0;
    }

    internal static string ResolveActor(string? requestedUser, ITenantContext tenantContext) =>
        !string.IsNullOrWhiteSpace(requestedUser)
            ? requestedUser.Trim()
            : (!string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? tenantContext.CurrentUser.Trim() : "SYSTEM");

    internal static async Task<IResult?> ValidateRequestAsync<TRequest>(
        IValidator<TRequest> validator,
        TRequest model,
        CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(model, ct);
        if (validation.IsValid)
            return null;

        var errors = validation.Errors
            .Select(e => new { e.PropertyName, e.ErrorMessage })
            .ToArray();
        return Results.BadRequest(new { error = validation.Errors[0].ErrorMessage, errors });
    }

    internal static IResult MapFailure<T>(Result<T> result, bool notFoundOnMissing = true) =>
        result.ErrorCode switch
        {
            "NOT_FOUND" when notFoundOnMissing => Results.NotFound(new { error = result.Error }),
            "CONFLICT" => Results.Conflict(new { error = result.Error }),
            _ => Results.BadRequest(new { error = result.Error })
        };

    internal static IResult MapException(Exception ex)
    {
        if (ex is ArgumentException or InvalidOperationException)
        {
            return Results.BadRequest(new { error = ex.Message });
        }

        if (ex is System.Collections.Generic.KeyNotFoundException)
        {
            return Results.NotFound(new { error = "El recurso solicitado no fue encontrado." });
        }

        if (ex is UnauthorizedAccessException)
        {
            return Results.Forbid();
        }

        Trace.TraceError($"[Vortex.Api] Unhandled endpoint exception ({ex.GetType().Name}): {ex.Message}");
        return Results.Json(
            new { error = "Ocurrió un error interno al procesar la solicitud.", code = "INTERNAL_ERROR" },
            statusCode: StatusCodes.Status500InternalServerError);
    }
}
