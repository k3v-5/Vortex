using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.ImssAffiliation.DTOs;

namespace Vortex.Application.Features.ImssAffiliation.Services;

public interface IImssAffiliationService
{

    Task<Result<IReadOnlyList<ImssAffiliationMovementDto>>> GetMovementsAsync(string? movementType = null, string? status = null, CancellationToken cancellationToken = default);
    Task<Result<ImssAffiliationMovementDto>> GetMovementByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<ImssAffiliationMovementDto>> CreateMovementAsync(CreateImssAffiliationMovementRequest request, CancellationToken cancellationToken = default);
    Task<Result<ImssAffiliationMovementDto>> UpdateMovementStatusAsync(int id, UpdateImssMovementStatusRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> GenerateIdseBatchAsync(List<int> movementIds, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<EmployeeMedicalDisabilityDto>>> GetDisabilitiesAsync(string? branch = null, string? status = null, CancellationToken cancellationToken = default);
    Task<Result<EmployeeMedicalDisabilityDto>> GetDisabilityByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<EmployeeMedicalDisabilityDto>> CreateDisabilityAsync(CreateMedicalDisabilityRequest request, CancellationToken cancellationToken = default);
    Task<Result<EmployeeMedicalDisabilityDto>> AuditDisabilityAsync(int id, AuditMedicalDisabilityRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<OperatorSalaryCategoryDto>>> GetSalaryCategoriesAsync(CancellationToken cancellationToken = default);
    Task<Result<OperatorSalaryCategoryDto>> CreateSalaryCategoryAsync(CreateOperatorSalaryCategoryRequest request, CancellationToken cancellationToken = default);
    Task<Result<LegacyOperatorSalaryAccountCategoryDto>> GetSalaryCategoryByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<LegacyOperatorSalaryAccountCategoryDto>> SaveLegacySalaryAccountCategoryAsync(SaveLegacyOperatorSalaryAccountCategoryRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteLegacySalaryAccountCategoryAsync(int id, string? user, CancellationToken cancellationToken = default);
    Task<Result<LegacyOperatorClassificationDto>> GetOperatorClassificationByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<LegacyOperatorClassificationDto>> SaveLegacyOperatorClassificationAsync(SaveLegacyOperatorClassificationRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteLegacyOperatorClassificationAsync(int id, string? user, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<PayrollDeductionConceptDto>>> GetDeductionConceptsAsync(CancellationToken cancellationToken = default);
    Task<Result<PayrollDeductionConceptDto>> CreateDeductionConceptAsync(CreatePayrollDeductionConceptRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<GroupDeductionRuleDto>>> GetGroupDeductionRulesAsync(string? targetGroup = null, CancellationToken cancellationToken = default);
    Task<Result<GroupDeductionRuleDto>> CreateGroupDeductionRuleAsync(CreateGroupDeductionRuleRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<MinimumWageRateDto>>> GetMinimumWageRatesAsync(int? year = null, CancellationToken cancellationToken = default);
    Task<Result<MinimumWageRateDto>> CreateMinimumWageRateAsync(CreateMinimumWageRateRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<AlimonyPensionOrderDto>>> GetAlimonyOrdersAsync(string? status = null, CancellationToken cancellationToken = default);
    Task<Result<AlimonyPensionOrderDto>> GetAlimonyOrderByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<AlimonyPensionOrderDto>> CreateAlimonyOrderAsync(CreateAlimonyPensionOrderRequest request, CancellationToken cancellationToken = default);
    Task<Result<AlimonyPensionOrderDto>> UpdateAlimonyOrderStatusAsync(int id, UpdateAlimonyPensionStatusRequest request, CancellationToken cancellationToken = default);

    Task<Result<ImssAffiliationSummaryDto>> GetSummaryAsync(CancellationToken cancellationToken = default);
}
