using Vortex.Common.Results;
using Vortex.Application.Dtos;

namespace Vortex.Application.Interfaces;

public interface ILegalDebtCollectionService
{

    Task<Result<LegalDebtCollectionKpisDto>> GetKpisAsync(int companyId, CancellationToken cancellationToken = default);

    Task<PagedResult<CommercialLitigationCaseDto>> GetLitigationCasesAsync(int companyId, int pageNumber, int pageSize, string? searchTerm = null, string? stage = null, CancellationToken cancellationToken = default);
    Task<Result<CommercialLitigationCaseDto>> GetLitigationCaseByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<CommercialLitigationCaseDto>> CreateLitigationCaseAsync(int companyId, CreateLitigationCaseRequest request, CancellationToken cancellationToken = default);
    Task<Result<CommercialLitigationCaseDto>> UpdateLitigationStageAsync(int id, UpdateLitigationStageRequest request, CancellationToken cancellationToken = default);
    Task<Result<CommercialLitigationCaseDto>> AttachInvoicesToLitigationAsync(int id, List<AttachInvoiceItemDto> invoices, CancellationToken cancellationToken = default);

    Task<PagedResult<PrecautionaryEmbargoAssetDto>> GetEmbargoAssetsAsync(int companyId, int pageNumber, int pageSize, string? status = null, CancellationToken cancellationToken = default);
    Task<Result<PrecautionaryEmbargoAssetDto>> CreatePrecautionaryEmbargoAsync(int litigationCaseId, RegisterPrecautionaryEmbargoRequest request, CancellationToken cancellationToken = default);
    Task<Result<PrecautionaryEmbargoAssetDto>> ReleasePrecautionaryEmbargoAsync(int embargoId, ReleasePrecautionaryEmbargoRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<RestructuredDebtAgreementDto>> GetDebtAgreementsAsync(int companyId, int pageNumber, int pageSize, string? status = null, CancellationToken cancellationToken = default);
    Task<Result<RestructuredDebtAgreementDto>> GetDebtAgreementByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<RestructuredDebtAgreementDto>> CreateDebtAgreementAsync(int companyId, CreateRestructuredDebtAgreementRequest request, CancellationToken cancellationToken = default);
    Task<Result<RestructuredDebtAgreementDto>> SuspendDebtAgreementAsync(int id, SuspendAgreementRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<PromissoryNoteInstallmentDto>> GetAgreementInstallmentsAsync(int agreementId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<Result<PromissoryNoteInstallmentDto>> CreateInstallmentPaymentAsync(RecordPromissoryNotePaymentRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<UncollectibleDebtWriteOffDto>> GetDebtWriteOffsAsync(int companyId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<Result<UncollectibleDebtWriteOffDto>> AuthorizeDebtWriteOffAsync(int companyId, AuthorizeDebtWriteOffRequest request, CancellationToken cancellationToken = default);
}
