using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.CommercialCrm.Dtos;

namespace Vortex.Application.Features.CommercialCrm.Services;

public interface ICommercialCrmService
{

    Task<Result<CommercialCrmDashboardKpis>> GetDashboardKpisAsync(int companyId, CancellationToken ct = default);

    Task<PagedResult<CrmCompanyAccountDto>> GetCompanyAccountsPagedAsync(int companyId, int page, int pageSize, string? searchTerm, string? status, CancellationToken ct = default);
    Task<Result<CrmCompanyAccountDto>> GetCompanyAccountByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<CrmCompanyAccountDto>> CreateCompanyAccountAsync(int companyId, CreateCrmCompanyAccountRequest request, string user, CancellationToken ct = default);
    Task<Result<CrmCompanyAccountDto>> UpdateCompanyAccountAsync(int companyId, UpdateCrmCompanyAccountRequest request, string user, CancellationToken ct = default);

    Task<Result<List<CrmContactPersonDto>>> GetContactsByAccountIdAsync(int companyId, int accountId, CancellationToken ct = default);
    Task<Result<CrmContactPersonDto>> CreateContactAsync(int companyId, RegisterCrmContactRequest request, string user, CancellationToken ct = default);

    Task<Result<List<CrmExecutiveAccountDto>>> GetExecutivesAsync(int companyId, CancellationToken ct = default);
    Task<Result<CrmExecutiveAccountDto>> CreateExecutiveAsync(int companyId, RegisterCrmExecutiveRequest request, string user, CancellationToken ct = default);

    Task<PagedResult<CommercialFreightQuotationDto>> GetQuotationsPagedAsync(int companyId, int page, int pageSize, string? status, string? searchTerm, CancellationToken ct = default);
    Task<Result<CommercialFreightQuotationDto>> GetQuotationByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<SimulatedPricingResult>> CalculateFreightPricingAsync(int companyId, SimulateFreightPricingRequest request, CancellationToken ct = default);
    Task<Result<CommercialFreightQuotationDto>> CreateQuotationAsync(int companyId, CreateFreightQuotationRequest request, string user, CancellationToken ct = default);
    Task<Result<CommercialFreightQuotationDto>> AuthorizeQuotationAsync(int companyId, AuthorizeQuotationRequest request, CancellationToken ct = default);

    Task<PagedResult<CommercialSalesAgreementDto>> GetSalesAgreementsPagedAsync(int companyId, int page, int pageSize, string? status, CancellationToken ct = default);
    Task<Result<CommercialSalesAgreementDto>> GetSalesAgreementByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<CommercialSalesAgreementDto>> CreateSalesAgreementAsync(int companyId, CreateSalesAgreementRequest request, string user, CancellationToken ct = default);
    Task<Result<CommercialSalesAgreementDto>> AuthorizeSalesAgreementAsync(int companyId, AuthorizeSalesAgreementRequest request, CancellationToken ct = default);

    Task<Result<List<CrmActivityScheduleDto>>> GetScheduledActivitiesAsync(int companyId, int? executiveId, CancellationToken ct = default);
    Task<Result<CrmActivityScheduleDto>> ScheduleActivityAsync(int companyId, ScheduleCrmActivityRequest request, string user, CancellationToken ct = default);
    Task<Result<CrmActivityScheduleDto>> CompleteActivityAsync(int companyId, CompleteCrmActivityRequest request, string user, CancellationToken ct = default);

    // Wave 2 (L1145 brwreporteseguimientocrm.aspx)
    Task<Result<Vortex.Application.Features.CommercialCrm.Dtos.CrmFollowupReportWave02Dto>> QueryCrmFollowupReportWave02Async(int companyId, string? accountSearch = null, int? executiveId = null, string? activityStatus = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, CancellationToken ct = default);

    // Wave 4 (L1218-L1220, L1240 CRM catalogs)
    Task<Result<Vortex.Application.Features.CommercialCrm.Dtos.CrmCatalogBrowserWave04ResponseDto>> GetCrmCatalogBrowserWave04Async(int companyId, string catalogKey, string? search = null, CancellationToken ct = default);
}
