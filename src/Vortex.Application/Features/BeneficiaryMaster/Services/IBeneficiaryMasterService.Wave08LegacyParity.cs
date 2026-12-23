using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.BeneficiaryMaster.Services;

public partial interface IBeneficiaryMasterService
{
    Task<Result<IReadOnlyList<BeneficiarySearchWave08ItemDto>>> SearchBeneficiariesByRoleWave08Async(int companyId, string? roleCategory = null, string? search = null, CancellationToken ct = default);
    Task<Result<BeneficiarySearchWave08ItemDto>> QuickCreateBillingBeneficiaryWave08Async(int companyId, QuickCreateBillingBeneficiaryWave08Request request, string user = "system", CancellationToken ct = default);
    Task<Result<IReadOnlyList<BeneficiaryAttachmentWave08Dto>>> GetBeneficiaryAttachmentsWave08Async(int companyId, int beneficiaryId, CancellationToken ct = default);
    Task<Result<BeneficiaryAttachmentWave08Dto>> ManageBeneficiaryAttachmentWave08Async(int companyId, ManageBeneficiaryAttachmentWave08Request request, string user = "system", CancellationToken ct = default);
}
