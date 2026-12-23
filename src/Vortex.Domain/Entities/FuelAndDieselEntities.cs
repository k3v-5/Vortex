using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum FuelVoucherStatus
{
    Borrador = 1,
    Emitido = 2,
    Autorizado = 3,
    Surtido = 4,
    Conciliado = 5,
    Cancelado = 6
}

public enum FuelChargeStatus
{
    Pendiente = 1,
    ConciliadoParcial = 2,
    ConciliadoTotal = 3,
    DispersadoLiquidacion = 4,
    Observado = 5
}

public enum FuelReconciliationStatus
{
    Exacto = 1,
    ConDiferenciaTolerada = 2,
    ExcedenteNoAutorizado = 3,
    PendienteVale = 4
}

public enum FuelProviderType
{
    Edenred = 1,
    Efectivale = 2,
    Pemex = 3,
    GasolineraConvenioLocal = 4,
    AutoconsumoPatio = 5
}

public class DieselFuelVoucher : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public string UnitCode { get; set; } = string.Empty;
    public int DriverId { get; set; }
    public string DriverFullName { get; set; } = string.Empty;
    public int? TripId { get; set; }
    public string? TripFolio { get; set; }
    public int StationId { get; set; }
    public string StationName { get; set; } = string.Empty;
    public string FuelType { get; set; } = "Diesel"; 
    public decimal AuthorizedLiters { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal SubtotalAmount { get; set; }
    public decimal IepsAmount { get; set; }
    public decimal IvaAmount { get; set; }
    public decimal EstimatedTotalAmount { get; set; }
    public decimal Odometer { get; set; }
    public bool IsFullTankAllowed { get; set; }
    public bool RequiresApproval { get; set; }
    public string? ApprovalReason { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }
    public FuelVoucherStatus Status { get; set; } = FuelVoucherStatus.Emitido;
    public string? CancellationReason { get; set; }
    public string? Notes { get; set; }
    public string? DigitalSecurityHashSha256 { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<FuelCharge> Charges { get; set; } = new List<FuelCharge>();
}

public class FuelCharge : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int? FuelVoucherId { get; set; }
    public DieselFuelVoucher? FuelVoucher { get; set; }
    public int UnitId { get; set; }
    public string UnitCode { get; set; } = string.Empty;
    public int DriverId { get; set; }
    public string DriverFullName { get; set; } = string.Empty;
    public int? TripId { get; set; }
    public string? TripFolio { get; set; }
    public int StationId { get; set; }
    public string StationName { get; set; } = string.Empty;
    public string TicketNumber { get; set; } = string.Empty;
    public string? CardNumber { get; set; }
    public string FuelType { get; set; } = "Diesel";
    public decimal LitersCharged { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal SubtotalAmount { get; set; }
    public decimal IepsAmount { get; set; }
    public decimal IvaAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal Odometer { get; set; }
    public string? SourceLayoutBatchFolio { get; set; }
    public FuelChargeStatus Status { get; set; } = FuelChargeStatus.Pendiente;
    public DateTime DispatchedAtUtc { get; set; } = DateTime.UtcNow;
    public string? SettlementFolio { get; set; }
    public DateTime? DispersedAtUtc { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FuelStationConvenio : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string StationCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public FuelProviderType ProviderType { get; set; } = FuelProviderType.Pemex;
    public string CorporateName { get; set; } = string.Empty;
    public string TaxIdRfc { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string? ContactPhone { get; set; }
    public string? ContactEmail { get; set; }
    public decimal AgreedDieselPrice { get; set; }
    public decimal AgreedUreaPrice { get; set; }
    public decimal CorporateDiscountPerLiter { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public bool IsActive { get; set; } = true;
    public string? OperatingHours { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FuelLayoutImportBatch : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string BatchFolio { get; set; } = string.Empty;
    public FuelProviderType ProviderType { get; set; } = FuelProviderType.Edenred;
    public string OriginalFileName { get; set; } = string.Empty;
    public int TotalRecords { get; set; }
    public decimal TotalLiters { get; set; }
    public decimal TotalAmount { get; set; }
    public int MatchedRecords { get; set; }
    public int UnmatchedRecords { get; set; }
    public string Status { get; set; } = "Procesado";
    public string ProcessedBy { get; set; } = string.Empty;
    public DateTime ProcessedAtUtc { get; set; } = DateTime.UtcNow;
    public string? ErrorSummary { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FuelVoucherChargeReconciliation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ReconciliationFolio { get; set; } = string.Empty;
    public int FuelVoucherId { get; set; }
    public DieselFuelVoucher? FuelVoucher { get; set; }
    public int FuelChargeId { get; set; }
    public FuelCharge? FuelCharge { get; set; }
    public decimal VoucherLiters { get; set; }
    public decimal ChargedLiters { get; set; }
    public decimal LiterVariance { get; set; }
    public decimal VoucherAmount { get; set; }
    public decimal ChargedAmount { get; set; }
    public decimal AmountVariance { get; set; }
    public FuelReconciliationStatus Status { get; set; } = FuelReconciliationStatus.Exacto;
    public bool ChargeToDriver { get; set; }
    public decimal AmountChargedToDriver { get; set; }
    public string? DiscrepancyReason { get; set; }
    public string EvaluatedBy { get; set; } = string.Empty;
    public DateTime EvaluatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FuelChargeTaxAndUreaSatellite : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FuelChargeId { get; set; }
    public int? DieselSupplierId { get; set; }
    public int? DieselWarehouseId { get; set; }
    public int? FuelStationCargaId { get; set; }
    public int? UreaSupplierId { get; set; }
    public int? UreaWarehouseId { get; set; }
    public decimal UreaLiters { get; set; }
    public decimal UreaUnitPrice { get; set; }
    public decimal UreaSubtotalAmount { get; set; }
    public decimal UreaIvaAmount { get; set; }
    public decimal UreaIepsAmount { get; set; }
    public decimal UreaTotalAmount { get; set; }
    public decimal IvaPercentage { get; set; } = 16.0m;
    public decimal IepsFactorPerLiter { get; set; }
    public decimal TaxBaseAmount { get; set; }
    public bool PricesIncludeTax { get; set; }
    public bool SplitIeps { get; set; }
    public decimal GalDiesel { get; set; }
    public decimal GalUrea { get; set; }
    public decimal TankLiters { get; set; }
    public decimal TankDifferenceLiters { get; set; }
    public bool IsInitialLoad { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
