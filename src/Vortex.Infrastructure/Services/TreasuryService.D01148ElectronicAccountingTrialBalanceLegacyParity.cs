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
    public async Task<Result<ElectronicAccountingTrialBalanceLineLegacyDto>> UpsertElectronicAccountingTrialBalanceLineLegacyAsync(
        UpsertElectronicAccountingTrialBalanceLineLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertElectronicAccountingTrialBalanceLineLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ElectronicAccountingTrialBalanceLineLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var acctNum = request.AccountNumber.Trim();
        var sendType = request.SendType.Trim().ToUpperInvariant();
        var finalBal = request.InitialBalance + request.DebitAmount - request.CreditAmount;
        var satCode = string.IsNullOrWhiteSpace(request.SatGroupingCode) ? null : request.SatGroupingCode.Trim();
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var entity = await _context.ElectronicAccountingTrialBalanceLineRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted
                && x.CompanyId == request.CompanyId
                && x.PeriodId == request.PeriodId
                && x.AccountNumber == acctNum, ct);

        if (entity == null)
        {
            entity = new ElectronicAccountingTrialBalanceLineRecord
            {
                CompanyId = request.CompanyId,
                PeriodId = request.PeriodId,
                FiscalYear = request.FiscalYear,
                FiscalMonth = request.FiscalMonth,
                CompanyRfc = request.CompanyRfc.Trim().ToUpperInvariant(),
                SendType = sendType,
                AccountNumber = acctNum,
                AccountName = request.AccountName.Trim(),
                SatGroupingCode = satCode,
                AccountLevel = request.AccountLevel > 0 ? request.AccountLevel : 1,
                InitialBalance = request.InitialBalance,
                DebitAmount = request.DebitAmount,
                CreditAmount = request.CreditAmount,
                FinalBalance = finalBal,
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _context.ElectronicAccountingTrialBalanceLineRecords.Add(entity);
        }
        else
        {
            entity.FiscalYear = request.FiscalYear;
            entity.FiscalMonth = request.FiscalMonth;
            entity.CompanyRfc = request.CompanyRfc.Trim().ToUpperInvariant();
            entity.SendType = sendType;
            entity.AccountName = request.AccountName.Trim();
            entity.SatGroupingCode = satCode;
            entity.AccountLevel = request.AccountLevel > 0 ? request.AccountLevel : 1;
            entity.InitialBalance = request.InitialBalance;
            entity.DebitAmount = request.DebitAmount;
            entity.CreditAmount = request.CreditAmount;
            entity.FinalBalance = finalBal;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<ElectronicAccountingTrialBalanceLineLegacyDto>.Success(MapTrialBalanceLineDto(entity));
    }

    public async Task<Result<List<ElectronicAccountingTrialBalanceLineLegacyDto>>> ListElectronicAccountingTrialBalanceLinesLegacyAsync(
        int companyId,
        int periodId,
        int? accountLevel = null,
        bool onlyMissingSatCode = false,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || periodId <= 0)
            return Result<List<ElectronicAccountingTrialBalanceLineLegacyDto>>.Failure("CompanyId y PeriodId son obligatorios.", "VALIDATION_ERROR");

        var query = _context.ElectronicAccountingTrialBalanceLineRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.PeriodId == periodId);

        if (accountLevel is > 0)
            query = query.Where(x => x.AccountLevel == accountLevel.Value);

        if (onlyMissingSatCode)
            query = query.Where(x => x.SatGroupingCode == null || x.SatGroupingCode == "");

        var rows = await query.OrderBy(x => x.AccountNumber).ToListAsync(ct);
        return Result<List<ElectronicAccountingTrialBalanceLineLegacyDto>>.Success(rows.Select(MapTrialBalanceLineDto).ToList());
    }

    public async Task<Result<ElectronicAccountingTrialBalanceExportLegacyDto>> GenerateElectronicAccountingTrialBalanceFileLegacyAsync(
        GenerateElectronicAccountingTrialBalanceFileLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new GenerateElectronicAccountingTrialBalanceFileLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ElectronicAccountingTrialBalanceExportLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var lines = await _context.ElectronicAccountingTrialBalanceLineRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.PeriodId == request.PeriodId)
            .ToListAsync(ct);

        if (lines.Count == 0)
            return Result<ElectronicAccountingTrialBalanceExportLegacyDto>.Failure("No existen cuentas registradas para el período indicado.", "NOT_FOUND");

        // Legacy parity (brwContabilidadElectronica_BalanzaXML.aspx.cs L36-45 & L177-186): block if any account lacks SAT grouping code
        var missingSatCount = lines.Count(x => string.IsNullOrWhiteSpace(x.SatGroupingCode));
        if (missingSatCount > 0)
        {
            return Result<ElectronicAccountingTrialBalanceExportLegacyDto>.Failure(
                $"se encontraron {missingSatCount} Cuentas sin Código agrupador de cuentas del SAT.",
                "MISSING_SAT_GROUPING_CODE");
        }

        var filtered = request.AccountLevel is > 0
            ? lines.Where(x => x.AccountLevel == request.AccountLevel.Value).ToList()
            : lines;

        var first = lines[0];
        var sendType = request.SendType.Trim().ToUpperInvariant();
        var ext = request.OutputFormat.Trim().ToLowerInvariant();

        // Legacy parity (L122 & L158): attachment; filename={RFC}{Ano}{Mes:00}B{TipoEnvio}.{xml|xls}
        var fileName = $"{first.CompanyRfc}{first.FiscalYear}{first.FiscalMonth:00}B{sendType}.{ext}";

        return Result<ElectronicAccountingTrialBalanceExportLegacyDto>.Success(new ElectronicAccountingTrialBalanceExportLegacyDto(
            request.PeriodId,
            fileName,
            ext.ToUpperInvariant(),
            filtered.Count,
            filtered.Sum(x => x.DebitAmount),
            filtered.Sum(x => x.CreditAmount)));
    }

    private static ElectronicAccountingTrialBalanceLineLegacyDto MapTrialBalanceLineDto(ElectronicAccountingTrialBalanceLineRecord x) =>
        new(
            x.Id,
            x.CompanyId,
            x.PeriodId,
            x.FiscalYear,
            x.FiscalMonth,
            x.CompanyRfc,
            x.SendType,
            x.AccountNumber,
            x.AccountName,
            x.SatGroupingCode,
            x.AccountLevel,
            x.InitialBalance,
            x.DebitAmount,
            x.CreditAmount,
            x.FinalBalance);
}
