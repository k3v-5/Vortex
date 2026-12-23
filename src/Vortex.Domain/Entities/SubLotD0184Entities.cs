using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class WorkshopBaseMaintenanceOrderRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string OrderType { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public bool IsExternalMaintenance { get; set; }
    public int SupplierId { get; set; }
    public decimal QuotedAmount { get; set; }
    public int BankAccountId { get; set; }
    public DateTime? PromisedDate { get; set; }
    public string Comments { get; set; } = string.Empty;
    public decimal MaintenanceCost { get; set; }
    public decimal LaborCost { get; set; }
    public decimal SparePartsCost { get; set; }
    public decimal TiresCost { get; set; }
    public int MaintenanceCatalogId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WorkshopAppointmentWorkOrderLinkRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int AppointmentId { get; set; }
    public int UnitId { get; set; }
    public int WorkshopId { get; set; }
    public int OperatorId { get; set; }
    public string OrderType { get; set; } = string.Empty;
    public decimal InitialKm { get; set; }
    public decimal FinalKm { get; set; }
    public decimal KmDifference { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public DateTime? DeliveryDate { get; set; }
    public decimal Efficiency { get; set; }
    public decimal MaxSpeed { get; set; }
    public bool IsExternalMaintenance { get; set; }
    public int SupplierId { get; set; }
    public int BankAccountId { get; set; }
    public decimal QuotedAmount { get; set; }
    public decimal MaintenanceCost { get; set; }
    public decimal LaborCost { get; set; }
    public decimal PartsCost { get; set; }
    public decimal TiresCost { get; set; }
    public string Comments { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CustomerShippingOrderValidationRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string BookingReference { get; set; } = string.Empty;
    public bool IsClientDelinquent { get; set; }
    public bool IsBookingMandatory { get; set; }
    public bool IsBookingDuplicateForbidden { get; set; }
    public bool IsBookingUnique { get; set; }
    public bool IsLocationAlignedWithAgreement { get; set; }
    public bool IsOrderApprovedForCreation { get; set; }
    public string ValidationMessage { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
