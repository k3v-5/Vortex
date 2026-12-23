using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Common.Results;
using Vortex.Infrastructure.Services.Treasury;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    private TreasuryPaymentComplementsService? _paymentComplementsService;

    private TreasuryPaymentComplementsService PaymentComplementsOps =>
        _paymentComplementsService ??= new TreasuryPaymentComplementsService(
            _context, _policyProvider, _tenantContext, _pacService, _logger, _createComplementValidator, _pacProviderInfo);

    public Task<Result<IReadOnlyList<PaymentComplementSummaryDto>>> GetPaymentComplementsAsync(
        int? companyId = null, string? status = null, CancellationToken cancellationToken = default) =>
        PaymentComplementsOps.GetPaymentComplementsAsync(companyId, status, cancellationToken);

    public Task<Result<PaymentComplementDetailDto>> GetPaymentComplementByIdAsync(
        int id, CancellationToken cancellationToken = default) =>
        PaymentComplementsOps.GetPaymentComplementByIdAsync(id, cancellationToken);

    public Task<Result<PaymentComplementDetailDto>> CreatePaymentComplementAsync(
        CreatePaymentComplementRequest request, CancellationToken cancellationToken = default) =>
        PaymentComplementsOps.CreatePaymentComplementAsync(request, cancellationToken);

    public Task<Result<PaymentComplementDetailDto>> StampPaymentComplementAsync(
        int id, CancellationToken cancellationToken = default) =>
        PaymentComplementsOps.StampPaymentComplementAsync(id, cancellationToken);

    public Task<Result<PaymentComplementDetailDto>> CancelPaymentComplementAsync(
        int id, string motive = "02", CancellationToken cancellationToken = default) =>
        PaymentComplementsOps.CancelPaymentComplementAsync(id, motive, cancellationToken);
}
