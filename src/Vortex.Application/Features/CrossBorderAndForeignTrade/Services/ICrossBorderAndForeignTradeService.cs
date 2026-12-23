using Vortex.Application.Features.CrossBorderAndForeignTrade.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.CrossBorderAndForeignTrade.Services;

public interface ICrossBorderAndForeignTradeService
{

    Task<Result<CrossBorderForeignTradeKpiDto>> GetKpiSummaryAsync(int companyId, CancellationToken ct = default);

    Task<Result<ForeignTradeCustomsDeclarationDto>> CreateCustomsDeclarationAsync(CreateCustomsDeclarationRequest request, CancellationToken ct = default);
    Task<Result<ForeignTradeCustomsDeclarationDto>> UpdateCustomsDeclarationStatusAsync(UpdateCustomsDeclarationStatusRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<ForeignTradeCustomsDeclarationDto>>> GetCustomsDeclarationsAsync(int companyId, string? filter = null, CancellationToken ct = default);
    Task<Result<ForeignTradeCustomsDeclarationDto>> GetCustomsDeclarationByIdAsync(int id, int companyId, CancellationToken ct = default);

    Task<Result<CrossBorderTariffClassificationItemDto>> CreateTariffClassificationAsync(CreateTariffClassificationRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<CrossBorderTariffClassificationItemDto>>> GetTariffClassificationsAsync(int companyId, string? filter = null, CancellationToken ct = default);

    Task<Result<ForeignTradeCommercialInvoiceDto>> CreateForeignTradeInvoiceAsync(CreateForeignTradeInvoiceRequest request, CancellationToken ct = default);
    Task<Result<ForeignTradeCommercialInvoiceDto>> StampForeignTradeInvoiceAsync(StampForeignTradeInvoiceRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<ForeignTradeCommercialInvoiceDto>>> GetForeignTradeInvoicesAsync(int companyId, string? filter = null, CancellationToken ct = default);
    Task<Result<ForeignTradeCommercialInvoiceDto>> GetForeignTradeInvoiceByIdAsync(int id, int companyId, CancellationToken ct = default);

    Task<Result<CrossBorderCarrierInterchangeDto>> CreateCarrierInterchangeAsync(CreateCarrierInterchangeRequest request, CancellationToken ct = default);
    Task<Result<CrossBorderCarrierInterchangeDto>> CreateInterchangeDamageAsync(RecordInterchangeDamageRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<CrossBorderCarrierInterchangeDto>>> GetCarrierInterchangesAsync(int companyId, string? filter = null, CancellationToken ct = default);

    Task<Result<CustomsBrokerAgencyRecordDto>> CreateCustomsBrokerAgencyAsync(CreateCustomsBrokerAgencyRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<CustomsBrokerAgencyRecordDto>>> GetCustomsBrokerAgenciesAsync(int companyId, string? filter = null, CancellationToken ct = default);

    Task<Result<CrossBorderReceivableAccountDto>> ApplyReceivablePaymentAsync(ApplyReceivablePaymentRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<CrossBorderReceivableAccountDto>>> GetReceivableAccountsAsync(int companyId, string? filter = null, CancellationToken ct = default);

    Task<Result<ExchangeRateCalculationDto>> CalculateExchangeRateAsync(CalculateExchangeRateRequest request, CancellationToken ct = default);
}
