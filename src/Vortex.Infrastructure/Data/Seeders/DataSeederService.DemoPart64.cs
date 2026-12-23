using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

public partial class DataSeederService
{
    private async Task SeedDemoPart64Async(CancellationToken cancellationToken)
    {

        if (!await _context.FuelStationConvenios.AnyAsync(cancellationToken))
        {
            var fuelStat1 = new FuelStationConvenio
            {
                CompanyId = 1,
                StationCode = "EST-001",
                Name = "Gasolinera El Crucero Monterrey",
                ProviderType = FuelProviderType.Pemex,
                CorporateName = "Combustibles del Norte S.A. de C.V.",
                TaxIdRfc = "CNO981014AB1",
                Address = "Carretera a Laredo Km 24.5",
                City = "Monterrey",
                State = "Nuevo León",
                ContactPhone = "81-8300-1122",
                ContactEmail = "ventas@cruceromty.com",
                AgreedDieselPrice = 23.50m,
                AgreedUreaPrice = 12.00m,
                CorporateDiscountPerLiter = 0.40m,
                Latitude = 25.789100m,
                Longitude = -100.298400m,
                OperatingHours = "24 Horas",
                IsActive = true
            };

            var fuelStat2 = new FuelStationConvenio
            {
                CompanyId = 2,
                StationCode = "EST-002",
                Name = "Petro Seven Saltillo Express",
                ProviderType = FuelProviderType.Edenred,
                CorporateName = "Servicios Petro Seven S.A. de C.V.",
                TaxIdRfc = "PSE020315XX9",
                Address = "Periférico Luis Echeverría 1900",
                City = "Saltillo",
                State = "Coahuila",
                ContactPhone = "844-415-8899",
                ContactEmail = "convenios@petroseven.com.mx",
                AgreedDieselPrice = 23.10m,
                AgreedUreaPrice = 11.80m,
                CorporateDiscountPerLiter = 0.50m,
                Latitude = 25.432100m,
                Longitude = -101.002200m,
                OperatingHours = "24 Horas",
                IsActive = true
            };

            _context.FuelStationConvenios.AddRange(fuelStat1, fuelStat2);
            await _context.SaveChangesAsync(cancellationToken);

            var dieselVouch1 = new DieselFuelVoucher
            {
                CompanyId = 1,
                Folio = "VAL-2026-0001",
                UnitId = 1,
                UnitCode = "T-101",
                DriverId = 1,
                DriverFullName = "Carlos Mendoza Rivera",
                TripId = 1,
                TripFolio = "TRIP-2026-001",
                StationId = fuelStat1.Id,
                StationName = fuelStat1.Name,
                FuelType = "Diesel",
                AuthorizedLiters = 400m,
                UnitPrice = 23.50m,
                SubtotalAmount = 9400.00m,
                IepsAmount = 260.00m,
                IvaAmount = 1545.60m,
                EstimatedTotalAmount = 11205.60m,
                Odometer = 145200m,
                IsFullTankAllowed = false,
                Status = FuelVoucherStatus.Conciliado,
                DigitalSecurityHashSha256 = "a1b2c3d4e5f6789012345678abcdef0123456789abcdef0123456789abcdef01",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-2)
            };

            var dieselVouch2 = new DieselFuelVoucher
            {
                CompanyId = 1,
                Folio = "VAL-2026-0002",
                UnitId = 2,
                UnitCode = "T-102",
                DriverId = 2,
                DriverFullName = "Roberto González Lara",
                TripId = 2,
                TripFolio = "TRIP-2026-002",
                StationId = fuelStat1.Id,
                StationName = fuelStat1.Name,
                FuelType = "Diesel",
                AuthorizedLiters = 550m,
                UnitPrice = 23.50m,
                SubtotalAmount = 12925.00m,
                IepsAmount = 357.50m,
                IvaAmount = 2125.20m,
                EstimatedTotalAmount = 15407.70m,
                Odometer = 189400m,
                IsFullTankAllowed = true,
                Status = FuelVoucherStatus.Emitido,
                DigitalSecurityHashSha256 = "b2c3d4e5f6a1789012345678abcdef0123456789abcdef0123456789abcdef02",
                CreatedAtUtc = DateTime.UtcNow.AddHours(-10)
            };

            var dieselVouch3 = new DieselFuelVoucher
            {
                CompanyId = 2,
                Folio = "VAL-2026-0003",
                UnitId = 3,
                UnitCode = "T-201",
                DriverId = 3,
                DriverFullName = "Miguel Ángel Torres Ortiz",
                TripId = 3,
                TripFolio = "TRIP-2026-003",
                StationId = fuelStat2.Id,
                StationName = fuelStat2.Name,
                FuelType = "Diesel",
                AuthorizedLiters = 600m,
                UnitPrice = 23.10m,
                SubtotalAmount = 13860.00m,
                IepsAmount = 390.00m,
                IvaAmount = 2280.00m,
                EstimatedTotalAmount = 16530.00m,
                Odometer = 215300m,
                IsFullTankAllowed = false,
                RequiresApproval = false,
                ApprovedBy = "GERENCIA_OPERACIONES",
                ApprovedAtUtc = DateTime.UtcNow.AddDays(-1),
                Status = FuelVoucherStatus.Autorizado,
                DigitalSecurityHashSha256 = "c3d4e5f6a1b2789012345678abcdef0123456789abcdef0123456789abcdef03",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-1)
            };

