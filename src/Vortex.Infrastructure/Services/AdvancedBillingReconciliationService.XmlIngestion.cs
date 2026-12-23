using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.AdvancedBillingReconciliation.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class AdvancedBillingReconciliationService
{
    public async Task<Result<PagedResult<XmlIngestionBatchPackageDto>>> GetXmlBatchesAsync(
        int companyId,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.XmlIngestionBatchPackages
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(b => b.CreatedAtUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new XmlIngestionBatchPackageDto(
                b.Id,
                b.CompanyId,
                b.BatchFolio,
                b.BatchType,
                b.PackageFileName,
                b.TotalFilesCount,
                b.ValidFilesCount,
                b.RejectedFilesCount,
                b.TotalBatchAmount,
                b.ProcessingStatus,
                b.ProcessingNotes,
                b.CreatedAtUtc
            ))
            .ToListAsync(cancellationToken);

        return Result<PagedResult<XmlIngestionBatchPackageDto>>.Success(
            new PagedResult<XmlIngestionBatchPackageDto>(items, totalCount, pageNumber, pageSize));
    }

    public async Task<Result<XmlIngestionBatchPackageDto>> CreateXmlBatchAsync(CreateXmlIngestionBatchCommand command, CancellationToken cancellationToken = default)
    {
        var batch = new XmlIngestionBatchPackage
        {
            CompanyId = command.CompanyId,
            BatchFolio = command.BatchFolio,
            BatchType = command.BatchType,
            PackageFileName = command.PackageFileName,
            TotalFilesCount = command.TotalFilesCount,
            ValidFilesCount = command.TotalFilesCount,
            RejectedFilesCount = 0,
            TotalBatchAmount = command.TotalBatchAmount,
            ProcessingStatus = "COMPLETADO",
            ProcessingNotes = command.ProcessingNotes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "XML_INGESTION_SYSTEM"
        };

        _dbContext.XmlIngestionBatchPackages.Add(batch);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new XmlIngestionBatchPackageDto(
            batch.Id,
            batch.CompanyId,
            batch.BatchFolio,
            batch.BatchType,
            batch.PackageFileName,
            batch.TotalFilesCount,
            batch.ValidFilesCount,
            batch.RejectedFilesCount,
            batch.TotalBatchAmount,
            batch.ProcessingStatus,
            batch.ProcessingNotes,
            batch.CreatedAtUtc
        );

        return Result<XmlIngestionBatchPackageDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<XmlIngestionParsedRecordDto>>> GetXmlParsedRecordsAsync(int batchPackageId, CancellationToken cancellationToken = default)
    {
        var items = await _dbContext.XmlIngestionParsedRecords
            .AsNoTracking()
            .Where(r => r.BatchPackageId == batchPackageId)
            .OrderBy(r => r.Id)
            .Select(r => new XmlIngestionParsedRecordDto(
                r.Id,
                r.BatchPackageId,
                r.SatUuid,
                r.Series,
                r.Folio,
                r.IssuerRfc,
                r.IssuerName,
                r.ReceiverRfc,
                r.ReceiverName,
                r.InvoiceDateUtc,
                r.CfdiType,
                r.CfdiVersion,
                r.SubtotalAmount,
                r.TaxAmount,
                r.TotalAmount,
                r.SatValidationStatus,
                r.ValidationErrorMessage,
                r.IsReconciled
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<XmlIngestionParsedRecordDto>>.Success(items);
    }

    public async Task<Result<XmlIngestionParsedRecordDto>> CreateXmlParsedRecordAsync(CreateXmlParsedRecordCommand command, CancellationToken cancellationToken = default)
    {
        var policy = _tenantPolicyProvider.GetPolicy<IAdvancedBillingReconciliationPolicy>(command.CompanyId);

        if (policy.RequiresCfdi40OnlyForExpenses && command.CfdiType == "E" && command.CfdiVersion != "4.0")
        {
            return Result<XmlIngestionParsedRecordDto>.Failure(
                $"La política de la empresa exige exclusivamente CFDI versión 4.0 para comprobantes de Egreso/Gastos. Versión provista: {command.CfdiVersion}");
        }

        var record = new XmlIngestionParsedRecord
        {
            CompanyId = command.CompanyId,
            BatchPackageId = command.BatchPackageId,
            SatUuid = command.SatUuid,
            Series = command.Series,
            Folio = command.Folio,
            IssuerRfc = command.IssuerRfc,
            IssuerName = command.IssuerName,
            ReceiverRfc = command.ReceiverRfc,
            ReceiverName = command.ReceiverName,
            InvoiceDateUtc = command.InvoiceDateUtc == default ? DateTime.UtcNow : command.InvoiceDateUtc,
            CfdiType = command.CfdiType,
            CfdiVersion = command.CfdiVersion,
            SubtotalAmount = command.SubtotalAmount,
            TaxAmount = command.TaxAmount,
            TotalAmount = command.TotalAmount,
            SatValidationStatus = command.SatValidationStatus,
            ValidationErrorMessage = command.ValidationErrorMessage,
            IsReconciled = false,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "XML_PARSER"
        };

        _dbContext.XmlIngestionParsedRecords.Add(record);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new XmlIngestionParsedRecordDto(
            record.Id,
            record.BatchPackageId,
            record.SatUuid,
            record.Series,
            record.Folio,
            record.IssuerRfc,
            record.IssuerName,
            record.ReceiverRfc,
            record.ReceiverName,
            record.InvoiceDateUtc,
            record.CfdiType,
            record.CfdiVersion,
            record.SubtotalAmount,
            record.TaxAmount,
            record.TotalAmount,
            record.SatValidationStatus,
            record.ValidationErrorMessage,
            record.IsReconciled
        );

        return Result<XmlIngestionParsedRecordDto>.Success(dto);
    }
}
