using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.PhysicalInspection;

public interface IPhysicalInspectionService
{
    Task<Result<List<PhysicalInspectionFormatDto>>> GetFormatsAsync(int companyId, CancellationToken ct = default);
    Task<Result<PhysicalInspectionFormatDto>> CreateFormatAsync(int companyId, CreatePhysicalInspectionFormatCommand command, CancellationToken ct = default);

    Task<Result<PagedResult<PhysicalMechanicalInspectionDto>>> GetInspectionsPagedAsync(int companyId, int page, int pageSize, string? searchTerm = null, CancellationToken ct = default);
    Task<Result<PhysicalMechanicalInspectionDto>> GetInspectionByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<PhysicalMechanicalInspectionDto>> CreateInspectionAsync(int companyId, CreatePhysicalMechanicalInspectionCommand command, CancellationToken ct = default);

    Task<Result<PagedResult<PreTripInspectionRecordDto>>> GetPreTripsPagedAsync(int companyId, int page, int pageSize, string? searchTerm = null, CancellationToken ct = default);
    Task<Result<PreTripInspectionRecordDto>> GetPreTripByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<PreTripInspectionRecordDto>> CreatePreTripAsync(int companyId, CreatePreTripInspectionRecordCommand command, CancellationToken ct = default);

    Task<Result<InspectionDamageEvidenceDto>> CreateDamageEvidenceAsync(int companyId, int inspectionId, CreateInspectionDamageEvidenceCommand command, CancellationToken ct = default);
    Task<Result<List<InspectionDamageEvidenceDto>>> GetDamageEvidencesByInspectionAsync(int inspectionId, int companyId, CancellationToken ct = default);

    Task<Result<VerifyTirePressureResult>> VerifyTirePressureAsync(int companyId, VerifyTirePressureCommand command, CancellationToken ct = default);
    Task<Result<PhysicalInspectionDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default);

    Task<Result<UnitControlTireCatalogsDto>> GetUnitControlTireCatalogsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<UnitControlInspectionLegacyDto>> GetUnitControlInspectionByIdLegacyAsync(int companyId, int idInspeccion, CancellationToken ct = default);
    Task<Result<UnitControlInspectionLegacyDto>> SaveUnitControlInspectionLegacyAsync(int companyId, SaveUnitControlInspectionLegacyRequest request, CancellationToken ct = default);

    Task<Result<IReadOnlyList<PreTripFormatActivityLegacyDto>>> GetPreTripFormatActivitiesLegacyAsync(int companyId, int formatNumber = 3, CancellationToken ct = default);
    Task<Result<IReadOnlyList<PreTripInspectionLegacyDto>>> ListPreTripInspectionsLegacyAsync(int companyId, int? unitId = null, string? search = null, CancellationToken ct = default);
    Task<Result<PreTripInspectionLegacyDto>> GetPreTripInspectionLegacyByIdAsync(int companyId, int inspectionId, CancellationToken ct = default);
    Task<Result<SavePreTripInspectionLegacyResultDto>> SavePreTripInspectionLegacyAsync(int companyId, SavePreTripInspectionLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeletePreTripInspectionLegacyAsync(int companyId, int inspectionId, string user, CancellationToken ct = default);
}
