using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services
{
    public partial class FuelManagementService
    {
        public async Task<Result<IReadOnlyList<YardTankRefillDto>>> GetTankRefillsAsync()
        {
            var refills = await _context.YardTankRefills
                .AsNoTracking()
                .OrderByDescending(r => r.CreatedAtUtc)
                .Select(r => MapRefillToDto(r))
                .ToListAsync();

            return Result<IReadOnlyList<YardTankRefillDto>>.Success(refills);
        }

        public async Task<Result<YardTankRefillDto>> CreateTankRefillAsync(CreateYardTankRefillRequest request)
        {
            var validation = await _createRefillValidator.ValidateAsync(request);
            if (!validation.IsValid)
                return Result<YardTankRefillDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

            var tank = await _context.FuelStorageTanks.FirstOrDefaultAsync(t => t.Id == request.TankId);
            if (tank == null)
                return Result<YardTankRefillDto>.Failure("El tanque de destino especificado no existe.");

            if (tank.Status == "BLOQUEADO_AGUA")
                return Result<YardTankRefillDto>.Failure("No se pueden recibir descargas: el tanque se encuentra bloqueado por contaminación de agua.");

            var physicalLiters = Math.Max(0, request.LitersAfterRefill - request.LitersBeforeRefill);
            var (status, reason, _) = Policy.EvaluateRefillDiscrepancy(request.LitersInvoiced, physicalLiters);

            var folio = $"REFILL-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";

            var entity = new YardTankRefill
            {
                CompanyId = CurrentCompanyId,
                RefillFolio = folio,
                TankId = request.TankId,
                TankCode = tank.TankCode,
                VendorId = request.VendorId,
                VendorName = request.VendorName,
                VendorRfc = request.VendorRfc,
                InvoiceFolio = request.InvoiceFolio,
                InvoiceUuid = request.InvoiceUuid,
                DeliveryPipaPlate = request.DeliveryPipaPlate,
                DeliveryPipaEconomicNumber = request.DeliveryPipaEconomicNumber,
                PipaDriverName = request.PipaDriverName,
                GrossWeightKg = request.GrossWeightKg,
                TareWeightKg = request.TareWeightKg,
                FuelDensityCalculated = (request.GrossWeightKg > request.TareWeightKg && physicalLiters > 0)
                    ? (request.GrossWeightKg - request.TareWeightKg) / physicalLiters
                    : 0.845m,
                LitersInvoiced = request.LitersInvoiced,
                LitersBeforeRefill = request.LitersBeforeRefill,
                LitersAfterRefill = request.LitersAfterRefill,
                UnitPriceNet = request.UnitPriceNet,
                Subtotal = request.Subtotal,
                IepsAmount = request.IepsAmount,
                IvaAmount = request.IvaAmount,
                TotalAmount = request.TotalAmount,
                Status = status,
                ObservationNotes = $"{request.ObservationNotes} | {reason}",
                CreatedAtUtc = DateTime.UtcNow
            };

            tank.CurrentVolumeLiters = request.LitersAfterRefill;
            tank.UpdatedAtUtc = DateTime.UtcNow;

            await _context.YardTankRefills.AddAsync(entity);
            await _context.SaveChangesAsync();

            return Result<YardTankRefillDto>.Success(MapRefillToDto(entity));
        }

        public async Task<Result<FuelDispenserTransactionDto>> DispenseFuelTransactionAsync(DispenseFuelTransactionRequest request)
        {
            var validation = await _dispenseValidator.ValidateAsync(request);
            if (!validation.IsValid)
                return Result<FuelDispenserTransactionDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

            var tank = await _context.FuelStorageTanks.FirstOrDefaultAsync(t => t.Id == request.TankId);
            if (tank == null)
                return Result<FuelDispenserTransactionDto>.Failure("El tanque de origen no existe.");

            if (tank.Status == "BLOQUEADO_AGUA")
                return Result<FuelDispenserTransactionDto>.Failure("Dispensador bloqueado: El tanque origen presenta reporte de agua en fondo.");

            if (tank.CurrentVolumeLiters < request.LitersDispensed)
                return Result<FuelDispenserTransactionDto>.Failure($"Inventario insuficiente en tanque {tank.TankCode}. Disponible: {tank.CurrentVolumeLiters:F2} L, Solicitado: {request.LitersDispensed:F2} L.");

            var distance = Math.Max(0, request.OdometerKm - request.PreviousOdometerKm);
            var efficiency = request.LitersDispensed > 0 && distance > 0 ? distance / request.LitersDispensed : 0.0m;
            var odoDiscrepancy = Math.Abs(request.OdometerKm - request.EcmOdometerKm);

            var (efficiencyStatus, _) = Policy.EvaluateFuelEfficiency(efficiency, 2.50m, odoDiscrepancy);

            var folio = $"DISP-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";

            var entity = new FuelDispenserTransaction
            {
                CompanyId = CurrentCompanyId,
                TransactionFolio = folio,
                TankId = request.TankId,
                TankCode = tank.TankCode,
                DispenserHoseCode = request.DispenserHoseCode,
                UnitId = request.UnitId,
                EconomicNumber = request.EconomicNumber,
                OperatorId = request.OperatorId,
                OperatorName = request.OperatorName,
                RfidCardNumber = request.RfidCardNumber,
                TransactionDateUtc = DateTime.UtcNow,
                OdometerKm = request.OdometerKm,
                EcmOdometerKm = request.EcmOdometerKm,
                LitersDispensed = request.LitersDispensed,
                UnitCostPrice = request.UnitCostPrice,
                PreviousOdometerKm = request.PreviousOdometerKm,
                EfficiencyStatus = efficiencyStatus,
                PhotoEvidenceUrl = request.PhotoEvidenceUrl,
                CreatedAtUtc = DateTime.UtcNow
            };

            tank.CurrentVolumeLiters -= request.LitersDispensed;
            tank.UpdatedAtUtc = DateTime.UtcNow;

            await _context.FuelDispenserTransactions.AddAsync(entity);
            await _context.SaveChangesAsync();

            return Result<FuelDispenserTransactionDto>.Success(MapDispenserToDto(entity));
        }

        public async Task<Result<IReadOnlyList<FuelDispenserTransactionDto>>> GetDispenserTransactionsAsync(int? unitId = null)
        {
            var query = _context.FuelDispenserTransactions.AsNoTracking();
            if (unitId.HasValue && unitId.Value > 0)
                query = query.Where(t => t.UnitId == unitId.Value);

            var list = await query
                .OrderByDescending(t => t.TransactionDateUtc)
                .Select(t => MapDispenserToDto(t))
                .ToListAsync();

            return Result<IReadOnlyList<FuelDispenserTransactionDto>>.Success(list);
        }
    }
}
