using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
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
    public async Task<Result<List<ElectronicAccountingFiscalPeriodLegacyDto>>> ListElectronicAccountingFiscalPeriodsLegacyAsync(
        int companyId,
        int? fiscalYear = null,
        int? fiscalMonth = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<ElectronicAccountingFiscalPeriodLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.ElectronicAccountingFiscalPeriodRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (fiscalYear is > 0)
            query = query.Where(x => x.FiscalYear == fiscalYear.Value);

        if (fiscalMonth is > 0)
            query = query.Where(x => x.FiscalMonth == fiscalMonth.Value);

        var rows = await query.OrderByDescending(x => x.FiscalYear).ThenByDescending(x => x.FiscalMonth).ToListAsync(ct);
        return Result<List<ElectronicAccountingFiscalPeriodLegacyDto>>.Success(rows.Select(MapFiscalPeriodDto).ToList());
    }

    public async Task<Result<ElectronicAccountingFiscalPeriodLegacyDto>> UpsertElectronicAccountingFiscalPeriodLegacyAsync(
        UpsertElectronicAccountingFiscalPeriodLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertElectronicAccountingFiscalPeriodLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ElectronicAccountingFiscalPeriodLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;
        var rfc = request.CompanyRfc.Trim().ToUpperInvariant();
        var version = string.IsNullOrWhiteSpace(request.SchemaVersion) ? "1.3" : request.SchemaVersion.Trim();

        var entity = await _context.ElectronicAccountingFiscalPeriodRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted
                && x.CompanyId == request.CompanyId
                && x.FiscalYear == request.FiscalYear
                && x.FiscalMonth == request.FiscalMonth, ct);

        if (entity == null)
        {
            entity = new ElectronicAccountingFiscalPeriodRecord
            {
                CompanyId = request.CompanyId,
                FiscalYear = request.FiscalYear,
                FiscalMonth = request.FiscalMonth,
                PeriodStartDateUtc = request.PeriodStartDateUtc,
                PeriodEndDateUtc = request.PeriodEndDateUtc,
                CompanyRfc = rfc,
                SchemaVersion = version,
                IsClosed = request.IsClosed,
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _context.ElectronicAccountingFiscalPeriodRecords.Add(entity);
        }
        else
        {
            entity.PeriodStartDateUtc = request.PeriodStartDateUtc;
            entity.PeriodEndDateUtc = request.PeriodEndDateUtc;
            entity.CompanyRfc = rfc;
            entity.SchemaVersion = version;
            entity.IsClosed = request.IsClosed;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<ElectronicAccountingFiscalPeriodLegacyDto>.Success(MapFiscalPeriodDto(entity));
    }

    public async Task<Result<List<ElectronicAccountingChartAccountLegacyDto>>> ListElectronicAccountingChartAccountsLegacyAsync(
        int companyId,
        int? accountLevel = null,
        bool onlyWithMovements = false,
        bool onlyMissingSatCode = false,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<ElectronicAccountingChartAccountLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.ElectronicAccountingChartAccountRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (accountLevel is > 0)
            query = query.Where(x => x.AccountLevel == accountLevel.Value);

        if (onlyWithMovements)
            query = query.Where(x => x.HasMovementsInPeriod);

        if (onlyMissingSatCode)
            query = query.Where(x => x.SatGroupingCode == null || x.SatGroupingCode == "");

        var rows = await query.OrderBy(x => x.AccountNumber).ToListAsync(ct);
        return Result<List<ElectronicAccountingChartAccountLegacyDto>>.Success(rows.Select(MapChartAccountDto).ToList());
    }

    public async Task<Result<ElectronicAccountingChartAccountLegacyDto>> UpsertElectronicAccountingChartAccountLegacyAsync(
        UpsertElectronicAccountingChartAccountLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertElectronicAccountingChartAccountLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ElectronicAccountingChartAccountLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var acctNum = request.AccountNumber.Trim();
        var satCode = string.IsNullOrWhiteSpace(request.SatGroupingCode) ? null : request.SatGroupingCode.Trim();
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var entity = await _context.ElectronicAccountingChartAccountRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.AccountNumber == acctNum, ct);

        if (entity == null)
        {
            entity = new ElectronicAccountingChartAccountRecord
            {
                CompanyId = request.CompanyId,
                AccountNumber = acctNum,
                AccountName = request.AccountName.Trim(),
                ParentAccountNumber = string.IsNullOrWhiteSpace(request.ParentAccountNumber) ? null : request.ParentAccountNumber.Trim(),
                SatGroupingCode = satCode,
                AccountLevel = request.AccountLevel,
                AccountNature = request.AccountNature.Trim().ToUpperInvariant(),
                HasMovementsInPeriod = request.HasMovementsInPeriod,
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _context.ElectronicAccountingChartAccountRecords.Add(entity);
        }
        else
        {
            entity.AccountName = request.AccountName.Trim();
            entity.ParentAccountNumber = string.IsNullOrWhiteSpace(request.ParentAccountNumber) ? null : request.ParentAccountNumber.Trim();
            entity.SatGroupingCode = satCode;
            entity.AccountLevel = request.AccountLevel;
            entity.AccountNature = request.AccountNature.Trim().ToUpperInvariant();
            entity.HasMovementsInPeriod = request.HasMovementsInPeriod;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<ElectronicAccountingChartAccountLegacyDto>.Success(MapChartAccountDto(entity));
    }

    public async Task<Result<ElectronicAccountingChartXmlLegacyDto>> GenerateAndSaveElectronicAccountingChartXmlLegacyAsync(
        GenerateElectronicAccountingChartXmlLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new GenerateElectronicAccountingChartXmlLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ElectronicAccountingChartXmlLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var period = await _context.ElectronicAccountingFiscalPeriodRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.FiscalPeriodId, ct);

        if (period == null)
            return Result<ElectronicAccountingChartXmlLegacyDto>.Failure("Período fiscal no encontrado.", "NOT_FOUND");

        var accounts = await _context.ElectronicAccountingChartAccountRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId)
            .OrderBy(x => x.AccountNumber)
            .ToListAsync(ct);

        // Legacy parity (brwContabilidadElectronica_CuentasXML.aspx.cs L30-39): block if any account lacks SAT grouping code
        var missingSatCount = accounts.Count(x => string.IsNullOrWhiteSpace(x.SatGroupingCode));
        if (missingSatCount > 0)
        {
            return Result<ElectronicAccountingChartXmlLegacyDto>.Failure(
                $"se encontraron {missingSatCount} Cuentas sin Código agrupador de cuentas del SAT.",
                "MISSING_SAT_GROUPING_CODE");
        }

        var included = accounts.AsEnumerable();
        if (request.AccountLevel is > 0)
            included = included.Where(x => x.AccountLevel == request.AccountLevel.Value);
        if (request.OnlyAccountsWithMovements)
            included = included.Where(x => x.HasMovementsInPeriod);

        var includedList = included.ToList();
        var fileName = $"{period.CompanyRfc}{period.FiscalYear}{period.FiscalMonth:00}CT.xml";

        var sb = new StringBuilder();
        sb.Append($"<catalogocuentas:Catalogo Version=\"{period.SchemaVersion}\" RFC=\"{period.CompanyRfc}\" Mes=\"{period.FiscalMonth:00}\" Anio=\"{period.FiscalYear}\">");
        foreach (var acc in includedList)
        {
            sb.Append($"<catalogocuentas:Ctas CodAgrup=\"{acc.SatGroupingCode}\" NumCta=\"{acc.AccountNumber}\" Desc=\"{acc.AccountName}\" Nivel=\"{acc.AccountLevel}\" Natur=\"{acc.AccountNature}\" />");
        }
        sb.Append("</catalogocuentas:Catalogo>");

        var xmlRecord = new ElectronicAccountingChartXmlRecord
        {
            CompanyId = request.CompanyId,
            FiscalPeriodId = period.Id,
            CompanyRfc = period.CompanyRfc,
            FiscalYear = period.FiscalYear,
            FiscalMonth = period.FiscalMonth,
            SchemaVersion = period.SchemaVersion,
            FileName = fileName,
            TotalAccountsIncluded = includedList.Count,
            OnlyAccountsWithMovements = request.OnlyAccountsWithMovements,
            XmlPayload = sb.ToString(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.User.Trim()
        };

        _context.ElectronicAccountingChartXmlRecords.Add(xmlRecord);
        await _context.SaveChangesAsync(ct);
        return Result<ElectronicAccountingChartXmlLegacyDto>.Success(MapChartXmlDto(xmlRecord));
    }

    public async Task<Result<List<ElectronicAccountingChartXmlLegacyDto>>> ListElectronicAccountingChartXmlsLegacyAsync(
        int companyId,
        int? fiscalPeriodId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<ElectronicAccountingChartXmlLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.ElectronicAccountingChartXmlRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (fiscalPeriodId is > 0)
            query = query.Where(x => x.FiscalPeriodId == fiscalPeriodId.Value);

        var rows = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<ElectronicAccountingChartXmlLegacyDto>>.Success(rows.Select(MapChartXmlDto).ToList());
    }

    private static ElectronicAccountingFiscalPeriodLegacyDto MapFiscalPeriodDto(ElectronicAccountingFiscalPeriodRecord x) =>
        new(
            x.Id,
            x.CompanyId,
            x.FiscalYear,
            x.FiscalMonth,
            x.PeriodStartDateUtc,
            x.PeriodEndDateUtc,
            x.PeriodStartDateUtc.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
            x.PeriodEndDateUtc.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
            x.CompanyRfc,
            x.SchemaVersion,
            x.IsClosed);

    private static ElectronicAccountingChartAccountLegacyDto MapChartAccountDto(ElectronicAccountingChartAccountRecord x) =>
        new(
            x.Id,
            x.CompanyId,
            x.AccountNumber,
            x.AccountName,
            x.ParentAccountNumber,
            x.SatGroupingCode,
            x.AccountLevel,
            x.AccountNature,
            x.HasMovementsInPeriod);

    private static ElectronicAccountingChartXmlLegacyDto MapChartXmlDto(ElectronicAccountingChartXmlRecord x) =>
        new(
            x.Id,
            x.CompanyId,
            x.FiscalPeriodId,
            x.CompanyRfc,
            x.FiscalYear,
            x.FiscalMonth,
            x.SchemaVersion,
            x.FileName,
            x.TotalAccountsIncluded,
            x.OnlyAccountsWithMovements,
            x.XmlPayload);
}
