using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// brwdictamenesverificacionuva.aspx (L812) - Dictámenes y hologramas de verificación UVA NOM-068.
/// </summary>
public class UvaVerificationDictamenRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string InspectionFolio { get; set; } = string.Empty;
    public string EconomicNumber { get; set; } = string.Empty;
    public string UvaDictamenFolio { get; set; } = string.Empty;
    public string UvaVerificationCenter { get; set; } = string.Empty;
    public string UvaHologramNumber { get; set; } = string.Empty;
    public DateTime InspectionDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime UvaValidityExpirationDateUtc { get; set; } = DateTime.UtcNow;
    public string OverallResult { get; set; } = "APROBADO";
    public string InspectionType { get; set; } = "FISICO_MECANICA";
    public string InspectorName { get; set; } = string.Empty;
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwdispensadorespatio.aspx (L813) - Despachos de dispensadores en patio y auditoría de odómetros.
/// </summary>
public class YardFuelDispenserAuditRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string TransactionFolio { get; set; } = string.Empty;
    public string TankCode { get; set; } = string.Empty;
    public string DispenserHoseCode { get; set; } = string.Empty;
    public string EconomicNumber { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public DateTime DispensedAtUtc { get; set; } = DateTime.UtcNow;
    public decimal LitersDispensed { get; set; }
    public decimal OdometerKm { get; set; }
    public decimal EcmOdometerKm { get; set; }
    public decimal PreviousOdometerKm { get; set; }
    public decimal CalculatedEfficiencyKmpl { get; set; }
    public decimal ExpectedEfficiencyKmpl { get; set; }
    public string EfficiencyStatus { get; set; } = "NORMAL";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwDispersionViajes.aspx (L814) - Mesa de dispersión de viajes a proveedores/permisionarios y activo motriz.
/// </summary>
public class TripDispersionOrderRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public string LoadNumber { get; set; } = string.Empty;
    public string AgreementName { get; set; } = string.Empty;
    public string TripType { get; set; } = string.Empty;
    public decimal NetRateAmount { get; set; }
    public int StopsCount { get; set; }
    public string OriginCity { get; set; } = string.Empty;
    public string DestinationCity { get; set; } = string.Empty;
    public DateTime OrderReceivedAtUtc { get; set; } = DateTime.UtcNow;
    public int? AssignedProviderId { get; set; }
    public string? AssignedProviderName { get; set; }
    public int? AssignedPowerUnitId { get; set; }
    public string? AssignedPowerUnitCode { get; set; }
    public string DispersionStatus { get; set; } = "PENDIENTE";
    public int WeekNumber { get; set; }
    public string? SuatPayloadJson { get; set; }
    public string? AssignedBy { get; set; }
    public DateTime? AssignedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwDisponibilidadRemolques.aspx (L815) y brwDisponibilidadTractos.aspx (L816) - Monitoreo por grupo y color de estado.
/// </summary>
public class FleetUnitGroupMonitoringRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int UnitGroupId { get; set; }
    public string UnitGroupName { get; set; } = string.Empty;
    public string UnitCategory { get; set; } = "REMOLQUE";
    public string ClassificationOrType { get; set; } = string.Empty;
    public string EconomicNumber { get; set; } = string.Empty;
    public string? OperatorName { get; set; }
    public string? ClientName { get; set; }
    public string? RouteName { get; set; }
    public string? OriginLocation { get; set; }
    public string? DestinationLocation { get; set; }
    public DateTime? MovementOrDispatchDateUtc { get; set; }
    public DateTime? RouteEndDateUtc { get; set; }
    public string? RowColorHex { get; set; }
    public string MonitoringStatus { get; set; } = "DISPONIBLE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwDisponibilidadUnidades.aspx (L817) - Disponibilidad diaria de unidades, zonas, comentarios y seguimiento inicio/fin.
/// </summary>
public class UnitAvailabilityYardRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public string CoordinatorName { get; set; } = string.Empty;
    public DateTime AvailabilityDateUtc { get; set; } = DateTime.UtcNow;
    public string? ZoneName { get; set; }
    public string? CommentText { get; set; }
    public string? FollowUpStatusStart { get; set; }
    public DateTime? FollowUpStartAtUtc { get; set; }
    public string? FollowUpStatusFinal { get; set; }
    public DateTime? FollowUpFinalAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwDisponibilidadUnidades.aspx (L817) - Ventanas horarias configuradas para habilitar seguimiento INICIO y FINAL.
/// </summary>
public class UnitAvailabilityFollowUpWindowConfig : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string StartWindowFromHm { get; set; } = "06:00";
    public string StartWindowToHm { get; set; } = "12:00";
    public string FinalWindowFromHm { get; set; } = "14:00";
    public string FinalWindowToHm { get; set; } = "21:00";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
