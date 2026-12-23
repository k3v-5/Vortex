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
    private async Task SeedDemoPart04Async(CancellationToken cancellationToken)
    {

        var liq1 = new TripSettlement(
            id: 1,
            companyId: 1,
            folio: "LIQ-2026-0001",
            assignmentOrderId: 1,
            assignmentOrderFolio: "OA-1001",
            operatorId: 1,
            operatorName: "Juan Carlos Pérez Morales",
            unitId: 1,
            unitEconomicNumber: "T-101",
            initialOdometerKm: 120000m,
            finalOdometerKm: 120950m,
            routeDescription: "Monterrey -> Nuevo Laredo -> Monterrey")
        {
            BaseFreightAmount = 18500.00m,
            TotalBonusesAmount = 1200.00m,
            Status = "AUTORIZADA",
            BankDepositReference = "TRANSF-BBVA-88129",
            Comments = "Liquidación autorizada conforme a política estándar."
        };

        liq1.Expenses.Add(new TripSettlementExpense
        {
            Id = 1,
            TripSettlementId = 1,
            ExpenseType = "CASETA_PEAJE",
            Amount = 1450.00m,
            VoucherOrTicketNumber = "TK-NL-001928",
            ElectronicTagOrUuid = "TAG-IAVE-998822",
            HasElectronicInvoice = true,
            IsAuthorized = true,
            Notes = "Casetas autopista Laredo"
        });

        liq1.Expenses.Add(new TripSettlementExpense
        {
            Id = 2,
            TripSettlementId = 1,
            ExpenseType = "MANIOBRA",
            Amount = 600.00m,
            VoucherOrTicketNumber = "REC-MAN-4411",
            IsAuthorized = true,
            Notes = "Descarga en patio Laredo"
        });

        liq1.Advances.Add(new TripSettlementAdvance
        {
            Id = 1,
            TripSettlementId = 1,
            AdvanceDateUtc = DateTime.UtcNow.AddDays(-2),
            Amount = 3000.00m,
            PaymentMethod = "TRANSFERENCIA",
            ReferenceNumber = "ANT-00129",
            AuthorizedBy = "TESORERIA",
            Comments = "Anticipo de viáticos autorizado"
        });

        liq1.FuelSummary = new TripSettlementFuelSummary
        {
            Id = 1,
            TripSettlementId = 1,
            TotalLitersLoaded = 395.00m,
            TotalFuelCost = 9677.50m,
            ExpectedLiters = 395.83m,
            ActualEfficiencyKmPerLiter = 2.41m,
            TargetEfficiencyKmPerLiter = 2.40m,
            AuditStatus = "CONFORME",
            FuelDeductionAmount = 0m,
            FuelBonusAmount = 0m
        };
        liq1.RecalculateTotals();

        var liq2 = new TripSettlement(
            id: 2,
            companyId: 2,
            folio: "LIQ-2026-0002",
            assignmentOrderId: 4,
            assignmentOrderFolio: "OA-1004",
            operatorId: 3,
            operatorName: "Roberto Gómez Bolaños",
            unitId: 6,
            unitEconomicNumber: "RL-201",
            initialOdometerKm: 42000m,
            finalOdometerKm: 42650m,
            routeDescription: "Aguascalientes -> Nuevo Laredo (Madrina Automotriz)")
        {
            BaseFreightAmount = 24000.00m,
            TotalBonusesAmount = 1500.00m,
            Status = "EN_REVISION",
            Comments = "Liquidación con excelente rendimiento de combustible en flota Vortex Logistics."
        };

        liq2.Expenses.Add(new TripSettlementExpense
        {
            Id = 3,
            TripSettlementId = 2,
            ExpenseType = "CASETA_PEAJE",
            Amount = 2100.00m,
            VoucherOrTicketNumber = "TAG-PASE-88392",
            ElectronicTagOrUuid = "TAG-PASE-88392",
            HasElectronicInvoice = true,
            IsAuthorized = true,
            Notes = "Casetas vía Arco Norte y Carretera 57"
        });

        liq2.Advances.Add(new TripSettlementAdvance
        {
            Id = 2,
            TripSettlementId = 2,
            AdvanceDateUtc = DateTime.UtcNow.AddDays(-1),
            Amount = 2500.00m,
            PaymentMethod = "TRANSFERENCIA",
            ReferenceNumber = "ANT-RL-0044",
            AuthorizedBy = "TESORERIA",
            Comments = "Anticipo dentro de límite estricto Vortex ($3,000 MXN)"
        });

        liq2.FuelSummary = new TripSettlementFuelSummary
        {
            Id = 2,
            TripSettlementId = 2,
            TotalLitersLoaded = 240.00m,
            TotalFuelCost = 5880.00m,
            ExpectedLiters = 250.00m,
            ActualEfficiencyKmPerLiter = 2.71m,
            TargetEfficiencyKmPerLiter = 2.60m,
            AuditStatus = "EXCELENCIA_BONIFICABLE",
            FuelDeductionAmount = 0m,
            FuelBonusAmount = 122.50m 
        };
        liq2.TotalBonusesAmount += 122.50m;
        liq2.RecalculateTotals();

        _context.TripSettlements.AddRange(liq1, liq2);


        var fuel1 = new FuelLoad(1, 1, "CD-2026-0001", 1, "T-101", 1, "Juan Carlos Pérez Morales", 120400m, 200m, 24.50m, "AUTOCONSUMO_PATIO", "Patio Central Monterrey")
        {
            AssignmentOrderId = 1,
            FuelType = "DIESEL_UBA",
            Status = "CONCILIADA",
            Voucher = new SettlementFuelVoucher
            {
                Id = 1,
                FuelLoadId = 1,
                VoucherNumber = "V-2026-0010",
                AuthorizedLiters = 200m,
                MaxAmountAuthorized = 5684.00m,
                ExpirationDateUtc = DateTime.UtcNow.AddDays(5),
                IsRedeemed = true,
                RedeemedAtUtc = DateTime.UtcNow.AddDays(-2),
                AuthorizedBy = "DISPATCHER"
            }
        };

        var fuel2 = new FuelLoad(2, 1, "CD-2026-0002", 1, "T-101", 1, "Juan Carlos Pérez Morales", 120950m, 195m, 24.60m, "ESTACION_CONVENIO", "Gasolinera El Parador Matehuala")
        {
            AssignmentOrderId = 1,
            FuelType = "DIESEL_UBA",
            StationCity = "Matehuala, S.L.P.",
            TicketOrInvoiceUuid = "UUID-GAS-88192-MATEHUALA",
            Status = "CONCILIADA"
        };

        var fuel3 = new FuelLoad(3, 2, "CD-2026-0003", 6, "RL-201", 3, "Roberto Gómez Bolaños", 42300m, 240m, 24.50m, "AUTOCONSUMO_PATIO", "Terminal Logística Aguascalientes")
        {
            AssignmentOrderId = 4,
            FuelType = "DIESEL_UBA",
            StationCity = "Aguascalientes, Ags.",
            Status = "CONCILIADA",
            Voucher = new SettlementFuelVoucher
            {
                Id = 2,
                FuelLoadId = 3,
                VoucherNumber = "V-RL-0044",
                AuthorizedLiters = 240m,
                MaxAmountAuthorized = 6816.00m,
                ExpirationDateUtc = DateTime.UtcNow.AddDays(7),
                IsRedeemed = true,
                RedeemedAtUtc = DateTime.UtcNow.AddDays(-1),
                AuthorizedBy = "SISTEMA"
            }
        };

        _context.FuelLoads.AddRange(fuel1, fuel2, fuel3);
    }
}
