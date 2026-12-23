using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface IHumanResourcesService
{
    Task<Result<HumanResourcesDashboardSummaryDto>> GetDashboardSummaryAsync(int? companyId, CancellationToken cancellationToken = default);

    Task<Result<PagedResult<EmployeeVacationBalanceResponseDto>>> GetVacationBalancesAsync(int? companyId, int page = 1, int pageSize = 50, CancellationToken cancellationToken = default);
    Task<Result<EmployeeVacationBalanceResponseDto>> GetVacationBalanceByIdAsync(int id, int? companyId, CancellationToken cancellationToken = default);
    Task<Result<EmployeeVacationBalanceResponseDto>> CreateOrUpdateVacationBalanceAsync(CreateEmployeeVacationBalanceDto dto, CancellationToken cancellationToken = default);

    Task<Result<PagedResult<EmployeeVacationRequestResponseDto>>> GetVacationRequestsAsync(VacationRequestFilterDto filter, CancellationToken cancellationToken = default);
    Task<Result<EmployeeVacationRequestResponseDto>> SubmitVacationRequestAsync(SubmitVacationRequestDto dto, CancellationToken cancellationToken = default);
    Task<Result<EmployeeVacationRequestResponseDto>> ApproveOrRejectVacationRequestAsync(ApproveVacationRequestDto dto, int? companyId, CancellationToken cancellationToken = default);

    Task<Result<PagedResult<EmployeeLaborIncidentResponseDto>>> GetLaborIncidentsAsync(LaborIncidentFilterDto filter, CancellationToken cancellationToken = default);
    Task<Result<EmployeeLaborIncidentResponseDto>> CreateLaborIncidentAsync(RegisterLaborIncidentDto dto, CancellationToken cancellationToken = default);
    Task<Result<EmployeeLaborIncidentResponseDto>> AuthorizeLaborIncidentAsync(AuthorizeLaborIncidentDto dto, int? companyId, CancellationToken cancellationToken = default);

    Task<Result<PagedResult<EmployeeMedicalDisabilityResponseDto>>> GetMedicalDisabilitiesAsync(int? companyId, int page = 1, int pageSize = 50, CancellationToken cancellationToken = default);
    Task<Result<EmployeeMedicalDisabilityResponseDto>> CreateMedicalDisabilityAsync(RegisterMedicalDisabilityDto dto, CancellationToken cancellationToken = default);
    Task<Result<EmployeeMedicalDisabilityResponseDto>> ValidateMedicalDisabilityAsync(ValidateMedicalDisabilityDto dto, int? companyId, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<AnnualBonusResponseDto>>> GetAnnualBonusesAsync(int? companyId, int fiscalYear, CancellationToken cancellationToken = default);
    Task<Result<AnnualBonusResponseDto>> CalculateAnnualBonusAsync(CalculateAnnualBonusDto dto, CancellationToken cancellationToken = default);
    Task<Result<AnnualBonusResponseDto>> DisburseAnnualBonusAsync(DisburseAnnualBonusDto dto, int? companyId, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ProfitSharingDistributionResponseDto>>> GetProfitSharingDistributionsAsync(int? companyId, int fiscalYear, CancellationToken cancellationToken = default);
    Task<Result<ProfitSharingDistributionResponseDto>> CalculateProfitSharingAsync(CalculateProfitSharingDto dto, CancellationToken cancellationToken = default);
    Task<Result<ProfitSharingDistributionResponseDto>> DisburseProfitSharingAsync(DisburseProfitSharingDto dto, int? companyId, CancellationToken cancellationToken = default);
}
