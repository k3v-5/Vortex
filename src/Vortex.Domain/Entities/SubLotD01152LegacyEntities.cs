using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// brwcustodiassatelitales.aspx (L794) - Monitoreo de custodias satelitales y escolta patrimonial en tránsito.
/// </summary>
public class SatellitePatrimonialCustodyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string CustodyFolio { get; set; } = string.Empty;
    public string BitacoraFolio { get; set; } = string.Empty;
    public string UnitNumber { get; set; } = string.Empty;
    public string DriverName { get; set; } = string.Empty;
    public string CustodianCompany { get; set; } = string.Empty;
    public string GuardianName { get; set; } = string.Empty;
    public string GpsProvider { get; set; } = string.Empty;
    public string? EscortPlate { get; set; }
    public string RouteOrigin { get; set; } = string.Empty;
    public string RouteDestination { get; set; } = string.Empty;
    public DateTime DispatchedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ReleasedAtUtc { get; set; }
    public decimal CustodyFee { get; set; }
    public string Status { get; set; } = "ACTIVA";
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
/// BrwDanos.aspx (L795) - Seguimiento de daños en tránsito por VIN, bitácora, origen y comentarios de supervisor.
/// </summary>
public class VehicleTransitDamageRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string CorridorName { get; set; } = string.Empty;
    public int OrderNumber { get; set; }
    public string BitacoraNumber { get; set; } = string.Empty;
    public string? CartaPorteFolio { get; set; }
    public string UnitNumber { get; set; } = string.Empty;
    public string DriverName { get; set; } = string.Empty;
    public string VinCode { get; set; } = string.Empty;
    public string VehicleModel { get; set; } = string.Empty;
    public string DamageOrigin { get; set; } = "Operativo";
    public string DamageArea { get; set; } = string.Empty;
    public string DamageType { get; set; } = string.Empty;
    public string DamageSeverity { get; set; } = string.Empty;
    public string DamageSide { get; set; } = string.Empty;
    public string EvaluatedPart { get; set; } = string.Empty;
    public string? CauseDescription { get; set; }
    public decimal DeductibleAmount { get; set; }
    public string Status { get; set; } = "PENDIENTE";
    public string? SupervisorComments { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwdashboardcrm.aspx (L796) - Meta comercial mensual configurada para el tablero ejecutivo CRM.
/// </summary>
public class CrmExecutiveDashboardGoalRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int GoalYear { get; set; }
    public int GoalMonth { get; set; }
    public decimal MonthlySalesGoalAmount { get; set; }
    public int MonthlyOpportunitiesTarget { get; set; }
    public int MonthlyProspectsTarget { get; set; }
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
/// brwDepositosDirectosTesoreriaBancos.aspx (L797) - Solicitudes de depósito directo bancario y póliza contable.
/// </summary>
public class TreasuryDirectDepositRequestRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string DepositToken { get; set; } = string.Empty;
    public string BeneficiaryName { get; set; } = string.Empty;
    public string BeneficiaryBankAccount { get; set; } = string.Empty;
    public string? OwnBankAccount { get; set; }
    public string RequesterName { get; set; } = string.Empty;
    public string PaymentType { get; set; } = "TRANSFERENCIA";
    public string? ReferenceFolio { get; set; }
    public int CheckConsecutive { get; set; }
    public DateTime RequestedDateUtc { get; set; } = DateTime.UtcNow;
    public decimal Amount { get; set; }
    public int? DepositId { get; set; }
    public int? PolicyId { get; set; }
    public string Status { get; set; } = "PENDIENTE";
    public bool IsReconciled { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwDescargaArchivosApiFiles.aspx (L798) - Cola de solicitudes asíncronas de descarga de bóveda APIFiles.
/// </summary>
public class ApiFileDownloadQueueRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string RequestToken { get; set; } = string.Empty;
    public string SourceModule { get; set; } = string.Empty;
    public string RequestUser { get; set; } = string.Empty;
    public DateTime RequestedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAtUtc { get; set; } = DateTime.UtcNow.AddDays(3);
    public string Status { get; set; } = "EN_PROCESO";
    public bool IsFileAvailable { get; set; }
    public string TargetBaseUrl { get; set; } = string.Empty;
    public string TenantVaultCode { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwdescargamasiva_solicitudessat.aspx (L799) - Solicitudes de descarga masiva de CFDIs/Metadata ante el SAT.
/// </summary>
public class SatBulkDownloadRequestRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string SatRequestUuid { get; set; } = string.Empty;
    public string TaxpayerRfc { get; set; } = string.Empty;
    public string DownloadType { get; set; } = "Recibidos";
    public string RequestKind { get; set; } = "CFDI";
    public DateTime PeriodStartUtc { get; set; }
    public DateTime PeriodEndUtc { get; set; }
    public string Status { get; set; } = "SOLICITADA";
    public int PackageCount { get; set; }
    public int CfdiCount { get; set; }
    public string? PackageToken { get; set; }
    public DateTime? ExpiresAtUtc { get; set; }
    public string? ErrorMessage { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
