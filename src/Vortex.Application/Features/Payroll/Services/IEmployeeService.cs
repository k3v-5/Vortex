using Vortex.Application.Features.Payroll.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Payroll.Services;

public interface IEmployeeService
{
    Task<PagedResult<EmployeeSummaryDto>> GetEmployeesAsync(
        string? status = null,
        string? jobTitle = null,
        bool? onlyDrivers = null,
        string? search = null,
        int page = 1,
        int pageSize = 50,
        CancellationToken ct = default);

    Task<EmployeeDetailDto?> GetEmployeeByIdAsync(int id, CancellationToken ct = default);

    Task<Result<EmployeeDetailDto>> CreateEmployeeAsync(CreateEmployeeRequest request, CancellationToken ct = default);

    Task<Result<EmployeeDetailDto>> UpdateEmployeeAsync(int id, UpdateEmployeeRequest request, CancellationToken ct = default);

    Task<Result<EmployeeDetailDto>> CreateIncidentAsync(int employeeId, AddEmployeeIncidentRequest request, CancellationToken ct = default);

    Task<List<LicenseExpiryAlertDto>> GetLicensesExpiringSoonAsync(int daysThreshold = 60, CancellationToken ct = default);

    Task<Result<PayrollCalculationResultDto>> CalculateDriverPayrollAsync(CalculatePayrollRequest request, CancellationToken ct = default);

    Task<OperatorEligibilityDto> ValidateDriverEligibilityAsync(int employeeId, DateTime? dispatchDate = null, CancellationToken ct = default);

    // Wave 1 (L1112, L1119-L1122, L1125-L1126): Payroll & Operator Reports
    Task<Result<Vortex.Application.Dtos.LasherRayaReportResultLegacyDto>> QueryLasherRayaReportLegacyAsync(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, int? payrollPeriodId = null, string? department = null, string? employeeSearch = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollConceptsReportResultLegacyDto>> QueryPayrollConceptsReportLegacyAsync(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, int? employeeId = null, string? conceptCode = null, string? itemType = null, bool? fiscalOnly = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollScheduledDeductionsReportResultLegacyDto>> QueryPayrollScheduledDeductionsReportLegacyAsync(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, int? employeeId = null, string? employeeName = null, string? conceptOrLoanType = null, string? status = null, string? payrollNumber = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PayrollSettlementIntegrationReportResultLegacyDto>> QueryPayrollSettlementIntegrationReportLegacyAsync(int companyId, int? periodFrom = null, int? periodTo = null, string? periodType = null, int? settlementId = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.OperatorsByTaxTypeReportResultLegacyDto>> QueryOperatorsByTaxTypeReportLegacyAsync(int companyId, string? deductionOrTaxFilter = null, string? driverSearch = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ReceiptsOriginReportResultLegacyDto>> QueryReceiptsOriginReportLegacyAsync(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, int? operatorId = null, string? calculationToken = null, CancellationToken ct = default);
}
