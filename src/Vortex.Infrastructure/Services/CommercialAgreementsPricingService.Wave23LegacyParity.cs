using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<int>> SaveAllyTollOrSaleAgreementConfigWave23Async(
        AllyTollAgreementConfigWave23Request request,
        CancellationToken cancellationToken = default)
    {
        if (!request.AllyId.HasValue || request.AllyId.Value <= 0)
            return Result<int>.Failure("Es necesario seleccionar un Aliado.");
        if (!request.AgreementId.HasValue || request.AgreementId.Value <= 0)
            return Result<int>.Failure("Es necesario seleccionar un convenio.");
        if (string.IsNullOrWhiteSpace(request.TollBoothCode))
            return Result<int>.Failure("El campo caseta es obligatorio.");
        if (request.Amount <= 0m)
            return Result<int>.Failure("El importe debe ser mayor a cero.");

        var rec = new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "AllyTollAgreementConfigWave23",
            ReferenceId = $"{request.AllyId.Value}:{request.AgreementId.Value}",
            Folio = request.TollBoothCode.Trim(),
            OperationCategory = request.OperationKind.Trim(),
            OperationSubType = "CONVENIO_CASETA_ALIADO",
            OperationName = $"aliado_{request.AllyId.Value}.json",
            FormatTag = ".json",
            ReferencePath = $"/commercial/wave23/{request.AgreementId.Value}",
            Amount = request.Amount,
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
