using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.FinalMonolithCompletion.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.FinalMonolithCompletion.Services;

public interface IFinalMonolithCompletionService
{
    Task<FinalMonolithKpiSummaryDto> GetKpiSummaryAsync(CancellationToken ct = default);

    Task<IReadOnlyList<OperationalIncidentReportDto>> GetIncidentsAsync(string? status = null, CancellationToken ct = default);
    Task<Result<OperationalIncidentReportDto>> CreateIncidentAsync(CreateIncidentReportRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<VehicleInspectionChecklistDto>> GetChecklistsAsync(string? tractorNumber = null, CancellationToken ct = default);
    Task<Result<VehicleInspectionChecklistDto>> CreateChecklistAsync(CreateInspectionChecklistRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<DigitalEvidenceAttachmentDto>> GetEvidenceAttachmentsAsync(string moduleName, string recordFolio, CancellationToken ct = default);
    Task<Result<DigitalEvidenceAttachmentDto>> UploadEvidenceAsync(UploadEvidenceAttachmentRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<UnitOfMeasurementSatDto>> GetSatUnitsOfMeasurementAsync(CancellationToken ct = default);
    Task<Result<UnitOfMeasurementSatLegacyDto>> GetSatUnitOfMeasurementByIdAsync(int id, CancellationToken ct = default);
    Task<Result<UnitOfMeasurementSatLegacyDto>> SaveSatUnitOfMeasurementAsync(SaveUnitOfMeasurementSatRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteSatUnitOfMeasurementAsync(int id, string? user, CancellationToken ct = default);
    Task<Result<int>> GenerateDefaultSatUnitsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<HazmatPackagingSatCatalogDto>> GetHazmatPackagingCatalogAsync(CancellationToken ct = default);

    Task<IReadOnlyList<SavingsFundPeriodEnrollmentDto>> GetSavingsFundEnrollmentsAsync(int? year = null, CancellationToken ct = default);
    Task<Result<SavingsFundPeriodEnrollmentDto>> EnrollEmployeeSavingsFundAsync(EnrollEmployeeSavingsFundRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<TravelAdvanceConsolidationDto>> GetTravelAdvanceConsolidationsAsync(CancellationToken ct = default);
    Task<Result<TravelAdvanceConsolidationDto>> ConsolidateTravelAdvancesAsync(ConsolidateTravelAdvancesRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<CommercialAgreementSupplementDto>> GetAgreementSupplementsAsync(int? agreementId = null, CancellationToken ct = default);
    Task<Result<CommercialAgreementSupplementDto>> CreateAgreementSupplementAsync(CreateAgreementSupplementRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<SystemChangelogAndHelpArticleDto>> GetHelpArticlesAsync(string? section = null, CancellationToken ct = default);
    Task<Result<SystemChangelogAndHelpArticleDto>> CreateHelpArticleAsync(CreateHelpArticleRequest request, CancellationToken ct = default);
}
