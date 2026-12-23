using Vortex.Application.Features.Governance.Dtos;
using Vortex.Application.Features.Governance.Services;
using Vortex.Common.Results;
using Vortex.Infrastructure.Services.Governance;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService : ICorporateGovernanceService
{
    private GovernanceChecklistsService? _checklistsService;
    private GovernanceChecklistsService ChecklistsOps => _checklistsService ??= new GovernanceChecklistsService(_dbContext);

    public Task<Result<List<PersonnelChecklistSectionDto>>> GetChecklistSectionsAsync(CancellationToken cancellationToken = default) =>
        ChecklistsOps.GetChecklistSectionsAsync(CurrentCompanyId, cancellationToken);

    public Task<Result<PersonnelChecklistSectionDto>> CreateChecklistSectionAsync(CreatePersonnelChecklistSectionRequest request, CancellationToken cancellationToken = default) =>
        ChecklistsOps.CreateChecklistSectionAsync(CurrentCompanyId, request, cancellationToken);

    public Task<Result<PersonnelChecklistItemDto>> CreateChecklistItemAsync(CreatePersonnelChecklistItemRequest request, CancellationToken cancellationToken = default) =>
        ChecklistsOps.CreateChecklistItemAsync(CurrentCompanyId, request, cancellationToken);
}
