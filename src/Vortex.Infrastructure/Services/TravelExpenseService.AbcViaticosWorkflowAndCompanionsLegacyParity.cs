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

public partial class TravelExpenseService
{
    public async Task<Result<string>> DeleteLegacyRequestAsync(
        int companyId,
        int advanceId,
        string? actorUser = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || advanceId <= 0)
        {
            return Result<string>.Failure("Empresa y solicitud son requeridos.");
        }

        var advance = await _dbContext.TravelExpenseAdvances
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(a => !a.IsDeleted && a.CompanyId == companyId && a.Id == advanceId, ct);

        if (advance is null)
        {
            return Result<string>.Failure("Solicitud de viáticos no encontrada.");
        }

        var ext = await _dbContext.TravelExpenseRequestExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.TravelExpenseAdvanceId == advanceId, ct);

        var statusLabel = ext?.LegacyStatusLabel ?? ResolveLegacyStatusLabel(advance.Status);
        if (statusLabel is "AUTORIZADA" or "LIBERADO" || advance.DisbursedAmount > 0m)
        {
            return Result<string>.Failure(
                $"No es posible eliminar la solicitud {advance.Folio} porque está en estatus '{statusLabel}' o cuenta con dispersión.");
        }

        var actor = string.IsNullOrWhiteSpace(actorUser) ? "SYSTEM" : actorUser.Trim();
        var utcNow = DateTime.UtcNow;

        var companions = await _dbContext.TravelExpenseRequestCompanions
            .IgnoreQueryFilters()
            .Where(c => !c.IsDeleted && c.CompanyId == companyId && c.TravelExpenseAdvanceId == advanceId)
            .ToListAsync(ct);

        foreach (var comp in companions)
        {
            comp.IsDeleted = true;
            comp.DeletedAtUtc = utcNow;
            comp.DeletedBy = actor;
        }

        if (ext is not null)
        {
            ext.LegacyStatusLabel = "CANCELADA";
            ext.IsDeleted = true;
            ext.DeletedAtUtc = utcNow;
            ext.DeletedBy = actor;
        }

        advance.Status = TravelExpenseStatus.Cancelado;
        advance.IsDeleted = true;
        advance.DeletedAtUtc = utcNow;
        advance.DeletedBy = actor;
        advance.UpdatedAtUtc = utcNow;
        advance.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"Solicitud de viáticos {advance.Folio} eliminada correctamente.");
    }

    public async Task<Result<SendTravelExpenseToReviewResultDto>> SendLegacyRequestToReviewAsync(
        int companyId,
        int advanceId,
        string? actorUser = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || advanceId <= 0)
        {
            return Result<SendTravelExpenseToReviewResultDto>.Failure("Empresa y solicitud son requeridos.");
        }

        var advance = await _dbContext.TravelExpenseAdvances
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(a => !a.IsDeleted && a.CompanyId == companyId && a.Id == advanceId, ct);

        if (advance is null)
        {
            return Result<SendTravelExpenseToReviewResultDto>.Failure("Solicitud de viáticos no encontrada.");
        }

        var ext = await _dbContext.TravelExpenseRequestExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.TravelExpenseAdvanceId == advanceId, ct);

        var previousStatus = ext?.LegacyStatusLabel ?? ResolveLegacyStatusLabel(advance.Status);
        if (previousStatus != "REGISTRADA")
        {
            return Result<SendTravelExpenseToReviewResultDto>.Failure(
                $"Solo las solicitudes en estatus REGISTRADA pueden enviarse a revisión (estatus actual: {previousStatus}).");
        }

        var actor = string.IsNullOrWhiteSpace(actorUser) ? "SYSTEM" : actorUser.Trim();
        var utcNow = DateTime.UtcNow;

        if (ext is null)
        {
            ext = new TravelExpenseRequestExtension
            {
                CompanyId = companyId,
                TravelExpenseAdvanceId = advanceId,
                ReasonDescription = advance.Purpose,
                LegacyStatusLabel = "REVISION",
                SentToReviewAtUtc = utcNow,
                SentToReviewBy = actor,
                CreatedBy = actor,
                CreatedAtUtc = utcNow
            };
            _dbContext.TravelExpenseRequestExtensions.Add(ext);
        }
        else
        {
            ext.LegacyStatusLabel = "REVISION";
            ext.SentToReviewAtUtc = utcNow;
            ext.SentToReviewBy = actor;
            ext.UpdatedAtUtc = utcNow;
            ext.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<SendTravelExpenseToReviewResultDto>.Success(new SendTravelExpenseToReviewResultDto(
            advance.Id,
            advance.Folio,
            previousStatus,
            "REVISION",
            utcNow,
            $"Solicitud {advance.Folio} de {advance.EmployeeFullName} enviada a revisión por {advance.RequestedAmount:C2}."));
    }

    public async Task<Result<IReadOnlyList<TravelExpenseCompanionLegacyDto>>> ListCompanionsLegacyAsync(
        int companyId,
        int advanceId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || advanceId <= 0)
        {
            return Result<IReadOnlyList<TravelExpenseCompanionLegacyDto>>.Failure("Empresa y solicitud son requeridos.");
        }

        var rows = await _dbContext.TravelExpenseRequestCompanions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(c => !c.IsDeleted && c.CompanyId == companyId && c.TravelExpenseAdvanceId == advanceId)
            .OrderBy(c => c.CompanionFullName)
            .Select(c => new TravelExpenseCompanionLegacyDto(
                c.Id,
                c.TravelExpenseAdvanceId,
                c.CompanionEmployeeId,
                c.CompanionFullName,
                c.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TravelExpenseCompanionLegacyDto>>.Success(rows);
    }

    public async Task<Result<TravelExpenseCompanionLegacyDto>> AddCompanionLegacyAsync(
        AddTravelExpenseCompanionLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.TravelExpenseAdvanceId <= 0 || request.CompanionEmployeeId <= 0)
        {
            return Result<TravelExpenseCompanionLegacyDto>.Failure("Empresa, solicitud y trabajador acompañante son requeridos.");
        }

        var advance = await _dbContext.TravelExpenseAdvances
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(a => !a.IsDeleted && a.CompanyId == request.CompanyId && a.Id == request.TravelExpenseAdvanceId, ct);

        if (advance is null)
        {
            return Result<TravelExpenseCompanionLegacyDto>.Failure("Solicitud de viáticos no encontrada.");
        }

        if (advance.EmployeeId == request.CompanionEmployeeId)
        {
            return Result<TravelExpenseCompanionLegacyDto>.Failure("El trabajador solicitante no puede registrarse como acompañante de su misma solicitud.");
        }

        var companionEmp = await _dbContext.Employees
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == request.CompanyId && e.Id == request.CompanionEmployeeId, ct);

        if (companionEmp is null)
        {
            return Result<TravelExpenseCompanionLegacyDto>.Failure("El trabajador acompañante no existe en la empresa.");
        }

        var duplicateExists = await _dbContext.TravelExpenseRequestCompanions
            .IgnoreQueryFilters()
            .AnyAsync(c => !c.IsDeleted
                && c.CompanyId == request.CompanyId
                && c.TravelExpenseAdvanceId == request.TravelExpenseAdvanceId
                && c.CompanionEmployeeId == request.CompanionEmployeeId, ct);

        if (duplicateExists)
        {
            return Result<TravelExpenseCompanionLegacyDto>.Failure("El trabajador ya se encuentra agregado como acompañante.");
        }

        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();
        var entity = new TravelExpenseRequestCompanion
        {
            CompanyId = request.CompanyId,
            TravelExpenseAdvanceId = request.TravelExpenseAdvanceId,
            CompanionEmployeeId = companionEmp.Id,
            CompanionFullName = companionEmp.FullName,
            Status = "ACTIVO",
            CreatedBy = actor,
            CreatedAtUtc = DateTime.UtcNow
        };
        _dbContext.TravelExpenseRequestCompanions.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<TravelExpenseCompanionLegacyDto>.Success(new TravelExpenseCompanionLegacyDto(
            entity.Id,
            entity.TravelExpenseAdvanceId,
            entity.CompanionEmployeeId,
            entity.CompanionFullName,
            entity.Status));
    }

    public async Task<Result<string>> DeleteCompanionLegacyAsync(
        int companyId,
        int advanceId,
        int companionEmployeeId,
        string? actorUser = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || advanceId <= 0 || companionEmployeeId <= 0)
        {
            return Result<string>.Failure("Parámetros de acompañante inválidos.");
        }

        var entity = await _dbContext.TravelExpenseRequestCompanions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => !c.IsDeleted
                && c.CompanyId == companyId
                && c.TravelExpenseAdvanceId == advanceId
                && c.CompanionEmployeeId == companionEmployeeId, ct);

        if (entity is null)
        {
            return Result<string>.Failure("Acompañante no encontrado en la solicitud.");
        }

        var actor = string.IsNullOrWhiteSpace(actorUser) ? "SYSTEM" : actorUser.Trim();
        var utcNow = DateTime.UtcNow;
        entity.IsDeleted = true;
        entity.Status = "BAJA";
        entity.DeletedAtUtc = utcNow;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = utcNow;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"Acompañante {entity.CompanionFullName} removido correctamente.");
    }
}
