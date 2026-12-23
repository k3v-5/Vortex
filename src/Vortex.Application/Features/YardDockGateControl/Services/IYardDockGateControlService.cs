using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.YardDockGateControl.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.YardDockGateControl.Services;

public interface IYardDockGateControlService
{

    Task<Result<YardLocationDto>> CreateYardLocationAsync(CreateYardLocationPayload payload, CancellationToken ct = default);
    Task<Result<List<YardLocationDto>>> GetYardLocationsAsync(CancellationToken ct = default);
    Task<Result<DockBayDto>> ConfigureDockBayAsync(ConfigureDockBayPayload payload, CancellationToken ct = default);
    Task<Result<List<DockBayDto>>> GetDockBaysAsync(int yardLocationId, CancellationToken ct = default);

    Task<Result<GateAccessLogDto>> CreateGateAccessAsync(RegisterGateAccessPayload payload, CancellationToken ct = default);
    Task<Result<List<GateAccessLogDto>>> GetGateAccessLogsAsync(int? yardLocationId = null, int limit = 50, CancellationToken ct = default);

    Task<Result<SecuritySealInspectionDto>> CreateSecuritySealInspectionAsync(RegisterSecuritySealInspectionPayload payload, CancellationToken ct = default);
    Task<Result<SecuritySealInspectionDto>> AuditSecuritySealByMesaControlAsync(int sealInspectionId, string auditorName, string? notes, CancellationToken ct = default);
    Task<Result<List<SecuritySealInspectionDto>>> GetSecuritySealInspectionsAsync(int? gateAccessLogId = null, CancellationToken ct = default);

    Task<Result<YardManeuverDto>> CreateYardManeuverAsync(CreateYardManeuverPayload payload, CancellationToken ct = default);
    Task<Result<YardManeuverDto>> UpdateManeuverStatusAsync(UpdateManeuverStatusPayload payload, CancellationToken ct = default);
    Task<Result<List<YardManeuverDto>>> GetYardManeuversAsync(int? yardLocationId = null, CancellationToken ct = default);

    Task<Result<DockDemurrageDto>> CreateDockDemurrageAsync(RecordDockDemurragePayload payload, CancellationToken ct = default);
    Task<Result<List<DockDemurrageDto>>> GetDockDemurrageRecordsAsync(int? yardDockBayId = null, CancellationToken ct = default);

    Task<Result<EquipmentToolInspectionDto>> CreateEquipmentToolInspectionAsync(RegisterEquipmentToolInspectionPayload payload, CancellationToken ct = default);
    Task<Result<List<EquipmentToolInspectionDto>>> GetEquipmentToolInspectionsAsync(string? unitEconomicNumber = null, CancellationToken ct = default);

    Task<Result<YardControlSummaryDto>> GetYardControlSummaryAsync(int? yardLocationId = null, CancellationToken ct = default);
}
