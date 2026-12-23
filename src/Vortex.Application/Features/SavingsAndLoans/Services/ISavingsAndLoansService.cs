using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.SavingsAndLoans.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.SavingsAndLoans.Services;

public interface ISavingsAndLoansService
{

    Task<Result<List<SavingsPeriodDto>>> GetPeriodsAsync(int companyId, CancellationToken ct = default);
    Task<Result<SavingsPeriodDto>> GetDefaultPeriodAsync(int companyId, CancellationToken ct = default);
    Task<Result<SavingsPeriodDto>> CreateOrUpdatePeriodAsync(CreateOrUpdateSavingsPeriodRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<List<SavingsWorkerAccountDto>>> GetWorkerAccountsAsync(int companyId, int? periodId = null, CancellationToken ct = default);
    Task<Result<List<SavingsWorkerAccountDto>>> GetWorkerAccountsByStatusAsync(int companyId, int? periodId, string? statusFilter, CancellationToken ct = default);
    Task<Result<SavingsWorkerAccountDto>> EnrollWorkerAsync(EnrollWorkerSavingsRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<SavingsWorkerAccountDto>> AuthorizeWorkerAccountAsync(int accountId, int companyId, string user, CancellationToken ct = default);
    Task<Result<string>> DismissWorkerFromSavingsAsync(int accountId, int companyId, string user, CancellationToken ct = default);
    Task<Result<List<SavingsBeneficiaryDto>>> GetBeneficiariesAsync(int companyId, int savingsAccountId, CancellationToken ct = default);
    Task<Result<SavingsBeneficiaryDto>> SaveBeneficiaryAsync(SaveSavingsBeneficiaryRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<bool>> DeleteBeneficiaryAsync(int beneficiaryId, int savingsAccountId, int companyId, string user, CancellationToken ct = default);

    Task<Result<List<SavingsContributionDto>>> GetContributionsAsync(int companyId, int? accountId = null, CancellationToken ct = default);
    Task<Result<SavingsContributionDto>> CreateContributionAsync(RegisterSavingsContributionRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<bool>> DeleteContributionAsync(int contributionId, int companyId, string user, CancellationToken ct = default);

    Task<Result<List<SavingsLoanDto>>> GetLoansAsync(int companyId, string? status = null, CancellationToken ct = default);
    Task<Result<SavingsLoanDto>> ApplyForLoanAsync(ApplySavingsLoanRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<SavingsLoanDto>> AuthorizeLoanAsync(AuthorizeSavingsLoanRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<List<SavingsLoanPaymentDto>>> GetLoanPaymentsAsync(int companyId, int loanId, CancellationToken ct = default);
    Task<Result<SavingsLoanPaymentDto>> CreateLoanPaymentAsync(RegisterLoanPaymentRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<List<OperatorEconomicSupportDto>>> GetEconomicSupportsAsync(int companyId, string? supportType = null, CancellationToken ct = default);
    Task<Result<OperatorEconomicSupportDto>> CreateEconomicSupportAsync(CreateEconomicSupportRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<List<SupplierCommercialAgreementDto>>> GetSupplierAgreementsAsync(int companyId, string? category = null, CancellationToken ct = default);
    Task<Result<SupplierCommercialAgreementDto>> CreateOrUpdateSupplierAgreementAsync(CreateOrUpdateSupplierAgreementRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<List<AgreementVehicleRateDto>>> GetVehicleRatesAsync(int companyId, int agreementId, CancellationToken ct = default);
    Task<Result<AgreementVehicleRateDto>> UpdateVehicleRateAsync(CreateOrUpdateVehicleRateRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<SavingsAndLoansSummaryDto>> GetSummaryAsync(int companyId, CancellationToken ct = default);

    Task<Result<CalculatedPromissoryNoteScheduleDto>> CalculatePromissoryNotesLegacyAsync(CalculatePromissoryNotesRequest request, CancellationToken ct = default);
    Task<Result<List<OperatorLoanAgreementLegacyDto>>> ListOperatorLoanAgreementsLegacyAsync(int companyId, int? operatorId = null, CancellationToken ct = default);
    Task<Result<OperatorLoanAgreementLegacyDto>> GetOperatorLoanAgreementByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<OperatorLoanAgreementLegacyDto>> SaveOperatorLoanAgreementLegacyAsync(SaveOperatorLoanAgreementLegacyRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<OperatorLoanAgreementLegacyDto>> SuspendOrReactivateOperatorAgreementLegacyAsync(SuspendOrReactivateOperatorAgreementRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<OperatorLoanAgreementLegacyDto>> AuthorizeOperatorAgreementLegacyAsync(int id, int companyId, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteOperatorLoanAgreementLegacyAsync(DeleteOperatorLoanAgreementLegacyRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.AgreementUnitCategoryPayLegacyDto>>> GetAgreementUnitCategoryPaysLegacyAsync(int companyId, int salesAgreementId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AgreementUnitCategoryPayLegacyDto>> GetAgreementUnitCategoryPayByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AgreementUnitCategoryPayLegacyDto>> SaveAgreementUnitCategoryPayLegacyAsync(Vortex.Application.Dtos.SaveAgreementUnitCategoryPayLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteAgreementUnitCategoryPayLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.SavingsLoanManualPaymentLegacyDto>>> GetSavingsLoanManualPaymentsLegacyAsync(int companyId, int loanId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SavingsLoanManualPaymentLegacyDto>> GetSavingsLoanManualPaymentByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SavingsLoanManualPaymentLegacyDto>> SaveSavingsLoanManualPaymentLegacyAsync(Vortex.Application.Dtos.SaveSavingsLoanManualPaymentLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteSavingsLoanManualPaymentLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.SavingsPeriodLegacyDto>>> GetSavingsPeriodsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SavingsPeriodLegacyDto>> GetSavingsPeriodLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SavingsPeriodLegacyDto>> SaveSavingsPeriodLegacyAsync(Vortex.Application.Dtos.SaveSavingsPeriodLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SavingsPeriodLegacyDto>> UpdateSavingsPeriodStatusLegacyAsync(Vortex.Application.Dtos.UpdateSavingsPeriodStatusLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteSavingsPeriodLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PrestamoTypeCatalogLegacyDto>>> GetLoanAgreementTypesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PrestamoLegacyDto>> GetPrestamoLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PrestamoLegacyOperationResultDto>> SavePrestamoLegacyAsync(int companyId, Vortex.Application.Dtos.SavePrestamoLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeletePrestamoLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    // D-01.108: abcTipoPrestamoConvenio
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.LoanAccountTypeOptionLegacyDto>>> ListLoanAccountTypeOptionsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.LoanAuthorizerOptionLegacyDto>>> ListLoanAuthorizersLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.LoanAgreementTypeLegacyDto>>> ListLoanAgreementTypesFullLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LoanAgreementTypeLegacyDto>> GetLoanAgreementTypeFullLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LoanAgreementTypeLegacyDto>> SaveLoanAgreementTypeLegacyAsync(int companyId, Vortex.Application.Dtos.SaveLoanAgreementTypeLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteLoanAgreementTypeLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    // Sub-lot D-01.189: L1018 brwRegistrarConvenioOperadorMasivo.aspx
    Task<Result<Vortex.Application.Dtos.BatchCreateOperatorAgreementsResultLegacyDto>> BatchCreateOperatorAgreementsLegacyAsync(Vortex.Application.Dtos.BatchCreateOperatorAgreementsLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.BatchAuthorizeOperatorAgreementsResultLegacyDto>> BatchAuthorizeOperatorAgreementsLegacyAsync(Vortex.Application.Dtos.BatchAuthorizeOperatorAgreementsLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.192: L1036 brwReporteApoyos.aspx
    Task<Result<Vortex.Application.Dtos.OperatorEconomicSupportReportResultLegacyDto>> QueryEconomicSupportsReportLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, bool onlyWithRecoveredAmount = false, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.GenerateEconomicSupportDirectDepositsResultLegacyDto>> GenerateEconomicSupportDirectDepositsLegacyAsync(Vortex.Application.Dtos.GenerateEconomicSupportDirectDepositsLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.198: L1071 brwReporteConvenios.aspx & L1072 brwReporteConveniosApoyos.aspx
    Task<Result<IReadOnlyList<string>>> GetSupportAgreementConceptOptionsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SupportAgreementReportResultLegacyDto>> QuerySupportAgreementsReportLegacyAsync(int companyId, string? supportCode = null, string? workerName = null, string? concept = null, string? status = null, string? searchFilter = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DeleteSupportAgreementResultLegacyDto>> DeleteSupportAgreementLegacyAsync(int companyId, int supportId, string? performedBy = null, CancellationToken ct = default);
}
