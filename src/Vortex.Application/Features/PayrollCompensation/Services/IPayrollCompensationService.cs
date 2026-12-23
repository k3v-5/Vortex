using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.PayrollCompensation.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.PayrollCompensation.Services;

public interface IPayrollCompensationService
{
    Task<Result<PayrollCompensationKpiSummaryDto>> GetKpiSummaryAsync(int companyId, CancellationToken ct = default);

    Task<PagedResult<AnnualBonusBatchDto>> GetBonusBatchesAsync(int companyId, int page, int pageSize, CancellationToken ct = default);

    Task<PagedResult<AnnualBonusEmployeeReceiptDto>> GetBonusReceiptsAsync(int companyId, int? batchId, int page, int pageSize, CancellationToken ct = default);

    Task<Result<AnnualBonusBatchDto>> CalculateAnnualBonusBatchAsync(int companyId, CalculateBonusBatchRequest request, CancellationToken ct = default);

    Task<Result<AnnualBonusBatchDto>> AuthorizeAnnualBonusBatchAsync(int companyId, int batchId, string authorizedBy, CancellationToken ct = default);

    Task<Result<AnnualBonusBatchDto>> StampAnnualBonusBatchAsync(int companyId, int batchId, CancellationToken ct = default);

    Task<Result<AnnualBonusEmployeeReceiptDto>> AdjustBonusReceiptAsync(int companyId, AdjustBonusReceiptRequest request, CancellationToken ct = default);

    Task<PagedResult<EmploymentSeveranceSettlementDto>> GetSeveranceSettlementsAsync(int companyId, int page, int pageSize, CancellationToken ct = default);

    Task<Result<EmploymentSeveranceSettlementDto>> CalculateSeveranceSettlementAsync(int companyId, CalculateSeveranceRequest request, CancellationToken ct = default);

    Task<Result<EmploymentSeveranceSettlementDto>> ApproveSeveranceSettlementAsync(int companyId, ApproveSeveranceRequest request, CancellationToken ct = default);

    Task<Result<EmploymentSeveranceSettlementDto>> DisperseSeveranceSettlementAsync(int companyId, DisperseSeveranceRequest request, CancellationToken ct = default);

    Task<PagedResult<PayrollScheduledDeductionDto>> GetScheduledDeductionsAsync(int companyId, int page, int pageSize, CancellationToken ct = default);

    Task<Result<PayrollScheduledDeductionDto>> UpdateDeductionBalanceAsync(int companyId, UpdateDeductionBalanceRequest request, CancellationToken ct = default);

    Task<PagedResult<ChildSupportAlimonyRetentionDto>> GetAlimonyRetentionsAsync(int companyId, int page, int pageSize, CancellationToken ct = default);

    Task<Result<ChildSupportAlimonyRetentionDto>> CreateAlimonyRetentionAsync(int companyId, CreateAlimonyRetentionRequest request, CancellationToken ct = default);

    Task<PagedResult<FonacotRetentionCreditDto>> GetFonacotCreditsAsync(int companyId, int page, int pageSize, CancellationToken ct = default);

    Task<Result<int>> ImportFonacotLayoutAsync(int companyId, ImportFonacotLayoutRequest request, CancellationToken ct = default);

    Task<PagedResult<SeniorityBenefitMatrixDto>> GetSeniorityMatrixAsync(int companyId, CancellationToken ct = default);

