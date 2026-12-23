using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FreightOrderService
{
    public async Task<Result<int>> SaveFreightOrderOrDispatchWave25Async(
        FreightOrderDispatchOrderWave25Request request,
        CancellationToken cancellationToken = default)
    {
        if (!request.LoadingDateUtc.HasValue || request.LoadingDateUtc.Value == default)
            return Result<int>.Failure("Fecha carga es requerida");
        if (!request.UnloadingDateUtc.HasValue || request.UnloadingDateUtc.Value == default)
            return Result<int>.Failure("Fecha descarga es requerida");
        if (request.UnloadingDateUtc.Value <= request.LoadingDateUtc.Value)
            return Result<int>.Failure("La Fecha de Descarga debe ser mayor a la de Carga");
        if (string.IsNullOrWhiteSpace(request.TripNumber))
            return Result<int>.Failure("El No. Viaje es requerido.");
        if (string.IsNullOrWhiteSpace(request.BookingReference))
            return Result<int>.Failure("El campo Referencia Booking es requerido.");
        if (!string.IsNullOrWhiteSpace(request.Trailer2Number) && string.IsNullOrWhiteSpace(request.Trailer1Number))
            return Result<int>.Failure("Para guardar el remolque 2 primero se tiene que guardar el remolque 1 ");

        var rec = new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "FreightOrderWave25",
            ReferenceId = request.OrderFolio.Trim(),
            Folio = request.OrderFolio.Trim(),
            OperationCategory = request.OrderKind.Trim(),
            OperationSubType = $"TRIP_{request.TripNumber.Trim()}|BK_{request.BookingReference.Trim()}",
            OperationName = $"fo25_{request.OrderFolio.Trim()}.json",
            FormatTag = ".json",
            ReferencePath = $"/freight-orders/wave25/{request.OrderFolio.Trim()}",
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _dbContext.LegacyWaveOperationRecords.Add(rec);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(rec.Id);
    }
}
