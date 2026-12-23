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
        public async Task<PagedResult<BulkFuelReceptionDto>> GetReceptionsPagedAsync(BulkFuelFilterDto filter, CancellationToken cancellationToken = default)
        {
            var query = _context.BulkFuelReceptions.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(filter.Status) && filter.Status != "all")
                query = query.Where(r => r.Status == filter.Status);

            if (filter.DateFrom.HasValue)
                query = query.Where(r => r.CreatedAtUtc >= filter.DateFrom.Value);

            if (filter.DateTo.HasValue)
                query = query.Where(r => r.CreatedAtUtc <= filter.DateTo.Value);

            int totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderByDescending(r => r.CreatedAtUtc)
                .Skip((filter.PageIndex - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(r => MapToReceptionDto(r))
                .ToListAsync(cancellationToken);

            return new PagedResult<BulkFuelReceptionDto>(items, totalCount, filter.PageIndex, filter.PageSize);
        }

        public async Task<BulkFuelReceptionDto?> GetReceptionByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var reception = await _context.BulkFuelReceptions.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
            return reception == null ? null : MapToReceptionDto(reception);
        }

        public async Task<BulkFuelReceptionDto> CreateReceptionAsync(CreateBulkFuelReceptionRequest request, CancellationToken cancellationToken = default)
        {
            await _createReceptionValidator.ValidateAndThrowAsync(request, cancellationToken);
            int companyId = GetCurrentCompanyId();
            var policy = GetPolicy();

            var tank = await _context.BulkFuelStorageTanks.FirstOrDefaultAsync(t => t.Id == request.StorageTankId, cancellationToken)
                ?? throw new KeyNotFoundException($"Tanque de almacenamiento con ID {request.StorageTankId} no encontrado.");

            decimal physicalLiters = Math.Max(0, request.ProbeVolumeAfterDischargeLiters - request.ProbeVolumeBeforeDischargeLiters);
            decimal netWeightKg = Math.Max(0, request.GrossWeightKg - request.TareWeightKg);
            decimal calculatedDensity = physicalLiters > 0 && netWeightKg > 0 ? Math.Round(netWeightKg / physicalLiters, 4) : 0.845m;
            decimal vcf = Math.Round(1.0m - (0.00085m * (request.DischargeTemperatureCelsius - 15.0m)), 6);
            decimal compensatedLiters = Math.Round(physicalLiters * vcf, 2);

            bool waterOk = policy.ValidateWaterContamination(request.MeasuredWaterMm, out _);
            bool discrepancyOk = policy.ValidateReceptionDiscrepancy(request.InvoicedLiters, physicalLiters, out _);

            string receptionFolio = $"RCP-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N").Substring(0, 6).ToUpperInvariant()}";

            var reception = new BulkFuelReception
            {
                CompanyId = companyId,
                ReceptionFolio = receptionFolio,
                StorageTankId = tank.Id,
                TankCode = tank.TankCode,
                VendorId = request.VendorId,
                VendorName = request.VendorName.Trim(),
                VendorRfc = request.VendorRfc?.Trim().ToUpperInvariant() ?? string.Empty,
                RemisionFolio = request.RemisionFolio?.Trim() ?? string.Empty,
                SupplierInvoiceUuid = request.SupplierInvoiceUuid?.Trim() ?? string.Empty,
                InvoicedLiters = request.InvoicedLiters,
                InvoicedUnitPriceMxn = request.InvoicedUnitPriceMxn,
                TotalInvoicedAmountMxn = Math.Round(request.InvoicedLiters * request.InvoicedUnitPriceMxn, 2),
                CarrierTruckPlates = request.CarrierTruckPlates?.Trim().ToUpperInvariant() ?? string.Empty,
                PipaEconomicNumber = request.PipaEconomicNumber?.Trim() ?? string.Empty,
                PipaDriverName = request.PipaDriverName?.Trim() ?? string.Empty,
                GrossWeightKg = request.GrossWeightKg,
                TareWeightKg = request.TareWeightKg,
                NetWeightKg = netWeightKg,
                CalculatedDensityKgPerLiter = calculatedDensity,
                ProbeVolumeBeforeDischargeLiters = request.ProbeVolumeBeforeDischargeLiters,
                ProbeVolumeAfterDischargeLiters = request.ProbeVolumeAfterDischargeLiters,
                PhysicalLitersReceived = physicalLiters,
                DischargeTemperatureCelsius = request.DischargeTemperatureCelsius,
                VolumeCorrectionFactorVcf = vcf,
                CompensatedLiters15C = compensatedLiters,
                VolumeDiscrepancyLiters = Math.Round(physicalLiters - request.InvoicedLiters, 2),
                DiscrepancyPercentage = request.InvoicedLiters > 0 ? Math.Round(((physicalLiters - request.InvoicedLiters) / request.InvoicedLiters) * 100m, 4) : 0m,
                MeasuredWaterMm = request.MeasuredWaterMm,
                WaterContaminationTestPassed = waterOk,
                QualityInspectionPassed = waterOk && discrepancyOk,
                Status = (!waterOk || !discrepancyOk) ? "DiscrepancyFlagged" : "Approved"
            };

            reception.DigitalSealSha256 = policy.GenerateReceptionDigitalSeal(reception);

            tank.CurrentVolumeLiters += physicalLiters;
            tank.CurrentTemperatureCelsius = request.DischargeTemperatureCelsius;
            tank.CurrentWaterLevelMm = request.MeasuredWaterMm;
            tank.CurrentVolumeCompensated15CLiters += compensatedLiters;
            tank.UpdatedAtUtc = DateTime.UtcNow;

            _context.BulkFuelReceptions.Add(reception);
            await _context.SaveChangesAsync(cancellationToken);

            return MapToReceptionDto(reception);
        }

        public async Task<PagedResult<BulkFuelTransferDto>> GetTransfersPagedAsync(BulkFuelFilterDto filter, CancellationToken cancellationToken = default)
        {
            var query = _context.BulkFuelTransfers.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(filter.Status) && filter.Status != "all")
                query = query.Where(t => t.Status == filter.Status);

            int totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderByDescending(t => t.TransferDateUtc)
                .Skip((filter.PageIndex - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(t => MapToTransferDto(t))
                .ToListAsync(cancellationToken);

            return new PagedResult<BulkFuelTransferDto>(items, totalCount, filter.PageIndex, filter.PageSize);
        }

        public async Task<BulkFuelTransferDto> CreateTransferAsync(CreateBulkFuelTransferRequest request, CancellationToken cancellationToken = default)
        {
            await _createTransferValidator.ValidateAndThrowAsync(request, cancellationToken);
            int companyId = GetCurrentCompanyId();

            var sourceTank = await _context.BulkFuelStorageTanks.FirstOrDefaultAsync(t => t.Id == request.SourceTankId, cancellationToken)
                ?? throw new KeyNotFoundException($"Tanque origen {request.SourceTankId} no encontrado.");

            var targetTank = await _context.BulkFuelStorageTanks.FirstOrDefaultAsync(t => t.Id == request.TargetTankId, cancellationToken)
                ?? throw new KeyNotFoundException($"Tanque destino {request.TargetTankId} no encontrado.");

            if (sourceTank.CurrentVolumeLiters < request.TransferredLitersSent)
                throw new InvalidOperationException($"Tanque origen {sourceTank.TankCode} no dispone de volumen suficiente.");

            string transferFolio = $"TRF-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N").Substring(0, 6).ToUpperInvariant()}";

            var transfer = new BulkFuelTransfer
            {
                CompanyId = companyId,
                TransferFolio = transferFolio,
                SourceTankId = sourceTank.Id,
                SourceTankCode = sourceTank.TankCode,
                SourceYardLocation = sourceTank.YardLocation,
                TargetTankId = targetTank.Id,
                TargetTankCode = targetTank.TankCode,
                TargetYardLocation = targetTank.YardLocation,
                TransferDateUtc = DateTime.UtcNow,
                TransferredLitersSent = request.TransferredLitersSent,
                TransferredLitersReceived = 0,
                InTransitLossLiters = 0,
                LossPercentage = 0,
                SourceTemperatureCelsius = request.SourceTemperatureCelsius,
                TargetTemperatureCelsius = request.SourceTemperatureCelsius,
                UnitCostMxn = 24.50m,
                TotalTransferAmountMxn = Math.Round(request.TransferredLitersSent * 24.50m, 2),
                TransportVehiclePlate = request.TransportVehiclePlate?.Trim().ToUpperInvariant() ?? string.Empty,
                DriverName = request.DriverName.Trim(),
                AuthorizedBy = request.AuthorizedBy.Trim(),
                Status = "Requested"
            };

            sourceTank.CurrentVolumeLiters -= request.TransferredLitersSent;
            sourceTank.UpdatedAtUtc = DateTime.UtcNow;

            _context.BulkFuelTransfers.Add(transfer);
            await _context.SaveChangesAsync(cancellationToken);

            return MapToTransferDto(transfer);
        }

        public async Task<BulkFuelTransferDto> ConfirmTransferAsync(ConfirmBulkFuelTransferRequest request, CancellationToken cancellationToken = default)
        {
            var transfer = await _context.BulkFuelTransfers.FirstOrDefaultAsync(t => t.Id == request.TransferId, cancellationToken)
                ?? throw new KeyNotFoundException($"Traspaso con ID {request.TransferId} no encontrado.");

            if (transfer.Status != "Requested" && transfer.Status != "InTransit")
                throw new InvalidOperationException($"El traspaso {transfer.TransferFolio} no está en estatus confirmable.");

            var targetTank = await _context.BulkFuelStorageTanks.FirstOrDefaultAsync(t => t.Id == transfer.TargetTankId, cancellationToken)
                ?? throw new KeyNotFoundException($"Tanque destino {transfer.TargetTankId} no encontrado.");

            transfer.TransferredLitersReceived = request.TransferredLitersReceived;
            transfer.TargetTemperatureCelsius = request.TargetTemperatureCelsius;
            transfer.InTransitLossLiters = Math.Max(0, transfer.TransferredLitersSent - request.TransferredLitersReceived);
            transfer.LossPercentage = transfer.TransferredLitersSent > 0 ? Math.Round((transfer.InTransitLossLiters / transfer.TransferredLitersSent) * 100m, 4) : 0m;
            transfer.ConfirmedBy = request.ConfirmedBy.Trim();
            transfer.Status = "Confirmed";
            transfer.UpdatedAtUtc = DateTime.UtcNow;

            string rawSeal = $"TRF_CONFIRM|T:{transfer.CompanyId}|F:{transfer.TransferFolio}|SENT:{transfer.TransferredLitersSent}|RCV:{request.TransferredLitersReceived}|BY:{request.ConfirmedBy}|DATE:{DateTime.UtcNow:yyyyMMddHHmmss}";
            transfer.DigitalSealSha256 = $"SHA256-{Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(rawSeal)}";

            targetTank.CurrentVolumeLiters += request.TransferredLitersReceived;
            targetTank.CurrentTemperatureCelsius = request.TargetTemperatureCelsius;
            targetTank.UpdatedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
            return MapToTransferDto(transfer);
        }

        public async Task<BulkFuelTransferDto> RejectTransferAsync(RejectBulkFuelTransferRequest request, CancellationToken cancellationToken = default)
        {
            var transfer = await _context.BulkFuelTransfers.FirstOrDefaultAsync(t => t.Id == request.TransferId, cancellationToken)
                ?? throw new KeyNotFoundException($"Traspaso con ID {request.TransferId} no encontrado.");

            var sourceTank = await _context.BulkFuelStorageTanks.FirstOrDefaultAsync(t => t.Id == transfer.SourceTankId, cancellationToken)
                ?? throw new KeyNotFoundException($"Tanque origen {transfer.SourceTankId} no encontrado.");

            transfer.Status = "Rejected";
            transfer.RejectionReason = request.RejectionReason.Trim();
            transfer.UpdatedAtUtc = DateTime.UtcNow;

            sourceTank.CurrentVolumeLiters += transfer.TransferredLitersSent;
            sourceTank.UpdatedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
            return MapToTransferDto(transfer);
        }
    }
}
