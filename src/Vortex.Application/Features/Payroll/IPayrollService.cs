using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Payroll;

public partial interface IPayrollService
{
    Task<Result<PayrollEnginePeriodDto>> CreatePeriodAsync(CreatePayrollEnginePeriodRequest request, int? companyId = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<PayrollEnginePeriodDto>>> GetPeriodsAsync(int? companyId = null, int? fiscalYear = null, CancellationToken ct = default);
    Task<Result<PayrollEnginePeriodDto>> GetPeriodByIdAsync(int id, int? companyId = null, CancellationToken ct = default);
    Task<Result<PayrollEnginePeriodDto>> AuthorizePeriodAsync(int id, AuthorizePayrollEnginePeriodRequest request, int? companyId = null, CancellationToken ct = default);

    Task<Result<PayrollEngineReceiptDto>> CalculateAndSaveReceiptAsync(CalculatePayrollEngineReceiptRequest request, int? companyId = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<PayrollEngineReceiptDto>>> GetReceiptsByPeriodAsync(int periodId, int? companyId = null, CancellationToken ct = default);
    Task<Result<PayrollEngineReceiptDto>> GetReceiptByIdAsync(int id, int? companyId = null, CancellationToken ct = default);

    Task<Result<StampPayrollEngineReceiptResponse>> StampReceiptAsync(int receiptId, int? companyId = null, CancellationToken ct = default);
    Task<Result<int>> StampAllReceiptsInPeriodAsync(int periodId, int? companyId = null, CancellationToken ct = default);

    Task<Result<PayrollEngineGrossNetSimulationResponse>> CalculateGrossNetAsync(PayrollEngineGrossNetSimulationRequest request, int? companyId = null, CancellationToken ct = default);

    Task<Result<PayrollEnginePerceptionCatalogDto>> CreatePerceptionAsync(CreatePayrollEnginePerceptionRequest request, int? companyId = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<PayrollEnginePerceptionCatalogDto>>> GetPerceptionsAsync(int? companyId = null, CancellationToken ct = default);

    Task<Result<PayrollEngineDeductionCatalogDto>> CreateDeductionAsync(CreatePayrollEngineDeductionRequest request, int? companyId = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<PayrollEngineDeductionCatalogDto>>> GetDeductionsAsync(int? companyId = null, CancellationToken ct = default);

    Task<Result<PayrollEngineDashboardSummaryDto>> GetDashboardSummaryAsync(int? companyId = null, CancellationToken ct = default);

    Task<Result<IReadOnlyList<EmployerObligationCatalogItemDto>>> GetEmployerObligationCatalogAsync(int companyId, CancellationToken ct = default);
    Task<Result<ResolveEmployerContributionAccountResultDto>> ResolveEmployerContributionAccountAsync(int companyId, string accountNumber, CancellationToken ct = default);
    Task<Result<IReadOnlyList<EmployerContributionAccountMapDto>>> ListEmployerContributionAccountMapsAsync(int companyId, CancellationToken ct = default);
    Task<Result<EmployerContributionAccountMapDto>> GetEmployerContributionAccountMapByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<EmployerContributionAccountMapDto>> SaveEmployerContributionAccountMapAsync(int companyId, SaveEmployerContributionAccountMapRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteEmployerContributionAccountMapAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollWeekTypeLegacyDto>>> ListWeekTypesLegacyAsync(int companyId, string? filtro = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollWeekTypeLegacyDto>> GetWeekTypeLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollWeekTypeLegacyDto>> SaveWeekTypeLegacyAsync(int companyId, Vortex.Application.Dtos.SavePayrollWeekTypeLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteWeekTypeLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.EmployeeTypeLegacyDto>>> ListEmployeeTypesLegacyAsync(int? companyId = null, string? filtro = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.EmployeeTypeLegacyDto>> GetEmployeeTypeLegacyByIdAsync(int? companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.EmployeeTypeLegacyDto>> SaveEmployeeTypeLegacyAsync(int? companyId, Vortex.Application.Dtos.SaveEmployeeTypeLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteEmployeeTypeLegacyAsync(int? companyId, int id, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PdfTemplateCatalogLegacyDto>>> ListPdfTemplateCatalogLegacyAsync(int? companyId, string originModule, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PdfTemplateLinkLegacyDto>> AttachPdfTemplateLinkLegacyAsync(Vortex.Application.Dtos.SavePdfTemplateLinkRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeletePdfTemplateLinkLegacyAsync(int companyId, int linkId, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollPeriodTypeOptionDto>>> ListPayrollPeriodTypesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollAccumulatedReportResponseDto>> GetPayrollAccumulatedReportLegacyAsync(int companyId, DateTime? startDate = null, DateTime? endDate = null, int? fiscal = null, int? periodFromId = null, int? periodToId = null, int? periodTypeId = null, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.ListaRayaCatalogsResponseDto>> GetListaRayaCatalogsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ListaRayaAccumulatedReportResponseDto>> GetListaRayaAccumulatedReportLegacyAsync(Vortex.Application.Dtos.ListaRayaAccumulatedFilterRequest filter, bool stampedOnly = false, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.SettledConceptOptionDto>>> ListSettledSupportConceptsCatalogLegacyAsync(int companyId, string? movementType, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SettledConceptsReportResponseDto>> QuerySettledSupportConceptsLegacyAsync(int companyId, string? conceptCode, DateTime? startDate, DateTime? endDate, string? operatorName, string? unionSupport, string? beneficiary, string? agreementName, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.AnnualAdjustmentCatalogsDto>> GetAnnualAdjustmentCatalogsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.AnnualAdjustmentRowDto>>> ListAnnualAdjustmentsLegacyAsync(int companyId, int fiscalYear, string? employeeName = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.AnnualAdjustmentRowDto>>> RecalculateAnnualAdjustmentsLegacyAsync(int companyId, int fiscalYear, string actor, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AnnualAdjustmentRowDto>> UpdateAnnualAdjustmentAppliesLegacyAsync(int companyId, int id, bool appliesCalculation, string actor, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AnnualAdjustmentRowDto>> UpdateAnnualAdjustmentCauseLegacyAsync(int companyId, int id, int causeCode, string actor, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AnnualAdjustmentRowDto>> UpdateAnnualAdjustmentTaxableBaseLegacyAsync(int companyId, int id, decimal taxableBaseAmount, string actor, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AnnualAdjustmentExportDto>> ExportAnnualAdjustmentsLegacyAsync(int companyId, int fiscalYear, string? employeeName = null, CancellationToken ct = default);

    // Sub-lot D-01.127: brwAutorizacionRequisicionPersonal.aspx
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PersonnelRequisitionAuthorizationDto>>> ListPersonnelRequisitionAuthorizationsLegacyAsync(int companyId, string? status = null, DateTime? startDate = null, DateTime? endDate = null, string? profileRole = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PersonnelRequisitionAuthorizationDto>> GetPersonnelRequisitionAuthorizationByIdLegacyAsync(int companyId, long id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PersonnelRequisitionAuthorizationDto>> CreatePersonnelRequisitionAuthorizationLegacyAsync(int companyId, Vortex.Application.Dtos.CreatePersonnelRequisitionAuthorizationRequest request, string username, CancellationToken ct = default);
    Task<Result<int>> AuthorizePersonnelRequisitionsBatchLegacyAsync(int companyId, Vortex.Application.Dtos.AuthorizePersonnelRequisitionsBatchRequest request, string username, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PersonnelRequisitionsSummaryDto>> GetPersonnelRequisitionsSummaryLegacyAsync(int companyId, CancellationToken ct = default);

    // Sub-lot D-01.129: brwAutorizaPension.aspx & brwAutorizarAguinaldo.aspx
    Task<PagedResult<Vortex.Application.Dtos.PensionAlimonyItemDto>> SearchPensionAlimonyRecordsAsync(Vortex.Application.Dtos.PensionAlimonySearchRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.PensionAlimonySummaryDto>>> GetPensionAlimonySummaryAsync(int? companyId, int? periodId, CancellationToken ct = default);
    Task<Result<int>> AuthorizePensionAlimonyAsync(Vortex.Application.Dtos.AuthorizePensionAlimonyRequest request, CancellationToken ct = default);
    Task<Result<int>> CancelPensionAlimonyAuthorizationAsync(Vortex.Application.Dtos.CancelPensionAlimonyRequest request, CancellationToken ct = default);

    Task<PagedResult<Vortex.Application.Dtos.ChristmasBonusItemDto>> SearchChristmasBonusRecordsAsync(Vortex.Application.Dtos.ChristmasBonusSearchRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.ChristmasBonusSummaryDto>>> GetChristmasBonusSummaryAsync(int? companyId, int? periodId, CancellationToken ct = default);
    Task<Result<int>> AuthorizeChristmasBonusAsync(Vortex.Application.Dtos.AuthorizeChristmasBonusRequest request, CancellationToken ct = default);
    Task<Result<int>> CancelChristmasBonusAuthorizationAsync(Vortex.Application.Dtos.CancelChristmasBonusRequest request, CancellationToken ct = default);

    // Sub-lot D-01.130: brwAutorizarPrenomina.aspx
    Task<Result<List<Vortex.Application.Dtos.PrePayrollDetailItemDto>>> GetPrePayrollDetailsAsync(Vortex.Application.Dtos.PrePayrollFilterDto filter, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.PrePayrollSummaryItemDto>>> GetPrePayrollSummaryAsync(Vortex.Application.Dtos.PrePayrollFilterDto filter, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AuthorizePrePayrollBatchResponse>> AuthorizePrePayrollBatchAsync(Vortex.Application.Dtos.AuthorizePrePayrollBatchRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CancelPrePayrollBatchResponse>> CancelPrePayrollBatchAsync(Vortex.Application.Dtos.CancelPrePayrollBatchRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.RecalculatePrePayrollAmountsResponse>> RecalculatePrePayrollAmountsAsync(Vortex.Application.Dtos.RecalculatePrePayrollAmountsRequest request, CancellationToken ct = default);

    // Sub-lot D-01.131: brwAutorizarPTU.aspx
    Task<Result<PagedResult<Vortex.Application.Dtos.ProfitSharingReceiptItemDto>>> GetProfitSharingReceiptsAsync(Vortex.Application.Dtos.ProfitSharingFilterRequestDto request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.ProfitSharingSummaryItemDto>>> GetProfitSharingSummaryAsync(Vortex.Application.Dtos.ProfitSharingFilterRequestDto request, CancellationToken ct = default);
    Task<Result<int>> AuthorizeProfitSharingAsync(Vortex.Application.Dtos.AuthorizeProfitSharingRequestDto request, CancellationToken ct = default);
    Task<Result<int>> CancelProfitSharingAuthorizationAsync(Vortex.Application.Dtos.CancelProfitSharingAuthorizationRequestDto request, CancellationToken ct = default);

    // Sub-lot D-01.134: brwCalculoDeduccionSeguroSocialAnualOperador.aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.OperatorAnnualImssDeductionDto>>> GetOperatorAnnualImssDeductionsAsync(Vortex.Application.Dtos.OperatorAnnualImssFilterRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.OperatorAnnualImssDeductionDto>> CalculateOperatorAnnualImssDeductionAsync(Vortex.Application.Dtos.CalculateOperatorAnnualImssDeductionRequest request, CancellationToken ct = default);
    Task<Result<bool>> ApplyOperatorAnnualImssSettlementAsync(Vortex.Application.Dtos.ApplyOperatorAnnualImssSettlementRequest request, CancellationToken ct = default);

    // Sub-lot D-01.135: brwCambioImpuestosOperador.aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.OperatorTaxRateAdjustmentDto>>> GetOperatorTaxRateAdjustmentsAsync(Vortex.Application.Dtos.OperatorTaxAdjustmentFilterRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.OperatorTaxRateAdjustmentDto>> AuthorizeOperatorTaxAdjustmentAsync(Vortex.Application.Dtos.AuthorizeOperatorTaxAdjustmentRequest request, CancellationToken ct = default);
    Task<Result<bool>> RemoveOperatorTaxAdjustmentAsync(Vortex.Application.Dtos.RemoveOperatorTaxAdjustmentRequest request, CancellationToken ct = default);

    // Sub-lot D-01.138: brwCentroCostos* (L712-L715)
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.PayrollCostCenterDeductionAccountItemLegacyDto>>> GetPayrollCostCenterDeductionAccountsAsync(int companyId, int? payrollTypeId = null, string? payrollCode = null, string? conceptName = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollCostCenterDeductionAccountItemLegacyDto>> SavePayrollCostCenterDeductionAccountAsync(Vortex.Application.Dtos.SavePayrollCostCenterDeductionAccountLegacyRequest request, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.PayrollCostCenterEmployerObligationAccountItemLegacyDto>>> GetPayrollCostCenterEmployerObligationAccountsAsync(int companyId, int? payrollTypeId = null, string? payrollCode = null, string? conceptName = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollCostCenterEmployerObligationAccountItemLegacyDto>> SavePayrollCostCenterEmployerObligationAccountAsync(Vortex.Application.Dtos.SavePayrollCostCenterEmployerObligationAccountLegacyRequest request, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.PayrollCostCenterPerceptionAccountItemLegacyDto>>> GetPayrollCostCenterPerceptionAccountsAsync(int companyId, int? payrollTypeId = null, string? payrollCode = null, string? conceptName = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollCostCenterPerceptionAccountItemLegacyDto>> SavePayrollCostCenterPerceptionAccountAsync(Vortex.Application.Dtos.SavePayrollCostCenterPerceptionAccountLegacyRequest request, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.PayrollCostCenterProvisionAccountItemLegacyDto>>> GetPayrollCostCenterProvisionAccountsAsync(int companyId, int? payrollTypeId = null, string? payrollCode = null, string? conceptName = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollCostCenterProvisionAccountItemLegacyDto>> SavePayrollCostCenterProvisionAccountAsync(Vortex.Application.Dtos.SavePayrollCostCenterProvisionAccountLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.145: brwConfiguracionNominaEmpresa.aspx (L756)
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.CompanyPayrollConfigSettingLegacyDto>>> ListCompanyPayrollConfigSettingsLegacyAsync(int companyId, string? configType = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CompanyPayrollConfigSettingLegacyDto>> UpsertCompanyPayrollConfigSettingLegacyAsync(Vortex.Application.Dtos.UpsertCompanyPayrollConfigSettingLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CompanyPayrollConfigSettingLegacyDto>> ToggleCompanyPayrollConfigSettingLegacyAsync(Vortex.Application.Dtos.ToggleCompanyPayrollConfigSettingLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.159: L840 brwFiniquitoReporteTimbrado.aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.SettlementCfdiStampReportLegacyDto>>> ListSettlementCfdiStampReportLegacyAsync(int companyId, int? id = null, string? employeeName = null, string? folio = null, string? serie = null, string? stampStatus = null, int? depositBatchId = null, string? bankReference = null, string? payrollPeriodCode = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SettlementCfdiStampReportLegacyDto>> UpsertSettlementCfdiReportItemLegacyAsync(Vortex.Application.Dtos.UpsertSettlementCfdiReportItemLegacyRequest request, CancellationToken ct = default);
    Task<Result<int>> StampSettlementCfdiLegacyAsync(Vortex.Application.Dtos.StampSettlementCfdiLegacyRequest request, CancellationToken ct = default);
    Task<Result<int>> CancelSettlementCfdiLegacyAsync(Vortex.Application.Dtos.CancelSettlementCfdiLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SettlementCfdiStampReportLegacyDto>> RecordSettlementStampErrorLegacyAsync(Vortex.Application.Dtos.RecordSettlementStampErrorLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SettlementCfdiDocumentPacketLegacyDto>> GetSettlementCfdiDocumentPacketLegacyAsync(int companyId, int settlementId, CancellationToken ct = default);

    // Sub-lot D-01.160: L847 brwGraficasKPIUsuarios.aspx
    Task<Result<Vortex.Application.Dtos.UserKpiChartAssignmentsResponseLegacyDto>> GetUserKpiChartAssignmentsLegacyAsync(int companyId, int targetUserId, string? nameFilter = null, CancellationToken ct = default);
    Task<Result<int>> AssignKpiChartsToUserLegacyAsync(Vortex.Application.Dtos.AssignKpiChartsToUserLegacyRequest request, CancellationToken ct = default);
    Task<Result<int>> UnassignKpiChartsFromUserLegacyAsync(Vortex.Application.Dtos.UnassignKpiChartsFromUserLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.162: L859 brwHomeOfficeAutoriza.aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.HomeOfficeAuthorizationLegacyDto>>> ListHomeOfficeAuthorizationsLegacyAsync(int companyId, int? workerId = null, string? roleMode = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.HomeOfficeAuthorizationLegacyDto>> UpsertHomeOfficeRequestLegacyAsync(Vortex.Application.Dtos.UpsertHomeOfficeRequestLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.HomeOfficeAuthorizationLegacyDto>> ProcessHomeOfficeAuthorizationLegacyAsync(Vortex.Application.Dtos.ProcessHomeOfficeAuthorizationLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.163: L860-L861 brwHorasExtraAutoriza.aspx & brwhorasextrasautoriza.aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.OvertimeAuthorizationLegacyDto>>> ListOvertimeAuthorizationsLegacyAsync(int companyId, int? workerId = null, string? roleMode = null, string? approvalStatus = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.OvertimeAuthorizationLegacyDto>> UpsertOvertimeAuthorizationLegacyAsync(Vortex.Application.Dtos.UpsertOvertimeAuthorizationLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.OvertimeAuthorizationLegacyDto>> ProcessOvertimeAuthorizationLegacyAsync(Vortex.Application.Dtos.ProcessOvertimeAuthorizationLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.167: L887 brwLogChecadas.aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.BiometricAttendancePunchLegacyDto>>> QueryBiometricAttendancePunchesLegacyAsync(int companyId, int? deviceId = null, int? sentinelId = null, int? deviceUserId = null, string? search = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.BiometricAttendancePunchLegacyDto>> RecordBiometricAttendancePunchLegacyAsync(Vortex.Application.Dtos.UpsertBiometricAttendancePunchLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.173: L924 brwNominaCalculadoraSueldos.aspx & L925 brwNominaCentroCostosRecibo.aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.PayrollSalarySimulationLegacyDto>>> QueryPayrollSalarySimulationsLegacyAsync(int companyId, string? workerName = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollSalarySimulationLegacyDto>> CalculatePayrollSalarySimulationLegacyAsync(Vortex.Application.Dtos.CalculatePayrollSalarySimulationLegacyRequest request, CancellationToken ct = default);

    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.PayrollReceiptCostCenterLegacyDto>>> QueryPayrollReceiptCostCentersLegacyAsync(int companyId, string? operatorName = null, string? payrollNumber = null, int? receiptId = null, int? payrollCatalogId = null, int? periodId = null, bool? onlyUnassigned = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollReceiptCostCenterLegacyDto>> SavePayrollReceiptCostCenterLegacyAsync(Vortex.Application.Dtos.SavePayrollReceiptCostCenterLegacyRequest request, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.PayrollReceiptCostCenterLegacyDto>>> BatchAssignReceiptCostCenterLegacyAsync(Vortex.Application.Dtos.BatchAssignReceiptCostCenterLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollReceiptCostCenterLegacyDto>> ClearPayrollReceiptCostCenterLegacyAsync(int companyId, int recordId, string? user = null, CancellationToken ct = default);

    // Sub-lot D-01.174: L926–L931 Finiquitos Lista de Raya, Obligaciones, Totales por Concepto, Lista de Raya y Provisiones
    Task<Result<Vortex.Application.Dtos.PayrollSeveranceRayaSummaryLegacyDto>> QueryPayrollSeveranceRayaListLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? payrollNumber = null, string? employeeName = null, string? rfc = null, int? payrollCatalogId = null, int? fiscalScheme = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollSeveranceRayaLineLegacyDto>> SavePayrollSeveranceRayaLineLegacyAsync(Vortex.Application.Dtos.SavePayrollSeveranceRayaLineLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollSeveranceEmployerObligationSummaryLegacyDto>> QueryPayrollSeveranceEmployerObligationsLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? payrollNumber = null, string? employeeName = null, string? rfc = null, int? payrollCatalogId = null, int? fiscalScheme = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollSeveranceEmployerObligationLegacyDto>> SavePayrollSeveranceEmployerObligationLegacyAsync(Vortex.Application.Dtos.SavePayrollSeveranceEmployerObligationLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollSeveranceConceptSummaryResponseLegacyDto>> QueryPayrollSeveranceConceptSummaryByDeptPeriodLegacyAsync(int companyId, int? periodTypeId = null, int? periodFromId = null, int? periodToId = null, int? payrollCatalogId = null, string? periodFromLabel = null, string? periodToLabel = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollSeveranceConceptRowLegacyDto>> SavePayrollSeveranceConceptByDeptPeriodLegacyAsync(Vortex.Application.Dtos.SavePayrollSeveranceConceptByDeptPeriodLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollSeveranceConceptSummaryResponseLegacyDto>> QueryPayrollSeveranceConceptSummaryByDateLegacyAsync(int companyId, int? fiscalYear = null, int? monthNumber = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollSeveranceConceptRowLegacyDto>> SavePayrollSeveranceConceptByDateLegacyAsync(Vortex.Application.Dtos.SavePayrollSeveranceConceptByDateLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollRegularListaRayaSummaryLegacyDto>> QueryPayrollRegularListaRayaLegacyAsync(int companyId, int? periodId = null, string? payrollNumber = null, string? employeeName = null, string? rfc = null, int? payrollCatalogId = null, int? fiscalScheme = null, int? departmentId = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollRegularListaRayaLineLegacyDto>> SavePayrollRegularListaRayaLineLegacyAsync(Vortex.Application.Dtos.SavePayrollRegularListaRayaLineLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollProvisionReportSummaryLegacyDto>> QueryPayrollProvisionsReportLegacyAsync(int companyId, int? periodId = null, string? payrollNumber = null, string? employeeName = null, string? rfc = null, int? payrollCatalogId = null, int? fiscalScheme = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollProvisionReportLineLegacyDto>> SavePayrollProvisionReportLineLegacyAsync(Vortex.Application.Dtos.SavePayrollProvisionReportLineLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.175: L932–L937 Provisiones Anuales, Timbrado Nómina/Aguinaldo, Totales Depto y Variabilidad IMSS
    Task<Result<Vortex.Application.Dtos.PayrollAnnualProvisionSummaryLegacyDto>> QueryPayrollAnnualProvisionsLegacyAsync(int companyId, string? payrollNumber = null, string? employeeName = null, string? rfc = null, int? payrollCatalogId = null, int? fiscalScheme = null, int? fiscalYear = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollAnnualProvisionReportLineLegacyDto>> SavePayrollAnnualProvisionLegacyAsync(Vortex.Application.Dtos.SavePayrollAnnualProvisionReportLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollOrdinaryStampListResponseLegacyDto>> QueryPayrollOrdinaryStampReportLegacyAsync(int companyId, int? liquidationId = null, string? employeeName = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? folio = null, string? serie = null, string? stampStatus = null, int? depositBatchId = null, string? bankReference = null, string? payrollNumber = null, int? payrollCatalogId = null, int? categoryId = null, int? periodTypeId = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollOrdinaryStampRowLegacyDto>> SavePayrollOrdinaryStampRecordLegacyAsync(Vortex.Application.Dtos.SavePayrollOrdinaryStampRecordLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.BatchStampOperationResultLegacyDto>> StampOrdinaryPayrollReceiptsLegacyAsync(Vortex.Application.Dtos.BatchStampPayrollReceiptsLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.BatchStampOperationResultLegacyDto>> CancelOrdinaryPayrollReceiptsLegacyAsync(Vortex.Application.Dtos.BatchCancelPayrollReceiptsLegacyRequest request, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.PayrollStampDocumentPacketItemDto>>> GetOrdinaryStampDocumentPacketsLegacyAsync(int companyId, System.Collections.Generic.List<int> recordIds, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.PayrollAguinaldoStampRowLegacyDto>>> QueryPayrollAguinaldoStampReportLegacyAsync(int companyId, int? liquidationId = null, string? employeeName = null, string? folio = null, string? serie = null, string? stampStatus = null, int? depositBatchId = null, string? bankReference = null, string? payrollNumber = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollAguinaldoStampRowLegacyDto>> SavePayrollAguinaldoStampRecordLegacyAsync(Vortex.Application.Dtos.SavePayrollAguinaldoStampRecordLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.BatchStampOperationResultLegacyDto>> StampAguinaldoPayrollReceiptsLegacyAsync(Vortex.Application.Dtos.BatchStampPayrollReceiptsLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.BatchStampOperationResultLegacyDto>> CancelAguinaldoPayrollReceiptsLegacyAsync(Vortex.Application.Dtos.BatchCancelPayrollReceiptsLegacyRequest request, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.PayrollStampDocumentPacketItemDto>>> GetAguinaldoStampDocumentPacketsLegacyAsync(int companyId, System.Collections.Generic.List<int> recordIds, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollDepartmentConceptResponseLegacyDto>> QueryPayrollDepartmentConceptSummaryLegacyAsync(int companyId, int? periodTypeId = null, int? periodFromId = null, int? periodToId = null, int? payrollCatalogId = null, int? categoryId = null, string? periodFromLabel = null, string? periodToLabel = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollDepartmentConceptRowLegacyDto>> SavePayrollDepartmentConceptLegacyAsync(Vortex.Application.Dtos.SavePayrollDepartmentConceptLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollSeveranceConceptSummaryResponseLegacyDto>> QueryPayrollWorkerDeptConceptSummaryLegacyAsync(int companyId, int? periodTypeId = null, int? periodFromId = null, int? periodToId = null, int? payrollCatalogId = null, string? periodFromLabel = null, string? periodToLabel = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollSeveranceConceptRowLegacyDto>> SavePayrollWorkerDeptConceptLegacyAsync(Vortex.Application.Dtos.SavePayrollWorkerDeptConceptLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollVariabilityQueryResponseLegacyDto>> QueryPayrollVariabilityImssLegacyAsync(int companyId, int? bimesterNumber = null, int? associatedPayrollId = null, int? operatorId = null, string? payrollNumber = null, string? employeeName = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollVariabilityImssRowLegacyDto>> SavePayrollVariabilityImssLegacyAsync(Vortex.Application.Dtos.SavePayrollVariabilityImssLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollVariabilityBatchResultLegacyDto>> ApplyPayrollVariabilityBatchLegacyAsync(Vortex.Application.Dtos.ApplyPayrollVariabilityBatchLegacyRequest request, CancellationToken ct = default);

    // Wave 2 (L1136 Aguinaldo, L1137 ReciboTimbrado, L1157 TimbradoNomina, L1159 Trabajadores)
    Task<Result<Vortex.Application.Features.Payroll.Dtos.AguinaldoProvisionsReportWave02Dto>> QueryAguinaldoProvisionsWave02Async(int companyId, int? fiscalYear = null, string? employeeSearch = null, string? rfc = null, string? department = null, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Features.Payroll.Dtos.StampedPayrollReceiptsReportWave02Dto>> QueryStampedPayrollReceiptsWave02Async(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, string? folio = null, string? series = null, int? employeeId = null, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Features.Payroll.Dtos.StampPayrollReceiptsWave02Response>> StampPayrollReceiptsWave02Async(int companyId, Vortex.Application.Features.Payroll.Dtos.StampPayrollReceiptsWave02Request request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Features.Payroll.Dtos.PayrollXmlStampingReportWave02Dto>> QueryPayrollXmlStampingReportWave02Async(int companyId, string? periodType = null, int? periodIdFrom = null, int? periodIdTo = null, string? employeeSearch = null, string? department = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Features.Payroll.Dtos.WorkersMasterReportWave02Dto>> QueryWorkersMasterReportWave02Async(int companyId, string? employeeNumber = null, string? fullName = null, string? rfc = null, string? curp = null, string? nss = null, string? clabe = null, string? bankAccount = null, string? postalCode = null, string? department = null, string? position = null, string? status = null, CancellationToken ct = default);

    // Wave 3 (L1160 Trabajadores01, L1161 Kardex2, L1175 Retroactivo, L1187 SeguimientoFiniquito)
    Task<Result<Vortex.Application.Features.Payroll.Dtos.WorkersCoverReportWave03Dto>> QueryWorkersCoverReportWave03Async(int companyId, string? employeeNumber = null, string? fullName = null, string? department = null, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Features.Payroll.Dtos.ExportWorkersCoverWave03Response>> ExportWorkersCoverWave03Async(int companyId, Vortex.Application.Features.Payroll.Dtos.ExportWorkersCoverWave03Request request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Features.Payroll.Dtos.WorkersKardexReportWave03Dto>> QueryWorkersKardexReportWave03Async(int companyId, string? employeeSearch = null, string? department = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Features.Payroll.Dtos.RetroactiveReportWave03Dto>> QueryRetroactiveReportWave03Async(int companyId, int? fiscalYear = null, string? department = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Features.Payroll.Dtos.SeveranceFollowupReportWave03Dto>> QuerySeveranceFollowupWave03Async(int companyId, string? workerSearch = null, bool? onlyPending = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Features.Payroll.Dtos.ReturnSeveranceToolWave03Response>> ReturnSeveranceToolWave03Async(int companyId, Vortex.Application.Features.Payroll.Dtos.ReturnSeveranceToolWave03Request request, CancellationToken ct = default);

    // Wave 4 (L1232 brwuniformescostonomina.aspx)
    Task<Result<Vortex.Application.Dtos.UniformPayrollCostResponseWave04Dto>> GetUniformsPayrollCostBrowserWave04Async(int companyId, string? status = null, string? search = null, CancellationToken ct = default);

    // Wave 7 (L1474, L1491)
    Task<Result<Vortex.Application.Dtos.LegacyPickActionResultWave07Dto>> ReactivateWorkerWave07Async(int companyId, Vortex.Application.Dtos.ReactivateWorkerWave07Request request, string user = "system", CancellationToken ct = default);
}
