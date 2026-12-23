using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSavingsService
{
    public async Task<Result<int>> EnrollWorkerOrRecordContributionWave21Async(
        SavingsFundWorkerContributionWave21Request request,
        CancellationToken cancellationToken = default)
    {
        var rec = new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "SavingsContributionAbcWave21",
            ReferenceId = request.WorkerId.ToString(),
            Folio = request.PeriodFolio.Trim(),
            OperationCategory = "APORTACION_AHORRO",
            OperationSubType = request.WorkerName.Trim(),
            OperationName = $"sav_{request.WorkerId}.json",
            FormatTag = ".json",
            ReferencePath = $"/savings/wave21/{request.WorkerId}",
            Amount = request.ContributionAmount,
            Status = "APLICADA",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _context.LegacyWaveOperationRecords.Add(rec);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(rec.Id);
    }
}
