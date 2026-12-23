using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.CreditNotesAndRep.Dtos;
using Vortex.Common.Results;
using Vortex.Common.Security;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.PacEmulator.Models;

namespace Vortex.Infrastructure.Services;

public partial class CreditNoteAndRepService
{
    public async Task<Result<CreditNoteSummaryDto>> AuthorizeCreditNoteAsync(
        AuthorizeCreditNoteCommand command,
        CancellationToken ct = default)
    {
        try
        {
            var note = await _dbContext.CreditNotes.FirstOrDefaultAsync(x => x.Id == command.CreditNoteId, ct);
            if (note == null)
            {
                return Result<CreditNoteSummaryDto>.Failure($"Nota de crédito {command.CreditNoteId} no encontrada.");
            }

            note.IsApproved = true;
            note.ApprovedByUser = command.ApprovedByUser;
            note.ApprovedAtUtc = DateTime.UtcNow;
            note.Status = CreditNoteStatus.ReadyToStamp;
            note.UpdatedAtUtc = DateTime.UtcNow;
            note.UpdatedBy = command.ApprovedByUser;

            await _dbContext.SaveChangesAsync(ct);

            return Result<CreditNoteSummaryDto>.Success(new CreditNoteSummaryDto(
                note.Id,
                note.CompanyId,
                note.Folio,
                note.Serie,
                note.CustomerId,
                note.CustomerName,
                note.CustomerRfc,
                note.Currency,
                note.Subtotal,
                note.VatAmount,
                note.RetentionVatAmount,
                note.TotalAmount,
                note.AvailableBalance,
                note.Status,
                note.ConceptType,
                note.FiscalUuid,
                note.TimbradoAtUtc,
                note.PacProvider,
                note.RequiresDualApproval,
                note.IsApproved,
                note.ApprovedByUser,
                note.SecurityHashSha256,
                note.CreatedAtUtc));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al autorizar nota de crédito {Id}", command.CreditNoteId);
            return Result<CreditNoteSummaryDto>.Failure($"Error al autorizar la nota de crédito: {ex.Message}");
        }
    }

