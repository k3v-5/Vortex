using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class FreightOrderLeasingRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public DateTime LeasingStartDate { get; set; }
    public DateTime? LeasingEndDate { get; set; }
    public decimal DailyRate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "MXN";
    public string Status { get; set; } = "ACTIVA";
    public string Comments { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FreightOrderExternalMetadataRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public string ExternalSystem { get; set; } = "SAP_B1";
    public string ExternalDocEntry { get; set; } = string.Empty;
    public string ExternalDocNum { get; set; } = string.Empty;
    public string AddendaType { get; set; } = string.Empty;
    public string AddendaCustomerCode { get; set; } = string.Empty;
    public string CustomField1 { get; set; } = string.Empty;
    public string CustomField2 { get; set; } = string.Empty;
    public string SyncStatus { get; set; } = "SINCRONIZADO";
    public DateTime? LastSyncUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FreightOrderInstructionLetterRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public bool HasActiveLetter { get; set; }
    public int CarrierId { get; set; }
    public string CarrierName { get; set; } = string.Empty;
    public decimal CarrierTariff { get; set; }
    public string Currency { get; set; } = "MXN";
    public DateTime IssueDate { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "VIGENTE";
    public DateTime? RevokedAtUtc { get; set; }
    public string? RevokedBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
