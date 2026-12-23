using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.Governance.Dtos;

namespace Vortex.Application.Features.Governance.Services;

public partial interface ICorporateGovernanceService
{
    Task<Result<CorporateGovernanceKpisDto>> GetKpisAsync(CancellationToken cancellationToken = default);

    Task<Result<List<CorporateShareholderDto>>> GetShareholdersAsync(CancellationToken cancellationToken = default);
    Task<Result<CorporateShareholderDto>> CreateShareholderAsync(CreateCorporateShareholderRequest request, CancellationToken cancellationToken = default);

    Task<Result<List<CorporateCompanyGroupDto>>> GetCompanyGroupsAsync(CancellationToken cancellationToken = default);
    Task<Result<CorporateCompanyGroupDto>> CreateCompanyGroupAsync(CreateCorporateCompanyGroupRequest request, CancellationToken cancellationToken = default);

    Task<Result<List<CompanyParameterSettingDto>>> GetCompanyParametersAsync(CancellationToken cancellationToken = default);
    Task<Result<CompanyParameterSettingDto>> UpdateCompanyParameterAsync(SaveCompanyParameterSettingRequest request, CancellationToken cancellationToken = default);

    Task<Result<List<OperatingBaseParameterDto>>> GetBaseParametersAsync(int? baseId = null, CancellationToken cancellationToken = default);
    Task<Result<OperatingBaseParameterDto>> UpdateBaseParameterAsync(SaveOperatingBaseParameterRequest request, CancellationToken cancellationToken = default);

