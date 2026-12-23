using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;

namespace Vortex.Application.Services
{
    public interface ITrailerAirBrakeAndSuspensionService
    {
        Task<TrailerAirBrakeKpisSummaryDto> GetKpisAsync(long companyId, CancellationToken ct = default);

        Task<IReadOnlyList<TrailerBrakeOrderDto>> GetOrdersAsync(long companyId, string? status = null, string? trailerNumber = null, CancellationToken ct = default);
        Task<TrailerBrakeOrderDto?> GetOrderByIdAsync(long id, CancellationToken ct = default);
        Task<TrailerBrakeOrderDto> CreateOrderAsync(CreateTrailerBrakeOrderRequest request, CancellationToken ct = default);
        Task<TrailerBrakeOrderDto?> CompleteOrderAsync(long id, decimal totalCost, CancellationToken ct = default);

        Task<IReadOnlyList<AirBrakeInspectionDto>> GetBrakeInspectionsAsync(long companyId, string? trailerNumber = null, CancellationToken ct = default);
        Task<AirBrakeInspectionDto?> GetBrakeInspectionByIdAsync(long id, CancellationToken ct = default);
        Task<AirBrakeInspectionDto> CreateBrakeInspectionAsync(CreateAirBrakeInspectionRequest request, CancellationToken ct = default);

        Task<IReadOnlyList<SuspensionCalibrationDto>> GetSuspensionCalibrationsAsync(long companyId, string? trailerNumber = null, CancellationToken ct = default);
        Task<SuspensionCalibrationDto?> GetSuspensionCalibrationByIdAsync(long id, CancellationToken ct = default);
        Task<SuspensionCalibrationDto> CreateSuspensionCalibrationAsync(CreateSuspensionCalibrationRequest request, CancellationToken ct = default);

        Task<IReadOnlyList<PneumaticValveConfigDto>> GetPneumaticValvesAsync(long companyId, string? valveType = null, CancellationToken ct = default);
        Task<PneumaticValveConfigDto> CreatePneumaticValveConfigAsync(CreatePneumaticValveConfigRequest request, CancellationToken ct = default);

        Task<IReadOnlyList<TrailerNom068CertificationDto>> GetNom068CertificationsAsync(long companyId, string? trailerNumber = null, CancellationToken ct = default);
        Task<TrailerNom068CertificationDto> CreateNom068CertificationAsync(CreateNom068CertificationRequest request, CancellationToken ct = default);

        Task<IReadOnlyList<TrailerBrakeAuditLogDto>> GetAuditLogsAsync(long companyId, string? trailerNumber = null, CancellationToken ct = default);

        Task<Vortex.Common.Results.Result<SaveSuspensionCalibrationLegacyResultDto>> SaveSuspensionCalibrationLegacyAsync(long companyId, SaveSuspensionCalibrationLegacyRequest request, string user, CancellationToken ct = default);
        Task<Vortex.Common.Results.Result<string>> DeleteSuspensionCalibrationLegacyAsync(long companyId, long id, string user, CancellationToken ct = default);

        Task<Vortex.Common.Results.Result<PneumaticValveConfigDto>> GetPneumaticValveByIdLegacyAsync(long companyId, long id, CancellationToken ct = default);
        Task<Vortex.Common.Results.Result<PneumaticValveConfigDto>> SavePneumaticValveLegacyAsync(SavePneumaticValveLegacyRequest request, CancellationToken ct = default);
        Task<Vortex.Common.Results.Result<string>> DeletePneumaticValveLegacyAsync(long companyId, long id, string user, CancellationToken ct = default);
    }
}
