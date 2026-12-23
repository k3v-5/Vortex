using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.Security.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Security.Services;

public interface ISecurityEscortService
{
    Task<Result<IReadOnlyList<AccidentClaimRecordDto>>> GetAccidentClaimsAsync(int companyId, string? status = null, CancellationToken cancellationToken = default);

    Task<Result<AccidentClaimRecordDto>> GetAccidentClaimByIdAsync(int companyId, int id, CancellationToken cancellationToken = default);

    Task<Result<AccidentClaimRecordDto>> CreateAccidentClaimAsync(int companyId, CreateAccidentClaimRequest request, CancellationToken cancellationToken = default);

    Task<Result<AccidentClaimRecordDto>> UpdateAccidentClaimStatusAsync(int companyId, int id, UpdateAccidentClaimStatusRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<SecurityEscortMissionDto>>> GetSecurityEscortsAsync(int companyId, string? status = null, CancellationToken cancellationToken = default);

    Task<Result<SecurityEscortMissionDto>> CreateSecurityEscortAsync(int companyId, CreateSecurityEscortRequest request, CancellationToken cancellationToken = default);

    Task<Result<SecurityEscortMissionDto>> UpdateSecurityEscortStatusAsync(int companyId, int id, UpdateSecurityEscortStatusRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<RemoteEngineCutProtocolDto>>> GetEngineCutProtocolsAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<RemoteEngineCutProtocolDto>> RequestEngineCutAsync(int companyId, RequestEngineCutRequest request, CancellationToken cancellationToken = default);

    Task<Result<RemoteEngineCutProtocolDto>> RestoreEngineCutAsync(int companyId, int id, RestoreEngineCutRequest request, CancellationToken cancellationToken = default);

    Task<Result<SecurityRiskDashboardSummaryDto>> GetSecurityDashboardSummaryAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.EngineCutProtocolExecutionLegacyDto>>> ListEngineCutProtocolDispatchesLegacyAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.EngineCutProtocolExecutionLegacyDto>> ExecuteEngineCutProtocolLegacyAsync(Vortex.Application.Dtos.ExecuteEngineCutProtocolLegacyRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.TripRouteSiniestroStatusLegacyDto>>> ListTripRouteSiniestroLogsLegacyAsync(int companyId, int? assignmentOrderId = null, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.TripRouteSiniestroStatusLegacyDto>> GetTripRouteSiniestroLogLegacyByIdAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.TripRouteSiniestroStatusLegacyDto>> SaveTripRouteSiniestroStatusLegacyAsync(Vortex.Application.Dtos.SaveTripRouteSiniestroStatusLegacyRequest request, CancellationToken cancellationToken = default);
}
