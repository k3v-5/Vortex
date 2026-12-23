using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class AssignmentOrderService
{
    public async Task<Result<string>> SaveEmptyTripOrTollCategoryWave22Async(
        EmptyTripTollYieldCategoryWave22Request request,
        CancellationToken cancellationToken = default)
    {
        var rec = new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "FleetCatalogAbcWave22",
            ReferenceId = request.Code.Trim(),
            Folio = request.Code.Trim(),
            OperationCategory = request.CatalogKind.Trim(),
            OperationSubType = request.Description.Trim(),
            OperationName = $"flt_{request.Code.Trim()}.json",
            FormatTag = ".json",
            ReferencePath = $"/fleet/wave22/{request.Code.Trim()}",
            Amount = request.TargetRate ?? 0m,
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _context.LegacyWaveOperationRecords.Add(rec);
        await _context.SaveChangesAsync(cancellationToken);

        return string.Equals(request.CatalogKind, "EMPTY_TRIP", StringComparison.OrdinalIgnoreCase)
            ? Result<string>.Success($"Bitacora Guardada. {rec.Id}")
            : Result<string>.Success($"Catalogo flota {request.Code.Trim()} guardado.");
    }
}
