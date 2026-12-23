using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface IFinancialFactoringService
{
    Task<Result<FinancialFactoringContractDto>> CreateFactoringContractAsync(CreateFactoringContractRequest request, int companyId, string createdBy, CancellationToken cancellationToken = default);
    Task<Result<FinancialFactoringContractDto>> AuthorizeFactoringContractAsync(AuthorizeFactoringContractRequest request, int companyId, string authorizedBy, CancellationToken cancellationToken = default);
    Task<Result<FinancialFactoringContractDto>> GetFactoringContractByIdAsync(int contractId, CancellationToken cancellationToken = default);
    Task<Result<List<FinancialFactoringContractDto>>> GetFactoringContractsAsync(int companyId, string? status = null, string? search = null, CancellationToken cancellationToken = default);

    Task<Result<ClientBankDepositDto>> CreateClientBankDepositAsync(CreateClientBankDepositRequest request, int companyId, string createdBy, CancellationToken cancellationToken = default);
    Task<Result<ClientBankDepositDto>> GetClientBankDepositByIdAsync(int depositId, CancellationToken cancellationToken = default);
    Task<Result<List<ClientBankDepositDto>>> GetClientBankDepositsAsync(int companyId, string? status = null, int? customerId = null, string? search = null, CancellationToken cancellationToken = default);

    Task<Result<List<ClientPaymentApplicationDto>>> ApplyPaymentToInvoicesAsync(ApplyPaymentToInvoicesRequest request, int companyId, string createdBy, CancellationToken cancellationToken = default);
    Task<Result<ClientDepositDocumentDto>> AttachDepositDocumentAsync(AttachDepositDocumentRequest request, int companyId, string createdBy, CancellationToken cancellationToken = default);
    Task<Result<List<FactoringAuditLogDto>>> GetAuditLogsAsync(int companyId, int? contractId = null, int? depositId = null, CancellationToken cancellationToken = default);
    Task<Result<FactoringSummaryMetricsDto>> GetSummaryMetricsAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<List<FactoringContractLegacyOperationDto>>> GetFactoringContractsLegacyAsync(int companyId, string? search = null, CancellationToken cancellationToken = default);
    Task<Result<FactoringContractLegacyOperationDto>> SaveFactoringContractLegacyAsync(SaveFactoringContractLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<FactoringContractLegacyOperationDto>> UpdateFactoringInvoicesLegacyAsync(int companyId, int contractId, UpdateFactoringInvoicesLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<FactoringContractLegacyOperationDto>> GenerateFactoringDepositsLegacyAsync(int companyId, int contractId, GenerateFactoringDepositsLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteFactoringContractLegacyAsync(int companyId, int contractId, string? user, CancellationToken cancellationToken = default);
}
