using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;

namespace Vortex.Application.Interfaces;

public interface IYardTireManagementService
{
    Task<Result<YardTireDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<List<YardTireResponseDto>>> GetTiresAsync(int companyId, string? status = null, string? yardLocation = null, CancellationToken cancellationToken = default);
    Task<Result<YardTireResponseDto>> GetTireByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<YardTireResponseDto>> CreateTireAsync(CreateYardTireDto dto, CancellationToken cancellationToken = default);
    Task<Result<YardTireResponseDto>> UpdateTireAsync(UpdateYardTireDto dto, CancellationToken cancellationToken = default);

    Task<Result<List<YardTireMountingResponseDto>>> GetMountingsAsync(int companyId, bool? activeOnly = null, string? unit = null, CancellationToken cancellationToken = default);
    Task<Result<YardTireMountingResponseDto>> MountTireAsync(MountYardTireDto dto, CancellationToken cancellationToken = default);
    Task<Result<YardTireMountingResponseDto>> DismountTireAsync(DismountYardTireDto dto, CancellationToken cancellationToken = default);

    Task<Result<List<YardTireInspectionResponseDto>>> GetInspectionsAsync(int companyId, string? unit = null, CancellationToken cancellationToken = default);
    Task<Result<YardTireInspectionResponseDto>> CreateInspectionAsync(RecordMillimeterInspectionDto dto, CancellationToken cancellationToken = default);
    Task<Result<List<YardTireInspectionResponseDto>>> GetTiresPendingDismountAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<List<YardTireRotationResponseDto>>> GetRotationsAsync(int companyId, string? unit = null, CancellationToken cancellationToken = default);
    Task<Result<YardTireRotationResponseDto>> ProcessRotationAsync(ExecuteYardTireRotationDto dto, CancellationToken cancellationToken = default);

    Task<Result<List<YardTireRetreadResponseDto>>> GetRetreadOrdersAsync(int companyId, string? status = null, CancellationToken cancellationToken = default);
    Task<Result<YardTireRetreadResponseDto>> CreateRetreadShipmentAsync(CreateRetreadShipmentDto dto, CancellationToken cancellationToken = default);
    Task<Result<YardTireRetreadResponseDto>> ReceiveRetreadOrderAsync(ReceiveRetreadOrderDto dto, CancellationToken cancellationToken = default);

    Task<Result<List<YardTireScrapResponseDto>>> GetScrapDisposalsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<YardTireScrapResponseDto>> CreateScrapDisposalAsync(RecordScrapDisposalDto dto, CancellationToken cancellationToken = default);
}
