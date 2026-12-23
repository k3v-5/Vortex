using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class AssignmentOrderService
{
    public async Task<Result<int>> ManageTripConceptDollyOrUnitStatusWave23Async(
        FleetTripConceptsDollyStatusWave23Request request,
        CancellationToken cancellationToken = default)
    {
        var rec = new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "FleetCatalogAbcWave23",
            ReferenceId = request.Code.Trim(),
            Folio = request.Code.Trim(),
            OperationCategory = request.CatalogKind.Trim(),
            OperationSubType = request.Description.Trim(),
            OperationName = $"flt23_{request.Code.Trim()}.json",
            FormatTag = ".json",
            ReferencePath = $"/assignment-orders/wave23/{request.Code.Trim()}",
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _context.LegacyWaveOperationRecords.Add(rec);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(rec.Id);
    }
}
