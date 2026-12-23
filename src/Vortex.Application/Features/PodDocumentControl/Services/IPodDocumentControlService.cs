using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.PodDocumentControl.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.PodDocumentControl.Services;

public interface IPodDocumentControlService
{
    Task<Result<TripDocumentPackageDto>> CreateOrUpdatePackageAsync(CreateOrUpdatePackagePayload payload, CancellationToken ct = default);
    Task<Result<DeliveryProofDocumentDto>> UploadProofDocumentAsync(int packageId, UploadProofDocumentPayload payload, CancellationToken ct = default);
    Task<Result<DeliveryProofDocumentDto>> ValidateProofDocumentAsync(int proofId, ValidateProofDocumentPayload payload, CancellationToken ct = default);
    Task<Result<TripDocumentPackageDto>> ReleasePackageForBillingAsync(int packageId, ReleasePackageForBillingPayload payload, CancellationToken ct = default);
    Task<Result<ClientDocumentRequirementDto>> ConfigureClientRequirementAsync(ConfigureClientRequirementPayload payload, CancellationToken ct = default);
    Task<Result<DocumentAttachmentGroupDto>> ManageAttachmentGroupAsync(ManageAttachmentGroupPayload payload, CancellationToken ct = default);
    Task<Result<IReadOnlyList<TripDocumentPackageDto>>> GetPackagesAsync(DocumentPackageStatus? status = null, int? clientId = null, CancellationToken ct = default);
    Task<Result<TripDocumentPackageDetailDto>> GetPackageDetailAsync(int packageId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<ClientDocumentRequirementDto>>> GetClientRequirementsAsync(int? clientId = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<DocumentAttachmentGroupDto>>> GetAttachmentGroupsAsync(CancellationToken ct = default);
    Task<Result<PodDocumentSummaryDto>> GetSummaryAsync(CancellationToken ct = default);
}
