// —————————————————————————————————————————————————————————————————————————————
// <copyright file="SubLotD01134LegacyDtos.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using System;

namespace Vortex.Application.Dtos
{
    // =========================================================================
    // L686: brwBitacoraInfo.aspx
    // =========================================================================

    public record TripMasterLogOperationalSummaryDto(
        int Id,
        int CompanyId,
        int TripId,
        string TripFolio,
        int? BusinessUnitId,
        string? BusinessUnitName,
        int? RouteId,
        string? RouteName,
        string? OriginLocation,
        string? DestinationLocation,
        string? FinalSectionId,
        decimal EmptyDistanceKm,
        decimal LoadedDistanceKm,
        decimal TotalTollCost,
        string? ContainerSize,
        string? AssignmentStatus,
        string? SpecialConsiderations,
        string? OperatorObservations,
        string? OperationsObservations,
        DateTime CreatedAtUtc
    );

    public record TripMasterLogFilterRequest(
        int CompanyId,
        int? TripId = null,
        string? TripFolio = null,
        int? BusinessUnitId = null,
        int? RouteId = null
    );

    public record SaveTripMasterLogOperationalSummaryRequest(
        int CompanyId,
        int TripId,
        string TripFolio,
        int? BusinessUnitId,
        string? BusinessUnitName,
        int? RouteId,
        string? RouteName,
        string? OriginLocation,
        string? DestinationLocation,
        string? FinalSectionId,
        decimal EmptyDistanceKm,
        decimal LoadedDistanceKm,
        decimal TotalTollCost,
        string? ContainerSize,
        string? AssignmentStatus,
        string? SpecialConsiderations,
        string? OperatorObservations,
        string? OperationsObservations
    );

    // =========================================================================
    // L687: brwBitacoraMaster.aspx
    // =========================================================================

    public record TripMasterPreLogConversionDto(
        int Id,
        int CompanyId,
        int PreTripId,
        string PreTripFolio,
        int? ConvertedTripId,
        string? ConvertedTripFolio,
        int? TeamId,
        DateTime? ScheduledDepartureUtc,
        DateTime? ScheduledArrivalUtc,
        int? AlternateRouteId,
        bool IsFullCarHauler,
        decimal RecalculatedExpensesAmount,
        decimal RecalculatedAdvancesAmount,
        string ConversionStatus,
        string? CancellationReason,
        string? ConversionNotes,
        DateTime CreatedAtUtc
    );

    public record TripMasterPreLogFilterRequest(
        int CompanyId,
        int? PreTripId = null,
        string? ConversionStatus = null
    );

    public record ConvertPreLogToBitacoraRequest(
        int CompanyId,
        int PreTripId,
        string PreTripFolio,
        int ConvertedTripId,
        string ConvertedTripFolio,
        int? TeamId = null,
        DateTime? ScheduledDepartureUtc = null,
        DateTime? ScheduledArrivalUtc = null,
        int? AlternateRouteId = null,
        bool IsFullCarHauler = false,
        decimal RecalculatedExpensesAmount = 0m,
        decimal RecalculatedAdvancesAmount = 0m,
        string? ConversionNotes = null
    );

    public record CancelPreLogRequest(
        int CompanyId,
        int PreTripId,
        string CancellationReason
    );

    // =========================================================================
    // L688: brwBitacorasDespacho.aspx
    // =========================================================================

    public record TripDispatchEquipmentAssignmentDto(
        int Id,
        int CompanyId,
        int TripId,
        string TripFolio,
        int? TractorUnitId,
        string? TractorUnitNumber,
        int? DollyId,
        string? DollyNumber,
        int? Trailer1Id,
        string? Trailer1Number,
        int? Trailer2Id,
        string? Trailer2Number,
        int? LeadOperatorId,
        string? LeadOperatorName,
        int? ReliefOperatorId,
        string? ReliefOperatorName,
        bool HasLashingManeuver,
        bool HasAccessoryDelivery,
        string? FuelVoucherFolio,
        bool WorkshopAppointmentVerified,
        string DispatchStatus,
        DateTime? DispatchedAtUtc,
        DateTime CreatedAtUtc
    );

    public record TripDispatchEquipmentFilterRequest(
        int CompanyId,
        int? TripId = null,
        string? TripFolio = null,
        string? DispatchStatus = null
    );

    public record AssignDispatchEquipmentRequest(
        int CompanyId,
        int TripId,
        string TripFolio,
        int? TractorUnitId = null,
        string? TractorUnitNumber = null,
        int? DollyId = null,
        string? DollyNumber = null,
        int? Trailer1Id = null,
        string? Trailer1Number = null,
        int? Trailer2Id = null,
        string? Trailer2Number = null,
        int? LeadOperatorId = null,
        string? LeadOperatorName = null,
        int? ReliefOperatorId = null,
        string? ReliefOperatorName = null,
        bool HasLashingManeuver = false,
        bool HasAccessoryDelivery = false,
        string? FuelVoucherFolio = null,
        bool WorkshopAppointmentVerified = false
    );

