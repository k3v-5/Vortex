using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.CreditNotesAndRep.Dtos;
using Vortex.Common.Results;
using Vortex.Common.Security;
using Vortex.Domain.Common;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.PacEmulator.Models;

namespace Vortex.Infrastructure.Services;

public partial class CreditNoteAndRepService
{
    public async Task<Result<PagedResult<PaymentReceiptSummaryDto>>> GetPaymentReceiptsAsync(
        int companyId,
        int page,
        int pageSize,
        string? search,
        PaymentReceiptStatus? status,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.PaymentReceiptComplements
                .AsNoTracking()
                .Include(x => x.RelatedDocuments)
                .Where(x => x.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(x => x.Folio.ToLower().Contains(term) ||
                                         x.CustomerName.ToLower().Contains(term) ||
                                         x.CustomerRfc.ToLower().Contains(term) ||
                                         (x.OperationReference != null && x.OperationReference.ToLower().Contains(term)));
            }

            if (status.HasValue)
            {
                query = query.Where(x => x.Status == status.Value);
            }

            var totalCount = await query.CountAsync(ct);
            var items = await query
                .OrderByDescending(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new PaymentReceiptSummaryDto(
                    x.Id,
                    x.CompanyId,
                    x.Folio,
                    x.Serie,
                    x.CustomerId,
                    x.CustomerName,
                    x.CustomerRfc,
                    x.PaymentDateUtc,
                    x.PaymentFormSat,
                    x.Currency,
                    x.TotalAmountPaid,
                    x.OperationReference,
                    x.ReceiverBankName,
                    x.ReceiverAccountOrClabe,
                    x.Status,
                    x.FiscalUuid,
                    x.TimbradoAtUtc,
                    x.PacProvider,
                    x.SecurityHashSha256,
                    x.RelatedDocuments.Count,
                    x.CreatedAtUtc))
                .ToListAsync(ct);

            return Result<PagedResult<PaymentReceiptSummaryDto>>.Success(
                new PagedResult<PaymentReceiptSummaryDto>(items, totalCount, page, pageSize));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar complementos de pago para la empresa {CompanyId}", companyId);
            return Result<PagedResult<PaymentReceiptSummaryDto>>.Failure($"Error al consultar complementos de pago: {ex.Message}");
        }
    }

    public async Task<Result<PaymentReceiptDetailDto>> GetPaymentReceiptByIdAsync(
        int id,
        CancellationToken ct = default)
    {
        try
        {
            var receipt = await _dbContext.PaymentReceiptComplements
                .AsNoTracking()
                .Include(x => x.RelatedDocuments)
                .FirstOrDefaultAsync(x => x.Id == id, ct);

            if (receipt == null)
            {
                return Result<PaymentReceiptDetailDto>.Failure($"Complemento de pago {id} no encontrado.");
            }

            var summary = new PaymentReceiptSummaryDto(
                receipt.Id,
                receipt.CompanyId,
                receipt.Folio,
                receipt.Serie,
                receipt.CustomerId,
                receipt.CustomerName,
                receipt.CustomerRfc,
                receipt.PaymentDateUtc,
                receipt.PaymentFormSat,
                receipt.Currency,
                receipt.TotalAmountPaid,
                receipt.OperationReference,
                receipt.ReceiverBankName,
                receipt.ReceiverAccountOrClabe,
                receipt.Status,
                receipt.FiscalUuid,
                receipt.TimbradoAtUtc,
                receipt.PacProvider,
                receipt.SecurityHashSha256,
                receipt.RelatedDocuments.Count,
                receipt.CreatedAtUtc);

            var docs = receipt.RelatedDocuments.Select(d => new PaymentReceiptDocRelatedDto(
                d.Id,
                d.PaymentReceiptComplementId,
                d.FreightInvoiceId,
                d.InvoiceFiscalUuid,
                d.InvoiceSerie,
                d.InvoiceFolio,
                d.InstallmentNumber,
                d.PreviousBalanceAmount,
                d.PaidAmount,
                d.RemainingBalanceAmount,
                d.BaseAmountIva,
                d.TaxAmountIva,
                d.RetentionTaxAmount)).ToList();

            return Result<PaymentReceiptDetailDto>.Success(new PaymentReceiptDetailDto(summary, docs));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener detalle del complemento de pago {Id}", id);
            return Result<PaymentReceiptDetailDto>.Failure($"Error al consultar complemento de pago: {ex.Message}");
        }
    }

    public async Task<Result<PaymentReceiptSummaryDto>> CreatePaymentReceiptAsync(
        CreatePaymentReceiptCommand command,
        CancellationToken ct = default)
    {
        try
        {
            var policy = _tenantPolicyProvider.GetPolicy<ICreditNoteAndRepPolicy>(command.CompanyId);

            var count = await _dbContext.PaymentReceiptComplements.CountAsync(x => x.CompanyId == command.CompanyId, ct);
            var folio = $"REP-{DateTime.UtcNow:yyyyMM}-{(count + 1):D5}";

            var securityHash = SecurityHelper.ComputeSha256Hash(
                $"{command.CompanyId}|{folio}|{command.CustomerRfc}|{command.TotalAmountPaid}|{DateTime.UtcNow:O}");

            var receipt = new PaymentReceiptComplement
            {
                CompanyId = command.CompanyId,
                Folio = folio,
                Serie = "REP",
                CustomerId = command.CustomerId,
                CustomerName = command.CustomerName,
                CustomerRfc = command.CustomerRfc,
                CustomerTaxRegime = command.CustomerTaxRegime,
                CustomerZipCode = command.CustomerZipCode,
                PaymentDateUtc = command.PaymentDateUtc,
                PaymentFormSat = command.PaymentFormSat,
                Currency = command.Currency,
                ExchangeRate = command.ExchangeRate,
                TotalAmountPaid = command.TotalAmountPaid,
                OperationReference = command.OperationReference,
                SenderBankName = command.SenderBankName,
                SenderAccountOrClabe = command.SenderAccountOrClabe,
                ReceiverBankName = command.ReceiverBankName,
                ReceiverAccountOrClabe = command.ReceiverAccountOrClabe,
                Status = PaymentReceiptStatus.Draft,
                SecurityHashSha256 = securityHash,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "TESORERIA_COBRANZA"
            };

            foreach (var docCmd in command.RelatedDocuments)
            {
                var baseIva = Math.Round(docCmd.PaidAmount / 1.12m, 2, MidpointRounding.AwayFromZero);
                var taxIva = Math.Round(baseIva * 0.16m, 2, MidpointRounding.AwayFromZero);
                var retIva = Math.Round(baseIva * 0.04m, 2, MidpointRounding.AwayFromZero);
                var remaining = Math.Max(0m, docCmd.PreviousBalanceAmount - docCmd.PaidAmount);

                receipt.RelatedDocuments.Add(new PaymentReceiptDocRelated
                {
                    FreightInvoiceId = docCmd.FreightInvoiceId,
                    InvoiceFiscalUuid = docCmd.InvoiceFiscalUuid,
                    InvoiceSerie = docCmd.InvoiceSerie,
                    InvoiceFolio = docCmd.InvoiceFolio,
                    InstallmentNumber = docCmd.InstallmentNumber,
                    PreviousBalanceAmount = docCmd.PreviousBalanceAmount,
                    PaidAmount = docCmd.PaidAmount,
                    RemainingBalanceAmount = remaining,
                    BaseAmountIva = baseIva,
                    TaxAmountIva = taxIva,
                    RetentionTaxAmount = retIva,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "TESORERIA_COBRANZA"
                });

                receipt.TotalTaxBaseIva16 += baseIva;
                receipt.TotalTaxAmountIva16 += taxIva;
                receipt.TotalTaxRetentionIva += retIva;
            }

            _dbContext.PaymentReceiptComplements.Add(receipt);
            await _dbContext.SaveChangesAsync(ct);

            _logger.LogInformation("Complemento de pago {Folio} registrado con éxito para la empresa {CompanyId}",
                folio, command.CompanyId);

            return Result<PaymentReceiptSummaryDto>.Success(new PaymentReceiptSummaryDto(
                receipt.Id,
                receipt.CompanyId,
                receipt.Folio,
                receipt.Serie,
                receipt.CustomerId,
                receipt.CustomerName,
                receipt.CustomerRfc,
                receipt.PaymentDateUtc,
                receipt.PaymentFormSat,
                receipt.Currency,
                receipt.TotalAmountPaid,
                receipt.OperationReference,
                receipt.ReceiverBankName,
                receipt.ReceiverAccountOrClabe,
                receipt.Status,
                receipt.FiscalUuid,
                receipt.TimbradoAtUtc,
                receipt.PacProvider,
                receipt.SecurityHashSha256,
                receipt.RelatedDocuments.Count,
                receipt.CreatedAtUtc));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar complemento de pago para la empresa {CompanyId}", command.CompanyId);
            return Result<PaymentReceiptSummaryDto>.Failure($"Error al registrar complemento de pago: {ex.Message}");
        }
    }

    public async Task<Result<StampPaymentReceiptResultDto>> StampPaymentReceiptAsync(
        StampPaymentReceiptCommand command,
        CancellationToken ct = default)
    {
        try
        {
            var receipt = await _dbContext.PaymentReceiptComplements
                .Include(x => x.RelatedDocuments)
                .FirstOrDefaultAsync(x => x.Id == command.PaymentReceiptId, ct);

            if (receipt == null)
            {
                return Result<StampPaymentReceiptResultDto>.Failure($"Complemento de pago {command.PaymentReceiptId} no encontrado.");
            }

            if (receipt.Status == PaymentReceiptStatus.Stamped)
            {
                return Result<StampPaymentReceiptResultDto>.Failure("El complemento de pago ya se encuentra timbrado ante el SAT.");
            }

            var policy = _tenantPolicyProvider.GetPolicy<ICreditNoteAndRepPolicy>(receipt.CompanyId);
            var validation = policy.ValidatePaymentReceiptForStamping(receipt);

            if (!validation.IsValid)
            {
                return Result<StampPaymentReceiptResultDto>.Failure(
                    $"Validación fiscal fallida: {string.Join(" | ", validation.ValidationErrors)}");
            }

            var pacRouting = policy.DeterminePacRouting(BillingPacProvider.Edicom, command.ForceFailoverPac, 0);

            var company = await _dbContext.Companies.AsNoTracking()
                .Include(c => c.TaxProfile)
                .FirstOrDefaultAsync(c => c.Id == receipt.CompanyId, ct);
            var emisorRfc = company?.Rfc?.Trim();
            var emisorNombre = company?.BusinessName?.Trim();
            var emisorRegimen = company?.TaxProfile?.TaxRegime?.Trim();
            var emisorCp = company?.TaxProfile?.PostalCode?.Trim();
            if (string.IsNullOrWhiteSpace(emisorRfc) || string.IsNullOrWhiteSpace(emisorNombre) ||
                string.IsNullOrWhiteSpace(emisorRegimen) || string.IsNullOrWhiteSpace(emisorCp))
            {
                return Result<StampPaymentReceiptResultDto>.Failure(
                    "La empresa emisora requiere RFC, razón social, régimen fiscal y código postal para timbrar REP 2.0.",
                    "COMPANY_TAX_DATA_REQUIRED");
            }

            var drList = receipt.RelatedDocuments.Select(d => new PacDoctoRelacionado(
                IdDocumento: d.InvoiceFiscalUuid,
                Serie: string.IsNullOrWhiteSpace(d.InvoiceSerie) ? null : d.InvoiceSerie,
                Folio: d.InvoiceFolio,
                MonedaDR: string.IsNullOrWhiteSpace(d.InvoiceCurrency) ? "MXN" : d.InvoiceCurrency,
                EquivalenciaDR: d.InvoiceExchangeRateEquivalence <= 0m ? 1m : d.InvoiceExchangeRateEquivalence,
                NumParcialidad: Math.Max(1, d.InstallmentNumber),
                ImpSaldoAnt: d.PreviousBalanceAmount,
                ImpPagado: d.PaidAmount,
                ImpSaldoInsoluto: d.RemainingBalanceAmount,
                ObjetoImpDR: string.IsNullOrWhiteSpace(d.TaxObjectCode) ? "02" : d.TaxObjectCode)).ToList();

            var pacReq = new PacTimbradoRequest(
                Folio: receipt.Folio,
                Serie: receipt.Serie,
                FechaEmisionUtc: DateTime.UtcNow,
                RfcEmisor: emisorRfc,
                NombreEmisor: emisorNombre,
                RegimenFiscalEmisor: emisorRegimen,
                LugarExpedicion: emisorCp,
                RfcReceptor: receipt.CustomerRfc,
                NombreReceptor: receipt.CustomerName,
                DomicilioFiscalReceptor: receipt.CustomerZipCode,
                RegimenFiscalReceptor: receipt.CustomerTaxRegime,
                UsoCFDI: "CP01",
                FormaPago: null,
                MetodoPago: null,
                Moneda: "XXX",
                TipoDeComprobante: "P",
                SubTotal: 0m,
                Total: 0m,
                TotalImpuestosTrasladados: 0m,
                TotalImpuestosRetenidos: 0m,
                Conceptos: [new PacConcepto("84111506", null, 1m, "ACT", "Actividad", "Pago", 0m, 0m, "01")],
                Pagos: new PacPagosData(
                    "2.0",
                    new PacPagosTotales(receipt.TotalAmountPaid),
                    [new PacPagoItem(
                        receipt.PaymentDateUtc,
                        receipt.PaymentFormSat,
                        string.IsNullOrWhiteSpace(receipt.Currency) ? "MXN" : receipt.Currency,
                        receipt.ExchangeRate <= 0m ? 1m : receipt.ExchangeRate,
                        receipt.TotalAmountPaid,
                        drList,
                        receipt.OperationReference)]));

            var stampResult = await _pacService.TimbrarCfdiAsync(pacReq, ct);
            if (stampResult.IsFailure)
                return Result<StampPaymentReceiptResultDto>.Failure($"Fallo en timbrado REP 2.0 ante PAC: {stampResult.Error}", stampResult.ErrorCode);

            var fiscalUuid = stampResult.Value.Uuid;
            var now = stampResult.Value.FechaTimbradoUtc;
            var satSeal = stampResult.Value.SelloSAT;
            var cfdiSeal = stampResult.Value.SelloCFD;

            receipt.FiscalUuid = fiscalUuid;
            receipt.TimbradoAtUtc = now;
            receipt.PacProvider = pacRouting.SelectedPac;
            receipt.SatSeal = satSeal;
            receipt.CfdiSeal = cfdiSeal;
            receipt.Status = PaymentReceiptStatus.Stamped;
            receipt.UpdatedAtUtc = now;
            receipt.UpdatedBy = command.RequestedByUser ?? "TESORERIA_COBRANZA";

            await _dbContext.SaveChangesAsync(ct);

            _logger.LogInformation("Complemento de pago {Folio} timbrado con éxito UUID {Uuid} vía {Pac}",
                receipt.Folio, fiscalUuid, pacRouting.SelectedPac);

            return Result<StampPaymentReceiptResultDto>.Success(new StampPaymentReceiptResultDto(
                receipt.Id,
                fiscalUuid,
                satSeal,
                cfdiSeal,
                now,
                pacRouting.SelectedPac,
                pacRouting.IsFailover,
                receipt.SecurityHashSha256));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al timbrar complemento de pago {Id}", command.PaymentReceiptId);
            return Result<StampPaymentReceiptResultDto>.Failure($"Error al timbrar complemento de pago: {ex.Message}");
        }
    }
}
