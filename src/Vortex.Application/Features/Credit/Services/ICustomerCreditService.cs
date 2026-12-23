using Vortex.Application.Features.Credit.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Common;
using Vortex.Domain.Policies;

namespace Vortex.Application.Features.Credit.Services;

public interface ICustomerCreditService
{
    Task<Result<IReadOnlyList<CustomerDto>>> GetCustomersAsync(int companyId, string? search = null, bool? onlyBlocked = null, CancellationToken cancellationToken = default);
    Task<Result<CustomerDto>> GetCustomerByIdAsync(int companyId, int customerId, CancellationToken cancellationToken = default);
    Task<Result<CustomerDto>> CreateCustomerAsync(CreateCustomerRequest request, CancellationToken cancellationToken = default);
    Task<Result<CustomerCreditProfileDto>> UpdateCreditProfileAsync(int customerId, UpdateCreditProfileRequest request, CancellationToken cancellationToken = default);
    Task<Result<CustomerCreditProfileDto>> ToggleCreditBlockAsync(int customerId, ToggleCreditBlockRequest request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<CustomerAgingReport>>> GetAgingReportAsync(int companyId, DateTime? asOfDateUtc = null, CancellationToken cancellationToken = default);
    Task<Result<AgingSummaryKpiDto>> GetAgingKpisAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<PendingCustomerInvoiceDto>>> GetPendingInvoicesAsync(int companyId, int customerId, CancellationToken cancellationToken = default);
    Task<Result<CustomerPaymentApplicationDto>> ApplyPaymentAsync(ApplyCustomerPaymentRequest request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<CustomerPaymentApplicationDto>>> GetPaymentApplicationsAsync(int companyId, int? customerId = null, int? invoiceId = null, CancellationToken cancellationToken = default);
    Task<Result<CreditAvailabilityCheck>> ValidateCreditForOrderAsync(int companyId, int customerId, decimal orderAmount, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.CustomerCreditValidationRuleDto>>> ListCustomerValidationRulesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CustomerCreditValidationRuleDto>> SaveCustomerValidationRuleCatalogLegacyAsync(Vortex.Application.Dtos.SaveCustomerCreditValidationRuleRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.CustomerValidationRuleAssignmentDto>>> ListCustomerAssignedRulesLegacyAsync(int companyId, int customerId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CustomerValidationRuleAssignmentDto>> AssignCustomerValidationRuleLegacyAsync(Vortex.Application.Dtos.AssignCustomerValidationRuleRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CustomerCreditControlCheckLegacyDto>> ValidateCustomerCreditControlLegacyAsync(Vortex.Application.Dtos.ValidateCustomerCreditControlLegacyRequest request, CancellationToken ct = default);
}
