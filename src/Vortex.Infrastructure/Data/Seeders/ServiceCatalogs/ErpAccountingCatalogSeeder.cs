using Vortex.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

public static partial class ErpAccountingCatalogSeeder
{
    public static async Task SeedAsync(VortexDbContext dbContext, int companyId, CancellationToken ct = default)
    {
        if (await dbContext.SapAccountConcepts.AnyAsync(e => e.CompanyId == companyId))
            return;

        var sapConcepts = new List<SapAccountConcept>
        {
            new()
            {
                CompanyId = companyId,
                ConceptCode = "SAP-FLT-REV",
                ConceptName = "Ingresos por Flete Terrestre General",
                SapAccountCode = "4101-001-001",
                AccountType = "INGRESO",
                CostCenterSapCode = "CC-TRF-01",
                TaxIndicatorSap = "IVA_16_RET_4",
                IsActive = true,
                Description = "Cuenta concentradora de ingresos por flete y transportación consolidada."
            },
            new()
            {
                CompanyId = companyId,
                ConceptCode = "SAP-DSL-EXP",
                ConceptName = "Gasto Operativo Diésel Carretera",
                SapAccountCode = "5201-002-005",
                AccountType = "GASTO",
                CostCenterSapCode = "CC-DSL-MTY",
                TaxIndicatorSap = "IVA_16",
                IsActive = true,
                Description = "Gasto de combustible diésel cargado en ruta y autoconsumo."
            },
            new()
            {
                CompanyId = companyId,
                ConceptCode = "SAP-TOL-EXP",
                ConceptName = "Gasto Casetas de Peaje Tag IAVE",
                SapAccountCode = "5201-003-010",
                AccountType = "GASTO",
                CostCenterSapCode = "CC-PEAJES",
                TaxIndicatorSap = "EXENTO",
                IsActive = true,
                Description = "Peajes de autopistas de cuota amortizados por viaje."
            }
        };
        dbContext.SapAccountConcepts.AddRange(sapConcepts);

        var periods = new List<ErpAccountingPeriod>
        {
            new()
            {
                CompanyId = companyId,
                FiscalYear = 2026,
                PeriodMonth = 9,
                PeriodName = "Septiembre 2026",
                StartDateUtc = new DateTime(2026, 9, 1, 0, 0, 0, DateTimeKind.Utc),
                EndDateUtc = new DateTime(2026, 9, 30, 23, 59, 59, DateTimeKind.Utc),
                IsClosed = true,
                AllowAdjustmentEntries = false,
                ClosedBy = "CONTRALORIA.DIR",
                ClosedDateUtc = new DateTime(2026, 10, 5, 18, 0, 0, DateTimeKind.Utc)
            },
            new()
            {
                CompanyId = companyId,
                FiscalYear = 2026,
                PeriodMonth = 10,
                PeriodName = "Octubre 2026",
                StartDateUtc = new DateTime(2026, 10, 1, 0, 0, 0, DateTimeKind.Utc),
                EndDateUtc = new DateTime(2026, 10, 31, 23, 59, 59, DateTimeKind.Utc),
                IsClosed = false,
                AllowAdjustmentEntries = true
            }
        };
        dbContext.ErpAccountingPeriods.AddRange(periods);

        var vouchers = new List<InProcessAccountingVoucher>
        {
            new()
            {
                CompanyId = companyId,
                VoucherFolio = "POL-ING-2026-0041",
                VoucherType = "INGRESO",
                PeriodId = 2,
                VoucherDateUtc = DateTime.UtcNow.AddDays(-2),
                ConceptDescription = "Cobranza de Flete Cervecería Modelo - Factura 8812",
                TotalDebitMxn = 150000m,
                TotalCreditMxn = 150000m,
                IsBalanced = true,
                Status = "APLICADA",
                CreatedBy = "TESORERIA.OPS"
            },
            new()
            {
                CompanyId = companyId,
                VoucherFolio = "POL-EGR-2026-0089",
                VoucherType = "EGRESO",
                PeriodId = 2,
                VoucherDateUtc = DateTime.UtcNow.AddDays(-1),
                ConceptDescription = "Dispersión Nómina de Operadores Quincena 19",
                TotalDebitMxn = 380000m,
                TotalCreditMxn = 380000m,
                IsBalanced = true,
                Status = "EN_PROCESO",
                CreatedBy = "NOMINAS.DIR"
            },
            new()
            {
                CompanyId = companyId,
                VoucherFolio = "POL-DRY-2026-0105",
                VoucherType = "DIARIO",
                PeriodId = 2,
                VoucherDateUtc = DateTime.UtcNow,
                ConceptDescription = "Provisión de Mantenimiento Correctivo Unidad TR-405",
                TotalDebitMxn = 45000m,
                TotalCreditMxn = 45000m,
                IsBalanced = true,
                Status = "EN_PROCESO",
                CreatedBy = "TALLER.ADMIN"
            }
        };
        dbContext.InProcessAccountingVouchers.AddRange(vouchers);

        var budgets = new List<CorporateBudgetPlanning>
        {
            new()
            {
                CompanyId = companyId,
                FiscalYear = 2026,
                AccountId = 1,
                AccountCode = "5201-002-005",
                CostCenterCode = "CC-DSL-MTY",
                AllocatedBudgetMxn = 5000000m,
                ExecutedBudgetMxn = 3850000m,
                RemainingBudgetMxn = 1150000m,
                VariancePercentage = 77.0m,
                Notes = "Presupuesto anual de diésel terminal Monterrey."
            },
            new()
            {
                CompanyId = companyId,
                FiscalYear = 2026,
                AccountId = 2,
                AccountCode = "5201-003-010",
                CostCenterCode = "CC-PEAJES",
                AllocatedBudgetMxn = 2200000m,
                ExecutedBudgetMxn = 1680000m,
                RemainingBudgetMxn = 520000m,
                VariancePercentage = 76.36m,
                Notes = "Presupuesto de casetas corredores centro y norte."
            },
            new()
            {
                CompanyId = companyId,
                FiscalYear = 2026,
                AccountId = 3,
                AccountCode = "5301-001-001",
                CostCenterCode = "CC-MTTO-FLT",
                AllocatedBudgetMxn = 1800000m,
                ExecutedBudgetMxn = 1420000m,
                RemainingBudgetMxn = 380000m,
                VariancePercentage = 78.89m,
                Notes = "Mantenimiento preventivo y correctivo de tractocamiones."
            }
        };
        dbContext.CorporateBudgetPlannings.AddRange(budgets);

        var transfers = new List<InterAccountFundTransfer>
        {
            new()
            {
                CompanyId = companyId,
                TransferFolio = "TRF-INT-2026-0331",
                SourceBankAccountId = 1,
                SourceAccountNumber = "BBVA-Concentradora-8819",
                DestinationBankAccountId = 2,
                DestinationAccountNumber = "Santander-Dispersion-4011",
                TransferAmountMxn = 500000m,
                CurrencyCode = "MXN",
                ExchangeRate = 1.0m,
                TransferDateUtc = DateTime.UtcNow.AddDays(-3),
                BankingReference = "SPEI-992104921",
                Status = "APLICADO",
                AuthorizationUser = "DIR.FINANZAS",
                Remarks = "Fondeo para pago a permisionarios y nómina foránea."
            },
            new()
            {
                CompanyId = companyId,
                TransferFolio = "TRF-INT-2026-0332",
                SourceBankAccountId = 1,
                SourceAccountNumber = "BBVA-Concentradora-8819",
                DestinationBankAccountId = 3,
                DestinationAccountNumber = "Banorte-CajaChica-1092",
                TransferAmountMxn = 80000m,
                CurrencyCode = "MXN",
                ExchangeRate = 1.0m,
                TransferDateUtc = DateTime.UtcNow.AddDays(-1),
                BankingReference = "SPEI-992105541",
                Status = "APLICADO",
                AuthorizationUser = "TESORERIA.JEFE",
                Remarks = "Reposición de fondo fijo terminal Nuevo Laredo."
            }
        };
        dbContext.InterAccountFundTransfers.AddRange(transfers);

        var cutoffs = new List<FinancialBillingCutoff>
        {
            new()
            {
                CompanyId = companyId,
                CutoffFolio = "CUT-FIN-2026-09",
                CutoffDateUtc = new DateTime(2026, 9, 30, 23, 59, 59, DateTimeKind.Utc),
                CutoffType = "MENSUAL",
                PeriodYear = 2026,
                TotalOrdersCount = 1420,
                TotalBilledMxn = 28500000m,
                TotalCollectedMxn = 26100000m,
                PendingBalanceMxn = 2400000m,
                Status = "CONCILIADO",
                ApprovedBy = "DIR.FINANZAS"
            }
        };
        dbContext.FinancialBillingCutoffs.AddRange(cutoffs);

        var agingItems = new List<LogisticsAgingBalanceItem>
        {
            new()
            {
                CompanyId = companyId,
                ClientId = 101,
                ClientName = "Cervecería Modelo de México S de RL de CV",
                InvoiceId = 901,
                InvoiceFolio = "FAC-FLT-2026-8812",
                FiscalUuid = "A1B2C3D4-E5F6-7890-ABCD-EF1234567890",
                InvoiceDateUtc = DateTime.UtcNow.AddDays(-20),
                DueDateUtc = DateTime.UtcNow.AddDays(10),
                TotalAmountMxn = 232000m,
                CurrentBalanceMxn = 232000m,
                DaysOverdue = 0,
                AgingBucket = "CORRIENTE",
                LastPaymentDateUtc = null
            },
            new()
            {
                CompanyId = companyId,
                ClientId = 102,
                ClientName = "Ternium México SA de CV",
                InvoiceId = 902,
                InvoiceFolio = "FAC-FLT-2026-8740",
                FiscalUuid = "F5E4D3C2-B1A0-0987-DCBA-0987654321AB",
                InvoiceDateUtc = DateTime.UtcNow.AddDays(-45),
                DueDateUtc = DateTime.UtcNow.AddDays(-15),
                TotalAmountMxn = 485000m,
                CurrentBalanceMxn = 150000m,
                DaysOverdue = 15,
                AgingBucket = "1_30_DIAS",
                LastPaymentDateUtc = DateTime.UtcNow.AddDays(-5)
            }
        };
        dbContext.LogisticsAgingBalanceItems.AddRange(agingItems);

        var cards = new List<CorporateExpenseCard>
        {
            new()
            {
                CompanyId = companyId,
                CardNumberMasked = "****-****-****-4412",
                BankOrVendorName = "Lowe's México",
                CardType = "COMPRAS_MANTENIMIENTO",
                CreditLimitMxn = 100000m,
                CurrentBalanceMxn = 24500m,
                AssignedEmployeeId = 501,
                AssignedEmployeeName = "Roberto Garza (Jefe de Taller MTY)",
                ExpirationDateUtc = new DateTime(2028, 12, 31, 0, 0, 0, DateTimeKind.Utc),
                Status = "ACTIVA"
            },
            new()
            {
                CompanyId = companyId,
                CardNumberMasked = "****-****-****-9821",
                BankOrVendorName = "BBVA Corporate Visa",
                CardType = "GASTOS_OPERATIVOS",
                CreditLimitMxn = 50000m,
                CurrentBalanceMxn = 12800m,
                AssignedEmployeeId = 502,
                AssignedEmployeeName = "Juan Martínez (Operador Foráneo Master)",
                ExpirationDateUtc = new DateTime(2027, 8, 31, 0, 0, 0, DateTimeKind.Utc),
                Status = "ACTIVA"
            }
        };
        dbContext.CorporateExpenseCards.AddRange(cards);

        var assignments = new List<ExpenseCardAssignment>
        {
            new()
            {
                CompanyId = companyId,
                CardId = 1,
                CardNumberMasked = "****-****-****-4412",
                EmployeeId = 501,
                EmployeeName = "Roberto Garza",
                AssignmentDateUtc = DateTime.UtcNow.AddMonths(-3),
                ReleaseDateUtc = null,
                AssignedBy = "RH.DIRECTOR",
                DailySpendingLimitMxn = 20000m,
                IsPrimaryCard = true,
                Notes = "Asignación para refacciones menores de emergencia y ferretería."
            }
        };
        dbContext.ExpenseCardAssignments.AddRange(assignments);

        await dbContext.SaveChangesAsync();
    }
}
