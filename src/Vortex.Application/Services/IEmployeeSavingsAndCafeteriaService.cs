using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;

namespace Vortex.Application.Services;

public interface IEmployeeSavingsAndCafeteriaService
{

    Task<IEnumerable<SavingsContributionRecordDto>> GetContributionsAsync(int? companyId = null, string? status = null, CancellationToken cancellationToken = default);
    Task<SavingsContributionRecordDto> CreateContributionAsync(CreateSavingsContributionRequest request, int? companyId = null, CancellationToken cancellationToken = default);
    Task<SavingsContributionRecordDto> AuthorizeContributionAsync(AuthorizeSavingsContributionRequest request, int? companyId = null, CancellationToken cancellationToken = default);
    Task<int> BatchAuthorizeContributionsAsync(BatchAuthorizeContributionsRequest request, int? companyId = null, CancellationToken cancellationToken = default);

    Task<IEnumerable<SavingsPeriodCycleDto>> GetSavingsCyclesAsync(int? companyId = null, string? status = null, CancellationToken cancellationToken = default);
    Task<SavingsPeriodCycleDto?> GetSavingsCycleByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default);
    Task<SavingsPeriodCycleDto> CreateSavingsCycleAsync(CreateSavingsPeriodCycleRequest request, int? companyId = null, CancellationToken cancellationToken = default);
    Task<int> EnrollAllEmployeesToCycleAsync(EnrollAllEmployeesToSavingsCycleRequest request, int? companyId = null, CancellationToken cancellationToken = default);

    Task<IEnumerable<SavingsLoanApplicationDto>> GetLoansAsync(int? companyId = null, string? status = null, CancellationToken cancellationToken = default);
    Task<SavingsLoanApplicationDto?> GetLoanByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default);
    Task<SavingsLoanApplicationDto> RequestLoanAsync(RequestSavingsLoanApplication request, int? companyId = null, CancellationToken cancellationToken = default);
    Task<SavingsLoanApplicationDto> TripartiteApproveLoanAsync(TripartiteApproveLoanRequest request, int? companyId = null, CancellationToken cancellationToken = default);
    Task<SavingsLoanApplicationDto> RecordLoanPaymentAsync(RecordLoanPaymentRequest request, int? companyId = null, CancellationToken cancellationToken = default);

    Task<IEnumerable<FinancialRunProjectionDto>> GetFinancialRunProjectionsAsync(int savingsPeriodId, int? companyId = null, CancellationToken cancellationToken = default);
    Task<FinancialRunProjectionDto> GenerateFinancialRunProjectionAsync(int savingsAccountId, int? companyId = null, CancellationToken cancellationToken = default);

    Task<IEnumerable<CafeteriaMenuItemDto>> GetCafeteriaMenuItemsAsync(int? companyId = null, bool onlyAvailable = false, CancellationToken cancellationToken = default);
    Task<CafeteriaMenuItemDto?> GetCafeteriaMenuItemByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default);
    Task<CafeteriaMenuItemDto> CreateCafeteriaMenuItemAsync(CreateCafeteriaMenuItemRequest request, int? companyId = null, CancellationToken cancellationToken = default);
    Task<CafeteriaMenuItemDto> UpdateCafeteriaMenuItemAsync(int id, UpdateCafeteriaMenuItemRequest request, int? companyId = null, CancellationToken cancellationToken = default);
    Task<bool> DeleteCafeteriaMenuItemAsync(int id, int? companyId = null, CancellationToken cancellationToken = default);

    Task<IEnumerable<CafeteriaMealTicketDto>> GetMealTicketsAsync(int? companyId = null, string? status = null, CancellationToken cancellationToken = default);
    Task<CafeteriaMealTicketDto> IssueMealTicketAsync(IssueMealTicketRequest request, int? companyId = null, CancellationToken cancellationToken = default);
    Task<CafeteriaMealTicketDto> ConfirmMealTicketConsumptionAsync(ConfirmMealTicketConsumptionRequest request, int? companyId = null, CancellationToken cancellationToken = default);
    Task<CafeteriaMealTicketLegacyDto?> GetMealTicketByIdLegacyAsync(int id, int? companyId = null, CancellationToken cancellationToken = default);
    Task<CafeteriaMealTicketLegacyDto> IssueMealTicketLegacyAsync(IssueCafeteriaMealTicketLegacyRequest request, int? companyId = null, CancellationToken cancellationToken = default);
    Task<string> DeleteMealTicketLegacyAsync(int id, string? user = null, int? companyId = null, CancellationToken cancellationToken = default);

    Task<IEnumerable<OperatorAnnualSocialSecurityDeductionDto>> GetOperatorAnnualDeductionsAsync(int fiscalYear, int? companyId = null, CancellationToken cancellationToken = default);
    Task<OperatorAnnualSocialSecurityDeductionDto> CalculateOperatorAnnualDeductionAsync(CalculateOperatorAnnualDeductionRequest request, int? companyId = null, CancellationToken cancellationToken = default);

    Task<Vortex.Common.Results.Result<CafeteriaDiningMenuItemDto>> GetDiningMenuItemLegacyByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default);
    Task<Vortex.Common.Results.Result<System.Collections.Generic.IReadOnlyList<CafeteriaDiningMenuItemDto>>> ListDiningMenuItemsLegacyAsync(int? companyId = null, CancellationToken cancellationToken = default);
    Task<Vortex.Common.Results.Result<CafeteriaDiningMenuItemDto>> SaveDiningMenuItemLegacyAsync(SaveCafeteriaDiningMenuItemRequest request, string? user = null, int? companyId = null, CancellationToken cancellationToken = default);
    Task<Vortex.Common.Results.Result<string>> DeleteDiningMenuItemLegacyAsync(int id, string? user = null, int? companyId = null, CancellationToken cancellationToken = default);
    Task<Vortex.Common.Results.Result<string>> ClearDiningMenuItemPhotoLegacyAsync(int id, string? user = null, int? companyId = null, CancellationToken cancellationToken = default);
}
