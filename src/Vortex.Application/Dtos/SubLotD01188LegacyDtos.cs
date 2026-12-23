using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L1010: brwPTUReporteTimbrado.aspx
public record PtuStampedReportItemLegacyDto(
    int ReceiptId,
    int CompanyId,
    int FiscalYear,
    string Series,
    int Folio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string Status,
    string SubStatus,
    string? FiscalUuid,
    DateTime? StampedAtUtc,
    string? SatStatus,
    string? BankDispersalReference,
    bool HasXml,
    bool HasPdf,
    bool ShowCancelButton);

public record PtuStampedReportResultLegacyDto(
    string StampTypeFilter,
    bool ShowXmlPdfColumns,
    bool ShowCancelColumns,
    bool ShowBatchCancelButton,
    int TotalCount,
    decimal NetPayableSum,
    IReadOnlyList<PtuStampedReportItemLegacyDto> Items);

public record RecordPtuStampErrorLegacyRequest(
    int CompanyId,
    int ReceiptId,
    string ErrorMessage,
    string? User = null);

public record BatchPtuReceiptActionLegacyRequest(
    int CompanyId,
    string Action,
    IReadOnlyList<int> ReceiptIds,
    string? Reason = null,
    string? User = null);

public record BatchPtuReceiptActionResultLegacyDto(
    string Action,
    int ProcessedCount,
    int FailedCount,
    IReadOnlyList<string> Errors,
    string Message);

// L1011: BrwRastreoActivos.aspx
public record AssetTrackingPositionPointLegacyDto(
    int PositionFixId,
    int UnitId,
    string AssetName,
    DateTime FixTimestampUtc,
    double Latitude,
    double Longitude,
    decimal SpeedKmH,
    bool IsIgnitionOn,
    bool IsMoving,
    bool PanicButtonPressed,
    string LocationDescription,
    double SegmentDistanceKm,
    double CumulativeDistanceKm);

public record AssetTrackingReportResultLegacyDto(
    string AssetName,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int TotalPositions,
    double TotalDistanceKm,
    int PanicCount,
    IReadOnlyList<AssetTrackingPositionPointLegacyDto> Points);
