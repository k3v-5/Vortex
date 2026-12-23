using System;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;

namespace Vortex.Application.Common.Fiscal;

public sealed record SatCfdiStatusRequest(
    string RfcEmisor,
    string RfcReceptor,
    decimal Total,
    string Uuid);

public sealed record SatCfdiStatusResultDto(
    string Uuid,
    string CodigoEstatus,
    string EsCancelable,
    string Estado,
    string EstatusCancelacion,
    string ValidacionEfos,
    bool IsVigente,
    bool IsEfosRisk,
    DateTime CheckedAtUtc);

public interface ISatCfdiStatusClient
{
    Task<Result<SatCfdiStatusResultDto>> QueryStatusAsync(
        SatCfdiStatusRequest request,
        CancellationToken ct = default);
}