            var dieselVouch4 = new DieselFuelVoucher
            {
                CompanyId = 2,
                Folio = "VAL-2026-0004",
                UnitId = 4,
                UnitCode = "T-202",
                DriverId = 4,
                DriverFullName = "Juan Manuel Pérez Delgado",
                TripId = 4,
                TripFolio = "TRIP-2026-004",
                StationId = fuelStat2.Id,
                StationName = fuelStat2.Name,
                FuelType = "Diesel",
                AuthorizedLiters = 750m,
                UnitPrice = 23.10m,
                SubtotalAmount = 17325.00m,
                IepsAmount = 487.50m,
                IvaAmount = 2850.00m,
                EstimatedTotalAmount = 20662.50m,
                Odometer = 98200m,
                IsFullTankAllowed = false,
                Status = FuelVoucherStatus.Conciliado,
                DigitalSecurityHashSha256 = "d4e5f6a1b2c3789012345678abcdef0123456789abcdef0123456789abcdef04",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-3)
            };

            _context.DieselFuelVouchers.AddRange(dieselVouch1, dieselVouch2, dieselVouch3, dieselVouch4);
            await _context.SaveChangesAsync(cancellationToken);

            var fuelChrg1 = new FuelCharge
            {
                CompanyId = 1,
                Folio = "CRG-2026-0001",
                FuelVoucherId = dieselVouch1.Id,
                UnitId = 1,
                UnitCode = "T-101",
                DriverId = 1,
                DriverFullName = "Carlos Mendoza Rivera",
                TripId = 1,
                TripFolio = "TRIP-2026-001",
                StationId = fuelStat1.Id,
                StationName = fuelStat1.Name,
                TicketNumber = "TKT-99281",
                FuelType = "Diesel",
                LitersCharged = 400m,
                UnitPrice = 23.50m,
                SubtotalAmount = 9400.00m,
                IepsAmount = 260.00m,
                IvaAmount = 1545.60m,
                TotalAmount = 11205.60m,
                Odometer = 145210m,
                Status = FuelChargeStatus.ConciliadoTotal,
                DispatchedAtUtc = DateTime.UtcNow.AddDays(-2).AddHours(2)
            };

            var fuelChrg2 = new FuelCharge
            {
                CompanyId = 1,
                Folio = "CRG-2026-0002",
                UnitId = 5,
                UnitCode = "T-103",
                DriverId = 5,
                DriverFullName = "Arturo Vidal Peña",
                StationId = fuelStat1.Id,
                StationName = fuelStat1.Name,
                TicketNumber = "TKT-99312",
                FuelType = "Diesel",
                LitersCharged = 300m,
                UnitPrice = 23.50m,
                SubtotalAmount = 7050.00m,
                IepsAmount = 195.00m,
                IvaAmount = 1159.20m,
                TotalAmount = 8404.20m,
                Odometer = 112000m,
                Status = FuelChargeStatus.Pendiente,
                DispatchedAtUtc = DateTime.UtcNow.AddHours(-4)
            };

            var fuelChrg3 = new FuelCharge
            {
                CompanyId = 2,
                Folio = "CRG-2026-0003",
                FuelVoucherId = dieselVouch4.Id,
                UnitId = 4,
                UnitCode = "T-202",
                DriverId = 4,
                DriverFullName = "Juan Manuel Pérez Delgado",
                TripId = 4,
                TripFolio = "TRIP-2026-004",
                StationId = fuelStat2.Id,
                StationName = fuelStat2.Name,
                TicketNumber = "EDN-449102",
                CardNumber = "7004-9912-3341-8890",
                FuelType = "Diesel",
                LitersCharged = 750m,
                UnitPrice = 23.10m,
                SubtotalAmount = 17325.00m,
                IepsAmount = 487.50m,
                IvaAmount = 2850.00m,
                TotalAmount = 20662.50m,
                Odometer = 98200m,
                Status = FuelChargeStatus.DispersadoLiquidacion,
                SettlementFolio = "LIQ-2026-0089",
                DispersedAtUtc = DateTime.UtcNow.AddDays(-1),
                DispatchedAtUtc = DateTime.UtcNow.AddDays(-3).AddHours(3)
            };

            _context.FuelCharges.AddRange(fuelChrg1, fuelChrg2, fuelChrg3);
            await _context.SaveChangesAsync(cancellationToken);

            var fuelBatch1 = new FuelLayoutImportBatch
            {
                CompanyId = 2,
                BatchFolio = "LAY-2026-0001",
                ProviderType = FuelProviderType.Edenred,
                OriginalFileName = "Consumos_Edenred_Semana41.xlsx",
                TotalRecords = 15,
                TotalLiters = 8450m,
                TotalAmount = 226460.00m,
                MatchedRecords = 14,
                UnmatchedRecords = 1,
                Status = "Procesado",
                ProcessedBy = "SISTEMAS_FLEET",
                ProcessedAtUtc = DateTime.UtcNow.AddDays(-1)
            };

            _context.FuelLayoutImportBatches.Add(fuelBatch1);

            var fuelRec1 = new FuelVoucherChargeReconciliation
            {
                CompanyId = 1,
                ReconciliationFolio = "REC-2026-0001",
                FuelVoucherId = dieselVouch1.Id,
                FuelChargeId = fuelChrg1.Id,
                VoucherLiters = 400m,
                ChargedLiters = 400m,
                LiterVariance = 0.0m,
                VoucherAmount = 11205.60m,
                ChargedAmount = 11205.60m,
                AmountVariance = 0.0m,
                Status = FuelReconciliationStatus.Exacto,
                ChargeToDriver = false,
                AmountChargedToDriver = 0m,
                DiscrepancyReason = "Carga exacta conforme al vale emitido.",
                EvaluatedBy = "AUDITORIA_COMBUSTIBLE",
                EvaluatedAtUtc = DateTime.UtcNow.AddDays(-2).AddHours(4)
            };

            _context.FuelVoucherChargeReconciliations.Add(fuelRec1);
        }
    }
}
