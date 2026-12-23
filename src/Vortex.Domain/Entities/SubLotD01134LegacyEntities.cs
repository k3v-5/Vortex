// —————————————————————————————————————————————————————————————————————————————
// <copyright file="SubLotD01134LegacyEntities.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using System;

namespace Vortex.Domain.Entities
{
    /// <summary>
    /// Resumen operacional de bitácora de viaje, tramos y casetas (L686: brwBitacoraInfo.aspx).
    /// </summary>
    public class TripMasterLogOperationalSummaryRecord
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int TripId { get; set; }
        public string TripFolio { get; set; } = string.Empty;
        public int? BusinessUnitId { get; set; }
        public string? BusinessUnitName { get; set; }
        public int? RouteId { get; set; }
        public string? RouteName { get; set; }
        public string? OriginLocation { get; set; }
        public string? DestinationLocation { get; set; }
        public string? FinalSectionId { get; set; }
        public decimal EmptyDistanceKm { get; set; }
        public decimal LoadedDistanceKm { get; set; }
        public decimal TotalTollCost { get; set; }
        public string? ContainerSize { get; set; }
        public string? AssignmentStatus { get; set; }
        public string? SpecialConsiderations { get; set; }
        public string? OperatorObservations { get; set; }
        public string? OperationsObservations { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

    /// <summary>
    /// Conversión y asignación de prebitácoras a bitácora definitiva (L687: brwBitacoraMaster.aspx).
    /// </summary>
    public class TripMasterPreLogConversionRecord
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int PreTripId { get; set; }
        public string PreTripFolio { get; set; } = string.Empty;
        public int? ConvertedTripId { get; set; }
        public string? ConvertedTripFolio { get; set; }
        public int? TeamId { get; set; }
        public DateTime? ScheduledDepartureUtc { get; set; }
        public DateTime? ScheduledArrivalUtc { get; set; }
        public int? AlternateRouteId { get; set; }
        public bool IsFullCarHauler { get; set; }
        public decimal RecalculatedExpensesAmount { get; set; }
        public decimal RecalculatedAdvancesAmount { get; set; }
        public string ConversionStatus { get; set; } = "PENDIENTE";
        public string? CancellationReason { get; set; }
        public string? ConversionNotes { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

    /// <summary>
    /// Asignación y despacho operativo de equipos, operadores y amarres (L688: brwBitacorasDespacho.aspx).
    /// </summary>
    public class TripDispatchEquipmentAssignmentRecord
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int TripId { get; set; }
        public string TripFolio { get; set; } = string.Empty;
        public int? TractorUnitId { get; set; }
        public string? TractorUnitNumber { get; set; }
        public int? DollyId { get; set; }
        public string? DollyNumber { get; set; }
        public int? Trailer1Id { get; set; }
        public string? Trailer1Number { get; set; }
        public int? Trailer2Id { get; set; }
        public string? Trailer2Number { get; set; }
        public int? LeadOperatorId { get; set; }
        public string? LeadOperatorName { get; set; }
        public int? ReliefOperatorId { get; set; }
        public string? ReliefOperatorName { get; set; }
        public bool HasLashingManeuver { get; set; }
        public bool HasAccessoryDelivery { get; set; }
        public string? FuelVoucherFolio { get; set; }
        public bool WorkshopAppointmentVerified { get; set; }
        public string DispatchStatus { get; set; } = "PROGRAMADO";
        public DateTime? DispatchedAtUtc { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

    /// <summary>
    /// Notificación de distribución y validación de timbrado fiscal en despacho avanzado (L689: brwBitacorasDespacho_v2.aspx).
    /// </summary>
    public class TripDispatchStampingNotificationRecord
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int TripId { get; set; }
        public string TripFolio { get; set; } = string.Empty;
        public int? CartaPorteDocumentId { get; set; }
        public bool RequiresElectronicStamping { get; set; }
        public string StampingStatus { get; set; } = "PENDIENTE";
        public string? FiscalUuid { get; set; }
        public string? DistributionCenterName { get; set; }
        public string? DistributionCenterEmail { get; set; }
        public string NotificationStatus { get; set; } = "PENDIENTE";
        public DateTime? NotificationSentAtUtc { get; set; }
        public string? NotificationSentBy { get; set; }
        public string? NotificationErrorDetails { get; set; }
        public bool PdfAttached { get; set; }
        public bool XmlAttached { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

    /// <summary>
    /// Conciliación y auditoría de contadores/odómetros de viaje y distancias recorridas (L690: brwBitacorasyKilometrosRecorridos.aspx).
    /// </summary>
    public class TripDistanceOdometerAuditRecord
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int TripId { get; set; }
        public string TripFolio { get; set; } = string.Empty;
        public string UnitNumber { get; set; } = string.Empty;
        public decimal InitialHubOdometerKm { get; set; }
        public decimal FinalHubOdometerKm { get; set; }
        public decimal HubDistanceKm { get; set; }
        public decimal GpsDistanceKm { get; set; }
        public decimal EcmDistanceKm { get; set; }
        public decimal ToleranceThresholdKm { get; set; }
        public decimal VarianceKm { get; set; }
        public bool IsDiscrepancyFlagged { get; set; }
        public string AuditStatus { get; set; } = "PENDIENTE";
        public string? AuditNotes { get; set; }
        public DateTime? AuditedAtUtc { get; set; }
        public string? AuditedBy { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

    /// <summary>
    /// Cálculo y retención anual de cuotas de seguridad social IMSS para operadores (L691: brwCalculoDeduccionSeguroSocialAnualOperador.aspx).
    /// </summary>
    public class OperatorAnnualImssDeductionRecord
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int FiscalYear { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string Nss { get; set; } = string.Empty;
        public string Curp { get; set; } = string.Empty;
        public string Rfc { get; set; } = string.Empty;
        public decimal DailyIntegratedSalary { get; set; }
        public decimal TotalAnnualGrossWages { get; set; }
        public decimal ImssEmployeeCalculatedDeduction { get; set; }
        public decimal ImssEmployeeRetainedAmount { get; set; }
        public decimal ImssEmployerContributionAmount { get; set; }
        public decimal DeductionDifferenceAdjustment { get; set; }
        public string SettlementStatus { get; set; } = "CALCULADO";
        public string? SettlementNotes { get; set; }
        public DateTime CalculatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CalculatedBy { get; set; } = "SYSTEM";

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }
}
