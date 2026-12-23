using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.CommercialAgreements.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.CommercialAgreements.Services;

public interface IFreightCommercialService
{
    Task<Result<FreightCommercialKpisDto>> GetKpisAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<CommercialAgreementProductDto>>> GetAgreementProductsAsync(int agreementId, CancellationToken cancellationToken = default);
    Task<Result<CommercialAgreementProductDto>> CreateAgreementProductAsync(CreateCommercialAgreementProductRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<CommercialAgreementAddendumFolioDto>>> GetAgreementAddendumsAsync(int agreementId, CancellationToken cancellationToken = default);
    Task<Result<CommercialAgreementAddendumFolioDto>> CreateAgreementAddendumAsync(CreateCommercialAgreementAddendumFolioRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<CommercialAgreementApprovalLogDto>>> GetAgreementApprovalLogsAsync(int? agreementId, CancellationToken cancellationToken = default);
    Task<Result<CommercialAgreementApprovalLogDto>> EvaluateAgreementApprovalAsync(EvaluateAgreementApprovalRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<CustomerFreightDepositDto>>> GetCustomerDepositsAsync(int? customerId, CancellationToken cancellationToken = default);
    Task<Result<CustomerFreightDepositDto>> CreateCustomerDepositAsync(CreateCustomerFreightDepositRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<CustomerFreightDepositRefundDto>>> GetDepositRefundsAsync(int? depositId, CancellationToken cancellationToken = default);
    Task<Result<CustomerFreightDepositRefundDto>> CreateDepositRefundAsync(CreateCustomerFreightDepositRefundRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<CommercialCreditNoteReasonDto>>> GetCreditNoteReasonsAsync(CancellationToken cancellationToken = default);
    Task<Result<CommercialCreditNoteReasonDto>> CreateCreditNoteReasonAsync(CreateCommercialCreditNoteReasonRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<CommercialFreightCreditNoteDto>>> GetCreditNotesAsync(int? customerId, CancellationToken cancellationToken = default);
    Task<Result<CommercialFreightCreditNoteDto>> CreateCreditNoteAsync(CreateCommercialFreightCreditNoteRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<FreightInvoicePaymentApplicationDto>>> GetPaymentApplicationsAsync(int? customerId, CancellationToken cancellationToken = default);
    Task<Result<FreightInvoicePaymentApplicationDto>> CreatePaymentApplicationAsync(CreateFreightInvoicePaymentApplicationRequest request, CancellationToken cancellationToken = default);

    Task<Result<OrderClassificationDto>> GetOrderClassificationByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<OrderClassificationDto>> SaveOrderClassificationAsync(SaveOrderClassificationRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteOrderClassificationAsync(int id, string? user, CancellationToken cancellationToken = default);

    Task<Result<CustomerTransferClientDto>> GetCustomerTransferClientByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<CustomerTransferClientDto>> SaveCustomerTransferClientAsync(SaveCustomerTransferClientRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteCustomerTransferClientAsync(int id, string? user, CancellationToken cancellationToken = default);

    Task<Result<ProductCodeSequenceConfigDto>> GetProductCodeSequenceConfigAsync(string tipo = "CODIGO", CancellationToken cancellationToken = default);
    Task<Result<ProductCodeSequenceConfigDto>> SaveProductCodeSequenceConfigAsync(SaveProductCodeConfigRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteProductCodeSequenceConfigAsync(int id, string tipo = "CODIGO", string? user = null, CancellationToken cancellationToken = default);

    Task<Result<CreditNoteConceptLegacyDto>> GetCreditNoteConceptByIdLegacyAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<CreditNoteConceptLegacyDto>> SaveCreditNoteConceptLegacyAsync(SaveCreditNoteConceptLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteCreditNoteConceptLegacyAsync(int id, string? user = null, CancellationToken cancellationToken = default);
}
