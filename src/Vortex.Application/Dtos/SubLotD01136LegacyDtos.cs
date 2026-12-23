using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ============================================================================
// L698 - brwCancelacionCFDI_v2.aspx: Cancelación CFDI 4.0 Avanzada
// ============================================================================
public record InvoiceCancellationV2ItemLegacyDto(
    int Id,
    int CompanyId,
    int InvoiceId,
    string Folio,
    string Series,
    string FiscalUuid,
    int? SubstituteInvoiceId,
    string? SubstituteFolio,
    string? SubstituteUuid,
    string CancellationReasonCode,
    decimal TotalAmount,
    string Status,
    string? SatResponseCode,
    DateTime? SatCancellationDate,
    string? Notes,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record RequestInvoiceCancellationV2LegacyRequest(
    int InvoiceId,
    int CompanyId,
    string Folio,
    string Series,
    string FiscalUuid,
    string CancellationReasonCode,
    int? SubstituteInvoiceId,
    string? SubstituteFolio,
    string? SubstituteUuid,
    decimal TotalAmount,
    string? Notes,
    string User);

public record LinkOrdersToSubstituteInvoiceLegacyRequest(
    int CompanyId,
    int OriginalInvoiceId,
    int SubstituteInvoiceId,
    string SubstituteFolio,
    string? SubstituteUuid,
    string User);

public record RecalculateCancellationTripAmountsRequest(
    int CompanyId,
    int InvoiceId,
    string User);

// ============================================================================
// L699 - brwcargadearchivosmetadata.aspx: Bóveda de Archivos Metadatos SAT
// ============================================================================
public record FileMetadataVaultItemLegacyDto(
    int Id,
    int CompanyId,
    string FileName,
    string OriginalFileName,
    string FileExtension,
    string ContentType,
    long FileSizeBytes,
    string ChecksumSha256,
    string VaultStoragePath,
    string Category,
    string Status,
    string? Notes,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record UploadFileMetadataVaultLegacyRequest(
    int CompanyId,
    string FileName,
    string OriginalFileName,
    string FileExtension,
    string ContentType,
    long FileSizeBytes,
    string ChecksumSha256,
    string VaultStoragePath,
    string Category,
    string? Notes,
    string User);

public record DeleteFileMetadataVaultLegacyRequest(
    int Id,
    int CompanyId,
    string Justification,
    string User);

// ============================================================================
// L700 - brwcargasdiesel.aspx: Control y Registro de Despacho de Diesel
// ============================================================================
public record FuelDieselDispatchItemLegacyDto(
    int Id,
    int CompanyId,
    DateTime DispatchDate,
    string UnitCode,
    string DriverName,
    string StationName,
    int? WarehouseId,
    decimal VolumeLiters,
    decimal UnitPrice,
    decimal TotalCost,
    decimal OdometerReading,
    string FuelType,
    string Status,
    string? Notes,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record SaveFuelDieselDispatchLegacyRequest(
    int Id,
    int CompanyId,
    DateTime DispatchDate,
    string UnitCode,
    string DriverName,
    string StationName,
    int? WarehouseId,
    decimal VolumeLiters,
    decimal UnitPrice,
    decimal OdometerReading,
    string FuelType,
    string? Notes,
    string User);

public record CancelFuelDieselDispatchLegacyRequest(
    int Id,
    int CompanyId,
    string CancellationReason,
    string User);

// ============================================================================
// L701 - brwCargasDieselALiquidar.aspx: Cargas Diesel a Liquidar
// ============================================================================
public record FuelDieselSettlementPendingItemLegacyDto(
    int Id,
    int CompanyId,
    int FuelChargeId,
    DateTime ChargeDate,
    string UnitCode,
    int? DriverId,
    string DriverName,
    string? TripFolio,
    string? SettlementFolio,
    decimal VolumeLiters,
    decimal TotalAmount,
    string SettlementStatus,
    DateTime? SettleActionDate,
    string? SettleUser,
    string? Notes,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record ExecuteFuelDieselSettlementBatchLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> FuelChargeIds,
    int ActionCode, // 1: Liquidar, 2: Quitar liquidación
    string? SettlementFolio,
    string User);

// ============================================================================
// L702 - brwCargasDieselMaster.aspx: Control Maestro de Diesel y ECM
// ============================================================================
public record FuelDieselMasterItemLegacyDto(
    int Id,
    int CompanyId,
    DateTime ChargeDate,
    int? UnitId,
    string UnitCode,
    int? DriverId,
    string DriverName,
    int? TripLogId,
    string? TripLogFolio,
    int? SettlementId,
    int? WarehouseId,
    int? FuelSupplierId,
    string? ExternalTicketFolio,
    decimal LitersPump,
    decimal LitersEcm,
    decimal TotalAmount,
    decimal OdometerStart,
    decimal OdometerEnd,
    decimal EfficiencyKmPerLiter,
    string EcmDownloadSyncStatus,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record SaveFuelDieselMasterLegacyRequest(
    int Id,
    int CompanyId,
    DateTime ChargeDate,
    int? UnitId,
    string UnitCode,
    int? DriverId,
    string DriverName,
    int? TripLogId,
    string? TripLogFolio,
    int? SettlementId,
    int? WarehouseId,
    int? FuelSupplierId,
    string? ExternalTicketFolio,
    decimal LitersPump,
    decimal LitersEcm,
    decimal TotalAmount,
    decimal OdometerStart,
    decimal OdometerEnd,
    string EcmDownloadSyncStatus,
    string User);

public record DeleteFuelDieselMasterLegacyRequest(
    int Id,
    int CompanyId,
    string Justification,
    string User);

// ============================================================================
// L703 - brwCartaPorteCancela.aspx: Cancelación de Carta Porte SAT
// ============================================================================
public record CartaPorteCancellationItemLegacyDto(
    int Id,
    int CompanyId,
    int CartaPorteId,
    string UnitCode,
    string DriverName,
    string InvoiceFolio,
    string FiscalUuid,
    DateTime RequestDate,
    string CancellationReasonSat,
    string? SubstituteUuid,
    string? SatStatusCode,
    string? SatStatusMessage,
    string CancellationStatus,
    int? RegeneratedCartaPorteId,
    string? Notes,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record RequestCartaPorteCancellationLegacyRequest(
    int CartaPorteId,
    int CompanyId,
    string UnitCode,
    string DriverName,
    string InvoiceFolio,
    string FiscalUuid,
    string CancellationReasonSat,
    string? SubstituteUuid,
    string? Notes,
    string User);

public record RegenerateCartaPorteBatchLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> CartaPorteIds,
    string User);
