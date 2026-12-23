using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.ScreenControl;

public interface ITenantCopilotQuotaService
{
    Task<Result<TenantCopilotQuotaDto>> GetQuotaAsync(int companyId, CancellationToken ct = default);

    Task<Result<TenantCopilotQuotaDto>> UpsertQuotaAsync(
        int companyId,
        UpsertTenantCopilotQuotaRequest request,
        string actorUsername,
        CancellationToken ct = default);

    Task<Result<TenantCopilotQuotaDto>> ConsumeUsageAsync(
        int companyId,
        int estimatedTokens,
        bool enforceLimit,
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<McpToolInvocationAuditDto>>> ListRecentAuditsAsync(
        int companyId,
        int take = 50,
        CancellationToken ct = default);
}

public interface IVortexMcpServerService
{
    IReadOnlyList<McpToolDescriptorDto> GetToolDescriptors();

    Task<McpJsonRpcResponse> HandleJsonRpcAsync(
        int userId,
        int companyId,
        string username,
        bool isSuperAdmin,
        IReadOnlyCollection<string> roles,
        McpJsonRpcRequest request,
        CancellationToken ct = default);
}
