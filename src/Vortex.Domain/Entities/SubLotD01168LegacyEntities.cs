using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

// =================================================================================================
// Sub-lot D-01.168 Entities (PARITY_MATRIX L890-L895)
// =================================================================================================

/// <summary>L890: Mapa geográfico de distribuidores autorizados (brwMapaDistribuidores.aspx).</summary>
public class DealerNetworkGeoMapRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string DealerCode { get; set; } = string.Empty;
    public string DealerName { get; set; } = string.Empty;
    public string CityName { get; set; } = string.Empty;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L891: Cartografía satelital de localidades y nodos operativos (brwMapaLocalidades.aspx).</summary>
public class LocalityGeoMapLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string LocalityCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string HubType { get; set; } = "OPERATIVO";
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public bool HasGeofence { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L892: Tramos y casetas de pre-bitácora / ruta sugerida (brwMasterDetalleRuta2.aspx).</summary>
public class PreBitacoraRouteSegmentLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int PreBitacoraId { get; set; }
    public int SegmentId { get; set; }
    public string SegmentCode { get; set; } = string.Empty;
    public string OriginLocalityName { get; set; } = string.Empty;
    public string DestinationLocalityName { get; set; } = string.Empty;
    public string MovementType { get; set; } = "CARGADO";
    public decimal DistanceKm { get; set; }
    public decimal TotalTollAmount { get; set; }
    public decimal CashTollAmount { get; set; }
    public decimal AgreementTollAmount { get; set; }
    public bool IsCriticalRoute { get; set; }
    public int SequenceOrder { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L893: Asignación de boleto e información de ferry por pre-bitácora (brwMasterPickFerri.aspx).</summary>
public class PreBitacoraFerryTicketLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int PreBitacoraId { get; set; }
    public string TripReference { get; set; } = string.Empty;
    public string FerryTicketCode { get; set; } = string.Empty;
    public string Observations { get; set; } = string.Empty;
    public string RegisteredByUser { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L894: Metadatos de comprobantes fiscales descargados del SAT (brwmetadatossat_comprobantes.aspx).</summary>
public class SatDownloadedVoucherMetadataRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Uuid { get; set; } = string.Empty;
    public string IssuerRfc { get; set; } = string.Empty;
    public string IssuerName { get; set; } = string.Empty;
    public string ReceiverRfc { get; set; } = string.Empty;
    public DateTime IssueDateUtc { get; set; } = DateTime.UtcNow;
    public decimal TotalAmount { get; set; }
    public string VoucherType { get; set; } = "I";
    public string SatStatus { get; set; } = "VIGENTE";
    public DateTime? CancellationDateUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L895: Catálogo mensual de metas e indicadores KPI ejecutivos (brwMetricasKPI.aspx).</summary>
public class ExecutiveKpiMetricTargetRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Concept { get; set; } = string.Empty;
    public int TargetYear { get; set; }
    public int TargetMonth { get; set; }
    public decimal TargetGoal { get; set; }
    public int NaturalDays { get; set; }
    public int BusinessDays { get; set; }
    public string UpdatedByUser { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
