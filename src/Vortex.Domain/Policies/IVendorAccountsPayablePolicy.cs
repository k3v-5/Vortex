using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public record VendorInvoiceValidationResult(
    bool IsAcceptable,
    List<string> ValidationErrors);

public record PaymentAuthorizationValidationResult(
    bool IsAllowed,
    bool RequiresDualApproval,
    string? ApprovalReason,
    List<string> ValidationErrors);

public record NeteoValidationResult(
    bool IsAllowed,
    string? RejectionReason,
    decimal MaxPermittedNeteoAmount);

public interface IVendorAccountsPayablePolicy
{
    int CompanyId { get; }
    decimal DualApprovalThreshold { get; }

    VendorInvoiceValidationResult ValidateVendorInvoiceForAcceptance(VendorFiscalInvoice invoice);

    PaymentAuthorizationValidationResult ValidatePaymentAuthorization(
        VendorFiscalInvoice invoice,
        decimal amountToAuthorize);

    NeteoValidationResult ValidateNeteoApplication(
        FreightInvoice customerInvoice,
        VendorFiscalInvoice vendorInvoice,
        decimal amountToNeteo,
        string agreementReference);
}
