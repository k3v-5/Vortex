using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public record VendorComplianceResult(
    bool IsCompliant,
    string ComplianceLevel, 
    IReadOnlyList<string> MissingOrExpiredDocuments,
    bool CanSubmitInvoices,
    bool CanBookAppointments
);

public record DockAppointmentValidationResult(
    bool IsAllowed,
    string Status, 
    decimal MinutesDifference,
    string Message,
    bool RequiresYardEscort
);

public record PreInvoiceMatchResult(
    bool IsApproved,
    string Status, 
    decimal DifferenceAmount,
    decimal DifferencePercentage,
    string Message
);

public interface IVendorPortalPolicy
{
    VendorComplianceResult EvaluateCompliance(IEnumerable<VendorComplianceDocument> documents, DateTime referenceDateUtc);
    DockAppointmentValidationResult EvaluateDockPunctuality(DateTime scheduledStartUtc, DateTime actualArrivalUtc);
    PreInvoiceMatchResult EvaluatePreInvoiceMatch(decimal xmlTotal, decimal expectedPoTotal, bool hasValid32D, bool hasCtpat, bool hasSignedPod);
}
