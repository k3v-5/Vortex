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
    private async Task SeedDemoPart65Async(CancellationToken cancellationToken)
    {

        if (!_context.DriverPayrollSettlements.Any())
        {
            var paySettlement1 = new DriverPayrollSettlement
            {
                CompanyId = 1,
                SettlementFolio = "LIQ-2026-000501",
                PeriodNumber = 42,
                PeriodStartDateUtc = DateTime.UtcNow.AddDays(-7),
                PeriodEndDateUtc = DateTime.UtcNow.AddDays(-1),
                DriverEmployeeId = 1,
                DriverFullName = "Juan Manuel Pérez Delgado",
                DriverRfc = "PEDJ8504128N2",
                TractorUnitCode = "TR-101",
                SettlementDateUtc = DateTime.UtcNow.AddDays(-1),
                TripsCount = 2,
                TotalLoadedKm = 1450m,
                TotalEmptyKm = 250m,
                TotalDistanceKm = 1700m,
                InitialOdometer = 124000m,
                FinalOdometer = 125700m,
                ActualDieselLiters = 680m,
                ExpectedDieselLiters = 700m,
                DieselYieldKmPerLiter = 2.50m,
                TargetYieldKmPerLiter = 2.42m,
                FreightTotalBilled = 85000.00m,
                TripBaseSalary = 4500.00m,
                MileageCommissions = 5100.00m,
                PerformanceBonuses = 1250.00m,
                ExtraordinaryReimbursements = 850.00m,
                TotalPerceptions = 11700.00m,
                AdvanceAmortizations = 3500.00m,
                DieselExcessDeductions = 0.00m,
                TollDiscrepancyDeductions = 0.00m,
                YardAndDamageDeductions = 0.00m,
                PersonalLoanDeductions = 500.00m,
                SavingsFundDeductions = 300.00m,
                TaxWithholdings = 1150.00m,
                TotalDeductions = 5450.00m,
                NetPayableAmount = 6250.00m,
                NetFiscalAmount = 4375.00m,
                NetNonFiscalAmount = 1875.00m,
                Currency = "MXN",
                Status = DriverPayrollSettlementStatus.Authorized,
                AuthorizedByUser = "JEFE_LIQUIDACIONES_MTY",
                AuthorizedAtUtc = DateTime.UtcNow.AddDays(-1).AddHours(2),
                DigitalSecurityHashSha256 = "c89f54b6118d8442a969f626a57cb76131c93774fcf37eb1568e64c3995f5647"
            };

            var paySettlement2 = new DriverPayrollSettlement
            {
                CompanyId = 2,
                SettlementFolio = "LIQ-2026-000502",
                PeriodNumber = 42,
                PeriodStartDateUtc = DateTime.UtcNow.AddDays(-7),
                PeriodEndDateUtc = DateTime.UtcNow.AddDays(-1),
                DriverEmployeeId = 2,
                DriverFullName = "Roberto Carlos Treviño Garza",
                DriverRfc = "TEGR8011037U1",
                TractorUnitCode = "TR-102",
                SettlementDateUtc = DateTime.UtcNow,
                TripsCount = 1,
                TotalLoadedKm = 1150m,
                TotalEmptyKm = 100m,
                TotalDistanceKm = 1250m,
                InitialOdometer = 88200m,
                FinalOdometer = 89450m,
                ActualDieselLiters = 520m,
                ExpectedDieselLiters = 500m,
                DieselYieldKmPerLiter = 2.40m,
                TargetYieldKmPerLiter = 2.50m,
                FreightTotalBilled = 62000.00m,
                TripBaseSalary = 4200.00m,
                MileageCommissions = 3750.00m,
                PerformanceBonuses = 0.00m,
                ExtraordinaryReimbursements = 400.00m,
                TotalPerceptions = 8350.00m,
                AdvanceAmortizations = 2500.00m,
                DieselExcessDeductions = 490.00m,
                TollDiscrepancyDeductions = 0.00m,
                YardAndDamageDeductions = 0.00m,
                PersonalLoanDeductions = 0.00m,
                SavingsFundDeductions = 250.00m,
                TaxWithholdings = 820.00m,
                TotalDeductions = 4060.00m,
                NetPayableAmount = 4290.00m,
                NetFiscalAmount = 3003.00m,
                NetNonFiscalAmount = 1287.00m,
                Currency = "MXN",
                Status = DriverPayrollSettlementStatus.Calculated,
                DigitalSecurityHashSha256 = "d92a18e547bc863118cf9426f30a57e31c83774fcf37eb1568e64c3995f5648"
            };

            _context.DriverPayrollSettlements.AddRange(paySettlement1, paySettlement2);
            await _context.SaveChangesAsync(cancellationToken);

            var payBonus1 = new DriverSettlementBonusDetail
            {
                CompanyId = 1,
                DriverPayrollSettlementId = paySettlement1.Id,
                BonusType = DriverSettlementBonusType.DieselEconomyBonus,
                BonusDescription = "Incentivo por Eficiencia de Combustible (2.50 km/L)",
                TargetMetricValue = 2.42m,
                ActualMetricValue = 2.50m,
                BonusAmount = 750.00m,
                ApprovedByUser = "GERENTE_FLOTA",
                IsFiscalExempt = false
            };

            var payBonus2 = new DriverSettlementBonusDetail
            {
                CompanyId = 1,
                DriverPayrollSettlementId = paySettlement1.Id,
                BonusType = DriverSettlementBonusType.OnTimeDeliveryBonus,
                BonusDescription = "Bono por Puntualidad de Cita en Destino Nuevo Laredo",
                TargetMetricValue = 100m,
                ActualMetricValue = 100m,
                BonusAmount = 500.00m,
                ApprovedByUser = "SUPERVISOR_TRAFICO",
                IsFiscalExempt = false
            };

            _context.DriverSettlementBonusDetails.AddRange(payBonus1, payBonus2);

            var payExpense1 = new DriverSettlementExpenseLine
            {
                CompanyId = 1,
                DriverPayrollSettlementId = paySettlement1.Id,
                ExpenseCategory = DriverSettlementExpenseCategory.ScaleWeighing,
                TicketInvoiceNumber = "BAS-2026-9901",
                StationOrVendorName = "Báscula Carretera MTY-NLD",
                ExpenseAmount = 350.00m,
                IsReimbursable = true,
                VoucherFolio = "VMN-2026-00301",
                ApprovedByUser = "AUDITOR_GASTOS"
            };

            var payExpense2 = new DriverSettlementExpenseLine
            {
                CompanyId = 1,
                DriverPayrollSettlementId = paySettlement1.Id,
                ExpenseCategory = DriverSettlementExpenseCategory.LocalManeuver,
                TicketInvoiceNumber = "MAN-2026-8812",
                StationOrVendorName = "Maniobras de Patio Laredo Express",
                ExpenseAmount = 500.00m,
                IsReimbursable = true,
                VoucherFolio = "VMN-2026-00302",
                ApprovedByUser = "AUDITOR_GASTOS"
            };

            _context.DriverSettlementExpenseLines.AddRange(payExpense1, payExpense2);

            var payDoc1 = new DriverSettlementDocumentAudit
            {
                CompanyId = 1,
                DriverPayrollSettlementId = paySettlement1.Id,
                TripFolio = "VIAJE-2026-00401",
                DocumentType = "POD_FIRMADO_CLIENTE",
                IsPhysicallyReceived = true,
                DigitalFileHash = "sha256-pod-client-valid-001",
                AuditedByUser = "CONTROL_DOCUMENTAL_MTY",
                IsApprovedForSettlement = true
            };

            var payDoc2 = new DriverSettlementDocumentAudit
            {
                CompanyId = 2,
                DriverPayrollSettlementId = paySettlement2.Id,
                TripFolio = "VIAJE-2026-00402",
                DocumentType = "POD_FIRMADO_CLIENTE",
                IsPhysicallyReceived = true,
                DigitalFileHash = "sha256-pod-client-valid-002",
                AuditedByUser = "CONTROL_DOCUMENTAL_NLD",
                IsApprovedForSettlement = true
            };

            _context.DriverSettlementDocumentAudits.AddRange(payDoc1, payDoc2);

            var payBatch1 = new DriverSettlementBankBatch
            {
                CompanyId = 1,
                BatchFolio = "SPEI-2026-000101",
                BankCode = DriverSettlementBankCode.Banorte,
                SourceAccount = "0192837465",
                SettlementsCount = 1,
                TotalAmountDisbursed = 6250.00m,
                LayoutFileName = "BANORTE_LIQ_20261014.txt",
                LayoutContentToken = "TOKEN-SPEI-998811",
                DispersedByUser = "TESORERIA_CENTRAL",
                Status = "CONFIRMADO_BANXICO"
            };

            _context.DriverSettlementBankBatches.Add(payBatch1);
        }
    }
}
