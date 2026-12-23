using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface ICustomerAgreementService
{
    Task<Result<CustomerAgreementDashboardSummaryDto>> GetDashboardSummaryAsync(CancellationToken ct = default);
    Task<Result<List<CustomerCommercialAgreementDto>>> GetAgreementsAsync(string? status = null, string? search = null, CancellationToken ct = default);
    Task<Result<CustomerCommercialAgreementDto>> GetAgreementByIdAsync(int id, CancellationToken ct = default);
    Task<Result<CustomerCommercialAgreementDto>> CreateAgreementAsync(CreateCustomerCommercialAgreementDto dto, string username, CancellationToken ct = default);
    Task<Result<CustomerCommercialAgreementDto>> AuthorizeAgreementAsync(AuthorizeCustomerCommercialAgreementDto dto, CancellationToken ct = default);

    Task<Result<List<AgreementRouteTariffDto>>> GetRouteTariffsAsync(int? agreementId = null, CancellationToken ct = default);
    Task<Result<AgreementRouteTariffDto>> CreateRouteTariffAsync(CreateAgreementRouteTariffDto dto, string username, CancellationToken ct = default);

    Task<Result<List<PartnerCarrierAgreementDto>>> GetPartnerCarrierAgreementsAsync(string? status = null, CancellationToken ct = default);
    Task<Result<PartnerCarrierAgreementDto>> CreatePartnerCarrierAgreementAsync(CreatePartnerCarrierAgreementDto dto, string username, CancellationToken ct = default);

    Task<Result<List<DifferentialRateTariffDto>>> GetDifferentialRateTariffsAsync(int? agreementId = null, CancellationToken ct = default);
    Task<Result<DifferentialRateTariffDto>> CreateDifferentialRateTariffAsync(CreateDifferentialRateTariffDto dto, string username, CancellationToken ct = default);

    Task<Result<List<B1FreightSettlementDto>>> GetB1SettlementsAsync(string? status = null, CancellationToken ct = default);
    Task<Result<B1FreightSettlementDto>> CreateB1SettlementAsync(CreateB1FreightSettlementDto dto, string username, CancellationToken ct = default);
    Task<Result<B1FreightSettlementDto>> AuthorizeB1SettlementAsync(AuthorizeB1SettlementDto dto, CancellationToken ct = default);

    Task<Result<List<AgreementAuditEntryDto>>> GetAgreementAuditLogAsync(int agreementId, CancellationToken ct = default);

    Task<Result<List<AllyAgreementPaymentConfigLegacyDto>>> SearchAllyPaymentConfigsLegacyAsync(int? companyId, string? nombreConvenio, string? aliado, CancellationToken ct = default);
    Task<Result<AllyAgreementPaymentConfigLegacyDto>> SaveAllyPaymentConfigLegacyAsync(SaveAllyAgreementPaymentConfigLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteAllyPaymentConfigLegacyAsync(int id, int? companyId, string? user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.CustomerDocumentLegacyDto>> SaveCustomerDocumentLegacyAsync(Vortex.Application.Dtos.SaveCustomerDocumentLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteCustomerDocumentLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.CustomerDocumentLegacyDto>> GetCustomerDocumentByIdLegacyAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.CustomerDocumentLegacyDto>>> GetCustomerDocumentsLegacyAsync(int companyId, CancellationToken cancellationToken = default);
}
