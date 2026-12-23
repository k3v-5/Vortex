using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// brwConfirmarRecepcion.aspx (L770) - Confirmación y autorización de recepción de artículos de almacén.
/// </summary>
public class WarehouseItemReceiptConfirmationRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalCost { get; set; }
    public string RequesterName { get; set; } = string.Empty;
    public string? RequesterEmail { get; set; }
    public string Destination { get; set; } = string.Empty;
    public string Status { get; set; } = "PENDIENTE";
    public string? AuthorizedBy { get; set; }
    public int? ConfirmedReceiverId { get; set; }
    public string? ConfirmedReceiverType { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwConfirmarRecepcionTaller.aspx (L771) - Confirmación de recepción de refacciones en taller con tipo de cambio DOF.
/// </summary>
public class WorkshopPartReceiptConfirmationRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int MaintenanceOrderId { get; set; }
    public int MaintenanceDetailId { get; set; }
    public int? AssignedWorkerId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal DofExchangeRateApplied { get; set; } = 1m;
    public bool IsDofRateApplied { get; set; }
    public string Status { get; set; } = "PENDIENTE";
    public string? AuthorizedBy { get; set; }
    public int? ConfirmedReceiverId { get; set; }
    public string? ConfirmedReceiverType { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwConfirmarTicketComedor.aspx (L772) - Confirmación de tickets de comedor por trabajador con validación fecha/hora.
/// </summary>
public class CafeteriaTicketConfirmationRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string TicketFolio { get; set; } = string.Empty;
    public string WorkerName { get; set; } = string.Empty;
    public DateTime TicketDateUtc { get; set; } = DateTime.UtcNow;
    public decimal MealAmount { get; set; }
    public bool IsConfirmed { get; set; }
    public DateTime? ConfirmedDateTimeUtc { get; set; }
    public string? ConfirmedBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwConfirmarTraspasoAlmacen.aspx (L773) - Confirmación y cancelación de traspasos entre almacenes.
/// </summary>
public class InterWarehouseTransferConfirmationRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string TransferFolio { get; set; } = string.Empty;
    public int SourceWarehouseId { get; set; }
    public int DestinationWarehouseId { get; set; }
    public string DestinationWarehouseName { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal SentQuantity { get; set; }
    public decimal ConfirmedQuantity { get; set; }
    public DateTime TransferDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ConfirmedDateUtc { get; set; }
    public string Status { get; set; } = "PENDIENTE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwConfirmarTraspasosCargasAutoconsumoEntreAlmacen.aspx (L774) - Confirmación y rechazo de traspasos de combustible autoconsumo.
/// </summary>
public class SelfConsumptionFuelTransferRequestRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string RequestFolio { get; set; } = string.Empty;
    public int SourceWarehouseId { get; set; }
    public int DestinationWarehouseId { get; set; }
    public string DestinationWarehouseName { get; set; } = string.Empty;
    public decimal RequestedLiters { get; set; }
    public decimal ConfirmedLiters { get; set; }
    public DateTime RequestDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ConfirmedDateUtc { get; set; }
    public string Status { get; set; } = "PENDIENTE";
    public string? ProcessedBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwcontabilidadelectronica_balanza.aspx (L775) - Balanza de comprobación de contabilidad electrónica SAT.
/// </summary>
public class ElectronicAccountingTrialBalanceLineRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int PeriodId { get; set; }
    public int FiscalYear { get; set; }
    public int FiscalMonth { get; set; }
    public string CompanyRfc { get; set; } = string.Empty;
    public string SendType { get; set; } = "N";
    public string AccountNumber { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public string? SatGroupingCode { get; set; }
    public int AccountLevel { get; set; } = 1;
    public decimal InitialBalance { get; set; }
    public decimal DebitAmount { get; set; }
    public decimal CreditAmount { get; set; }
    public decimal FinalBalance { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
