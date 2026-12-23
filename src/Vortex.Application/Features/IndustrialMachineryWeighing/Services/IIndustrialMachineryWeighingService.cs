using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.IndustrialMachineryWeighing.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.IndustrialMachineryWeighing.Services;

public interface IIndustrialMachineryWeighingService
{

    Task<Result<WeighingScaleTicketDto>> CreateWeighingTicketAsync(CreateWeighingScaleTicketRequest request, CancellationToken cancellationToken = default);
    Task<Result<WeighingScaleTicketDto>> GetWeighingTicketByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<WeighingScaleTicketDto>>> GetRecentWeighingTicketsAsync(int limit = 50, CancellationToken cancellationToken = default);

    Task<Result<MaterialCollectionOrderDto>> CreateCollectionOrderAsync(CreateMaterialCollectionOrderRequest request, CancellationToken cancellationToken = default);
    Task<Result<MaterialCollectionOrderDto>> GetCollectionOrderByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<MaterialCollectionOrderDto>>> GetPendingCollectionsAsync(CancellationToken cancellationToken = default);
    Task<Result<bool>> CreateCollectionItemManifestAsync(int collectionOrderId, CreateCollectionItemRequest request, CancellationToken cancellationToken = default);

    Task<Result<IndustrialMachineryUnitDto>> CreateMachineryUnitAsync(RegisterMachineryUnitRequest request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<IndustrialMachineryUnitDto>>> GetMachineryUnitsAsync(string? status = null, CancellationToken cancellationToken = default);
    Task<Result<MachineryWorkOrderTaskDto>> LogMachineryTaskAsync(LogMachineryWorkTaskRequest request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<MachineryWorkOrderTaskDto>>> GetMachineryTasksAsync(int? machineryUnitId = null, CancellationToken cancellationToken = default);

    Task<Result<FerryCrossingTransitRecordDto>> CreateFerryCrossingAsync(RegisterFerryCrossingRequest request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<FerryCrossingTransitRecordDto>>> GetFerryCrossingsAsync(CancellationToken cancellationToken = default);

    Task<Result<SanitaryLandfillHaulageUnitDto>> CreateLandfillUnitAsync(RegisterLandfillUnitRequest request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<SanitaryLandfillHaulageUnitDto>>> GetLandfillUnitsAsync(CancellationToken cancellationToken = default);

    Task<Result<CofeprisSanitaryRegulatoryProfileDto>> SetCofeprisProfileAsync(SetCofeprisProfileRequest request, CancellationToken cancellationToken = default);
    Task<Result<CofeprisSanitaryRegulatoryProfileDto>> GetCofeprisProfileByOrderIdAsync(int shippingOrderId, CancellationToken cancellationToken = default);
    Task<Result<SpecializedTankerOrderDto>> AssignSpecializedTankerAsync(AssignSpecializedTankerRequest request, CancellationToken cancellationToken = default);

    Task<Result<MachineryOperationBeneficiaryTypeDto>> CreateBeneficiaryTypeAsync(CreateBeneficiaryTypeRequest request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<MachineryOperationBeneficiaryTypeDto>>> GetBeneficiaryTypesAsync(CancellationToken cancellationToken = default);

    Task<Result<IndustrialMachineryKpiSummaryDto>> GetKpiSummaryAsync(CancellationToken cancellationToken = default);

    // Wave 2 (L1146 brwReporteSeguimientoMaquinaria.aspx)
    Task<Result<Vortex.Application.Features.IndustrialMachineryWeighing.Dtos.MachineryTrackingReportWave02Dto>> QueryMachineryTrackingReportWave02Async(int companyId, string? orderFolio = null, string? unitCode = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Features.IndustrialMachineryWeighing.Dtos.MachineryTrackingTaskItemWave02Dto>> SaveMachineryDayTaskWave02Async(int companyId, Vortex.Application.Features.IndustrialMachineryWeighing.Dtos.SaveMachineryDayTaskWave02Request request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteMachineryDayTaskWave02Async(int companyId, int taskId, string? performedBy = null, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Features.IndustrialMachineryWeighing.Dtos.MachineryOperationalCloseWave02Response>> CloseMachineryOrderOperationallyWave02Async(int companyId, Vortex.Application.Features.IndustrialMachineryWeighing.Dtos.MachineryOperationalCloseWave02Request request, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Features.IndustrialMachineryWeighing.Dtos.ReopenMachineryOrderWave02Response>> ReopenMachineryOrderWave02Async(int companyId, Vortex.Application.Features.IndustrialMachineryWeighing.Dtos.ReopenMachineryOrderWave02Request request, CancellationToken cancellationToken = default);
}
