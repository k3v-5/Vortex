using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.OperatorCompensation.Dtos;

namespace Vortex.Application.Features.OperatorCompensation.Services;

public interface IOperatorCompensationService
{
    Task<OperatorCompensationDashboardKpis> GetDashboardKpisAsync(int companyId, CancellationToken cancellationToken = default);

    Task<List<OperatorWageCategoryDto>> GetWageCategoriesAsync(int companyId, CancellationToken cancellationToken = default);

    Task<OperatorWageCategoryDto> CreateWageCategoryAsync(CreateWageCategoryRequest request, CancellationToken cancellationToken = default);

    Task<List<OperatorWageScaleDto>> GetWageScalesAsync(int companyId, CancellationToken cancellationToken = default);

    Task<OperatorWageScaleDto> CreateWageScaleAsync(CreateWageScaleRequest request, CancellationToken cancellationToken = default);

    Task<List<OperatorWageMatrixRuleDto>> GetMatrixRulesAsync(int companyId, int? wageScaleId = null, CancellationToken cancellationToken = default);

    Task<OperatorWageMatrixRuleDto> CreateMatrixRuleAsync(CreateMatrixRuleRequest request, CancellationToken cancellationToken = default);

    Task<List<OperatorAgreementCompensationRuleDto>> GetAgreementCompensationRulesAsync(int companyId, CancellationToken cancellationToken = default);

    Task<OperatorAgreementCompensationRuleDto> CreateAgreementCompensationRuleAsync(CreateAgreementCompensationRuleRequest request, CancellationToken cancellationToken = default);

    Task<List<OperatorBaseSalaryConfigurationDto>> GetBaseSalaryConfigurationsAsync(int companyId, CancellationToken cancellationToken = default);

    Task<OperatorBaseSalaryConfigurationDto> UpdateBaseSalaryConfigurationAsync(UpdateBaseSalaryConfigRequest request, CancellationToken cancellationToken = default);

    Task<List<OperatorSuaAffiliationMovementDto>> GetSuaMovementsAsync(int companyId, string? status = null, CancellationToken cancellationToken = default);

    Task<OperatorSuaAffiliationMovementDto> RegisterSuaMovementAsync(RegisterSuaMovementRequest request, CancellationToken cancellationToken = default);

    Task<string> ExportSuaBatchFileAsync(int companyId, List<int> movementIds, CancellationToken cancellationToken = default);

    Task<List<OperatorDebtBalanceDto>> GetOperatorDebtsAsync(int companyId, int? employeeId = null, string? status = null, CancellationToken cancellationToken = default);

    Task<OperatorDebtBalanceDto> RegisterOperatorDebtAsync(RegisterOperatorDebtRequest request, CancellationToken cancellationToken = default);

    Task<OperatorDebtBalanceDto> ApplyDebtPaymentAsync(ApplyDebtPaymentRequest request, CancellationToken cancellationToken = default);

    Task<TripCompensationResultDto> CalculateOperatorTripPayAsync(CalculateOperatorTripPayRequest request, CancellationToken cancellationToken = default);

    Task<Vortex.Common.Results.Result<IReadOnlyList<Vortex.Application.Dtos.OperatorWageScaleLegacyDto>>> ListWageScalesLegacyAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.OperatorWageScaleLegacyDto>> GetWageScaleLegacyByIdAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.SaveOperatorWageScaleLegacyResultDto>> SaveWageScaleLegacyAsync(int companyId, Vortex.Application.Dtos.SaveOperatorWageScaleLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Vortex.Common.Results.Result<string>> DeleteWageScaleLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);
}
