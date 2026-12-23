using System;
using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.Authorization;
using Vortex.Application.Features.Authorization.DTOs;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Security;

/// <summary>
/// RBAC, Multitenant Access and Permission Matrix endpoints mounted on the System Administration route group.
/// </summary>
public static class SystemAdministrationRbacEndpoints
{
    private static readonly CreateSystemUserCommandValidator CreateUserValidator = new();
    private static readonly UpdateSystemUserCommandValidator UpdateUserValidator = new();
    private static readonly AdminResetUserPasswordCommandValidator ResetPasswordValidator = new();
    private static readonly AssignUserCompaniesCommandValidator AssignCompaniesValidator = new();
    private static readonly AssignUserRolesCommandValidator AssignRolesValidator = new();
    private static readonly CreateSecurityRoleCommandValidator CreateRoleValidator = new();
    private static readonly UpdateRolePermissionsCommandValidator UpdateRolePermissionsValidator = new();

    public static RouteGroupBuilder MapRbacAdministrationEndpoints(this RouteGroupBuilder group)
    {
        // 1. Users list and details
        group.MapGet("/users", async (
            [FromQuery] int? companyId,
            IRbacAdministrationService service,
            CancellationToken ct) =>
        {
            var result = await service.GetUsersAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : MapFailure(result);
        }).WithName("Rbac_GetUsers");

        group.MapGet("/users/{id:int}", async (
            int id,
            IRbacAdministrationService service,
            CancellationToken ct) =>
        {
            var result = await service.GetUserByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : MapFailure(result, defaultNotFound: true);
        }).WithName("Rbac_GetUserById");

        group.MapPost("/users", async (
            [FromBody] CreateSystemUserCommand command,
            IRbacAdministrationService service,
            CancellationToken ct) =>
        {
            if (await ValidateAsync(CreateUserValidator, command, ct) is { } validationError)
                return validationError;

            var result = await service.CreateUserAsync(command, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : MapFailure(result);
        }).WithName("Rbac_CreateUser");

        group.MapPut("/users/{id:int}", async (
            int id,
            [FromBody] UpdateSystemUserCommand command,
            IRbacAdministrationService service,
            CancellationToken ct) =>
        {
            if (await ValidateAsync(UpdateUserValidator, command, ct) is { } validationError)
                return validationError;

            var result = await service.UpdateUserAsync(id, command, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : MapFailure(result);
        }).WithName("Rbac_UpdateUser");

        group.MapDelete("/users/{id:int}", async (
            int id,
            IRbacAdministrationService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteUserAsync(id, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : MapFailure(result);
        }).WithName("Rbac_DeleteUser");

        group.MapPost("/users/{id:int}/reset-password", async (
            int id,
            [FromBody] AdminResetUserPasswordCommand command,
            IRbacAdministrationService service,
            CancellationToken ct) =>
        {
            if (await ValidateAsync(ResetPasswordValidator, command, ct) is { } validationError)
                return validationError;

            var result = await service.ResetUserPasswordAsync(id, command, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : MapFailure(result);
        }).WithName("Rbac_ResetUserPassword");

        // 2. Multitenant Company Access
        group.MapGet("/users/{id:int}/companies", async (
            int id,
            IRbacAdministrationService service,
            CancellationToken ct) =>
        {
            var result = await service.GetUserCompaniesAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : MapFailure(result);
        }).WithName("Rbac_GetUserCompanies");

        group.MapPut("/users/{id:int}/companies", async (
            int id,
            [FromBody] AssignUserCompaniesCommand command,
            IRbacAdministrationService service,
            CancellationToken ct) =>
        {
            if (await ValidateAsync(AssignCompaniesValidator, command, ct) is { } validationError)
                return validationError;

            var result = await service.AssignUserCompaniesAsync(id, command, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : MapFailure(result);
        }).WithName("Rbac_AssignUserCompanies");

        // 3. User Role Assignments
        group.MapGet("/users/{id:int}/roles", async (
            int id,
            [FromQuery] int? companyId,
            IRbacAdministrationService service,
            CancellationToken ct) =>
        {
            var result = await service.GetUserRolesAsync(id, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : MapFailure(result);
        }).WithName("Rbac_GetUserRoles");

        group.MapPut("/users/{id:int}/roles", async (
            int id,
            [FromBody] AssignUserRolesCommand command,
            IRbacAdministrationService service,
            CancellationToken ct) =>
        {
            if (await ValidateAsync(AssignRolesValidator, command, ct) is { } validationError)
                return validationError;

            var result = await service.AssignUserRolesAsync(id, command, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : MapFailure(result);
        }).WithName("Rbac_AssignUserRoles");

        // 4. Roles & Permissions Matrix
        group.MapGet("/roles", async (
            IRbacAdministrationService service,
            CancellationToken ct) =>
        {
            var result = await service.GetRolesAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : MapFailure(result);
        }).WithName("Rbac_GetRoles");

        group.MapPost("/roles", async (
            [FromBody] CreateSecurityRoleCommand command,
            IRbacAdministrationService service,
            CancellationToken ct) =>
        {
            if (await ValidateAsync(CreateRoleValidator, command, ct) is { } validationError)
                return validationError;

            var result = await service.CreateRoleAsync(command, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : MapFailure(result);
        }).WithName("Rbac_CreateRole");

        group.MapGet("/roles/{roleId:int}/permissions", async (
            int roleId,
            [FromQuery] int? companyId,
            IRbacAdministrationService service,
            CancellationToken ct) =>
        {
            var result = await service.GetRolePermissionsAsync(roleId, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : MapFailure(result);
        }).WithName("Rbac_GetRolePermissions");

        group.MapPut("/roles/{roleId:int}/permissions", async (
            int roleId,
            [FromBody] UpdateRolePermissionsCommand command,
            IRbacAdministrationService service,
            CancellationToken ct) =>
        {
            if (await ValidateAsync(UpdateRolePermissionsValidator, command, ct) is { } validationError)
                return validationError;

            var result = await service.UpdateRolePermissionsAsync(roleId, command, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : MapFailure(result);
        }).WithName("Rbac_UpdateRolePermissions");

        // 5. Menu Navigation Nodes for dynamic permission matrix tree
        group.MapGet("/navigation-nodes", async (
            IRbacAdministrationService service,
            CancellationToken ct) =>
        {
            var result = await service.GetNavigationNodesAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : MapFailure(result);
        }).WithName("Rbac_GetNavigationNodes");

        return group;
    }

    private static async System.Threading.Tasks.Task<IResult?> ValidateAsync<T>(
        IValidator<T> validator,
        T instance,
        CancellationToken ct)
    {
        if (instance == null)
            return Results.BadRequest(new { error = "Payload requerido.", code = "VALIDATION_ERROR" });

        var validation = await validator.ValidateAsync(instance, ct);
        if (validation.IsValid)
            return null;

        return Results.BadRequest(new
        {
            error = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
            code = "VALIDATION_ERROR"
        });
    }

    private static IResult MapFailure(Result result, bool defaultNotFound = false)
    {
        if (string.Equals(result.ErrorCode, "AUTH-403", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(result.ErrorCode, "FORBIDDEN", StringComparison.OrdinalIgnoreCase))
        {
            return Results.Json(new { error = result.Error, code = result.ErrorCode }, statusCode: StatusCodes.Status403Forbidden);
        }

        if (string.Equals(result.ErrorCode, "UNAUTHORIZED", StringComparison.OrdinalIgnoreCase))
        {
            return Results.Json(new { error = result.Error, code = result.ErrorCode }, statusCode: StatusCodes.Status401Unauthorized);
        }

        if (defaultNotFound ||
            string.Equals(result.ErrorCode, "USER_NOT_FOUND", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(result.ErrorCode, "ROLE_NOT_FOUND", StringComparison.OrdinalIgnoreCase))
        {
            return Results.NotFound(new { error = result.Error, code = result.ErrorCode });
        }

        return Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
    }

    private sealed class CreateSystemUserCommandValidator : AbstractValidator<CreateSystemUserCommand>
    {
        public CreateSystemUserCommandValidator()
        {
            RuleFor(x => x.Username).NotEmpty().MinimumLength(3).MaximumLength(100)
                .Matches(@"^[a-zA-Z0-9._-]+$").WithMessage("Username solo puede contener letras, números, puntos, guiones y guion bajo.");
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
            RuleFor(x => x.FullName).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(128);
            RuleFor(x => x.DefaultCompanyId).GreaterThan(0);
            RuleForEach(x => x.CompanyIds).GreaterThan(0).When(x => x.CompanyIds != null);
            RuleForEach(x => x.Roles).ChildRules(r =>
            {
                r.RuleFor(i => i.RoleId).GreaterThan(0);
                r.RuleFor(i => i.CompanyId).GreaterThan(0).When(i => i.CompanyId.HasValue);
            }).When(x => x.Roles != null);
        }
    }

    private sealed class UpdateSystemUserCommandValidator : AbstractValidator<UpdateSystemUserCommand>
    {
        public UpdateSystemUserCommandValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
            RuleFor(x => x.FullName).NotEmpty().MaximumLength(200);
            RuleFor(x => x.DefaultCompanyId).GreaterThan(0);
        }
    }

    private sealed class AdminResetUserPasswordCommandValidator : AbstractValidator<AdminResetUserPasswordCommand>
    {
        public AdminResetUserPasswordCommandValidator()
        {
            RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(8).MaximumLength(128);
        }
    }

    private sealed class AssignUserCompaniesCommandValidator : AbstractValidator<AssignUserCompaniesCommand>
    {
        public AssignUserCompaniesCommandValidator()
        {
            RuleFor(x => x.CompanyIds).NotNull();
            RuleForEach(x => x.CompanyIds).GreaterThan(0).When(x => x.CompanyIds != null);
        }
    }

    private sealed class AssignUserRolesCommandValidator : AbstractValidator<AssignUserRolesCommand>
    {
        public AssignUserRolesCommandValidator()
        {
            RuleFor(x => x.Roles).NotNull();
            RuleForEach(x => x.Roles).ChildRules(r =>
            {
                r.RuleFor(i => i.RoleId).GreaterThan(0);
                r.RuleFor(i => i.CompanyId).GreaterThan(0).When(i => i.CompanyId.HasValue);
            }).When(x => x.Roles != null);
        }
    }

    private sealed class CreateSecurityRoleCommandValidator : AbstractValidator<CreateSecurityRoleCommand>
    {
        public CreateSecurityRoleCommandValidator()
        {
            RuleFor(x => x.Code).NotEmpty().MinimumLength(2).MaximumLength(64)
                .Matches(@"^[a-zA-Z0-9_-]+$").WithMessage("Code de rol inválido.");
            RuleFor(x => x.NameEn).NotEmpty().MaximumLength(150);
            RuleFor(x => x.NameEs).NotEmpty().MaximumLength(150);
            RuleFor(x => x.Description).MaximumLength(500);
        }
    }

    private sealed class UpdateRolePermissionsCommandValidator : AbstractValidator<UpdateRolePermissionsCommand>
    {
        public UpdateRolePermissionsCommandValidator()
        {
            RuleFor(x => x.Permissions).NotNull();
            RuleForEach(x => x.Permissions).ChildRules(p =>
            {
                p.RuleFor(i => i.MenuNodeId).GreaterThan(0);
                p.RuleFor(i => i.CompanyId).GreaterThan(0).When(i => i.CompanyId.HasValue);
            }).When(x => x.Permissions != null);
        }
    }
}
