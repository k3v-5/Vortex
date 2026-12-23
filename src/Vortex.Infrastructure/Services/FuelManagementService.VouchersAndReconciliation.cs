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
        public async Task<Result<IReadOnlyList<RouteFuelVoucherDto>>> GetRouteVouchersAsync(string? status = null)
        {
            var query = _context.RouteFuelVouchers.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(v => v.Status == status);

            var list = await query
                .OrderByDescending(v => v.CreatedAtUtc)
                .Select(v => MapVoucherToDto(v))
                .ToListAsync();

            return Result<IReadOnlyList<RouteFuelVoucherDto>>.Success(list);
        }

        public async Task<Result<RouteFuelVoucherDto>> CreateRouteVoucherAsync(CreateRouteFuelVoucherRequest request)
        {
            var validation = await _createVoucherValidator.ValidateAsync(request);
            if (!validation.IsValid)
                return Result<RouteFuelVoucherDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

            var voucherFolio = $"VALE-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";
            var authCode = new Random().Next(100000, 999999).ToString();

            var entity = new RouteFuelVoucher
            {
                CompanyId = CurrentCompanyId,
                VoucherFolio = voucherFolio,
                TripAssignmentFolio = request.TripAssignmentFolio,
                UnitId = request.UnitId,
                EconomicNumber = request.EconomicNumber,
                OperatorId = request.OperatorId,
                OperatorName = request.OperatorName,
                ExternalStationId = request.ExternalStationId,
                StationName = request.StationName,
                StationBrandCode = request.StationBrandCode,
                LocationDescription = request.LocationDescription,
                AuthorizedLiters = request.AuthorizedLiters,
                MaxAuthorizedAmount = request.MaxAuthorizedAmount,
                FuelType = request.FuelType,
                VoucherAuthCode = authCode,
                CardFolio = request.CardFolio,
                Status = "EMITIDO",
                CreatedAtUtc = DateTime.UtcNow
            };

            await _context.RouteFuelVouchers.AddAsync(entity);
            await _context.SaveChangesAsync();

            return Result<RouteFuelVoucherDto>.Success(MapVoucherToDto(entity));
        }

        public async Task<Result<RouteFuelVoucherDto>> ConfirmRouteVoucherAsync(int id, ConfirmRouteFuelVoucherRequest request)
        {
            var validation = await _confirmVoucherValidator.ValidateAsync(request);
            if (!validation.IsValid)
                return Result<RouteFuelVoucherDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

            var voucher = await _context.RouteFuelVouchers.FirstOrDefaultAsync(v => v.Id == id);
            if (voucher == null)
                return Result<RouteFuelVoucherDto>.Failure("Vale de combustible no encontrado.");

            if (voucher.Status == "DESPACHADO_CONFIRMADO" || voucher.Status == "CONCILIADO_CXP")
                return Result<RouteFuelVoucherDto>.Failure("El vale ya se encuentra confirmado previamente.");

            var (status, _) = Policy.EvaluateRouteVoucherConfirmation(
                voucher.AuthorizedLiters, request.ConfirmedLiters,
                voucher.MaxAuthorizedAmount, request.ConfirmedTotalAmount);

            voucher.ConfirmedLiters = request.ConfirmedLiters;
            voucher.ConfirmedUnitPrice = request.ConfirmedUnitPrice;
            voucher.ConfirmedTotalAmount = request.ConfirmedTotalAmount;
            voucher.ConfirmedInvoiceFolio = request.ConfirmedInvoiceFolio;
            voucher.ConfirmedInvoiceUuid = request.ConfirmedInvoiceUuid;
            voucher.ConfirmedAtUtc = DateTime.UtcNow;
            voucher.Status = status;
            voucher.UpdatedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Result<RouteFuelVoucherDto>.Success(MapVoucherToDto(voucher));
        }

        public async Task<Result<IReadOnlyList<FuelInvoiceReconciliationDto>>> GetFuelReconciliationsAsync()
        {
            var list = await _context.FuelInvoiceReconciliationRecords
                .AsNoTracking()
                .OrderByDescending(r => r.CreatedAtUtc)
                .Select(r => MapReconciliationToDto(r))
                .ToListAsync();

            return Result<IReadOnlyList<FuelInvoiceReconciliationDto>>.Success(list);
        }

        public async Task<Result<FuelInvoiceReconciliationDto>> ProcessFuelReconciliationAsync(RunFuelReconciliationRequest request)
        {
            var validation = await _runReconciliationValidator.ValidateAsync(request);
            if (!validation.IsValid)
                return Result<FuelInvoiceReconciliationDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

            var vouchers = await _context.RouteFuelVouchers
                .Where(v => v.ExternalStationId == request.VendorId &&
                            v.ConfirmedAtUtc >= request.PeriodStartDateUtc &&
                            v.ConfirmedAtUtc <= request.PeriodEndDateUtc &&
                            v.Status == "DESPACHADO_CONFIRMADO")
                .ToListAsync();

            var totalVouchersLiters = vouchers.Sum(v => v.ConfirmedLiters);
            var totalVouchersAmount = vouchers.Sum(v => v.ConfirmedTotalAmount);

            var (recStatus, notes) = Policy.EvaluateInvoiceReconciliation(request.TotalInvoicedAmount, totalVouchersAmount);

            var folio = $"CONC-FUEL-{DateTime.UtcNow:yyyyMM}-{Guid.NewGuid().ToString("N")[..4].ToUpper()}";

            var entity = new FuelInvoiceReconciliationRecord
            {
                CompanyId = CurrentCompanyId,
                ReconciliationFolio = folio,
                VendorId = request.VendorId,
                VendorName = request.VendorName,
                PeriodStartDateUtc = request.PeriodStartDateUtc,
                PeriodEndDateUtc = request.PeriodEndDateUtc,
                TotalVouchersCount = vouchers.Count,
                TotalInvoicedLiters = request.TotalInvoicedLiters,
                TotalVoucherLiters = totalVouchersLiters,
                TotalInvoicedAmount = request.TotalInvoicedAmount,
                TotalVoucherAmount = totalVouchersAmount,
                ReconciliationStatus = recStatus,
                ResolutionNotes = $"{request.ResolutionNotes} | {notes}",
                CreatedAtUtc = DateTime.UtcNow
            };

            if (recStatus == "CONCILIADO_EXACTO")
            {
                foreach (var v in vouchers)
                {
                    v.Status = "CONCILIADO_CXP";
                    v.UpdatedAtUtc = DateTime.UtcNow;
                }
            }

            await _context.FuelInvoiceReconciliationRecords.AddAsync(entity);
            await _context.SaveChangesAsync();

            return Result<FuelInvoiceReconciliationDto>.Success(MapReconciliationToDto(entity));
        }

        private static FuelStorageTankDto MapTankToDto(FuelStorageTank t) =>
            new(
                t.Id,
                t.CompanyId,
                t.TankCode,
                t.TankName,
                t.YardLocationId,
                t.YardLocationName,
                t.FuelType,
                t.TotalCapacityLiters,
                t.CurrentVolumeLiters,
                t.SafetyMinimumLiters,
                t.UllageCapacityLiters,
                t.ProbeTelemetryModel,
                t.CurrentTemperatureCelsius,
                t.WaterHeightMm,
                t.LastTelemetrySyncUtc,
                t.ProfecoCalibrationCertificateFolio,
                t.ProfecoCalibrationExpiryDateUtc,
                t.Status
            );

        private static YardTankRefillDto MapRefillToDto(YardTankRefill r) =>
            new(
                r.Id,
                r.CompanyId,
                r.RefillFolio,
                r.TankId,
                r.TankCode,
                r.VendorId,
                r.VendorName,
                r.VendorRfc,
                r.InvoiceFolio,
                r.InvoiceUuid,
                r.DeliveryPipaPlate,
                r.DeliveryPipaEconomicNumber,
                r.PipaDriverName,
                r.GrossWeightKg,
                r.TareWeightKg,
                r.NetWeightKg,
                r.FuelDensityCalculated,
                r.LitersInvoiced,
                r.LitersBeforeRefill,
                r.LitersAfterRefill,
                r.LitersReceivedPhysical,
                r.VolumeDiscrepancyLiters,
                r.DiscrepancyPercentage,
                r.UnitPriceNet,
                r.Subtotal,
                r.IepsAmount,
                r.IvaAmount,
                r.TotalAmount,
                r.Status,
                r.ObservationNotes,
                r.CreatedAtUtc
            );

        private static FuelDispenserTransactionDto MapDispenserToDto(FuelDispenserTransaction d) =>
            new(
                d.Id,
                d.CompanyId,
                d.TransactionFolio,
                d.TankId,
                d.TankCode,
                d.DispenserHoseCode,
                d.UnitId,
                d.EconomicNumber,
                d.OperatorId,
                d.OperatorName,
                d.RfidCardNumber,
                d.TransactionDateUtc,
                d.OdometerKm,
                d.EcmOdometerKm,
                d.OdometerDiscrepancyKm,
                d.LitersDispensed,
                d.UnitCostPrice,
                d.TotalCostAmount,
                d.PreviousOdometerKm,
                d.DistanceTraveledKm,
                d.CalculatedEfficiencyKmpl,
                d.EfficiencyStatus,
                d.PhotoEvidenceUrl
            );

        private static RouteFuelVoucherDto MapVoucherToDto(RouteFuelVoucher v) =>
            new(
                v.Id,
                v.CompanyId,
                v.VoucherFolio,
                v.TripAssignmentFolio,
                v.UnitId,
                v.EconomicNumber,
                v.OperatorId,
                v.OperatorName,
                v.ExternalStationId,
                v.StationName,
                v.StationBrandCode,
                v.LocationDescription,
                v.AuthorizedLiters,
                v.MaxAuthorizedAmount,
                v.FuelType,
                v.VoucherAuthCode,
                v.CardFolio,
                v.Status,
                v.ConfirmedLiters,
                v.ConfirmedUnitPrice,
                v.ConfirmedTotalAmount,
                v.ConfirmedAtUtc,
                v.ConfirmedInvoiceFolio,
                v.ConfirmedInvoiceUuid,
                v.CreatedAtUtc
            );

        private static FuelInvoiceReconciliationDto MapReconciliationToDto(FuelInvoiceReconciliationRecord r) =>
            new(
                r.Id,
                r.CompanyId,
                r.ReconciliationFolio,
                r.VendorId,
                r.VendorName,
                r.PeriodStartDateUtc,
                r.PeriodEndDateUtc,
                r.TotalVouchersCount,
                r.TotalInvoicedLiters,
                r.TotalVoucherLiters,
                r.LitersDiscrepancy,
                r.TotalInvoicedAmount,
                r.TotalVoucherAmount,
                r.AmountDiscrepancy,
                r.ReconciliationStatus,
                r.ResolutionNotes,
                r.CreatedAtUtc
            );
    }
}
