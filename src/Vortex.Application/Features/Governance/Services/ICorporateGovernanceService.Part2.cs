using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Governance.Services;

public partial interface ICorporateGovernanceService
{
    // Sub-lot D-01.169: L898 brwModPedidosAsignacion.aspx & L900 brwmonitoreocadenafrio.aspx
    Task<Result<List<AssignmentOrderContainerEditLegacyDto>>> QueryAssignmentOrderContainersLegacyAsync(int companyId, int? assignmentId = null, string? search = null, string? orderStatus = null, CancellationToken ct = default);
    Task<Result<AssignmentOrderContainerEditLegacyDto>> SaveAssignmentOrderContainerEditLegacyAsync(SaveAssignmentOrderContainerEditLegacyRequest request, CancellationToken ct = default);
    Task<Result<AssignmentOrderContainerEditLegacyDto>> RebuildAssignmentCartaPortePdfLegacyAsync(int companyId, int recordId, string? user = null, CancellationToken ct = default);

    Task<Result<ColdChainMonitorSummaryLegacyDto>> QueryColdChainTemperatureMonitorLegacyAsync(int companyId, string? folio = null, bool? onlyExcursions = null, string? temperatureZone = null, CancellationToken ct = default);
    Task<Result<ColdChainTemperatureMonitorLegacyDto>> RecordColdChainTemperatureReadingLegacyAsync(RecordColdChainTemperatureLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.170: L904 brwMonitoreoOrdenCompra.aspx, L906 brwMonitorEstatusFacturaProveedor.aspx & L907 Completo
    Task<Result<List<PurchaseOrderProductMonitorLegacyDto>>> QueryPurchaseOrderMonitorLegacyAsync(int companyId, string? productCode = null, string? productName = null, string? orderFolio = null, string? supplierName = null, string? requesterName = null, CancellationToken ct = default);
    Task<Result<PurchaseOrderProductMonitorLegacyDto>> SavePurchaseOrderMonitorLegacyAsync(SavePurchaseOrderMonitorLegacyRequest request, CancellationToken ct = default);
    Task<Result<PurchaseOrderProductMonitorLegacyDto>> AuthorizePurchaseOrderItemLegacyAsync(int companyId, int recordId, string? user = null, CancellationToken ct = default);
    Task<Result<bool>> DeletePurchaseOrderItemLegacyAsync(int companyId, int recordId, string? user = null, CancellationToken ct = default);

    Task<Result<List<VendorInvoiceStatusMonitorLegacyDto>>> QueryVendorInvoiceStatusMonitorLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? approvalStatus = null, int? vendorId = null, bool isExternalVendorUser = false, int? externalVendorId = null, CancellationToken ct = default);
    Task<Result<VendorInvoiceFullMonitorSummaryLegacyDto>> QueryVendorInvoiceFullMonitorLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? approvalStatus = null, int? vendorId = null, bool isExternalVendorUser = false, int? externalVendorId = null, CancellationToken ct = default);
    Task<Result<VendorInvoiceFullAuditMonitorLegacyDto>> SaveVendorInvoiceStatusMonitorLegacyAsync(SaveVendorInvoiceStatusMonitorLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.173: L922 brwMuestraConsolidaciones.aspx & L923 brwNeteoClienteProveedor.aspx
    Task<Result<List<VinTripConsolidationMonitorLegacyDto>>> QueryVinTripConsolidationsLegacyAsync(int companyId, int? vinId = null, int? vinSeriesNumber = null, CancellationToken ct = default);
    Task<Result<VinTripConsolidationMonitorLegacyDto>> SaveVinTripConsolidationLegacyAsync(SaveVinTripConsolidationMonitorLegacyRequest request, CancellationToken ct = default);

    Task<Result<List<ClientVendorNettingHeaderLegacyDto>>> QueryClientVendorNettingLegacyAsync(int companyId, string? status = null, int? clientId = null, CancellationToken ct = default);
    Task<Result<ClientVendorNettingHeaderLegacyDto>> CreateClientVendorNettingHeaderLegacyAsync(CreateClientVendorNettingHeaderLegacyRequest request, CancellationToken ct = default);
    Task<Result<ClientVendorNettingHeaderLegacyDto>> AddClientVendorNettingLineLegacyAsync(AddClientVendorNettingLineLegacyRequest request, CancellationToken ct = default);
    Task<Result<ClientVendorNettingHeaderLegacyDto>> ApplyClientVendorNettingLegacyAsync(int companyId, int nettingHeaderId, string? user = null, CancellationToken ct = default);
    Task<Result<ClientVendorNettingHeaderLegacyDto>> UnapplyClientVendorNettingLegacyAsync(int companyId, int nettingHeaderId, string? user = null, CancellationToken ct = default);
    Task<Result<ClientVendorNettingHeaderLegacyDto>> StampClientVendorNettingLegacyAsync(int companyId, int nettingHeaderId, string? user = null, CancellationToken ct = default);
    Task<Result<ClientVendorNettingHeaderLegacyDto>> CancelClientVendorNettingLegacyAsync(int companyId, int nettingHeaderId, string? user = null, CancellationToken ct = default);

    // Sub-lot D-01.176: L938 brwnotificaciones.aspx & L941–L943 Ordenes Compra Autorizar[2/Usuario]
    Task<Result<PendingTaskNotificationsSummaryLegacyDto>> QueryPendingTaskNotificationsLegacyAsync(int companyId, string? userLogin = null, CancellationToken ct = default);
    Task<Result<PendingTaskNotificationRowLegacyDto>> SavePendingTaskNotificationLegacyAsync(SavePendingTaskNotificationLegacyRequest request, CancellationToken ct = default);

    Task<Result<PurchaseOrderStaggeredApprovalSummaryLegacyDto>> QueryPurchaseOrderStaggeredApprovalsLegacyAsync(int companyId, string? productCode = null, string? productName = null, string? orderFolio = null, string? supplierName = null, string? requesterName = null, string? baseCode = null, string? generatedByUser = null, string? status = null, string? userFilter = null, string? assignedAuthorizerUser = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<PurchaseOrderStaggeredApprovalRowLegacyDto>> SavePurchaseOrderStaggeredApprovalLegacyAsync(SavePurchaseOrderStaggeredApprovalLegacyRequest request, CancellationToken ct = default);
    Task<Result<List<PurchaseOrderStaggeredApprovalRowLegacyDto>>> BatchAuthorizePurchaseOrderFoliosLegacyAsync(BatchAuthorizePurchaseOrderFoliosLegacyRequest request, CancellationToken ct = default);
    Task<Result<PurchaseOrderStaggeredApprovalRowLegacyDto>> DeauthorizeStaggeredPurchaseOrderLegacyAsync(int companyId, int recordId, string? user = null, CancellationToken ct = default);
    Task<Result<PurchaseOrderStaggeredApprovalRowLegacyDto>> CancelStaggeredPurchaseOrderLineLegacyAsync(int companyId, int recordId, string? user = null, CancellationToken ct = default);

    Task<Result<PurchaseOrderPartidaConsolidatedSummaryLegacyDto>> QueryPurchaseOrderPartidasForAuth2LegacyAsync(int companyId, string? orderFolio = null, string? supplierName = null, string? requesterName = null, string? status = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? userLogin = null, decimal? userMaxPurchaseLimit = null, CancellationToken ct = default);
    Task<Result<PurchaseOrderPartidaMonitorLegacyDto>> SavePurchaseOrderPartidaMonitorLegacyAsync(SavePurchaseOrderPartidaMonitorLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeletePurchaseOrderPartidaSafelyLegacyAsync(int companyId, int recordId, string? user = null, CancellationToken ct = default);
    Task<Result<BatchPurchaseOrderCommunicationResultLegacyDto>> ProcessBatchPurchaseOrderPrintOrEmailLegacyAsync(BatchPurchaseOrderCommunicationLegacyRequest request, CancellationToken ct = default);

    Task<Result<List<PurchaseOrderPartidaMonitorLegacyDto>>> QueryUserPurchaseOrderDetailsLegacyAsync(int companyId, string? productCode = null, string? productName = null, string? orderFolio = null, string? supplierName = null, string? requesterName = null, string? status = null, CancellationToken ct = default);
    Task<Result<PurchaseOrderPartidaMonitorLegacyDto>> AuthorizeUserPurchaseOrderLineLegacyAsync(int companyId, int recordId, string? user = null, CancellationToken ct = default);
    Task<Result<PurchaseOrderPartidaMonitorLegacyDto>> CancelUserPurchaseOrderLineLegacyAsync(int companyId, int recordId, string? user = null, CancellationToken ct = default);

    // Sub-lot D-01.177: L944 brwOrdenCompraProveedor.aspx
    Task<Result<System.Collections.Generic.List<VendorPurchaseOrderBrowseLegacyDto>>> QueryVendorPurchaseOrdersLegacyAsync(int companyId, string? orderFolio = null, string? supplierName = null, string? requesterName = null, string? status = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? assignedUser = null, CancellationToken ct = default);
    Task<Result<VendorPurchaseOrderBrowseLegacyDto>> SaveVendorPurchaseOrderLegacyAsync(SaveVendorPurchaseOrderBrowseLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.178: L951 brwParametrizacionCompatibilidad.aspx & L955 brwPartidasOrdenesdeCompra.aspx
    Task<Result<System.Collections.Generic.List<AccountingParameterConfigLegacyDto>>> QueryAccountingParametersLegacyAsync(int companyId, string? filter = null, CancellationToken ct = default);
    Task<Result<AccountingParameterConfigLegacyDto>> GetAccountingParameterDetailLegacyAsync(int companyId, int recordId, CancellationToken ct = default);
    Task<Result<AccountingParameterConfigLegacyDto>> SaveAccountingParameterConfigLegacyAsync(SaveAccountingParameterConfigLegacyRequest request, CancellationToken ct = default);

    Task<Result<PurchaseOrderLineReportSummaryLegacyDto>> QueryPurchaseOrderLineReportLegacyAsync(int companyId, int? orderNumber = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? supplierName = null, string? productName = null, string? productCode = null, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<PurchaseOrderLineReportRowLegacyDto>>> ExportPurchaseOrderLineReportLegacyAsync(int companyId, int? orderNumber = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? supplierName = null, string? productName = null, string? productCode = null, CancellationToken ct = default);
    Task<Result<PurchaseOrderLineReportRowLegacyDto>> SavePurchaseOrderLineReportLegacyAsync(SavePurchaseOrderLineReportLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.179: L956 brwPartidasRequisiciones.aspx
    Task<Result<System.Collections.Generic.List<RequisitionLineReportRowLegacyDto>>> QueryRequisitionLineReportLegacyAsync(int companyId, int? requisitionNumber = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? requesterName = null, string? destinationName = null, string? productCode = null, string? productName = null, int? statusCode = null, int? warehouseId = null, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<RequisitionLineReportRowLegacyDto>>> ExportRequisitionLineReportLegacyAsync(int companyId, int? requisitionNumber = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? requesterName = null, string? destinationName = null, string? productCode = null, string? productName = null, int? statusCode = null, int? warehouseId = null, CancellationToken ct = default);
    Task<Result<RequisitionLineReportRowLegacyDto>> SaveRequisitionLineReportLegacyAsync(SaveRequisitionLineReportLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.181: L971 brwPermisosGruposUsuarios.aspx
    Task<Result<Vortex.Application.Dtos.SecurityGroupDirectoryLegacyDto>> CreateSecurityGroupDirectoryLegacyAsync(Vortex.Application.Dtos.CreateSecurityGroupDirectoryLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.UserGroupPermissionSummaryLegacyDto>> QueryUserGroupPermissionsLegacyAsync(int companyId, string? userLogin, string? filter = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ModifyUserGroupPermissionsResultLegacyDto>> AssignUserGroupPermissionsLegacyAsync(Vortex.Application.Dtos.ModifyUserGroupPermissionsLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ModifyUserGroupPermissionsResultLegacyDto>> RemoveUserGroupPermissionsLegacyAsync(Vortex.Application.Dtos.ModifyUserGroupPermissionsLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ModifyUserGroupPermissionsResultLegacyDto>> CloneUserGroupPermissionsLegacyAsync(Vortex.Application.Dtos.CloneUserGroupPermissionsLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.200: L1082 brwReporteDevolucionesPrestamos.aspx
    Task<Result<Vortex.Application.Dtos.LoanReturnHeaderLegacyDto>> GetLoanReturnHeaderLegacyAsync(int companyId, int assignmentId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.LoanReturnDetailLegacyDto>>> ListLoanReturnDetailsLegacyAsync(int companyId, int? assignmentId = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.LoanReturnProductItemLegacyDto>>> ListLoanReturnProductsLegacyAsync(int companyId, int detailId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LoanReturnOperationResultLegacyDto>> ReturnSingleLoanProductLineLegacyAsync(int companyId, int productItemId, string? performedBy = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LoanReturnOperationResultLegacyDto>> SubmitLoanProductReturnQuantitiesLegacyAsync(Vortex.Application.Dtos.SubmitLoanProductReturnQuantitiesLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LoanReturnOperationResultLegacyDto>> BulkReturnAllLoanProductsLegacyAsync(Vortex.Application.Dtos.BulkReturnAllLoanProductsLegacyRequest request, CancellationToken ct = default);
}
