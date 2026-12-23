using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum TransferCrossingType
{
    ExportacionMexUsa = 1,
    ImportacionUsaMex = 2,
    RetornoVacioBobtail = 3,
    RetornoVacioRemolque = 4,
    IntercambioPatioFronterizo = 5
}

public enum TransferCrossingStatus
{
    Programado = 1,
    EnTransitoPuente = 2,
    EnInspeccionAduanal = 3,
    CruzoCompletado = 4,
    CruceEnFalso = 5,
    Cancelado = 6
}

public enum SatCustomsInspectionResult
{
    NoAplica = 0,
    PendienteModulacion = 1,
    VerdeDesaduanamientoLibre = 2,
    RojoReconocimientoAduanero = 3
}

public enum CbpInspectionStatus
{
    NoAplica = 0,
    PendienteInspeccion = 1,
    ClearedDirect = 2,
    SecondaryNonIntrusiveScan = 3, 
    SecondaryAgricultureUsda = 4,
    IntensiveExamStation = 5
}

public enum ManeuverServiceType
{
    CruceTransferOrdinario = 1,
    CruceTransferPeligrosoHazMat = 2,
    CruceTransferReefer = 3,
    ManiobraRampaAduanal = 4,
    DesengancheEngancheDropHook = 5,
    MovimientoEnFalsoDryRun = 6,
    EsperaPuenteDemoraHora = 7,
    BasculeoPuente = 8,
    CrossDockTransbordoPatio = 9
}

public enum ManeuverVoucherStatus
{
    EmitidoPendiente = 1,
    Autorizado = 2,
    ConciliadoFactura = 3,
    Cancelado = 4
}

public enum VoucherReconciliationStatus
{
    ConciliadoConforme = 1,
    DiferenciaRetenida = 2,
    EnviadoCxPParaPago = 3,
    Rechazado = 4
}

public class TransferCustomsCrossing : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty; 
    public int? AssignmentOrderId { get; set; } 
    public int? CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;

    public bool IsCompanyOwnedVehicle { get; set; } = true;
    public int? TractorUnitId { get; set; }
    public string TractorUnitCode { get; set; } = string.Empty;
    public int? Trailer1Id { get; set; }
    public string Trailer1Code { get; set; } = string.Empty;
    public int? Trailer2Id { get; set; }
    public string Trailer2Code { get; set; } = string.Empty;
    public int? TransferDriverId { get; set; }
    public string TransferDriverFullName { get; set; } = string.Empty;
    public string DriverGafeteUnico { get; set; } = string.Empty; 
    public string DriverFastCardId { get; set; } = string.Empty; 

    public int? ThirdPartyCarrierId { get; set; }
    public string ThirdPartyCarrierName { get; set; } = string.Empty;

    public TransferCrossingType CrossingType { get; set; } = TransferCrossingType.ExportacionMexUsa;
    public string CustomsBridgeName { get; set; } = string.Empty; 
    public string CustomsPortCode { get; set; } = string.Empty; 
    public string OriginLocation { get; set; } = string.Empty;
    public string DestinationLocation { get; set; } = string.Empty;

    public string DodaQrBarcode { get; set; } = string.Empty; 
    public string MexicanCustomsPedimentoNumber { get; set; } = string.Empty; 
    public string UsCustomsEntryNumber { get; set; } = string.Empty; 
    public string SecuritySealNumber { get; set; } = string.Empty; 

    public decimal CrossingCost { get; set; }
    public string Currency { get; set; } = "USD"; 

    public DateTime ScheduledCrossingDateUtc { get; set; }
    public DateTime? ActualDepartureUtc { get; set; }
    public DateTime? ActualBridgeCrossingUtc { get; set; }
    public DateTime? ActualDeliveryUtc { get; set; }

    public TransferCrossingStatus Status { get; set; } = TransferCrossingStatus.Programado;
    public bool IsDryRunMovement { get; set; }
    public string? DryRunReason { get; set; }
    public SatCustomsInspectionResult SatInspectionResult { get; set; } = SatCustomsInspectionResult.NoAplica;
    public CbpInspectionStatus CbpInspectionStatus { get; set; } = CbpInspectionStatus.NoAplica;

    public string? Notes { get; set; }
    public string? DigitalSignatureHash { get; set; } 

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<TransferCustomsCrossingCheckpoint> Checkpoints { get; set; } = new List<TransferCustomsCrossingCheckpoint>();
}

