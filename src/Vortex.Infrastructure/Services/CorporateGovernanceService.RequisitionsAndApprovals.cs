using Vortex.Application.Features.Governance.Dtos;
using Vortex.Common.Results;
using Vortex.Infrastructure.Services.Governance;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    private GovernanceRequisitionsService? _requisitionsService;

    private GovernanceRequisitionsService RequisitionsOps =>
        _requisitionsService ??= new GovernanceRequisitionsService(_dbContext, _policyProvider, _tenantContext, _logger);

    public Task<Result<List<PersonnelRequisitionDto>>> GetRequisitionsAsync(string? status = null, CancellationToken cancellationToken = default) =>
        RequisitionsOps.GetRequisitionsAsync(status, cancellationToken);

    public Task<Result<PersonnelRequisitionDto>> CreateRequisitionAsync(CreatePersonnelRequisitionRequest request, CancellationToken cancellationToken = default) =>
        RequisitionsOps.CreateRequisitionAsync(request, cancellationToken);

    public Task<Result<PersonnelRequisitionDto>> ApproveByHrAsync(int requisitionId, ApproveRequisitionByHrRequest request, CancellationToken cancellationToken = default) =>
        RequisitionsOps.ApproveByHrAsync(requisitionId, request, cancellationToken);

    public Task<Result<PersonnelRequisitionDto>> ApproveByDirectorAsync(int requisitionId, ApproveRequisitionByDirectorRequest request, CancellationToken cancellationToken = default) =>
        RequisitionsOps.ApproveByDirectorAsync(requisitionId, request, cancellationToken);

    public Task<Result<PersonnelRequisitionDto>> RejectRequisitionAsync(int requisitionId, RejectRequisitionRequest request, CancellationToken cancellationToken = default) =>
        RequisitionsOps.RejectRequisitionAsync(requisitionId, request, cancellationToken);

    public Task<Result<PersonnelRequisitionDocumentEvidenceDto>> AttachRequisitionEvidenceAsync(int requisitionId, AttachRequisitionEvidenceRequest request, CancellationToken cancellationToken = default) =>
        RequisitionsOps.AttachRequisitionEvidenceAsync(requisitionId, request, cancellationToken);
}
