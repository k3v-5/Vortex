using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.IsoQualityAndCompliance.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.IsoQualityAndCompliance.Services;

public partial interface IIsoQualityAndComplianceService
{

    Task<Result<IsoDocumentArchiveLocationDto>> CreateArchiveLocationAsync(CreateArchiveLocationRequest request, CancellationToken ct = default);
    Task<Result<PagedResult<IsoDocumentArchiveLocationDto>>> GetArchiveLocationsPagedAsync(int companyId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);

    Task<Result<IsoDocumentUserPermissionDto>> GrantDocumentPermissionAsync(GrantDocumentPermissionRequest request, CancellationToken ct = default);
    Task<Result<PagedResult<IsoDocumentUserPermissionDto>>> GetDocumentPermissionsPagedAsync(int companyId, int? userId, int? documentId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);

    Task<Result<QualityDeliveryDateEstimateDto>> EstimateDeliveryDateAsync(EstimateDeliveryDateRequest request, CancellationToken ct = default);
    Task<Result<PagedResult<QualityDeliveryDateEstimateDto>>> GetDeliveryEstimatesPagedAsync(int companyId, int? orderId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);

    Task<Result<VolumetricControlParameterDto>> CreateVolumetricParameterAsync(CreateVolumetricParameterRequest request, CancellationToken ct = default);
    Task<Result<PagedResult<VolumetricControlParameterDto>>> GetVolumetricParametersPagedAsync(int companyId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);

    Task<Result<UserDynamicControlConfigurationDto>> UpdateDynamicControlConfigAsync(SaveDynamicControlConfigRequest request, CancellationToken ct = default);
    Task<Result<List<UserDynamicControlConfigurationDto>>> GetDynamicControlConfigsAsync(int companyId, int userId, string screenKey, CancellationToken ct = default);

    Task<Result<OrderDeliveryLocationQualityDto>> CreateDeliveryLocationQualityAsync(CreateDeliveryLocationQualityRequest request, CancellationToken ct = default);
    Task<Result<PagedResult<OrderDeliveryLocationQualityDto>>> GetDeliveryLocationsQualityPagedAsync(int companyId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);

    Task<Result<IsoUncontrolledCopyLogDto>> IssueUncontrolledCopyAsync(IssueUncontrolledPrintedCopyRequest request, string authorizedBy, CancellationToken ct = default);
    Task<Result<PagedResult<IsoUncontrolledCopyLogDto>>> GetUncontrolledCopiesPagedAsync(int companyId, int? documentId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);

    Task<Result<IsoQualitySummaryKpiDto>> GetIsoQualitySummaryKpiAsync(int companyId, CancellationToken ct = default);
}
