using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;

namespace Vortex.Application.Interfaces;

public partial interface IEmployeeSavingsService
{

    Task<IEnumerable<SavingsFundCycleDto>> GetSavingsCyclesAsync(int? companyId = null, string? status = null, CancellationToken cancellationToken = default);
    Task<SavingsFundCycleDto?> GetSavingsCycleByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default);
    Task<SavingsFundCycleDto> CreateSavingsCycleAsync(CreateSavingsFundCycleDto dto, int? companyId = null, CancellationToken cancellationToken = default);
    Task<SavingsFundCycleDto> UpdateSavingsCycleAsync(int id, UpdateSavingsFundCycleDto dto, int? companyId = null, CancellationToken cancellationToken = default);

    Task<IEnumerable<EmployeeSavingsAccountDto>> GetSavingsAccountsAsync(int? companyId = null, int? cycleId = null, string? status = null, CancellationToken cancellationToken = default);
    Task<EmployeeSavingsAccountDto?> GetSavingsAccountByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default);
    Task<EmployeeSavingsAccountDto> EnrollSavingsAccountAsync(EnrollEmployeeSavingsAccountDto dto, int? companyId = null, CancellationToken cancellationToken = default);
    Task<EmployeeSavingsAccountDto> UpdateSavingsAccountAsync(int id, UpdateEmployeeSavingsAccountDto dto, int? companyId = null, CancellationToken cancellationToken = default);

    Task<IEnumerable<SavingsBeneficiaryDto>> GetBeneficiariesAsync(int savingsAccountId, int? companyId = null, CancellationToken cancellationToken = default);
    Task<SavingsBeneficiaryDto> CreateBeneficiaryAsync(CreateSavingsBeneficiaryDto dto, int? companyId = null, CancellationToken cancellationToken = default);
    Task<bool> RemoveBeneficiaryAsync(int id, int? companyId = null, CancellationToken cancellationToken = default);

    Task<IEnumerable<SavingsContributionDto>> GetContributionsAsync(int? companyId = null, int? savingsAccountId = null, string? contributionType = null, CancellationToken cancellationToken = default);
    Task<SavingsContributionDto> CreateContributionAsync(CreateSavingsContributionDto dto, int? companyId = null, CancellationToken cancellationToken = default);

    Task<IEnumerable<SavingsLoanDto>> GetLoansAsync(int? companyId = null, int? savingsAccountId = null, string? status = null, CancellationToken cancellationToken = default);
    Task<SavingsLoanDto?> GetLoanByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default);
    Task<SavingsLoanDto> RequestLoanAsync(RequestSavingsLoanDto dto, int? companyId = null, CancellationToken cancellationToken = default);
    Task<SavingsLoanDto> AuthorizeLoanAsync(int id, AuthorizeSavingsLoanDto dto, int? companyId = null, CancellationToken cancellationToken = default);
    Task<SavingsLoanDto> DisburseLoanAsync(int id, DisburseSavingsLoanDto dto, int? companyId = null, CancellationToken cancellationToken = default);

    Task<IEnumerable<SavingsLoanPaymentDto>> GetLoanPaymentsAsync(int savingsLoanId, int? companyId = null, CancellationToken cancellationToken = default);
    Task<SavingsLoanPaymentDto> RecordLoanPaymentAsync(RecordSavingsLoanPaymentDto dto, int? companyId = null, CancellationToken cancellationToken = default);

    Task<EmployeeSavingsDashboardSummaryDto> GetDashboardSummaryAsync(int? companyId = null, CancellationToken cancellationToken = default);

    // Sub-lot D-01.184: L987 brwPrestamosExtraordinariosCajaAhorro.aspx
    Task<Vortex.Common.Results.Result<System.Collections.Generic.List<ExtraordinarySavingsLoanBrowseItemLegacyDto>>> QueryExtraordinarySavingsLoansLegacyAsync(int companyId, int? loanId = null, string? employeeName = null, string? classification = null, string? status = null, CancellationToken cancellationToken = default);
    Task<Vortex.Common.Results.Result<ExtraordinarySavingsLoanBrowseItemLegacyDto>> DecideExtraordinarySavingsLoanLegacyAsync(ExtraordinarySavingsLoanDecisionLegacyRequest request, CancellationToken cancellationToken = default);

    // Sub-lot D-01.193: L1043 brwReporteCajadeAhorroAportaciones.aspx & L1044 brwReporteCajadeAhorroPrestamos.aspx
    Task<Vortex.Common.Results.Result<SavingsContributionsReportResultLegacyDto>> QuerySavingsContributionsReportLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, int? contributionId = null, string? contributionFolio = null, string? employeeSearch = null, decimal? contributionAmount = null, CancellationToken cancellationToken = default);
    Task<Vortex.Common.Results.Result<SavingsLoansReportResultLegacyDto>> QuerySavingsLoansReportLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, int? loanId = null, string? loanFolio = null, string? employeeSearch = null, decimal? installmentAmount = null, CancellationToken cancellationToken = default);

    // Wave 2 (L1135 brwReportePrestamosDeCajaDeAhorro.aspx)
    Task<Vortex.Common.Results.Result<SavingsFundLoansFilterReportWave02Dto>> QuerySavingsFundLoansByFilterWave02Async(int companyId, string? filter = null, string? status = null, CancellationToken cancellationToken = default);

    // Wave 4 (L1206 brwSolicitudPrestamoCajaAhorro.aspx)
    Task<Vortex.Common.Results.Result<SavingsLoanRequestsBrowserWave04ResponseDto>> GetSavingsLoanRequestsBrowserWave04Async(int companyId, int? employeeId = null, string? status = null, CancellationToken cancellationToken = default);
    Task<Vortex.Common.Results.Result<SavingsLoanRequestRowWave04Dto>> CreateSavingsLoanRequestWave04Async(int companyId, CreateSavingsLoanRequestWave04Request request, string user = "system", CancellationToken cancellationToken = default);

    // Wave 7 (L1497 pickAnexarTrabajadorCajaAorro_Trabajador)
    Task<Vortex.Common.Results.Result<LegacyPickActionResultWave07Dto>> EnrollEmployeeToSavingsWave07Async(int companyId, EnrollSavingsWorkerWave07Request request, string user = "system", CancellationToken cancellationToken = default);
}