    public async Task<Result<StampCreditNoteResultDto>> StampCreditNoteAsync(
        StampCreditNoteCommand command,
        CancellationToken ct = default)
    {
        try
        {
            var note = await _dbContext.CreditNotes
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x => x.Id == command.CreditNoteId, ct);

            if (note == null)
            {
                return Result<StampCreditNoteResultDto>.Failure($"Nota de crédito {command.CreditNoteId} no encontrada.");
            }

            if (note.Status == CreditNoteStatus.Stamped || note.Status == CreditNoteStatus.PartiallyApplied || note.Status == CreditNoteStatus.FullyApplied)
            {
                return Result<StampCreditNoteResultDto>.Failure("La nota de crédito ya se encuentra timbrada ante el SAT.");
            }

            var policy = _tenantPolicyProvider.GetPolicy<ICreditNoteAndRepPolicy>(note.CompanyId);
            var validation = policy.ValidateCreditNoteForStamping(note, 0m);

            if (!validation.IsValid)
            {
                return Result<StampCreditNoteResultDto>.Failure(
                    $"Validación fiscal fallida: {string.Join(" | ", validation.ValidationErrors)}");
            }

            var pacRouting = policy.DeterminePacRouting(BillingPacProvider.Edicom, command.ForceFailoverPac, 0);

            var company = await _dbContext.Companies.AsNoTracking()
                .Include(c => c.TaxProfile)
                .FirstOrDefaultAsync(c => c.Id == note.CompanyId, ct);
            var emisorRfc = company?.Rfc?.Trim();
            var emisorNombre = company?.BusinessName?.Trim();
            var emisorRegimen = company?.TaxProfile?.TaxRegime?.Trim();
            var emisorCp = company?.TaxProfile?.PostalCode?.Trim();
            if (string.IsNullOrWhiteSpace(emisorRfc) || string.IsNullOrWhiteSpace(emisorNombre) ||
                string.IsNullOrWhiteSpace(emisorRegimen) || string.IsNullOrWhiteSpace(emisorCp))
            {
                return Result<StampCreditNoteResultDto>.Failure(
                    "La empresa emisora requiere RFC, razón social, régimen fiscal y código postal para timbrar la nota de crédito.",
                    "COMPANY_TAX_DATA_REQUIRED");
            }

            var pacReq = new PacTimbradoRequest(
                Folio: note.Folio,
                Serie: note.Serie,
                FechaEmisionUtc: DateTime.UtcNow,
                RfcEmisor: emisorRfc,
                NombreEmisor: emisorNombre,
                RegimenFiscalEmisor: emisorRegimen,
                LugarExpedicion: emisorCp,
                RfcReceptor: note.CustomerRfc,
                NombreReceptor: note.CustomerName,
                DomicilioFiscalReceptor: note.CustomerZipCode,
                RegimenFiscalReceptor: note.CustomerTaxRegime,
                UsoCFDI: note.CfdiUse,
                FormaPago: "15",
                MetodoPago: "PUE",
                Moneda: string.IsNullOrWhiteSpace(note.Currency) ? "MXN" : note.Currency,
                TipoDeComprobante: "E",
                SubTotal: note.Subtotal,
                Total: note.TotalAmount,
                TotalImpuestosTrasladados: note.VatAmount,
                TotalImpuestosRetenidos: note.RetentionVatAmount,
                Conceptos: [new PacConcepto("84111506", note.Folio, 1m, "ACT", "Actividad", string.IsNullOrWhiteSpace(note.ReasonNotes) ? "Nota de crédito" : note.ReasonNotes, note.Subtotal, note.Subtotal, "02", note.VatAmount, note.RetentionVatAmount)]);

            var stampResult = await _pacService.TimbrarCfdiAsync(pacReq, ct);
            if (stampResult.IsFailure)
                return Result<StampCreditNoteResultDto>.Failure($"Fallo en timbrado de nota de crédito ante PAC: {stampResult.Error}", stampResult.ErrorCode);

            var fiscalUuid = stampResult.Value.Uuid;
            var now = stampResult.Value.FechaTimbradoUtc;
            var satSeal = stampResult.Value.SelloSAT;
            var cfdiSeal = stampResult.Value.SelloCFD;

            note.FiscalUuid = fiscalUuid;
            note.TimbradoAtUtc = now;
            note.PacProvider = pacRouting.SelectedPac;
            note.SatSeal = satSeal;
            note.CfdiSeal = cfdiSeal;
            note.Status = CreditNoteStatus.Stamped;
            note.UpdatedAtUtc = now;
            note.UpdatedBy = command.RequestedByUser ?? "MESA_FACTURACION";

            await _dbContext.SaveChangesAsync(ct);

            _logger.LogInformation("Nota de crédito {Folio} timbrada exitosamente con UUID {Uuid} vía {Pac}",
                note.Folio, fiscalUuid, pacRouting.SelectedPac);

            return Result<StampCreditNoteResultDto>.Success(new StampCreditNoteResultDto(
                note.Id,
                fiscalUuid,
                satSeal,
                cfdiSeal,
                now,
                pacRouting.SelectedPac,
                pacRouting.IsFailover,
                note.SecurityHashSha256));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al timbrar nota de crédito {Id}", command.CreditNoteId);
            return Result<StampCreditNoteResultDto>.Failure($"Error al timbrar nota de crédito: {ex.Message}");
        }
    }

    public async Task<Result<CreditNoteApplicationResultDto>> ApplyCreditNoteToInvoiceAsync(
        ApplyCreditNoteToInvoiceCommand command,
        CancellationToken ct = default)
    {
        try
        {
            var note = await _dbContext.CreditNotes
                .Include(x => x.Applications)
                .FirstOrDefaultAsync(x => x.Id == command.CreditNoteId, ct);

            if (note == null)
            {
                return Result<CreditNoteApplicationResultDto>.Failure($"Nota de crédito {command.CreditNoteId} no encontrada.");
            }

            var invoice = await _dbContext.FreightInvoices.FirstOrDefaultAsync(x => x.Id == command.FreightInvoiceId, ct);
            if (invoice == null)
            {
                return Result<CreditNoteApplicationResultDto>.Failure($"Factura de flete {command.FreightInvoiceId} no encontrada.");
            }

            var policy = _tenantPolicyProvider.GetPolicy<ICreditNoteAndRepPolicy>(note.CompanyId);
            var appValidation = policy.ValidateCreditNoteApplication(note, invoice, command.AmountToApply);

            if (!appValidation.IsAllowed)
            {
                return Result<CreditNoteApplicationResultDto>.Failure(appValidation.RejectionReason ?? "Aplicación no permitida por políticas.");
            }

            var priorApplications = await _dbContext.CreditNoteApplications
                .Where(a => a.FreightInvoiceId == invoice.Id)
                .SumAsync(a => (decimal?)a.AppliedAmount, ct) ?? 0m;

            var previousBalance = Math.Max(0m, invoice.TotalAmount - priorApplications);
            var remainingBalance = Math.Max(0m, previousBalance - command.AmountToApply);
            var installmentNum = note.Applications.Count(a => a.FreightInvoiceId == invoice.Id) + 1;

            var token = SecurityHelper.ComputeSha256Hash(
                $"{note.Id}|{invoice.Id}|{command.AmountToApply}|{DateTime.UtcNow:O}");

            var app = new CreditNoteApplication
            {
                CompanyId = note.CompanyId,
                CreditNoteId = note.Id,
                FreightInvoiceId = invoice.Id,
                InvoiceFolio = invoice.Folio,
                InvoiceFiscalUuid = invoice.FiscalUuid,
                PreviousInvoiceBalance = previousBalance,
                AppliedAmount = command.AmountToApply,
                RemainingInvoiceBalance = remainingBalance,
                InstallmentNumber = installmentNum,
                AppliedAtUtc = DateTime.UtcNow,
                AppliedByUser = command.AppliedByUser,
                ApplicationNotes = command.ApplicationNotes,
                SecurityTokenSha256 = token,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = command.AppliedByUser
            };

            note.AvailableBalance = Math.Max(0m, note.AvailableBalance - command.AmountToApply);
            note.Status = note.AvailableBalance == 0m
                ? CreditNoteStatus.FullyApplied
                : CreditNoteStatus.PartiallyApplied;

            _dbContext.CreditNoteApplications.Add(app);
            await _dbContext.SaveChangesAsync(ct);

            _logger.LogInformation("Nota de crédito {NoteFolio} aplicada por ${Amount:N2} a Factura {InvoiceFolio}",
                note.Folio, command.AmountToApply, invoice.Folio);

            return Result<CreditNoteApplicationResultDto>.Success(new CreditNoteApplicationResultDto(
                app.Id,
                note.Id,
                invoice.Id,
                invoice.Folio,
                command.AmountToApply,
                note.AvailableBalance,
                remainingBalance,
                token));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al aplicar nota de crédito {NoteId} a factura {InvoiceId}",
                command.CreditNoteId, command.FreightInvoiceId);
            return Result<CreditNoteApplicationResultDto>.Failure($"Error al aplicar nota de crédito: {ex.Message}");
        }
    }

    public async Task<Result<bool>> CancelCreditNoteApplicationAsync(
        int applicationId,
        string? user,
        CancellationToken ct = default)
    {
        try
        {
            var app = await _dbContext.CreditNoteApplications
                .FirstOrDefaultAsync(x => x.Id == applicationId && !x.IsDeleted, ct);

            if (app == null)
            {
                return Result<bool>.Failure($"Aplicación de nota de crédito {applicationId} no encontrada.");
            }

            var note = await _dbContext.CreditNotes
                .FirstOrDefaultAsync(x => x.Id == app.CreditNoteId, ct);

            app.IsDeleted = true;
            app.DeletedAtUtc = DateTime.UtcNow;
            app.DeletedBy = user ?? "MESA_FACTURACION";
            app.UpdatedAtUtc = DateTime.UtcNow;
            app.UpdatedBy = user ?? "MESA_FACTURACION";

            if (note != null)
            {
                note.AvailableBalance = Math.Min(note.TotalAmount, note.AvailableBalance + app.AppliedAmount);
                note.Status = note.AvailableBalance >= note.TotalAmount
                    ? CreditNoteStatus.Stamped
                    : CreditNoteStatus.PartiallyApplied;
                note.UpdatedAtUtc = DateTime.UtcNow;
                note.UpdatedBy = user ?? "MESA_FACTURACION";
            }

            await _dbContext.SaveChangesAsync(ct);

            _logger.LogInformation("Aplicación de nota de crédito {ApplicationId} cancelada exitosamente", applicationId);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al cancelar aplicación de nota de crédito {ApplicationId}", applicationId);
            return Result<bool>.Failure($"Error al cancelar aplicación de nota de crédito: {ex.Message}");
        }
    }
}
