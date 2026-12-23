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
    public async Task<Result<GeneralLedgerMayorSummaryLegacyDto>> QueryGeneralLedgerMayorLegacyAsync(
        int companyId,
        int? majorAccountId = null,
        string? startAccount = null,
        string? endAccount = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<GeneralLedgerMayorSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.GeneralLedgerMayorEntryRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (majorAccountId is > 0)
            query = query.Where(x => x.MajorAccountId == majorAccountId.Value);

        if (!string.IsNullOrWhiteSpace(startAccount))
            query = query.Where(x => string.Compare(x.AccountCode, startAccount.Trim()) >= 0);

        if (!string.IsNullOrWhiteSpace(endAccount))
            query = query.Where(x => string.Compare(x.AccountCode, endAccount.Trim()) <= 0);

        if (startDateUtc.HasValue)
            query = query.Where(x => x.VoucherDateUtc >= startDateUtc.Value);

        if (endDateUtc.HasValue)
            query = query.Where(x => x.VoucherDateUtc <= endDateUtc.Value);

        var rows = await query.OrderBy(x => x.AccountCode).ThenBy(x => x.VoucherDateUtc).ThenBy(x => x.Id).ToListAsync(ct);

        var items = rows.Select(r => new GeneralLedgerMayorEntryLegacyDto(
            r.Id, r.CompanyId, r.MajorAccountId, r.AccountCode, r.AccountDescription,
            r.VoucherNumber, r.VoucherType, r.VoucherDateUtc, r.CostCenterCode,
            r.OpeningBalance, r.DebitAmount, r.CreditAmount,
            r.OpeningBalance + r.DebitAmount - r.CreditAmount)).ToList();

        var totalOpening = items.Sum(i => i.OpeningBalance);
        var totalDebits = items.Sum(i => i.DebitAmount);
        var totalCredits = items.Sum(i => i.CreditAmount);

        return Result<GeneralLedgerMayorSummaryLegacyDto>.Success(new GeneralLedgerMayorSummaryLegacyDto(
            items.Count,
            totalOpening,
            totalDebits,
            totalCredits,
            totalOpening + totalDebits - totalCredits,
            $"RepeaterExport_{DateTime.UtcNow:yyyyMMddHHmm}.xls",
            items));
    }

    public async Task<Result<GeneralLedgerMayorEntryLegacyDto>> UpsertGeneralLedgerMayorEntryLegacyAsync(
        UpsertGeneralLedgerMayorEntryLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertGeneralLedgerMayorEntryLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<GeneralLedgerMayorEntryLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = new GeneralLedgerMayorEntryRecord
        {
            CompanyId = request.CompanyId,
            MajorAccountId = request.MajorAccountId,
            AccountCode = request.AccountCode.Trim(),
            AccountDescription = request.AccountDescription.Trim(),
            VoucherNumber = request.VoucherNumber.Trim(),
            VoucherType = string.IsNullOrWhiteSpace(request.VoucherType) ? "DIARIO" : request.VoucherType.Trim().ToUpperInvariant(),
            VoucherDateUtc = request.VoucherDateUtc,
            CostCenterCode = request.CostCenterCode.Trim(),
            OpeningBalance = request.OpeningBalance,
            DebitAmount = request.DebitAmount,
            CreditAmount = request.CreditAmount,
            CreatedBy = actor,
            UpdatedAtUtc = DateTime.UtcNow,
            UpdatedBy = actor
        };

        _context.GeneralLedgerMayorEntryRecords.Add(entity);
        await _context.SaveChangesAsync(ct);

        return Result<GeneralLedgerMayorEntryLegacyDto>.Success(new GeneralLedgerMayorEntryLegacyDto(
            entity.Id, entity.CompanyId, entity.MajorAccountId, entity.AccountCode, entity.AccountDescription,
            entity.VoucherNumber, entity.VoucherType, entity.VoucherDateUtc, entity.CostCenterCode,
            entity.OpeningBalance, entity.DebitAmount, entity.CreditAmount,
            entity.OpeningBalance + entity.DebitAmount - entity.CreditAmount));
    }

    public async Task<Result<List<DriverTripSettlementControlLegacyDto>>> QueryDriverTripSettlementControlLegacyAsync(
        int companyId,
        int? operatorId = null,
        int? settlementId = null,
        bool? includeExcluded = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<DriverTripSettlementControlLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.DriverTripSettlementControlRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (operatorId is > 0)
            query = query.Where(x => x.OperatorId == operatorId.Value);

        if (settlementId is > 0)
            query = query.Where(x => x.SettlementId == settlementId.Value);

        if (includeExcluded != true)
            query = query.Where(x => !x.IsExcludedFromSettlement);

        var rows = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<DriverTripSettlementControlLegacyDto>>.Success(rows.Select(MapSettlementControlDto).ToList());
    }

    public async Task<Result<DriverTripSettlementControlLegacyDto>> UpsertDriverTripSettlementControlLegacyAsync(
        UpsertDriverTripSettlementControlLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertDriverTripSettlementControlLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<DriverTripSettlementControlLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = new DriverTripSettlementControlRecord
        {
            CompanyId = request.CompanyId,
            SettlementId = request.SettlementId,
            OperatorId = request.OperatorId,
            OperatorName = request.OperatorName.Trim(),
            BitacoraId = request.BitacoraId,
            BitacoraFolio = request.BitacoraFolio.Trim(),
            BaseLocationId = request.BaseLocationId,
            CalculatedSalaryAmount = request.CalculatedSalaryAmount,
            EstimatedKm = request.EstimatedKm,
            RealKm = request.RealKm,
            TramosLinked = request.SettlementId > 0,
            CreatedBy = actor,
            UpdatedAtUtc = DateTime.UtcNow,
            UpdatedBy = actor
        };

        _context.DriverTripSettlementControlRecords.Add(entity);
        await _context.SaveChangesAsync(ct);
        return Result<DriverTripSettlementControlLegacyDto>.Success(MapSettlementControlDto(entity));
    }

    public async Task<Result<DriverTripSettlementControlLegacyDto>> UpdateSettlementBitacoraRealKmLegacyAsync(
        UpdateSettlementBitacoraRealKmLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.ControlRecordId <= 0 || request.RealKm < 0m)
            return Result<DriverTripSettlementControlLegacyDto>.Failure("Datos inválidos para actualizar KMS Reales.", "VALIDATION_ERROR");

        var entity = await _context.DriverTripSettlementControlRecords
            .FirstOrDefaultAsync(x => x.Id == request.ControlRecordId && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        if (entity == null)
            return Result<DriverTripSettlementControlLegacyDto>.Failure($"Control de liquidación #{request.ControlRecordId} no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        entity.RealKm = request.RealKm;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        return Result<DriverTripSettlementControlLegacyDto>.Success(MapSettlementControlDto(entity));
    }

    public async Task<Result<DriverTripSettlementControlLegacyDto>> ExcludeBitacoraFromSettlementLegacyAsync(
        int companyId,
        int controlRecordId,
        string user,
        CancellationToken ct = default)
    {
        var entity = await _context.DriverTripSettlementControlRecords
            .FirstOrDefaultAsync(x => x.Id == controlRecordId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (entity == null)
            return Result<DriverTripSettlementControlLegacyDto>.Failure($"Control de liquidación #{controlRecordId} no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.IsExcludedFromSettlement = true;
        entity.TramosLinked = false;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        return Result<DriverTripSettlementControlLegacyDto>.Success(MapSettlementControlDto(entity));
    }

    public async Task<Result<DriverTripSettlementControlLegacyDto>> MarkSettlementAdvanceSettledLegacyAsync(
        int companyId,
        int controlRecordId,
        string user,
        CancellationToken ct = default)
    {
        var entity = await _context.DriverTripSettlementControlRecords
            .FirstOrDefaultAsync(x => x.Id == controlRecordId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (entity == null)
            return Result<DriverTripSettlementControlLegacyDto>.Failure($"Control de liquidación #{controlRecordId} no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.AdvanceExpenseSettled = true;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        return Result<DriverTripSettlementControlLegacyDto>.Success(MapSettlementControlDto(entity));
    }

    private static DriverTripSettlementControlLegacyDto MapSettlementControlDto(DriverTripSettlementControlRecord x) => new(
        x.Id, x.CompanyId, x.SettlementId, x.OperatorId, x.OperatorName, x.BitacoraId,
        x.BitacoraFolio, x.BaseLocationId, x.CalculatedSalaryAmount, x.EstimatedKm, x.RealKm,
        x.IsExcludedFromSettlement, x.AdvanceExpenseSettled, x.TramosLinked);
}
