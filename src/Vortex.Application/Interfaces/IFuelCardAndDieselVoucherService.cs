using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface IFuelCardAndDieselVoucherService
{

    Task<Result<FuelCardsAndVouchersSummaryDto>> GetSummaryAsync(CancellationToken cancellationToken = default);

    Task<PagedResult<ElectronicFuelCardDto>> GetCardsAsync(string? search, string? provider, string? status, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<Result<ElectronicFuelCardDto>> GetCardByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<ElectronicFuelCardDto>> CreateCardAsync(CreateElectronicFuelCardRequest request, CancellationToken cancellationToken = default);
    Task<Result<ElectronicFuelCardDto>> AssignCardAsync(int id, AssignFuelCardRequest request, CancellationToken cancellationToken = default);
    Task<Result<ElectronicFuelCardDto>> UpdateCardStatusAsync(int id, UpdateFuelCardStatusRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<DieselFuelVoucherDto>> GetVouchersAsync(string? search, string? status, string? voucherType, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<Result<DieselFuelVoucherDto>> GetVoucherByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<DieselFuelVoucherDto>> CreateVoucherAsync(CreateDieselFuelVoucherRequest request, CancellationToken cancellationToken = default);
    Task<Result<DieselFuelVoucherDto>> AuthorizeVoucherAsync(int id, AuthorizeDieselFuelVoucherRequest request, CancellationToken cancellationToken = default);
    Task<Result<DieselFuelVoucherDto>> DispatchVoucherAsync(int id, DispatchDieselFuelVoucherRequest request, CancellationToken cancellationToken = default);
    Task<Result<DieselFuelVoucherDto>> VoidVoucherAsync(int id, VoidDieselFuelVoucherRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<FuelDispensationReconciliationDto>> GetReconciliationsAsync(string? search, string? status, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<Result<FuelDispensationReconciliationDto>> CreateReconciliationAsync(CreateFuelDispensationReconciliationRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<ManeuverYardVoucherDto>> GetManeuverVouchersAsync(string? search, string? status, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<Result<ManeuverYardVoucherDto>> CreateManeuverVoucherAsync(CreateManeuverYardVoucherRequest request, CancellationToken cancellationToken = default);
    Task<Result<ManeuverYardVoucherDto>> AuthorizeManeuverVoucherAsync(int id, AuthorizeManeuverVoucherRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<FuelCardVoucherAuditLogDto>> GetAuditLogsAsync(string? entityType, int? entityId, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default);
}
