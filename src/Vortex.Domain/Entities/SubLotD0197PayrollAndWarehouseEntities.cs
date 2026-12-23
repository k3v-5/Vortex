using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Extensión 1:1 V2 sobre <see cref="MinimumWageScheduleLegacyRecord"/> para paridad con <c>abcSalarioMinimo_v2.aspx</c>
/// (<c>stp_SalarioMinimo_Select_v3</c>, <c>stp_SalarioMinimo_Insert_v5</c>, <c>stp_RiesgoTrabajo_List</c>).
/// </summary>
public class MinimumWageV2LegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int MinimumWageScheduleId { get; set; }
    public decimal DailyUmaAmount { get; set; }
    public decimal DailyUmiAmount { get; set; }
    public decimal ProfessionalDailySalaryAmount { get; set; }
    public int? WorkRiskClassId { get; set; }
    public string WorkRiskClassName { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Extensión 1:1 sobre <see cref="PayrollCalendarWeek"/> para paridad con <c>abcSemanas.aspx</c>
/// (<c>stp_TiposSemanas_Get_List</c>, <c>sp_ValidarTraslapeFechas_v2</c>, <c>stp_Semanas_Set</c>).
/// </summary>
public class PayrollWeekLegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PayrollCalendarWeekId { get; set; }
    public int WeekTypeId { get; set; }
    public string WeekTypeName { get; set; } = string.Empty;
    public string LegacyStatus { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Salida express de almacén con control de existencia, número de serie, requisición automática
/// (<c>NO_GENERA_REQUISICION_EN_SALIDA_EXPRESS</c>), confirmación y tipo de cambio DOF
/// (<c>AbcSalidaExpress.aspx</c>).
/// </summary>
public class WarehouseExpressIssueLegacyRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int WarehouseId { get; set; }
    public int PartItemId { get; set; }
    public int? StockMovementId { get; set; }
    public int? RequisitionId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string DestinationType { get; set; } = "UNIDAD";
    public int? DestinationEntityId { get; set; }
    public string DestinationName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public bool GeneratesRequisition { get; set; } = true;
    public bool IsConfirmed { get; set; }
    public decimal? ExchangeRateDofApplied { get; set; }
    public int? RecipientId { get; set; }
    public string? RecipientName { get; set; }
    public DateTime? ConfirmedAtUtc { get; set; }
    public string Status { get; set; } = "PENDIENTE";
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Staging temporal de tokens de números de serie previo al surtimiento express (<c>stp_TemporalSalidaAlmacen_Insert</c>).
/// </summary>
public class WarehouseExpressSerialStagingRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string StagingToken { get; set; } = string.Empty;
    public int WarehouseId { get; set; }
    public int PartItemId { get; set; }
    public decimal RequestedQuantity { get; set; }
    public string SerialNumbersCsv { get; set; } = string.Empty;
    public int? ExpressIssueId { get; set; }
    public bool IsConsumed { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Códigos de autorización almacenados exclusivamente como hash SHA-256 para confirmación de salidas express (<c>stp_Confirmar_Codigo</c>).
/// </summary>
public class WarehouseExpressAuthCodeLegacyRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string CodeSha256Hash { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
