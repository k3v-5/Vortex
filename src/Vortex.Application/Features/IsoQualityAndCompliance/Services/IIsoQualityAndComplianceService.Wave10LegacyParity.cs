using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.IsoQualityAndCompliance.Services;

public partial interface IIsoQualityAndComplianceService
{
    Task<Result<IReadOnlyList<IsoHierarchyItemWave10Dto>>> GetIsoHierarchyWave10Async(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<IsoDocTypeItemWave10Dto>>> GetIsoDocTypesWave10Async(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<IsoRetentionPolicyItemWave10Dto>>> GetIsoRetentionPoliciesWave10Async(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<IsoControllerContactWave10Dto>>> GetIsoDocumentControllersWave10Async(int companyId, CancellationToken ct = default);
}
