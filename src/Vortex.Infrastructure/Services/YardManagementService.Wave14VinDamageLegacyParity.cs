using System;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class YardManagementService
{
    public Task<Result<string>> RegisterYardVinOrDamageWave14Async(
        int companyId, RegisterYardVinDamageWave14Request request, string user = "system", CancellationToken ct = default)
        => RegisterYardVinOrDamageCoreWave14Async(_context, companyId, request, user, ct);

    internal static async Task<Result<string>> RegisterYardVinOrDamageCoreWave14Async(
        VortexDbContext db, int companyId, RegisterYardVinDamageWave14Request request, string user, CancellationToken ct)
    {
        var record = new YardVehicleMovementRecord
        {
            CompanyId = companyId,
            ParkingTerminalId = request.ParkingTerminalId > 0 ? request.ParkingTerminalId : 1,
            Vin = request.Vin.Trim().ToUpperInvariant(),
            TruckEconomicNumber = request.EconomicNumber?.Trim() ?? string.Empty,
            OperationType = request.HasDamage ? "REGISTRO_DANOS" : "INGRESO_VIN",
            WarehouseLocation = request.DamageNotes?.Trim() ?? string.Empty,
            Status = request.HasDamage ? "CON_DANOS" : "SIN_DANOS",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };
        db.YardVehicleMovementRecords.Add(record);
        await db.SaveChangesAsync(ct);

        return Result<string>.Success($"VIN {record.Vin} registrado en patio ({record.Status}).");
    }
}
