using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services
{
    public partial class FuelManagementService : IFuelManagementService
    {
        private readonly VortexDbContext _context;
        private readonly ITenantPolicyProvider _policyProvider;
        private readonly ITenantContext _tenantContext;
        private readonly ILogger<FuelManagementService> _logger;

        private readonly IValidator<CreateFuelStorageTankRequest> _createTankValidator;
        private readonly IValidator<UpdateTankTelemetryRequest> _updateTelemetryValidator;
        private readonly IValidator<CreateYardTankRefillRequest> _createRefillValidator;
        private readonly IValidator<DispenseFuelTransactionRequest> _dispenseValidator;
        private readonly IValidator<CreateRouteFuelVoucherRequest> _createVoucherValidator;
        private readonly IValidator<ConfirmRouteFuelVoucherRequest> _confirmVoucherValidator;
        private readonly IValidator<RunFuelReconciliationRequest> _runReconciliationValidator;

        public FuelManagementService(
            VortexDbContext context,
            ITenantPolicyProvider policyProvider,
            ITenantContext tenantContext,
            ILogger<FuelManagementService> logger,
            IValidator<CreateFuelStorageTankRequest> createTankValidator,
            IValidator<UpdateTankTelemetryRequest> updateTelemetryValidator,
            IValidator<CreateYardTankRefillRequest> createRefillValidator,
            IValidator<DispenseFuelTransactionRequest> dispenseValidator,
            IValidator<CreateRouteFuelVoucherRequest> createVoucherValidator,
            IValidator<ConfirmRouteFuelVoucherRequest> confirmVoucherValidator,
            IValidator<RunFuelReconciliationRequest> runReconciliationValidator)
        {
            _context = context;
            _policyProvider = policyProvider;
            _tenantContext = tenantContext;
            _logger = logger;
            _createTankValidator = createTankValidator;
            _updateTelemetryValidator = updateTelemetryValidator;
            _createRefillValidator = createRefillValidator;
            _dispenseValidator = dispenseValidator;
            _createVoucherValidator = createVoucherValidator;
            _confirmVoucherValidator = confirmVoucherValidator;
            _runReconciliationValidator = runReconciliationValidator;
        }

        private int CurrentCompanyId => _tenantContext.CurrentCompanyId <= 0 ? 1 : _tenantContext.CurrentCompanyId;
        private IFuelManagementPolicy Policy => _policyProvider.GetPolicy<IFuelManagementPolicy>(CurrentCompanyId);

        public async Task<Result<IReadOnlyList<FuelStorageTankDto>>> GetStorageTanksAsync()
        {
            var tanks = await _context.FuelStorageTanks
                .AsNoTracking()
                .OrderBy(t => t.TankCode)
                .Select(t => MapTankToDto(t))
                .ToListAsync();

            return Result<IReadOnlyList<FuelStorageTankDto>>.Success(tanks);
        }

        public async Task<Result<FuelStorageTankDto>> GetStorageTankByIdAsync(int id)
        {
            var tank = await _context.FuelStorageTanks
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tank == null)
                return Result<FuelStorageTankDto>.Failure("Tanque de almacenamiento no encontrado.");

            return Result<FuelStorageTankDto>.Success(MapTankToDto(tank));
        }

        public async Task<Result<FuelStorageTankDto>> CreateStorageTankAsync(CreateFuelStorageTankRequest request)
        {
            var validation = await _createTankValidator.ValidateAsync(request);
            if (!validation.IsValid)
                return Result<FuelStorageTankDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

            var exists = await _context.FuelStorageTanks
                .AnyAsync(t => t.TankCode == request.TankCode);
            if (exists)
                return Result<FuelStorageTankDto>.Failure($"Ya existe un tanque registrado con el código '{request.TankCode}'.");

            var entity = new FuelStorageTank
            {
                CompanyId = CurrentCompanyId,
                TankCode = request.TankCode,
                TankName = request.TankName,
                YardLocationId = request.YardLocationId,
                YardLocationName = request.YardLocationName,
                FuelType = request.FuelType,
                TotalCapacityLiters = request.TotalCapacityLiters,
                CurrentVolumeLiters = 0.0m,
                SafetyMinimumLiters = request.SafetyMinimumLiters,
                ProbeTelemetryModel = request.ProbeTelemetryModel,
                CurrentTemperatureCelsius = 20.0m,
                WaterHeightMm = 0.0m,
                LastTelemetrySyncUtc = DateTime.UtcNow,
                ProfecoCalibrationCertificateFolio = request.ProfecoCalibrationCertificateFolio,
                ProfecoCalibrationExpiryDateUtc = request.ProfecoCalibrationExpiryDateUtc,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow
            };

            await _context.FuelStorageTanks.AddAsync(entity);
            await _context.SaveChangesAsync();

            return Result<FuelStorageTankDto>.Success(MapTankToDto(entity));
        }

        public async Task<Result<FuelStorageTankDto>> UpdateTankTelemetryAsync(int id, UpdateTankTelemetryRequest request)
        {
            var validation = await _updateTelemetryValidator.ValidateAsync(request);
            if (!validation.IsValid)
                return Result<FuelStorageTankDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

            var tank = await _context.FuelStorageTanks.FirstOrDefaultAsync(t => t.Id == id);
            if (tank == null)
                return Result<FuelStorageTankDto>.Failure("Tanque de almacenamiento no encontrado.");

            tank.CurrentVolumeLiters = request.CurrentVolumeLiters;
            tank.CurrentTemperatureCelsius = request.CurrentTemperatureCelsius;
            tank.WaterHeightMm = request.WaterHeightMm;
            tank.LastTelemetrySyncUtc = DateTime.UtcNow;

            var (isBlocked, alertDesc) = Policy.EvaluateWaterContamination(request.WaterHeightMm);
            if (isBlocked)
            {
                tank.Status = "BLOQUEADO_AGUA";
                _logger.LogWarning("Tanque {TankCode} bloqueado por contaminación de agua: {AlertDesc}", tank.TankCode, alertDesc);
            }
            else if (tank.Status == "BLOQUEADO_AGUA")
            {
                tank.Status = "ACTIVO";
            }

            tank.UpdatedAtUtc = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return Result<FuelStorageTankDto>.Success(MapTankToDto(tank));
        }

        public async Task<Result<FuelManagementSummaryDto>> GetFuelManagementSummaryAsync()
        {
            var tanks = await _context.FuelStorageTanks.AsNoTracking().ToListAsync();
            var activeTanksCount = tanks.Count(t => t.Status == "ACTIVO");
            var blockedTanksCount = tanks.Count(t => t.Status == "BLOQUEADO_AGUA");
            var totalStoredVolume = tanks.Sum(t => t.CurrentVolumeLiters);
            var totalStorageCapacity = tanks.Sum(t => t.TotalCapacityLiters);

            var firstDayMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
            var refillsThisMonth = await _context.YardTankRefills
                .AsNoTracking()
                .Where(r => r.CreatedAtUtc >= firstDayMonth)
                .ToListAsync();

            var refillsCount = refillsThisMonth.Count;
            var refillVolume = refillsThisMonth.Sum(r => r.LitersReceivedPhysical);

            var transactions = await _context.FuelDispenserTransactions
                .AsNoTracking()
                .Where(t => t.TransactionDateUtc >= firstDayMonth)
                .ToListAsync();

            var dispenserTransactionsCount = transactions.Count;
            var validEfficiencies = transactions
                .Where(t => t.CalculatedEfficiencyKmpl > 0)
                .Select(t => t.CalculatedEfficiencyKmpl)
                .ToList();

            var avgEfficiency = validEfficiencies.Count > 0 ? validEfficiencies.Average() : 2.52m;

            var pendingVouchersCount = await _context.RouteFuelVouchers
                .AsNoTracking()
                .CountAsync(v => v.Status == "EMITIDO");

            var totalExpenseMonth = refillsThisMonth.Sum(r => r.TotalAmount) +
                await _context.RouteFuelVouchers
                    .AsNoTracking()
                    .Where(v => v.ConfirmedAtUtc >= firstDayMonth)
                    .SumAsync(v => v.ConfirmedTotalAmount);

            var summary = new FuelManagementSummaryDto(
                ActiveTanksCount: activeTanksCount,
                TotalStoredVolumeLiters: totalStoredVolume,
                TotalStorageCapacityLiters: totalStorageCapacity,
                BlockedTanksCount: blockedTanksCount,
                RefillsThisMonthCount: refillsCount,
                RefillVolumeLiters: refillVolume,
                DispenserTransactionsCount: dispenserTransactionsCount,
                AverageFleetEfficiencyKmpl: Math.Round(avgEfficiency, 2),
                PendingVouchersCount: pendingVouchersCount,
                MonthlyFuelExpenseAmount: totalExpenseMonth
            );

            return Result<FuelManagementSummaryDto>.Success(summary);
        }
    }
}
