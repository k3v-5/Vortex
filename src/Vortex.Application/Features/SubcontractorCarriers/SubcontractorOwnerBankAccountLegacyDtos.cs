namespace Vortex.Application.Features.SubcontractorCarriers;

public record SaveOwnerBankAccountLegacyRequest(
    int Id,
    int CompanyId,
    int OwnerCarrierId,
    string? AccountNumber,
    string? ClabeNumber,
    string Currency,
    int? BankId,
    string? HolderName,
    string? AddressLine,
    string? Email,
    string? Phone,
    string? ExpeditionPlace,
    string? BranchName,
    string? ContactName,
    string? Alias,
    string? User
);

public record OwnerBankAccountLegacyDto(
    int Id,
    int CompanyId,
    int OwnerCarrierId,
    string OwnerName,
    string AccountNumber,
    string ClabeNumber,
    string Currency,
    int? BankId,
    string BankName,
    string HolderName,
    string? AddressLine,
    string? Email,
    string? Phone,
    string? ExpeditionPlace,
    string? BranchName,
    string? ContactName,
    string? Alias,
    string Status,
    string Message
);
