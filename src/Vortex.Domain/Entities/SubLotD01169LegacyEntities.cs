using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

// =================================================================================================
// Sub-lot D-01.169 Entities (PARITY_MATRIX L896-L901)
// =================================================================================================

/// <summary>L896: Reasignación de cliente en factura importada (brwModificaClienteFacturaImportada.aspx).</summary>
public class ImportedInvoiceClientReassignRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string InvoiceSerie { get; set; } = "A";
    public int InvoiceFolio { get; set; }
    public string CfdiUuid { get; set; } = string.Empty;
    public int PreviousClientId { get; set; }
    public string PreviousClientRfc { get; set; } = string.Empty;
    public string PreviousClientName { get; set; } = string.Empty;
    public int ReassignedClientId { get; set; }
    public string ReassignedClientRfc { get; set; } = string.Empty;
    public string ReassignedClientName { get; set; } = string.Empty;
    public string ReassignmentReason { get; set; } = string.Empty;
    public bool IsApplied { get; set; }
    public DateTime? AppliedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L897: Modificación, reapertura y relevo de permisionario en viaje logística (brwModificaViajeLogistica.aspx).</summary>
public class LogisticsTripModificationLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int TripId { get; set; }
    public int AssignmentId { get; set; }
    public int OrderId { get; set; }
    public string BitacoraNumber { get; set; } = string.Empty;
    public string CartaPorteFolio { get; set; } = string.Empty;
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public string OriginName { get; set; } = string.Empty;
    public string DestinationName { get; set; } = string.Empty;
    public string TripStatus { get; set; } = "EN TRANSITO";
    public bool IsInvoiced { get; set; }
    public int ReopenCount { get; set; }
    public string PermisionarioOperatorName { get; set; } = string.Empty;
    public string PermisionarioUnitCode { get; set; } = string.Empty;
    public string PermisionarioTrailer1Code { get; set; } = string.Empty;
    public string PermisionarioTrailer2Code { get; set; } = string.Empty;
    public string LastActionComments { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L898: Edición de contenedor, sellos y reconstrucción Carta Porte de pedido en asignación (brwModPedidosAsignacion.aspx).</summary>
public class AssignmentOrderContainerEditRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int AssignmentId { get; set; }
    public int OrderId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string DollyCode { get; set; } = string.Empty;
    public string Trailer1Code { get; set; } = string.Empty;
    public string Trailer2Code { get; set; } = string.Empty;
    public bool IsTrailer2TandemJoined { get; set; }
    public string ContainerNumber { get; set; } = string.Empty;
    public string ContainerSizeCode { get; set; } = "40HC";
    public string SealNumber { get; set; } = string.Empty;
    public string PedimentoNumber { get; set; } = string.Empty;
    public decimal CargoWeightKg { get; set; }
    public string OrderStatus { get; set; } = "EN_TRANSITO";
    public bool HasStatusModifyPermission { get; set; } = true;
    public string ObservationLogNote { get; set; } = string.Empty;
    public int CartaPortePdfRebuildCount { get; set; }
    public string RebuiltByUser { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L899: Control de desvíos de ruta y capacidad de pies en slots por asignación (brwModRutasAsignacion.aspx).</summary>
public class AssignmentRouteDeviationLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int AssignmentId { get; set; }
    public string TripFolio { get; set; } = string.Empty;
    public string OriginalRouteName { get; set; } = string.Empty;
    public string DeviatedRouteName { get; set; } = string.Empty;
    public string DeviationReason { get; set; } = string.Empty;
    public decimal AdditionalKilometers { get; set; }
    public decimal ExtraTollsAmount { get; set; }
    public int Slot1ContainerFeet { get; set; }
    public int Slot2ContainerFeet { get; set; }
    public int Slot3ContainerFeet { get; set; }
    public int Slot4ContainerFeet { get; set; }
    public string ContainerCapacityLockFlag { get; set; } = "OPEN";
    public bool IsBitacoraClosed { get; set; }
    public string AuthorizedBy { get; set; } = string.Empty;
    public DateTime DeviationDateUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L900: Monitoreo térmico y alertas de excursión en cadena de frío (brwmonitoreocadenafrio.aspx).</summary>
public class ColdChainTemperatureMonitorRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string AssignmentOrderFolio { get; set; } = string.Empty;
    public string ReeferEquipmentCode { get; set; } = string.Empty;
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string TrailerEconomicNumber { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public string CargoType { get; set; } = string.Empty;
    public string TemperatureZone { get; set; } = "CONGELADO";
    public decimal TargetSetPointCelsius { get; set; }
    public decimal CurrentReturnAirTempCelsius { get; set; }
    public decimal CurrentFuelLevelPercent { get; set; }
    public bool HasActiveThermalExcursion { get; set; }
    public string ColdChainStatus { get; set; } = "EN_RANGO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L901: Monitor de cola y latencia de timbrado CFDI ante PAC (brwmonitoreocfditimbrado.aspx).</summary>
public class CfdiPacStampingQueueMonitorRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string TransactionReference { get; set; } = string.Empty;
    public string VoucherFolio { get; set; } = string.Empty;
    public string PacCertifierName { get; set; } = string.Empty;
    public DateTime PacSentAtUtc { get; set; } = DateTime.UtcNow;
    public int PacLatencyMs { get; set; }
    public string PacResponseCode { get; set; } = "200";
    public string SealingStatus { get; set; } = "TIMBRADO";
    public string ErrorDetail { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
