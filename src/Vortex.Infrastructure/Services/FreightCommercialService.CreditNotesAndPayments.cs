using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.CommercialAgreements.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class FreightCommercialService
{
    public async Task<Result<IReadOnlyList<CommercialCreditNoteReasonDto>>> GetCreditNoteReasonsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var items = await _dbContext.CommercialCreditNoteReasons
                .Where(r => !r.IsDeleted)
                .OrderBy(r => r.ReasonCode)
                .Select(r => new CommercialCreditNoteReasonDto(
                    r.Id,
                    r.CompanyId,
                    r.ReasonCode,
                    r.ReasonDescription,
                    r.SatConceptCode,
                    r.Category,
                    r.RequiresOperationalClaimReport,
                    r.MaxAllowedPercentageWithoutDualApproval,
                    r.Status,
                    r.CreatedAtUtc
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<CommercialCreditNoteReasonDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar motivos normativos de nota de crédito.");
            return Result<IReadOnlyList<CommercialCreditNoteReasonDto>>.Failure($"Error al consultar motivos: {ex.Message}");
        }
    }

    public async Task<Result<CommercialCreditNoteReasonDto>> CreateCreditNoteReasonAsync(CreateCommercialCreditNoteReasonRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = new CommercialCreditNoteReason
            {
                CompanyId = CurrentCompanyId,
                ReasonCode = request.ReasonCode.Trim().ToUpperInvariant(),
                ReasonDescription = request.ReasonDescription.Trim(),
                SatConceptCode = string.IsNullOrWhiteSpace(request.SatConceptCode) ? "84111506" : request.SatConceptCode.Trim(),
                Category = request.Category,
                RequiresOperationalClaimReport = request.RequiresOperationalClaimReport,
                MaxAllowedPercentageWithoutDualApproval = request.MaxAllowedPercentageWithoutDualApproval,
                Status = "ACTIVO"
            };

            _dbContext.CommercialCreditNoteReasons.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<CommercialCreditNoteReasonDto>.Success(new CommercialCreditNoteReasonDto(
                entity.Id,
                entity.CompanyId,
                entity.ReasonCode,
                entity.ReasonDescription,
                entity.SatConceptCode,
                entity.Category,
                entity.RequiresOperationalClaimReport,
                entity.MaxAllowedPercentageWithoutDualApproval,
                entity.Status,
                entity.CreatedAtUtc
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear motivo normativo de nota de crédito.");
            return Result<CommercialCreditNoteReasonDto>.Failure($"Error al crear motivo: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<CommercialFreightCreditNoteDto>>> GetCreditNotesAsync(int? customerId, CancellationToken cancellationToken = default)
    {
        try
        {
            var items = await _dbContext.CommercialFreightCreditNotes
                .Where(c => (!customerId.HasValue || c.CustomerId == customerId.Value) && !c.IsDeleted)
                .OrderByDescending(c => c.CreatedAtUtc)
                .Select(c => new CommercialFreightCreditNoteDto(
                    c.Id,
                    c.CompanyId,
                    c.CreditNoteFolio,
                    c.Serie,
                    c.CustomerId,
                    c.CustomerName,
                    c.CustomerRfc,
                    c.ReasonId,
                    c.ReasonCode,
                    c.ReasonDescription,
                    c.RelatedInvoiceId,
                    c.RelatedInvoiceFolio,
                    c.FiscalUuid,
                    c.SubtotalMxn,
                    c.VatAmountMxn,
                    c.RetentionVatAmountMxn,
                    c.TotalAmountMxn,
                    c.AppliedAmountMxn,
                    c.AvailableBalanceMxn,
                    c.Status,
                    c.RequiresDualApproval,
                    c.ApprovedBy,
                    c.ApprovedAtUtc,
                    c.CreatedAtUtc
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<CommercialFreightCreditNoteDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar notas de crédito comerciales.");
            return Result<IReadOnlyList<CommercialFreightCreditNoteDto>>.Failure($"Error al consultar notas de crédito: {ex.Message}");
        }
    }

    public async Task<Result<CommercialFreightCreditNoteDto>> CreateCreditNoteAsync(CreateCommercialFreightCreditNoteRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var requiresDual = Policy.RequiresDualApprovalForCreditNote(request.TotalAmountMxn, 0m);

            var entity = new CommercialFreightCreditNote
            {
                CompanyId = CurrentCompanyId,
                CreditNoteFolio = request.CreditNoteFolio.Trim().ToUpperInvariant(),
                Serie = string.IsNullOrWhiteSpace(request.Serie) ? "NC" : request.Serie.Trim().ToUpperInvariant(),
                CustomerId = request.CustomerId,
                CustomerName = request.CustomerName.Trim(),
                CustomerRfc = request.CustomerRfc?.Trim().ToUpperInvariant() ?? string.Empty,
                ReasonId = request.ReasonId,
                ReasonCode = request.ReasonCode.Trim().ToUpperInvariant(),
                ReasonDescription = request.ReasonDescription.Trim(),
                RelatedInvoiceId = request.RelatedInvoiceId,
                RelatedInvoiceFolio = request.RelatedInvoiceFolio?.Trim().ToUpperInvariant() ?? string.Empty,
                FiscalUuid = Guid.NewGuid().ToString().ToUpperInvariant(),
                SubtotalMxn = request.SubtotalMxn,
                VatAmountMxn = request.VatAmountMxn,
                RetentionVatAmountMxn = request.RetentionVatAmountMxn,
                TotalAmountMxn = request.TotalAmountMxn,
                AppliedAmountMxn = 0m,
                AvailableBalanceMxn = request.TotalAmountMxn,
                Status = "EMITIDA",
                RequiresDualApproval = requiresDual,
                ApprovedBy = "GERENCIA_COBRANZA",
                ApprovedAtUtc = DateTime.UtcNow
            };

            _dbContext.CommercialFreightCreditNotes.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<CommercialFreightCreditNoteDto>.Success(new CommercialFreightCreditNoteDto(
                entity.Id,
                entity.CompanyId,
                entity.CreditNoteFolio,
                entity.Serie,
                entity.CustomerId,
                entity.CustomerName,
                entity.CustomerRfc,
                entity.ReasonId,
                entity.ReasonCode,
                entity.ReasonDescription,
                entity.RelatedInvoiceId,
                entity.RelatedInvoiceFolio,
                entity.FiscalUuid,
                entity.SubtotalMxn,
                entity.VatAmountMxn,
                entity.RetentionVatAmountMxn,
                entity.TotalAmountMxn,
                entity.AppliedAmountMxn,
                entity.AvailableBalanceMxn,
                entity.Status,
                entity.RequiresDualApproval,
                entity.ApprovedBy,
                entity.ApprovedAtUtc,
                entity.CreatedAtUtc
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al emitir nota de crédito comercial.");
            return Result<CommercialFreightCreditNoteDto>.Failure($"Error al emitir nota de crédito: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<FreightInvoicePaymentApplicationDto>>> GetPaymentApplicationsAsync(int? customerId, CancellationToken cancellationToken = default)
    {
        try
        {
            var items = await _dbContext.FreightInvoicePaymentApplications
                .Include(p => p.Details)
                .Where(p => (!customerId.HasValue || p.CustomerId == customerId.Value) && !p.IsDeleted)
                .OrderByDescending(p => p.ApplicationDateUtc)
                .Select(p => new FreightInvoicePaymentApplicationDto(
                    p.Id,
                    p.CompanyId,
                    p.ApplicationFolio,
                    p.CustomerId,
                    p.CustomerName,
                    p.SourceType,
                    p.SourceDepositId,
                    p.SourceCreditNoteId,
                    p.SourceFolio,
                    p.TotalAppliedAmountMxn,
                    p.ApplicationDateUtc,
                    p.BankReferenceTrackingCode,
                    p.Status,
                    p.Notes,
                    p.Details.Where(d => !d.IsDeleted).Select(d => new FreightInvoicePaymentApplicationDetailDto(
                        d.Id,
                        d.CompanyId,
                        d.FreightInvoicePaymentApplicationId,
                        d.FreightInvoiceId,
                        d.InvoiceFolio,
                        d.InvoiceFiscalUuid,
                        d.PreviousInvoiceBalanceMxn,
                        d.AppliedAmountMxn,
                        d.RemainingInvoiceBalanceMxn,
                        d.InstallmentNumber,
                        d.ApplicationDateUtc
                    )).ToList(),
                    p.CreatedAtUtc
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<FreightInvoicePaymentApplicationDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar aplicaciones de pago.");
            return Result<IReadOnlyList<FreightInvoicePaymentApplicationDto>>.Failure($"Error al consultar aplicaciones de pago: {ex.Message}");
        }
    }

    public async Task<Result<FreightInvoicePaymentApplicationDto>> CreatePaymentApplicationAsync(CreateFreightInvoicePaymentApplicationRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            if (request.SourceDepositId.HasValue && request.SourceType == "DEPOSITO_BANCARIO")
            {
                var deposit = await _dbContext.CustomerFreightDeposits
                    .FirstOrDefaultAsync(d => d.Id == request.SourceDepositId.Value && !d.IsDeleted, cancellationToken);
                if (deposit != null)
                {
                    if (request.TotalAppliedAmountMxn > deposit.AvailableBalanceMxn)
                        return Result<FreightInvoicePaymentApplicationDto>.Failure($"El importe aplicado (${request.TotalAppliedAmountMxn:N2}) supera el saldo disponible del depósito (${deposit.AvailableBalanceMxn:N2}).");

                    deposit.AvailableBalanceMxn -= request.TotalAppliedAmountMxn;
                    deposit.AppliedAmountMxn += request.TotalAppliedAmountMxn;
                    deposit.Status = deposit.AvailableBalanceMxn <= 0 ? "AGOTADO" : "PARCIALMENTE_APLICADO";
                }
            }
            else if (request.SourceCreditNoteId.HasValue && request.SourceType == "NOTA_CREDITO")
            {
                var creditNote = await _dbContext.CommercialFreightCreditNotes
                    .FirstOrDefaultAsync(c => c.Id == request.SourceCreditNoteId.Value && !c.IsDeleted, cancellationToken);
                if (creditNote != null)
                {
                    if (request.TotalAppliedAmountMxn > creditNote.AvailableBalanceMxn)
                        return Result<FreightInvoicePaymentApplicationDto>.Failure($"El importe aplicado (${request.TotalAppliedAmountMxn:N2}) supera el saldo disponible de la nota de crédito (${creditNote.AvailableBalanceMxn:N2}).");

                    creditNote.AvailableBalanceMxn -= request.TotalAppliedAmountMxn;
                    creditNote.AppliedAmountMxn += request.TotalAppliedAmountMxn;
                    creditNote.Status = creditNote.AvailableBalanceMxn <= 0 ? "TOTALMENTE_APLICADA" : "PARCIALMENTE_APLICADA";
                }
            }

            var application = new FreightInvoicePaymentApplication
            {
                CompanyId = CurrentCompanyId,
                ApplicationFolio = request.ApplicationFolio.Trim().ToUpperInvariant(),
                CustomerId = request.CustomerId,
                CustomerName = request.CustomerName.Trim(),
                SourceType = request.SourceType,
                SourceDepositId = request.SourceDepositId,
                SourceCreditNoteId = request.SourceCreditNoteId,
                SourceFolio = request.SourceFolio?.Trim().ToUpperInvariant() ?? string.Empty,
                TotalAppliedAmountMxn = request.TotalAppliedAmountMxn,
                ApplicationDateUtc = request.ApplicationDateUtc,
                BankReferenceTrackingCode = request.BankReferenceTrackingCode?.Trim().ToUpperInvariant() ?? string.Empty,
                Status = "APLICADO",
                Notes = request.Notes?.Trim() ?? string.Empty
            };

            foreach (var detailReq in request.Details)
            {
                var remaining = Math.Max(0m, detailReq.PreviousInvoiceBalanceMxn - detailReq.AppliedAmountMxn);
                application.Details.Add(new FreightInvoicePaymentApplicationDetail
                {
                    CompanyId = CurrentCompanyId,
                    FreightInvoiceId = detailReq.FreightInvoiceId,
                    InvoiceFolio = detailReq.InvoiceFolio.Trim().ToUpperInvariant(),
                    InvoiceFiscalUuid = string.IsNullOrWhiteSpace(detailReq.InvoiceFiscalUuid) ? Guid.NewGuid().ToString().ToUpperInvariant() : detailReq.InvoiceFiscalUuid.Trim(),
                    PreviousInvoiceBalanceMxn = detailReq.PreviousInvoiceBalanceMxn,
                    AppliedAmountMxn = detailReq.AppliedAmountMxn,
                    RemainingInvoiceBalanceMxn = remaining,
                    InstallmentNumber = detailReq.InstallmentNumber,
                    ApplicationDateUtc = request.ApplicationDateUtc
                });
            }

            _dbContext.FreightInvoicePaymentApplications.Add(application);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var detailDtos = application.Details.Select(d => new FreightInvoicePaymentApplicationDetailDto(
                d.Id,
                d.CompanyId,
                d.FreightInvoicePaymentApplicationId,
                d.FreightInvoiceId,
                d.InvoiceFolio,
                d.InvoiceFiscalUuid,
                d.PreviousInvoiceBalanceMxn,
                d.AppliedAmountMxn,
                d.RemainingInvoiceBalanceMxn,
                d.InstallmentNumber,
                d.ApplicationDateUtc
            )).ToList();

            return Result<FreightInvoicePaymentApplicationDto>.Success(new FreightInvoicePaymentApplicationDto(
                application.Id,
                application.CompanyId,
                application.ApplicationFolio,
                application.CustomerId,
                application.CustomerName,
                application.SourceType,
                application.SourceDepositId,
                application.SourceCreditNoteId,
                application.SourceFolio,
                application.TotalAppliedAmountMxn,
                application.ApplicationDateUtc,
                application.BankReferenceTrackingCode,
                application.Status,
                application.Notes,
                detailDtos,
                application.CreatedAtUtc
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar aplicación de pagos a facturas.");
            return Result<FreightInvoicePaymentApplicationDto>.Failure($"Error al aplicar pago: {ex.Message}");
        }
    }
}
