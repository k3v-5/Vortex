using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L818: brwDocumentarViajesPagoPropietario.aspx
public record OwnerPayTripDispatchOrderLegacyDto(
    int Id,
    int CompanyId,
    int OrderId,
    int? TeamId,
    int? OperatorId,
    string UnitNumber,
    bool UnitInWorkshop,
    bool OperatorInTransit,
    bool UnitInTransit,
    bool TrailerInTransit,
    string OrderStatus,
    int? AssignmentId,
    string? CartaPorteFolio,
    string? AssignmentFolio);

public record UpsertOwnerPayDispatchOrderLegacyRequest(
    int CompanyId,
    int OrderId,
    int? TeamId,
    int? OperatorId,
    string UnitNumber,
    bool UnitInWorkshop,
    bool OperatorInTransit,
    bool UnitInTransit,
    bool TrailerInTransit,
    bool ValidateLicenseExpiration,
    DateTime? DriverLicenseExpirationUtc,
    bool HasExpiredDocuments,
    string? LinkedBaseError,
    string User);

public record ExecuteOwnerPayTripDispatchLegacyRequest(
    int CompanyId,
    int OrderId,
    DateTime TripStartDateUtc,
    DateTime TripEndDateUtc,
    string User);

public record ClearOwnerDispatchComponentLegacyRequest(
    int CompanyId,
    int OrderId,
    string Component,
    string User);

// L819: brwDocumentosAdjuntos.aspx
public record TripAttachmentDossierLegacyDto(
    int Id,
    int CompanyId,
    string DossierFolio,
    string TripFolio,
    string ClientName,
    string DriverName,
    string TractorNumber,
    string AttachmentTypeCode,
    string AttachmentTypeName,
    string? EmployeeSubType,
    int UploadedDocumentsCount,
    int ValidatedDocumentsCount,
    bool IsReleasedForBilling,
    string Status,
    string? DocumentNotes);

public record UpsertTripAttachmentDossierLegacyRequest(
    int CompanyId,
    string DossierFolio,
    string TripFolio,
    string ClientName,
    string DriverName,
    string TractorNumber,
    string AttachmentTypeCode,
    string AttachmentTypeName,
    string? EmployeeSubType,
    int UploadedDocumentsCount,
    int ValidatedDocumentsCount,
    bool IsReleasedForBilling,
    string Status,
    string? DocumentNotes,
    string User);

// L820: brwDocumentosDespacho.aspx
public record TripDispatchDocumentPacketLegacyDto(
    int Id,
    int CompanyId,
    string DispatchFolio,
    int OrderId,
    int? CartaPorteId,
    string DocumentCode,
    string DocumentName,
    string DocumentType,
    string? ClientGroupName,
    string? VehicleVin,
    bool IsMandatory,
    bool IsApproved,
    string? VerifiedByUser,
    DateTime? VerificationDateUtc,
    string? ApiFilesToken);

public record UpsertTripDispatchDocumentPacketLegacyRequest(
    int CompanyId,
    string DispatchFolio,
    int OrderId,
    int? CartaPorteId,
    string DocumentCode,
    string DocumentName,
    string DocumentType,
    string? ClientGroupName,
    string? VehicleVin,
    bool IsMandatory,
    string? ApiFilesToken,
    string User);

public record ApproveDispatchDocumentPacketLegacyRequest(
    int CompanyId,
    string DispatchFolio,
    string DocumentCode,
    string User);

// L821: brwdotacionesoperadores.aspx
public record OperatorUniformEndowmentLegacyDto(
    int Id,
    int CompanyId,
    string EndowmentFolio,
    string OperatorEmployeeNumber,
    string OperatorName,
    string ItemCode,
    string ItemDescription,
    string SizeCode,
    int QuantityDelivered,
    decimal UnitCostAmount,
    decimal TotalCostAmount,
    DateTime DeliveredAtUtc,
    string EndowmentStatus);

public record OperatorUniformEndowmentSummaryLegacyDto(
    int TotalRecords,
    int TotalQuantityDelivered,
    decimal TotalCostAmount,
    IReadOnlyList<OperatorUniformEndowmentLegacyDto> Items);

public record UpsertOperatorUniformEndowmentLegacyRequest(
    int CompanyId,
    string EndowmentFolio,
    string OperatorEmployeeNumber,
    string OperatorName,
    string ItemCode,
    string ItemDescription,
    string SizeCode,
    int QuantityDelivered,
    decimal UnitCostAmount,
    DateTime DeliveredAtUtc,
    string EndowmentStatus,
    string User);

// L822 & L823: BrwECMHistorial.aspx & BrwECMHistorial_V2.aspx
public record EcmPositionHistoryRowLegacyDto(
    int Id,
    int CompanyId,
    string HistoryVersion,
    string UnitCode,
    DateTime RecordedAtUtc,
    bool IgnitionOn,
    decimal SpeedKmh,
    bool IsStopped,
    decimal OdometerKm,
    decimal CumulativeDieselLiters,
    decimal LoadedEfficiencyKmpl,
    decimal EmptyEfficiencyKmpl,
    decimal Latitude,
    decimal Longitude);

public record EcmHistoryReportLegacyDto(
    string UnitCode,
    string HistoryVersion,
    int PositionCount,
    decimal RouteOdometerKm,
    decimal HaversineDistanceKm,
    decimal DieselConsumedLiters,
    decimal CalculatedEfficiencyKmpl,
    decimal AvgLoadedEfficiencyKmpl,
    decimal AvgEmptyEfficiencyKmpl,
    IReadOnlyList<EcmPositionHistoryRowLegacyDto> Positions);

public record RecordEcmHistoryPositionLegacyRequest(
    int CompanyId,
    string HistoryVersion,
    string UnitCode,
    DateTime RecordedAtUtc,
    bool IgnitionOn,
    decimal SpeedKmh,
    bool IsStopped,
    decimal OdometerKm,
    decimal CumulativeDieselLiters,
    decimal LoadedEfficiencyKmpl,
    decimal EmptyEfficiencyKmpl,
    decimal Latitude,
    decimal Longitude,
    string User);
