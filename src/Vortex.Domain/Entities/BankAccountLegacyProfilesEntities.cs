using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class BeneficiaryDisbursementAccountLegacyProfile : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int BeneficiaryDisbursementAccountId { get; set; }
    public BeneficiaryDisbursementAccount? DisbursementAccount { get; set; }
    public int BeneficiaryId { get; set; }
    public int? BeneficiaryBranchId { get; set; }
    public int? BankId { get; set; }
    public string HolderName { get; set; } = string.Empty;
    public string? AddressLine { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? ExpeditionPlace { get; set; }
    public string? BranchName { get; set; }
    public string? ContactName { get; set; }
    public string? Alias { get; set; }
    public string? Reference { get; set; }
    public string? Concept { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SubcontractorBankAccountLegacyProfile : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SubcontractorBankAccountId { get; set; }
    public SubcontractorBankAccount? SubcontractorBankAccount { get; set; }
    public int SubcontractorCarrierId { get; set; }
    public int? BankId { get; set; }
    public string HolderName { get; set; } = string.Empty;
    public string? AddressLine { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? ExpeditionPlace { get; set; }
    public string? BranchName { get; set; }
    public string? ContactName { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class LegacyCurrencyCatalogItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string CurrencyCode { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public int SortOrder { get; set; } = 1;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
