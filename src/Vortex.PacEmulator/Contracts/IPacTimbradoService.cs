using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.PacEmulator.Models;

namespace Vortex.PacEmulator.Contracts;

public interface IPacTimbradoService
{
    Task<Result<PacTimbradoResult>> TimbrarCfdiAsync(PacTimbradoRequest request, CancellationToken cancellationToken = default);
    Task<Result<PacCancelacionResult>> CancelarCfdiAsync(PacCancelacionRequest request, CancellationToken cancellationToken = default);
    Task<Result<PacStatusResult>> ConsultarEstatusAsync(string uuid, CancellationToken cancellationToken = default);
}
