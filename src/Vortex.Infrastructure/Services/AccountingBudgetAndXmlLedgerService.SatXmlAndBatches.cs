using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class AccountingBudgetAndXmlLedgerService
{
    public async Task<PagedResult<SatElectronicAccountingXmlSubmissionDto>> GetSatXmlSubmissionsAsync(int companyId, int page, int pageSize, string? documentType = null, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var query = _db.SatElectronicAccountingXmlSubmissions.IgnoreQueryFilters()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(documentType))
            query = query.Where(x => x.DocumentType == documentType);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(x => x.FiscalYear)
            .ThenByDescending(x => x.FiscalMonth)
            .ThenByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new SatElectronicAccountingXmlSubmissionDto(
                x.Id, x.CompanyId, x.SubmissionFolio, x.Rfc, x.FiscalYear, x.FiscalMonth,
                x.DocumentType, x.SendType, x.RequestType, x.OrderNumber, x.ProcedureNumber,
                x.SchemaVersion, x.TotalAccountsOrPolicies, x.XmlPayloadHashSha256,
                x.XmlContentPreview, x.SatDigitalSeal, x.Status, x.CreatedAtUtc
            ))
            .ToListAsync(ct);

        return PagedResult<SatElectronicAccountingXmlSubmissionDto>.Create(items, total, page, pageSize);
    }

    public async Task<Result<SatElectronicAccountingXmlSubmissionDto>> GenerateSatXmlSubmissionAsync(GenerateSatElectronicXmlDto dto, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(dto.CompanyId, ct);
        var policy = _policyProvider.GetPolicy<IAccountingBudgetAndXmlLedgerPolicy>(dto.CompanyId);

        if (!policy.ValidateSatXmlRequestMetadata(dto.DocumentType, dto.RequestType, dto.OrderNumber, dto.ProcedureNumber, out var validationError))
        {
            return Result<SatElectronicAccountingXmlSubmissionDto>.Failure(validationError!);
        }

        var seal = policy.ComputeAuditFolio(dto.Rfc.Trim().ToUpperInvariant(), dto.FiscalYear, dto.FiscalMonth, dto.DocumentType, dto.SendType);
        var folio = $"SAT-XML-{dto.CompanyId}-{dto.FiscalYear}{dto.FiscalMonth:D2}-{Random.Shared.Next(100, 999)}";

        var xmlPreview = dto.DocumentType switch
        {
            "CATALOGO_CUENTAS" => $"<?xml version=\"1.0\" encoding=\"UTF-8\"?><catalogocuentas:Catalogo Version=\"1.3\" RFC=\"{dto.Rfc}\" Mes=\"{dto.FiscalMonth:D2}\" Anio=\"{dto.FiscalYear}\" TotalCtas=\"{dto.TotalAccountsOrPolicies}\" Sello=\"{seal[..24]}...\" />",
            "POLIZAS_PERIODO" => $"<?xml version=\"1.0\" encoding=\"UTF-8\"?><PLZ:Polizas Version=\"1.3\" RFC=\"{dto.Rfc}\" Mes=\"{dto.FiscalMonth:D2}\" Anio=\"{dto.FiscalYear}\" TipoSolicitud=\"{dto.RequestType}\" NumOrden=\"{dto.OrderNumber}\" NumTramite=\"{dto.ProcedureNumber}\" Sello=\"{seal[..24]}...\" />",
            _ => $"<?xml version=\"1.0\" encoding=\"UTF-8\"?><BCE:Balanza Version=\"1.3\" RFC=\"{dto.Rfc}\" Mes=\"{dto.FiscalMonth:D2}\" Anio=\"{dto.FiscalYear}\" TipoEnvio=\"{dto.SendType}\" Sello=\"{seal[..24]}...\" />"
        };

        var entity = new SatElectronicAccountingXmlSubmission
        {
            CompanyId = dto.CompanyId,
            SubmissionFolio = folio,
            Rfc = dto.Rfc.Trim().ToUpperInvariant(),
            FiscalYear = dto.FiscalYear,
            FiscalMonth = dto.FiscalMonth,
            DocumentType = dto.DocumentType,
            SendType = dto.SendType,
            RequestType = dto.RequestType,
            OrderNumber = dto.OrderNumber,
            ProcedureNumber = dto.ProcedureNumber,
            SchemaVersion = "1.3",
            TotalAccountsOrPolicies = dto.TotalAccountsOrPolicies,
            XmlPayloadHashSha256 = seal,
            XmlContentPreview = xmlPreview,
            SatDigitalSeal = seal,
            Status = "VALIDADO_XSD"
        };

        await _db.SatElectronicAccountingXmlSubmissions.AddAsync(entity, ct);
        await LogAuditAsync(dto.CompanyId, nameof(SatElectronicAccountingXmlSubmission), entity.Id, "EMISION_XML_ANEXO24", $"Folio {folio} Tipo {dto.DocumentType} ({dto.FiscalYear}-{dto.FiscalMonth:D2})", ct);
        await _db.SaveChangesAsync(ct);

        return Result<SatElectronicAccountingXmlSubmissionDto>.Success(new SatElectronicAccountingXmlSubmissionDto(
            entity.Id, entity.CompanyId, entity.SubmissionFolio, entity.Rfc, entity.FiscalYear, entity.FiscalMonth,
            entity.DocumentType, entity.SendType, entity.RequestType, entity.OrderNumber, entity.ProcedureNumber,
            entity.SchemaVersion, entity.TotalAccountsOrPolicies, entity.XmlPayloadHashSha256,
            entity.XmlContentPreview, entity.SatDigitalSeal, entity.Status, entity.CreatedAtUtc
        ));
    }

    public async Task<PagedResult<JournalPolicyRegenerationBatchDto>> GetRegenerationBatchesAsync(int companyId, int page, int pageSize, string? operationType = null, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var query = _db.JournalPolicyRegenerationBatches.IgnoreQueryFilters()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(operationType))
            query = query.Where(x => x.OperationType == operationType);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new JournalPolicyRegenerationBatchDto(
                x.Id, x.CompanyId, x.BatchFolio, x.OperationType, x.SourceModule,
                x.FiscalYear, x.FiscalMonth, x.TotalPoliciesProcessed,
                x.TotalDebitsAmount, x.TotalCreditsAmount, x.IsBalanced,
                x.ValidationErrorsCount, x.ExecutionLog, x.IntegritySignatureSha256,
                x.Status, x.CreatedAtUtc
            ))
            .ToListAsync(ct);

        return PagedResult<JournalPolicyRegenerationBatchDto>.Create(items, total, page, pageSize);
    }

    public async Task<Result<JournalPolicyRegenerationBatchDto>> ProcessPolicyRegenerationBatchAsync(ExecutePolicyRegenerationBatchDto dto, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(dto.CompanyId, ct);

        var diff = Math.Abs(dto.TotalDebitsAmount - dto.TotalCreditsAmount);
        if (diff >= 0.01m)
        {
            return Result<JournalPolicyRegenerationBatchDto>.Failure($"Violación de Partida Doble Contable (NIF A-2): El total de cargos (${dto.TotalDebitsAmount:N2}) no cuadra con el total de abonos (${dto.TotalCreditsAmount:N2}). Diferencia: ${diff:N2}.");
        }

        var folio = $"REG-PLZ-{dto.CompanyId}-{dto.FiscalYear}{dto.FiscalMonth:D2}-{Random.Shared.Next(100, 999)}";
        var hash = ComputeSha256($"{folio}:{dto.OperationType}:{dto.SourceModule}:{dto.TotalDebitsAmount}:{dto.TotalCreditsAmount}");

        var entity = new JournalPolicyRegenerationBatch
        {
            CompanyId = dto.CompanyId,
            BatchFolio = folio,
            OperationType = dto.OperationType,
            SourceModule = dto.SourceModule.Trim().ToUpperInvariant(),
            FiscalYear = dto.FiscalYear,
            FiscalMonth = dto.FiscalMonth,
            TotalPoliciesProcessed = dto.TotalPoliciesProcessed,
            TotalDebitsAmount = dto.TotalDebitsAmount,
            TotalCreditsAmount = dto.TotalCreditsAmount,
            ValidationErrorsCount = 0,
            ExecutionLog = string.IsNullOrWhiteSpace(dto.ExecutionNotes)
                ? $"Lote {dto.OperationType} de {dto.TotalPoliciesProcessed} pólizas del módulo {dto.SourceModule} procesado y cuadrado al 100%."
                : $"Lote procesado: {dto.ExecutionNotes}",
            IntegritySignatureSha256 = hash,
            Status = "COMPLETADO"
        };

        await _db.JournalPolicyRegenerationBatches.AddAsync(entity, ct);
        await LogAuditAsync(dto.CompanyId, nameof(JournalPolicyRegenerationBatch), entity.Id, dto.OperationType, $"Folio {folio} ({dto.TotalPoliciesProcessed} pólizas)", ct);
        await _db.SaveChangesAsync(ct);

        return Result<JournalPolicyRegenerationBatchDto>.Success(new JournalPolicyRegenerationBatchDto(
            entity.Id, entity.CompanyId, entity.BatchFolio, entity.OperationType, entity.SourceModule,
            entity.FiscalYear, entity.FiscalMonth, entity.TotalPoliciesProcessed,
            entity.TotalDebitsAmount, entity.TotalCreditsAmount, entity.IsBalanced,
            entity.ValidationErrorsCount, entity.ExecutionLog, entity.IntegritySignatureSha256,
            entity.Status, entity.CreatedAtUtc
        ));
    }
}
