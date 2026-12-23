using System.Collections.Generic;

namespace Vortex.Application.Features.ElectronicAccounting.Dtos;

public record AccountingAccountCatalogOptionDto(
    int Id,
    string CatalogGroup,
    string Code,
    string Name,
    string? ParentTypeCode
);

public record AccountingAccountLegacyCatalogsDto(
    IReadOnlyList<AccountingAccountCatalogOptionDto> Types,
    IReadOnlyList<AccountingAccountCatalogOptionDto> Subtypes,
    IReadOnlyList<AccountingAccountCatalogOptionDto> Levels,
    IReadOnlyList<AccountingAccountCatalogOptionDto> Natures,
    IReadOnlyList<AccountingAccountCatalogOptionDto> CostCategories
);

public record AccountingAccountLegacyDto(
    int Id,
    int CompanyId,
    int? ParentAccountId,
    string? ParentAccountNumber,
    string? ParentAccountName,
    string AccountNumber,
    string AccountName,
    string AccountType,
    string AccountSubtype,
    int Level,
    string Nature,
    string? CostCenterCategory,
    bool IsAffectable,
    string? ShowCancellation,
    int? SatGroupingCodeId,
    string SatGroupingCode,
    string? SatGroupingName,
    string Currency,
    bool IncludeInAccountingTrialBalance,
    bool IncludeInFiscalTrialBalance,
    bool IsInlineEditable,
    string Status,
    string Message
);

public record SaveAccountingAccountLegacyRequest(
    int Id,
    int CompanyId,
    int? ParentAccountId,
    string AccountNumber,
    string AccountName,
    string AccountType,
    string AccountSubtype,
    int Level,
    string Nature,
    string? CostCenterCategory,
    bool IsAffectable,
    string? ShowCancellation,
    int? SatGroupingCodeId,
    string? SatGroupingCode,
    string? Currency,
    bool IncludeInAccountingTrialBalance,
    bool IncludeInFiscalTrialBalance,
    string? User
);

public record AccountingAccountMassUpdateRowRequest(
    int Id,
    string AccountNumber,
    string AccountName,
    string AccountType,
    string AccountSubtype,
    int Level,
    string Nature,
    bool IsAffectable
);

public record AccountingAccountMassUpdateRequest(
    int CompanyId,
    IReadOnlyList<AccountingAccountMassUpdateRowRequest> Rows,
    string? User
);

public record AccountingAccountMassUpdateResultDto(
    int UpdatedCount,
    string Message
);
