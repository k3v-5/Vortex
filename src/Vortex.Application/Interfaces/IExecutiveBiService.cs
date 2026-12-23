using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces
{
    public partial interface IExecutiveBiService
    {
        Task<Result<ExecutiveBiSummaryDto>> GetExecutiveSummaryAsync(int companyId, CancellationToken cancellationToken = default);
        Task<Result<List<ExecutiveKpiTargetDto>>> GetKpiTargetsAsync(int companyId, int? year = null, CancellationToken cancellationToken = default);
        Task<Result<ExecutiveKpiTargetDto>> CreateKpiTargetAsync(int companyId, CreateKpiTargetRequest request, CancellationToken cancellationToken = default);
        Task<Result<List<ControlTowerAlertDto>>> GetControlTowerAlertsAsync(int companyId, bool onlyActive = true, CancellationToken cancellationToken = default);
        Task<Result<ControlTowerAlertDto>> ResolveControlTowerAlertAsync(int companyId, ResolveControlTowerAlertRequest request, string username, CancellationToken cancellationToken = default);
        Task<Result<ExecutiveFinancialHealthDto>> GetFinancialHealthAsync(int companyId, int year, int month, CancellationToken cancellationToken = default);
        Task<Result<FleetUtilizationSummaryDto>> GetFleetUtilizationAsync(int companyId, CancellationToken cancellationToken = default);
        Task<Result<List<ExecutiveKpiSnapshotDto>>> CalculatePeriodSnapshotsAsync(int companyId, int year, int month, CancellationToken cancellationToken = default);
        Task<Result<GoalConceptLegacyDto>> GetGoalConceptByIdLegacyAsync(int id, int companyId, CancellationToken cancellationToken = default);
        Task<Result<GoalConceptLegacyDto>> SaveGoalConceptLegacyAsync(int companyId, SaveGoalConceptLegacyRequest request, CancellationToken cancellationToken = default);
        Task<Result<string>> DeleteGoalConceptLegacyAsync(int id, int companyId, string? user, CancellationToken cancellationToken = default);

        Task<Result<CancellationReasonLegacyResponse>> GetCancellationReasonLegacyByIdAsync(int id, int companyId, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<CancellationReasonLegacyResponse>>> ListCancellationReasonsLegacyAsync(int companyId, CancellationToken cancellationToken = default);
        Task<Result<CancellationReasonLegacyOperationResult>> SaveCancellationReasonLegacyAsync(int companyId, SaveCancellationReasonLegacyRequest request, string user, CancellationToken cancellationToken = default);
        Task<Result<string>> DeleteCancellationReasonLegacyAsync(int id, int companyId, string user, CancellationToken cancellationToken = default);

        Task<Result<IReadOnlyList<IdleUnitWithoutTripRowDto>>> ListIdleUnitsWithoutActiveTripsLegacyAsync(int companyId, string? operatorFilter = null, string? unitFilter = null, DateTime? startDate = null, DateTime? endDate = null, bool canEditUnitStatus = true, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<IdleUnitLookupOptionDto>>> ListIdleUnitYardsLegacyAsync(int companyId, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<IdleUnitLookupOptionDto>>> ListIdleUnitObservationStatusesLegacyAsync(int companyId, CancellationToken cancellationToken = default);
        Task<Result<string>> SaveIdleUnitWithoutTripStatusLegacyAsync(int companyId, SaveIdleUnitWithoutTripStatusRequest request, string user, CancellationToken cancellationToken = default);
        Task<Result<IdleUnitWithoutTripRowDto>> ToggleHideOperatorIdleUnitLegacyAsync(int companyId, ToggleHideOperatorIdleUnitRequest request, string user, CancellationToken cancellationToken = default);
        Task<Result<IdleUnitWithoutTripExportDto>> ExportIdleUnitsWithoutTripsLegacyAsync(int companyId, string? operatorFilter = null, string? unitFilter = null, DateTime? startDate = null, DateTime? endDate = null, bool canEditUnitStatus = true, CancellationToken cancellationToken = default);

        Task<Result<AiAgentChatSessionDto>> CreateOrResumeAiAgentSessionLegacyAsync(int companyId, CreateOrResumeAiAgentSessionRequest request, string actor, CancellationToken ct = default);
        Task<Result<AiAgentChatSessionDto>> GetAiAgentSessionMessagesLegacyAsync(int companyId, int sessionId, CancellationToken ct = default);
        Task<Result<SendAiAgentMessageResponseDto>> SendAiAgentMessageLegacyAsync(int companyId, SendAiAgentMessageRequest request, string actor, CancellationToken ct = default);
        Task<Result<string>> ClearAiAgentChatSessionLegacyAsync(int companyId, int sessionId, string actor, CancellationToken ct = default);

        Task<Result<PagedResult<WeightsDimensionsAuditDto>>> ListWeightsDimensionsAuditsLegacyAsync(int companyId, WeightsDimensionsAuditFilterDto filter, CancellationToken ct = default);
        Task<Result<WeightsDimensionsAuditDto>> CreateWeightsDimensionsAuditLegacyAsync(int companyId, CreateWeightsDimensionsAuditRequest request, string username, CancellationToken ct = default);
        Task<Result<Nom012ConfigValidationDto>> ValidateNom012ConfigurationLegacyAsync(string configType, decimal grossWeightKg, decimal totalLengthMeters, CancellationToken ct = default);

        Task<Result<PagedResult<SupplierFiscalRiskAuditDto>>> ListSupplierFiscalRiskAuditsLegacyAsync(int companyId, SupplierFiscalRiskFilterDto filter, CancellationToken ct = default);
        Task<Result<SupplierFiscalRiskAuditDto>> UpdateSupplierFiscalRiskStatusLegacyAsync(long id, int companyId, UpdateSupplierRiskStatusRequest request, string username, CancellationToken ct = default);
        Task<Result<IReadOnlyList<SupplierFiscalRiskAuditDto>>> BatchScanSupplierFiscalRiskLegacyAsync(int companyId, BatchSupplierRiskScanRequest request, string username, CancellationToken ct = default);

        // Sub-lot D-01.133: brwbitacorahorasservicioeld.aspx
        Task<Result<List<Vortex.Application.Dtos.EldHoursOfServiceItemDto>>> GetEldHoursOfServiceLogsAsync(Vortex.Application.Dtos.EldHoursOfServiceFilterRequest request, CancellationToken ct = default);
        Task<Result<Vortex.Application.Dtos.EldHoursOfServiceItemDto>> RegisterEldDutyEventAsync(Vortex.Application.Dtos.RegisterEldDutyEventRequest request, CancellationToken ct = default);

        // Sub-lot D-01.146: brwConfiguracionWebControlDinamicos.aspx (L763)
        Task<Result<List<DynamicWebControlRuleLegacyDto>>> ListDynamicWebControlRulesLegacyAsync(int companyId, string? module = null, string? subModule = null, string? componentId = null, CancellationToken ct = default);
        Task<Result<DynamicWebControlRuleLegacyDto>> SaveDynamicWebControlRuleLegacyAsync(SaveDynamicWebControlRuleLegacyRequest request, CancellationToken ct = default);

        // Sub-lot D-01.147: brwConfiguracionWebControlDinamicosPorUsuario.aspx (L764)
        Task<Result<List<UserDynamicWebControlRuleLegacyDto>>> ListUserDynamicWebControlRulesLegacyAsync(int companyId, int targetUserId, string? module = null, string? subModule = null, string? componentId = null, CancellationToken ct = default);
        Task<Result<UserDynamicWebControlRuleLegacyDto>> SaveUserDynamicWebControlRuleLegacyAsync(SaveUserDynamicWebControlRuleLegacyRequest request, CancellationToken ct = default);

        // Sub-lot D-01.152: L794 brwcustodiassatelitales, L796 brwdashboardcrm, L799 brwdescargamasiva_solicitudessat
        Task<Result<List<SatellitePatrimonialCustodyLegacyDto>>> ListSatelliteCustodiesLegacyAsync(int companyId, string? status = null, string? unitNumber = null, string? custodianCompany = null, CancellationToken ct = default);
        Task<Result<SatellitePatrimonialCustodyLegacyDto>> UpsertSatelliteCustodyLegacyAsync(UpsertSatellitePatrimonialCustodyLegacyRequest request, CancellationToken ct = default);

        Task<Result<CrmExecutiveDashboardLegacyDto>> GetCrmExecutiveDashboardLegacyAsync(int companyId, int year, int month, CancellationToken ct = default);
        Task<Result<CrmExecutiveDashboardLegacyDto>> SaveCrmExecutiveDashboardGoalLegacyAsync(SaveCrmExecutiveDashboardGoalLegacyRequest request, CancellationToken ct = default);

        Task<Result<List<SatBulkDownloadRequestLegacyDto>>> ListSatBulkDownloadRequestsLegacyAsync(int companyId, string? taxpayerRfc = null, string? status = null, CancellationToken ct = default);
        Task<Result<SatBulkDownloadRequestLegacyDto>> SubmitSatBulkDownloadLegacyAsync(SubmitSatBulkDownloadLegacyRequest request, CancellationToken ct = default);
        Task<Result<SatBulkDownloadRequestLegacyDto>> CompleteSatBulkDownloadLegacyAsync(CompleteSatBulkDownloadLegacyRequest request, CancellationToken ct = default);

        // Sub-lot D-01.154: L811 brwdictamenesajustadorsiniestros.aspx
        Task<Result<List<InsuranceAdjusterDictamenLegacyDto>>> ListInsuranceAdjusterDictamensLegacyAsync(int companyId, string? claimFolio = null, string? adjusterName = null, string? status = null, CancellationToken ct = default);
        Task<Result<InsuranceAdjusterDictamenLegacyDto>> UpsertInsuranceAdjusterDictamenLegacyAsync(UpsertInsuranceAdjusterDictamenLegacyRequest request, CancellationToken ct = default);

        // Sub-lot D-01.155: L812 brwdictamenesverificacionuva.aspx & L814 brwDispersionViajes.aspx
        Task<Result<UvaVerificationDictamenSummaryLegacyDto>> QueryUvaVerificationDictamensLegacyAsync(int companyId, string? economicNumber = null, string? verificationCenter = null, string? hologramNumber = null, string? overallResult = null, CancellationToken ct = default);
        Task<Result<UvaVerificationDictamenLegacyDto>> UpsertUvaVerificationDictamenLegacyAsync(UpsertUvaVerificationDictamenLegacyRequest request, CancellationToken ct = default);

        Task<Result<List<TripDispersionOrderLegacyDto>>> QueryTripDispersionOrdersLegacyAsync(TripDispersionOrderFilterLegacyRequest filter, CancellationToken ct = default);
        Task<Result<TripDispersionOrderLegacyDto>> UpsertTripDispersionOrderLegacyAsync(UpsertTripDispersionOrderLegacyRequest request, CancellationToken ct = default);
        Task<Result<List<TripDispersionOrderLegacyDto>>> AssignCarrierToDispersionOrdersLegacyAsync(AssignCarrierToDispersionOrdersLegacyRequest request, CancellationToken ct = default);
        Task<Result<TripDispersionOrderLegacyDto>> UnassignCarrierFromDispersionOrderLegacyAsync(int companyId, int orderId, string user, CancellationToken ct = default);
        Task<Result<TripDispersionOrderLegacyDto>> UnassignPowerUnitFromDispersionOrderLegacyAsync(int companyId, int orderId, string user, CancellationToken ct = default);
        Task<Result<TripDispersionSuatPayloadLegacyDto>> GetTripDispersionSuatRequestJsonLegacyAsync(int companyId, int orderId, CancellationToken ct = default);

        // Sub-lot D-01.160: L844 brwGenerarReciboGatosExtraordinarios.aspx & L846 brwGraficasKPI.aspx
        Task<Result<List<ExtraordinaryExpenseReceiptMasterLegacyDto>>> ListExtraordinaryExpenseForReceiptLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, int? expenseTypeId = null, string? workerName = null, string? loadTag = null, bool onlyUnreceipted = true, CancellationToken ct = default);
        Task<Result<ExtraordinaryExpenseReceiptMasterLegacyDto>> UpsertExtraordinaryExpenseForReceiptLegacyAsync(UpsertExtraordinaryExpenseForReceiptLegacyRequest request, CancellationToken ct = default);
        Task<Result<GenerateExtraordinaryExpenseReceiptLegacyResultDto>> GenerateExtraordinaryExpenseReceiptLegacyAsync(GenerateExtraordinaryExpenseReceiptLegacyRequest request, CancellationToken ct = default);

        Task<Result<List<ExecutiveKpiChartBundleLegacyDto>>> QueryExecutiveKpiChartBundlesLegacyAsync(int companyId, string? storedProcedureKey = null, int? filterByUserId = null, CancellationToken ct = default);
        Task<Result<ExecutiveKpiChartSeriesPointLegacyDto>> UpsertExecutiveKpiChartSeriesLegacyAsync(UpsertExecutiveKpiChartSeriesLegacyRequest request, CancellationToken ct = default);

        // Sub-lot D-01.163: L862 brwindemnizacionesrecuperadasseguro.aspx & L865 brwinspeccionesfisicomecanicas.aspx
        Task<Result<InsuranceIndemnityRecoverySummaryLegacyDto>> QueryInsuranceIndemnityRecoveriesLegacyAsync(int companyId, string? carrierName = null, string? search = null, CancellationToken ct = default);
        Task<Result<InsuranceIndemnityRecoveryLegacyDto>> UpsertInsuranceIndemnityRecoveryLegacyAsync(UpsertInsuranceIndemnityRecoveryLegacyRequest request, CancellationToken ct = default);

        Task<Result<Nom068PhysicalMechanicalSummaryLegacyDto>> QueryNom068InspectionsLegacyAsync(int companyId, string? economicNumber = null, string? inspectionType = null, string? overallResult = null, bool? onlyOutOfService = null, CancellationToken ct = default);
        Task<Result<Nom068PhysicalMechanicalInspectionLegacyDto>> UpsertNom068InspectionLegacyAsync(UpsertNom068PhysicalMechanicalInspectionLegacyRequest request, CancellationToken ct = default);

        // Sub-lot D-01.164: L870 brwinventariouniformespatio.aspx
        Task<Result<YardUniformInventorySummaryLegacyDto>> QueryYardUniformInventoryLegacyAsync(int companyId, string? category = null, string? search = null, bool? onlyLowStock = null, CancellationToken ct = default);
        Task<Result<YardUniformInventoryLegacyDto>> UpsertYardUniformInventoryLegacyAsync(UpsertYardUniformInventoryLegacyRequest request, CancellationToken ct = default);

        // Sub-lot D-01.167: L885 brwlistasnegrassat_art69b.aspx
        Task<Result<SatArt69BBlacklistSummaryLegacyDto>> QuerySatArt69BBlacklistLegacyAsync(int companyId, string? search = null, string? satSituation = null, bool? onlyBlocked = null, CancellationToken ct = default);
        Task<Result<SatArt69BBlacklistEntryLegacyDto>> UpsertSatArt69BBlacklistEntryLegacyAsync(UpsertSatArt69BBlacklistEntryLegacyRequest request, CancellationToken ct = default);
        Task<Result<SatArt69BRfcVerificationLegacyDto>> VerifySatArt69BRfcLegacyAsync(int companyId, string taxpayerRfc, CancellationToken ct = default);

        // Sub-lot D-01.168: L894 brwmetadatossat_comprobantes.aspx & L895 brwMetricasKPI.aspx
        Task<Result<SatDownloadedVoucherMetadataSummaryLegacyDto>> QuerySatVoucherMetadataLegacyAsync(int companyId, string? filter = null, string? satStatus = null, string? voucherType = null, CancellationToken ct = default);
        Task<Result<SatDownloadedVoucherMetadataLegacyDto>> UpsertSatVoucherMetadataLegacyAsync(UpsertSatDownloadedVoucherMetadataLegacyRequest request, CancellationToken ct = default);
        Task<Result<ExecutiveKpiMetricCatalogResponseLegacyDto>> QueryExecutiveKpiMetricsLegacyAsync(int companyId, string? concept = null, int? year = null, int? month = null, CancellationToken ct = default);
        Task<Result<ExecutiveKpiMetricTargetLegacyDto>> GetExecutiveKpiMetricByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
        Task<Result<ExecutiveKpiMetricTargetLegacyDto>> SaveExecutiveKpiMetricTargetLegacyAsync(SaveExecutiveKpiMetricTargetLegacyRequest request, CancellationToken ct = default);

        // Sub-lot D-01.169: L897 brwModificaViajeLogistica.aspx
        Task<Result<System.Collections.Generic.List<LogisticsTripModificationLegacyDto>>> QueryLogisticsTripModificationsLegacyAsync(int companyId, string? search = null, string? tripStatus = null, bool? onlyInvoiced = null, CancellationToken ct = default);
        Task<Result<LogisticsTripModificationLegacyDto>> UpsertLogisticsTripTrackingLegacyAsync(UpsertLogisticsTripTrackingLegacyRequest request, CancellationToken ct = default);
        Task<Result<LogisticsTripModificationLegacyDto>> ReopenLogisticsTripLegacyAsync(ReopenLogisticsTripLegacyRequest request, CancellationToken ct = default);
        Task<Result<LogisticsTripModificationLegacyDto>> UpdatePermisionarioEquipmentLegacyAsync(UpdatePermisionarioEquipmentLegacyRequest request, CancellationToken ct = default);

        // Sub-lot D-01.172: L915 brwMovimientoReposicionAut.aspx
        Task<Result<PettyCashReplenishmentReleaseSummaryLegacyDto>> QueryPettyCashReplenishmentReleasesLegacyAsync(int companyId, string? status = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? pettyCashBoxName = null, string? userFilter = null, CancellationToken ct = default);
        Task<Result<PettyCashReplenishmentReleaseLegacyDto>> SavePettyCashReplenishmentReleaseLegacyAsync(SavePettyCashReplenishmentReleaseLegacyRequest request, CancellationToken ct = default);
        Task<Result<PettyCashReplenishmentReleaseLegacyDto>> DecidePettyCashReplenishmentReleaseLegacyAsync(int companyId, int recordId, bool authorize, string? user = null, CancellationToken ct = default);
        Task<Result<PettyCashReplenishmentReleaseLegacyDto>> UnauthorizePettyCashReplenishmentReleaseLegacyAsync(int companyId, int recordId, string? user = null, CancellationToken ct = default);

        // Sub-lot D-01.178: L952 brwParametrosControlesVolumetricos.aspx & L954 brwparodemotorlog.aspx
        Task<Result<VolumetricControlConfigLegacyDto>> GetVolumetricControlConfigLegacyAsync(int companyId, CancellationToken ct = default);
        Task<Result<VolumetricControlConfigLegacyDto>> SaveVolumetricControlHeaderLegacyAsync(SaveVolumetricControlHeaderLegacyRequest request, CancellationToken ct = default);
        Task<Result<VolumetricControlSatProductLegacyDto>> AddVolumetricControlSatProductLegacyAsync(AddVolumetricControlSatProductLegacyRequest request, CancellationToken ct = default);
        Task<Result<bool>> DeleteVolumetricControlSatProductLegacyAsync(int companyId, int productId, string? user = null, CancellationToken ct = default);

        Task<Result<RemoteEngineCutLogSummaryLegacyDto>> QueryRemoteEngineCutLogsLegacyAsync(int companyId, int? protocolId = null, string? imei = null, string? actionType = null, string? dispatchStatus = null, string? search = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, CancellationToken ct = default);
        Task<Result<RemoteEngineCutLogItemLegacyDto>> GetRemoteEngineCutLogByIdLegacyAsync(int companyId, int recordId, CancellationToken ct = default);
    }
}
