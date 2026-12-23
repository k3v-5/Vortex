using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services
{
    public partial class BulkFuelStorageService
    {
        public async Task<IReadOnlyList<FuelDispensaryPumpDto>> GetDispensaryPumpsAsync(int? tankId = null, CancellationToken cancellationToken = default)
        {
            var query = _context.FuelDispensaryPumps.AsNoTracking();
            if (tankId.HasValue && tankId.Value > 0)
                query = query.Where(p => p.StorageTankId == tankId.Value);

            return await query
                .OrderBy(p => p.DispensaryCode)
                .Select(p => MapToPumpDto(p))
                .ToListAsync(cancellationToken);
        }

        public async Task<FuelDispensaryPumpDto?> GetDispensaryPumpByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var pump = await _context.FuelDispensaryPumps.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
            return pump != null ? MapToPumpDto(pump) : null;
        }

        public async Task<FuelDispensaryPumpDto> CreateDispensaryPumpAsync(CreateFuelDispensaryPumpRequest request, CancellationToken cancellationToken = default)
        {
            await _createPumpValidator.ValidateAndThrowAsync(request, cancellationToken);
            int companyId = GetCurrentCompanyId();

            var tank = await _context.BulkFuelStorageTanks.FirstOrDefaultAsync(t => t.Id == request.StorageTankId, cancellationToken)
                ?? throw new KeyNotFoundException($"Tanque de almacenamiento con ID {request.StorageTankId} no encontrado.");

            var pump = new FuelDispensaryPump
            {
                CompanyId = companyId,
                StorageTankId = tank.Id,
                TankCode = tank.TankCode,
                DispensaryCode = request.DispensaryCode.Trim().ToUpperInvariant(),
                DispensaryName = request.DispensaryName.Trim(),
                BrandModel = request.BrandModel.Trim(),
                PumpSerialNumber = request.PumpSerialNumber.Trim(),
                CurrentMechanicalTotalizerLiters = request.InitialMechanicalTotalizerLiters,
                CurrentElectronicTotalizerLiters = request.InitialElectronicTotalizerLiters,
                FlowRateLitersPerMinute = request.FlowRateLitersPerMinute > 0 ? request.FlowRateLitersPerMinute : 90.0m,
                LastProverCalibrationDateUtc = DateTime.UtcNow,
                CalibrationCertificateFolio = request.CalibrationCertificateFolio.Trim(),
                VolumetricErrorPercentage = request.VolumetricErrorPercentage,
                CalibrationLeadSealFolio = request.CalibrationLeadSealFolio.Trim(),
                IsNom005Certified = true,
                IsActive = true
            };

            _context.FuelDispensaryPumps.Add(pump);
            await _context.SaveChangesAsync(cancellationToken);

            return MapToPumpDto(pump);
        }

        public async Task<FuelDispensaryPumpDto> CalibrateDispensaryPumpAsync(CalibrateDispensaryPumpRequest request, CancellationToken cancellationToken = default)
        {
            await _calibratePumpValidator.ValidateAndThrowAsync(request, cancellationToken);

            var pump = await _context.FuelDispensaryPumps.FirstOrDefaultAsync(p => p.Id == request.DispensaryPumpId, cancellationToken)
                ?? throw new KeyNotFoundException($"Dispensario con ID {request.DispensaryPumpId} no encontrado.");

            pump.CurrentMechanicalTotalizerLiters = request.MechanicalTotalizerReading;
            pump.CurrentElectronicTotalizerLiters = request.ElectronicTotalizerReading;
            pump.VolumetricErrorPercentage = request.ProverMeasuredErrorPercentage;
            pump.CalibrationCertificateFolio = request.CalibrationCertificateFolio.Trim();
            pump.CalibrationLeadSealFolio = request.NewLeadSealFolio.Trim();
            pump.LastProverCalibrationDateUtc = DateTime.UtcNow;
            pump.IsNom005Certified = Math.Abs(request.ProverMeasuredErrorPercentage) <= 0.20m;
            pump.UpdatedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
            return MapToPumpDto(pump);
        }

        public async Task<PagedResult<YardFuelDispensationDto>> GetDispensationsPagedAsync(BulkFuelFilterDto filter, CancellationToken cancellationToken = default)
        {
            var query = _context.YardFuelDispensations.AsNoTracking();

            if (filter.DateFrom.HasValue)
                query = query.Where(d => d.DispensationDateUtc >= filter.DateFrom.Value);

            if (filter.DateTo.HasValue)
                query = query.Where(d => d.DispensationDateUtc <= filter.DateTo.Value);

            int totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderByDescending(d => d.DispensationDateUtc)
                .Skip((filter.PageIndex - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(d => MapToDispensationDto(d))
                .ToListAsync(cancellationToken);

            return new PagedResult<YardFuelDispensationDto>(items, totalCount, filter.PageIndex, filter.PageSize);
        }

        public async Task<YardFuelDispensationDto> CreateDispensationAsync(CreateYardFuelDispensationRequest request, CancellationToken cancellationToken = default)
        {
            await _createDispensationValidator.ValidateAndThrowAsync(request, cancellationToken);
            int companyId = GetCurrentCompanyId();

            var tank = await _context.BulkFuelStorageTanks.FirstOrDefaultAsync(t => t.Id == request.StorageTankId, cancellationToken)
                ?? throw new KeyNotFoundException($"Tanque de almacenamiento {request.StorageTankId} no encontrado.");

            var pump = await _context.FuelDispensaryPumps.FirstOrDefaultAsync(p => p.Id == request.DispensaryPumpId, cancellationToken)
                ?? throw new KeyNotFoundException($"Dispensario {request.DispensaryPumpId} no encontrado.");

            if (tank.CurrentVolumeLiters < request.LitersToDispense)
                throw new InvalidOperationException($"El tanque {tank.TankCode} cuenta con {tank.CurrentVolumeLiters:N2} L, insuficiente para despachar {request.LitersToDispense:N2} L.");

            decimal startReading = pump.CurrentElectronicTotalizerLiters;
            decimal endReading = startReading + request.LitersToDispense;
            decimal unitCost = 24.50m;

            string dispensationFolio = $"DSP-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N").Substring(0, 6).ToUpperInvariant()}";

            var dispensation = new YardFuelDispensation
            {
                CompanyId = companyId,
                DispensationFolio = dispensationFolio,
                StorageTankId = tank.Id,
                TankCode = tank.TankCode,
                DispensaryPumpId = pump.Id,
                DispensaryCode = pump.DispensaryCode,
                TractorId = request.TractorId,
                TractorCode = request.TractorCode.Trim().ToUpperInvariant(),
                TractorLicensePlate = request.TractorLicensePlate?.Trim().ToUpperInvariant() ?? string.Empty,
                OperatorId = request.OperatorId,
                OperatorName = request.OperatorName.Trim(),
                RfidTagOrVoucherCode = request.RfidTagOrVoucherCode?.Trim() ?? string.Empty,
                WorkOrderOrTripFolio = request.WorkOrderOrTripFolio?.Trim() ?? string.Empty,
                DispensationDateUtc = DateTime.UtcNow,
                StartTotalizerLiters = startReading,
                EndTotalizerLiters = endReading,
                LitersDispensed = request.LitersToDispense,
                OdometerKm = request.OdometerKm,
                EngineHours = request.EngineHours,
                UnitCostMxn = unitCost,
                TotalCostMxn = Math.Round(request.LitersToDispense * unitCost, 2),
                FuelTemperatureCelsius = tank.CurrentTemperatureCelsius,
                Status = "Completed"
            };

            string rawSeal = $"DSP|T:{companyId}|F:{dispensationFolio}|TNK:{tank.TankCode}|PUMP:{pump.DispensaryCode}|TR:{request.TractorCode}|LIT:{request.LitersToDispense}|KM:{request.OdometerKm}|DATE:{dispensation.DispensationDateUtc:yyyyMMddHHmmss}";
            dispensation.DigitalSignatureSha256 = $"SHA256-{Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(rawSeal)}";

            pump.CurrentElectronicTotalizerLiters = endReading;
            pump.CurrentMechanicalTotalizerLiters += request.LitersToDispense;
            pump.UpdatedAtUtc = DateTime.UtcNow;

            tank.CurrentVolumeLiters -= request.LitersToDispense;
            tank.CurrentVolumeCompensated15CLiters = Math.Max(0, tank.CurrentVolumeCompensated15CLiters - request.LitersToDispense);
            tank.UpdatedAtUtc = DateTime.UtcNow;

            _context.YardFuelDispensations.Add(dispensation);
            await _context.SaveChangesAsync(cancellationToken);

            return MapToDispensationDto(dispensation);
        }
    }
}