    public record ConfirmDispatchDepartureRequest(
        int CompanyId,
        int TripId
    );

    public record CancelDispatchDepartureRequest(
        int CompanyId,
        int TripId,
        string Reason
    );

    // =========================================================================
    // L689: brwBitacorasDespacho_v2.aspx
    // =========================================================================

    public record TripDispatchStampingNotificationDto(
        int Id,
        int CompanyId,
        int TripId,
        string TripFolio,
        int? CartaPorteDocumentId,
        bool RequiresElectronicStamping,
        string StampingStatus,
        string? FiscalUuid,
        string? DistributionCenterName,
        string? DistributionCenterEmail,
        string NotificationStatus,
        DateTime? NotificationSentAtUtc,
        string? NotificationSentBy,
        string? NotificationErrorDetails,
        bool PdfAttached,
        bool XmlAttached,
        DateTime CreatedAtUtc
    );

    public record TripDispatchStampingFilterRequest(
        int CompanyId,
        int? TripId = null,
        string? StampingStatus = null,
        string? NotificationStatus = null
    );

    public record UpdateStampingNotificationStatusRequest(
        int CompanyId,
        int TripId,
        string TripFolio,
        int? CartaPorteDocumentId = null,
        bool RequiresElectronicStamping = true,
        string StampingStatus = "TIMBRADO",
        string? FiscalUuid = null,
        string? DistributionCenterName = null,
        string? DistributionCenterEmail = null
    );

    public record SendDistributionEmailNotificationRequest(
        int CompanyId,
        int TripId,
        string DistributionCenterEmail,
        string DistributionCenterName,
        bool AttachPdf = true,
        bool AttachXml = true
    );

    // =========================================================================
    // L690: brwBitacorasyKilometrosRecorridos.aspx
    // =========================================================================

    public record TripDistanceOdometerAuditDto(
        int Id,
        int CompanyId,
        int TripId,
        string TripFolio,
        string UnitNumber,
        decimal InitialHubOdometerKm,
        decimal FinalHubOdometerKm,
        decimal HubDistanceKm,
        decimal GpsDistanceKm,
        decimal EcmDistanceKm,
        decimal ToleranceThresholdKm,
        decimal VarianceKm,
        bool IsDiscrepancyFlagged,
        string AuditStatus,
        string? AuditNotes,
        DateTime? AuditedAtUtc,
        string? AuditedBy,
        DateTime CreatedAtUtc
    );

    public record TripDistanceOdometerFilterRequest(
        int CompanyId,
        int? TripId = null,
        string? UnitNumber = null,
        string? AuditStatus = null
    );

    public record RecordTripOdometerAuditRequest(
        int CompanyId,
        int TripId,
        string TripFolio,
        string UnitNumber,
        decimal InitialHubOdometerKm,
        decimal FinalHubOdometerKm,
        decimal GpsDistanceKm,
        decimal EcmDistanceKm,
        decimal ToleranceThresholdKm = 15.0m,
        string? AuditNotes = null
    );

    public record ReconcileTripOdometerAuditRequest(
        int CompanyId,
        int AuditRecordId,
        string AuditStatus,
        string? AuditNotes = null
    );

    // =========================================================================
    // L691: brwCalculoDeduccionSeguroSocialAnualOperador.aspx
    // =========================================================================

    public record OperatorAnnualImssDeductionDto(
        int Id,
        int CompanyId,
        int FiscalYear,
        int EmployeeId,
        string EmployeeCode,
        string EmployeeName,
        string Nss,
        string Curp,
        string Rfc,
        decimal DailyIntegratedSalary,
        decimal TotalAnnualGrossWages,
        decimal ImssEmployeeCalculatedDeduction,
        decimal ImssEmployeeRetainedAmount,
        decimal ImssEmployerContributionAmount,
        decimal DeductionDifferenceAdjustment,
        string SettlementStatus,
        string? SettlementNotes,
        DateTime CalculatedAtUtc,
        string CalculatedBy
    );

    public record OperatorAnnualImssFilterRequest(
        int CompanyId,
        int? FiscalYear = null,
        int? EmployeeId = null,
        string? SettlementStatus = null
    );

    public record CalculateOperatorAnnualImssDeductionRequest(
        int CompanyId,
        int FiscalYear,
        int EmployeeId,
        string EmployeeCode,
        string EmployeeName,
        string Nss,
        string Curp,
        string Rfc,
        decimal DailyIntegratedSalary,
        decimal TotalAnnualGrossWages,
        decimal ImssEmployeeRetainedAmount,
        string? SettlementNotes = null
    );

    public record ApplyOperatorAnnualImssSettlementRequest(
        int CompanyId,
        int RecordId,
        string SettlementStatus,
        string? SettlementNotes = null
    );
}
