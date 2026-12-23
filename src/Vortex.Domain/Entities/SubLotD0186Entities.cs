using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class YardOriginDestinationLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsOrigin { get; set; }
    public bool IsDestination { get; set; }
    public string PostalCode { get; set; } = string.Empty;
    public int CountryId { get; set; }
    public string CountryName { get; set; } = string.Empty;
    public int StateId { get; set; }
    public string StateName { get; set; } = string.Empty;
    public int MunicipalityId { get; set; }
    public string MunicipalityName { get; set; } = string.Empty;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public string Comments { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AgreementUnitCategoryPayLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SalesAgreementId { get; set; }
    public string AgreementName { get; set; } = string.Empty;
    public int UnitCategoryId { get; set; }
    public string UnitCategoryName { get; set; } = string.Empty;
    public decimal OperatorPay { get; set; }
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1m;
    public decimal Reembark1OperatorPay { get; set; }
    public decimal Reembark2OperatorPay { get; set; }
    public bool HasExpeditedReturn { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SavingsLoanManualPaymentLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int LoanId { get; set; }
    public decimal PrincipalAmount { get; set; }
    public decimal InterestAmount { get; set; }
    public decimal TotalPaymentAmount { get; set; }
    public DateTime PaymentDateUtc { get; set; } = DateTime.UtcNow;
    public string PaymentModule { get; set; } = "MANUAL";
    public DateTime? DepositDateUtc { get; set; }
    public string DepositAccount { get; set; } = string.Empty;
    public int? SettlementId { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string Status { get; set; } = "APLICADO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SupplierPaymentLayoutRefLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int BankAccountId { get; set; }
    public string OwnAccountCurrency { get; set; } = "MXN";
    public int SupplierId { get; set; }
    public string SupplierBankAccount { get; set; } = string.Empty;
    public string PayableCurrency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1m;
    public DateTime DepositDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime BankMovementDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? AdvanceOrInvoiceDateUtc { get; set; }
    public string PaymentReference { get; set; } = string.Empty;
    public string PolicyNumber { get; set; } = string.Empty;
    public decimal DepositAmount { get; set; }
    public decimal AdvanceAmount { get; set; }
    public decimal AllowedMargin { get; set; }
    public bool IsAdvanceApplied { get; set; }
    public bool IsAccountingPeriodClosed { get; set; }
    public string Status { get; set; } = "REFERENCIADO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
