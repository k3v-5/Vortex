using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class BankAccountTreasuryProfile : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int BankAccountId { get; set; }
    public BankAccount? BankAccount { get; set; }

    public int? BankCatalogId { get; set; }
    public string BankContactName { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string NextelContact { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public string MobileAlias { get; set; } = string.Empty;
    public bool ShowOnMobile { get; set; }
    public DateTime? InitialBalanceDateUtc { get; set; }
    public int? CheckFormatId { get; set; }
    public int? PolicyGenerationMode { get; set; }
    public bool SkipClientDepositPolicy { get; set; }

    public bool ShowAdvancesAndExpenses { get; set; }
    public bool ShowSettlements { get; set; }
    public bool ShowLashing { get; set; }
    public bool ShowTrainingSchool { get; set; }
    public bool ShowPerDiem { get; set; }
    public bool ShowPettyCash { get; set; }
    public bool ShowSuppliers { get; set; }
    public bool ShowDirectPayments { get; set; }
    public bool ShowFiscalPayroll { get; set; }
    public bool ShowNonFiscalPayroll { get; set; }
    public bool ShowSeverancePayroll { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BankAccountTreasuryLayoutLink : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int BankAccountId { get; set; }
    public BankAccount? BankAccount { get; set; }

    public string LayoutType { get; set; } = string.Empty;
    public int LayoutId { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
