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
    public async Task<Result<ElectronicAccountingTrialBalanceXmlLegacyDto>> GenerateAndSaveTrialBalanceXmlLegacyAsync(
        GenerateAndSaveTrialBalanceXmlLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new GenerateAndSaveTrialBalanceXmlLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ElectronicAccountingTrialBalanceXmlLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var period = await _context.ElectronicAccountingFiscalPeriodRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.FiscalPeriodId, ct);

        if (period == null)
            return Result<ElectronicAccountingTrialBalanceXmlLegacyDto>.Failure("Período fiscal no encontrado.", "NOT_FOUND");

        var lines = await _context.ElectronicAccountingTrialBalanceLineRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.PeriodId == request.FiscalPeriodId)
            .OrderBy(x => x.AccountNumber)
            .ToListAsync(ct);

        if (lines.Count == 0)
            return Result<ElectronicAccountingTrialBalanceXmlLegacyDto>.Failure("No existen cuentas de balanza para el período indicado.", "NOT_FOUND");

        var missingSatCount = lines.Count(x => string.IsNullOrWhiteSpace(x.SatGroupingCode));
        if (missingSatCount > 0)
        {
            return Result<ElectronicAccountingTrialBalanceXmlLegacyDto>.Failure(
                $"se encontraron {missingSatCount} Cuentas sin Código agrupador de cuentas del SAT.",
                "MISSING_SAT_GROUPING_CODE");
        }

        var filtered = request.AccountLevel is > 0
            ? lines.Where(x => x.AccountLevel == request.AccountLevel.Value).ToList()
            : lines;

        var sendType = request.SendType.Trim().ToUpperInvariant();
        var fmt = request.OutputFormat.Trim().ToUpperInvariant();
        var fileName = $"{period.CompanyRfc}{period.FiscalYear}{period.FiscalMonth:00}B{sendType}.{fmt.ToLowerInvariant()}";

        var sb = new StringBuilder();
        sb.Append($"<BCE:Balanza Version=\"{period.SchemaVersion}\" RFC=\"{period.CompanyRfc}\" Mes=\"{period.FiscalMonth:00}\" Anio=\"{period.FiscalYear}\" TipoEnvio=\"{sendType}\">");
        foreach (var ln in filtered)
        {
            sb.Append($"<BCE:Ctas NumCta=\"{ln.AccountNumber}\" SaldoIni=\"{ln.InitialBalance.ToString("F2", CultureInfo.InvariantCulture)}\" Debe=\"{ln.DebitAmount.ToString("F2", CultureInfo.InvariantCulture)}\" Haber=\"{ln.CreditAmount.ToString("F2", CultureInfo.InvariantCulture)}\" SaldoFin=\"{ln.FinalBalance.ToString("F2", CultureInfo.InvariantCulture)}\" />");
        }
        sb.Append("</BCE:Balanza>");

        var entity = new ElectronicAccountingTrialBalanceXmlRecord
        {
            CompanyId = request.CompanyId,
            FiscalPeriodId = period.Id,
            CompanyRfc = period.CompanyRfc,
            FiscalYear = period.FiscalYear,
            FiscalMonth = period.FiscalMonth,
            SchemaVersion = period.SchemaVersion,
            SendType = sendType,
            OutputFormat = fmt,
            FileName = fileName,
            TotalAccountsIncluded = filtered.Count,
            TotalDebit = filtered.Sum(x => x.DebitAmount),
            TotalCredit = filtered.Sum(x => x.CreditAmount),
            XmlPayload = sb.ToString(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.User.Trim()
        };

        _context.ElectronicAccountingTrialBalanceXmlRecords.Add(entity);
        await _context.SaveChangesAsync(ct);
        return Result<ElectronicAccountingTrialBalanceXmlLegacyDto>.Success(MapTrialBalanceXmlDto(entity));
    }

    public async Task<Result<List<ElectronicAccountingTrialBalanceXmlLegacyDto>>> ListElectronicAccountingTrialBalanceXmlsLegacyAsync(
        int companyId,
        int? fiscalPeriodId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<ElectronicAccountingTrialBalanceXmlLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.ElectronicAccountingTrialBalanceXmlRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (fiscalPeriodId is > 0)
            query = query.Where(x => x.FiscalPeriodId == fiscalPeriodId.Value);

        var rows = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<ElectronicAccountingTrialBalanceXmlLegacyDto>>.Success(rows.Select(MapTrialBalanceXmlDto).ToList());
    }

    public async Task<Result<ElectronicAccountingPolicyHeaderLegacyDto>> UpsertElectronicAccountingPolicyHeaderLegacyAsync(
        UpsertElectronicAccountingPolicyHeaderLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertElectronicAccountingPolicyHeaderLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ElectronicAccountingPolicyHeaderLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var period = await _context.ElectronicAccountingFiscalPeriodRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.FiscalPeriodId, ct);

        if (period == null)
            return Result<ElectronicAccountingPolicyHeaderLegacyDto>.Failure("Período fiscal no encontrado.", "NOT_FOUND");

        var reqType = request.RequestType.Trim().ToUpperInvariant();
        var fileName = $"{period.CompanyRfc}{period.FiscalYear}{period.FiscalMonth:00}PL.xml";

        var entity = new ElectronicAccountingPolicyHeaderRecord
        {
            CompanyId = request.CompanyId,
            FiscalPeriodId = period.Id,
            CompanyRfc = period.CompanyRfc,
            FiscalYear = period.FiscalYear,
            FiscalMonth = period.FiscalMonth,
            SchemaVersion = period.SchemaVersion,
            RequestType = reqType,
            OrderNumber = string.IsNullOrWhiteSpace(request.OrderNumber) ? null : request.OrderNumber.Trim(),
            ProcessNumber = string.IsNullOrWhiteSpace(request.ProcessNumber) ? null : request.ProcessNumber.Trim(),
            FileName = fileName,
            TotalDebit = 0m,
            TotalCredit = 0m,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.User.Trim()
        };

        _context.ElectronicAccountingPolicyHeaderRecords.Add(entity);
        await _context.SaveChangesAsync(ct);
        return Result<ElectronicAccountingPolicyHeaderLegacyDto>.Success(MapPolicyHeaderDto(entity, new List<ElectronicAccountingPolicyEntryLegacyDto>()));
    }

    public async Task<Result<ElectronicAccountingPolicyHeaderLegacyDto>> AddElectronicAccountingPolicyEntryLegacyAsync(
        AddElectronicAccountingPolicyEntryLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new AddElectronicAccountingPolicyEntryLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ElectronicAccountingPolicyHeaderLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var header = await _context.ElectronicAccountingPolicyHeaderRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.PolicyHeaderId, ct);

        if (header == null)
            return Result<ElectronicAccountingPolicyHeaderLegacyDto>.Failure("Encabezado de póliza no encontrado.", "NOT_FOUND");

        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var entry = new ElectronicAccountingPolicyEntryRecord
        {
            CompanyId = request.CompanyId,
            PolicyHeaderId = header.Id,
            PolicyNumber = request.PolicyNumber.Trim(),
            PolicyDateUtc = request.PolicyDateUtc,
            Concept = request.Concept.Trim(),
            AccountNumber = request.AccountNumber.Trim(),
            AccountName = request.AccountName.Trim(),
            DebitAmount = request.DebitAmount,
            CreditAmount = request.CreditAmount,
            CfdiUuid = string.IsNullOrWhiteSpace(request.CfdiUuid) ? null : request.CfdiUuid.Trim(),
            CreatedAtUtc = nowUtc,
            CreatedBy = actor
        };

        _context.ElectronicAccountingPolicyEntryRecords.Add(entry);
        header.TotalDebit += request.DebitAmount;
        header.TotalCredit += request.CreditAmount;
        header.UpdatedAtUtc = nowUtc;
        header.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        var entries = await LoadPolicyEntriesAsync(header.CompanyId, header.Id, ct);
        return Result<ElectronicAccountingPolicyHeaderLegacyDto>.Success(MapPolicyHeaderDto(header, entries));
    }

    public async Task<Result<List<ElectronicAccountingPolicyHeaderLegacyDto>>> ListElectronicAccountingPoliciesLegacyAsync(
        int companyId,
        int? fiscalPeriodId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<ElectronicAccountingPolicyHeaderLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.ElectronicAccountingPolicyHeaderRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (fiscalPeriodId is > 0)
            query = query.Where(x => x.FiscalPeriodId == fiscalPeriodId.Value);

        var headers = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        var result = new List<ElectronicAccountingPolicyHeaderLegacyDto>(headers.Count);
        foreach (var h in headers)
        {
            var entries = await LoadPolicyEntriesAsync(companyId, h.Id, ct);
            result.Add(MapPolicyHeaderDto(h, entries));
        }

        return Result<List<ElectronicAccountingPolicyHeaderLegacyDto>>.Success(result);
    }

    public async Task<Result<ElectronicAccountingPolicyHeaderLegacyDto>> GenerateAndSaveElectronicAccountingPolicyXmlLegacyAsync(
        GenerateElectronicAccountingPolicyXmlLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new GenerateElectronicAccountingPolicyXmlLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ElectronicAccountingPolicyHeaderLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var header = await _context.ElectronicAccountingPolicyHeaderRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.PolicyHeaderId, ct);

        if (header == null)
            return Result<ElectronicAccountingPolicyHeaderLegacyDto>.Failure("Encabezado de póliza no encontrado.", "NOT_FOUND");

        // Legacy parity (brwContabilidadElectronica_PolizaXML.aspx.cs L31-41)
        if ((header.RequestType is "AF" or "FC") && string.IsNullOrWhiteSpace(header.OrderNumber))
            return Result<ElectronicAccountingPolicyHeaderLegacyDto>.Failure("Num. Orden es requerido.", "VALIDATION_ERROR");

        if ((header.RequestType is "DE" or "OC") && string.IsNullOrWhiteSpace(header.ProcessNumber))
            return Result<ElectronicAccountingPolicyHeaderLegacyDto>.Failure("Num. Tramite es requerido.", "VALIDATION_ERROR");

        var entries = await LoadPolicyEntriesAsync(header.CompanyId, header.Id, ct);
        var sb = new StringBuilder();
        sb.Append($"<PLZ:Polizas Version=\"{header.SchemaVersion}\" RFC=\"{header.CompanyRfc}\" Mes=\"{header.FiscalMonth:00}\" Anio=\"{header.FiscalYear}\" TipoSolicitud=\"{header.RequestType}\"");
        if (!string.IsNullOrWhiteSpace(header.OrderNumber))
            sb.Append($" NumOrden=\"{header.OrderNumber}\"");
        if (!string.IsNullOrWhiteSpace(header.ProcessNumber))
            sb.Append($" NumTramite=\"{header.ProcessNumber}\"");
        sb.Append('>');
        foreach (var e in entries)
        {
            sb.Append($"<PLZ:Poliza NumUnIdenPol=\"{e.PolicyNumber}\" Fecha=\"{e.PolicyDateUtc:yyyy-MM-dd}\" Concepto=\"{e.Concept}\">");
            sb.Append($"<PLZ:Transaccion NumCta=\"{e.AccountNumber}\" DesCta=\"{e.AccountName}\" Debe=\"{e.DebitAmount.ToString("F2", CultureInfo.InvariantCulture)}\" Haber=\"{e.CreditAmount.ToString("F2", CultureInfo.InvariantCulture)}\" />");
            sb.Append("</PLZ:Poliza>");
        }
        sb.Append("</PLZ:Polizas>");

        header.FileName = $"{header.CompanyRfc}{header.FiscalYear}{header.FiscalMonth:00}PL.xml";
        header.XmlPayload = sb.ToString();
        header.UpdatedAtUtc = DateTime.UtcNow;
        header.UpdatedBy = request.User.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<ElectronicAccountingPolicyHeaderLegacyDto>.Success(MapPolicyHeaderDto(header, entries));
    }

    private async Task<List<ElectronicAccountingPolicyEntryLegacyDto>> LoadPolicyEntriesAsync(
        int companyId,
        int policyHeaderId,
        CancellationToken ct)
    {
        return await _context.ElectronicAccountingPolicyEntryRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.PolicyHeaderId == policyHeaderId)
            .OrderBy(x => x.Id)
            .Select(x => new ElectronicAccountingPolicyEntryLegacyDto(
                x.Id,
                x.PolicyHeaderId,
                x.PolicyNumber,
                x.PolicyDateUtc,
                x.Concept,
                x.AccountNumber,
                x.AccountName,
                x.DebitAmount,
                x.CreditAmount,
                x.CfdiUuid))
            .ToListAsync(ct);
    }

    private static ElectronicAccountingTrialBalanceXmlLegacyDto MapTrialBalanceXmlDto(ElectronicAccountingTrialBalanceXmlRecord x) =>
        new(
            x.Id,
            x.CompanyId,
            x.FiscalPeriodId,
            x.CompanyRfc,
            x.FiscalYear,
            x.FiscalMonth,
            x.SchemaVersion,
            x.SendType,
            x.OutputFormat,
            x.FileName,
            x.TotalAccountsIncluded,
            x.TotalDebit,
            x.TotalCredit,
            x.XmlPayload);

    private static ElectronicAccountingPolicyHeaderLegacyDto MapPolicyHeaderDto(
        ElectronicAccountingPolicyHeaderRecord x,
        List<ElectronicAccountingPolicyEntryLegacyDto> entries) =>
        new(
            x.Id,
            x.CompanyId,
            x.FiscalPeriodId,
            x.CompanyRfc,
            x.FiscalYear,
            x.FiscalMonth,
            x.SchemaVersion,
            x.RequestType,
            x.OrderNumber,
            x.ProcessNumber,
            x.FileName,
            x.TotalDebit,
            x.TotalCredit,
            x.XmlPayload,
            entries);
}
