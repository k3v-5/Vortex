using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    public async Task<Result<PriorSettlementAgreementSummaryLegacyDto>> QueryPriorSettlementBalancesLegacyAsync(
        int companyId,
        int? workerId = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PriorSettlementAgreementSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.PriorSettlementAgreementBalanceRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (workerId is > 0)
            query = query.Where(x => x.WorkerId == workerId.Value);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());

        var rows = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        var items = rows.Select(MapPriorSettlementDto).ToList();

        return Result<PriorSettlementAgreementSummaryLegacyDto>.Success(new PriorSettlementAgreementSummaryLegacyDto(
            items.Count, items.Sum(i => i.PendingBalanceAmount), items));
    }

    public async Task<Result<PriorSettlementAgreementBalanceLegacyDto>> UpsertPriorSettlementBalanceLegacyAsync(
        UpsertPriorSettlementBalanceLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertPriorSettlementBalanceLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PriorSettlementAgreementBalanceLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = new PriorSettlementAgreementBalanceRecord
        {
            CompanyId = request.CompanyId,
            WorkerId = request.WorkerId,
            WorkerName = request.WorkerName.Trim(),
            SettlementFolio = request.SettlementFolio.Trim(),
            PendingBalanceAmount = request.PendingBalanceAmount,
            PaymentFrequency = "SEMANAL",
            Status = "PENDIENTE",
            CreatedBy = actor,
            UpdatedAtUtc = DateTime.UtcNow,
            UpdatedBy = actor
        };

        _context.PriorSettlementAgreementBalanceRecords.Add(entity);
        await _context.SaveChangesAsync(ct);
        return Result<PriorSettlementAgreementBalanceLegacyDto>.Success(MapPriorSettlementDto(entity));
    }

    public async Task<Result<GenerateGroupedAgreementLegacyResultDto>> GenerateGroupedSettlementAgreementLegacyAsync(
        GenerateGroupedAgreementLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.WorkerId <= 0)
            return Result<GenerateGroupedAgreementLegacyResultDto>.Failure("CompanyId y WorkerId son obligatorios.", "VALIDATION_ERROR");

        if (request.BalanceRecordIds == null || request.BalanceRecordIds.Count == 0)
            return Result<GenerateGroupedAgreementLegacyResultDto>.Failure("No se ha elegido ningún registro.", "NO_RECORDS_SELECTED");

        if (string.IsNullOrWhiteSpace(request.Concept))
            return Result<GenerateGroupedAgreementLegacyResultDto>.Failure("No existe concepto para generar el gasto.", "MISSING_AGREEMENT_CONCEPT");

        if (request.PromissoryNotesCount <= 0)
            return Result<GenerateGroupedAgreementLegacyResultDto>.Failure("El número de pagarés debe ser mayor a 0.", "VALIDATION_ERROR");

        var entities = await _context.PriorSettlementAgreementBalanceRecords
            .Where(x => x.CompanyId == request.CompanyId && request.BalanceRecordIds.Contains(x.Id) && !x.IsDeleted)
            .ToListAsync(ct);

        if (entities.Count == 0)
            return Result<GenerateGroupedAgreementLegacyResultDto>.Failure("No se ha elegido ningún registro.", "NO_RECORDS_SELECTED");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var groupedFolio = $"CONV-{request.CompanyId}-{request.WorkerId}-{DateTime.UtcNow:yyyyMMddHHmmss}";
        var freq = string.IsNullOrWhiteSpace(request.PaymentFrequency) ? "SEMANAL" : request.PaymentFrequency.Trim().ToUpperInvariant();

        foreach (var entity in entities)
        {
            entity.AgreementConcept = request.Concept.Trim();
            entity.PaymentFrequency = freq;
            entity.PromissoryNotesCount = request.PromissoryNotesCount;
            entity.StartDateUtc = request.StartDateUtc;
            entity.GroupedAgreementFolio = groupedFolio;
            entity.Status = "EN_CONVENIO";
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);

        var totalDebt = entities.Sum(e => e.PendingBalanceAmount);
        var installment = Math.Round(totalDebt / request.PromissoryNotesCount, 4);

        return Result<GenerateGroupedAgreementLegacyResultDto>.Success(new GenerateGroupedAgreementLegacyResultDto(
            groupedFolio, entities.Count, totalDebt, installment));
    }

    public async Task<Result<List<SettlementFuelBonusAuditLegacyDto>>> QuerySettlementFuelBonusAuditsLegacyAsync(
        int companyId,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<SettlementFuelBonusAuditLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.SettlementFuelBonusAuditRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x => x.SettlementFolio.Contains(term) || x.OperatorName.Contains(term));
        }

        var rows = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<SettlementFuelBonusAuditLegacyDto>>.Success(rows.Select(MapFuelBonusDto).ToList());
    }

    public async Task<Result<SettlementFuelBonusAuditLegacyDto>> UpsertSettlementFuelBonusAuditLegacyAsync(
        UpsertSettlementFuelBonusAuditLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertSettlementFuelBonusAuditLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<SettlementFuelBonusAuditLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = new SettlementFuelBonusAuditRecord
        {
            CompanyId = request.CompanyId,
            SettlementFolio = request.SettlementFolio.Trim(),
            OperatorId = request.OperatorId,
            OperatorName = request.OperatorName.Trim(),
            TotalDistanceKm = request.TotalDistanceKm,
            TotalDieselLitersReal = request.TotalDieselLitersReal,
            TotalDieselLitersExpected = request.TotalDieselLitersExpected,
            TargetKmPerLiter = request.TargetKmPerLiter,
            UnitBonusRatePerLiter = request.UnitBonusRatePerLiter,
            CreatedBy = actor,
            UpdatedAtUtc = DateTime.UtcNow,
            UpdatedBy = actor
        };

        _context.SettlementFuelBonusAuditRecords.Add(entity);
        await _context.SaveChangesAsync(ct);
        return Result<SettlementFuelBonusAuditLegacyDto>.Success(MapFuelBonusDto(entity));
    }

    private static PriorSettlementAgreementBalanceLegacyDto MapPriorSettlementDto(PriorSettlementAgreementBalanceRecord x) => new(
        x.Id, x.CompanyId, x.WorkerId, x.WorkerName, x.SettlementFolio, x.PendingBalanceAmount,
        x.AgreementConcept, x.PaymentFrequency, x.PromissoryNotesCount, x.StartDateUtc,
        x.GroupedAgreementFolio, x.Status);

    private static SettlementFuelBonusAuditLegacyDto MapFuelBonusDto(SettlementFuelBonusAuditRecord x)
    {
        var avgEconomy = x.TotalDieselLitersReal > 0m ? Math.Round(x.TotalDistanceKm / x.TotalDieselLitersReal, 4) : 0m;
        var bonusOrPenalty = Math.Round((x.TotalDieselLitersExpected - x.TotalDieselLitersReal) * x.UnitBonusRatePerLiter, 4);
        return new SettlementFuelBonusAuditLegacyDto(
            x.Id, x.CompanyId, x.SettlementFolio, x.OperatorId, x.OperatorName,
            x.TotalDistanceKm, x.TotalDieselLitersReal, x.TotalDieselLitersExpected,
            x.TargetKmPerLiter, avgEconomy, bonusOrPenalty);
    }
}
