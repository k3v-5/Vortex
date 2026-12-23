using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService
{
    public async Task<Result<int>> SavePreTripInspectionOrPartsInvoiceWave26Async(
        WorkshopPreTripInspectionPartsWave26Request request,
        CancellationToken cancellationToken = default)
    {
        if (request.IsPreTripInspection && request.InspectionActivityCount <= 0)
            return Result<int>.Failure("No se creo la orden de mtto ya que no existen actividades de inspección");

        if (request.IsPartInvoiceAssociation)
        {
            if (!request.RequestedQuantity.HasValue)
                return Result<int>.Failure("La cantidad no debe estar vacia.");
            if (request.RequestedQuantity.Value <= 0m)
                return Result<int>.Failure("La cantidad debe ser mayor a cero.");
            if (request.AvailableStock.HasValue && request.RequestedQuantity.Value > request.AvailableStock.Value)
                return Result<int>.Failure("La cantidad debe ser menor o igual a la existencia.");
        }

        var rec = new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "WorkshopInspectionAndPartsWave26",
            ReferenceId = request.Folio.Trim(),
            Folio = request.Folio.Trim(),
            OperationCategory = request.ModuleKind.Trim(),
            OperationSubType = $"UNIT_{request.UnitId}",
            OperationName = $"wk26_{request.Folio.Trim()}.json",
            FormatTag = ".json",
            ReferencePath = $"/workshop/wave26/{request.Folio.Trim()}",
            Amount = request.RequestedQuantity ?? 0m,
            Status = "REGISTRADO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _dbContext.LegacyWaveOperationRecords.Add(rec);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(rec.Id);
    }
}
