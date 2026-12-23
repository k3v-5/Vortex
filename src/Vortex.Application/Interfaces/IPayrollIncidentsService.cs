using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface IPayrollIncidentsService
{

    Task<Result<List<PayrollIncidentTypeDto>>> GetIncidentTypesAsync(int companyId, CancellationToken ct = default);
    Task<Result<PayrollIncidentTypeDto>> GetIncidentTypeByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<PayrollIncidentTypeDto>> CreateIncidentTypeAsync(int companyId, CreatePayrollIncidentTypeRequest request, string user, CancellationToken ct = default);
    Task<Result<PayrollIncidentTypeDto>> UpdateIncidentTypeAsync(int id, int companyId, UpdatePayrollIncidentTypeRequest request, string user, CancellationToken ct = default);

    Task<Result<List<ClientOperationalIncidentTypeDto>>> GetClientIncidentTypesAsync(int companyId, CancellationToken ct = default);
    Task<Result<ClientOperationalIncidentTypeDto>> CreateClientIncidentTypeAsync(int companyId, CreateClientOperationalIncidentTypeRequest request, string user, CancellationToken ct = default);

    Task<Result<List<IncidentAuthorizationEmailRuleDto>>> GetAuthorizationEmailRulesAsync(int companyId, CancellationToken ct = default);
    Task<Result<IncidentAuthorizationEmailRuleDto>> UpdateAuthorizationEmailRuleAsync(int companyId, UpsertIncidentAuthorizationEmailRuleRequest request, string user, CancellationToken ct = default);
    Task<Result<IncidentAuthorizationEmailRuleLegacyDto>> GetAuthorizationEmailRuleByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<IncidentAuthorizationEmailRuleLegacyDto>> SaveAuthorizationEmailRuleLegacyAsync(int companyId, SaveIncidentAuthorizationEmailRuleLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteAuthorizationEmailRuleLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<List<AguinaldoIncidentImpactConfigDto>>> GetAguinaldoImpactConfigsAsync(int companyId, CancellationToken ct = default);
    Task<Result<AguinaldoIncidentImpactConfigDto>> UpdateAguinaldoImpactConfigAsync(int companyId, UpsertAguinaldoIncidentImpactConfigRequest request, string user, CancellationToken ct = default);

    Task<Result<List<IndividualScheduledBonusDeductionDto>>> GetScheduledBonusDeductionsAsync(int companyId, int? employeeId = null, string? status = null, CancellationToken ct = default);
    Task<Result<IndividualScheduledBonusDeductionDto>> GetScheduledBonusDeductionByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<IndividualScheduledBonusDeductionDto>> CreateScheduledBonusDeductionAsync(int companyId, CreateIndividualScheduledBonusDeductionRequest request, string user, CancellationToken ct = default);

    Task<Result<List<IndividualBonusDeductionAdjustmentDto>>> GetAdjustmentsByScheduledIdAsync(int scheduledId, int companyId, CancellationToken ct = default);
    Task<Result<IndividualBonusDeductionAdjustmentDto>> GetAdjustmentByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<IndividualBonusDeductionAdjustmentDto>> ApplyIndividualAdjustmentAsync(int companyId, ApplyIndividualAdjustmentRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteAdjustmentAsync(int id, int companyId, string user, CancellationToken ct = default);

    Task<Result<List<PayrollConceptLayoutBatchDto>>> GetLayoutBatchesAsync(int companyId, int? periodId = null, CancellationToken ct = default);
    Task<Result<List<PayrollConceptLayoutItemDto>>> GetLayoutBatchItemsAsync(int batchId, int companyId, CancellationToken ct = default);
    Task<Result<PayrollConceptLayoutBatchDto>> ProcessLayoutBatchAsync(int companyId, ProcessPayrollLayoutRequest request, string user, CancellationToken ct = default);

    Task<Result<List<NonFiscalPayrollTreasuryDisbursementDto>>> GetNonFiscalDisbursementsAsync(int companyId, int? periodId = null, CancellationToken ct = default);
    Task<Result<NonFiscalPayrollTreasuryDisbursementDto>> CreateNonFiscalDisbursementAsync(int companyId, CreateNonFiscalTreasuryDisbursementRequest request, CancellationToken ct = default);
    Task<Result<List<NonFiscalPayrollAccountPayableDto>>> GetNonFiscalAccountsPayableAsync(int companyId, int? periodId = null, CancellationToken ct = default);

    Task<Result<List<DepartmentPayrollSummaryDto>>> GetDepartmentSummariesAsync(int companyId, int? periodId = null, CancellationToken ct = default);
    Task<Result<List<CostCenterPayrollSummaryDto>>> GetCostCenterSummariesAsync(int companyId, int? periodId = null, CancellationToken ct = default);
    Task<Result<PayrollIncidentsKpiSummaryDto>> GetKpiSummaryAsync(int companyId, CancellationToken ct = default);

    Task<Result<IndividualBonusDeductionLegacyDto>> GetIndividualBonusDeductionByIdLegacyAsync(int companyId, int id, int tipo, CancellationToken ct = default);
    Task<Result<bool>> ValidateIndividualDateAmountAsync(ValidateIndividualBonusAmountRequest request, CancellationToken ct = default);
    Task<Result<IndividualBonusDeductionLegacyDto>> SaveIndividualBonusDeductionLegacyAsync(SaveIndividualBonusDeductionLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> SuspendOrReactivateIndividualBonusDeductionLegacyAsync(int companyId, int id, int employeeId, string user, CancellationToken ct = default);
    Task<Result<IndividualBonusDeductionLegacyDto>> UpdateIndividualBonusAccountLegacyAsync(UpdateIndividualBonusAccountRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteIndividualBonusDeductionLegacyAsync(int companyId, int id, int tipo, string user, CancellationToken ct = default);

    Task<Result<PayrollLayoutUploadResultDto>> UploadPayrollConceptLayoutLegacyAsync(string layoutCategory, UploadPayrollConceptLayoutLegacyRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<PayrollLayoutHeaderLegacyDto>>> ListPayrollLayoutHeadersLegacyAsync(string layoutCategory, int companyId, string? user = null, int? noNomina = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<PayrollLayoutDetailLegacyDto>>> ListPayrollLayoutDetailsLegacyAsync(string layoutCategory, int companyId, int layoutId, string? trabajador = null, int? noNomina = null, string? concepto = null, CancellationToken ct = default);
    Task<Result<PayrollLayoutDetailLegacyDto>> TogglePayrollLayoutDetailEnabledLegacyAsync(int companyId, int detailId, bool enabled, string user, CancellationToken ct = default);
    Task<Result<string>> DeletePayrollLayoutDetailLegacyAsync(string layoutCategory, int companyId, int detailId, string user, CancellationToken ct = default);
    Task<Result<string>> DeletePayrollLayoutHeaderLegacyAsync(string layoutCategory, int companyId, int layoutId, string user, CancellationToken ct = default);

    Task<Result<PayrollLayoutUploadResultDto>> UploadPayrollUsaLayoutLegacyAsync(UploadPayrollUsaLayoutLegacyRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<PayrollUsaLayoutHeaderLegacyDto>>> ListPayrollUsaLayoutHeadersLegacyAsync(int companyId, string? user = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<AguinaldoIncidentImpactConfigDto>>> ListAguinaldoPtuIncidencesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<AguinaldoIncidentImpactConfigDto>> ToggleAguinaldoPtuIncidenceFlagLegacyAsync(int companyId, int id, string targetFlag, bool enabled, string user, CancellationToken ct = default);

    Task<Result<PayrollIncidentTypeRuleStatusDto>> GetIncidentTypeReturnRuleStatusLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<PayrollIncidentTypeLegacyDto>>> ListIncidentTypesLegacyAsync(int companyId, string? filtro = null, CancellationToken ct = default);
    Task<Result<PayrollIncidentTypeLegacyDto>> GetIncidentTypeByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<PayrollIncidentTypeLegacyDto>> SaveIncidentTypeLegacyAsync(int companyId, SavePayrollIncidentTypeLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteIncidentTypeLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
}
