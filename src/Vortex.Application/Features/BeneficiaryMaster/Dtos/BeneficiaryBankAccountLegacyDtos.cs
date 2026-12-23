using System.Collections.Generic;

namespace Vortex.Application.Features.BeneficiaryMaster.Dtos;

public record LegacyBankCatalogOptionDto(
    int Id,
    string BankCode,
    string Name
);

public record LegacyCurrencyCatalogOptionDto(
    int Id,
    string Code,
    string Name
);

public record LegacyBankAccountCatalogsDto(
    IReadOnlyList<LegacyBankCatalogOptionDto> Banks,
    IReadOnlyList<LegacyCurrencyCatalogOptionDto> Currencies
);

public record SaveBeneficiaryBankAccountLegacyRequest(
    int Id,
    int CompanyId,
    int BeneficiaryId,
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
    string? Reference,
    string? Concept,
    string? User
);

public record BeneficiaryBankAccountLegacyDto(
    int Id,
    int CompanyId,
    int BeneficiaryId,
    string BeneficiaryName,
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
    string? Reference,
    string? Concept,
    string Status,
    string Message
);

public record SaveBeneficiaryBranchBankAccountLegacyRequest(
    int Id,
    int CompanyId,
    int BeneficiaryBranchId,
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

public record BeneficiaryBranchBankAccountLegacyDto(
    int Id,
    int CompanyId,
    int BeneficiaryId,
    int BeneficiaryBranchId,
    string BeneficiaryBranchName,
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
