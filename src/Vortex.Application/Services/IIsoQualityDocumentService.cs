using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Services;

public interface IIsoQualityDocumentService
{
    Task<Result<IsoQualityKpisDto>> GetKpisAsync(int? companyId = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<IsoQualityDocumentDto>>> GetDocumentsAsync(int? companyId = null, string? status = null, string? search = null, CancellationToken ct = default);
    Task<Result<IsoQualityDocumentDto>> GetDocumentByIdAsync(int id, CancellationToken ct = default);
    Task<Result<IsoQualityDocumentDto>> CreateDocumentAsync(CreateIsoQualityDocumentRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<IsoQualityDocumentDto>> ReviseDocumentAsync(int id, int newRevision, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<IsoRetentionPolicyDto>>> GetRetentionPoliciesAsync(int? companyId = null, CancellationToken ct = default);
    Task<Result<IsoRetentionPolicyDto>> CreateRetentionPolicyAsync(CreateRetentionPolicyRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<IsoDocumentTypeDto>>> GetDocumentTypesAsync(int? companyId = null, CancellationToken ct = default);
    Task<Result<IsoDocumentTypeDto>> CreateDocumentTypeAsync(CreateIsoDocumentTypeRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<IsoHierarchyDto>>> GetHierarchiesAsync(int? companyId = null, CancellationToken ct = default);
    Task<Result<IsoHierarchyDto>> CreateHierarchyAsync(CreateHierarchyRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<IsoUncontrolledCopyDto>>> GetUncontrolledCopiesAsync(int? companyId = null, int? isoDocumentId = null, CancellationToken ct = default);
    Task<Result<IsoUncontrolledCopyDto>> IssueUncontrolledCopyAsync(IssueUncontrolledCopyRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<PersonnelChecklistDto>>> GetPersonnelChecklistsAsync(int? companyId = null, CancellationToken ct = default);
    Task<Result<PersonnelChecklistDto>> CreatePersonnelChecklistAsync(CreatePersonnelChecklistRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<PersonnelChecklistItemDto>>> GetPersonnelChecklistItemsAsync(int? companyId = null, int? sectionId = null, CancellationToken ct = default);
    Task<Result<PersonnelChecklistItemDto>> CreatePersonnelItemAsync(CreatePersonnelItemRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<DigitalAttachmentDto>>> GetAttachmentsAsync(string? entityType = null, string? entityId = null, int? companyId = null, CancellationToken ct = default);
    Task<Result<DigitalAttachmentDto>> CreateAttachmentAsync(CreateDigitalAttachmentRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<TripDocumentDto>>> GetTripDocumentsAsync(int? tripId = null, int? companyId = null, CancellationToken ct = default);
    Task<Result<TripDocumentDto>> CreateTripDocumentAsync(CreateTripDocumentRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<TripDocumentDto>> ValidateTripDocumentAsync(ValidateTripDocumentRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<DispatchAuditEvaluationDto>> EvaluateDispatchComplianceAsync(int tripId, bool isInternational, int companyId, CancellationToken ct = default);

    Task<Result<IsoQualityDocumentDto>> SaveIsoDocumentLegacyAsync(Vortex.Application.Dtos.SaveIsoDocumentLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteIsoDocumentLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.IsoDocumentArchiveLocationDto>> SaveArchiveLocationLegacyAsync(Vortex.Application.Dtos.SaveIsoArchiveLocationLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteArchiveLocationLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.IsoDocumentArchiveLocationDto>> GetArchiveLocationByIdLegacyAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.IsoDocumentArchiveLocationDto>>> GetArchiveLocationsLegacyAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<Vortex.Application.Dtos.IsoFinalDispositionLegacyDto>> SaveFinalDispositionLegacyAsync(Vortex.Application.Dtos.SaveIsoFinalDispositionLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteFinalDispositionLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.IsoFinalDispositionLegacyDto>> GetFinalDispositionByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.IsoFinalDispositionLegacyDto>>> GetFinalDispositionsLegacyAsync(int companyId, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.IsoHierarchyLegacyDto>> SaveHierarchyLegacyAsync(Vortex.Application.Dtos.SaveIsoHierarchyLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteHierarchyLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.IsoHierarchyLegacyDto>> GetHierarchyByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.IsoHierarchyLegacyDto>>> GetHierarchiesLegacyAsync(int companyId, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.IsoUncontrolledCopyCatalogLegacyDto>> SaveUncontrolledCopyCatalogLegacyAsync(Vortex.Application.Dtos.SaveIsoUncontrolledCopyCatalogLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteUncontrolledCopyCatalogLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.IsoUncontrolledCopyCatalogLegacyDto>> GetUncontrolledCopyCatalogByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.IsoUncontrolledCopyCatalogLegacyDto>>> GetUncontrolledCopyCatalogsLegacyAsync(int companyId, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.IsoRetentionTimeLegacyDto>> SaveRetentionTimeLegacyAsync(Vortex.Application.Dtos.SaveIsoRetentionTimeLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteRetentionTimeLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.IsoRetentionTimeLegacyDto>> GetRetentionTimeByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.IsoRetentionTimeLegacyDto>>> GetRetentionTimesLegacyAsync(int companyId, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.IsoDocumentTypeLegacyDto>> SaveDocumentTypeLegacyAsync(Vortex.Application.Dtos.SaveIsoDocumentTypeLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteDocumentTypeLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.IsoDocumentTypeLegacyDto>> GetDocumentTypeByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.IsoDocumentTypeLegacyDto>>> GetDocumentTypesLegacyAsync(int companyId, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.TripDocumentCatalogLegacyDto>> SaveTripDocumentCatalogLegacyAsync(Vortex.Application.Dtos.SaveTripDocumentCatalogLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteTripDocumentCatalogLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TripDocumentCatalogLegacyDto>> GetTripDocumentCatalogByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.TripDocumentCatalogLegacyDto>>> GetTripDocumentCatalogsLegacyAsync(int companyId, CancellationToken ct = default);
}
