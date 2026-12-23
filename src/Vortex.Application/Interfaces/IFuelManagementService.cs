using System.Collections.Generic;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;

namespace Vortex.Application.Interfaces
{
    public interface IFuelManagementService
    {

        Task<Result<IReadOnlyList<FuelStorageTankDto>>> GetStorageTanksAsync();
        Task<Result<FuelStorageTankDto>> GetStorageTankByIdAsync(int id);
        Task<Result<FuelStorageTankDto>> CreateStorageTankAsync(CreateFuelStorageTankRequest request);
        Task<Result<FuelStorageTankDto>> UpdateTankTelemetryAsync(int id, UpdateTankTelemetryRequest request);

        Task<Result<IReadOnlyList<YardTankRefillDto>>> GetTankRefillsAsync();
        Task<Result<YardTankRefillDto>> CreateTankRefillAsync(CreateYardTankRefillRequest request);

        Task<Result<FuelDispenserTransactionDto>> DispenseFuelTransactionAsync(DispenseFuelTransactionRequest request);
        Task<Result<IReadOnlyList<FuelDispenserTransactionDto>>> GetDispenserTransactionsAsync(int? unitId = null);

        Task<Result<IReadOnlyList<RouteFuelVoucherDto>>> GetRouteVouchersAsync(string? status = null);
        Task<Result<RouteFuelVoucherDto>> CreateRouteVoucherAsync(CreateRouteFuelVoucherRequest request);
        Task<Result<RouteFuelVoucherDto>> ConfirmRouteVoucherAsync(int id, ConfirmRouteFuelVoucherRequest request);

        Task<Result<IReadOnlyList<FuelInvoiceReconciliationDto>>> GetFuelReconciliationsAsync();
        Task<Result<FuelInvoiceReconciliationDto>> ProcessFuelReconciliationAsync(RunFuelReconciliationRequest request);

        Task<Result<FuelManagementSummaryDto>> GetFuelManagementSummaryAsync();

        Task<Result<decimal>> GetTankCurrentVolumeLitersAsync(int tankId);
        Task<Result<AutoconsumoLoadResultDto>> SaveAutoconsumoLoadAsync(SaveAutoconsumoLoadRequest request);
        Task<Result<string>> DeleteAutoconsumoLoadAsync(int refillId, string user);
        Task<Result<AutoconsumoLoadResultDto>> SendAutoconsumoToAccountsPayableAsync(int refillId, int? vendorInvoiceId, string? invoiceFolio, string user);
    }
}