    Task<Result<List<OperatingBaseDto>>> GetOperatingBasesAsync(CancellationToken cancellationToken = default);
    Task<Result<OperatingBaseDto>> GetOperatingBaseByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<OperatingBaseDto>> CreateOperatingBaseAsync(CreateOperatingBaseRequest request, CancellationToken cancellationToken = default);
    Task<Result<OperatingBaseDto>> UpdateOperatingBaseAsync(int id, UpdateOperatingBaseRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteOperatingBaseAsync(int id, string user, CancellationToken cancellationToken = default);

    Task<Result<List<CorporateDepartmentDto>>> GetDepartmentsAsync(CancellationToken cancellationToken = default);
    Task<Result<CorporateDepartmentDto>> CreateDepartmentAsync(CreateCorporateDepartmentRequest request, CancellationToken cancellationToken = default);

    Task<Result<List<CorporateJobPositionDto>>> GetJobPositionsAsync(int? departmentId = null, CancellationToken cancellationToken = default);
    Task<Result<CorporateJobPositionDto>> CreateJobPositionAsync(CreateCorporateJobPositionRequest request, CancellationToken cancellationToken = default);

    Task<Result<List<PersonnelRequisitionDto>>> GetRequisitionsAsync(string? status = null, CancellationToken cancellationToken = default);
    Task<Result<PersonnelRequisitionDto>> CreateRequisitionAsync(CreatePersonnelRequisitionRequest request, CancellationToken cancellationToken = default);
    Task<Result<PersonnelRequisitionDto>> ApproveByHrAsync(int requisitionId, ApproveRequisitionByHrRequest request, CancellationToken cancellationToken = default);
    Task<Result<PersonnelRequisitionDto>> ApproveByDirectorAsync(int requisitionId, ApproveRequisitionByDirectorRequest request, CancellationToken cancellationToken = default);
    Task<Result<PersonnelRequisitionDto>> RejectRequisitionAsync(int requisitionId, RejectRequisitionRequest request, CancellationToken cancellationToken = default);

    Task<Result<List<PersonnelChecklistSectionDto>>> GetChecklistSectionsAsync(CancellationToken cancellationToken = default);
    Task<Result<PersonnelChecklistSectionDto>> CreateChecklistSectionAsync(CreatePersonnelChecklistSectionRequest request, CancellationToken cancellationToken = default);
    Task<Result<PersonnelChecklistItemDto>> CreateChecklistItemAsync(CreatePersonnelChecklistItemRequest request, CancellationToken cancellationToken = default);
    Task<Result<PersonnelRequisitionDocumentEvidenceDto>> AttachRequisitionEvidenceAsync(int requisitionId, AttachRequisitionEvidenceRequest request, CancellationToken cancellationToken = default);
    Task<Result<RequisitionDocumentationChecklistDto>> GetRequisitionDocumentationChecklistAsync(int requisitionId, CancellationToken cancellationToken = default);
    Task<Result<RequisitionDocumentationChecklistDto>> SaveRequisitionDocumentationChecklistAsync(SaveRequisitionDocumentationChecklistRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteRequisitionDocumentationChecklistAsync(int requisitionId, string user, CancellationToken cancellationToken = default);

    Task<Result<CorporateDepartmentLegacyDto>> GetDepartmentLegacyByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<CorporateDepartmentLegacyDto>> SaveDepartmentLegacyAsync(SaveCorporateDepartmentLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteDepartmentLegacyAsync(int id, int companyId, string user, CancellationToken ct = default);
    Task<PagedResult<CorporateDepartmentLegacyDto>> PickDepartmentsLegacyAsync(string? filter, int companyId, int page = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CorporateCompanyGroupLegacyDto>> GetCompanyGroupLegacyByIdAsync(int id, int? companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CorporateCompanyGroupLegacyDto>> SaveCompanyGroupLegacyAsync(Vortex.Application.Dtos.SaveCorporateCompanyGroupLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CorporateCompanyGroupLegacyDto>> ChangeCompanyGroupStatusLegacyAsync(int id, Vortex.Application.Dtos.ChangeCorporateCompanyGroupStatusRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteCompanyGroupLegacyAsync(int id, int? companyId, string? user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.AttachmentTypeGroupCatalogDto>>> GetAttachmentTypeGroupsLegacyAsync(int? companyId, string? filter, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AttachmentTypeGroupCatalogDto>> GetAttachmentTypeGroupLegacyByIdAsync(int id, int? companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AttachmentTypeGroupCatalogDto>> SaveAttachmentTypeGroupLegacyAsync(Vortex.Application.Dtos.SaveAttachmentTypeGroupRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteAttachmentTypeGroupLegacyAsync(int id, int? companyId, string? user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.RequisitionChecklistItemCatalogsDto>> GetChecklistItemCatalogsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.RequisitionChecklistItemLegacyDto>>> ListChecklistItemsLegacyAsync(int companyId, int? sectionId, int? applicabilityTypeId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.RequisitionChecklistItemLegacyDto>> GetChecklistItemLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SaveRequisitionChecklistItemLegacyResultDto>> SaveChecklistItemLegacyAsync(int companyId, Vortex.Application.Dtos.SaveRequisitionChecklistItemLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteChecklistItemLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.SystemStartupMessageDto>> GetSystemStartupMessageLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.SystemStartupMessageDto>>> ListSystemStartupMessagesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SystemStartupMessageDto>> SaveSystemStartupMessageLegacyAsync(int companyId, Vortex.Application.Dtos.SaveSystemStartupMessageRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteSystemStartupMessageLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.SystemNavigationMenuDto>> GetSystemNavigationMenuLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.SystemNavigationMenuDto>>> ListSystemNavigationMenusLegacyAsync(int companyId, int? parentModuleId = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SystemNavigationMenuDto>> SaveSystemNavigationMenuLegacyAsync(int companyId, Vortex.Application.Dtos.SaveSystemNavigationMenuRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteSystemNavigationMenuLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.OperatingBaseParameterLegacyDto>>> ListBaseParametersLegacyAsync(int companyId, int? baseId = null, string? search = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.OperatingBaseParameterLegacyDto>> GetBaseParameterLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.OperatingBaseParameterLegacyDto>> SaveBaseParameterLegacyAsync(Vortex.Application.Dtos.SaveOperatingBaseParameterLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteBaseParameterLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.SystemPackageLegacyDto>>> ListSystemPackagesLegacyAsync(int companyId, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SystemPackageLegacyDto>> SaveSystemPackageLegacyAsync(Vortex.Application.Dtos.SaveSystemPackageLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteSystemPackageLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.JobPositionLegacyDto>>> ListJobPositionsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.JobPositionLegacyDto>> GetJobPositionLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.JobPositionLegacyDto>> SaveJobPositionLegacyAsync(Vortex.Application.Dtos.SaveJobPositionLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteJobPositionLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.PersonnelRequisitionLegacyCatalogsDto>> GetPersonnelRequisitionCatalogsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PersonnelRequisitionLegacyDto>> GetPersonnelRequisitionLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PersonnelRequisitionLegacyDto>> SavePersonnelRequisitionLegacyAsync(int companyId, Vortex.Application.Dtos.SavePersonnelRequisitionLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeletePersonnelRequisitionLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.RequisitionChecklistSectionLegacyDto>>> ListChecklistSectionsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.RequisitionChecklistSectionLegacyDto>> GetChecklistSectionByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<(string Message, Vortex.Application.Dtos.RequisitionChecklistSectionLegacyDto Data)>> SaveChecklistSectionLegacyAsync(int companyId, Vortex.Application.Dtos.SaveRequisitionChecklistSectionLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteChecklistSectionLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.CompanyGroupTypeLegacyDto>>> ListCompanyGroupTypesLegacyAsync(int companyId, string? filtro = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CompanyGroupTypeLegacyDto>> GetCompanyGroupTypeLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CompanyGroupTypeLegacyDto>> SaveCompanyGroupTypeLegacyAsync(int companyId, Vortex.Application.Dtos.SaveCompanyGroupTypeLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteCompanyGroupTypeLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    // D-01.108: abcTipoOperacionBeneficiairo & abcTiposAdjuntos
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.TaxRegimeServiceOptionDto>>> ListTaxRegimeServicesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.TaxContributorOperationTypeLegacyDto>>> ListTaxContributorOperationTypesLegacyAsync(int companyId, string? nombre = null, string? clave = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TaxContributorOperationTypeLegacyDto>> GetTaxContributorOperationTypeLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TaxContributorOperationTypeLegacyDto>> SaveTaxContributorOperationTypeLegacyAsync(int companyId, Vortex.Application.Dtos.SaveTaxContributorOperationTypeLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteTaxContributorOperationTypeLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.DocumentAttachmentTypeCatalogLegacyDto>>> ListDocumentAttachmentTypesLegacyAsync(int companyId, string? filtro = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DocumentAttachmentTypeCatalogLegacyDto>> GetDocumentAttachmentTypeLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DocumentAttachmentTypeCatalogLegacyDto>> SaveDocumentAttachmentTypeLegacyAsync(int companyId, Vortex.Application.Dtos.SaveDocumentAttachmentTypeLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteDocumentAttachmentTypeLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.DocumentAttachmentRuleItemLegacyDto>>> ListDocumentAttachmentRulesLegacyAsync(int companyId, int attachmentTypeId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DocumentAttachmentRuleItemLegacyDto>> SaveDocumentAttachmentRuleStatusLegacyAsync(int companyId, Vortex.Application.Dtos.SaveDocumentAttachmentRuleStatusLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DocumentAttachmentRuleItemLegacyDto>> UpdateDocumentAttachmentRuleParameterLegacyAsync(int companyId, Vortex.Application.Dtos.UpdateDocumentAttachmentRuleParameterLegacyRequest request, string user, CancellationToken ct = default);

    // D-01.124: brwAsignacionAccesoriosHerramientas & brwAsigancionAccesoriosHerramientasReporte
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.ToolAccessoryCatalogItemDto>>> ListToolAccessoryTypesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ToolAccessoryCatalogItemDto>> SaveToolAccessoryTypeLegacyAsync(int companyId, Vortex.Application.Dtos.SaveToolAccessoryTypeRequest request, string actor, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.ToolAccessoryCatalogItemDto>>> ListToolAccessorySubTypesLegacyAsync(int companyId, int? typeId = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ToolAccessoryCatalogItemDto>> SaveToolAccessorySubTypeLegacyAsync(int companyId, Vortex.Application.Dtos.SaveToolAccessoryTypeRequest request, string actor, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.ToolAccessoryHeaderDto>>> ListToolAccessoryHeadersLegacyAsync(int companyId, int? typeId = null, int? subTypeId = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ToolAccessoryHeaderDto>> SaveToolAccessoryHeaderLegacyAsync(int companyId, Vortex.Application.Dtos.SaveToolAccessoryHeaderRequest request, string actor, CancellationToken ct = default);
    Task<Result<string>> DeleteToolAccessoryHeaderLegacyAsync(int companyId, int headerId, string actor, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.ToolAccessoryDetailDto>>> ListToolAccessoryDetailsLegacyAsync(int companyId, int headerId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ToolAccessoryDetailDto>> AddToolAccessoryDetailLegacyAsync(int companyId, Vortex.Application.Dtos.AddToolAccessoryDetailRequest request, string actor, CancellationToken ct = default);
    Task<Result<string>> DeleteToolAccessoryDetailLegacyAsync(int companyId, int detailId, string? deletionComment, string actor, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.ToolAccessoryProductItemDto>>> ListToolAccessoryDetailProductsLegacyAsync(int companyId, int detailId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ToolAccessoryProductItemDto>> SetToolAccessoryProductQuantityLegacyAsync(int companyId, Vortex.Application.Dtos.SetToolAccessoryProductQuantityRequest request, string actor, CancellationToken ct = default);
    Task<Result<string>> ApplyToolAccessoryDetailLegacyAsync(int companyId, int detailId, string actor, CancellationToken ct = default);
    Task<Result<string>> ReturnToolAccessoryProductsLegacyAsync(int companyId, Vortex.Application.Dtos.ReturnToolAccessoryProductRequest request, string actor, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.ToolAccessoryReportRowDto>>> QueryToolAccessoryReportLegacyAsync(int companyId, int? typeId = null, int? subTypeId = null, int? workerId = null, string? search = null, CancellationToken ct = default);
    Task<Result<string>> GroupToolAccessoriesLegacyAsync(int companyId, Vortex.Application.Dtos.GroupToolAccessoriesRequest request, string actor, CancellationToken ct = default);
    Task<Result<string>> ChangeToolAccessoryResponsibleLegacyAsync(int companyId, Vortex.Application.Dtos.ChangeToolAccessoryResponsibleRequest request, string actor, CancellationToken ct = default);

    // Sub-lot D-01.127: brwAutorizacionFacturaProveedor.aspx
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.VendorTaxInvoiceApprovalDto>>> ListVendorTaxInvoiceApprovalsLegacyAsync(int companyId, DateTime? startDate = null, DateTime? endDate = null, string? vendor = null, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.VendorTaxInvoiceApprovalDto>> GetVendorTaxInvoiceApprovalByIdLegacyAsync(int companyId, long id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.VendorTaxInvoiceApprovalDto>> CreateVendorTaxInvoiceApprovalLegacyAsync(int companyId, Vortex.Application.Dtos.CreateVendorTaxInvoiceApprovalRequest request, string username, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.VendorTaxInvoiceApprovalDto>> ProcessVendorTaxInvoiceApprovalLegacyAsync(int companyId, long id, Vortex.Application.Dtos.ProcessVendorTaxInvoiceApprovalRequest request, string username, CancellationToken ct = default);
    Task<Result<string>> ReleaseInstructionLetterLegacyAsync(int companyId, Vortex.Application.Dtos.ReleaseInstructionLetterRequest request, string username, CancellationToken ct = default);

    // Sub-lot D-01.127: brwautorizaciongenerica.aspx
    Task<Result<Vortex.Application.Dtos.GenericTokenAuthorizationDto>> CreateGenericTokenAuthorizationLegacyAsync(int companyId, Vortex.Application.Dtos.CreateGenericTokenAuthorizationRequest request, string username, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.GenericTokenAuthorizationResultDto>> RedeemGenericTokenAuthorizationLegacyAsync(int companyId, Vortex.Application.Dtos.RedeemGenericTokenAuthorizationRequest request, string username, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.GenericTokenAuthorizationDto>>> ListGenericTokenAuthorizationsLegacyAsync(int companyId, string? targetModule = null, bool? isUsed = null, CancellationToken ct = default);

    // Sub-lot D-01.128: brwAutorizaOrdendeCompra.aspx
    Task<Result<PagedResult<Vortex.Application.Dtos.ProcurementPurchaseOrderAuthorizationDto>>> SearchProcurementPurchaseOrdersLegacyAsync(Vortex.Application.Dtos.ProcurementPurchaseOrderAuthorizationSearchRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ProcurementPurchaseOrderActionResult>> AuthorizeProcurementPurchaseOrderLegacyAsync(Vortex.Application.Dtos.AuthorizeProcurementPurchaseOrderRequest request, string username, CancellationToken ct = default);

    // Sub-lot D-01.131: brwAyuda.aspx
    Task<Result<List<Vortex.Application.Dtos.SystemModuleHelpSectionDto>>> GetSystemModuleHelpDocumentationAsync(Vortex.Application.Dtos.SystemModuleHelpRequestDto request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SystemModuleAssistantIdDto>> GetSystemModuleAssistantIdAsync(string pageReference, CancellationToken ct = default);

    // Sub-lot D-01.135: brwCalendarioDiasFestivos.aspx
    Task<Result<List<Vortex.Application.Dtos.StatutoryHolidayCalendarDto>>> GetStatutoryHolidayCalendarAsync(Vortex.Application.Dtos.HolidayCalendarFilterRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.StatutoryHolidayCalendarDto>> SaveStatutoryHolidayCalendarDayAsync(Vortex.Application.Dtos.SaveHolidayCalendarDayRequest request, CancellationToken ct = default);

    // Sub-lot D-01.136: brwcargadearchivosmetadata.aspx
    Task<Result<List<Vortex.Application.Dtos.FileMetadataVaultItemLegacyDto>>> GetFileMetadataVaultListAsync(int companyId, string? category = null, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.FileMetadataVaultItemLegacyDto>> UploadFileMetadataVaultAsync(Vortex.Application.Dtos.UploadFileMetadataVaultLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteFileMetadataVaultAsync(Vortex.Application.Dtos.DeleteFileMetadataVaultLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.137: brwcasetas.aspx & brwcasetasiavecobradas.aspx
    Task<Result<List<Vortex.Application.Dtos.HighwayTollBoothItemLegacyDto>>> GetHighwayTollBoothsAsync(int companyId, string? tollBoothCode = null, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.HighwayTollBoothItemLegacyDto>> SaveHighwayTollBoothAsync(Vortex.Application.Dtos.SaveHighwayTollBoothLegacyRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.TollElectronicTagCrossingItemLegacyDto>>> GetTollElectronicTagCrossingsAsync(int companyId, string? tagIdentifier = null, string? unitCode = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TollElectronicTagCrossingItemLegacyDto>> RegisterTollElectronicTagCrossingAsync(Vortex.Application.Dtos.RegisterTollElectronicTagCrossingLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.139: brwcertificadospreenfriado.aspx (L717) & brwcitasmuelledock.aspx (L721)
    Task<Result<List<Vortex.Application.Dtos.YardPreCoolingCertificateItemLegacyDto>>> GetYardPreCoolingCertificatesAsync(int companyId, string? filter = null, bool? isInspectionApproved = null, string? inspectionYardLocation = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.YardPreCoolingCertificateItemLegacyDto>> SaveYardPreCoolingCertificateAsync(Vortex.Application.Dtos.SaveYardPreCoolingCertificateLegacyRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.YardDockAppointmentItemLegacyDto>>> GetYardDockAppointmentsAsync(int companyId, string? filter = null, string? status = null, string? appointmentType = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.YardDockAppointmentItemLegacyDto>> SaveYardDockAppointmentAsync(Vortex.Application.Dtos.SaveYardDockAppointmentLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.YardDockAppointmentItemLegacyDto>> UpdateYardDockAppointmentStatusAsync(Vortex.Application.Dtos.UpdateYardDockAppointmentStatusLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.142: brwConciliaciondeCasetasIave.aspx (L736)
    Task<Result<List<Vortex.Application.Dtos.IaveTollReconciliationItemLegacyDto>>> BrowsePendingIaveCrossingsLegacyAsync(Vortex.Application.Dtos.IaveTollReconciliationFilterRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.IaveTollReconciliationItemLegacyDto>>> BrowseReconciledIaveCrossingsLegacyAsync(Vortex.Application.Dtos.IaveTollReconciliationFilterRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.IaveTollReconciliationItemLegacyDto>> ReconcileIaveCrossingManualLegacyAsync(Vortex.Application.Dtos.ReconcileIaveCrossingMatchRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.IaveTollReconciliationItemLegacyDto>> ChargeIaveCrossingToOperatorLegacyAsync(Vortex.Application.Dtos.ChargeIaveCrossingToOperatorRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.IaveTollReconciliationItemLegacyDto>> UpdateIaveCrossingBoothOrAmountLegacyAsync(Vortex.Application.Dtos.UpdateIaveCrossingBoothOrAmountRequest request, CancellationToken ct = default);
    Task<Result<bool>> CancelIaveCrossingReconciliationLegacyAsync(Vortex.Application.Dtos.CancelIaveCrossingReconciliationRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.IaveAutoReconcileBatchSummaryDto>> AutoReconcileIaveCrossingsLegacyAsync(Vortex.Application.Dtos.AutoReconcileIaveCrossingsRequest request, CancellationToken ct = default);

    // Sub-lot D-01.143: brwConciliarCasetasIAVE.aspx (L745)
    Task<Result<Vortex.Application.Dtos.IaveInvoiceMarginLegacyDto>> GetIaveInvoiceMarginSummaryLegacyAsync(int companyId, int vendorInvoiceId, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.IaveInvoiceExcelLinkLegacyDto>>> ListIaveInvoiceLinksLegacyAsync(int companyId, int vendorInvoiceId, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.IaveInvoiceExcelLinkLegacyDto>>> ReconcileIaveWithInvoiceBatchLegacyAsync(Vortex.Application.Dtos.ReconcileIaveWithInvoiceBatchLegacyRequest request, CancellationToken ct = default);
    Task<Result<int>> UnlinkIaveFromInvoiceLegacyAsync(Vortex.Application.Dtos.UnlinkIaveFromInvoiceLegacyRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.IaveInvoiceExcelLinkLegacyDto>>> ImportIaveExcelToInvoiceLegacyAsync(Vortex.Application.Dtos.ImportIaveExcelToInvoiceLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.IaveInvoiceMarginLegacyDto>> SendIaveInvoiceToCxPLegacyAsync(Vortex.Application.Dtos.SendIaveInvoiceToCxPLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.144: brwconfigidgrupowhatsappporreglasusuario.aspx (L750)
    Task<Result<List<Vortex.Application.Dtos.UserValidationRuleWhatsAppGroupLegacyDto>>> ListUserWhatsAppRuleConfigsLegacyAsync(int companyId, int? targetUserId = null, string? filter = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.UserValidationRuleWhatsAppGroupLegacyDto>> SaveUserWhatsAppRuleGroupLegacyAsync(Vortex.Application.Dtos.SaveUserWhatsAppRuleGroupLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.145: brwConfiguracionColumnasDinamicas.aspx (L752) & brwConfiguracionEmpresa.aspx (L754)
    Task<Result<List<Vortex.Application.Dtos.ModuleDynamicGridColumnConfigLegacyDto>>> ListModuleDynamicGridColumnsLegacyAsync(int companyId, string? moduleName = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ModuleDynamicGridColumnConfigLegacyDto>> UpsertModuleDynamicGridColumnLegacyAsync(Vortex.Application.Dtos.UpsertModuleDynamicGridColumnLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ModuleDynamicGridColumnConfigLegacyDto>> ToggleModuleDynamicGridColumnVisibilityLegacyAsync(Vortex.Application.Dtos.ToggleModuleDynamicGridColumnVisibilityLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ModuleDynamicGridColumnConfigLegacyDto>> UpdateModuleDynamicGridColumnLabelLegacyAsync(Vortex.Application.Dtos.UpdateModuleDynamicGridColumnLabelLegacyRequest request, CancellationToken ct = default);

    Task<Result<bool>> UpdateCompanyCoreIdentityLegacyAsync(Vortex.Application.Dtos.UpdateCompanyCoreIdentityLegacyRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.CompanyPaymentCutoffDayLegacyDto>>> ListCompanyPaymentCutoffDaysLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CompanyPaymentCutoffDayLegacyDto>> AddCompanyPaymentCutoffDayLegacyAsync(Vortex.Application.Dtos.AddCompanyPaymentCutoffDayLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteCompanyPaymentCutoffDayLegacyAsync(int companyId, int cutoffDayId, string user, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.CompanyUnitMileageTypeLegacyDto>>> ListCompanyUnitMileageTypesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CompanyUnitMileageTypeLegacyDto>> AddCompanyUnitMileageTypeLegacyAsync(Vortex.Application.Dtos.AddCompanyUnitMileageTypeLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteCompanyUnitMileageTypeLegacyAsync(int companyId, int mileageTypeId, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CompanyFrontendColorLegacyDto>> UpdateCompanyFrontendColorLegacyAsync(Vortex.Application.Dtos.UpdateCompanyFrontendColorLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> UpdateCompanyStampingAndCcpLegacyAsync(Vortex.Application.Dtos.UpdateCompanyStampingAndCcpLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.146: L758 Plantillas Correos, L759 Plantillas Correos Manual, L760 Plantillas PDF, L762 Reglas de Negocio
    Task<Result<List<Vortex.Application.Dtos.CompanyEmailTemplateConfigLegacyDto>>> ListCompanyEmailTemplatesLegacyAsync(int companyId, string? templateType = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CompanyEmailTemplateConfigLegacyDto>> GetCompanyEmailTemplateByTypeLegacyAsync(int companyId, string templateType, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CompanyEmailTemplateConfigLegacyDto>> SaveCompanyEmailTemplateLegacyAsync(Vortex.Application.Dtos.SaveCompanyEmailTemplateLegacyRequest request, CancellationToken ct = default);

    Task<Result<List<Vortex.Application.Dtos.ManualBeneficiaryEmailTemplateLegacyDto>>> ListManualBeneficiaryEmailTemplatesLegacyAsync(int companyId, int? beneficiaryId = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ManualBeneficiaryEmailTemplateLegacyDto>> GetManualBeneficiaryEmailTemplateByIdLegacyAsync(int companyId, int configId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ManualBeneficiaryEmailTemplateLegacyDto>> SaveManualBeneficiaryEmailTemplateLegacyAsync(Vortex.Application.Dtos.SaveManualBeneficiaryEmailTemplateLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteManualBeneficiaryEmailTemplateLegacyAsync(int companyId, int configId, string user, CancellationToken ct = default);

    Task<Result<List<Vortex.Application.Dtos.CompanyPdfTemplateSelectionLegacyDto>>> ListCompanyPdfTemplateSelectionsLegacyAsync(int companyId, string? filter = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CompanyPdfTemplateSelectionLegacyDto>> SaveCompanyPdfTemplateSelectionLegacyAsync(Vortex.Application.Dtos.SaveCompanyPdfTemplateSelectionLegacyRequest request, CancellationToken ct = default);

    Task<Result<List<Vortex.Application.Dtos.CompanyBusinessRuleLegacyDto>>> ListCompanyBusinessRulesLegacyAsync(int companyId, string? domainCategory = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CompanyBusinessRuleLegacyDto>> UpsertCompanyBusinessRuleLegacyAsync(Vortex.Application.Dtos.UpsertCompanyBusinessRuleLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CompanyBusinessRuleLegacyDto>> ToggleCompanyBusinessRuleLegacyAsync(Vortex.Application.Dtos.ToggleCompanyBusinessRuleLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.147: L765 ConfiguraNombreArchivoDescarga & L768 ConfirmaMovRevoltura
    Task<Result<Vortex.Application.Dtos.CompanyDownloadFileNamePolicyLegacyDto>> GetCompanyDownloadFileNamePolicyLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CompanyDownloadFileNamePolicyLegacyDto>> SaveCompanyDownloadFileNamePolicyLegacyAsync(Vortex.Application.Dtos.SaveCompanyDownloadFileNamePolicyLegacyRequest request, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.MixturePreparationLegacyDto>> GetMixturePreparationByIdLegacyAsync(int companyId, int mixtureId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.MixturePreparationLegacyDto>> UpsertMixturePreparationLegacyAsync(Vortex.Application.Dtos.UpsertMixturePreparationLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.MixturePreparationLegacyDto>> FinalizeMixturePreparationLegacyAsync(Vortex.Application.Dtos.FinalizeMixturePreparationLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.148: L770 ConfirmarRecepcion & L773 ConfirmarTraspasoAlmacen
    Task<Result<List<Vortex.Application.Dtos.WarehouseItemReceiptLegacyDto>>> ListWarehouseItemReceiptsLegacyAsync(int companyId, string? itemCode = null, string? productName = null, string? warehouseName = null, string? status = null, string? destination = null, string? requesterName = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WarehouseItemReceiptLegacyDto>> UpsertWarehouseItemReceiptLegacyAsync(Vortex.Application.Dtos.UpsertWarehouseItemReceiptLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WarehouseItemReceiptLegacyDto>> AuthorizeWarehouseItemReceiptLegacyAsync(Vortex.Application.Dtos.AuthorizeWarehouseItemReceiptLegacyRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.WarehouseItemReceiptLegacyDto>>> ConfirmWarehouseItemReceiptsBatchLegacyAsync(Vortex.Application.Dtos.ConfirmWarehouseItemReceiptsBatchLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> CancelWarehouseItemReceiptLegacyAsync(int companyId, int receiptId, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.InterWarehouseTransferQueryResultLegacyDto>> QueryInterWarehouseTransfersLegacyAsync(int companyId, int? destinationWarehouseId = null, string? status = null, DateTime? startDateUtc = null, DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.InterWarehouseTransferLegacyDto>> UpsertInterWarehouseTransferLegacyAsync(Vortex.Application.Dtos.UpsertInterWarehouseTransferLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.InterWarehouseTransferLegacyDto>> ConfirmInterWarehouseTransferLegacyAsync(Vortex.Application.Dtos.ConfirmInterWarehouseTransferLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> CancelInterWarehouseTransferLegacyAsync(int companyId, int transferId, string user, CancellationToken ct = default);

    // Sub-lot D-01.150: brwContabilizarCXPMasivamente.aspx (L782)
    Task<Result<List<Vortex.Application.Dtos.BatchCxpAccountingResultRowLegacyDto>>> ListBatchCxpAccountingQueueLegacyAsync(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.BatchCxpAccountingResultRowLegacyDto>> UpsertBatchCxpQueueItemLegacyAsync(Vortex.Application.Dtos.UpsertBatchCxpQueueItemLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.BatchCxpAccountingSummaryLegacyDto>> ProcessBatchCxpAccountingLegacyAsync(Vortex.Application.Dtos.ProcessBatchCxpAccountingLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.151: brwCriticosdeAlmacen.aspx (L792) & brwcuentasportalproveedores.aspx (L793)
    Task<Result<List<Vortex.Application.Dtos.WarehouseCriticalStockItemLegacyDto>>> QueryWarehouseCriticalStockLegacyAsync(int companyId, string warehouseCode, string? productCode = null, string? productName = null, string? productFamily = null, decimal? maxStockFilter = null, string? statusFilter = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WarehouseCriticalStockItemLegacyDto>> UpsertWarehouseCriticalStockItemLegacyAsync(Vortex.Application.Dtos.UpsertWarehouseCriticalStockItemLegacyRequest request, CancellationToken ct = default);

    Task<Result<List<Vortex.Application.Dtos.VendorPortalAccountLegacyDto>>> ListVendorPortalAccountsLegacyAsync(int companyId, string? supplierFilter = null, string? usernameFilter = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.VendorPortalAccountLegacyDto>> UpsertVendorPortalAccountLegacyAsync(Vortex.Application.Dtos.UpsertVendorPortalAccountLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteVendorPortalAccountLegacyAsync(int companyId, int accountId, string user, CancellationToken ct = default);

    // Sub-lot D-01.152: brwDescargaArchivosApiFiles.aspx (L798)
    Task<Result<List<Vortex.Application.Dtos.ApiFileDownloadQueueLegacyDto>>> ListApiFileDownloadQueueLegacyAsync(int companyId, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ApiFileDownloadQueueLegacyDto>> QueueApiFileDownloadLegacyAsync(Vortex.Application.Dtos.QueueApiFileDownloadLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.153: brwDetalleAsignacion.aspx (L800)
    Task<Result<List<Vortex.Application.Dtos.TripAssignmentDetailLegacyDto>>> ListTripAssignmentDetailsLegacyAsync(int companyId, string? tripNumber = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TripAssignmentDetailLegacyDto>> GetTripAssignmentDetailByIdLegacyAsync(int companyId, int headerId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TripAssignmentDetailLegacyDto>> UpsertTripAssignmentDetailLegacyAsync(Vortex.Application.Dtos.UpsertTripAssignmentDetailLegacyRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.ContainerSizeCatalogLegacyDto>>> ListContainerSizesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ContainerSizeCatalogLegacyDto>> UpsertContainerSizeLegacyAsync(Vortex.Application.Dtos.UpsertContainerSizeCatalogLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.154: brwDevolucionesAlmacen.aspx (L808) & brwdevolucionesuniformesbaja.aspx (L809)
    Task<Result<List<Vortex.Application.Dtos.WarehouseEntryPendingReturnLegacyDto>>> ListEligibleWarehouseEntriesForReturnLegacyAsync(int companyId, string? supplierRfc = null, string? supplierName = null, int? entryFolio = null, string? productCode = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WarehouseEntryPendingReturnLegacyDto>> UpsertWarehouseEntryPendingReturnLegacyAsync(Vortex.Application.Dtos.UpsertWarehouseEntryPendingReturnLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WarehouseSupplierReturnSummaryLegacyDto>> QueryWarehouseSupplierReturnsLegacyAsync(int companyId, int creditNoteId, decimal initialCreditNoteBalance, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WarehouseSupplierReturnSummaryLegacyDto>> SubmitWarehouseSupplierReturnLegacyAsync(Vortex.Application.Dtos.SubmitWarehouseSupplierReturnLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteWarehouseSupplierReturnLegacyAsync(int companyId, int returnId, string user, CancellationToken ct = default);

    Task<Result<List<Vortex.Application.Dtos.EmployeeUniformTerminationReturnLegacyDto>>> ListEmployeeUniformTerminationReturnsLegacyAsync(int companyId, string? employeeNumber = null, string? employeeName = null, string? returnStatus = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.EmployeeUniformTerminationReturnLegacyDto>> UpsertEmployeeUniformTerminationReturnLegacyAsync(Vortex.Application.Dtos.UpsertEmployeeUniformTerminationReturnLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.156: L822 BrwECMHistorial.aspx & L823 BrwECMHistorial_V2.aspx
    Task<Result<Vortex.Application.Dtos.EcmHistoryReportLegacyDto>> QueryEcmPositionHistoryLegacyAsync(int companyId, string unitCode, DateTime startDateUtc, DateTime endDateUtc, string historyVersion = "V2", bool? ignitionOn = null, decimal? minSpeedKmh = null, bool onlyStopped = false, int? maxRows = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.EcmPositionHistoryRowLegacyDto>> RecordEcmHistoryPositionLegacyAsync(Vortex.Application.Dtos.RecordEcmHistoryPositionLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.157: L824 brwEDISRecibidos, L828 brwEliminaPedidosMasivamente, L829 brwempresas
    Task<Result<Vortex.Application.Dtos.ExternalEdiOrdersQueryResultLegacyDto>> QueryReceivedEdiOrdersLegacyAsync(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, string? status = null, string? clientName = null, string? ediReference = null, string? originCity = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ExternalEdiOrderLegacyDto>> UpsertReceivedEdiOrderLegacyAsync(Vortex.Application.Dtos.UpsertExternalEdiOrderLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ExternalEdiOrderLegacyDto>> AuthorizeReceivedEdiOrderLegacyAsync(Vortex.Application.Dtos.AuthorizeExternalEdiOrderLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ExternalEdiOrderLegacyDto>> RejectReceivedEdiOrderLegacyAsync(Vortex.Application.Dtos.RejectExternalEdiOrderLegacyRequest request, CancellationToken ct = default);

    Task<Result<List<Vortex.Application.Dtos.PendingFreightOrderMassDeleteLegacyDto>>> ListPendingOrdersForMassDeleteLegacyAsync(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, int? orderId = null, string? clientName = null, string? agreementName = null, int? agreementId = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PendingFreightOrderMassDeleteLegacyDto>> UpsertPendingOrderForMassDeleteLegacyAsync(Vortex.Application.Dtos.UpsertPendingOrderForMassDeleteLegacyRequest request, CancellationToken ct = default);
    Task<Result<int>> MassDeletePendingOrdersLegacyAsync(Vortex.Application.Dtos.MassDeletePendingOrdersLegacyRequest request, CancellationToken ct = default);

    Task<Result<List<Vortex.Application.Dtos.CompanyFiscalProfileLegacyDto>>> ListCompanyFiscalProfilesLegacyAsync(int companyId, string? taxRfc = null, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CompanyFiscalProfileLegacyDto>> UpsertCompanyFiscalProfileLegacyAsync(Vortex.Application.Dtos.UpsertCompanyFiscalProfileLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.158: L831 brwEntradaAlmacen.aspx
    Task<Result<Vortex.Application.Dtos.WarehousePurchaseEntryQuerySummaryLegacyDto>> QueryWarehousePurchaseEntriesLegacyAsync(int companyId, string? purchaseOrderFolio = null, string? supplierName = null, string? productCode = null, string? destinationUnit = null, string? partDescription = null, int? warehouseId = null, bool onlyPending = false, string? invoiceFolio = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WarehousePurchaseEntryMonitorLegacyDto>> UpsertWarehousePurchaseEntryLegacyAsync(Vortex.Application.Dtos.UpsertWarehousePurchaseEntryLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WarehousePurchaseEntryMonitorLegacyDto>> ReturnWarehouseEntryToPendingLegacyAsync(int companyId, int entryId, string user, CancellationToken ct = default);

    // Sub-lot D-01.159: L836 brwexpedientedocumentalproveedores.aspx
    Task<Result<List<Vortex.Application.Dtos.VendorComplianceDocumentLegacyDto>>> ListVendorComplianceDocumentsLegacyAsync(int companyId, string? filtro = null, string? documentType = null, string? verificationStatus = null, bool onlyExpiringOrExpired = false, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.VendorComplianceDocumentLegacyDto>> UpsertVendorComplianceDocumentLegacyAsync(Vortex.Application.Dtos.UpsertVendorComplianceDocumentLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.VendorComplianceDocumentLegacyDto>> VerifyVendorComplianceDocumentLegacyAsync(Vortex.Application.Dtos.VerifyVendorComplianceDocumentLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.160: L843 brwGeneralHistoricoEntradasAlmacen.aspx & L845 brwGraficasDinamicas.aspx
    Task<Result<List<Vortex.Application.Dtos.WarehouseRecoveryEntryHistoryLegacyDto>>> ListWarehouseRecoveryEntriesLegacyAsync(int companyId, int? warehouseId = null, string? articleQuery = null, DateTime? startDateUtc = null, DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WarehouseRecoveryEntryHistoryLegacyDto>> UpsertWarehouseRecoveryEntryLegacyAsync(Vortex.Application.Dtos.UpsertWarehouseRecoveryEntryLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WarehouseRecoveryEntryHistoryLegacyDto>> AuthorizeWarehouseRecoveryEntryLegacyAsync(Vortex.Application.Dtos.AuthorizeWarehouseRecoveryEntryLegacyRequest request, CancellationToken ct = default);

    Task<Result<List<Vortex.Application.Dtos.DynamicReportChartConfigLegacyDto>>> ListDynamicReportChartConfigsLegacyAsync(int companyId, int? reportGeneratorId = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DynamicReportChartConfigLegacyDto>> SaveDynamicReportChartConfigLegacyAsync(Vortex.Application.Dtos.SaveDynamicReportChartConfigLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteDynamicReportChartConfigLegacyAsync(int companyId, int chartConfigId, int ownerUserId, CancellationToken ct = default);

    // Sub-lot D-01.161: L848 brwGraficasPorGrupo.aspx & L853 BrwHistorialPosiciones.aspx
    Task<Result<List<Vortex.Application.Dtos.KpiChartGroupSummaryLegacyDto>>> ListKpiChartGroupsForUserLegacyAsync(int companyId, int userId, int? groupId = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.KpiChartGroupPermissionLegacyDto>> SaveKpiChartGroupPermissionLegacyAsync(Vortex.Application.Dtos.SaveKpiChartGroupPermissionLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.GpsUnitPositionRouteSummaryLegacyDto>> QueryGpsUnitPositionHistoryLegacyAsync(int companyId, int unitId, int? bitacoraId = null, int? timeWindowHours = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.GpsUnitPositionPointLegacyDto>> RecordGpsUnitPositionLegacyAsync(Vortex.Application.Dtos.RecordGpsUnitPositionLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.162: L854 brwHistorialTrazabilidadUnidades.aspx, L856 brwHistoricoComprobantesViaticos.aspx, L857 brwHistoricoEntradasAlmacen.aspx
    Task<Result<List<Vortex.Application.Dtos.UnitTraceabilityMovementLegacyDto>>> QueryUnitTraceabilityMovementsLegacyAsync(int companyId, string? unitNumber = null, string? movementType = null, string? unitCategory = null, DateTime? startDateUtc = null, DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.UnitTraceabilityMovementLegacyDto>> UpsertUnitTraceabilityMovementLegacyAsync(Vortex.Application.Dtos.UpsertUnitTraceabilityMovementLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.UnitTraceabilityFollowUpRouteLegacyDto>> ResolveUnitTraceabilityFollowUpRouteLegacyAsync(int companyId, int recordId, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.TravelExpenseReceiptHistorySummaryLegacyDto>> QueryTravelExpenseReceiptsHistoryLegacyAsync(int companyId, int? voucherFolio = null, string? workerName = null, string? concept = null, string? destination = null, DateTime? startDateUtc = null, DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TravelExpenseReceiptHistoryLegacyDto>> UpsertTravelExpenseReceiptHistoryLegacyAsync(Vortex.Application.Dtos.UpsertTravelExpenseReceiptHistoryLegacyRequest request, CancellationToken ct = default);

    Task<Result<List<Vortex.Application.Dtos.WarehouseStockEntryHistoryLegacyDto>>> QueryWarehouseStockEntriesHistoryLegacyAsync(int companyId, int? warehouseId = null, string? itemName = null, DateTime? startDateUtc = null, DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WarehouseStockEntryHistoryLegacyDto>> UpsertWarehouseStockEntryHistoryLegacyAsync(Vortex.Application.Dtos.UpsertWarehouseStockEntryHistoryLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WarehouseStockEntryHistoryLegacyDto>> AuthorizeOrCancelWarehouseStockEntryLegacyAsync(Vortex.Application.Dtos.AuthorizeWarehouseStockEntryLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.164: L871 BrwKardexProducto.aspx
    Task<Result<Vortex.Application.Dtos.WarehouseProductKardexSummaryLegacyDto>> QueryWarehouseProductKardexLegacyAsync(int companyId, int? warehouseId = null, int? productId = null, string? movementType = null, DateTime? startDateUtc = null, DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WarehouseProductKardexLegacyDto>> RecordWarehouseProductKardexMovementLegacyAsync(Vortex.Application.Dtos.RecordWarehouseProductKardexLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.165: L874 brwLigarVinesMadrina.aspx
    Task<Result<List<Vortex.Application.Dtos.CarrierRigVinBitacoraLinkLegacyDto>>> QueryCarrierRigVinLinksLegacyAsync(int companyId, string? vinCode = null, string? referenceCode = null, int? customerId = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CarrierRigVinBitacoraLinkLegacyDto>> UpsertCarrierRigVinLegacyAsync(Vortex.Application.Dtos.UpsertCarrierRigVinLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CarrierRigVinBitacoraLinkLegacyDto>> LinkCarrierRigVinToBitacoraLegacyAsync(Vortex.Application.Dtos.LinkVinToBitacoraLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CarrierRigVinBitacoraLinkLegacyDto>> CancelCarrierRigVinLegacyAsync(int companyId, int vinRecordId, string user, CancellationToken ct = default);

    // Sub-lot D-01.167: L884 brwListadoModulos.aspx & L888 brwLogPaginasVisitadas.aspx
    Task<Result<Vortex.Application.Dtos.SystemModuleCatalogSummaryLegacyDto>> QuerySystemModulesCatalogLegacyAsync(int companyId, string? mainModule = null, string? subModule = null, string? optionName = null, string? componentName = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SystemModuleCatalogLegacyDto>> UpsertSystemModuleCatalogLegacyAsync(Vortex.Application.Dtos.UpsertSystemModuleCatalogLegacyRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.SystemPageAccessAuditLegacyDto>>> QuerySystemPageAccessAuditsLegacyAsync(int companyId, int? accessReportType = null, string? filter = null, string? username = null, DateTime? startDateUtc = null, DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SystemPageAccessAuditLegacyDto>> RecordSystemPageAccessAuditLegacyAsync(Vortex.Application.Dtos.RecordSystemPageAccessAuditLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.168: L893 brwMasterPickFerri.aspx
    Task<Result<Vortex.Application.Dtos.PreBitacoraFerryTicketLegacyDto>> GetPreBitacoraFerryTicketLegacyAsync(int companyId, int preBitacoraId, string tripReference, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PreBitacoraFerryTicketLegacyDto>> SavePreBitacoraFerryTicketLegacyAsync(Vortex.Application.Dtos.SavePreBitacoraFerryTicketLegacyRequest request, CancellationToken ct = default);
}
