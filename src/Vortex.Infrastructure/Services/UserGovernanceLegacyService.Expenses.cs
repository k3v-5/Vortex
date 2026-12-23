using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class UserGovernanceLegacyService
{
    public async Task<Result<UserExpenseTargetSummaryDto>> GetExpenseTargetUserAsync(
        int companyId,
        int userId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || userId <= 0)
            return Result<UserExpenseTargetSummaryDto>.Failure("Empresa y usuario requeridos.", "VALIDATION");

        var profile = await _db.UserLegacyAccountProfiles
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.CompanyId == companyId && u.UserId == userId && !u.IsDeleted, ct);

        if (profile != null)
            return Result<UserExpenseTargetSummaryDto>.Success(new(profile.UserId, profile.CompanyId, profile.Username, profile.FullName, profile.Email));

        var sysUser = await _db.SystemUsers
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted && u.DefaultCompanyId == companyId, ct);

        if (sysUser == null)
            return Result<UserExpenseTargetSummaryDto>.Failure("Usuario no encontrado para la empresa.", "NOT_FOUND");

        return Result<UserExpenseTargetSummaryDto>.Success(new(sysUser.Id, companyId, sysUser.Username, sysUser.FullName, sysUser.Email));
    }

    public async Task<Result<IReadOnlyList<UserExpenseComplementDto>>> GetUserExpenseComplementsAsync(
        int companyId,
        int userId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || userId <= 0)
            return Result<IReadOnlyList<UserExpenseComplementDto>>.Failure("Empresa y usuario requeridos.", "VALIDATION");

        var userCheck = await GetExpenseTargetUserAsync(companyId, userId, ct);
        if (!userCheck.IsSuccess)
            return Result<IReadOnlyList<UserExpenseComplementDto>>.Failure(userCheck.Error!, userCheck.ErrorCode);

        var rows = await _db.UserExpenseComplementLimits
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.UserId == userId && !x.IsDeleted)
            .OrderBy(x => x.ExpenseConceptName)
            .ToListAsync(ct);

        return Result<IReadOnlyList<UserExpenseComplementDto>>.Success(rows.Select(MapExpenseDto).ToList());
    }

    public async Task<Result<IReadOnlyList<UserExpenseComplementDto>>> SyncUserExpenseConceptsAsync(
        SyncUserExpenseConceptsRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.UserId <= 0)
            return Result<IReadOnlyList<UserExpenseComplementDto>>.Failure("Empresa y usuario requeridos.", "VALIDATION");

        var userCheck = await GetExpenseTargetUserAsync(request.CompanyId, request.UserId, ct);
        if (!userCheck.IsSuccess)
            return Result<IReadOnlyList<UserExpenseComplementDto>>.Failure(userCheck.Error!, userCheck.ErrorCode);

        var actor = NormalizeActor(request.ActorUser);
        var existingIds = await _db.UserExpenseComplementLimits
            .IgnoreQueryFilters()
            .Where(x => x.CompanyId == request.CompanyId && x.UserId == request.UserId && !x.IsDeleted)
            .Select(x => x.ExpenseConceptId)
            .ToListAsync(ct);

        foreach (var item in request.Concepts)
        {
            if (item.ExpenseConceptId <= 0 || existingIds.Contains(item.ExpenseConceptId))
                continue;

            _db.UserExpenseComplementLimits.Add(new UserExpenseComplementLimit
            {
                CompanyId = request.CompanyId,
                UserId = request.UserId,
                ExpenseConceptId = item.ExpenseConceptId,
                ExpenseConceptName = item.ExpenseConceptName.Trim(),
                RequiresAuthorization = false,
                AuthorizerUsername = string.Empty,
                MinAmount = 0m,
                MaxAmount = 0m,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            });
            existingIds.Add(item.ExpenseConceptId);
        }

        await _db.SaveChangesAsync(ct);
        return await GetUserExpenseComplementsAsync(request.CompanyId, request.UserId, ct);
    }

    public async Task<Result<UserExpenseComplementDto>> LinkUserExpenseComplementAsync(
        SaveUserExpenseComplementRequest request,
        CancellationToken ct = default)
    {
        var vr = await _expenseValidator.ValidateAsync(request, ct);
        if (!vr.IsValid)
            return Result<UserExpenseComplementDto>.Failure(string.Join(" ", vr.Errors.Select(e => e.ErrorMessage)), "VALIDATION");

        var userCheck = await GetExpenseTargetUserAsync(request.CompanyId, request.UserId, ct);
        if (!userCheck.IsSuccess)
            return Result<UserExpenseComplementDto>.Failure(userCheck.Error!, userCheck.ErrorCode);

        var authorizer = request.RequiresAuthorization ? request.AuthorizerUsername.Trim() : string.Empty;
        var normAuth = authorizer.ToUpperInvariant();
        var actor = NormalizeActor(request.ActorUser);

        var duplicate = await _db.UserExpenseComplementLimits
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x =>
                x.CompanyId == request.CompanyId &&
                x.UserId == request.UserId &&
                x.ExpenseConceptId == request.ExpenseConceptId &&
                x.AuthorizerUsername.ToUpper() == normAuth &&
                x.Id != request.Id &&
                !x.IsDeleted, ct);

        if (duplicate != null)
            return Result<UserExpenseComplementDto>.Failure("El concepto y autorizador ya existen para el usuario.", "CONFLICT");

        UserExpenseComplementLimit entity;
        if (request.Id > 0)
        {
            var found = await _db.UserExpenseComplementLimits
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.UserId == request.UserId && x.Id == request.Id && !x.IsDeleted, ct);

            if (found == null)
                return Result<UserExpenseComplementDto>.Failure("Asignación de gasto no encontrada.", "NOT_FOUND");

            entity = found;
            entity.ExpenseConceptId = request.ExpenseConceptId;
            entity.ExpenseConceptName = request.ExpenseConceptName.Trim();
            entity.RequiresAuthorization = request.RequiresAuthorization;
            entity.AuthorizerUsername = authorizer;
            entity.MinAmount = request.MinAmount;
            entity.MaxAmount = request.MaxAmount;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new UserExpenseComplementLimit
            {
                CompanyId = request.CompanyId,
                UserId = request.UserId,
                ExpenseConceptId = request.ExpenseConceptId,
                ExpenseConceptName = request.ExpenseConceptName.Trim(),
                RequiresAuthorization = request.RequiresAuthorization,
                AuthorizerUsername = authorizer,
                MinAmount = request.MinAmount,
                MaxAmount = request.MaxAmount,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _db.UserExpenseComplementLimits.Add(entity);
        }

        await _db.SaveChangesAsync(ct);
        return Result<UserExpenseComplementDto>.Success(MapExpenseDto(entity));
    }

    public async Task<Result<bool>> DeleteUserExpenseComplementAsync(
        int companyId,
        int userId,
        int assignmentId,
        string actorUser,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || userId <= 0)
            return Result<bool>.Failure("Empresa y usuario requeridos.", "VALIDATION");

        var entity = await _db.UserExpenseComplementLimits
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.UserId == userId && x.Id == assignmentId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<bool>.Failure("Asignación de gasto no encontrada.", "NOT_FOUND");

        entity.IsDeleted = true;
        entity.Status = "BAJA";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = NormalizeActor(actorUser);
        await _db.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    private static UserExpenseComplementDto MapExpenseDto(UserExpenseComplementLimit x) => new(
        x.Id,
        x.CompanyId,
        x.UserId,
        x.ExpenseConceptId,
        x.ExpenseConceptName,
        x.RequiresAuthorization,
        x.AuthorizerUsername,
        x.MinAmount,
        x.MaxAmount,
        x.Status);
}
