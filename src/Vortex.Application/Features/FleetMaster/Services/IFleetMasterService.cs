using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.FleetMaster.Services;

public partial interface IFleetMasterService
{
    Task<Result<IReadOnlyList<UnitSummaryDto>>> GetUnitsAsync(int? companyId = null, string? status = null, CancellationToken cancellationToken = default);
    Task<Result<UnitDetailDto>> GetUnitByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<UnitDetailDto>> CreateUnitAsync(CreateUnitRequest request, CancellationToken cancellationToken = default);
    Task<Result<UnitDetailDto>> UpdateUnitAsync(int id, UpdateUnitRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteUnitAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<UnitDetailDto>> ReactivateUnitAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<VehicleOdometerInfoDto>> GetUnitOdometerInfoAsync(int unitId, CancellationToken cancellationToken = default);
    Task<Result<VehicleOdometerUpdateResultDto>> UpdateUnitOdometerAsync(UpdateVehicleOdometerRequest request, CancellationToken cancellationToken = default);
    Task<Result<UnitTripReadinessDto>> ValidateUnitTripReadinessAsync(int unitId, DateTime? departureDate = null, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<InsuranceAlertDto>>> GetInsuranceAlertsAsync(int? companyId = null, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<CompanySummaryDto>>> GetCompaniesAsync(CancellationToken cancellationToken = default);
    Task<Result<CompanyDetailDto>> GetCompanyByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<CompanyDetailDto>> CreateCompanyAsync(CreateCompanyRequest request, CancellationToken cancellationToken = default);
    Task<Result<CompanyDetailDto>> UpdateCompanyAsync(int id, UpdateCompanyRequest request, CancellationToken cancellationToken = default);
    Task<Result<CompanyComplianceDto>> ValidateCompanyComplianceAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<Vortex.Application.Dtos.EnterpriseCompanyLegacyDto>> SaveCompanyLegacyAsync(Vortex.Application.Dtos.SaveEnterpriseCompanyLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteCompanyLegacyAsync(int id, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.CompanyParametersLegacyDto>> GetCompanyParametersLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<(string Message, Vortex.Application.Dtos.CompanyParametersLegacyDto Data)>> SaveCompanyParametersLegacyAsync(Vortex.Application.Dtos.SaveCompanyParametersLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CompanyCertificateValidationLegacyDto>> ValidateAndSaveCompanyCertificateLegacyAsync(Vortex.Application.Dtos.ValidateCompanyCertificateLegacyRequest request, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.WorkRiskClassOptionDto>>> ListWorkRiskClassesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.CompanyPayrollRiskParametersLegacyDto>>> ListCompanyPayrollRiskParametersLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<(string Message, Vortex.Application.Dtos.CompanyPayrollRiskParametersLegacyDto Data)>> SaveCompanyPayrollRiskParametersLegacyAsync(Vortex.Application.Dtos.SaveCompanyPayrollRiskParametersLegacyRequest request, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.ExternalImportConceptOptionDto>>> ListExternalImportConceptsCatalogLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.ExternalImportInvoiceConceptDetailDto>>> ListExternalImportInvoiceDetailsLegacyAsync(int companyId, DateTime? startDate = null, DateTime? endDate = null, CancellationToken ct = default);
    Task<Result<string>> BulkUpdateExternalImportInvoiceConceptsLegacyAsync(int companyId, Vortex.Application.Dtos.BulkUpdateExternalImportConceptRequest request, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.GeofenceAlertRowDto>>> ListGeofenceAlertsLegacyAsync(int companyId, string? severity = null, string? alertType = null, bool? isAcknowledged = null, string? search = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.GeofenceAlertRowDto>> AcknowledgeGeofenceAlertLegacyAsync(int companyId, int alertId, string actor, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.CargoLashingAssignmentItemDto>>> GetCargoLashingAssignmentsAsync(Vortex.Application.Dtos.CargoLashingAssignmentFilterDto filter, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CargoLashingAssignmentItemDto>> SaveCargoLashingAssignmentAsync(Vortex.Application.Dtos.SaveCargoLashingAssignmentRequest request, string username, CancellationToken ct = default);
    Task<Result<bool>> DeleteCargoLashingAssignmentAsync(int assignmentOrderId, int workerId, string username, CancellationToken ct = default);

    // Sub-lot D-01.127: brwAutorizaCasetas.aspx
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.TollBoothAuthorizationDto>>> ListTollBoothAuthorizationsLegacyAsync(int companyId, string? status = null, DateTime? startDate = null, DateTime? endDate = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TollBoothAuthorizationDto>> GetTollBoothAuthorizationByIdLegacyAsync(int companyId, long id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TollBoothAuthorizationDto>> CreateTollBoothReplenishmentLegacyAsync(int companyId, Vortex.Application.Dtos.CreateTollBoothReplenishmentRequest request, string username, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TollBoothAuthorizationDto>> ProcessTollBoothAuthorizationLegacyAsync(int companyId, long id, Vortex.Application.Dtos.ProcessTollBoothAuthorizationRequest request, string username, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TollBoothAuthorizationSummaryDto>> GetTollBoothAuthorizationSummaryLegacyAsync(int companyId, CancellationToken ct = default);

    // Sub-lot D-01.127: brwAutorizacionPedidosDespacho.aspx
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.DispatchOrderAuthorizationDto>>> ListPendingDispatchOrdersLegacyAsync(int companyId, long? orderId = null, string? loadNumber = null, string? customer = null, DateTime? startDate = null, DateTime? endDate = null, string? origin = null, string? destination = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DispatchOrderAuthorizationDto>> CreateDispatchOrderAuthorizationLegacyAsync(int companyId, Vortex.Application.Dtos.CreateDispatchOrderAuthorizationRequest request, string username, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DispatchOrderAuthorizationDto>> ValidateDispatchOrderLegacyAsync(int companyId, long id, Vortex.Application.Dtos.ValidateDispatchOrderRequest request, string username, CancellationToken ct = default);

    // Sub-lot D-01.128: brwAutorizaGastoDescargaECM.aspx
    Task<Result<PagedResult<Vortex.Application.Dtos.EcmDownloadExpenseAuthorizationDto>>> SearchEcmDownloadExpensesLegacyAsync(Vortex.Application.Dtos.EcmDownloadExpenseAuthorizationSearchRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.EcmDownloadExpenseActionResult>> AuthorizeEcmDownloadExpenseLegacyAsync(Vortex.Application.Dtos.AuthorizeEcmDownloadExpenseRequest request, string username, CancellationToken ct = default);

    // Sub-lot D-01.131: brwAutorizaValeDiesel.aspx
    Task<Result<Vortex.Application.Dtos.DieselFuelVoucherInfoDto>> GetDieselFuelVoucherInfoAsync(Vortex.Application.Dtos.DieselFuelVoucherInfoRequestDto request, CancellationToken ct = default);
    Task<Result<bool>> AuthorizeDieselFuelVoucherAsync(Vortex.Application.Dtos.AuthorizeDieselFuelVoucherRequestDto request, CancellationToken ct = default);
    Task<Result<bool>> RejectDieselFuelVoucherAsync(Vortex.Application.Dtos.RejectDieselFuelVoucherRequestDto request, CancellationToken ct = default);

    // Sub-lot D-01.133: brwBitacoraCancelacion.aspx, brwBitacoraECM.aspx
    Task<Result<List<Vortex.Application.Dtos.TripCancellationAuditItemDto>>> GetTripCancellationAuditLogsAsync(Vortex.Application.Dtos.TripCancellationAuditFilterRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TripCancellationAuditItemDto>> CancelTripWithAuditAsync(Vortex.Application.Dtos.CancelTripWithAuditRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.EcmDownloadLogItemDto>>> GetEcmDownloadLogsAsync(Vortex.Application.Dtos.EcmDownloadLogFilterRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.EcmDownloadLogItemDto>> RegisterEcmDownloadAsync(Vortex.Application.Dtos.RegisterEcmEngineDownloadRecordRequest request, CancellationToken ct = default);

    // Sub-lot D-01.134: brwBitacoraInfo.aspx, brwBitacoraMaster.aspx, brwBitacorasDespacho.aspx, brwBitacorasDespacho_v2.aspx, brwBitacorasyKilometrosRecorridos.aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.TripMasterLogOperationalSummaryDto>>> GetTripMasterLogOperationalSummariesAsync(Vortex.Application.Dtos.TripMasterLogFilterRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TripMasterLogOperationalSummaryDto>> SaveTripMasterLogOperationalSummaryAsync(Vortex.Application.Dtos.SaveTripMasterLogOperationalSummaryRequest request, CancellationToken ct = default);

    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.TripMasterPreLogConversionDto>>> GetTripMasterPreLogConversionsAsync(Vortex.Application.Dtos.TripMasterPreLogFilterRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TripMasterPreLogConversionDto>> ConvertPreLogToBitacoraAsync(Vortex.Application.Dtos.ConvertPreLogToBitacoraRequest request, CancellationToken ct = default);
    Task<Result<bool>> CancelPreLogAsync(Vortex.Application.Dtos.CancelPreLogRequest request, CancellationToken ct = default);

    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.TripDispatchEquipmentAssignmentDto>>> GetTripDispatchEquipmentAssignmentsAsync(Vortex.Application.Dtos.TripDispatchEquipmentFilterRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TripDispatchEquipmentAssignmentDto>> AssignDispatchEquipmentAsync(Vortex.Application.Dtos.AssignDispatchEquipmentRequest request, CancellationToken ct = default);
    Task<Result<bool>> ConfirmDispatchDepartureAsync(Vortex.Application.Dtos.ConfirmDispatchDepartureRequest request, CancellationToken ct = default);
    Task<Result<bool>> CancelDispatchDepartureAsync(Vortex.Application.Dtos.CancelDispatchDepartureRequest request, CancellationToken ct = default);

    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.TripDispatchStampingNotificationDto>>> GetTripDispatchStampingNotificationsAsync(Vortex.Application.Dtos.TripDispatchStampingFilterRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TripDispatchStampingNotificationDto>> UpdateStampingNotificationStatusAsync(Vortex.Application.Dtos.UpdateStampingNotificationStatusRequest request, CancellationToken ct = default);
    Task<Result<bool>> SendDistributionEmailNotificationAsync(Vortex.Application.Dtos.SendDistributionEmailNotificationRequest request, CancellationToken ct = default);

    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.TripDistanceOdometerAuditDto>>> GetTripDistanceOdometerAuditsAsync(Vortex.Application.Dtos.TripDistanceOdometerFilterRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TripDistanceOdometerAuditDto>> RecordTripOdometerAuditAsync(Vortex.Application.Dtos.RecordTripOdometerAuditRequest request, CancellationToken ct = default);
    Task<Result<bool>> ReconcileTripOdometerAuditAsync(Vortex.Application.Dtos.ReconcileTripOdometerAuditRequest request, CancellationToken ct = default);

    // Sub-lot D-01.137: brwCasetasAutorizar.aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.TollBoothExpenseAuthorizationItemLegacyDto>>> GetTollBoothExpenseAuthorizationsAsync(int companyId, int? tripLogId = null, string? authorizationStatus = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TollBoothExpenseAuthorizationItemLegacyDto>> SaveTollBoothTicketFolioAsync(Vortex.Application.Dtos.SaveTollBoothTicketFolioLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> RequestTollBoothAuthorizationAsync(Vortex.Application.Dtos.RequestTollBoothAuthorizationLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.140: brwClonarPedido.aspx (L723)
    Task<Result<Vortex.Application.Dtos.OrderCloningMaxLimitLegacyDto>> GetOrderCloningHeaderAsync(int companyId, int orderId, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.ClonedFreightOrderRowLegacyDto>>> BatchCloneFreightOrderAsync(Vortex.Application.Dtos.BatchCloneFreightOrderLegacyRequest request, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.ClonedFreightOrderRowLegacyDto>>> SearchClonedOrdersAsync(Vortex.Application.Dtos.ClonedOrderSearchFilterLegacyRequest filter, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ClonedFreightOrderRowLegacyDto>> UpdateClonedOrderBookingAndContainerAsync(Vortex.Application.Dtos.UpdateClonedOrderBookingContainerLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.143: brwConciliarArrendamientoFactura.aspx (L740) & brwConciliarCargasBitacoras.aspx (L741)
    Task<Result<Vortex.Application.Dtos.LeaseInvoiceReconciliationMarginLegacyDto>> GetLeaseInvoiceMarginSummaryLegacyAsync(int companyId, int vendorInvoiceId, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.LeaseInvoiceUnitLinkLegacyDto>>> ListLeaseInvoiceLinkedUnitsLegacyAsync(int companyId, int vendorInvoiceId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LeaseInvoiceUnitLinkLegacyDto>> LinkLeaseUnitToInvoiceLegacyAsync(Vortex.Application.Dtos.LinkLeaseUnitToInvoiceLegacyRequest request, CancellationToken ct = default);
    Task<Result<int>> UnlinkLeaseUnitsFromInvoiceLegacyAsync(Vortex.Application.Dtos.UnlinkLeaseUnitsFromInvoiceLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LeaseInvoiceReconciliationMarginLegacyDto>> SendLeaseInvoiceToCxPLegacyAsync(Vortex.Application.Dtos.SendLeaseInvoiceToCxPLegacyRequest request, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.FuelLoadTripBitacoraLinkLegacyDto>>> ListFuelLoadTripBitacoraLinksLegacyAsync(int companyId, int fuelLoadingEventId, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.FuelLoadTripBitacoraLinkLegacyDto>>> LinkFuelLoadToTripBitacorasLegacyAsync(Vortex.Application.Dtos.LinkFuelLoadToTripBitacorasLegacyRequest request, CancellationToken ct = default);
    Task<Result<int>> UnlinkFuelLoadTripBitacorasLegacyAsync(Vortex.Application.Dtos.UnlinkFuelLoadTripBitacorasLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.144: L746 Maniobras, L747 Salidas Almacen Consigna, L748 Vale Maniobras, L749 Viajes Permisionario
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.ManeuverInvoiceLinkLegacyDto>>> ListManeuverInvoiceLinksLegacyAsync(int companyId, int vendorInvoiceId, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.ManeuverInvoiceLinkLegacyDto>>> LinkManeuverVouchersToInvoiceLegacyAsync(Vortex.Application.Dtos.LinkManeuverVouchersToInvoiceLegacyRequest request, CancellationToken ct = default);
    Task<Result<int>> UnlinkManeuverVouchersFromInvoiceLegacyAsync(Vortex.Application.Dtos.UnlinkManeuverVouchersFromInvoiceLegacyRequest request, CancellationToken ct = default);
    Task<Result<int>> SendManeuverInvoiceToCxPLegacyAsync(Vortex.Application.Dtos.SendManeuverInvoiceToCxPLegacyRequest request, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.ConsignmentExitInvoiceMarginLegacyDto>> GetConsignmentExitInvoiceMarginLegacyAsync(int companyId, int vendorInvoiceId, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.ConsignmentWarehouseExitLinkLegacyDto>>> ListConsignmentExitInvoiceLinksLegacyAsync(int companyId, int vendorInvoiceId, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.ConsignmentWarehouseExitLinkLegacyDto>>> LinkConsignmentExitsToInvoiceLegacyAsync(Vortex.Application.Dtos.LinkConsignmentExitsToInvoiceLegacyRequest request, CancellationToken ct = default);
    Task<Result<int>> UnlinkConsignmentExitsFromInvoiceLegacyAsync(Vortex.Application.Dtos.UnlinkConsignmentExitsFromInvoiceLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ConsignmentExitInvoiceMarginLegacyDto>> SendConsignmentExitInvoiceToCxPLegacyAsync(Vortex.Application.Dtos.SendConsignmentExitInvoiceToCxPLegacyRequest request, CancellationToken ct = default);

    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.YardManeuverVoucherLinkLegacyDto>>> ListYardManeuverVoucherLinksLegacyAsync(int companyId, int vendorInvoiceId, int? orderId = null, string? containerNumber = null, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.YardManeuverVoucherLinkLegacyDto>>> LinkYardManeuverVouchersToInvoiceLegacyAsync(Vortex.Application.Dtos.LinkYardManeuverVouchersToInvoiceLegacyRequest request, CancellationToken ct = default);
    Task<Result<int>> UnlinkYardManeuverVouchersFromInvoiceLegacyAsync(Vortex.Application.Dtos.UnlinkYardManeuverVouchersFromInvoiceLegacyRequest request, CancellationToken ct = default);
    Task<Result<int>> SendYardManeuverVoucherInvoiceToCxPLegacyAsync(Vortex.Application.Dtos.SendYardManeuverVoucherInvoiceToCxPLegacyRequest request, CancellationToken ct = default);

    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.PermitCarrierTripLinkLegacyDto>>> ListPermitCarrierTripLinksLegacyAsync(int companyId, int vendorInvoiceId, int? orderId = null, string? containerNumber = null, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.PermitCarrierTripLinkLegacyDto>>> LinkPermitCarrierTripsToInvoiceLegacyAsync(Vortex.Application.Dtos.LinkPermitCarrierTripsToInvoiceLegacyRequest request, CancellationToken ct = default);
    Task<Result<int>> UnlinkPermitCarrierTripsFromInvoiceLegacyAsync(Vortex.Application.Dtos.UnlinkPermitCarrierTripsFromInvoiceLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.145: brwconfiguraciondocumentosdespacho.aspx (L753)
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.DispatchDocumentVisibilityConfigLegacyDto>>> ListDispatchDocumentConfigsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DispatchDocumentVisibilityConfigLegacyDto>> UpsertDispatchDocumentConfigLegacyAsync(Vortex.Application.Dtos.UpsertDispatchDocumentConfigLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DispatchDocumentVisibilityConfigLegacyDto>> ToggleDispatchDocumentVisibilityLegacyAsync(Vortex.Application.Dtos.ToggleDispatchDocumentVisibilityLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.146: brwConfiguracionReembarques.aspx (L761)
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.CompanyReshipmentRuleLegacyDto>>> ListCompanyReshipmentRulesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CompanyReshipmentRuleLegacyDto>> UpsertCompanyReshipmentRuleLegacyAsync(Vortex.Application.Dtos.UpsertCompanyReshipmentRuleLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CompanyReshipmentRuleLegacyDto>> ToggleCompanyReshipmentRuleLegacyAsync(Vortex.Application.Dtos.ToggleCompanyReshipmentRuleLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.148: brwConfirmarTicketComedor.aspx (L772)
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.CafeteriaTicketLegacyDto>>> ListCafeteriaTicketsLegacyAsync(int companyId, string? workerName = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CafeteriaTicketLegacyDto>> UpsertCafeteriaTicketLegacyAsync(Vortex.Application.Dtos.UpsertCafeteriaTicketLegacyRequest request, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.CafeteriaTicketLegacyDto>>> ConfirmCafeteriaTicketsBatchLegacyAsync(Vortex.Application.Dtos.ConfirmCafeteriaTicketsBatchLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.150: brwcontrolpuertasgate.aspx (L785)
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.YardGateUnitMovementLegacyDto>>> ListYardGateMovementsLegacyAsync(int companyId, string? yardName = null, string? unitNumber = null, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.YardGateUnitMovementLegacyDto>> RegisterYardGateCheckInLegacyAsync(Vortex.Application.Dtos.RegisterYardGateCheckInLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.YardGateUnitMovementLegacyDto>> RegisterYardGateCheckOutLegacyAsync(Vortex.Application.Dtos.RegisterYardGateCheckOutLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.153: brwDetalleDeCorridaCajaAhorro.aspx (L802) & brwDetalleReposicion.aspx (L805)
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.SavingsFundAmortizationScheduleLegacyDto>>> ListSavingsFundSchedulesLegacyAsync(int companyId, string? employeeNumber = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SavingsFundAmortizationScheduleLegacyDto>> PreviewSavingsFundScheduleLegacyAsync(Vortex.Application.Dtos.CalculateSavingsFundAmortizationLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SavingsFundAmortizationScheduleLegacyDto>> CreateSavingsFundScheduleLegacyAsync(Vortex.Application.Dtos.CalculateSavingsFundAmortizationLegacyRequest request, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.PettyCashReplenishmentSummaryLegacyDto>> QueryPettyCashReplenishmentDetailLegacyAsync(int companyId, string replenishmentFolio, bool excludeEliminated = true, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PettyCashReplenishmentMovementLegacyDto>> UpsertPettyCashReplenishmentMovementLegacyAsync(Vortex.Application.Dtos.UpsertPettyCashReplenishmentMovementLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.154: brwDetalleRuta.aspx (L806)
    Task<Result<Vortex.Application.Dtos.TripRouteDetailReportLegacyDto>> QueryTripRouteDetailLegacyAsync(int companyId, int bitacoraId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TripRouteDetailReportLegacyDto>> UpsertTripRouteDetailLegacyAsync(Vortex.Application.Dtos.UpsertTripRouteDetailLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.155: L815 brwDisponibilidadRemolques, L816 brwDisponibilidadTractos, L817 brwDisponibilidadUnidades
    Task<Result<Vortex.Application.Dtos.FleetUnitMonitoringResultLegacyDto>> QueryTrailerAvailabilityMonitoringLegacyAsync(int companyId, string? trailerType = null, string? unitNumber = null, string? clientName = null, string? originLocation = null, string? destinationLocation = null, System.DateTime? movementDateUtc = null, int? unitGroupId = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.FleetUnitMonitoringResultLegacyDto>> QueryTractorAvailabilityMonitoringLegacyAsync(int companyId, string? classification = null, string? economicNumber = null, string? operatorName = null, string? routeName = null, System.DateTime? dispatchDateFromUtc = null, System.DateTime? dispatchDateToUtc = null, System.DateTime? routeEndDateFromUtc = null, System.DateTime? routeEndDateToUtc = null, string? clientName = null, int? unitGroupId = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.FleetUnitMonitoringRowLegacyDto>> UpsertUnitMonitoringSnapshotLegacyAsync(Vortex.Application.Dtos.UpsertFleetUnitMonitoringLegacyRequest request, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.UnitAvailabilityGridResultLegacyDto>> QueryUnitAvailabilityGridLegacyAsync(int companyId, string? unitNumber = null, string? coordinatorName = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? simulatedTimeOfDayHm = null, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.UnitAvailabilityYardRowLegacyDto>>> UpdateUnitAvailabilityZonesBatchLegacyAsync(Vortex.Application.Dtos.UpdateUnitAvailabilityZonesBatchLegacyRequest request, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.UnitAvailabilityYardRowLegacyDto>>> UpdateUnitAvailabilityCommentsBatchLegacyAsync(Vortex.Application.Dtos.UpdateUnitAvailabilityCommentsBatchLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.UnitAvailabilityYardRowLegacyDto>> RegisterUnitAvailabilityFollowUpLegacyAsync(Vortex.Application.Dtos.RegisterUnitAvailabilityFollowUpLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.UnitAvailabilityGridResultLegacyDto>> SaveUnitAvailabilityFollowUpWindowConfigLegacyAsync(Vortex.Application.Dtos.SaveUnitAvailabilityFollowUpWindowConfigLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.156: L818 brwDocumentarViajesPagoPropietario, L819 brwDocumentosAdjuntos, L820 brwDocumentosDespacho
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.OwnerPayTripDispatchOrderLegacyDto>>> ListOwnerPayDispatchOrdersLegacyAsync(int companyId, string? status = null, string? unitNumber = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.OwnerPayTripDispatchOrderLegacyDto>> UpsertOwnerPayDispatchOrderLegacyAsync(Vortex.Application.Dtos.UpsertOwnerPayDispatchOrderLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.OwnerPayTripDispatchOrderLegacyDto>> ExecuteOwnerPayTripDispatchLegacyAsync(Vortex.Application.Dtos.ExecuteOwnerPayTripDispatchLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.OwnerPayTripDispatchOrderLegacyDto>> RollbackOwnerDispatchToSchedulingLegacyAsync(int companyId, int orderId, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.OwnerPayTripDispatchOrderLegacyDto>> ClearOwnerDispatchComponentLegacyAsync(Vortex.Application.Dtos.ClearOwnerDispatchComponentLegacyRequest request, CancellationToken ct = default);

    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.TripAttachmentDossierLegacyDto>>> ListTripAttachmentDossiersLegacyAsync(int companyId, string? tripFolio = null, string? attachmentTypeCode = null, string? employeeSubType = null, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TripAttachmentDossierLegacyDto>> UpsertTripAttachmentDossierLegacyAsync(Vortex.Application.Dtos.UpsertTripAttachmentDossierLegacyRequest request, CancellationToken ct = default);

    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.TripDispatchDocumentPacketLegacyDto>>> ListTripDispatchDocumentPacketsLegacyAsync(int companyId, string? dispatchFolio = null, string? documentType = null, string? clientGroupName = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TripDispatchDocumentPacketLegacyDto>> UpsertTripDispatchDocumentPacketLegacyAsync(Vortex.Application.Dtos.UpsertTripDispatchDocumentPacketLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TripDispatchDocumentPacketLegacyDto>> ApproveDispatchDocumentPacketLegacyAsync(Vortex.Application.Dtos.ApproveDispatchDocumentPacketLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.157: L825 brwEdoCtaCajaChica.aspx & L827 brwEliminaGastosSinDeposito.aspx
    Task<Result<Vortex.Application.Dtos.PettyCashStatementSummaryLegacyDto>> QueryPettyCashAccountStatementLegacyAsync(int companyId, int pettyCashBoxId, System.DateTime startDateUtc, System.DateTime endDateUtc, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PettyCashStatementLineLegacyDto>> RecordPettyCashStatementMovementLegacyAsync(Vortex.Application.Dtos.RecordPettyCashStatementMovementLegacyRequest request, CancellationToken ct = default);

    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.UnlinkedAuditedTravelExpenseLegacyDto>>> ListUnlinkedAuditedExpensesLegacyAsync(int companyId, string? operatorName = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.UnlinkedAuditedTravelExpenseLegacyDto>> RecordUnlinkedAuditedExpenseLegacyAsync(Vortex.Application.Dtos.RecordUnlinkedAuditedExpenseLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteUnlinkedAuditedExpenseLegacyAsync(int companyId, int expenseId, string user, CancellationToken ct = default);

    // Sub-lot D-01.158: L833 brwequipopermisionarios.aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.PermitCarrierEquipmentRosterLegacyDto>>> ListPermitCarrierEquipmentRosterLegacyAsync(int companyId, string? filter = null, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PermitCarrierEquipmentRosterLegacyDto>> UpsertPermitCarrierEquipmentLegacyAsync(Vortex.Application.Dtos.UpsertPermitCarrierEquipmentLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.160: L842 brwGastosExtraordinariosAutorizar.aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.ExtraordinaryExpenseApprovalLegacyDto>>> ListExtraordinaryExpenseApprovalsLegacyAsync(int companyId, int? expenseConceptId = null, string? status = null, string? operatorName = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ExtraordinaryExpenseApprovalLegacyDto>> UpsertExtraordinaryExpenseApprovalLegacyAsync(Vortex.Application.Dtos.UpsertExtraordinaryExpenseApprovalLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AuthorizeExtraordinaryExpensesBatchLegacyResultDto>> AuthorizeExtraordinaryExpensesLegacyAsync(Vortex.Application.Dtos.AuthorizeExtraordinaryExpensesBatchLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.161: L850 brwHistorialBitacoras, L851 brwHistorialBitacorasLogistica, L852 brwHistorialMovimientosPatio
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.TripLogTrackingHistoryLegacyDto>>> QueryTripLogTrackingHistoryLegacyAsync(int companyId, string? channelMode = null, string? bitacoraFolio = null, string? unitNumber = null, string? operatorName = null, string? corridorName = null, bool? emptyMovesOnly = null, bool? carrierOwnedOnly = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TripLogTrackingHistoryLegacyDto>> UpsertTripLogTrackingHistoryLegacyAsync(Vortex.Application.Dtos.UpsertTripLogTrackingHistoryLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TripLogTrackingHistoryLegacyDto>> UpdateTripLogStageFlagLegacyAsync(Vortex.Application.Dtos.UpdateTripLogStageFlagLegacyRequest request, string stageType, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TripLogTrackingHistoryLegacyDto>> RemoveTripLogRealArrivalLegacyAsync(int companyId, int trackingId, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.YardMovementHistorySummaryLegacyDto>> QueryYardMovementHistoryLegacyAsync(int companyId, string? movementFolio = null, string? operatorName = null, string? businessUnit = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.YardMovementHistoryLegacyDto>> UpsertYardMovementHistoryLegacyAsync(Vortex.Application.Dtos.UpsertYardMovementHistoryLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.162: L855 brwHistoricoAccesorios.aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.UnitAccessoryHistoryLegacyDto>>> QueryUnitAccessoryHistoryLegacyAsync(int companyId, string? unitNumber = null, string? operatorName = null, string? accessory = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.UnitAccessoryHistoryLegacyDto>> UpsertUnitAccessoryHistoryLegacyAsync(Vortex.Application.Dtos.UpsertUnitAccessoryHistoryLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.163: L864 brwinspeccionesctpat.aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.CtpatSecurityInspectionLegacyDto>>> QueryCtpatSecurityInspectionsLegacyAsync(int companyId, string? status = null, string? search = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CtpatSecurityInspectionLegacyDto>> UpsertCtpatSecurityInspectionLegacyAsync(Vortex.Application.Dtos.UpsertCtpatSecurityInspectionLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.164: L867 brwinspeccionfisicomecanica.aspx & L868 brwInspeccionUnidadPreviaViaje.aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.ChecklistInspectionSummaryLegacyDto>>> QueryChecklistInspectionSummariesLegacyAsync(int companyId, string? unitNumber = null, string? verdict = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ChecklistInspectionSummaryLegacyDto>> UpsertChecklistInspectionSummaryLegacyAsync(Vortex.Application.Dtos.UpsertChecklistInspectionSummaryLegacyRequest request, CancellationToken ct = default);

    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.PreTripInspectionFollowUpOrderLegacyDto>>> QueryPreTripInspectionFollowUpOrdersLegacyAsync(int companyId, string? economicNumber = null, string? orderStatus = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PreTripInspectionFollowUpOrderLegacyDto>> UpsertPreTripInspectionFollowUpLegacyAsync(Vortex.Application.Dtos.UpsertPreTripInspectionFollowUpLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PreTripInspectionFollowUpOrderLegacyDto>> GeneratePreTripMaintenanceOrderLegacyAsync(Vortex.Application.Dtos.GeneratePreTripMaintenanceOrderLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.166: L880 brwliquidacionesmargen.aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.TripSettlementMarginBiLegacyDto>>> QueryTripSettlementMarginBiLegacyAsync(int companyId, string? evaluation = null, string? search = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TripSettlementMarginBiLegacyDto>> UpsertTripSettlementMarginBiLegacyAsync(Vortex.Application.Dtos.UpsertTripSettlementMarginBiLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.168: L891 brwMapaLocalidades.aspx & L892 brwMasterDetalleRuta2.aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.LocalityGeoMapLegacyDto>>> QueryLocalitiesGeoMapLegacyAsync(int companyId, string? filter = null, string? state = null, bool? hasGeofence = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LocalityGeoMapLegacyDto>> UpsertLocalityGeoMapLegacyAsync(Vortex.Application.Dtos.UpsertLocalityGeoMapLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PreBitacoraRouteSummaryLegacyDto>> QueryPreBitacoraRouteSummaryLegacyAsync(int companyId, int preBitacoraId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PreBitacoraRouteSummaryLegacyDto>> AddPreBitacoraRouteSegmentLegacyAsync(Vortex.Application.Dtos.AddPreBitacoraRouteSegmentLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PreBitacoraRouteSummaryLegacyDto>> RegeneratePreBitacoraRouteLegacyAsync(Vortex.Application.Dtos.RegeneratePreBitacoraRouteLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PreBitacoraRouteSummaryLegacyDto>> DeletePreBitacoraRouteSegmentLegacyAsync(int companyId, int segmentRecordId, string user, CancellationToken ct = default);

    // Sub-lot D-01.169: L899 brwModRutasAsignacion.aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.AssignmentRouteDeviationLegacyDto>>> QueryAssignmentRouteDeviationsLegacyAsync(int companyId, int? assignmentId = null, string? tripFolio = null, string? search = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AssignmentRouteDeviationLegacyDto>> SaveAssignmentRouteDeviationLegacyAsync(Vortex.Application.Dtos.SaveAssignmentRouteDeviationLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.170: L905 brwMonitoreoServiciosPatio.aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.YardServiceMonitorLegacyDto>>> QueryYardServiceMonitorLegacyAsync(int companyId, string? yardName = null, string? vehicleVin = null, string? serviceTypeName = null, string? alertLevel = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.YardServiceMonitorLegacyDto>> SaveYardServiceMonitorLegacyAsync(Vortex.Application.Dtos.SaveYardServiceMonitorLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.171: L910 brwMovimientoCajaChicaConfirma.aspx
    Task<Result<Vortex.Application.Dtos.PettyCashDeliveryConfirmationSummaryLegacyDto>> QueryPettyCashConfirmationsLegacyAsync(int companyId, string? status = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? pettyCashBoxName = null, string? userFilter = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PettyCashDeliveryConfirmationLegacyDto>> SavePettyCashConfirmationLegacyAsync(Vortex.Application.Dtos.SavePettyCashDeliveryConfirmationLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PettyCashDeliveryConfirmationLegacyDto>> DecidePettyCashDeliveryLegacyAsync(Vortex.Application.Dtos.DecidePettyCashDeliveryLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.172: L914 brwMovimientoCajaChicaSol.aspx, L918 brwmovimientospatio.aspx & L919 brwMovimientosTransfer.aspx
    Task<Result<Vortex.Application.Dtos.PettyCashReplenishmentRequestSummaryLegacyDto>> QueryPettyCashReplenishmentRequestsLegacyAsync(int companyId, string? status = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? pettyCashBoxName = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PettyCashReplenishmentRequestLegacyDto>> SavePettyCashReplenishmentRequestLegacyAsync(Vortex.Application.Dtos.SavePettyCashReplenishmentRequestLegacyRequest request, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.PettyCashReplenishmentRequestLegacyDto>>> SubmitPettyCashReplenishmentRequestsLegacyAsync(Vortex.Application.Dtos.SubmitPettyCashReplenishmentRequestsLegacyRequest request, CancellationToken ct = default);

    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.InternalYardHostlerMovementLegacyDto>>> QueryInternalYardHostlerMovementsLegacyAsync(int companyId, string? search = null, string? status = null, string? movementType = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.InternalYardHostlerMovementLegacyDto>> SaveInternalYardHostlerMovementLegacyAsync(Vortex.Application.Dtos.SaveInternalYardHostlerMovementLegacyRequest request, CancellationToken ct = default);

    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.InternationalTransferMovementLegLegacyDto>>> QueryInternationalTransferLegsLegacyAsync(int companyId, int? orderId = null, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.InternationalTransferMovementLegLegacyDto>> SaveInternationalTransferLegLegacyAsync(Vortex.Application.Dtos.SaveInternationalTransferLegLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.InternationalTransferMovementLegLegacyDto>> CompleteInternationalTransferLegLegacyAsync(Vortex.Application.Dtos.CompleteInternationalTransferLegLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.176: L939 brwObtencionInformacionMyScania.aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.MyScaniaInfoFetchQueueRowLegacyDto>>> QueryMyScaniaInfoFetchQueueLegacyAsync(int companyId, string? scaniaUnitId = null, string? unitEconomicNumber = null, string? vin = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.MyScaniaInfoFetchQueueRowLegacyDto>> SaveMyScaniaUnitQueueLegacyAsync(Vortex.Application.Dtos.SaveMyScaniaUnitQueueLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SubmitMyScaniaFetchResultLegacyDto>> SubmitMyScaniaInfoFetchLegacyAsync(Vortex.Application.Dtos.SubmitMyScaniaFetchLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.177: L949 brwPanelMonitoreo.aspx
    Task<Result<Vortex.Application.Dtos.MonitoringPanelDashboardLegacyDto>> QueryMonitoringPanelDashboardLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.MonitoringPanelIndicatorRecordDto>> SaveMonitoringPanelIndicatorLegacyAsync(Vortex.Application.Dtos.SaveMonitoringPanelIndicatorLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.178: L950 brwPanelMonitoreo3.aspx
    Task<Result<Vortex.Application.Dtos.MonitoringPanelV3DashboardLegacyDto>> QueryMonitoringPanelV3DashboardLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.MonitoringPanelV3IndicatorRecordDto>> SaveMonitoringPanelV3IndicatorLegacyAsync(Vortex.Application.Dtos.SaveMonitoringPanelV3IndicatorLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.180: L962-L967 brwPedidosPendientesAsignar_v3..v6, Permisionarios & Despacho
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.DispatchComplianceOrderLegacyDto>>> QueryDispatchComplianceOrdersLegacyAsync(int companyId, string? orderFolio = null, string? dispatchStatus = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DispatchComplianceOrderLegacyDto>> SaveDispatchComplianceOrderLegacyAsync(Vortex.Application.Dtos.SaveDispatchComplianceOrderLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DispatchComplianceOrderLegacyDto>> ClearDispatchResourceLegacyAsync(int companyId, int recordId, string resourceType, string? user = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ExecuteCompliantDispatchResultLegacyDto>> ExecuteCompliantDispatchLegacyAsync(Vortex.Application.Dtos.ExecuteCompliantDispatchLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.GenerateConsolidatedMultiOrderTripResultLegacyDto>> GenerateConsolidatedMultiOrderTripLegacyAsync(Vortex.Application.Dtos.GenerateConsolidatedMultiOrderTripLegacyRequest request, CancellationToken ct = default);

    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.CarrierPermitDispatchLegacyDto>>> QueryCarrierPermitDispatchesLegacyAsync(int companyId, string? orderFolio = null, string? carrierName = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CarrierPermitDispatchLegacyDto>> SaveCarrierPermitDispatchLegacyAsync(Vortex.Application.Dtos.SaveCarrierPermitDispatchLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CarrierPermitDispatchLegacyDto>> AssignInstructionLetterLegacyAsync(Vortex.Application.Dtos.AssignInstructionLetterLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CarrierPermitDispatchLegacyDto>> DeleteCarrierXmlLegacyAsync(int companyId, int recordId, string? user = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CarrierPermitDispatchLegacyDto>> GenerateCarrierInstructionDispatchLegacyAsync(int companyId, int recordId, bool validateRoutesRule = true, string? user = null, CancellationToken ct = default);

    // Sub-lot D-01.181: L973 brwPickVinEncontrados.aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.DeletedUnitVinLegacyDto>>> SearchDeletedUnitVinsLegacyAsync(int companyId, string? vin = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DeletedUnitVinLegacyDto>> SaveDeletedUnitVinLegacyAsync(Vortex.Application.Dtos.SaveDeletedUnitVinLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.182: L979 BrwPosicionDeActivos.aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.AvlAssetLastPositionLegacyDto>>> QueryAvlAssetLastPositionsLegacyAsync(int companyId, string? assetName = null, int? ignitionState = null, string? locationFilter = null, decimal? maxDistanceKm = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AvlAssetLastPositionLegacyDto>> SaveAvlAssetLastPositionLegacyAsync(Vortex.Application.Dtos.SaveAvlAssetLastPositionLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.183: L980-L984 BrwPosicionDeActivos_1, _2, V2, brwposiciones & brwposicionessatelite
    Task<Result<Vortex.Application.Dtos.AvlAssetPositionExtendedQueryResultLegacyDto>> QueryAvlAssetPositionsExtendedLegacyAsync(int companyId, string? assetName = null, int? ignitionState = null, string? locationFilter = null, string? providerName = null, string? showMode = null, string? ecmGpsConnection = null, string? assetType = null, decimal? minSpeedKmH = null, int? baseId = null, bool isInitialLoad = false, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.AvlAssetPositionExtendedLegacyDto>>> ExportAvlAssetPositionsExtendedLegacyAsync(int companyId, string? assetName = null, int? ignitionState = null, string? locationFilter = null, string? providerName = null, string? showMode = null, string? ecmGpsConnection = null, string? assetType = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AvlAssetPositionExtendedLegacyDto>> SaveAvlAssetPositionExtendedLegacyAsync(Vortex.Application.Dtos.SaveAvlAssetPositionExtendedLegacyRequest request, CancellationToken ct = default);

    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.FleetGpsLivePositionLegacyDto>>> QueryFleetGpsLivePositionsLegacyAsync(int companyId, string? unitEconomicNumber = null, string? providerName = null, bool? isMoving = null, bool onlyPanic = false, string? search = null, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.FleetEngineTelemetryHistoryLegacyDto>>> QueryFleetEngineTelemetryHistoryLegacyAsync(int companyId, string? unitEconomicNumber = null, string? locationFilter = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.FleetEngineTelemetryHistoryLegacyDto>> SaveFleetGpsTelemetryPingLegacyAsync(Vortex.Application.Dtos.SaveFleetGpsTelemetryPingLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.188: L1011 BrwRastreoActivos.aspx
    Task<Result<Vortex.Application.Dtos.AssetTrackingReportResultLegacyDto>> QueryAssetTrackingHistoryLegacyAsync(int companyId, int? unitId = null, string? assetName = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, int? ignitionFilter = null, bool stoppedOnly = false, decimal? minSpeedKmH = null, decimal? maxSpeedKmH = null, int topRows = 500, CancellationToken ct = default);

    // Sub-lot D-01.193: L1041 brwReporteBitacorasSinLlegadaReal.aspx & L1042 brwReporteBitacorasSinSalidaReal.aspx
    Task<Result<Vortex.Application.Dtos.TripLogsPendingRealEventResultLegacyDto>> QueryTripLogsPendingRealEventLegacyAsync(int companyId, string missingEventType, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, int? tripId = null, string? bitacoraFolio = null, string? unitNumber = null, string? operatorName = null, string? corridorName = null, string? movementType = null, bool? carrierOwnedOnly = null, string? containerNumber = null, string? cartaPorteFolio = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TripLogTrackingHistoryLegacyDto>> RecordTripLogRealTimestampLegacyAsync(Vortex.Application.Dtos.RecordTripLogRealTimestampLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.195: L1052 brwReporteCedula.aspx & L1056 brwReporteColocacion.aspx
    Task<Result<Vortex.Application.Dtos.TripCostCedulaReportResultLegacyDto>> QueryTripCostCedulaReportLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.IReadOnlyList<string>>> GetEquipmentPlacementOriginOptionsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.EquipmentPlacementReportResultLegacyDto>> QueryEquipmentPlacementsReportLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? unitCode = null, string? customerName = null, string? originLocation = null, string? destinationLocation = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DispatchEquipmentPlacementResultLegacyDto>> DispatchEquipmentPlacementLegacyAsync(int companyId, int placementId, string? performedBy = null, CancellationToken ct = default);

    // Sub-lot D-01.200: L1086 brwReporteEvidenciasCliente.aspx
    Task<Result<Vortex.Application.Dtos.CustomerEvidenceReportResultLegacyDto>> QueryCustomerEvidencesReportLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? tripFolio = null, string? tractorNumber = null, string? driverName = null, string? dossierFolio = null, bool? isReleasedForBilling = null, string? attachmentTypeCode = null, string? attachmentTypeName = null, string? clientName = null, string? notesOrOrderRef = null, CancellationToken ct = default);

    // Wave 2 (L1139 brwReporteRendimiento.aspx)
    Task<Result<Vortex.Application.Features.FleetMaster.Dtos.FleetKmYieldReportWave02Dto>> QueryKmYieldSummaryReportWave02Async(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? unitCode = null, CancellationToken ct = default);
}
