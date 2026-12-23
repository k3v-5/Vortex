using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class YardManagementService
{
    public Task<Result<string>> RelocateVinInYardWave13Async(
        int companyId, RelocateYardVinWave13Request request, string user = "system", CancellationToken ct = default)
        => RelocateVinInYardCoreWave13Async(_context, companyId, request, user, ct);

    public Task<Result<string>> ManageYardServiceExecutionWave13Async(
        int companyId, ManageYardServiceWave13Request request, string user = "system", CancellationToken ct = default)
        => ManageYardServiceExecutionCoreWave13Async(_context, companyId, request, user, ct);

    internal static async Task<Result<string>> RelocateVinInYardCoreWave13Async(
        VortexDbContext db, int companyId, RelocateYardVinWave13Request request, string user, CancellationToken ct)
    {
        var vin = request.Vin.Trim();
        var record = await db.YardVehicleMovementRecords
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.Vin == vin)
            .OrderByDescending(x => x.Id)
            .FirstOrDefaultAsync(ct);

        if (record == null)
        {
            record = new YardVehicleMovementRecord
            {
                CompanyId = companyId,
                ParkingTerminalId = request.ParkingTerminalId ?? 1,
                Vin = vin,
                OperationType = "REUBICACION",
                BlockName = request.NewBlockName.Trim(),
                RowName = request.NewRowName.Trim(),
                StallName = request.NewStallName.Trim(),
                Status = "UBICADO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };
            db.YardVehicleMovementRecords.Add(record);
        }
        else
        {
            record.BlockName = request.NewBlockName.Trim();
            record.RowName = request.NewRowName.Trim();
            record.StallName = request.NewStallName.Trim();
            record.OperationType = "REUBICACION";
            record.UpdatedAtUtc = DateTime.UtcNow;
            record.UpdatedBy = user;
        }

        await db.SaveChangesAsync(ct);
        return Result<string>.Success($"VIN {vin} reubicado en {record.BlockName}-{record.RowName}-{record.StallName}.");
    }

    internal static async Task<Result<string>> ManageYardServiceExecutionCoreWave13Async(
        VortexDbContext db, int companyId, ManageYardServiceWave13Request request, string user, CancellationToken ct)
    {
        if (request.IsDelete)
        {
            if (!request.ExecutionId.HasValue || request.ExecutionId.Value <= 0)
                return Result<string>.Failure("ExecutionId es requerido para eliminar servicio de patio.", "YARD_SERVICE_ID_REQUIRED");

            var existing = await db.YardServiceExecutions
                .FirstOrDefaultAsync(x => x.Id == request.ExecutionId.Value && x.CompanyId == companyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<string>.Failure("Servicio de patio no encontrado.", "YARD_SERVICE_NOT_FOUND");

            existing.IsDeleted = true;
            existing.DeletedAtUtc = DateTime.UtcNow;
            existing.DeletedBy = user;
            await db.SaveChangesAsync(ct);
            return Result<string>.Success($"Servicio de patio {existing.Id} eliminado.");
        }

        var exec = new YardServiceExecution
        {
            CompanyId = companyId,
            TerminalId = request.TerminalId > 0 ? request.TerminalId : 1,
            ServiceCatalogId = 1,
            ServiceCode = request.ServiceCode.Trim(),
            ServiceName = request.ServiceName.Trim(),
            TargetVehicleEconomicNumber = request.TargetVehicleEconomicNumber.Trim(),
            Quantity = request.Quantity > 0m ? request.Quantity : 1m,
            UnitPrice = request.UnitPrice,
            TotalCost = decimal.Round((request.Quantity > 0m ? request.Quantity : 1m) * request.UnitPrice, 2),
            PerformedByOperatorName = request.PerformedByOperatorName?.Trim() ?? user,
            ExecutionDateUtc = DateTime.UtcNow,
            Status = "REGISTRADO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };
        db.YardServiceExecutions.Add(exec);
        await db.SaveChangesAsync(ct);

        if (!string.IsNullOrWhiteSpace(request.EvidenceFileName))
        {
            db.DigitalAttachmentRecords.Add(new DigitalAttachmentRecord
            {
                CompanyId = companyId,
                EntityType = "SERVICIO_PATIO",
                EntityId = exec.Id.ToString(),
                Folio = $"YP-{exec.Id}",
                DocumentCategory = "EvidenciaPatio",
                DocumentTypeName = "EVIDENCIA_PATIO",
                FileName = request.EvidenceFileName.Trim(),
                FileExtension = System.IO.Path.GetExtension(request.EvidenceFileName.Trim()),
                FilePath = $"/attachments/yard/{exec.Id}/{request.EvidenceFileName.Trim()}",
                ValidationStatus = "Validado",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            });
            await db.SaveChangesAsync(ct);
        }

        return Result<string>.Success($"Servicio de patio {exec.Id} registrado ({exec.TotalCost:0.00}).");
    }
}
