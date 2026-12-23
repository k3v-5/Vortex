using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class YardManagementService
{
    public async Task<Result<int>> ManageYardServiceOrDockCatalogWave22Async(
        YardServiceAndDockCatalogWave22Request request,
        CancellationToken cancellationToken = default)
    {
        var rec = new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "YardServiceDockCatalogWave22",
            ReferenceId = request.ServiceCode.Trim(),
            Folio = request.ServiceCode.Trim(),
            OperationCategory = request.CatalogKind.Trim(),
            OperationSubType = request.ServiceName.Trim(),
            OperationName = $"yard22_{request.ServiceCode.Trim()}.json",
            FormatTag = ".json",
            ReferencePath = $"/yard-management/wave22/{request.ServiceCode.Trim()}",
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
