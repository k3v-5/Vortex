using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces
{
    public interface IBulkFuelStorageService
    {

        Task<PagedResult<BulkFuelStorageTankDto>> GetTanksPagedAsync(BulkFuelFilterDto filter, CancellationToken cancellationToken = default);
        Task<BulkFuelStorageTankDto?> GetTankByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<BulkFuelStorageTankDto> CreateTankAsync(CreateBulkFuelStorageTankRequest request, CancellationToken cancellationToken = default);
        Task<BulkFuelStorageTankDto> SyncTankVeederRootProbeAsync(int tankId, decimal newPhysicalVolumeLiters, decimal temperatureCelsius, decimal waterLevelMm, CancellationToken cancellationToken = default);

        Task<PagedResult<BulkFuelReceptionDto>> GetReceptionsPagedAsync(BulkFuelFilterDto filter, CancellationToken cancellationToken = default);
        Task<BulkFuelReceptionDto?> GetReceptionByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<BulkFuelReceptionDto> CreateReceptionAsync(CreateBulkFuelReceptionRequest request, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<FuelDispensaryPumpDto>> GetDispensaryPumpsAsync(int? tankId = null, CancellationToken cancellationToken = default);
        Task<FuelDispensaryPumpDto?> GetDispensaryPumpByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<FuelDispensaryPumpDto> CreateDispensaryPumpAsync(CreateFuelDispensaryPumpRequest request, CancellationToken cancellationToken = default);
        Task<FuelDispensaryPumpDto> CalibrateDispensaryPumpAsync(CalibrateDispensaryPumpRequest request, CancellationToken cancellationToken = default);

        Task<PagedResult<YardFuelDispensationDto>> GetDispensationsPagedAsync(BulkFuelFilterDto filter, CancellationToken cancellationToken = default);
        Task<YardFuelDispensationDto> CreateDispensationAsync(CreateYardFuelDispensationRequest request, CancellationToken cancellationToken = default);

        Task<PagedResult<BulkFuelTransferDto>> GetTransfersPagedAsync(BulkFuelFilterDto filter, CancellationToken cancellationToken = default);
        Task<BulkFuelTransferDto> CreateTransferAsync(CreateBulkFuelTransferRequest request, CancellationToken cancellationToken = default);
        Task<BulkFuelTransferDto> ConfirmTransferAsync(ConfirmBulkFuelTransferRequest request, CancellationToken cancellationToken = default);
        Task<BulkFuelTransferDto> RejectTransferAsync(RejectBulkFuelTransferRequest request, CancellationToken cancellationToken = default);

        Task<PagedResult<VeederRootAnnex30ReconciliationDto>> GetReconciliationsPagedAsync(BulkFuelFilterDto filter, CancellationToken cancellationToken = default);
        Task<VeederRootAnnex30ReconciliationDto> ExecuteAnnex30ReconciliationAsync(ExecuteAnnex30ReconciliationRequest request, CancellationToken cancellationToken = default);

        Task<BulkFuelStorageKpisDto> GetKpisSummaryAsync(CancellationToken cancellationToken = default);
    }
}
