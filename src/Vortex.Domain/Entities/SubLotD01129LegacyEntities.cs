using System;

namespace Vortex.Domain.Entities;

/// <summary>
/// Entidad de dominio para autorizaciones de pensión alimenticia / nómina (brwAutorizaPension.aspx / dbo.e_AutorizarPension).
/// </summary>
public class PensionAlimonyAuthorizationRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int PeriodId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public int PayrollCatalogId { get; set; }
    public string PayrollName { get; set; } = string.Empty;
    public int WorkerCategoryId { get; set; }
    public string WorkerCategoryName { get; set; } = string.Empty;
    public int PeriodTypeId { get; set; }
    public int PeriodNumber { get; set; }
    public int? ReceiptId { get; set; }
    public decimal AuthorizedAmount { get; set; }
    public string Status { get; set; } = "PENDIENTE";
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Entidad de dominio para autorizaciones de aguinaldo / nómina anual (brwAutorizarAguinaldo.aspx / dbo.e_AutorizarAguinaldo).
/// </summary>
public class ChristmasBonusAuthorizationRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int PeriodId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public int PayrollCatalogId { get; set; }
    public string PayrollName { get; set; } = string.Empty;
    public int WorkerCategoryId { get; set; }
    public string WorkerCategoryName { get; set; } = string.Empty;
    public int PeriodNumber { get; set; }
    public int? ReceiptId { get; set; }
    public decimal CalculatedBonusAmount { get; set; }
    public decimal AuthorizedBonusAmount { get; set; }
    public string Status { get; set; } = "PENDIENTE";
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Entidad de dominio para autorizaciones de aportación a caja de ahorro (brwAutorizarAportacionaCajadeAhorro.aspx / dbo.e_AportacionCajaAhorro).
/// </summary>
public class SavingsBankContributionAuthorizationRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string RequestFolio { get; set; } = string.Empty;
    public decimal FixedDeductionAmount { get; set; }
    public decimal RequestedDeductionAmount { get; set; }
    public string Status { get; set; } = "PENDIENTE";
    public string RequestedBy { get; set; } = string.Empty;
    public DateTime RequestedAtUtc { get; set; } = DateTime.UtcNow;
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? RejectionReason { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Entidad de dominio para autorizaciones de carga de diesel en autoconsumo de patio (brwAutorizarCargaAutoConsumo.aspx / dbo.e_CargaAutoconsumo).
/// </summary>
public class YardFuelSelfConsumptionAuthorizationRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int FuelChargeId { get; set; }
    public int? SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public DateTime ChargeDateUtc { get; set; } = DateTime.UtcNow;
    public decimal LitersLoaded { get; set; }
    public string DeliverySlipFolio { get; set; } = string.Empty;
    public decimal InitialLiters { get; set; }
    public decimal FinalLiters { get; set; }
    public decimal GrossWeightKg { get; set; }
    public decimal TareWeightKg { get; set; }
    public decimal NetWeightKg { get; set; }
    public int? InvoiceId { get; set; }
    public string Status { get; set; } = "PENDIENTE";
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? Comments { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Entidad de dominio para autorizaciones de convenios de venta y tramos (brwAutorizarConvenios.aspx / dbo.e_ConvenioVenta_Pendiente).
/// </summary>
public class CommercialFreightAgreementAuthorizationRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string AgreementCode { get; set; } = string.Empty;
    public string BusinessUnit { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int? OriginCustomerId { get; set; }
    public string OriginCustomerName { get; set; } = string.Empty;
    public int? DestinationCustomerId { get; set; }
    public string DestinationCustomerName { get; set; } = string.Empty;
    public string TripType { get; set; } = string.Empty;
    public string TripFolio { get; set; } = string.Empty;
    public decimal FreightCost { get; set; }
    public DateTime RegisteredAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime ValidThroughUtc { get; set; } = DateTime.UtcNow.AddMonths(12);
    public int AssignedLegsCount { get; set; }
    public string Status { get; set; } = "PENDIENTE";
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Entidad de dominio para autorizaciones de cambios de tarifa en convenio de venta (brwAutorizarConvenioVenta.aspx / dbo.e_ConvenioVenta_TarifasModificadas).
/// </summary>
public class CommercialSalesAgreementRateChangeAuthorizationRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string AgreementName { get; set; } = string.Empty;
    public string ModifiedByUser { get; set; } = string.Empty;
    public int? PreviousOriginId { get; set; }
    public int? CurrentOriginId { get; set; }
    public string PreviousOriginName { get; set; } = string.Empty;
    public string CurrentOriginName { get; set; } = string.Empty;
    public int? PreviousDestinationId { get; set; }
    public int? CurrentDestinationId { get; set; }
    public string PreviousDestinationName { get; set; } = string.Empty;
    public string CurrentDestinationName { get; set; } = string.Empty;
    public decimal PreviousRateAmount { get; set; }
    public decimal CurrentRateAmount { get; set; }
    public string Status { get; set; } = "PENDIENTE";
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
