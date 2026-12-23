using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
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
        public async Task<PagedResult<VeederRootAnnex30ReconciliationDto>> GetReconciliationsPagedAsync(BulkFuelFilterDto filter, CancellationToken cancellationToken = default)
        {
            var query = _context.VeederRootAnnex30Reconciliations.AsNoTracking();

            if (filter.DateFrom.HasValue)
                query = query.Where(r => r.ReconciliationDate >= filter.DateFrom.Value);

            if (filter.DateTo.HasValue)
                query = query.Where(r => r.ReconciliationDate <= filter.DateTo.Value);

            int totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderByDescending(r => r.ReconciliationDate)
                .Skip((filter.PageIndex - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(r => MapToReconciliationDto(r))
                .ToListAsync(cancellationToken);

            return new PagedResult<VeederRootAnnex30ReconciliationDto>(items, totalCount, filter.PageIndex, filter.PageSize);
        }

        public async Task<VeederRootAnnex30ReconciliationDto> ExecuteAnnex30ReconciliationAsync(ExecuteAnnex30ReconciliationRequest request, CancellationToken cancellationToken = default)
        {
            await _executeReconciliationValidator.ValidateAndThrowAsync(request, cancellationToken);
            int companyId = GetCurrentCompanyId();
            var policy = GetPolicy();

            var tank = await _context.BulkFuelStorageTanks.FirstOrDefaultAsync(t => t.Id == request.StorageTankId, cancellationToken)
                ?? throw new KeyNotFoundException($"Tanque {request.StorageTankId} no encontrado.");

            DateTime date = request.ReconciliationDate.Date;
            DateTime dateEnd = date.AddDays(1).AddTicks(-1);

            decimal receptions = await _context.BulkFuelReceptions
                .Where(r => r.StorageTankId == tank.Id && r.CreatedAtUtc >= date && r.CreatedAtUtc <= dateEnd && r.Status == "Approved")
                .SumAsync(r => (decimal?)r.PhysicalLitersReceived, cancellationToken) ?? 0m;

            decimal dispensations = await _context.YardFuelDispensations
                .Where(d => d.StorageTankId == tank.Id && d.DispensationDateUtc >= date && d.DispensationDateUtc <= dateEnd && d.Status == "Completed")
                .SumAsync(d => (decimal?)d.LitersDispensed, cancellationToken) ?? 0m;

            decimal transfersIn = await _context.BulkFuelTransfers
                .Where(t => t.TargetTankId == tank.Id && t.TransferDateUtc >= date && t.TransferDateUtc <= dateEnd && t.Status == "Confirmed")
                .SumAsync(t => (decimal?)t.TransferredLitersReceived, cancellationToken) ?? 0m;

            decimal transfersOut = await _context.BulkFuelTransfers
                .Where(t => t.SourceTankId == tank.Id && t.TransferDateUtc >= date && t.TransferDateUtc <= dateEnd && t.Status != "Rejected" && t.Status != "Cancelled")
                .SumAsync(t => (decimal?)t.TransferredLitersSent, cancellationToken) ?? 0m;

            decimal openingInventory = tank.CurrentVolumeLiters - (receptions + transfersIn - dispensations - transfersOut);
            if (openingInventory < 0) openingInventory = 0;

            decimal theoreticalClosing = openingInventory + receptions + transfersIn - dispensations - transfersOut;
            decimal varianceLiters = request.PhysicalVeederRootClosingLiters - theoreticalClosing;
            decimal variancePercentage = theoreticalClosing > 0 ? Math.Round((varianceLiters / theoreticalClosing) * 100m, 4) : 0m;

            bool isSatCompliant = policy.ValidateVolumetricVariance(variancePercentage, out _);

            decimal vcf = Math.Round(1.0m - (0.00085m * (request.AverageTemperatureCelsius - 15.0m)), 6);
            decimal compensatedClosing = Math.Round(request.PhysicalVeederRootClosingLiters * vcf, 2);

            string reconciliationFolio = $"REC-SAT-{date:yyyyMMdd}-{tank.TankCode}";

            var reconciliation = new VeederRootAnnex30Reconciliation
            {
                CompanyId = companyId,
                ReconciliationFolio = reconciliationFolio,
                StorageTankId = tank.Id,
                TankCode = tank.TankCode,
                ReconciliationDate = date,
                OpeningInventoryLiters = openingInventory,
                TotalReceptionsPurchasedLiters = receptions,
                TotalDispensedLiters = dispensations,
                TotalTransfersInLiters = transfersIn,
                TotalTransfersOutLiters = transfersOut,
                TheoreticalClosingInventoryLiters = theoreticalClosing,
                PhysicalVeederRootClosingLiters = request.PhysicalVeederRootClosingLiters,
                VolumeVarianceLiters = varianceLiters,
                VariancePercentage = variancePercentage,
                AverageTemperatureCelsius = request.AverageTemperatureCelsius,
                CompensatedClosingInventory15CLiters = compensatedClosing,
                IsWithinSatTolerance = isSatCompliant,
                AuditorComments = request.AuditorComments?.Trim() ?? string.Empty,
                Status = isSatCompliant ? "Balanced" : "DiscrepancyAudit"
            };

            var annex30Payload = new
            {
                Version = "1.2",
                RfcContribuyente = policy.TaxpayerRfc,
                Tanque = tank.TankCode,
                Fecha = date.ToString("yyyy-MM-dd"),
                InvInicial = openingInventory,
                Entradas = receptions + transfersIn,
                Salidas = dispensations + transfersOut,
                InvFinalTeorico = theoreticalClosing,
                InvFinalFisico = request.PhysicalVeederRootClosingLiters,
                Varianza = varianceLiters,
                TempPromedio = request.AverageTemperatureCelsius,
                Compensado15C = compensatedClosing,
                ToleranciaSat = isSatCompliant
            };

            string jsonPayload = JsonSerializer.Serialize(annex30Payload);
            reconciliation.SatAnnex30JsonHash = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(jsonPayload);

            reconciliation.DigitalSignatureSha256 = policy.GenerateAnnex30ReconciliationDigitalSeal(reconciliation);

            _context.VeederRootAnnex30Reconciliations.Add(reconciliation);
            await _context.SaveChangesAsync(cancellationToken);

            return MapToReconciliationDto(reconciliation);
        }

        private static BulkFuelStorageTankDto MapToTankDto(BulkFuelStorageTank t) =>
            new(
                t.Id,
                t.CompanyId,
                t.TankCode,
                t.TankName,
                t.YardLocation,
                t.FuelType,
                t.NominalCapacityLiters,
                t.SafeOperationalCapacityLiters,
                t.CurrentVolumeLiters,
                t.CurrentVolumeCompensated15CLiters,
                t.CurrentWaterLevelMm,
                t.CurrentTemperatureCelsius,
                t.CriticalLowLevelThresholdLiters,
                t.HighLevelAlarmThresholdLiters,
                t.HasVeederRootTelemetryProbe,
                t.TelemetryProbeModel,
                t.TelemetryProbeSerialNumber,
                t.LastAforoCalibrationDateUtc,
                t.AforoCertificateFolio,
                t.Status,
                t.CreatedAtUtc
            );

        private static BulkFuelReceptionDto MapToReceptionDto(BulkFuelReception r) =>
            new(
                r.Id,
                r.CompanyId,
                r.ReceptionFolio,
                r.StorageTankId,
                r.TankCode,
                r.VendorId,
                r.VendorName,
                r.VendorRfc,
                r.RemisionFolio,
                r.SupplierInvoiceUuid,
                r.InvoicedLiters,
                r.InvoicedUnitPriceMxn,
                r.TotalInvoicedAmountMxn,
                r.CarrierTruckPlates,
                r.PipaEconomicNumber,
                r.PipaDriverName,
                r.GrossWeightKg,
                r.TareWeightKg,
                r.NetWeightKg,
                r.CalculatedDensityKgPerLiter,
                r.ProbeVolumeBeforeDischargeLiters,
                r.ProbeVolumeAfterDischargeLiters,
                r.PhysicalLitersReceived,
                r.DischargeTemperatureCelsius,
                r.VolumeCorrectionFactorVcf,
                r.CompensatedLiters15C,
                r.VolumeDiscrepancyLiters,
                r.DiscrepancyPercentage,
                r.WaterContaminationTestPassed,
                r.MeasuredWaterMm,
                r.QualityInspectionPassed,
                r.DigitalSealSha256,
                r.Status,
                r.CreatedAtUtc
            );

        private static FuelDispensaryPumpDto MapToPumpDto(FuelDispensaryPump p) =>
            new(
                p.Id,
                p.CompanyId,
                p.StorageTankId,
                p.TankCode,
                p.DispensaryCode,
                p.DispensaryName,
                p.BrandModel,
                p.PumpSerialNumber,
                p.CurrentMechanicalTotalizerLiters,
                p.CurrentElectronicTotalizerLiters,
                p.FlowRateLitersPerMinute,
                p.LastProverCalibrationDateUtc,
                p.CalibrationCertificateFolio,
                p.VolumetricErrorPercentage,
                p.CalibrationLeadSealFolio,
                p.IsNom005Certified,
                p.IsActive
            );

        private static YardFuelDispensationDto MapToDispensationDto(YardFuelDispensation d) =>
            new(
                d.Id,
                d.CompanyId,
                d.DispensationFolio,
                d.StorageTankId,
                d.TankCode,
                d.DispensaryPumpId,
                d.DispensaryCode,
                d.TractorId,
                d.TractorCode,
                d.TractorLicensePlate,
                d.OperatorId,
                d.OperatorName,
                d.RfidTagOrVoucherCode,
                d.WorkOrderOrTripFolio,
                d.DispensationDateUtc,
                d.StartTotalizerLiters,
                d.EndTotalizerLiters,
                d.LitersDispensed,
                d.OdometerKm,
                d.EngineHours,
                d.UnitCostMxn,
                d.TotalCostMxn,
                d.FuelTemperatureCelsius,
                d.DigitalSignatureSha256,
                d.Status
            );

        private static BulkFuelTransferDto MapToTransferDto(BulkFuelTransfer t) =>
            new(
                t.Id,
                t.CompanyId,
                t.TransferFolio,
                t.SourceTankId,
                t.SourceTankCode,
                t.SourceYardLocation,
                t.TargetTankId,
                t.TargetTankCode,
                t.TargetYardLocation,
                t.TransferDateUtc,
                t.TransferredLitersSent,
                t.TransferredLitersReceived,
                t.SourceTemperatureCelsius,
                t.TargetTemperatureCelsius,
                t.InTransitLossLiters,
                t.LossPercentage,
                t.UnitCostMxn,
                t.TotalTransferAmountMxn,
                t.TransportVehiclePlate,
                t.DriverName,
                t.AuthorizedBy,
                t.ConfirmedBy,
                t.RejectionReason,
                t.DigitalSealSha256,
                t.Status
            );

        private static VeederRootAnnex30ReconciliationDto MapToReconciliationDto(VeederRootAnnex30Reconciliation r) =>
            new(
                r.Id,
                r.CompanyId,
                r.ReconciliationFolio,
                r.StorageTankId,
                r.TankCode,
                r.ReconciliationDate,
                r.OpeningInventoryLiters,
                r.TotalReceptionsPurchasedLiters,
                r.TotalDispensedLiters,
                r.TotalTransfersInLiters,
                r.TotalTransfersOutLiters,
                r.TheoreticalClosingInventoryLiters,
                r.PhysicalVeederRootClosingLiters,
                r.VolumeVarianceLiters,
                r.VariancePercentage,
                r.AverageTemperatureCelsius,
                r.CompensatedClosingInventory15CLiters,
                r.IsWithinSatTolerance,
                r.SatAnnex30JsonHash,
                r.DigitalSignatureSha256,
                r.AuditorComments,
                r.Status
            );
    }
}
