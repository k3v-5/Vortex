using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.TollAudit;

public interface ITollAuditService
{
    Task<Result<List<ElectronicTollBoothDto>>> GetAllBoothsAsync(CancellationToken ct = default);
    Task<Result<ElectronicTollBoothDto>> GetBoothByIdAsync(int id, CancellationToken ct = default);
    Task<Result<ElectronicTollBoothDto>> CreateBoothAsync(CreateTollBoothCommand command, CancellationToken ct = default);
    Task<Result<ElectronicTollBoothDto>> UpdateBoothAsync(UpdateTollBoothCommand command, CancellationToken ct = default);

    Task<Result<List<TollTagDto>>> GetAllTagsAsync(CancellationToken ct = default);
    Task<Result<TollTagDto>> CreateTagAsync(RegisterTollTagCommand command, CancellationToken ct = default);
    Task<Result<VehicleTagAssignmentDto>> AssignTagToVehicleAsync(AssignTagToVehicleCommand command, CancellationToken ct = default);
    Task<Result<List<VehicleTagAssignmentDto>>> GetVehicleTagAssignmentsAsync(int? vehicleId = null, CancellationToken ct = default);

    Task<Result<List<TollCrossingEventDto>>> ImportCrossingsAsync(ImportTollCrossingsCommand command, CancellationToken ct = default);
    Task<Result<List<TollCrossingEventDto>>> GetCrossingsAsync(TollCrossingStatus? status = null, string? economicNumber = null, CancellationToken ct = default);
    Task<Result<TollCrossingEventDto>> ReconcileCrossingAsync(ReconcileTollCrossingCommand command, CancellationToken ct = default);

    Task<Result<List<TollDiscrepancyAuditDto>>> GetDiscrepanciesAsync(TollDiscrepancyResolution? resolution = null, CancellationToken ct = default);
    Task<Result<TollDiscrepancyAuditDto>> ResolveDiscrepancyAsync(ResolveDiscrepancyCommand command, CancellationToken ct = default);

    Task<Result<List<TollConcessionaireStatementDto>>> GetStatementsAsync(CancellationToken ct = default);
    Task<Result<TollConcessionaireStatementDto>> CreateStatementAsync(CreateConcessionaireStatementCommand command, CancellationToken ct = default);
    Task<Result<TollConcessionaireStatementDto>> ReconcileStatementAsync(ReconcileStatementWithInvoiceCommand command, CancellationToken ct = default);

    Task<Result<TollAuditKpisDto>> GetKpisAsync(CancellationToken ct = default);
}
