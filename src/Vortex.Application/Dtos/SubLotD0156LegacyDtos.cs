using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record GeoPointGeofenceVertexDto(
    int VertexOrder,
    double Latitude,
    double Longitude
);

public record GeoPointGeofenceLegacyDto(
    int Id,
    int CompanyId,
    int ClientId,
    int? RouteId,
    string GeofenceCode,
    string Name,
    string GeoType,
    double CenterLatitude,
    double CenterLongitude,
    int RadiusMeters,
    string Status,
    bool IsActive,
    string SourceKind,
    IReadOnlyList<GeoPointGeofenceVertexDto> Vertices,
    DateTime CreatedAtUtc
);

public record SaveGeoPointLegacyRequest(
    int? Id,
    int CompanyId,
    int ClientId,
    int? RouteId,
    string? GeofenceCode,
    string Name,
    double CenterLatitude,
    double CenterLongitude,
    int RadiusMeters,
    string? Status,
    string? User
);

public record SaveGeofencePolygonLegacyRequest(
    int? Id,
    int CompanyId,
    int ClientId,
    int? RouteId,
    string? GeofenceCode,
    string Name,
    IReadOnlyList<GeoPointGeofenceVertexDto> Vertices,
    string? Status,
    string? User
);

public record DeleteGeofenceVerticesResultDto(
    int GeoPointGeofenceId,
    int DeletedVerticesCount,
    string Message
);

public record CorporateCompanyGroupLegacyDto(
    int Id,
    int CompanyId,
    string GroupCode,
    string GroupName,
    string GroupType,
    string Description,
    bool ShareData,
    bool ShareCompanies,
    string Status,
    string Message,
    DateTime CreatedAtUtc
);

public record SaveCorporateCompanyGroupLegacyRequest(
    int? Id,
    int CompanyId,
    string? GroupCode,
    string GroupName,
    string GroupType,
    string Description,
    bool ShareData,
    bool ShareCompanies,
    string? User
);

public record ChangeCorporateCompanyGroupStatusRequest(
    int CompanyId,
    string Status,
    string? User
);

public record FleetUnitGroupLegacyDto(
    int Id,
    int CompanyId,
    string GroupCode,
    string Name,
    string Description,
    string OperatingBase,
    string DedicatedClient,
    int TotalUnits,
    string Status,
    bool IsActive,
    string Message
);

public record SaveFleetUnitGroupLegacyRequest(
    int? Id,
    int CompanyId,
    string? GroupCode,
    string Name,
    string? Description,
    string? OperatingBase,
    string? DedicatedClient,
    int TotalUnits,
    string Status,
    string? User
);

public record AttachmentTypeGroupCatalogDto(
    int Id,
    int CompanyId,
    string Name,
    string Status,
    int SortOrder,
    DateTime CreatedAtUtc
);

public record SaveAttachmentTypeGroupRequest(
    int? Id,
    int CompanyId,
    string Name,
    string Status,
    int SortOrder,
    string? User
);

public record EmployeeMedicalHistoryDetailDto(
    int Id,
    int MedicalHistoryId,
    int MedicalTypeId,
    int MedicalSubTypeId,
    string TypeName,
    string SubTypeName,
    bool IsReviewed,
    string Observations
);

public record SaveMedicalHistoryDetailItemRequest(
    int MedicalTypeId,
    int MedicalSubTypeId,
    string? TypeName,
    string? SubTypeName,
    bool IsReviewed,
    string? Observations
);

public record EmployeeMedicalHistoryLegacyDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    string EmployeeName,
    DateTime ElaborationDateUtc,
    string ElaborationTime,
    string Sex,
    string Religion,
    string Notes,
    string Status,
    string SummaryReportName,
    string PrescriptionReportName,
    IReadOnlyList<EmployeeMedicalHistoryDetailDto> Details,
    DateTime CreatedAtUtc
);

public record SaveEmployeeMedicalHistoryLegacyRequest(
    int? Id,
    int CompanyId,
    int EmployeeId,
    string? EmployeeName,
    DateTime? ElaborationDateUtc,
    string ElaborationTime,
    string Sex,
    string Religion,
    string? Notes,
    IReadOnlyList<SaveMedicalHistoryDetailItemRequest>? Details,
    string? User
);

public record EmployeeMedicalHistorySaveResponseDto(
    EmployeeMedicalHistoryLegacyDto MedicalHistory,
    string Message
);
