using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.BeneficiaryMaster.Dtos;

namespace Vortex.Application.Features.BeneficiaryMaster.Services;

public partial interface IBeneficiaryMasterService
{
    Task<Result<PagedResult<BeneficiaryMasterDto>>> GetBeneficiariesAsync(
        int companyId,
        string? searchTerm = null,
        string? status = null,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    Task<Result<BeneficiaryMasterDto>> GetBeneficiaryByIdAsync(int id, int companyId, CancellationToken cancellationToken = default);
    Task<Result<BeneficiaryMasterDto>> GetBeneficiaryByTaxIdAsync(string taxId, int companyId, CancellationToken cancellationToken = default);
    Task<Result<BeneficiaryMasterDto>> CreateBeneficiaryAsync(CreateBeneficiaryMasterRequest request, CancellationToken cancellationToken = default);
    Task<Result<BeneficiaryMasterDto>> UpdateBeneficiaryAsync(UpdateBeneficiaryMasterRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteBeneficiaryAsync(int id, int companyId, CancellationToken cancellationToken = default);

    Task<Result<BeneficiaryBankAccountDto>> CreateBankAccountAsync(CreateBeneficiaryBankAccountRequest request, CancellationToken cancellationToken = default);
    Task<Result<BeneficiaryBankAccountDto>> VerifyBankAccountAsync(VerifyBeneficiaryBankAccountRequest request, CancellationToken cancellationToken = default);

    Task<Result<BeneficiaryContactDto>> CreateContactAsync(CreateBeneficiaryContactRequest request, CancellationToken cancellationToken = default);
    Task<Result<BeneficiaryDocumentAttachmentDto>> CreateDocumentAsync(CreateBeneficiaryDocumentRequest request, CancellationToken cancellationToken = default);
    Task<Result<BeneficiaryTaxAndFiscalProfileDto>> ValidateTaxStatusAsync(ValidateBeneficiaryTaxStatusRequest request, CancellationToken cancellationToken = default);

    Task<Result<BeneficiaryRouteRateDto>> CreateRouteRateAsync(CreateBeneficiaryRouteRateRequest request, CancellationToken cancellationToken = default);
    Task<Result<List<BeneficiaryRouteRateDto>>> GetRouteRatesAsync(int beneficiaryId, int companyId, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteRouteRateAsync(int id, int beneficiaryId, int companyId, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ContactClassificationCatalogDto>>> GetContactClassificationsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<ContactClassificationCatalogDto>> GetContactClassificationByIdAsync(int id, int companyId, CancellationToken cancellationToken = default);
    Task<Result<ContactClassificationCatalogDto>> SaveContactClassificationAsync(int companyId, SaveContactClassificationRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteContactClassificationAsync(int id, int companyId, string user, CancellationToken cancellationToken = default);

    Task<Result<CommercialClientLegacyDto>> GetCommercialClientLegacyByIdAsync(int id, int companyId, CancellationToken cancellationToken = default);
    Task<Result<CommercialClientLegacyDto>> SaveCommercialClientLegacyAsync(SaveCommercialClientLegacyRequest request, int companyId, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteCommercialClientLegacyAsync(int id, int companyId, string user, CancellationToken cancellationToken = default);

    Task<Result<BeneficiaryMailPreferencesLegacyDto>> GetBeneficiaryMailPreferencesLegacyAsync(int companyId, int beneficiaryId, CancellationToken cancellationToken = default);
    Task<Result<SaveBeneficiaryMailPreferencesLegacyResultDto>> SaveBeneficiaryMailPreferencesLegacyAsync(SaveBeneficiaryMailPreferencesLegacyRequest request, CancellationToken cancellationToken = default);

    Task<Result<LegacyBankAccountCatalogsDto>> GetBankAccountCatalogsLegacyAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<BeneficiaryBankAccountLegacyDto>>> ListBeneficiaryBankAccountsLegacyAsync(int companyId, int? beneficiaryId, CancellationToken cancellationToken = default);
    Task<Result<BeneficiaryBankAccountLegacyDto>> GetBeneficiaryBankAccountLegacyByIdAsync(int companyId, int accountId, CancellationToken cancellationToken = default);
    Task<Result<BeneficiaryBankAccountLegacyDto>> SaveBeneficiaryBankAccountLegacyAsync(int companyId, SaveBeneficiaryBankAccountLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteBeneficiaryBankAccountLegacyAsync(int companyId, int accountId, string user, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<BeneficiaryBranchBankAccountLegacyDto>>> ListBeneficiaryBranchBankAccountsLegacyAsync(int companyId, int? branchId, CancellationToken cancellationToken = default);
    Task<Result<BeneficiaryBranchBankAccountLegacyDto>> GetBeneficiaryBranchBankAccountLegacyByIdAsync(int companyId, int accountId, CancellationToken cancellationToken = default);
    Task<Result<BeneficiaryBranchBankAccountLegacyDto>> SaveBeneficiaryBranchBankAccountLegacyAsync(int companyId, SaveBeneficiaryBranchBankAccountLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteBeneficiaryBranchBankAccountLegacyAsync(int companyId, int accountId, string user, CancellationToken cancellationToken = default);

    Task<Result<Vortex.Application.Dtos.BeneficiaryBranchLegacyCatalogsDto>> GetBeneficiaryBranchCatalogsLegacyAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.BeneficiaryBranchLegacyDto>>> ListBeneficiaryBranchesLegacyAsync(int companyId, int? beneficiaryId, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.BeneficiaryBranchLegacyDto>> GetBeneficiaryBranchLegacyByIdAsync(int companyId, int branchId, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.BeneficiaryBranchLegacyDto>> SaveBeneficiaryBranchLegacyAsync(int companyId, Vortex.Application.Dtos.SaveBeneficiaryBranchLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteBeneficiaryBranchLegacyAsync(int companyId, int branchId, string user, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.BeneficiaryBranchAccountingAccountLegacyDto>>> ListBranchAccountingAccountsLegacyAsync(int companyId, int branchId, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.BeneficiaryBranchAccountingAccountLegacyDto>> GetBranchAccountingAccountLegacyByIdAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.SaveBeneficiaryBranchAccountingAccountResultDto>> SaveBranchAccountingAccountLegacyAsync(int companyId, Vortex.Application.Dtos.SaveBeneficiaryBranchAccountingAccountLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteBranchAccountingAccountLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);

    // D-01.108: abcTipoProveedor
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.SupplierTypeCatalogLegacyDto>>> ListSupplierTypesLegacyAsync(int companyId, string? filtro = null, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.SupplierTypeCatalogLegacyDto>> GetSupplierTypeLegacyByIdAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.SupplierTypeCatalogLegacyDto>> SaveSupplierTypeLegacyAsync(int companyId, Vortex.Application.Dtos.SaveSupplierTypeCatalogLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteSupplierTypeLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);
}
