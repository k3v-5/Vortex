using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class AccountingCxpApplicationRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int? PolicyId { get; set; }
    public string PolicyFolio { get; set; } = string.Empty;
    public int VendorInvoiceId { get; set; }
    public string InvoiceFolio { get; set; } = string.Empty;
    public int ApplicationGroupId { get; set; }
    public int? BeneficiaryId { get; set; }
    public string BeneficiaryName { get; set; } = string.Empty;
    public decimal AppliedAmount { get; set; }
    public string ApplicationType { get; set; } = string.Empty;
    public string Reference { get; set; } = string.Empty;
    public string Concept { get; set; } = string.Empty;
    public DateTime ApplicationDateUtc { get; set; } = DateTime.UtcNow;
    public decimal ExchangeRate { get; set; } = 1.0000m;
    public string CurrencyCode { get; set; } = "PESOS";
    public int? CreditNoteId { get; set; }
    public int? CreditNoteXmlId { get; set; }
    public int? CreditNotePdfId { get; set; }
    public string Status { get; set; } = "PENDIENTE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CxpOrderApplicationRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int VendorInvoiceId { get; set; }
    public int ServiceOrderId { get; set; }
    public decimal AppliedAmount { get; set; }
    public string SourceScreen { get; set; } = "AplicaCxpPedido";
    public DateTime AppliedAtUtc { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "ACTIVO";
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ToolAccessoryTypeCatalog : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ToolAccessorySubTypeCatalog : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int? TypeId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ToolAccessoryAssignmentHeader : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int TypeId { get; set; }
    public int SubTypeId { get; set; }
    public string DestinationText { get; set; } = string.Empty;
    public string Observations { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public ICollection<ToolAccessoryAssignmentDetail> Details { get; set; } = new List<ToolAccessoryAssignmentDetail>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ToolAccessoryAssignmentDetail : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int HeaderId { get; set; }
    public int WorkerId { get; set; }
    public string WorkerName { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public DateTime? ResponsibleChangedAtUtc { get; set; }
    public string Observations { get; set; } = string.Empty;
    public string DeletionComment { get; set; } = string.Empty;
    public string Status { get; set; } = "PENDIENTE";

    public ToolAccessoryAssignmentHeader? Header { get; set; }
    public ICollection<ToolAccessoryAssignmentProductItem> ProductItems { get; set; } = new List<ToolAccessoryAssignmentProductItem>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ToolAccessoryAssignmentProductItem : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int DetailId { get; set; }
    public int ProductId { get; set; }
    public int WarehouseId { get; set; }
    public int? WarehouseOutboundId { get; set; }
    public decimal AvailableStockSnapshot { get; set; }
    public decimal RequestedQuantity { get; set; }
    public decimal ReservedQuantity { get; set; }
    public decimal AssignedQuantity { get; set; }
    public decimal ConfirmedQuantity { get; set; }
    public decimal ReturnedQuantity { get; set; }
    public bool ChargeOperator { get; set; }
    public string Status { get; set; } = "PENDIENTE";

    public ToolAccessoryAssignmentDetail? Detail { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ToolAccessoryResponsibleHistory : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int HeaderId { get; set; }
    public int DetailId { get; set; }
    public int PreviousWorkerId { get; set; }
    public int NewWorkerId { get; set; }
    public int UnitId { get; set; }
    public string OperationType { get; set; } = "CAMBIO_RESPONSABLE";
    public DateTime ChangeDateUtc { get; set; } = DateTime.UtcNow;
    public string Observations { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
