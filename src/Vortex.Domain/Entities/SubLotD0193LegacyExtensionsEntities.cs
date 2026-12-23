using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class WarrantyProviderLegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ProcurementWarrantyProviderId { get; set; }
    public ProcurementWarrantyProvider? ProcurementWarrantyProvider { get; set; }

    public string ContactName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CorporateJobPositionLegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CorporateJobPositionId { get; set; }
    public CorporateJobPosition? CorporateJobPosition { get; set; }

    public int MinimumRequiredCount { get; set; }
    public int DisplayOrder { get; set; }
    public string LegacyRiskLevelCode { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ExpenseSettlementReceiptLegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ExpenseSettlementReceiptId { get; set; }
    public ExpenseSettlementReceipt? ExpenseSettlementReceipt { get; set; }

    public DateTime PaymentStartDateUtc { get; set; }
    public DateTime? PaymentEndDateUtc { get; set; }
    public int PaidDaysCount { get; set; }
    public bool IsModifiable { get; set; } = true;
    public bool HasAppliedDeposit { get; set; }
    public bool IsMarkedForPaymentSignature { get; set; }
    public string? MarkedForPaymentBy { get; set; }
    public DateTime? MarkedForPaymentAtUtc { get; set; }
    public DateTime? LastLiquidationDateUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WorkshopPartRecoveryRequisition : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string WorkOrderFolio { get; set; } = string.Empty;
    public int MaintenanceOrderId { get; set; }
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public int ArticleId { get; set; }
    public string ArticleName { get; set; } = string.Empty;
    public string DestinationArea { get; set; } = string.Empty;
    public DateTime RequestDateUtc { get; set; } = DateTime.UtcNow;
    public string RequestedBy { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
    public decimal SuppliedQuantity { get; set; }
    public string UnitOfMeasure { get; set; } = "PZA";
    public string Status { get; set; } = "PENDIENTE";
    public string? AuthorizationUser { get; set; }
    public DateTime? AuthorizationDateUtc { get; set; }

    public ICollection<WorkshopPartRecoveryEntry> RecoveryEntries { get; set; } = new List<WorkshopPartRecoveryEntry>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WorkshopPartRecoveryEntry : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int RecoveryRequisitionId { get; set; }
    public WorkshopPartRecoveryRequisition? RecoveryRequisition { get; set; }

    public int MaintenanceOrderId { get; set; }
    public int WarehouseId { get; set; }
    public int ArticleId { get; set; }
    public string DeliveredBy { get; set; } = string.Empty;
    public string ReceivedBy { get; set; } = string.Empty;
    public decimal RecoveredQuantity { get; set; }
    public string Status { get; set; } = "RECUPERADO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
