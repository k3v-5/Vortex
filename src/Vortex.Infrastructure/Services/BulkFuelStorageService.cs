using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Application.Tenancy;

namespace Vortex.Infrastructure.Services
{
    public partial class BulkFuelStorageService : IBulkFuelStorageService
    {
        private readonly VortexDbContext _context;
        private readonly ITenantPolicyProvider _policyProvider;
        private readonly IValidator<CreateBulkFuelStorageTankRequest> _createTankValidator;
        private readonly IValidator<CreateBulkFuelReceptionRequest> _createReceptionValidator;
        private readonly IValidator<CreateFuelDispensaryPumpRequest> _createPumpValidator;
        private readonly IValidator<CalibrateDispensaryPumpRequest> _calibratePumpValidator;
        private readonly IValidator<CreateYardFuelDispensationRequest> _createDispensationValidator;
        private readonly IValidator<CreateBulkFuelTransferRequest> _createTransferValidator;
        private readonly IValidator<ExecuteAnnex30ReconciliationRequest> _executeReconciliationValidator;

        public BulkFuelStorageService(
            VortexDbContext context,
            ITenantPolicyProvider policyProvider,
            IValidator<CreateBulkFuelStorageTankRequest> createTankValidator,
            IValidator<CreateBulkFuelReceptionRequest> createReceptionValidator,
            IValidator<CreateFuelDispensaryPumpRequest> createPumpValidator,
            IValidator<CalibrateDispensaryPumpRequest> calibratePumpValidator,
            IValidator<CreateYardFuelDispensationRequest> createDispensationValidator,
            IValidator<CreateBulkFuelTransferRequest> createTransferValidator,
            IValidator<ExecuteAnnex30ReconciliationRequest> executeReconciliationValidator)
        {
            _context = context;
            _policyProvider = policyProvider;
            _createTankValidator = createTankValidator;
            _createReceptionValidator = createReceptionValidator;
            _createPumpValidator = createPumpValidator;
            _calibratePumpValidator = calibratePumpValidator;
            _createDispensationValidator = createDispensationValidator;
            _createTransferValidator = createTransferValidator;
            _executeReconciliationValidator = executeReconciliationValidator;
        }

        private int GetCurrentCompanyId() => _context.CurrentCompanyId == 0 ? 1 : _context.CurrentCompanyId;
        private IBulkFuelStoragePolicy GetPolicy() => _policyProvider.GetPolicy<IBulkFuelStoragePolicy>(GetCurrentCompanyId());

        public async Task<PagedResult<BulkFuelStorageTankDto>> GetTanksPagedAsync(BulkFuelFilterDto filter, CancellationToken cancellationToken = default)
        {
            var query = _context.BulkFuelStorageTanks.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(filter.YardLocation))
                query = query.Where(t => t.YardLocation.Contains(filter.YardLocation));

            if (!string.IsNullOrWhiteSpace(filter.FuelType) && filter.FuelType != "all")
                query = query.Where(t => t.FuelType == filter.FuelType);

            if (!string.IsNullOrWhiteSpace(filter.Status) && filter.Status != "all")
                query = query.Where(t => t.Status == filter.Status);

            int totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderBy(t => t.YardLocation).ThenBy(t => t.TankCode)
                .Skip((filter.PageIndex - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(t => MapToTankDto(t))
                .ToListAsync(cancellationToken);

            return new PagedResult<BulkFuelStorageTankDto>(items, totalCount, filter.PageIndex, filter.PageSize);
        }

        public async Task<BulkFuelStorageTankDto?> GetTankByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var tank = await _context.BulkFuelStorageTanks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
            return tank == null ? null : MapToTankDto(tank);
        }

        public async Task<BulkFuelStorageTankDto> CreateTankAsync(CreateBulkFuelStorageTankRequest request, CancellationToken cancellationToken = default)
        {
            await _createTankValidator.ValidateAndThrowAsync(request, cancellationToken);
            int companyId = GetCurrentCompanyId();

            decimal vcf = 1.0m - (0.00085m * (request.CurrentTemperatureCelsius - 15.0m));
            decimal compensatedVolume = Math.Round(request.CurrentVolumeLiters * vcf, 2);

            var tank = new BulkFuelStorageTank
            {
                CompanyId = companyId,
                TankCode = request.TankCode.Trim().ToUpperInvariant(),
                TankName = request.TankName.Trim(),
                YardLocation = request.YardLocation.Trim(),
                FuelType = request.FuelType.Trim(),
                NominalCapacityLiters = request.NominalCapacityLiters,
                SafeOperationalCapacityLiters = request.SafeOperationalCapacityLiters,
                CurrentVolumeLiters = request.CurrentVolumeLiters,
                CurrentVolumeCompensated15CLiters = compensatedVolume,
                CurrentWaterLevelMm = request.CurrentWaterLevelMm,
                CurrentTemperatureCelsius = request.CurrentTemperatureCelsius,
                CriticalLowLevelThresholdLiters = request.CriticalLowLevelThresholdLiters > 0
                    ? request.CriticalLowLevelThresholdLiters
                    : request.NominalCapacityLiters * (GetPolicy().CriticalLowLevelThresholdPercentage / 100m),
                HighLevelAlarmThresholdLiters = request.HighLevelAlarmThresholdLiters > 0
                    ? request.HighLevelAlarmThresholdLiters
                    : request.NominalCapacityLiters * 0.90m,
                HasVeederRootTelemetryProbe = request.HasVeederRootTelemetryProbe,
                TelemetryProbeModel = request.TelemetryProbeModel,
                TelemetryProbeSerialNumber = request.TelemetryProbeSerialNumber,
                LastAforoCalibrationDateUtc = DateTime.UtcNow,
                AforoCertificateFolio = request.AforoCertificateFolio,
                Status = "Operational"
            };

            _context.BulkFuelStorageTanks.Add(tank);
            await _context.SaveChangesAsync(cancellationToken);

            return MapToTankDto(tank);
        }

