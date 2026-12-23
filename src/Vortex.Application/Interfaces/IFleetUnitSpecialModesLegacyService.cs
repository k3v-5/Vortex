using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface IFleetUnitSpecialModesLegacyService
{
    Task<Result<UnitMasterProfileLegacyDto>> GetUnitMasterProfileAsync(int companyId, int unitId, CancellationToken ct = default);
    Task<Result<UnitMasterProfileLegacyDto>> SaveUnitMasterProfileAsync(SaveUnitMasterProfileLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> ClearUnitVerificationPeriodAsync(int companyId, int unitId, string category, int periodNumber, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<UnitLandfillLegacyDto>>> ListLandfillUnitsAsync(int companyId, string? search = null, string? status = null, CancellationToken ct = default);
    Task<Result<UnitLandfillLegacyDto>> GetLandfillUnitByIdAsync(int companyId, int unitId, CancellationToken ct = default);
    Task<Result<UnitLandfillLegacyDto>> SaveLandfillUnitAsync(SaveUnitLandfillLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<UnitLandfillLegacyDto>> ToggleLandfillWorkshopStatusAsync(int companyId, int unitId, bool isInWorkshop, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteLandfillUnitAsync(int companyId, int unitId, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteLandfillUnitAttachmentAsync(int companyId, int unitId, int attachmentId, string user, CancellationToken ct = default);

    Task<Result<UnitCfdiStampingLegacyDto>> GetCfdiStampingUnitAsync(int companyId, int unitId, CancellationToken ct = default);
    Task<Result<UnitCfdiStampingLegacyDto>> SaveCfdiStampingUnitAsync(SaveUnitCfdiStampingLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteCfdiStampingUnitAsync(int companyId, int unitId, string user, CancellationToken ct = default);

    Task<Result<UnitGeneralFuelProfileLegacyDto>> GetUnitGeneralFuelProfileAsync(int companyId, int unitId, CancellationToken ct = default);
    Task<Result<UnitGeneralFuelProfileLegacyDto>> SaveUnitGeneralFuelEfficiencyAsync(SaveUnitGeneralFuelEfficiencyRequest request, string user, CancellationToken ct = default);
}