public class TransferCustomsCrossingCheckpoint : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TransferCrossingId { get; set; }
    public string CheckpointStage { get; set; } = string.Empty; 
    public DateTime TimestampUtc { get; set; }
    public string LocationName { get; set; } = string.Empty;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public int BridgeWaitTimeMinutes { get; set; } 
    public SatCustomsInspectionResult SatResult { get; set; } = SatCustomsInspectionResult.NoAplica;
    public CbpInspectionStatus CbpResult { get; set; } = CbpInspectionStatus.NoAplica;
    public string Observations { get; set; } = string.Empty;
    public string ReportedByUser { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual TransferCustomsCrossing? TransferCrossing { get; set; }
}

public class BridgeCrossingTariff : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int? ThirdPartyCarrierId { get; set; }
    public string ThirdPartyCarrierName { get; set; } = string.Empty;
    public string CustomsBridgeName { get; set; } = string.Empty;
    public ManeuverServiceType ServiceType { get; set; } = ManeuverServiceType.CruceTransferOrdinario;
    public decimal BaseAmount { get; set; }
    public decimal VatPercentage { get; set; } = 16.0m;
    public decimal VatAmount { get; set; }
    public decimal VatRetentionPercentage { get; set; } = 4.0m; 
    public decimal VatRetentionAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "USD";
    public bool BillableToCustomer { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CustomsManeuverVoucher : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty; 
    public int? ProviderId { get; set; }
    public string ProviderName { get; set; } = string.Empty;
    public int? AssignmentOrderId { get; set; }
    public int? TransferCrossingId { get; set; }
    public int? TractorUnitId { get; set; }
    public string TractorUnitCode { get; set; } = string.Empty;
    public int? OperatorId { get; set; }
    public string OperatorFullName { get; set; } = string.Empty;

    public ManeuverServiceType ServiceType { get; set; } = ManeuverServiceType.ManiobraRampaAduanal;
    public DateTime IssueDateUtc { get; set; }
    public decimal Subtotal { get; set; }
    public decimal VatPercentage { get; set; } = 16.0m;
    public decimal VatAmount { get; set; }
    public decimal VatRetentionPercentage { get; set; } = 4.0m;
    public decimal VatRetentionAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "MXN";

    public ManeuverVoucherStatus Status { get; set; } = ManeuverVoucherStatus.EmitidoPendiente;
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? CancellationReason { get; set; }
    public string? CancelledBy { get; set; }
    public DateTime? CancelledAtUtc { get; set; }

    public string QrCodePayload { get; set; } = string.Empty;
    public string? DigitalSignatureHash { get; set; } 
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ManeuverVoucherReconciliation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty; 
    public int ProviderId { get; set; }
    public string ProviderName { get; set; } = string.Empty;
    public string ProviderRfc { get; set; } = string.Empty;
    public string InvoiceUuid { get; set; } = string.Empty; 
    public string InvoiceFolio { get; set; } = string.Empty;
    public DateTime InvoiceDateUtc { get; set; }
    public decimal InvoiceTotalAmount { get; set; }

    public int ManeuverVoucherId { get; set; }
    public string ManeuverVoucherFolio { get; set; } = string.Empty;
    public decimal VoucherTotalAmount { get; set; }
    public decimal DiscrepancyAmount { get; set; } 

    public VoucherReconciliationStatus Status { get; set; } = VoucherReconciliationStatus.ConciliadoConforme;
    public DateTime ReconciliationDateUtc { get; set; }
    public string ReconciledBy { get; set; } = string.Empty;
    public string? CxPPaymentReference { get; set; }
    public string? Notes { get; set; }
    public string? DigitalSignatureHash { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual CustomsManeuverVoucher? ManeuverVoucher { get; set; }
}
