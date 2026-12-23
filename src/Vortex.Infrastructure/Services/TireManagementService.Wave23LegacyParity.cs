using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TireManagementService
{
    public async Task<Result<string>> ManageTireEntryConditionOrDamageWave23Async(
        TireEntryConditionDamageWave23Request request,
        CancellationToken cancellationToken = default)
    {
        if (string.Equals(request.ActionType, "DELETE", StringComparison.OrdinalIgnoreCase))
        {
            if (!request.SelectedRecordId.HasValue || request.SelectedRecordId.Value <= 0)
            {
                return Result<string>.Failure("Debe seleccionar un registro para poder eliminarlo");
            }

            var existing = await _context.TireConditionCatalogRecords
                .FirstOrDefaultAsync(c => c.CompanyId == request.CompanyId
                    && c.Id == request.SelectedRecordId.Value
                    && !c.IsDeleted, cancellationToken);
            if (existing is null)
            {
                return Result<string>.Failure($"Condicion {request.SelectedRecordId.Value} no encontrada.");
            }

            existing.IsDeleted = true;
            existing.DeletedAtUtc = DateTime.UtcNow;
            existing.DeletedBy = "system";
            await _context.SaveChangesAsync(cancellationToken);
            return Result<string>.Success("Registro eliminado correctamente.");
        }

        _context.TireConditionCatalogRecords.Add(new TireConditionCatalogRecord
        {
            CompanyId = request.CompanyId,
            ConditionCode = request.ConditionCode.Trim(),
            ConditionName = request.ConditionName.Trim(),
            IsActive = true,
            CreatedBy = "system",
            IsDeleted = false
        });

        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("La condición de entrada se agregó correcamente");
    }
}
