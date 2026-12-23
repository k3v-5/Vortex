using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.ItAssets.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.ItAssets.Services;

public partial interface IItAssetsService
{
    Task<Result<ItAssetsKpisDto>> GetKpisAsync(int companyId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<ComputerAssetDto>>> GetComputerAssetsAsync(int companyId, string? filter = null, string? status = null, CancellationToken ct = default);
    Task<Result<ComputerAssetDto>> GetComputerAssetByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<ComputerAssetDto>> CreateComputerAssetAsync(CreateComputerAssetRequest request, int companyId, CancellationToken ct = default);
    Task<Result<ComputerAssetDto>> UpdateComputerAssetAsync(int id, UpdateComputerAssetRequest request, int companyId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<ComputerAccessoryDto>>> GetComputerAccessoriesAsync(int companyId, string? accessoryType = null, string? status = null, CancellationToken ct = default);
    Task<Result<ComputerAccessoryDto>> CreateComputerAccessoryAsync(CreateComputerAccessoryRequest request, int companyId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<ComputerAssignmentDto>>> GetComputerAssignmentsAsync(int companyId, int? workerId = null, string? status = null, CancellationToken ct = default);
    Task<Result<ComputerAssignmentDto>> AssignComputerAssetAsync(AssignComputerAssetRequest request, int companyId, CancellationToken ct = default);
    Task<Result<ComputerAssignmentDto>> ReturnComputerAssetAsync(int assignmentId, ReturnComputerAssetRequest request, int companyId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<ComputerTypeDto>>> GetComputerTypesAsync(int companyId, CancellationToken ct = default);
    Task<Result<ComputerTypeDto>> CreateComputerTypeAsync(CreateComputerTypeRequest request, int companyId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<VehicleTechAccessoryDto>>> GetVehicleTechAccessoriesAsync(int companyId, int? unitId = null, CancellationToken ct = default);
    Task<Result<VehicleTechAccessoryDto>> InstallVehicleTechAccessoryAsync(InstallVehicleTechAccessoryRequest request, int companyId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<AssetInvoiceRecordDto>>> GetAssetInvoicesAsync(int companyId, CancellationToken ct = default);
    Task<Result<AssetInvoiceRecordDto>> CreateAssetInvoiceAsync(CreateAssetInvoiceRecordRequest request, int companyId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<DigitalFileVaultItemDto>>> GetVaultFilesAsync(int companyId, string? purpose = null, CancellationToken ct = default);
    Task<Result<DigitalFileVaultItemDto>> CreateVaultFileAsync(RegisterVaultFileRequest request, int companyId, CancellationToken ct = default);

    Task<Result<SystemSecurityTokenDto>> GenerateSecurityTokenAsync(GenerateSecurityTokenRequest request, int companyId, CancellationToken ct = default);
    Task<Result<bool>> ValidateSecurityTokenAsync(ValidateSecurityTokenRequest request, int companyId, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.ComputerAssetLegacyDto>> SaveComputerAssetLegacyAsync(Vortex.Application.Dtos.SaveComputerAssetLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteComputerAssetLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ComputerAccessoryLegacyDto>> SaveComputerAccessoryLegacyAsync(Vortex.Application.Dtos.SaveComputerAccessoryLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteComputerAccessoryLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.ComputerAssignmentLegacyDto>> SaveComputerAssignmentLegacyAsync(Vortex.Application.Dtos.SaveComputerAssignmentLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteComputerAssignmentLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ComputerAssignmentLegacyDto>> GetComputerAssignmentByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.IReadOnlyList<Vortex.Application.Dtos.ComputerAssignmentLegacyDto>>> GetComputerAssignmentsLegacyAsync(int companyId, CancellationToken ct = default);

    Task<Result<System.Collections.Generic.IReadOnlyList<Vortex.Application.Dtos.ComputerEquipmentTypeLegacyDto>>> ListComputerTypesLegacyAsync(int companyId, string? search = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ComputerEquipmentTypeLegacyDto>> GetComputerTypeByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ComputerEquipmentTypeLegacyDto>> SaveComputerTypeLegacyAsync(int companyId, Vortex.Application.Dtos.SaveComputerEquipmentTypeLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteComputerTypeLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
}
