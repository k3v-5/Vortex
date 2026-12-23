using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.CommercialAgreementsPricing.Dtos;

namespace Vortex.Application.Features.CommercialAgreementsPricing.Services;

public partial interface ICommercialAgreementsPricingService
{
    Task<Result<PricingAgreementKpisDto>> GetKpisAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<List<CommercialFreightAgreementDto>>> GetAgreementsAsync(int companyId, string? status = null, CancellationToken cancellationToken = default);
    Task<Result<CommercialFreightAgreementDto>> GetAgreementByIdAsync(int companyId, int agreementId, CancellationToken cancellationToken = default);
    Task<Result<CommercialFreightAgreementDto>> CreateAgreementAsync(int companyId, CreateCommercialFreightAgreementRequest request, CancellationToken cancellationToken = default);
    Task<Result<AgreementRouteTariffItemDto>> CreateAgreementRouteItemAsync(int companyId, CreateAgreementRouteTariffItemRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> ProcessAgreementApprovalAsync(int companyId, ProcessAgreementApprovalRequest request, CancellationToken cancellationToken = default);

    Task<Result<List<FreightPricingQuoteDto>>> GetQuotesAsync(int companyId, string? status = null, CancellationToken cancellationToken = default);
    Task<Result<FreightPricingQuoteDto>> GetQuoteByIdAsync(int companyId, int quoteId, CancellationToken cancellationToken = default);
    Task<Result<FreightPricingQuoteDto>> CreateQuoteAsync(int companyId, CreateFreightPricingQuoteRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> AcceptQuoteAsync(int companyId, int quoteId, string user, CancellationToken cancellationToken = default);
    Task<Result<bool>> RejectQuoteAsync(int companyId, int quoteId, string reason, string user, CancellationToken cancellationToken = default);

    Task<Result<FreightPricingSimulationDto>> ProcessSimulationAsync(int companyId, RunFreightPricingSimulationRequest request, CancellationToken cancellationToken = default);

    Task<Result<List<DynamicKmTariffMatrixDto>>> GetKmTariffMatrixAsync(int companyId, string? vehicleType = null, CancellationToken cancellationToken = default);
    Task<Result<DynamicKmTariffMatrixDto>> UpdateKmTariffAsync(int companyId, UpsertDynamicKmTariffRequest request, CancellationToken cancellationToken = default);

    Task<Result<List<ManueverChargeTariffDto>>> GetManueverTariffsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<ManueverChargeTariffDto>> UpdateManueverTariffAsync(int companyId, UpsertManueverChargeTariffRequest request, CancellationToken cancellationToken = default);

    Task<Result<List<FreightQuoteClauseDto>>> GetClausesAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<List<PricingSystemParameterDto>>> GetSystemParametersAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<bool>> SendQuoteEmailAsync(int companyId, SendQuoteEmailRequest request, CancellationToken cancellationToken = default);

    Task<Result<QuotationPdfTermsLegacyDto>> GetQuotationPdfTermsLegacyAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<QuotationPdfTermsLegacyDto>> SaveQuotationPdfTermsLegacyAsync(int companyId, SaveQuotationPdfTermsLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<List<QuotationPdfTrailerCostLegacyDto>>> GetQuotationTrailerCostsLegacyAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<QuotationPdfTrailerCostLegacyDto>> GetQuotationTrailerCostByIdLegacyAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<QuotationPdfTrailerCostLegacyDto>> SaveQuotationTrailerCostLegacyAsync(int companyId, SaveQuotationPdfTrailerCostLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteQuotationTrailerCostLegacyAsync(int companyId, int id, string? user, CancellationToken cancellationToken = default);

    Task<Result<CommercialAgreementB1LegacyDto>> GetCommercialAgreementB1ByIdLegacyAsync(int companyId, int agreementId, CancellationToken cancellationToken = default);
    Task<Result<CommercialAgreementB1LegacyDto>> SaveCommercialAgreementB1LegacyAsync(int companyId, SaveCommercialAgreementB1LegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<CommercialAgreementB1LegacyDto>> CloneCommercialAgreementB1LegacyAsync(int companyId, CloneCommercialAgreementB1Request request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteCommercialAgreementB1LegacyAsync(int companyId, DeleteCommercialAgreementB1Request request, CancellationToken cancellationToken = default);
    Task<Result<CommercialAgreementB1LegacyDto>> RecalculateDieselB1LegacyAsync(int companyId, RecalculateAgreementDieselB1Request request, CancellationToken cancellationToken = default);

    Task<Result<List<SalesQuotationLegacyDto>>> ListSalesQuotationsLegacyAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<SalesQuotationLegacyDto>> GetSalesQuotationLegacyAsync(int companyId, int quoteId, CancellationToken cancellationToken = default);
    Task<Result<SalesQuotationLegacyDto>> SaveSalesQuotationLegacyAsync(int companyId, SaveSalesQuotationLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteSalesQuotationLegacyAsync(int companyId, int quoteId, string user, CancellationToken cancellationToken = default);
    Task<Result<SalesQuotationLegacyDto>> AuthorizeSalesQuotationLegacyAsync(int companyId, AuthorizeSalesQuotationLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<ConvertSalesQuotationToAgreementResultDto>> ConvertSalesQuotationToAgreementLegacyAsync(int companyId, int quoteId, string user, CancellationToken cancellationToken = default);
    Task<Result<List<SalesQuotationAmountLegacyDto>>> GetSalesQuotationAmountsLegacyAsync(int companyId, int quoteId, CancellationToken cancellationToken = default);
    Task<Result<SalesQuotationAmountLegacyDto>> SaveSalesQuotationAmountLegacyAsync(int companyId, SaveSalesQuotationAmountLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteSalesQuotationAmountLegacyAsync(int companyId, int amountId, string user, CancellationToken cancellationToken = default);
    Task<Result<List<SalesQuotationRouteLegacyDto>>> GetSalesQuotationRoutesLegacyAsync(int companyId, int quoteId, CancellationToken cancellationToken = default);
    Task<Result<SalesQuotationRouteLegacyDto>> SaveSalesQuotationRouteLegacyAsync(int companyId, SaveSalesQuotationRouteLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteSalesQuotationRouteLegacyAsync(int companyId, int routeId, string user, CancellationToken cancellationToken = default);

    Task<Result<List<Vortex.Application.Dtos.QuoteLegendLegacyDto>>> ListQuoteLegendsLegacyAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.QuoteLegendLegacyDto>> GetQuoteLegendByIdLegacyAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.QuoteLegendLegacyDto>> SaveQuoteLegendLegacyAsync(int companyId, Vortex.Application.Dtos.SaveQuoteLegendLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteQuoteLegendLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);

    Task<Result<Vortex.Application.Dtos.ModifyConvenioAmountResponse>> ModifyConvenioAmountLegacyAsync(int companyId, Vortex.Application.Dtos.ModifyConvenioAmountRequest request, string user, CancellationToken cancellationToken = default);

    Task<Result<Vortex.Application.Dtos.ManeuverTariffCatalogsDto>> GetManeuverTariffCatalogsLegacyAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.ManeuverTariffLegacyDto>>> ListManeuverTariffsLegacyAsync(int companyId, int? providerId = null, int? serviceTypeId = null, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.ManeuverTariffLegacyDto>> GetManeuverTariffByIdLegacyAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.ManeuverTariffLegacyDto>> SaveManeuverTariffLegacyAsync(int companyId, Vortex.Application.Dtos.SaveManeuverTariffLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteManeuverTariffLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);

    Task<Result<Vortex.Application.Dtos.PricingMailDualConfigLegacyDto>> GetPricingMailConfigsLegacyAsync(int companyId, string? mailType = null, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.PricingMailConfigItemLegacyDto>> SavePricingMailConfigLegacyAsync(int companyId, Vortex.Application.Dtos.SavePricingMailConfigLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeletePricingMailConfigLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PricingNoteCatalogLegacyDto>>> ListPricingNotesLegacyAsync(int companyId, int? id = null, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.PricingNoteCatalogLegacyDto>> SavePricingNoteLegacyAsync(int companyId, Vortex.Application.Dtos.SavePricingNoteLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeletePricingNoteLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);

    Task<Result<Vortex.Application.Dtos.PricingSystemParameterCatalogsLegacyDto>> GetPricingSystemParameterCatalogsLegacyAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PricingSystemParameterExtendedLegacyDto>>> ListPricingSystemParametersExtendedLegacyAsync(int companyId, string? code = null, string? name = null, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.PricingSystemParameterExtendedLegacyDto>> SavePricingSystemParameterExtendedLegacyAsync(int companyId, Vortex.Application.Dtos.SavePricingSystemParameterExtendedRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeletePricingSystemParameterExtendedLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PricingAuthHierarchyUserOptionLegacyDto>>> GetPricingAuthUsersLegacyAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PricingAuthHierarchyPermissionLegacyDto>>> ListPricingAuthPermissionsLegacyAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.PricingAuthHierarchyPermissionLegacyDto>> SavePricingAuthPermissionLegacyAsync(int companyId, Vortex.Application.Dtos.SavePricingAuthPermissionLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeletePricingAuthPermissionLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PricingSeriesTypeOptionLegacyDto>>> GetPricingSeriesTypesLegacyAsync(int companyId, string? typeKey = null, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PricingSeriesCatalogLegacyDto>>> ListPricingSeriesCatalogLegacyAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.PricingSeriesCatalogLegacyDto>> SavePricingSeriesCatalogLegacyAsync(int companyId, Vortex.Application.Dtos.SavePricingSeriesCatalogLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeletePricingSeriesCatalogLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PricingCatalogTypeLegacyDto>>> ListPricingCatalogTypesLegacyAsync(int companyId, string? name = null, bool? isDropDown = null, bool? isCheckList = null, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PricingCatalogTypeAnswerLegacyDto>>> GetPricingCatalogTypeAnswersLegacyAsync(int companyId, int catalogTypeId, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.PricingCatalogTypeLegacyDto>> SavePricingCatalogTypeLegacyAsync(int companyId, Vortex.Application.Dtos.SavePricingCatalogTypeLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeletePricingCatalogTypeLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);

    // Sub-lot D-01.128 Parity (L650 & L651)
    Task<Result<PagedResult<Vortex.Application.Dtos.OrderAdditionalChargeAuthorizationDto>>> SearchOrderAdditionalChargeAuthorizationsLegacyAsync(Vortex.Application.Dtos.OrderAdditionalChargeAuthorizationSearchRequest request, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.OrderAdditionalChargeAuthorizationActionResult>> AuthorizeOrderAdditionalChargeLegacyAsync(Vortex.Application.Dtos.AuthorizeOrderAdditionalChargeRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<PagedResult<Vortex.Application.Dtos.CommercialQuoteAuthorizationDto>>> SearchCommercialQuoteAuthorizationsLegacyAsync(Vortex.Application.Dtos.CommercialQuoteAuthorizationSearchRequest request, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.CommercialQuoteAuthorizationActionResult>> AuthorizeCommercialQuoteLegacyAsync(Vortex.Application.Dtos.AuthorizeCommercialQuoteRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.CommercialQuoteAuthorizationActionResult>> BatchAuthorizeCommercialQuotesLegacyAsync(Vortex.Application.Dtos.BatchAuthorizeCommercialQuotesRequest request, string user, CancellationToken cancellationToken = default);

    // Sub-lot D-01.129 Parity (L660 & L661)
    Task<PagedResult<Vortex.Application.Dtos.CommercialFreightAgreementItemDto>> SearchCommercialFreightAgreementsAsync(Vortex.Application.Dtos.CommercialFreightAgreementSearchRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> AuthorizeCommercialFreightAgreementAsync(Vortex.Application.Dtos.AuthorizeCommercialFreightAgreementRequest request, CancellationToken cancellationToken = default);
    Task<Result<int>> BatchAuthorizeCommercialFreightAgreementsAsync(Vortex.Application.Dtos.BatchAuthorizeCommercialFreightAgreementRequest request, CancellationToken cancellationToken = default);
    Task<PagedResult<Vortex.Application.Dtos.CommercialSalesAgreementRateChangeItemDto>> SearchSalesAgreementRateChangesAsync(Vortex.Application.Dtos.CommercialSalesAgreementRateChangeSearchRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> AuthorizeSalesAgreementRateChangeAsync(Vortex.Application.Dtos.AuthorizeSalesAgreementRateChangeRequest request, CancellationToken cancellationToken = default);

    // Sub-lot D-01.130 Parity (L662)
    Task<Result<List<Vortex.Application.Dtos.SupplierQuoteItemDto>>> GetSupplierQuotesForAuthorizationAsync(Vortex.Application.Dtos.SupplierQuoteFilterDto filter, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.AuthorizeSupplierQuoteResponse>> AuthorizeSupplierQuoteAsync(Vortex.Application.Dtos.AuthorizeSupplierQuoteRequest request, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.DeauthorizeSupplierQuoteResponse>> DeauthorizeSupplierQuoteAsync(Vortex.Application.Dtos.DeauthorizeSupplierQuoteRequest request, CancellationToken cancellationToken = default);

    // Sub-lot D-01.140 Parity (L724: brwComparacionSaldosPronosticoCobranzaPagoProveedores.aspx)
    Task<Result<Vortex.Application.Dtos.CollectionVsPayableComparisonResultLegacyDto>> GetCollectionVsPayableComparisonAsync(Vortex.Application.Dtos.CollectionVsPayableComparisonFilterLegacyRequest filter, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.ValidatePayablePaymentSelectionResultLegacyDto>> ValidatePayablePaymentSelectionAsync(Vortex.Application.Dtos.ValidatePayablePaymentSelectionLegacyRequest request, CancellationToken cancellationToken = default);

    // Sub-lot D-01.150 Parity (L783 ContactosCRM, L786 ConvenioDetalleRuta, L787 ConveniosAliados)
    Task<Result<List<Vortex.Application.Dtos.CrmContactDirectoryLegacyDto>>> ListCrmContactsLegacyAsync(int companyId, string? contactFilter = null, string? companyFilter = null, string? contactType = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CrmContactDirectoryLegacyDto>> SaveCrmContactLegacyAsync(Vortex.Application.Dtos.SaveCrmContactDirectoryLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteCrmContactLegacyAsync(int companyId, int contactId, string user, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.CrmContactTaskFollowUpLegacyDto>>> ListCrmContactTasksOrNotesLegacyAsync(int companyId, int contactId, string? entryKind = null, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CrmContactTaskFollowUpLegacyDto>> CreateCrmContactTaskOrNoteLegacyAsync(Vortex.Application.Dtos.CreateCrmContactTaskOrNoteLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CrmContactTaskFollowUpLegacyDto>> CloseCrmContactTaskLegacyAsync(Vortex.Application.Dtos.CloseCrmContactTaskLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteCrmContactTaskLegacyAsync(int companyId, int taskId, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.AgreementRouteDetailSummaryLegacyDto>> GetAgreementRouteDetailSummaryLegacyAsync(int companyId, int agreementId, int? orderId = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AgreementRouteDetailSummaryLegacyDto>> AddAgreementRouteSegmentLegacyAsync(Vortex.Application.Dtos.AddAgreementRouteSegmentLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AgreementRouteDetailSummaryLegacyDto>> ReorderAgreementRouteSegmentLegacyAsync(Vortex.Application.Dtos.ReorderAgreementRouteSegmentLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AgreementRouteDetailSummaryLegacyDto>> DeleteAgreementRouteSegmentLegacyAsync(int companyId, int routeSegmentRecordId, bool hasUnstampedOrders, string user, CancellationToken ct = default);

    Task<Result<List<Vortex.Application.Dtos.AllyCarrierAgreementLegacyDto>>> ListAllyCarrierAgreementsLegacyAsync(int companyId, string? allyCarrierName = null, bool? onlyActive = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AllyCarrierAgreementLegacyDto>> UpsertAllyCarrierAgreementLegacyAsync(Vortex.Application.Dtos.UpsertAllyCarrierAgreementLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.151 Parity (L788 brwconvenioventa, L789 brwconvenioventavehiculos, L790 brwCotizador, L791 brwcotizadorcrm)
    Task<Result<List<Vortex.Application.Dtos.CommercialSalesAgreementBrowseLegacyDto>>> BrowseCommercialSalesAgreementsLegacyAsync(int companyId, string? status = null, bool showAll = false, string? agreementCode = null, string? clientName = null, string? businessUnit = null, string? originName = null, string? destinationName = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CommercialSalesAgreementBrowseLegacyDto>> SaveCommercialSalesAgreementBrowseLegacyAsync(Vortex.Application.Dtos.SaveCommercialSalesAgreementBrowseLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CommercialSalesAgreementBrowseLegacyDto>> CloneCommercialSalesAgreementBrowseLegacyAsync(int companyId, int agreementId, string user, CancellationToken ct = default);
    Task<Result<bool>> DeleteCommercialSalesAgreementBrowseLegacyAsync(Vortex.Application.Dtos.DeleteCommercialSalesAgreementBrowseLegacyRequest request, CancellationToken ct = default);

    Task<Result<List<Vortex.Application.Dtos.VehicleRouteTariffConfigLegacyDto>>> ListVehicleRouteTariffsLegacyAsync(int companyId, string? clientName = null, string? vehicleCategory = null, string? corridorName = null, bool? onlyActive = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.VehicleRouteTariffConfigLegacyDto>> UpsertVehicleRouteTariffLegacyAsync(Vortex.Application.Dtos.UpsertVehicleRouteTariffConfigLegacyRequest request, CancellationToken ct = default);
    Task<Result<int>> BulkUpdateVehicleRouteTariffsLegacyAsync(Vortex.Application.Dtos.BulkUpdateVehicleRouteTariffLegacyRequest request, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.FreightCostQuotationLegacyDto>> GetFreightCostQuotationByIdLegacyAsync(int companyId, int quotationId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.FreightCostQuotationLegacyDto>> SaveFreightCostQuotationLegacyAsync(Vortex.Application.Dtos.SaveFreightCostQuotationLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteFreightCostQuotationLegacyAsync(int companyId, int quotationId, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.FreightCostQuotationLegacyDto>> AddFreightCostQuotationSegmentLegacyAsync(Vortex.Application.Dtos.AddFreightCostQuotationSegmentLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.FreightCostQuotationLegacyDto>> DeleteFreightCostQuotationSegmentLegacyAsync(int companyId, int segmentId, string user, CancellationToken ct = default);

    Task<Result<List<Vortex.Application.Dtos.CrmSalesQuotationLegacyDto>>> ListCrmSalesQuotationsLegacyAsync(int companyId, string? clientFilter = null, string? rfcFilter = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CrmSalesQuotationLegacyDto>> GetCrmSalesQuotationByIdLegacyAsync(int companyId, int quotationId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CrmSalesQuotationLegacyDto>> SaveCrmSalesQuotationLegacyAsync(Vortex.Application.Dtos.SaveCrmSalesQuotationLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteCrmSalesQuotationLegacyAsync(int companyId, int quotationId, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CrmSalesQuotationLegacyDto>> AddCrmSalesQuotationLineLegacyAsync(Vortex.Application.Dtos.AddCrmSalesQuotationLineLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CrmSalesQuotationLegacyDto>> DeleteCrmSalesQuotationLineLegacyAsync(int companyId, int lineId, string user, CancellationToken ct = default);

    // Sub-lot D-01.157 Parity (L826: brwejecutivoscrm.aspx)
    Task<Result<List<Vortex.Application.Dtos.CrmExecutiveDirectoryLegacyDto>>> ListCrmExecutivesLegacyAsync(int companyId, string? nameFilter = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CrmExecutiveDirectoryLegacyDto>> SaveCrmExecutiveLegacyAsync(Vortex.Application.Dtos.SaveCrmExecutiveLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteCrmExecutiveLegacyAsync(int companyId, int executiveId, string user, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.CrmExecutiveAssignedCompanyLegacyDto>>> ListExecutiveAssignedCompaniesLegacyAsync(int companyId, int crmExecutiveId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CrmExecutiveAssignedCompanyLegacyDto>> AssignCompanyToCrmExecutiveLegacyAsync(Vortex.Application.Dtos.AssignCompanyToCrmExecutiveLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> UnlinkCompanyFromCrmExecutiveLegacyAsync(int companyId, int linkId, string user, CancellationToken ct = default);

    // Sub-lot D-01.158 Parity (L830: brwempresascrm.aspx)
    Task<Result<List<Vortex.Application.Dtos.CrmCompanyDirectoryLegacyDto>>> ListCrmCompaniesLegacyAsync(int companyId, string? commercialName = null, string? taxRfc = null, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CrmCompanyDirectoryLegacyDto>> SaveCrmCompanyLegacyAsync(Vortex.Application.Dtos.SaveCrmCompanyDirectoryLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.164 Parity (L869: brwinventariotermografos.aspx)
    Task<Result<Vortex.Application.Dtos.ReeferThermographInventorySummaryLegacyDto>> QueryReeferThermographInventoryLegacyAsync(int companyId, string? brand = null, string? operationalStatus = null, string? search = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ReeferThermographInventoryLegacyDto>> UpsertReeferThermographInventoryLegacyAsync(Vortex.Application.Dtos.UpsertReeferThermographInventoryLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.168 Parity (L890: brwMapaDistribuidores.aspx)
    Task<Result<List<Vortex.Application.Dtos.DealerNetworkGeoMapLegacyDto>>> QueryDealerNetworkGeoMapLegacyAsync(int companyId, string? search = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DealerNetworkGeoMapLegacyDto>> UpsertDealerNetworkGeoMapLegacyAsync(Vortex.Application.Dtos.UpsertDealerNetworkGeoMapLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.169 Parity (L896: brwmodificaclientefacturaimportada.aspx)
    Task<Result<List<Vortex.Application.Dtos.ImportedInvoiceClientReassignLegacyDto>>> QueryImportedInvoiceClientsLegacyAsync(int companyId, string? invoiceSerie = null, int? invoiceFolio = null, string? search = null, bool? onlyPending = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ImportedInvoiceClientReassignLegacyDto>> RegisterOrReassignImportedInvoiceClientLegacyAsync(Vortex.Application.Dtos.ReassignImportedInvoiceClientLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.170 Parity (L903: brwMonitoreoGarantia.aspx)
    Task<Result<List<Vortex.Application.Dtos.FleetWarrantyClaimMonitorLegacyDto>>> QueryFleetWarrantyMonitorLegacyAsync(int companyId, string? carrierRigCode = null, string? modelCode = null, string? engineSerial = null, string? vehicleVin = null, int? modelYear = null, string? warrantyFilter = null, string? search = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.FleetWarrantyClaimMonitorLegacyDto>> SaveFleetWarrantyClaimLegacyAsync(Vortex.Application.Dtos.SaveFleetWarrantyClaimLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.FleetWarrantyClaimMonitorLegacyDto>> AuthorizeFleetWarrantyClaimLegacyAsync(int companyId, int recordId, string? user = null, CancellationToken ct = default);
    Task<Result<bool>> DeleteFleetWarrantyClaimLegacyAsync(int companyId, int recordId, string? user = null, CancellationToken ct = default);

    // Sub-lot D-01.184: L988 brwpricingautorizacotizacion.aspx (L989-L991 reuse Mail/Notes/ParametersSystem legacy parity)
    Task<Result<Vortex.Application.Dtos.PricingQuoteRouteAuthorizationQueryResultLegacyDto>> QueryPricingQuoteRouteAuthorizationsLegacyAsync(int companyId, bool includePending = true, bool includeAuthorized = false, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? search = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PricingQuoteRouteAuthorizationLegacyDto>> SavePricingQuoteRouteAuthorizationLegacyAsync(Vortex.Application.Dtos.SavePricingQuoteRouteAuthorizationLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PricingQuoteRouteAuthorizationLegacyDto>> DecidePricingQuoteRouteAuthorizationLegacyAsync(Vortex.Application.Dtos.DecidePricingQuoteRouteLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SendPricingQuoteRouteEmailResultLegacyDto>> SendPricingQuoteRouteEmailLegacyAsync(Vortex.Application.Dtos.SendPricingQuoteRouteEmailLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.185: L993 brwPricingQuote.aspx (ParametrosSistemaValores) & L995 brwPricingTarifaXKM.aspx
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PricingSystemParameterValueLegacyDto>>> ListPricingSystemParameterValuesLegacyAsync(int companyId, int? parameterId = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PricingSystemParameterValueLegacyDto>>> GetPricingSystemParameterValueHistoryLegacyAsync(int companyId, int parameterId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PricingSystemParameterValueLegacyDto>> SavePricingSystemParameterValueLegacyAsync(Vortex.Application.Dtos.SavePricingSystemParameterValueLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeletePricingSystemParameterValueLegacyAsync(int companyId, int id, string? user = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PricingTariffPerKmCatalogsLegacyDto>> GetPricingTariffPerKmCatalogsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PricingTariffPerKmLegacyDto>>> ListPricingTariffsPerKmLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PricingTariffPerKmLegacyDto>> SavePricingTariffPerKmLegacyAsync(Vortex.Application.Dtos.SavePricingTariffPerKmLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeletePricingTariffPerKmLegacyAsync(int companyId, int id, string? user = null, CancellationToken ct = default);

    // Wave 7 (L1529 PickAutorizarConvenioVenta)
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PendingAgreementAuthRowWave07Dto>>> GetPendingAgreementsToAuthorizeWave07Async(int companyId, string? search = null, CancellationToken ct = default);
}
