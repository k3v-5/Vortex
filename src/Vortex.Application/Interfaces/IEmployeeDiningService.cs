using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface IEmployeeDiningService
{

    Task<Result<DiningDashboardSummaryDto>> GetDashboardSummaryAsync(int? companyId, CancellationToken ct = default);

    Task<Result<List<IndustrialDiningFacilityResponseDto>>> GetFacilitiesAsync(int? companyId, CancellationToken ct = default);
    Task<Result<IndustrialDiningFacilityResponseDto>> GetFacilityByIdAsync(int id, int? companyId, CancellationToken ct = default);
    Task<Result<IndustrialDiningFacilityResponseDto>> CreateFacilityAsync(CreateIndustrialDiningFacilityDto dto, CancellationToken ct = default);

    Task<Result<MealServiceShiftResponseDto>> CreateShiftAsync(CreateMealServiceShiftDto dto, int? companyId, CancellationToken ct = default);
    Task<Result<List<MealServiceShiftResponseDto>>> GetShiftsByFacilityAsync(int facilityId, int? companyId, CancellationToken ct = default);

    Task<Result<EmployeeMealVoucherResponseDto>> IssueVoucherAsync(IssueMealVoucherDto dto, CancellationToken ct = default);
    Task<Result<MealConsumptionRecordResponseDto>> RedeemVoucherAsync(RedeemMealVoucherDto dto, int? companyId, CancellationToken ct = default);
    Task<Result<List<EmployeeMealVoucherResponseDto>>> GetVouchersByEmployeeAsync(int employeeId, int? companyId, CancellationToken ct = default);
    Task<Result<List<EmployeeMealVoucherResponseDto>>> GetActiveVouchersAsync(int? companyId, CancellationToken ct = default);

    Task<Result<MealConsumptionRecordResponseDto>> CreateConsumptionAsync(RegisterMealConsumptionDto dto, CancellationToken ct = default);
    Task<Result<PagedResult<MealConsumptionRecordResponseDto>>> GetConsumptionsPagedAsync(MealConsumptionFilterDto filter, CancellationToken ct = default);

    Task<Result<List<MealConsumptionRecordResponseDto>>> GetSuspectedFraudRecordsAsync(int? companyId, CancellationToken ct = default);

    Task<Result<CateringVendorSettlementResponseDto>> GenerateCateringSettlementAsync(GenerateCateringSettlementDto dto, CancellationToken ct = default);
    Task<Result<CateringVendorSettlementResponseDto>> ApproveCateringSettlementAsync(ApproveCateringSettlementDto dto, int? companyId, CancellationToken ct = default);
    Task<Result<List<CateringVendorSettlementResponseDto>>> GetSettlementsAsync(int? companyId, int? year, CancellationToken ct = default);
}
