using System.Collections.Generic;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces
{
    public interface ITollAndManeuverService
    {

        Task<Result<IReadOnlyList<TollBoothDto>>> GetTollBoothsAsync();
        Task<Result<TollBoothDto>> GetTollBoothByIdAsync(int id);
        Task<Result<TollBoothDto>> CreateTollBoothAsync(CreateTollBoothRequest request);

        Task<Result<IReadOnlyList<VehicleTollTagDto>>> GetVehicleTollTagsAsync(int? unitId = null);
        Task<Result<VehicleTollTagDto>> CreateVehicleTollTagAsync(RegisterVehicleTollTagRequest request);

        Task<Result<IReadOnlyList<TollCrossingTransactionDto>>> GetTollCrossingTransactionsAsync(int? unitId = null, string? auditStatus = null);
        Task<Result<TollCrossingTransactionDto>> CreateTollCrossingAsync(RecordTollCrossingRequest request);

        Task<Result<IReadOnlyList<LoadingUnloadingManeuverVoucherDto>>> GetManeuverVouchersAsync(string? status = null);
        Task<Result<LoadingUnloadingManeuverVoucherDto>> CreateManeuverVoucherAsync(CreateManeuverVoucherRequest request);
        Task<Result<LoadingUnloadingManeuverVoucherDto>> AuthorizeManeuverVoucherAsync(int id);

        Task<Result<IReadOnlyList<TollInvoiceReconciliationDto>>> GetTollReconciliationsAsync();
        Task<Result<TollInvoiceReconciliationDto>> ProcessTollInvoiceReconciliationAsync(RunTollInvoiceReconciliationRequest request);

        Task<Result<TollAndManeuverSummaryDto>> GetTollAndManeuverSummaryAsync();
    }
}
