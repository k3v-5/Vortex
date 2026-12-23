using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Control de cumplimiento pre-despacho, vigencias, morosidad, viajes consolidados v6 y reembarques (brwPedidosPendientesAsignar_v3..v6, Despacho).
/// </summary>
public class DispatchComplianceOrderLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string OrderFolio { get; set; } = string.Empty;
    public int ClientId { get; set; }
    public bool IsDelinquentClient { get; set; }
    public bool RequiresUsaInvoiceBeforeDispatch { get; set; }
    public bool HasUsaInvoice { get; set; }
    public string WorkerDocsStatus { get; set; } = "VIGENTE";
    public bool UnitDocsExpired { get; set; }
    public bool UnitMissingInciso { get; set; }
    public bool MissingBookingRef { get; set; }
    public bool UnitPreventiveOverdue { get; set; }
    public bool OperatorMissingBaseLink { get; set; }
    public int PriorTripMissingDocsCount { get; set; }
    public bool SkipTimbradoOnDispatch { get; set; }
    public int? ConsolidatedTripId { get; set; }
    public string Operator1Name { get; set; } = string.Empty;
    public string Operator2Name { get; set; } = string.Empty;
    public string Trailer1Ref { get; set; } = string.Empty;
    public string DispatchStatus { get; set; } = "PENDIENTE";
    public DateTime? ReembarqueInheritedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Asignación logística a permisionarios, validación SUAT/Carta Instrucciones y fechas carga/descarga (brwPedidosPendientesAsignarPermisionarios.aspx).
/// </summary>
public class CarrierPermitDispatchLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string OrderFolio { get; set; } = string.Empty;
    public int CarrierBeneficiaryId { get; set; }
    public string CarrierName { get; set; } = string.Empty;
    public bool HasRoutes { get; set; } = true;
    public bool AllowUndefinedDates { get; set; }
    public DateTime PickupDateUtc { get; set; } = DateTime.UtcNow.Date;
    public DateTime UnloadDateUtc { get; set; } = DateTime.UtcNow.Date.AddDays(1);
    public string PurchaseOrderRef { get; set; } = string.Empty;
    public string InstructionLetterFolio { get; set; } = string.Empty;
    public int? CarrierUnitAssignedId { get; set; }
    public bool CarrierXmlAttached { get; set; }
    public string InstructionStatus { get; set; } = "PENDIENTE";
    public int? AssignmentId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
