using FluentValidation;
using Vortex.Application.Common.Integrations;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Integrations;

public sealed class BankingIntegrationClient : IBankingIntegrationClient
{
    private const string DomainKey = "Banking";
    private readonly IntegrationHttpClientBase _http;
    private readonly IValidator<SpeiCepVerifyRequest> _cepValidator;
    private readonly IValidator<SpeiDisbursementRequest> _disburseValidator;
    private readonly IValidator<BankStatementParseRequest> _statementValidator;

    public BankingIntegrationClient(
        IntegrationHttpClientBase http,
        IValidator<SpeiCepVerifyRequest>? cepValidator = null,
        IValidator<SpeiDisbursementRequest>? disburseValidator = null,
        IValidator<BankStatementParseRequest>? statementValidator = null)
    {
        _http = http ?? throw new ArgumentNullException(nameof(http));
        _cepValidator = cepValidator ?? new SpeiCepVerifyRequestValidator();
        _disburseValidator = disburseValidator ?? new SpeiDisbursementRequestValidator();
        _statementValidator = statementValidator ?? new BankStatementParseRequestValidator();
    }

    public Task<Result<SpeiCepVerifyResult>> VerifySpeiCepAsync(SpeiCepVerifyRequest request, CancellationToken ct = default)
    {
        var validation = IntegrationValidationRunner.Validate(_cepValidator, request);
        if (validation.IsFailure)
            return Task.FromResult(Result<SpeiCepVerifyResult>.Failure(validation.Error, validation.ErrorCode));

        var mode = _http.ResolveEffectiveMode(DomainKey, out _);
        if (mode == IntegrationServiceMode.Disabled)
            return Task.FromResult(Result<SpeiCepVerifyResult>.Failure("Integración bancaria deshabilitada.", "INTEGRATION_DISABLED"));

        if (mode == IntegrationServiceMode.InProcessSimulator)
        {
            string provider = _http.ResolveProvider(DomainKey, request.Provider);
            return Task.FromResult(Result<SpeiCepVerifyResult>.Success(
                InProcessIntegrationSimulatorsPart1.SimulateSpeiCepVerify(request, provider)));
        }

        return _http.PostAsync<SpeiCepVerifyRequest, SpeiCepVerifyResult>(
            DomainKey, "/api/integrations/banking/spei/verify-cep", request, request.CompanyId, idempotent: true, ct: ct);
    }

    public Task<Result<SpeiDisbursementResult>> DisburseSpeiAsync(SpeiDisbursementRequest request, CancellationToken ct = default)
    {
        var validation = IntegrationValidationRunner.Validate(_disburseValidator, request);
        if (validation.IsFailure)
            return Task.FromResult(Result<SpeiDisbursementResult>.Failure(validation.Error, validation.ErrorCode));

        var mode = _http.ResolveEffectiveMode(DomainKey, out _);
        if (mode == IntegrationServiceMode.Disabled)
            return Task.FromResult(Result<SpeiDisbursementResult>.Failure("Integración bancaria deshabilitada.", "INTEGRATION_DISABLED"));

        if (mode == IntegrationServiceMode.InProcessSimulator)
        {
            string provider = _http.ResolveProvider(DomainKey, request.Provider);
            return Task.FromResult(Result<SpeiDisbursementResult>.Success(
                InProcessIntegrationSimulatorsPart1.SimulateSpeiDisbursement(request, provider)));
        }

        return _http.PostAsync<SpeiDisbursementRequest, SpeiDisbursementResult>(
            DomainKey, "/api/integrations/banking/spei/disburse", request, request.CompanyId, idempotent: false, ct: ct);
    }

    public Task<Result<BankStatementParseResult>> ParseStatementAsync(BankStatementParseRequest request, CancellationToken ct = default)
    {
        var validation = IntegrationValidationRunner.Validate(_statementValidator, request);
        if (validation.IsFailure)
            return Task.FromResult(Result<BankStatementParseResult>.Failure(validation.Error, validation.ErrorCode));

        var mode = _http.ResolveEffectiveMode(DomainKey, out _);
        if (mode == IntegrationServiceMode.Disabled)
            return Task.FromResult(Result<BankStatementParseResult>.Failure("Integración bancaria deshabilitada.", "INTEGRATION_DISABLED"));

        if (mode == IntegrationServiceMode.InProcessSimulator)
        {
            return Task.FromResult(Result<BankStatementParseResult>.Success(
                InProcessIntegrationSimulatorsPart1.SimulateBankStatementParse(request)));
        }

        return _http.PostAsync<BankStatementParseRequest, BankStatementParseResult>(
            DomainKey, "/api/integrations/banking/statements/parse", request, request.CompanyId, idempotent: true, ct: ct);
    }
}
