using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("WarehouseCyclicAuditLineCountHistories", Schema = "WarehouseInventory")]
public class WarehouseCyclicAuditLineCountHistory : Entity<long>, IAuditableEntity, ISoftDeletable
{
    public long CompanyId { get; set; }
    public long CyclicAuditId { get; set; }
    public long CyclicAuditLineId { get; set; }
    public long ProductId { get; set; }
    public decimal Count1 { get; set; }
    public decimal Count2 { get; set; }
    public decimal CountedQuantity { get; set; }

    [MaxLength(100)]
    public string CountedBy { get; set; } = string.Empty;

    public DateTime CountedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("TrafficExpenseAuthorizationRecords", Schema = "TripAdvances")]
public class TrafficExpenseAuthorizationRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [MaxLength(10)]
    public string OriginCode { get; set; } = "GC";

    public int ItemNumber { get; set; }
    public int OperatorId { get; set; }

    [MaxLength(200)]
    public string OperatorName { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    [MaxLength(50)]
    public string VoucherCode { get; set; } = string.Empty;

    [MaxLength(150)]
    public string ConceptName { get; set; } = string.Empty;

    [MaxLength(50)]
    public string TripBitacoraFolio { get; set; } = string.Empty;

    [MaxLength(50)]
    public string UnitCode { get; set; } = string.Empty;

    [MaxLength(150)]
    public string CoordinatorName { get; set; } = string.Empty;

    public DateTime ExpenseDateUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(500)]
    public string Observations { get; set; } = string.Empty;

    [MaxLength(500)]
    public string DetailedObservations { get; set; } = string.Empty;

    [MaxLength(30)]
    public string Status { get; set; } = "PENDIENTE";

    public int? SettlementReceiptId { get; set; }
    public int? DepositId { get; set; }
    public bool IsCritical { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }

    [MaxLength(100)]
    public string? AuthorizedBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}