    Task<PagedResult<LegacyDeductionDto>> GetLegacyDeductionsPagedAsync(int companyId, int page, int pageSize, string? filter, CancellationToken ct = default);
    Task<Result<LegacyDeductionDto>> GetLegacyDeductionByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<LegacyDeductionDto>> SaveLegacyDeductionAsync(SaveLegacyDeductionRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteLegacyDeductionAsync(int id, int companyId, string user, CancellationToken ct = default);
    Task<PagedResult<LegacyDeductionDto>> PickLegacyDeductionsAsync(string? filter, int companyId, int page = 1, int pageSize = 20, CancellationToken ct = default);

    Task<PagedResult<DeductionGroupDto>> GetDeductionGroupsPagedAsync(int companyId, int page, int pageSize, string? filter, CancellationToken ct = default);
    Task<Result<DeductionGroupDto>> SaveDeductionGroupAsync(SaveDeductionGroupRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteDeductionGroupAsync(int id, int companyId, string user, CancellationToken ct = default);
    Task<PagedResult<DeductionGroupDto>> PickDeductionGroupsAsync(string? filter, int companyId, int page = 1, int pageSize = 20, CancellationToken ct = default);
    Task<List<DeductionGroupDto>> GetDeductionGroupsCatalogAsync(int companyId, CancellationToken ct = default);

    Task<List<GroupPercentageDto>> GetGroupPercentagesAsync(int companyId, int? groupId, CancellationToken ct = default);
    Task<Result<GroupPercentageDto>> SaveGroupPercentageAsync(SaveGroupPercentageRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteGroupPercentageAsync(int id, int companyId, string user, CancellationToken ct = default);

    Task<List<OperatorGroupPercentageDto>> GetOperatorGroupPercentagesAsync(int companyId, int operatorEmployeeId, CancellationToken ct = default);
    Task<Result<OperatorGroupPercentageDto>> SaveOperatorGroupPercentageAsync(SaveOperatorGroupPercentageRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteOperatorGroupPercentageAsync(int id, int companyId, string user, CancellationToken ct = default);

    Task<List<DeductionByGroupDto>> GetDeductionsByGroupAsync(int companyId, int? groupId, CancellationToken ct = default);
    Task<Result<DeductionByGroupDto>> SaveDeductionByGroupAsync(SaveDeductionByGroupRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteDeductionByGroupAsync(int id, int companyId, string user, CancellationToken ct = default);

    Task<List<OperatorDeductionByGroupDto>> GetOperatorDeductionsByGroupAsync(int companyId, int operatorEmployeeId, int? groupId, CancellationToken ct = default);
    Task<Result<OperatorDeductionByGroupDto>> SaveOperatorDeductionByGroupAsync(SaveOperatorDeductionByGroupRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteOperatorDeductionByGroupAsync(int id, int companyId, string user, CancellationToken ct = default);

    Task<List<AnnualCollectionGlobalDto>> GetAnnualCollectionsGlobalAsync(int companyId, CancellationToken ct = default);
    Task<Result<AnnualCollectionGlobalDto>> SaveAnnualCollectionGlobalAsync(SaveAnnualCollectionGlobalRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteAnnualCollectionGlobalAsync(int id, int companyId, string user, CancellationToken ct = default);

    Task<List<AnnualCollectionOperatorDto>> GetAnnualCollectionsOperatorAsync(int companyId, int operatorEmployeeId, CancellationToken ct = default);
    Task<Result<AnnualCollectionOperatorDto>> SaveAnnualCollectionOperatorAsync(SaveAnnualCollectionOperatorRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteAnnualCollectionOperatorAsync(int id, int companyId, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.TraineeSchoolPayrollConceptLegacyDto>> SaveTraineeSchoolPayrollConceptLegacyAsync(Vortex.Application.Dtos.SaveTraineeSchoolPayrollConceptLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteTraineeSchoolPayrollConceptLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TraineeSchoolPayrollConceptLegacyDto>> GetTraineeSchoolPayrollConceptByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.IReadOnlyList<Vortex.Application.Dtos.TraineeSchoolPayrollConceptLegacyDto>>> GetTraineeSchoolPayrollConceptsLegacyAsync(int companyId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.AguinaldoTreasuryReceiptItemLegacyDto>>> ListAguinaldoTreasuryItemsLegacyAsync(bool esFiscal, Vortex.Application.Dtos.AguinaldoTreasuryFilterLegacyDto filter, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AguinaldoTreasuryDepositLayoutResultDto>> GenerateAguinaldoTreasuryDepositLayoutLegacyAsync(bool esFiscal, Vortex.Application.Dtos.GenerateAguinaldoTreasuryDepositLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AguinaldoTreasuryReferenceResultDto>> SaveAguinaldoTreasuryReferenceLegacyAsync(bool esFiscal, Vortex.Application.Dtos.SaveAguinaldoTreasuryReferenceLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteAguinaldoTreasuryDepositLegacyAsync(bool esFiscal, int companyId, int depositId, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteAguinaldoTreasuryReferenceLegacyAsync(bool esFiscal, int companyId, int depositId, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollCategoryLegacyDto>>> ListPayrollCategoriesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollCategoryLegacyDto>> SavePayrollCategoryLegacyAsync(Vortex.Application.Dtos.SavePayrollCategoryLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeletePayrollCategoryLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollCategoryBonusLegacyDto>>> ListPayrollCategoryBonusesLegacyAsync(int companyId, int categoryId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollCategoryBonusLegacyDto>> SavePayrollCategoryBonusLegacyAsync(Vortex.Application.Dtos.SavePayrollCategoryBonusLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeletePayrollCategoryBonusLegacyAsync(int companyId, int bonusId, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollCatalogLegacyDto>>> ListPayrollCatalogsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollCatalogLegacyDto>> GetPayrollCatalogByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollCatalogLegacyDto>> SavePayrollCatalogLegacyAsync(Vortex.Application.Dtos.SavePayrollCatalogLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeletePayrollCatalogLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<string>> GetNextGlobalDeductionCodeLegacyAsync(int companyId, int tipoConcepto = 1, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollGlobalConceptLegacyDto>>> ListGlobalDeductionConceptsLegacyAsync(int companyId, int tipoConcepto = 0, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollGlobalConceptLegacyDto>> GetGlobalDeductionConceptByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollGlobalConceptLegacyDto>> SaveGlobalDeductionConceptLegacyAsync(Vortex.Application.Dtos.SavePayrollGlobalConceptLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteGlobalDeductionConceptLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollGlobalConceptLegacyDto>>> ListAvailableGlobalConceptsForCompanyLegacyAsync(int companyId, int tipo, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollCompanyConceptAssignmentLegacyDto>>> ListCompanyConceptAssignmentsLegacyAsync(int companyId, int tipo, CancellationToken ct = default);
    Task<Result<string>> AssignCompanyConceptsLegacyAsync(Vortex.Application.Dtos.AssignPayrollCompanyConceptsLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> UpdateCompanyConceptAccountLegacyAsync(Vortex.Application.Dtos.UpdateCompanyConceptAccountLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteCompanyConceptAssignmentLegacyAsync(int companyId, int assignmentId, int tipo, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.FiniquitoTreasuryReceiptItemLegacyDto>>> ListFiniquitoTreasuryItemsLegacyAsync(bool esFiscal, Vortex.Application.Dtos.FiniquitoTreasuryFilterLegacyDto filter, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.FiniquitoTreasuryDepositLayoutResultDto>> GenerateFiniquitoTreasuryDepositLayoutLegacyAsync(bool esFiscal, Vortex.Application.Dtos.GenerateFiniquitoTreasuryDepositLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.FiniquitoTreasuryReferenceResultDto>> SaveFiniquitoTreasuryReferenceLegacyAsync(bool esFiscal, Vortex.Application.Dtos.SaveFiniquitoTreasuryReferenceLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.FiniquitoTreasuryReferenceResultDto>> SaveFiniquitoTreasuryMassiveReferenceLegacyAsync(bool esFiscal, Vortex.Application.Dtos.SaveFiniquitoTreasuryMassiveReferenceLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteFiniquitoTreasuryDepositLegacyAsync(bool esFiscal, int companyId, int depositId, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteFiniquitoTreasuryReferenceLegacyAsync(bool esFiscal, int companyId, int depositId, string user, CancellationToken ct = default);
    Task<Result<int>> RegenerateFiniquitoTreasuryPolicyLegacyAsync(int companyId, int depositId, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<FonacotRetentionCreditDto>>> ListFonacotWorkersLegacyAsync(int companyId, string? noFonacot, string? trabajador, string? rfc, string? noCredito, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.CompanyStateTaxLegacyDto>> GetCompanyStateTaxLegacyAsync(int companyId, int id = 0, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CompanyStateTaxLegacyDto>> SaveCompanyStateTaxLegacyAsync(Vortex.Application.Dtos.SaveCompanyStateTaxLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteCompanyStateTaxLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    // Sub-lot D-01.77 Legacy Parity
    Task<Result<Vortex.Application.Dtos.CalculatePerceptionTopResultDto>> CalculatePerceptionTopLegacyAsync(int companyId, decimal monto, string tipo, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollGlobalPerceptionLegacyDto>>> ListGlobalPerceptionsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollGlobalPerceptionLegacyDto>> GetGlobalPerceptionByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollGlobalPerceptionLegacyDto>> SaveGlobalPerceptionLegacyAsync(Vortex.Application.Dtos.SavePayrollGlobalPerceptionLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteGlobalPerceptionLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollPeriodicityLegacyDto>>> ListPeriodicitiesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollPeriodicityLegacyDto>> GetPeriodicityByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollPeriodicityLegacyDto>> SavePeriodicityLegacyAsync(Vortex.Application.Dtos.SavePayrollPeriodicityLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeletePeriodicityLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollCatalogLegacyDto>>> ListIndependentPeriodCatalogsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollCompanyPeriodLegacyDto>>> ListCompanyPeriodsLegacyAsync(int companyId, int? idNominaTipoPeriodo = null, int? ejercicio = null, string? batchToken = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollCompanyPeriodLegacyDto>> GetCompanyPeriodByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollCompanyPeriodLegacyDto>> SaveCompanyPeriodLegacyAsync(Vortex.Application.Dtos.SavePayrollCompanyPeriodLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteCompanyPeriodLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteCompanyPeriodReceiptsLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollMassivePeriodTokenLegacyDto>>> ListMassivePeriodTokensLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.GenerateMassiveCompanyPeriodsResultDto>> GenerateMassiveCompanyPeriodsLegacyAsync(Vortex.Application.Dtos.GenerateMassiveCompanyPeriodsLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteCompanyPeriodsByTokenLegacyAsync(int companyId, string token, string user, CancellationToken ct = default);

    // Sub-lot D-01.78 Legacy Parity
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollBenefitAssignmentLegacyDto>>> ListBenefitsLegacyAsync(int companyId, string? trabajador = null, string? concepto = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollBenefitAssignmentLegacyDto>> AppendBenefitLegacyAsync(Vortex.Application.Dtos.AppendPayrollBenefitLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteBenefitLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollProvisionLegacyDto>>> ListProvisionsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollProvisionLegacyDto>> GetProvisionByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollProvisionLegacyDto>> SaveProvisionLegacyAsync(Vortex.Application.Dtos.SavePayrollProvisionLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> ActivateProvisionLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<string>> SuspendProvisionLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<string>> RemoveProvisionAccountLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.PayrollDefaultPeriodLegacyDto>> GetDefaultPeriodLegacyAsync(int companyId, string moduleKey = "ADMINISTRATIVO", CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollDefaultPeriodLegacyDto>> SetDefaultPeriodLegacyAsync(int companyId, int idPeriodo, string user, string moduleKey = "ADMINISTRATIVO", CancellationToken ct = default);
    Task<Result<bool>> CanShowGenerateReceiptButtonLegacyAsync(int companyId, int idPeriodo, string receiptKind = "ADMINISTRATIVO", CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollCategoryLegacyDto>>> ListCategoriesByPayrollLegacyAsync(int companyId, int? idNomina = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollLegacyReceiptSummaryDto>>> GenerateReceiptsLegacyAsync(string receiptKind, Vortex.Application.Dtos.GenerateLegacyReceiptsRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollLegacyReceiptSummaryDto>>> ListReceiptsLegacyAsync(string receiptKind, int companyId, int idPeriodo, string? noNomina = null, string? operador = null, string? rfc = null, int idNomina = 0, int idCategoria = 0, int idBase = 0, int idDepartamento = 0, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollLayoutUploadResultDto>> UploadAdminPeriodLayoutLegacyAsync(string layoutKind, Vortex.Application.Dtos.UploadAdminPeriodLayoutLegacyRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollLayoutHeaderLegacyDto>>> ListAdminPeriodLayoutsLegacyAsync(string layoutKind, int companyId, int idPeriodo, string? user = null, CancellationToken ct = default);
    Task<Result<string>> DeleteAdminPeriodLayoutLegacyAsync(string layoutKind, int companyId, int idPeriodo, int layoutId, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.PayrollReceiptEditorHeaderLegacyDto>> GetReceiptEditorHeaderLegacyAsync(int companyId, int idRecibo, string receiptKind = "ADMINISTRATIVO", CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollReceiptConceptLineLegacyDto>>> ListReceiptConceptLinesLegacyAsync(int companyId, int idRecibo, string tipo, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollReceiptConceptLineLegacyDto>> AddReceiptConceptLineLegacyAsync(Vortex.Application.Dtos.AddReceiptConceptLineLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollReceiptConceptLineLegacyDto>> ModifyReceiptConceptAmountLegacyAsync(Vortex.Application.Dtos.ModifyReceiptConceptAmountLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteReceiptConceptLineLegacyAsync(int companyId, int idRecibo, int lineId, string tipo, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollFixedDailyBonusOptionDto>>> ListFixedDailyBonusesCatalogLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollReceiptDayEntryLegacyDto>>> ListReceiptDayEntriesLegacyAsync(int companyId, int idTrabajador, int idPeriodo, string entryKind, string? from = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollReceiptDayEntryLegacyDto>> SaveReceiptDayEntryLegacyAsync(string entryKind, Vortex.Application.Dtos.SaveReceiptDayEntryLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteReceiptDayEntryLegacyAsync(string entryKind, int companyId, int idRecibo, int idTrabajador, int idPeriodo, DateTime fecha, string codigo, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteReceiptWithReasonLegacyAsync(Vortex.Application.Dtos.DeleteReceiptWithReasonLegacyRequest request, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.PayrollPtuPeriodSummaryLegacyDto>> GetPtuInformationLegacyAsync(int companyId, int idPeriodo, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollPtuPeriodSummaryLegacyDto>> UpsertPtuInformationLegacyAsync(Vortex.Application.Dtos.SavePayrollPtuPeriodSummaryLegacyRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollLegacyReceiptSummaryDto>>> GeneratePtuReceiptsLegacyAsync(Vortex.Application.Dtos.GeneratePayrollPtuReceiptsLegacyRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollAbsenceTypeOptionDto>>> ListAbsenceTypesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollLegacyReceiptSummaryDto>>> RegenerateExtraordinaryReceiptsLegacyAsync(Vortex.Application.Dtos.RegenerateExtraordinaryReceiptsLegacyRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollOperatingBaseOptionDto>>> ListOperatingBasesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollOperativeLogbookSourceDto>> SaveOperativeLogbookSourceLegacyAsync(Vortex.Application.Dtos.SavePayrollOperativeLogbookSourceRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollOperativeLogbookSourceDto>>> ListOperativeLogbookSourcesLegacyAsync(int companyId, int idPeriodo, string? noNomina = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LegacyProcedureMessageResultDto>> IntegrateOperativeLogbooksLegacyAsync(Vortex.Application.Dtos.IntegrateOperativePayrollLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollOperativeLiquidationSourceDto>> SaveOperativeLiquidationSourceLegacyAsync(Vortex.Application.Dtos.SavePayrollOperativeLiquidationSourceRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollOperativeLiquidationSourceDto>>> ListOperativeLiquidationSourcesLegacyAsync(int companyId, int idPeriodo, string? noNomina = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LegacyProcedureMessageResultDto>> IntegrateOperativeLiquidationsLegacyAsync(Vortex.Application.Dtos.IntegrateOperativePayrollLegacyRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollLegacyReceiptSummaryDto>>> GenerateAlimonyReceiptsLegacyAsync(Vortex.Application.Dtos.GenerateAlimonyReceiptsLegacyRequest request, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollLegacyReceiptSummaryDto>>> GenerateUsaReceiptsLegacyAsync(Vortex.Application.Dtos.GenerateUsaReceiptsLegacyRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollLegacyReceiptSummaryDto>>> ListUsaReceiptsLegacyAsync(int companyId, DateTime? fechaFin = null, string? noNomina = null, string? operador = null, string? rfc = null, int idCategoria = 0, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollMinimumWageZoneLegacyDto>>> ListMinimumWageZonesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollMinimumWageZoneLegacyDto>> GetMinimumWageZoneByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollMinimumWageZoneLegacyDto>> SaveMinimumWageZoneLegacyAsync(Vortex.Application.Dtos.SavePayrollMinimumWageZoneLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteMinimumWageZoneLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollCanacarImssFactorLegacyDto>>> ListCanacarImssFactorsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollCanacarImssFactorLegacyDto>> SaveCanacarImssFactorLegacyAsync(Vortex.Application.Dtos.SavePayrollCanacarImssFactorLegacyRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollSeniorityTableRowLegacyDto>>> ListSeniorityTableLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollSeniorityTableRowLegacyDto>> GetSeniorityTableRowByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollSeniorityTableRowLegacyDto>> SaveSeniorityTableRowLegacyAsync(Vortex.Application.Dtos.SavePayrollSeniorityTableRowLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteSeniorityTableRowLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollImssFeeScheduleLegacyDto>>> ListImssFeeSchedulesLegacyAsync(int companyId, string role, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollImssFeeScheduleLegacyDto>> GetImssFeeScheduleByIdLegacyAsync(int companyId, string role, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollImssFeeScheduleLegacyDto>> SaveImssFeeScheduleLegacyAsync(string role, Vortex.Application.Dtos.SavePayrollImssFeeScheduleLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteImssFeeScheduleLegacyAsync(int companyId, string role, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollTaxIsrBracketLegacyDto>>> ListIsrBracketsLegacyAsync(int companyId, string? periodicidad = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollTaxIsrBracketLegacyDto>> GetIsrBracketByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollTaxIsrBracketLegacyDto>> SaveIsrBracketLegacyAsync(Vortex.Application.Dtos.SavePayrollTaxIsrBracketLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteIsrBracketLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<bool>> CanUserModifyIsrLegacyAsync(int companyId, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollEmploymentSubsidyBracketLegacyDto>>> ListEmploymentSubsidiesLegacyAsync(int companyId, string? periodicidad = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollEmploymentSubsidyBracketLegacyDto>> GetEmploymentSubsidyByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollEmploymentSubsidyBracketLegacyDto>> SaveEmploymentSubsidyLegacyAsync(Vortex.Application.Dtos.SavePayrollEmploymentSubsidyBracketLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteEmploymentSubsidyLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.GeneralTreasuryReceiptItemLegacyDto>>> ListGeneralTreasuryReceiptsLegacyAsync(bool esFiscal, Vortex.Application.Dtos.GeneralTreasuryFilterLegacyDto filter, CancellationToken ct = default);
    Task<Result<IReadOnlyList<int>>> GenerateGeneralTreasuryDepositLegacyAsync(bool esFiscal, Vortex.Application.Dtos.GenerateGeneralTreasuryDepositLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.GeneralTreasuryAlertLegacyDto>> GetGeneralTreasuryAlertLegacyAsync(bool esFiscal, int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.NoFiscalCxpResultLegacyDto>> GenerateNoFiscalCxpLegacyAsync(Vortex.Application.Dtos.GenerateNoFiscalCxpLegacyRequest request, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollUmaLegacyDto>>> ListUmaLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollUmaLegacyDto>> GetUmaByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollUmaLegacyDto>> SaveUmaLegacyAsync(Vortex.Application.Dtos.SavePayrollUmaLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteUmaLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollUmiInfonavitLegacyDto>>> ListUmiInfonavitLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollUmiInfonavitLegacyDto>> GetUmiInfonavitByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollUmiInfonavitLegacyDto>> SaveUmiInfonavitLegacyAsync(Vortex.Application.Dtos.SavePayrollUmiInfonavitLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteUmiInfonavitLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollPeriodTypeCatalogLegacyDto>>> ListPeriodTypeCatalogsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollPeriodTypeCatalogLegacyDto>> GetPeriodTypeCatalogByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollPeriodTypeCatalogLegacyDto>> SavePeriodTypeCatalogLegacyAsync(Vortex.Application.Dtos.SavePayrollPeriodTypeCatalogLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeletePeriodTypeCatalogLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.MinimumWageScheduleLegacyDto>>> ListSimpleMinimumWagesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.MinimumWageScheduleLegacyDto>> GetSimpleMinimumWageByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.MinimumWageSaveLegacyResultDto>> SaveSimpleMinimumWageLegacyAsync(int companyId, Vortex.Application.Dtos.SaveMinimumWageScheduleLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteSimpleMinimumWageLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.WorkRiskClassCatalogLegacyDto>>> ListWorkRiskClassesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.MinimumWageV2LegacyDto>>> ListMinimumWagesV2LegacyAsync(int companyId, int? id = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.MinimumWageV2SaveResultDto>> SaveMinimumWageV2LegacyAsync(int companyId, Vortex.Application.Dtos.SaveMinimumWageV2LegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteMinimumWageV2LegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
}
