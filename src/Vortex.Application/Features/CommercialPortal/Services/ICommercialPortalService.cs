using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.CommercialPortal.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.CommercialPortal.Services;

public interface ICommercialPortalService
{
    Task<Result<CommercialPortalSummaryKpisDto>> GetKpisAsync(int? companyId = null, CancellationToken ct = default);

    Task<Result<List<CommercialAccountDto>>> GetCommercialAccountsAsync(
        int? companyId = null,
        CommercialAccountType? accountType = null,
        string? search = null,
        CancellationToken ct = default);

    Task<Result<CommercialAccountDto>> GetCommercialAccountByIdAsync(int id, int? companyId = null, CancellationToken ct = default);

    Task<Result<CommercialAccountDto>> CreateCommercialAccountAsync(
        CreateCommercialAccountRequest request,
        int companyId,
        string user,
        CancellationToken ct = default);

    Task<Result<CommercialAccountDto>> UpdateCommercialAccountCreditAsync(
        UpdateCommercialAccountCreditRequest request,
        int companyId,
        string user,
        CancellationToken ct = default);

    Task<Result<List<PortalUserAccessDto>>> GetPortalUsersAsync(int? accountId = null, int? companyId = null, CancellationToken ct = default);

    Task<Result<PortalUserAccessDto>> CreatePortalUserAccessAsync(
        RegisterPortalUserAccessRequest request,
        int companyId,
        string user,
        CancellationToken ct = default);

    Task<Result<List<DeliveryEvidenceDto>>> GetDeliveryEvidencesAsync(
        int? accountId = null,
        string? shippingOrderFolio = null,
        int? companyId = null,
        CancellationToken ct = default);

    Task<Result<DeliveryEvidenceDto>> UploadDeliveryEvidenceAsync(
        UploadDeliveryEvidenceRequest request,
        int companyId,
        string user,
        CancellationToken ct = default);

    Task<Result<List<CommercialIncidentDto>>> GetCommercialIncidentsAsync(
        int? accountId = null,
        CommercialIncidentStatus? status = null,
        int? companyId = null,
        CancellationToken ct = default);

    Task<Result<CommercialIncidentDto>> ReportCommercialIncidentAsync(
        ReportCommercialIncidentRequest request,
        int companyId,
        string user,
        CancellationToken ct = default);

    Task<Result<CommercialIncidentDto>> ResolveCommercialIncidentAsync(
        ResolveCommercialIncidentRequest request,
        int companyId,
        string user,
        CancellationToken ct = default);

    Task<Result<ClientBillingRequirementDto>> GetClientBillingRequirementAsync(int accountId, int? companyId = null, CancellationToken ct = default);

    Task<Result<ClientBillingRequirementDto>> SetClientBillingRequirementAsync(
        SetClientBillingRequirementRequest request,
        int companyId,
        string user,
        CancellationToken ct = default);

    Task<Result<List<CommercialStatementItemDto>>> GetStatementItemsAsync(int accountId, int? companyId = null, CancellationToken ct = default);

    Task<Result<List<B2bCommercialLookupItem>>> GetLookupsAsync(string category, int? companyId = null, CancellationToken ct = default);
}
