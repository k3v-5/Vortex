using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

// =================================================================================================
// Sub-lot D-01.173 Entities (PARITY_MATRIX L920-L925)
// =================================================================================================

/// <summary>L920: Bitácora maestra de mantenimiento con agrupación matricial (brwMttoBitacoraMaster.aspx).</summary>
public class WorkshopMasterBitacoraReportRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string WorkOrderFolio { get; set; } = string.Empty;
    public string WorkshopName { get; set; } = string.Empty;
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string TaskName { get; set; } = string.Empty;
    public string MaintenanceType { get; set; } = "PREVENTIVO";
    public string TimeBucket { get; set; } = string.Empty;
    public decimal QuantityCount { get; set; }
    public decimal TotalCostAmount { get; set; }
    public DateTime ExecutionDateUtc { get; set; } = DateTime.UtcNow.Date;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L921: Monitor de órdenes de mantenimiento abiertas con semaforización (brwMttoMonitoreoOrdenesAbiertas.aspx).</summary>
public class OpenMaintenanceOrderMonitorRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int WorkOrderId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string WorkshopName { get; set; } = string.Empty;
    public string FailureSummary { get; set; } = string.Empty;
    public DateTime OpenedAtUtc { get; set; } = DateTime.UtcNow.Date;
    public int OpenDaysCount { get; set; }
    public string RowBackColorName { get; set; } = "White";
    public string RowForeColorName { get; set; } = "Black";
    public int FontSizePoints { get; set; } = 9;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L922: Bitácoras consolidadas por VIN y serie comercial (brwMuestraConsolidaciones.aspx).</summary>
public class VinTripConsolidationMonitorRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int VinId { get; set; }
    public int VinSeriesNumber { get; set; }
    public string BitacoraFolio { get; set; } = string.Empty;
    public string AssignmentFolio { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string OriginName { get; set; } = string.Empty;
    public string DestinationName { get; set; } = string.Empty;
    public decimal FreightAmount { get; set; }
    public string ConsolidationStatus { get; set; } = "CONSOLIDADO";
    public DateTime DispatchedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L923: Encabezado de neteo/compensación cliente-proveedor SAT forma 17 (brwNeteoClienteProveedor.aspx).</summary>
public class ClientVendorNettingHeaderRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string NettingToken { get; set; } = string.Empty;
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string SatPaymentForm { get; set; } = "17";
    public decimal ExchangeRate { get; set; } = 1m;
    public DateTime NettingDateUtc { get; set; } = DateTime.UtcNow.Date;
    public string Status { get; set; } = "PENDIENTE";
    public decimal TotalCustomerApplied { get; set; }
    public decimal TotalVendorApplied { get; set; }
    public string CfdiUuid { get; set; } = string.Empty;
    public int PolicyId { get; set; }
    public string CancellationMotivo { get; set; } = string.Empty;

    public ICollection<ClientVendorNettingDocumentLineRecord> Lines { get; set; } = new List<ClientVendorNettingDocumentLineRecord>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L923: Documentos fiscales y facturas de compra aplicados al neteo cliente-proveedor.</summary>
public class ClientVendorNettingDocumentLineRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int NettingHeaderId { get; set; }
    public ClientVendorNettingHeaderRecord? NettingHeader { get; set; }
    public string DocumentSide { get; set; } = "COMPROBANTE_FISCAL";
    public int SourceDocumentId { get; set; }
    public string DocumentFolio { get; set; } = string.Empty;
    public int PartyId { get; set; }
    public decimal RemainingBalanceBefore { get; set; }
    public decimal AppliedAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L924: Simulación y cálculo de salario bruto/neto con factor de integración e IMSS (brwNominaCalculadoraSueldos.aspx).</summary>
public class PayrollSalarySimulationLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string WorkerName { get; set; } = string.Empty;
    public string PeriodType { get; set; } = "MENSUAL";
    public int PeriodDays { get; set; } = 30;
    public decimal UmaValue { get; set; }
    public decimal AguinaldoDays { get; set; } = 15m;
    public decimal VacationDays { get; set; } = 12m;
    public decimal VacationBonusPercent { get; set; } = 25m;
    public decimal DailySalary { get; set; }
    public decimal IntegrationFactor { get; set; }
    public decimal IntegratedDailySalary { get; set; }
    public decimal GrossPeriodIncome { get; set; }
    public decimal WithheldIsrAmount { get; set; }
    public decimal ImssWorkerQuota { get; set; }
    public decimal NetPeriodIncome { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L925: Asignación y limpieza de centros de costos contables en recibos de nómina (brwNominaCentroCostosRecibo.aspx).</summary>
public class PayrollReceiptCostCenterAssignmentRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int ReceiptId { get; set; }
    public string PayrollNumber { get; set; } = string.Empty;
    public int PayrollCatalogId { get; set; }
    public int PeriodId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public decimal ReceiptNetAmount { get; set; }
    public int CostCenterId { get; set; }
    public string CostCenterCode { get; set; } = string.Empty;
    public string CostCenterName { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
