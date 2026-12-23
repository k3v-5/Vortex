using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class ClientStampingRequirementRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CustomerId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string BeneficiarySubType { get; set; } = string.Empty;
    public string AddendaCode { get; set; } = "GENERAL";
    public string Status { get; set; } = "VIGENTE";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CxpInvoiceReferenceRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public bool IsPayableCxp { get; set; }
    public string ReferenceCode { get; set; } = string.Empty;
    public string Folio { get; set; } = string.Empty;
    public string DocumentKind { get; set; } = string.Empty;
    public string PaymentMethodCode { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "TIMBRADO_VALIDO";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class UserAccessPortalRequest : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string UserNameOrEmail { get; set; } = string.Empty;
    public string Folio { get; set; } = string.Empty;
    public string RequestKind { get; set; } = string.Empty;
    public string Status { get; set; } = "SOLICITADO";
    public string Notes { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DocumentScaleIsoRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ReferenceFolio { get; set; } = string.Empty;
    public string RecordKind { get; set; } = string.Empty;
    public decimal WeightKg { get; set; }
    public DateTime? ConfirmationDateUtc { get; set; }
    public string Status { get; set; } = "REGISTRADO";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WorkOrderInvoiceLink : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int WorkOrderId { get; set; }
    public string WorkOrderFolio { get; set; } = string.Empty;
    public int InvoiceOrCxpId { get; set; }
    public string LinkAction { get; set; } = "LINK";
    public string Status { get; set; } = "PROCESADO";
    public string Notes { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PurchaseOrderDispatchLog : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PurchaseOrderId { get; set; }
    public string PurchaseOrderFolio { get; set; } = string.Empty;
    public string DispatchCode { get; set; } = "QR_PRINT";
    public string RecipientEmail { get; set; } = string.Empty;
    public string Status { get; set; } = "ENVIADO";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WorkerStampingControlRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string ActionKind { get; set; } = string.Empty;
    public decimal NewIntegratedDailySalary { get; set; }
    public string Status { get; set; } = "ACTUALIZADO";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
