using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L470: abcSeries.aspx (DocumentFolioSeries & Logo)
public record DocumentFolioSeriesTypeTemplateDto(
    string SeriesType,
    string SubType,
    string DefaultDocumentType,
    bool SupportsDisableFiscalStamp);

public record DocumentFolioSeriesLegacyDto(
    int Id,
    int CompanyId,
    string SeriesType,
    string SeriesCode,
    int InitialNumber,
    int CurrentNumber,
    int FilterType,
    string DocumentType,
    int DisplayOrder,
    bool OmitInCollectionReports,
    bool HideInPdf,
    bool DisableFiscalStamp,
    bool ExcludeFromCfdi,
    int SkipFiscalPolicy,
    bool RelateSeries,
    string RelatedSeriesCsv,
    bool ExternalMaintenanceService,
    string Status,
    bool HasLogo,
    DateTime CreatedAtUtc);

public record SaveDocumentFolioSeriesLegacyRequest(
    int Id,
    int CompanyId,
    string SeriesType,
    string SeriesCode,
    int InitialNumber,
    int? CurrentNumber,
    int FilterType,
    string DocumentType,
    int DisplayOrder,
    bool OmitInCollectionReports,
    bool HideInPdf,
    bool DisableFiscalStamp,
    bool ExcludeFromCfdi,
    int SkipFiscalPolicy,
    bool RelateSeries,
    string? RelatedSeriesCsv,
    bool ExternalMaintenanceService,
    string? User);

public record SaveDocumentFolioSeriesLegacyResultDto(
    int Id,
    string Message,
    DocumentFolioSeriesLegacyDto Series);

public record DocumentFolioSeriesLogoLegacyDto(
    int Id,
    int SeriesId,
    int CompanyId,
    string FileName,
    string ContentType,
    long FileSizeBytes,
    string LogoBase64,
    string Status);

public record SaveDocumentFolioSeriesLogoLegacyRequest(
    int CompanyId,
    string FileName,
    string ContentType,
    string LogoBase64,
    string? User);

// L471: abcServicioExterno.aspx (ExternalMaintenanceServiceCatalog)
public record ExternalMaintenanceServiceCatalogLegacyDto(
    int Id,
    int CompanyId,
    string Description,
    string Status,
    string SystemComments,
    DateTime CreatedAtUtc);

public record SaveExternalMaintenanceServiceCatalogRequest(
    int Id,
    int CompanyId,
    string Description,
    string? User);

public record SaveExternalMaintenanceServiceCatalogResultDto(
    int Id,
    string Message,
    ExternalMaintenanceServiceCatalogLegacyDto Service);

// L472: abcsiniestrodetalle.aspx / stp_ModRutaViaje_EstatusSiniestro_Guarda
public record TripRouteSiniestroResourceStatusInput(
    string ResourceRole,
    int ResourceId,
    string ResourceStatus,
    int LocalityId,
    string? Observations);

public record SaveTripRouteSiniestroStatusLegacyRequest(
    int CompanyId,
    int? AccidentClaimRecordId,
    int AssignmentOrderId,
    string ModeCode,
    bool CanCancelOrCutAssignment,
    int? UnitId,
    string? UnitStatus,
    int? UnitLocalityId,
    string? UnitObservations,
    int? DollyId,
    string? DollyStatus,
    int? DollyLocalityId,
    string? DollyObservations,
    int? Trailer1Id,
    string? Trailer1Status,
    int? Trailer1LocalityId,
    string? Trailer1Observations,
    int? Trailer2Id,
    string? Trailer2Status,
    int? Trailer2LocalityId,
    string? Trailer2Observations,
    int? OperatorId,
    string? OperatorSubStatus,
    int? OperatorLocalityId,
    string? OperatorObservations,
    int? SecondaryOperatorId,
    string? SecondaryOperatorSubStatus,
    int? SecondaryOperatorLocalityId,
    string? SecondaryOperatorObservations,
    int GeneralLocalityId,
    DateTime? EventTimestampUtc,
    decimal TotalKm,
    decimal TotalDiesel,
    string? GeneralObservations,
    IReadOnlyList<TripRouteSiniestroResourceStatusInput>? Orders,
    string? User);

public record TripRouteSiniestroResourceStatusDto(
    int Id,
    string ResourceRole,
    int ResourceId,
    string ResourceStatus,
    int LocalityId,
    string Observations,
    bool IsUpdated);

public record TripRouteSiniestroStatusLegacyDto(
    int Id,
    int CompanyId,
    int? AccidentClaimRecordId,
    int AssignmentOrderId,
    string TargetAssignmentStatus,
    int GeneralLocalityId,
    decimal TotalKm,
    decimal TotalDiesel,
    DateTime EventTimestampUtc,
    string GeneralObservations,
    int OrdersUpdatedCount,
    string Status,
    IReadOnlyList<TripRouteSiniestroResourceStatusDto> Resources);

// L473: abcsiniestrosreclamacionesseguro.aspx / stp_SiniestrosReclamaciones_Guarda_v1
public record SaveCargoInsuranceReclamationLegacyRequest(
    int Id,
    int CompanyId,
    int? CargoDamageClaimRecordId,
    int? VehicleCargoInsurancePolicyId,
    int? AccidentSiniestroRecordId,
    int AssignmentOrderId,
    string AssignmentOrderFolio,
    int CustomerId,
    string CustomerBusinessName,
    string GoodsDescription,
    string? SerialOrVinNumber,
    string DamageOrigin,
    string DamageExternalPart,
    string DamageType,
    string DamageSeverity,
    decimal ClaimedDamageAmount,
    bool IsOperatorNegligent,
    decimal OperatorMonthlySalary,
    string? ClaimNumber,
    string? ClaimStatus,
    string? ResolutionType,
    string? ResolutionNotes,
    string? User);

public record CargoInsuranceReclamationLegacyDto(
    int Id,
    int CompanyId,
    int CargoDamageClaimRecordId,
    int? VehicleCargoInsurancePolicyId,
    int? AccidentSiniestroRecordId,
    string ClaimFolio,
    string ClaimNumber,
    int AssignmentOrderId,
    string AssignmentOrderFolio,
    string CustomerBusinessName,
    string GoodsDescription,
    string DamageOrigin,
    decimal ClaimedDamageAmount,
    decimal DeductiblePercentApplied,
    decimal DeductibleApplicableAmount,
    decimal InsuranceCoveredAmount,
    decimal OperatorLiabilityAmount,
    decimal CompanyAbsorbedAmount,
    string PolicyAppliedCode,
    string ClaimStatus,
    string ResolutionType,
    string ResolutionNotes,
    DateTime CreatedAtUtc);
