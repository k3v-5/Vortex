namespace Vortex.Application.Features.BeneficiaryMaster.Dtos;

public record BeneficiaryMailPreferencesLegacyDto(
    int Id,
    int CompanyId,
    string LegalName,
    string TaxId,
    bool IsCustomer,
    bool IsVendor,
    bool SendInvoiceEmails,
    bool SendPaymentEmails,
    string InvoiceEmails,
    string PaymentEmails
);

public record SaveBeneficiaryMailPreferencesLegacyRequest(
    int CompanyId,
    int BeneficiaryId,
    bool SendInvoiceEmails,
    bool SendPaymentEmails,
    string InvoiceEmails,
    string PaymentEmails,
    string User
);

public record SaveBeneficiaryMailPreferencesLegacyResultDto(
    BeneficiaryMailPreferencesLegacyDto Preferences,
    string Message
);
