using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.YardOperationsYms.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class YardOperationsYmsService
{
    public async Task<Result<List<YardVehicleStayRecordDto>>> GetVehicleStaysAsync(int? terminalId, string? status, string? search, CancellationToken ct = default)
    {
        var companyId = _dbContext.CurrentCompanyId != 0 ? _dbContext.CurrentCompanyId : 1;

        var policy = _tenantPolicyProvider.GetPolicy<IYardYmsPolicy>(companyId);

        var query = _dbContext.YardVehicleStayRecords
            .Include(s => s.Terminal)
            .Where(s => s.CompanyId == companyId);

        if (terminalId.HasValue && terminalId.Value > 0)
            query = query.Where(s => s.TerminalId == terminalId.Value);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(s => s.Status == status);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(s => s.EconomicNumber.ToLower().Contains(term) ||
                                     s.StayFolio.ToLower().Contains(term) ||
                                     s.OperatorName.ToLower().Contains(term) ||
                                     s.LicensePlates.ToLower().Contains(term));
        }

        var stays = await query.OrderByDescending(s => s.EntryTimeUtc).ToListAsync(ct);

        var dtos = stays.Select(s =>
        {
            var endUtc = s.ExitTimeUtc ?? DateTime.UtcNow;
            var dwellHours = Math.Round((decimal)(endUtc - s.EntryTimeUtc).TotalHours, 1);
            var estimatedCost = policy.CalculateStayCost(s.EntryTimeUtc, s.ExitTimeUtc, policy.StandardFreeStayHours, policy.HourlyDemurrageStayRate);

            return new YardVehicleStayRecordDto(
                s.Id,
                s.CompanyId,
                s.TerminalId,
                s.Terminal?.Name ?? "Terminal",
                s.StayFolio,
                s.VehicleType,
                s.EconomicNumber,
                s.LicensePlates,
                s.Vin,
                s.OperatorName,
                s.CarrierName,
                s.EntryReason,
                s.AssignedSlotId,
                s.AssignedSlotNumber ?? string.Empty,
                s.EntryTimeUtc,
                s.ExitTimeUtc,
                s.SecuritySealNumberIn ?? string.Empty,
                s.SecuritySealNumberOut,
                s.FuelLevelPercentageIn,
                s.FuelLevelPercentageOut,
                s.OdometerReadingIn,
                s.OdometerReadingOut,
                s.HasCipatInspection,
                s.Status,
                s.Remarks ?? string.Empty,
                dwellHours,
                estimatedCost
            );
        }).ToList();

        return Result<List<YardVehicleStayRecordDto>>.Success(dtos);
    }

    public async Task<Result<YardVehicleStayRecordDto>> GetVehicleStayByIdAsync(int id, CancellationToken ct = default)
    {
        var companyId = _dbContext.CurrentCompanyId != 0 ? _dbContext.CurrentCompanyId : 1;

        var policy = _tenantPolicyProvider.GetPolicy<IYardYmsPolicy>(companyId);

        var s = await _dbContext.YardVehicleStayRecords
            .Include(x => x.Terminal)
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, ct);

        if (s == null)
            return Result<YardVehicleStayRecordDto>.Failure($"Estancia con ID {id} no encontrada.");

        var endUtc = s.ExitTimeUtc ?? DateTime.UtcNow;
        var dwellHours = Math.Round((decimal)(endUtc - s.EntryTimeUtc).TotalHours, 1);
        var estimatedCost = policy.CalculateStayCost(s.EntryTimeUtc, s.ExitTimeUtc, policy.StandardFreeStayHours, policy.HourlyDemurrageStayRate);

        var dto = new YardVehicleStayRecordDto(
            s.Id,
            s.CompanyId,
            s.TerminalId,
            s.Terminal?.Name ?? "Terminal",
            s.StayFolio,
            s.VehicleType,
            s.EconomicNumber,
            s.LicensePlates,
            s.Vin,
            s.OperatorName,
            s.CarrierName,
            s.EntryReason,
            s.AssignedSlotId,
            s.AssignedSlotNumber ?? string.Empty,
            s.EntryTimeUtc,
            s.ExitTimeUtc,
            s.SecuritySealNumberIn ?? string.Empty,
            s.SecuritySealNumberOut,
            s.FuelLevelPercentageIn,
            s.FuelLevelPercentageOut,
            s.OdometerReadingIn,
            s.OdometerReadingOut,
            s.HasCipatInspection,
            s.Status,
            s.Remarks ?? string.Empty,
            dwellHours,
            estimatedCost
        );

        return Result<YardVehicleStayRecordDto>.Success(dto);
    }

    public async Task<Result<YardVehicleStayRecordDto>> CreateVehicleEntryAsync(RegisterVehicleEntryRequest request, CancellationToken ct = default)
    {
        var companyId = _dbContext.CurrentCompanyId != 0 ? _dbContext.CurrentCompanyId : 1;

        var folioCount = await _dbContext.YardVehicleStayRecords.CountAsync(s => s.CompanyId == companyId, ct) + 1;
        var stayFolio = $"YST-{DateTime.UtcNow:yyyy}-{folioCount:D4}";

        string slotNumber = string.Empty;
        if (request.AssignedSlotId.HasValue && request.AssignedSlotId.Value > 0)
        {
            var slot = await _dbContext.YardParkingBaySlots.FirstOrDefaultAsync(s => s.Id == request.AssignedSlotId.Value && s.CompanyId == companyId, ct);
            if (slot != null)
            {
                slotNumber = slot.SlotNumber;
                slot.OccupancyStatus = "OCCUPIED";
                slot.CurrentVehicleEconomicNumber = request.EconomicNumber;
                slot.CurrentVehicleVin = request.Vin;
                slot.OccupiedSinceUtc = DateTime.UtcNow;
            }
        }

        var stay = new YardVehicleStayRecord
        {
            CompanyId = companyId,
            TerminalId = request.TerminalId,
            StayFolio = stayFolio,
            VehicleType = request.VehicleType,
            EconomicNumber = request.EconomicNumber,
            LicensePlates = request.LicensePlates,
            Vin = request.Vin ?? string.Empty,
            OperatorName = request.OperatorName,
            CarrierName = request.CarrierName,
            EntryReason = request.EntryReason,
            AssignedSlotId = request.AssignedSlotId,
            AssignedSlotNumber = slotNumber,
            EntryTimeUtc = DateTime.UtcNow,
            SecuritySealNumberIn = request.SecuritySealNumberIn,
            FuelLevelPercentageIn = request.FuelLevelPercentageIn,
            OdometerReadingIn = request.OdometerReadingIn,
            HasCipatInspection = false,
            Status = "IN_YARD",
            Remarks = request.Remarks,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "API_USER"
        };

        _dbContext.YardVehicleStayRecords.Add(stay);
        await _dbContext.SaveChangesAsync(ct);

        return await GetVehicleStayByIdAsync(stay.Id, ct);
    }

    public async Task<Result<YardVehicleStayRecordDto>> CreateVehicleExitAsync(RegisterVehicleExitRequest request, CancellationToken ct = default)
    {
        var companyId = _dbContext.CurrentCompanyId != 0 ? _dbContext.CurrentCompanyId : 1;

        var stay = await _dbContext.YardVehicleStayRecords.FirstOrDefaultAsync(s => s.Id == request.StayRecordId && s.CompanyId == companyId, ct);
        if (stay == null)
            return Result<YardVehicleStayRecordDto>.Failure($"Estancia con ID {request.StayRecordId} no encontrada.");

        if (stay.Status == "DEPARTED")
            return Result<YardVehicleStayRecordDto>.Failure("La unidad ya ha sido registrada con salida de patio anteriormente.");

        stay.SecuritySealNumberOut = request.SecuritySealNumberOut;
        stay.FuelLevelPercentageOut = request.FuelLevelPercentageOut;
        stay.OdometerReadingOut = request.OdometerReadingOut;

        var policy = _tenantPolicyProvider.GetPolicy<IYardYmsPolicy>(companyId);
        if (!policy.CanAuthorizeVehicleExit(stay, out var validationError))
        {
            return Result<YardVehicleStayRecordDto>.Failure($"Salida rechazada por política de patio: {validationError}");
        }

        stay.ExitTimeUtc = DateTime.UtcNow;
        stay.Status = "DEPARTED";
        stay.Remarks = string.IsNullOrWhiteSpace(request.Remarks) ? stay.Remarks : $"{stay.Remarks} | Salida: {request.Remarks}";
        stay.UpdatedAtUtc = DateTime.UtcNow;
        stay.UpdatedBy = "API_USER";

        if (stay.AssignedSlotId.HasValue)
        {
            var slot = await _dbContext.YardParkingBaySlots.FirstOrDefaultAsync(s => s.Id == stay.AssignedSlotId.Value && s.CompanyId == companyId, ct);
            if (slot != null && slot.OccupancyStatus == "OCCUPIED")
            {
                slot.OccupancyStatus = "AVAILABLE";
                slot.CurrentVehicleEconomicNumber = null;
                slot.CurrentVehicleVin = null;
                slot.OccupiedSinceUtc = null;
            }
        }

        await _dbContext.SaveChangesAsync(ct);

        return await GetVehicleStayByIdAsync(stay.Id, ct);
    }
}
