using Vortex.Application.Dtos;

namespace Vortex.Application.Interfaces;

public interface ISeveranceSettlementService
{

    Task<SeveranceKpiSummaryDto> GetKpiSummaryAsync(int companyId);
    Task<List<SeveranceDepartmentSummaryDto>> GetDepartmentSummariesAsync(int companyId);
    Task<List<SeverancePayrollListReportDto>> GetPayrollListReportAsync(int companyId);

    Task<List<EmployeeTerminationCauseDto>> GetTerminationCausesAsync(int companyId);
    Task<EmployeeTerminationCauseDto> CreateTerminationCauseAsync(int companyId, CreateEmployeeTerminationCauseRequest request);

    Task<List<EmployeeTerminationRequestDto>> GetTerminationRequestsAsync(int companyId);
    Task<EmployeeTerminationRequestDto> CreateTerminationRequestAsync(int companyId, CreateEmployeeTerminationRequest request);
    Task<EmployeeTerminationRequestDto> AuthorizeTerminationRequestAsync(int companyId, AuthorizeEmployeeTerminationRequest request);

    Task<List<EmployeeSeveranceSettlementDto>> GetSettlementsAsync(int companyId);
    Task<EmployeeSeveranceSettlementDto?> GetSettlementByIdAsync(int id, int companyId);
    Task<EmployeeSeveranceSettlementDto> CalculateSettlementAsync(int companyId, CalculateEmployeeSeveranceRequest request);
    Task<EmployeeSeveranceSettlementDto> AuthorizeSettlementAsync(int companyId, AuthorizeEmployeeSeveranceRequest request);
    Task<EmployeeSeveranceSettlementDto> StampSettlementCfdiAsync(int companyId, StampSeveranceSettlementRequest request);

    Task<List<SeveranceSettlementConceptItemDto>> GetSettlementConceptsAsync(int settlementId, int companyId);
    Task<SeveranceSettlementConceptItemDto> AddSettlementConceptAsync(int companyId, AddSeveranceConceptItemRequest request);

    Task<List<SeveranceTreasuryDisbursementDto>> GetTreasuryDisbursementsAsync(int companyId);
    Task<SeveranceTreasuryDisbursementDto> CreateTreasuryDisbursementAsync(int companyId, CreateSeveranceDisbursementRequest request);

    Task<List<SeveranceEmployerObligationItemDto>> GetEmployerObligationsAsync(int settlementId, int companyId);

    Task<Vortex.Common.Results.Result<IReadOnlyList<EmployeeSeparationRequestLegacyDto>>> ListSeparationRequestsLegacyAsync(int companyId, string? filter = null, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<EmployeeSeparationRequestLegacyDto>> GetSeparationRequestLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<SaveEmployeeSeparationRequestLegacyResultDto>> SaveSeparationRequestLegacyAsync(SaveEmployeeSeparationRequestLegacyRequest request, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<string>> DeleteSeparationRequestLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
}
