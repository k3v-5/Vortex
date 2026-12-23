using Vortex.Application.Common.Integrations;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class BankingTreasuryService
{
    public Task<Result<SpeiCepVerifyResult>> VerifyExternalSpeiCepAsync(
        SpeiCepVerifyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (_bankingClient is null)
            return Task.FromResult(Result<SpeiCepVerifyResult>.Failure(
                "El cliente de integración bancaria no está registrado.",
                "INTEGRATION_NOT_CONFIGURED"));

        return _bankingClient.VerifySpeiCepAsync(request, cancellationToken);
    }

    public Task<Result<SpeiDisbursementResult>> ExecuteExternalSpeiDisbursementAsync(
        SpeiDisbursementRequest request,
        CancellationToken cancellationToken = default)
    {
        if (_bankingClient is null)
            return Task.FromResult(Result<SpeiDisbursementResult>.Failure(
                "El cliente de integración bancaria no está registrado.",
                "INTEGRATION_NOT_CONFIGURED"));

        return _bankingClient.DisburseSpeiAsync(request, cancellationToken);
    }

    public Task<Result<BankStatementParseResult>> ParseExternalStatementAsync(
        BankStatementParseRequest request,
        CancellationToken cancellationToken = default)
    {
        if (_bankingClient is null)
            return Task.FromResult(Result<BankStatementParseResult>.Failure(
                "El cliente de integración bancaria no está registrado.",
                "INTEGRATION_NOT_CONFIGURED"));

        return _bankingClient.ParseStatementAsync(request, cancellationToken);
    }
}
