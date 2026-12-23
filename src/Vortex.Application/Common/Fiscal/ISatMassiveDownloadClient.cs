using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Common.Fiscal;

/// <summary>
/// Cliente SOAP 1.1 oficial de Descarga Masiva SAT v1.5 firmado con e.firma (FIEL).
/// </summary>
public interface ISatMassiveDownloadClient
{
    Task<Result<SatMassiveDownloadAuthResult>> AuthenticateAsync(
        SatFielCredentials credentials,
        CancellationToken ct = default);

    Task<Result<SatMassiveDownloadSubmitResult>> SubmitDownloadRequestAsync(
        SatMassiveDownloadSubmitRequest request,
        string authToken,
        CancellationToken ct = default);

    Task<Result<SatMassiveDownloadVerifyResult>> VerifyRequestAsync(
        SatFielCredentials credentials,
        string satRequestId,
        string authToken,
        CancellationToken ct = default);

    Task<Result<SatMassiveDownloadPackageResult>> DownloadPackageAsync(
        SatFielCredentials credentials,
        string packageId,
        string authToken,
        CancellationToken ct = default);
}

/// <summary>
/// Orquestador transaccional end-to-end para Descarga Masiva SAT:
/// Solicitud -> Verificación -> Descarga ZIP + Almacenamiento -> Parseo e Importación idempotente.
/// </summary>
public interface ISatMassiveDownloadOrchestrator
{
    Task<Result<SatDownloadRequestDto>> SubmitAndTrackAsync(
        int companyId,
        SatMassiveDownloadSubmitRequest request,
        string executedBy,
        CancellationToken ct = default);

    Task<Result<SatDownloadRequestDto>> VerifyAndSyncAsync(
        int companyId,
        int downloadRequestId,
        SatFielCredentials credentials,
        string executedBy,
        CancellationToken ct = default);

    Task<Result<SatMassiveDownloadImportSummaryDto>> DownloadAndImportPackagesAsync(
        int companyId,
        int downloadRequestId,
        SatFielCredentials credentials,
        string executedBy,
        CancellationToken ct = default);
}
