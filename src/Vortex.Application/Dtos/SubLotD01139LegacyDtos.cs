using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ============================================================================
// L716 - brwcertificacionnom068remolques.aspx: Certificación NOM-068 Remolques
// ============================================================================
public record TrailerNom068InspectionCertificateItemLegacyDto(
    int Id,
    int CompanyId,
    string CertificateFolio,
    string TrailerNumber,
    string TrailerVin,
    string Plates,
    DateTime InspectionDateUtc,
    DateTime ExpirationDateUtc,
    bool IsExpired,
    string AuthorizedInspectionUnit,
    string TechnicianLicense,
    string StickerNumber,
    decimal BrakesScore,
    decimal SuspensionScore,
    decimal TiresScore,
    decimal LightsAndElectricalScore,
    bool IsApproved,
    string? CertificatePdfPath,
    string? Observations,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record SaveTrailerNom068InspectionCertificateLegacyRequest(
    int Id,
    int CompanyId,
    string TrailerNumber,
    string TrailerVin,
    string Plates,
    string AuthorizedInspectionUnit,
    string TechnicianLicense,
    string StickerNumber,
    decimal BrakesScore,
    decimal SuspensionScore,
    decimal TiresScore,
    decimal LightsAndElectricalScore,
    string? CertificatePdfPath,
    string? Observations,
    string User);

// ============================================================================
// L717 - brwcertificadospreenfriado.aspx: Certificados Pre-Enfriado en Patio
// ============================================================================
public record YardPreCoolingCertificateItemLegacyDto(
    int Id,
    int CompanyId,
    string CertificateFolio,
    string TrailerEconomicNumber,
    string ReeferEquipmentCode,
    string InspectionYardLocation,
    DateTime InspectionDateUtc,
    decimal AmbientTemperatureCelsius,
    decimal InitialBoxTemperatureCelsius,
    decimal TargetPreCoolTemperatureCelsius,
    decimal FinalPreCoolTemperatureCelsius,
    int PreCoolingDurationMinutes,
    bool AreDoorSealsIntact,
    bool IsInspectionApproved,
    string InspectorFullName,
    string? Observations,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record SaveYardPreCoolingCertificateLegacyRequest(
    int Id,
    int CompanyId,
    string TrailerEconomicNumber,
    string ReeferEquipmentCode,
    string InspectionYardLocation,
    decimal AmbientTemperatureCelsius,
    decimal InitialBoxTemperatureCelsius,
    decimal TargetPreCoolTemperatureCelsius,
    decimal FinalPreCoolTemperatureCelsius,
    int PreCoolingDurationMinutes,
    bool AreDoorSealsIntact,
    string InspectorFullName,
    string? Observations,
    string User);

// ============================================================================
// L718 - brwCFDIEmitidos.aspx: Reporte Contadores CFDIs Emitidos
// ============================================================================
public record IssuedCfdiCounterReportFilterLegacyRequest(
    int CompanyId,
    DateTime? StartDateUtc = null,
    DateTime? EndDateUtc = null,
    string? Status = null,
    string? DocumentType = null,
    int? InvoiceId = null,
    int? CustomerId = null,
    string? Folio = null,
    string? Series = null,
    string? FiscalUuid = null,
    string? CustomerName = null);

public record IssuedCfdiCounterReportItemLegacyDto(
    int Id,
    int CompanyId,
    int InvoiceId,
    int CustomerId,
    string Series,
    string Folio,
    string FiscalUuid,
    string CustomerName,
    string IssuerRfc,
    string ReceiverRfc,
    string DocumentType,
    DateTime IssuedDateUtc,
    DateTime? StampedDateUtc,
    string CurrencyCode,
    decimal ExchangeRate,
    decimal SubtotalAmount,
    decimal IvaAmount,
    decimal IvaRetainedAmount,
    decimal NetAmount,
    decimal SubtotalUnifiedMxn,
    decimal IvaUnifiedMxn,
    decimal NetUnifiedMxn,
    string Status,
    string RowColor);

public record IssuedCfdiCounterReportResultLegacyDto(
    IReadOnlyList<IssuedCfdiCounterReportItemLegacyDto> Items,
    decimal TotalSubtotal,
    decimal TotalIva,
    decimal TotalIvaRetained,
    decimal TotalNet);

// ============================================================================
// L719 - brwchecklistdesigner.aspx: Diseñador Paramétrico de Checklists
// ============================================================================
public record DynamicChecklistTemplateItemLegacyDto(
    int Id,
    int CompanyId,
    string Name,
    string? Description,
    string ElementsJson,
    int VersionNumber,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record SaveDynamicChecklistTemplateLegacyRequest(
    int Id,
    int CompanyId,
    string Name,
    string? Description,
    string ElementsJson,
    string User);

public record DeleteDynamicChecklistTemplateLegacyRequest(
    int CompanyId,
    int Id,
    string User);

// ============================================================================
// L720 - brwchecklistmanager.aspx: Bandeja Central y Ejecución de Checklists
// ============================================================================
public record DynamicChecklistCompletionItemLegacyDto(
    int Id,
    int CompanyId,
    int ChecklistTemplateId,
    string Title,
    string CompletedDataJson,
    string RenderedHtml,
    string CompletedByUser,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record SaveDynamicChecklistCompletionLegacyRequest(
    int Id,
    int CompanyId,
    int ChecklistTemplateId,
    string Title,
    string CompletedDataJson,
    string User);

public record DeleteDynamicChecklistCompletionLegacyRequest(
    int CompanyId,
    int Id,
    string User);

// ============================================================================
// L721 - brwcitasmuelledock.aspx: Gestión de Citas de Muelle y Descarga
// ============================================================================
public record YardDockAppointmentItemLegacyDto(
    int Id,
    int CompanyId,
    string Folio,
    string YardName,
    string AppointmentType,
    DateTime ScheduledStartUtc,
    DateTime ScheduledEndUtc,
    string AssignedDockDoor,
    string VehiclePlates,
    string DriverName,
    string? CargoDescription,
    int PalletsOrPackagesCount,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record SaveYardDockAppointmentLegacyRequest(
    int Id,
    int CompanyId,
    string YardName,
    string AppointmentType,
    DateTime ScheduledStartUtc,
    DateTime ScheduledEndUtc,
    string AssignedDockDoor,
    string VehiclePlates,
    string DriverName,
    string? CargoDescription,
    int PalletsOrPackagesCount,
    string User);

public record UpdateYardDockAppointmentStatusLegacyRequest(
    int CompanyId,
    int Id,
    string NewStatus,
    string User);
