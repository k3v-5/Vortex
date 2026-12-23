using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;

namespace Vortex.Application.Features.YardManagement;

public partial interface IYardManagementService
{

    Task<Result<List<YardFacilityDto>>> GetAllYardsAsync(CancellationToken ct = default);
    Task<Result<YardFacilityDto>> GetYardByIdAsync(int id, CancellationToken ct = default);
    Task<Result<YardFacilityDto>> CreateYardAsync(CreateYardFacilityCommand command, CancellationToken ct = default);
    Task<Result<YardFacilityDto>> UpdateYardAsync(UpdateYardFacilityCommand command, CancellationToken ct = default);

    Task<Result<List<YardVehicleCheckInDto>>> GetCheckInsAsync(int? yardId = null, CancellationToken ct = default);
    Task<Result<YardVehicleCheckInDto>> CreateGatePassAsync(RegisterGatePassCommand command, CancellationToken ct = default);

    Task<Result<List<YardShuntMovementDto>>> GetShuntMovementsAsync(int? yardId = null, CancellationToken ct = default);
    Task<Result<YardShuntMovementDto>> CreateShuntMovementAsync(CreateShuntMovementCommand command, CancellationToken ct = default);
    Task<Result<YardShuntMovementDto>> CompleteShuntMovementAsync(CompleteShuntMovementCommand command, CancellationToken ct = default);

    Task<Result<List<YardMovementTrackingDto>>> GetMovementTrackingsAsync(int? shuntMovementId = null, CancellationToken ct = default);
    Task<Result<YardMovementTrackingDto>> CreateMovementTrackingAsync(RecordMovementTrackingCommand command, CancellationToken ct = default);

    Task<Result<List<YardParkingSlotDto>>> GetParkingSlotsAsync(int yardId, CancellationToken ct = default);
    Task<Result<YardParkingSlotDto>> AssignParkingSlotAsync(AssignParkingSlotCommand command, CancellationToken ct = default);
    Task<Result<YardParkingSlotDto>> ReleaseParkingSlotAsync(ReleaseParkingSlotCommand command, CancellationToken ct = default);

    Task<Result<List<YardDemurrageTariffDto>>> GetDemurrageTariffsAsync(int? yardId = null, CancellationToken ct = default);
    Task<Result<YardDemurrageTariffDto>> UpdateDemurrageTariffAsync(SaveYardDemurrageTariffCommand command, CancellationToken ct = default);
    Task<Result<CalculateDemurrageResultDto>> CalculateDemurrageAsync(int yardId, int customerId, string equipmentNumber, DateTime arrivalUtc, DateTime departureUtc, CancellationToken ct = default);

    Task<Result<YardManagementKpisDto>> GetKpisAsync(CancellationToken ct = default);

    Task<Result<List<Vortex.Application.Dtos.YardPatioLegacyDto>>> ListPatiosLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.YardPatioLegacyDto>> GetPatioByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<(string Message, Vortex.Application.Dtos.YardPatioLegacyDto Data)>> SavePatioLegacyAsync(Vortex.Application.Dtos.SaveYardPatioLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeletePatioLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    // Wave 7 (L1468, L1473)
    Task<Result<System.Collections.Generic.IReadOnlyList<Vortex.Application.Dtos.InspectionDamageRowWave07Dto>>> GetInspectionDamagesAndEvidencesWave07Async(int companyId, int? inspectionRecordId = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LegacyPickActionResultWave07Dto>> SaveOrDeleteInspectionDamageWave07Async(int companyId, Vortex.Application.Dtos.SaveOrDeleteInspectionDamageWave07Request request, string user = "system", CancellationToken ct = default);
}
