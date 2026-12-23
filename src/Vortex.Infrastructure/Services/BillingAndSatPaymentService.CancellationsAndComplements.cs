using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.BillingAndSat.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class BillingAndSatPaymentService
{
    public async Task<Result<IReadOnlyList<FiscalCancellationNoticeDto>>> GetCancellationNoticesAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var entities = await _dbContext.FiscalCancellationNotices
                .Where(c => !c.IsDeleted)
                .OrderByDescending(c => c.RequestedAtUtc)
                .ToListAsync(cancellationToken);

            var dtos = entities.Select(c => new FiscalCancellationNoticeDto(
                c.Id,
                c.CompanyId,
                c.DocumentUuid,
                c.DocumentFolio,
                c.DocumentType,
                c.CancellationReasonSatCode,
                c.ReplacementUuid,
                c.CancellationStatus,
                c.RequestedBy,
                c.RequestedAtUtc,
                c.ResponseReceivedAtUtc,
                c.DigitalSignatureHash
            )).ToList();

            return Result<IReadOnlyList<FiscalCancellationNoticeDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar solicitudes de cancelación para empresa {CompanyId}", companyId);
            return Result<IReadOnlyList<FiscalCancellationNoticeDto>>.Failure("No fue posible listar las cancelaciones fiscales.");
        }
    }

    public async Task<Result<FiscalCancellationNoticeDto>> CreateCancellationNoticeAsync(int companyId, CreateFiscalCancellationNoticeCommand command, CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IBillingAndSatPaymentPolicy>(companyId);

            var rawData = $"CANCEL|UUID:{command.DocumentUuid}|MOTIVO:{command.CancellationReasonSatCode}|REPLACE:{command.ReplacementUuid}|DATE:{DateTime.UtcNow:O}";
            var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(rawData))).ToLowerInvariant();

            var notice = new FiscalCancellationNotice
            {
                CompanyId = companyId,
                DocumentUuid = command.DocumentUuid.Trim(),
                DocumentFolio = command.DocumentFolio.Trim(),
                DocumentType = command.DocumentType.Trim(),
                CancellationReasonSatCode = command.CancellationReasonSatCode.Trim(),
                ReplacementUuid = command.ReplacementUuid?.Trim(),
                CancellationStatus = "Solicitada",
                RequestedBy = command.RequestedBy.Trim(),
                RequestedAtUtc = DateTime.UtcNow,
                DigitalSignatureHash = hash,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = command.RequestedBy.Trim()
            };

            await _dbContext.FiscalCancellationNotices.AddAsync(notice, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new FiscalCancellationNoticeDto(
                notice.Id,
                notice.CompanyId,
                notice.DocumentUuid,
                notice.DocumentFolio,
                notice.DocumentType,
                notice.CancellationReasonSatCode,
                notice.ReplacementUuid,
                notice.CancellationStatus,
                notice.RequestedBy,
                notice.RequestedAtUtc,
                notice.ResponseReceivedAtUtc,
                notice.DigitalSignatureHash
            );

            return Result<FiscalCancellationNoticeDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar solicitud de cancelación fiscal para empresa {CompanyId}", companyId);
            return Result<FiscalCancellationNoticeDto>.Failure("No fue posible registrar la solicitud de cancelación fiscal.");
        }
    }

    public async Task<Result<IReadOnlyList<InvoiceComplementAttachmentRecordDto>>> GetComplementAttachmentsAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var entities = await _dbContext.InvoiceComplementAttachmentRecords
                .Where(a => !a.IsDeleted)
                .OrderByDescending(a => a.AttachmentDateUtc)
                .ToListAsync(cancellationToken);

            var dtos = entities.Select(a => new InvoiceComplementAttachmentRecordDto(
                a.Id,
                a.CompanyId,
                a.InvoiceUuid,
                a.InvoiceFolio,
                a.RelatedContraReceiptFolio,
                a.ComplementType,
                a.ComplementUuid,
                a.AmountApplied,
                a.Currency,
                a.AttachmentDateUtc,
                a.AttachedBy,
                a.IsActive
            )).ToList();

            return Result<IReadOnlyList<InvoiceComplementAttachmentRecordDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar complementos asociados para empresa {CompanyId}", companyId);
            return Result<IReadOnlyList<InvoiceComplementAttachmentRecordDto>>.Failure("No fue posible listar los complementos adjuntos.");
        }
    }

    public async Task<Result<InvoiceComplementAttachmentRecordDto>> CreateComplementAttachmentAsync(int companyId, CreateInvoiceComplementAttachmentCommand command, CancellationToken cancellationToken = default)
    {
        try
        {
            var record = new InvoiceComplementAttachmentRecord
            {
                CompanyId = companyId,
                InvoiceUuid = command.InvoiceUuid.Trim(),
                InvoiceFolio = command.InvoiceFolio.Trim(),
                RelatedContraReceiptFolio = command.RelatedContraReceiptFolio?.Trim(),
                ComplementType = command.ComplementType.Trim(),
                ComplementUuid = command.ComplementUuid?.Trim(),
                AmountApplied = command.AmountApplied,
                Currency = string.IsNullOrWhiteSpace(command.Currency) ? "MXN" : command.Currency.Trim().ToUpperInvariant(),
                AttachmentDateUtc = DateTime.UtcNow,
                AttachedBy = command.AttachedBy.Trim(),
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = command.AttachedBy.Trim()
            };

            await _dbContext.InvoiceComplementAttachmentRecords.AddAsync(record, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new InvoiceComplementAttachmentRecordDto(
                record.Id,
                record.CompanyId,
                record.InvoiceUuid,
                record.InvoiceFolio,
                record.RelatedContraReceiptFolio,
                record.ComplementType,
                record.ComplementUuid,
                record.AmountApplied,
                record.Currency,
                record.AttachmentDateUtc,
                record.AttachedBy,
                record.IsActive
            );

            return Result<InvoiceComplementAttachmentRecordDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al adjuntar complemento a factura para empresa {CompanyId}", companyId);
            return Result<InvoiceComplementAttachmentRecordDto>.Failure("No fue posible asociar el complemento a la factura.");
        }
    }
}
