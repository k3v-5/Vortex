using System;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public record FreightBillingTaxCalculation(
    decimal Subtotal,
    decimal VatRate,
    decimal VatAmount,
    decimal RetentionVatRate,
    decimal RetentionVatAmount,
    decimal TotalAmount
);

public record PacRoutingResult(
    BillingPacProvider SelectedPac,
    string EndpointUrl,
    bool IsFailover,
    string RoutingReason
);

public record CancellationValidationResult(
    bool IsAllowed,
    string? ErrorMessage,
    bool RequiresDualAuthorization
);

public record AddendaGenerationResult(
    bool Success,
    string XmlPayload,
    string? ErrorMessage
);

public interface IFreightBillingPolicy
{
    int CompanyId { get; }
    string PolicyName { get; }

    FreightBillingTaxCalculation CalculateTaxes(decimal subtotal, bool isBorderZone, bool applyRetention);

    Result<bool> ValidateForStamping(FreightInvoice invoice, CustomerAddendaDefinition? addendaDef);

    PacRoutingResult DeterminePacRoute(FreightBillingConfiguration config, int failureCount, int lastResponseTimeMs);

    CancellationValidationResult ValidateCancellation(
        FreightInvoice invoice,
        FreightInvoiceCancellationReason reason,
        string? substituteUuid,
        bool hasCounterReceipt,
        bool isTripSettled);

    AddendaGenerationResult GenerateCommercialAddenda(
        CustomerAddendaDefinition def,
        FreightInvoice invoice,
        string purchaseOrder,
        string deliveryNote,
        string? cedisCode);

    bool RequiresAddendaStrictValidation => false;
    bool EnforceNoCancelWithReceiptRule => false;
    double DefaultAveragePacResponseMs => 1150.0;
}
