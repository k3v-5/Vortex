using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.YardOperationsYms.Dtos;

namespace Vortex.Application.Features.YardOperationsYms.Services;

public interface IYardOperationsYmsService
{
    Task<Result<YardDashboardKpisDto>> GetDashboardKpisAsync(int? terminalId, CancellationToken ct = default);
    Task<Result<List<YardTerminalDto>>> GetTerminalsAsync(CancellationToken ct = default);
    Task<Result<YardTerminalDto>> GetTerminalByIdAsync(int id, CancellationToken ct = default);
    Task<Result<YardTerminalDto>> CreateTerminalAsync(CreateYardTerminalRequest request, CancellationToken ct = default);

    Task<Result<List<YardZoneBlockDto>>> GetZoneBlocksAsync(int terminalId, CancellationToken ct = default);
    Task<Result<YardZoneBlockDto>> CreateZoneBlockAsync(CreateYardZoneBlockRequest request, CancellationToken ct = default);

    Task<Result<List<YardParkingBaySlotDto>>> GetParkingBaySlotsAsync(int terminalId, int? zoneBlockId, string? occupancyStatus, CancellationToken ct = default);
    Task<Result<YardParkingBaySlotDto>> AssignBaySlotAsync(AssignBaySlotRequest request, CancellationToken ct = default);
    Task<Result<YardParkingBaySlotDto>> ReleaseBaySlotAsync(int slotId, CancellationToken ct = default);

    Task<Result<List<YardVehicleStayRecordDto>>> GetVehicleStaysAsync(int? terminalId, string? status, string? search, CancellationToken ct = default);
    Task<Result<YardVehicleStayRecordDto>> GetVehicleStayByIdAsync(int id, CancellationToken ct = default);
    Task<Result<YardVehicleStayRecordDto>> CreateVehicleEntryAsync(RegisterVehicleEntryRequest request, CancellationToken ct = default);
    Task<Result<YardVehicleStayRecordDto>> CreateVehicleExitAsync(RegisterVehicleExitRequest request, CancellationToken ct = default);

    Task<Result<List<YardInternalMoveOrderDto>>> GetInternalMoveOrdersAsync(int? terminalId, string? status, CancellationToken ct = default);
    Task<Result<YardInternalMoveOrderDto>> CreateInternalMoveOrderAsync(CreateInternalMoveOrderRequest request, CancellationToken ct = default);
    Task<Result<YardInternalMoveOrderDto>> CompleteInternalMoveOrderAsync(CompleteInternalMoveOrderRequest request, CancellationToken ct = default);

    Task<Result<List<YardManeuverVoucherDto>>> GetManeuverVouchersAsync(int? terminalId, string? status, CancellationToken ct = default);
    Task<Result<YardManeuverVoucherDto>> CreateManeuverVoucherAsync(CreateYardManeuverVoucherRequest request, CancellationToken ct = default);

    Task<Result<List<YardServiceCatalogDto>>> GetYardServiceCatalogsAsync(CancellationToken ct = default);
    Task<Result<YardServiceCatalogDto>> CreateYardServiceCatalogAsync(CreateYardServiceCatalogRequest request, CancellationToken ct = default);

    Task<Result<List<YardServiceExecutionDto>>> GetYardServiceExecutionsAsync(int? terminalId, CancellationToken ct = default);
    Task<Result<YardServiceExecutionDto>> ProcessYardServiceAsync(ExecuteYardServiceRequest request, CancellationToken ct = default);

    Task<Result<List<YardInventoryCheckRecordDto>>> GetInventoryChecksAsync(int stayRecordId, CancellationToken ct = default);
    Task<Result<YardInventoryCheckRecordDto>> CreateInventoryCheckRecordAsync(CreateInventoryCheckRecordRequest request, CancellationToken ct = default);

    Task<Result<List<YardManeuverInvoiceReconciliationDto>>> GetManeuverInvoiceReconciliationsAsync(CancellationToken ct = default);
    Task<Result<YardManeuverInvoiceReconciliationDto>> ReconcileManeuverInvoiceAsync(ReconcileManeuverInvoiceRequest request, CancellationToken ct = default);

    Task<Result<LegacyParkingServiceDto>> SaveLegacyParkingServiceAsync(SaveLegacyParkingServiceRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteLegacyParkingServiceAsync(int id, string? user, CancellationToken ct = default);

    Task<Result<YardPatioLayoutConfigLegacyDto>> GetPatioLayoutConfigLegacyAsync(int id, int? companyId, CancellationToken ct = default);
    Task<Result<YardPatioLayoutConfigLegacyDto>> SavePatioLayoutConfigLegacyAsync(SavePatioLayoutConfigLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeletePatioLayoutConfigLegacyAsync(int id, int? companyId, string? user, CancellationToken ct = default);
    Task<Result<YardPatioBlockLegacyDto>> RenamePatioBlockLegacyAsync(RenamePatioBlockLegacyRequest request, CancellationToken ct = default);
    Task<Result<YardPatioStallLegacyDto>> RenamePatioStallLegacyAsync(RenamePatioStallLegacyRequest request, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.YardVehicleMovementLegacyDto>> SaveYardVehicleMovementLegacyAsync(Vortex.Application.Dtos.SaveYardVehicleMovementLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteYardVehicleMovementLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.YardVehicleMovementLegacyDto>> GetYardVehicleMovementByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.YardVehicleMovementLegacyDto>>> GetYardVehicleMovementsLegacyAsync(int companyId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.YardPendingEntryLegacyDto>>> ListActiveYardEntriesLegacyAsync(int companyId, int? parkingTerminalId = null, int? entryId = null, string? vin = null, string? warehouseLocation = null, string? nameFilter = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.YardDepartureBatchLegacyDto>>> ListYardDeparturesLegacyAsync(int companyId, int? parkingTerminalId = null, CancellationToken ct = default);
    Task<Result<(string Message, Vortex.Application.Dtos.YardDepartureBatchLegacyDto Data)>> RegisterYardDepartureBatchLegacyAsync(int companyId, Vortex.Application.Dtos.RegisterYardDepartureBatchLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteYardDepartureBatchLegacyAsync(int companyId, int batchId, string user, CancellationToken ct = default);
}
