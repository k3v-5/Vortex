using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;

namespace Vortex.Application.Interfaces;

public interface ISpecializedOperationsPayrollService
{
    Task<SpecializedOperationsKpiSummaryDto> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default);

    Task<IReadOnlyList<OperatorSchoolPeriodDto>> GetOperatorSchoolPeriodsAsync(int companyId, int? fiscalYear = null, CancellationToken ct = default);
    Task<OperatorSchoolPeriodDto> CreateOperatorSchoolPeriodAsync(int companyId, CreateOperatorSchoolPeriodRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<OperatorSchoolTariffDto>> GetOperatorSchoolTariffsAsync(int companyId, int? fiscalYear = null, CancellationToken ct = default);
    Task<OperatorSchoolTariffDto> UpsertOperatorSchoolTariffAsync(int companyId, UpsertOperatorSchoolTariffRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<OperatorSchoolReceiptDto>> GetOperatorSchoolReceiptsAsync(int companyId, int periodId, CancellationToken ct = default);
    Task<OperatorSchoolReceiptDto> CalculateCadetPayrollAsync(int companyId, CalculateCadetPayrollRequest request, CancellationToken ct = default);
    Task<OperatorSchoolPeriodDto> AuthorizeOperatorSchoolPeriodAsync(int companyId, AuthorizeBatchRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<CargoLashingPeriodDto>> GetCargoLashingPeriodsAsync(int companyId, int? fiscalYear = null, CancellationToken ct = default);
    Task<CargoLashingPeriodDto> CreateCargoLashingPeriodAsync(int companyId, CreateCargoLashingPeriodRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<CargoLashingTariffDto>> GetCargoLashingTariffsAsync(int companyId, int? fiscalYear = null, CancellationToken ct = default);
    Task<CargoLashingTariffDto> UpsertCargoLashingTariffAsync(int companyId, UpsertCargoLashingTariffRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<CargoLashingReceiptDto>> GetCargoLashingReceiptsAsync(int companyId, int periodId, CancellationToken ct = default);
    Task<CargoLashingReceiptDto> CalculateCargoLashingPayrollAsync(int companyId, CalculateCargoLashingPayrollRequest request, CancellationToken ct = default);
    Task<CargoLashingPeriodDto> AuthorizeCargoLashingPeriodAsync(int companyId, AuthorizeBatchRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<SpecializedBonusRuleDto>> GetProductivityBonusRulesAsync(int companyId, CancellationToken ct = default);
    Task<SpecializedBonusRuleDto> UpsertProductivityBonusRuleAsync(int companyId, UpsertProductivityBonusRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<CorporateBenefitPackageDto>> GetCorporateBenefitPackagesAsync(int companyId, CancellationToken ct = default);
    Task<CorporateBenefitPackageDto> UpsertCorporateBenefitPackageAsync(int companyId, UpsertBenefitPackageRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<FleetGroupDeductionDto>> GetFleetGroupDeductionsAsync(int companyId, CancellationToken ct = default);
    Task<FleetGroupDeductionDto> UpsertFleetGroupDeductionAsync(int companyId, UpsertFleetGroupDeductionRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<ExtraordinaryReceiptDto>> GetExtraordinaryReceiptsAsync(int companyId, string? status = null, CancellationToken ct = default);
    Task<ExtraordinaryReceiptDto> CreateExtraordinaryReceiptAsync(int companyId, CreateExtraordinaryReceiptRequest request, CancellationToken ct = default);
    Task<ExtraordinaryReceiptDto> AuthorizeExtraordinaryReceiptAsync(int companyId, int receiptId, string? soxSecurityToken, CancellationToken ct = default);

    Task<IReadOnlyList<UnionDeathBenefitSupportDto>> GetUnionSupportsAsync(int companyId, CancellationToken ct = default);
    Task<UnionDeathBenefitSupportDto> CreateUnionSupportAsync(int companyId, CreateUnionSupportRequest request, CancellationToken ct = default);
    Task<bool> ToggleSuspendUnionSupportAsync(int companyId, int supportId, bool suspend, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<IReadOnlyList<SpecializedPayrollPeriodLegacyDto>>> GetCargoLashingPeriodsLegacyAsync(int companyId, int? fiscalYear = null, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<SpecializedPayrollPeriodLegacyDto>> GetCargoLashingPeriodLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<SpecializedPayrollPeriodLegacyDto>> SaveCargoLashingPeriodLegacyAsync(SaveSpecializedPayrollPeriodLegacyRequest request, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<string>> DeleteCargoLashingPeriodLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Vortex.Common.Results.Result<IReadOnlyList<SpecializedPayrollPeriodLegacyDto>>> GetOperatorSchoolPeriodsLegacyAsync(int companyId, int? fiscalYear = null, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<SpecializedPayrollPeriodLegacyDto>> GetOperatorSchoolPeriodLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<SpecializedPayrollPeriodLegacyDto>> SaveOperatorSchoolPeriodLegacyAsync(SaveSpecializedPayrollPeriodLegacyRequest request, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<string>> DeleteOperatorSchoolPeriodLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Vortex.Common.Results.Result<int>> GetActiveOperatorsCountForSupportLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<IReadOnlyList<DeathBenefitSupportLegacyRowDto>>> GetDeathBenefitSupportsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<DeathBenefitSupportLegacyRowDto>> GenerateDeathBenefitSupportLegacyAsync(GenerateDeathBenefitSupportLegacyRequest request, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<string>> CancelDeathBenefitSupportLegacyAsync(CancelDeathBenefitSupportLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.191: L1031 & L1032 Amarradores
    Task<Vortex.Common.Results.Result<CargoLashingGroupedReceiptsReportLegacyDto>> QueryCargoLashingGroupedReceiptsLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? mode = "pendientes", string? workerSearch = null, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<int>> StampAndGroupCargoLashingReceiptsLegacyAsync(BatchCargoLashingReceiptIdsLegacyRequest request, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<string>> RecordCargoLashingMailStatusLegacyAsync(UpdateCargoLashingMailStatusLegacyRequest request, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<CargoLashingGroupedPayrollSummaryLegacyDto>> QueryCargoLashingGroupedPayrollSummaryLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, CancellationToken ct = default);
}