        public async Task<BulkFuelStorageTankDto> SyncTankVeederRootProbeAsync(int tankId, decimal newPhysicalVolumeLiters, decimal temperatureCelsius, decimal waterLevelMm, CancellationToken cancellationToken = default)
        {
            var tank = await _context.BulkFuelStorageTanks.FirstOrDefaultAsync(t => t.Id == tankId, cancellationToken)
                ?? throw new KeyNotFoundException($"Tanque de almacenamiento con ID {tankId} no encontrado.");

            var policy = GetPolicy();

            if (!policy.ValidateWaterContamination(waterLevelMm, out string waterViolation))
            {
                tank.Status = "ContaminatedWaterLocked";
            }
            else if (tank.Status == "ContaminatedWaterLocked")
            {
                tank.Status = "Operational";
            }

            decimal vcf = 1.0m - (0.00085m * (temperatureCelsius - 15.0m));
            tank.CurrentVolumeLiters = newPhysicalVolumeLiters;
            tank.CurrentTemperatureCelsius = temperatureCelsius;
            tank.CurrentWaterLevelMm = waterLevelMm;
            tank.CurrentVolumeCompensated15CLiters = Math.Round(newPhysicalVolumeLiters * vcf, 2);
            tank.UpdatedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
            return MapToTankDto(tank);
        }

        public async Task<BulkFuelStorageKpisDto> GetKpisSummaryAsync(CancellationToken cancellationToken = default)
        {
            int totalTanks = await _context.BulkFuelStorageTanks.CountAsync(cancellationToken);
            decimal totalCapacity = await _context.BulkFuelStorageTanks.SumAsync(t => (decimal?)t.NominalCapacityLiters, cancellationToken) ?? 0m;
            decimal totalCurrent = await _context.BulkFuelStorageTanks.SumAsync(t => (decimal?)t.CurrentVolumeLiters, cancellationToken) ?? 0m;
            decimal occupancy = totalCapacity > 0 ? Math.Round((totalCurrent / totalCapacity) * 100m, 2) : 0m;

            int activePumps = await _context.FuelDispensaryPumps.CountAsync(p => p.IsActive, cancellationToken);

            DateTime monthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
            decimal monthDispensed = await _context.YardFuelDispensations
                .Where(d => d.DispensationDateUtc >= monthStart && d.Status == "Completed")
                .SumAsync(d => (decimal?)d.LitersDispensed, cancellationToken) ?? 0m;

            decimal monthReceived = await _context.BulkFuelReceptions
                .Where(r => r.CreatedAtUtc >= monthStart && r.Status == "Approved")
                .SumAsync(r => (decimal?)r.PhysicalLitersReceived, cancellationToken) ?? 0m;

            int criticalTanks = await _context.BulkFuelStorageTanks
                .CountAsync(t => t.CurrentVolumeLiters <= t.CriticalLowLevelThresholdLiters, cancellationToken);

            int discrepancyAlarms = await _context.VeederRootAnnex30Reconciliations
                .CountAsync(r => !r.IsWithinSatTolerance, cancellationToken);

            return new BulkFuelStorageKpisDto(
                TotalTanksCount: totalTanks,
                TotalStorageCapacityLiters: totalCapacity,
                TotalCurrentVolumeLiters: totalCurrent,
                StorageOccupancyPercentage: occupancy,
                ActivePumpsCount: activePumps,
                TotalDispensedMonthLiters: monthDispensed,
                TotalReceivedMonthLiters: monthReceived,
                CriticalLowLevelTanksCount: criticalTanks,
                Annex30DiscrepancyAlarmsCount: discrepancyAlarms,
                AverageInventoryVariancePercentage: 0.12m
            );
        }
    }
}
