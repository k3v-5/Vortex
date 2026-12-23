using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

// =================================================================================================
// Sub-lot D-01.167 Entities (PARITY_MATRIX L884-L889)
// =================================================================================================

/// <summary>L884: Catálogo y ponderación jerárquica de módulos ASPX del ERP (brwListadoModulos.aspx).</summary>
public class SystemModuleCatalogLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int MenuId { get; set; }
    public string MainModule { get; set; } = string.Empty;
    public string SubModule { get; set; } = string.Empty;
    public string OptionName { get; set; } = string.Empty;
    public string ComponentName { get; set; } = string.Empty;
    public string AspxPath { get; set; } = string.Empty;
    public decimal WeightScore { get; set; }
    public string AssignedRolesSummary { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L885: Listas negras SAT EFOS Art. 69-B y estatus de bloqueo fiscal (brwlistasnegrassat_art69b.aspx).</summary>
public class SatArt69BBlacklistEntryRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string TaxpayerRfc { get; set; } = string.Empty;
    public string TaxpayerName { get; set; } = string.Empty;
    public string SatSituation { get; set; } = "PRESUNTO";
    public string PresumptionOfficialGazette { get; set; } = string.Empty;
    public DateTime? PresumptionDofDateUtc { get; set; }
    public string DefinitiveOfficialGazette { get; set; } = string.Empty;
    public DateTime? DefinitiveDofDateUtc { get; set; }
    public bool IsBlockedForPayments { get; set; } = true;
    public DateTime LastValidatedUtc { get; set; } = DateTime.UtcNow;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L886: Control integral de neumáticos, cascos y desgaste milimétrico (brwllantas.aspx).</summary>
public class TireTreadInventoryLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string TireCode { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;
    public string TireType { get; set; } = "TRACCION";
    public string CurrentUnitNumber { get; set; } = string.Empty;
    public string AxlePosition { get; set; } = string.Empty;
    public decimal CurrentTreadDepthMm { get; set; }
    public decimal MinimumAllowedMm { get; set; } = 3.0m;
    public int RetreadCount { get; set; }
    public string ConditionStatus { get; set; } = "OPTIMA";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L887: Bitácora biométrica de reloj checador, centinela y asistencia (brwLogChecadas.aspx).</summary>
public class BiometricAttendancePunchLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int DeviceId { get; set; }
    public int SentinelId { get; set; }
    public int DeviceUserId { get; set; }
    public string DeviceName { get; set; } = string.Empty;
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string CheckType { get; set; } = "ENTRADA";
    public string VerificationMethod { get; set; } = "HUELLA";
    public bool IsManualOverride { get; set; }
    public DateTime CheckTimestampUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L888: Reporte de entradas al sistema, páginas visitadas e intentos fallidos (brwLogPaginasVisitadas.aspx).</summary>
public class SystemPageAccessAuditLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int AccessReportType { get; set; }
    public string ScreenAspxName { get; set; } = string.Empty;
    public string MenuOptionName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string UserIpAddress { get; set; } = string.Empty;
    public int TicketId { get; set; }
    public int TicketClientId { get; set; }
    public DateTime AccessTimestampUtc { get; set; } = DateTime.UtcNow;
    public int DurationMs { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L889: Navegador de órdenes de mantenimiento de remolques y dollys (brwmantenimientoremolques.aspx).</summary>
public class TrailerMaintenanceOrderBrowserRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string TrailerNumber { get; set; } = string.Empty;
    public string TrailerType { get; set; } = string.Empty;
    public string MaintenanceType { get; set; } = "PREVENTIVO";
    public string Priority { get; set; } = "MEDIA";
    public string WorkshopName { get; set; } = string.Empty;
    public string MechanicName { get; set; } = string.Empty;
    public string Status { get; set; } = "PROGRAMADA";
    public decimal TotalCost { get; set; }
    public DateTime ScheduledDateUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
