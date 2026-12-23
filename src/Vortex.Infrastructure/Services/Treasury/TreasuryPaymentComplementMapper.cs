using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services.Treasury;

internal static class TreasuryPaymentComplementMapper
{
    public static PaymentComplementSummaryDto MapToSummary(PaymentComplement p) =>
        new(
            Id: p.Id,
            CompanyId: p.CompanyId,
            Folio: p.Folio,
            Series: p.Series,
            PaymentDateUtc: p.PaymentDateUtc,
            PaymentForm: p.PaymentForm,
            Currency: p.Currency,
            TotalAmountPaid: p.TotalAmountPaid,
            Status: p.Status,
            ClientRfc: p.ClientRfc,
            ClientBusinessName: p.ClientBusinessName,
            SatUuid: p.Stamp?.SatUuid,
            StampedAtUtc: p.Stamp?.StampedAtUtc,
            RelatedDocumentsCount: p.RelatedDocuments.Count,
            CreatedAtUtc: p.CreatedAtUtc);

    public static PaymentComplementDetailDto MapToDetail(PaymentComplement p) =>
        new(
            Id: p.Id,
            CompanyId: p.CompanyId,
            Folio: p.Folio,
            Series: p.Series,
            BankMovementId: p.BankMovementId,
            PaymentDateUtc: p.PaymentDateUtc,
            PaymentForm: p.PaymentForm,
            Currency: p.Currency,
            TotalAmountPaid: p.TotalAmountPaid,
            Status: p.Status,
            ClientId: p.ClientId,
            ClientRfc: p.ClientRfc,
            ClientBusinessName: p.ClientBusinessName,
            ClientTaxRegime: p.ClientTaxRegime,
            ClientPostalCode: p.ClientPostalCode,
            Stamp: p.Stamp == null ? null : new PaymentComplementStampDto(
                SatUuid: p.Stamp.SatUuid,
                StampedAtUtc: p.Stamp.StampedAtUtc,
                SatCertificateNumber: p.Stamp.SatCertificateNumber,
                CfdiStamp: p.Stamp.CfdiStamp,
                SatStamp: p.Stamp.SatStamp,
                OriginalString: p.Stamp.OriginalString,
                QrCode: p.Stamp.QrCode,
                PacProvider: p.Stamp.PacProvider),
            RelatedDocuments: p.RelatedDocuments.Select(d => new PaymentComplementItemDto(
                Id: d.Id,
                RelatedInvoiceId: d.RelatedInvoiceId,
                RelatedInvoiceUuid: d.RelatedInvoiceUuid,
                RelatedInvoiceFolio: d.RelatedInvoiceFolio,
                InstallmentNumber: d.InstallmentNumber,
                PreviousBalanceAmount: d.PreviousBalanceAmount,
                PaidAmount: d.PaidAmount,
                OutstandingBalanceAmount: d.OutstandingBalanceAmount)).ToList(),
            CreatedAtUtc: p.CreatedAtUtc,
            CreatedBy: p.CreatedBy);
}
