using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public sealed record LegacyIncidentCatalogOptionDto(int Id, string Name, string Code = "");

public sealed record LegacyIncidentCatalogBundleDto(
    IReadOnlyList<LegacyIncidentCatalogOptionDto> OperationsCauses,
    IReadOnlyList<LegacyIncidentCatalogOptionDto> Agreements,
    IReadOnlyList<LegacyIncidentCatalogOptionDto> TrafficIncidentTypes);

public sealed record IncidentBitacoraInfoDto(
    int AssignmentOrderId,
    string Folio,
    int UnitId,
    string UnitEconomicNumber,
    string AssetType,
    int OperatorId,
    string OperatorFullName,
    string? FollowUpNote = null);

public sealed record LegacyTripIncidentDetailDto(
    int Id,
    int CompanyId,
    string IncidentFolio,
    int AssignmentOrderId,
    int TripLogBitacoraId,
    int ReportedByEmployeeId,
    string ReportedByName,
    int UnitId,
    string UnitEconomicNumber,
    string AssetType,
    int OperatorId,
    string OperatorFullName,
    int SystemGroupId,
    string SystemGroupName,
    int FailureTaskId,
    string FailureTaskName,
    string OperatorComments,
    string HrComments,
    int OperationsCauseTypeId,
    string OperationsCauseTypeName,
    int AgreementId,
    int TrafficIncidentTypeId,
    string IncidentLocation,
    string Description,
    string ClosingComments,
    string Status,
    DateTime IncidentDateUtc,
    string? Message = null);

public sealed record SaveLegacyTripIncidentRequest(
    int Id,
    int? CompanyId,
    int AssignmentOrderId,
    int TripLogBitacoraId,
    int ReportedByEmployeeId,
    string? ReportedByName,
    int UnitId,
    string? UnitEconomicNumber,
    string? AssetType,
    int OperatorId,
    string? OperatorFullName,
    int SystemGroupId,
    string? SystemGroupName,
    int FailureTaskId,
    string? FailureTaskName,
    string? OperatorComments,
    string? HrComments,
    int OperationsCauseTypeId,
    string? OperationsCauseTypeName,
    int AgreementId,
    int TrafficIncidentTypeId,
    string? IncidentLocation,
    string? Description,
    DateTime? IncidentDateUtc,
    string? User = null);

public sealed record IncidentDocumentAttachmentDto(
    int Id,
    int CompanyId,
    int TripOperationalIncidentId,
    string FileName,
    string FileExtension,
    string ContentType,
    long FileSizeBytes,
    string ContentSha256,
    DateTime CreatedAtUtc,
    string? Message = null);

public sealed record UploadIncidentDocumentAttachmentRequest(
    int? CompanyId,
    string FileName,
    string ContentType,
    long FileSizeBytes,
    string? FileContentBase64 = null,
    string? User = null);

public sealed record IncidentClosingCommentDto(
    int IncidentId,
    string ClosingComments,
    bool AlreadyHasComment,
    DateTime? ClosedAtUtc,
    string? ClosedByUser,
    string? Message = null);

public sealed record SaveIncidentClosingCommentRequest(
    int? CompanyId,
    string ClosingComments,
    string? User = null);

public sealed record ClientIncidentTypeLegacyDto(
    int Id,
    string Code,
    string Description,
    string OperationType);

public sealed record ClientIncidentReportLegacyDto(
    int Id,
    int CompanyId,
    int ReporterEmployeeId,
    string ReporterName,
    DateTime IncidentDateUtc,
    int Hour,
    int Minute,
    int EmployeeId,
    string EmployeeName,
    int ClientId,
    string ClientName,
    int UnitId,
    string UnitCode,
    string OperatorComment,
    string IncidentComment,
    int ClientIncidentTypeId,
    string Status,
    string? Message = null);

public sealed record SaveClientIncidentReportLegacyRequest(
    int Id,
    int? CompanyId,
    int ReporterEmployeeId,
    string? ReporterName,
    DateTime IncidentDateUtc,
    int Hour,
    int Minute,
    int EmployeeId,
    string? EmployeeName,
    int ClientId,
    string? ClientName,
    int UnitId,
    string? UnitCode,
    string? OperatorComment,
    string? IncidentComment,
    int ClientIncidentTypeId,
    string? User = null);
