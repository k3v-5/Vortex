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
    private async Task SeedDemoPart46Async(CancellationToken cancellationToken)
    {

        var f49Fund1 = new PettyCashFund
        {
            CompanyId = 1,
            FundCode = "CC-MTY-01",
            FundName = "Caja Chica Patio Central Monterrey",
            CustodianEmployeeId = 10,
            CustodianFullName = "Lic. Roberto Garza",
            AssignedLimitAmount = 25000.00m,
            CurrentBalance = 18450.00m,
            PendingReplenishmentAmount = 6550.00m,
            Status = "ACTIVA",
            GeneralLedgerAccount = "1105-001-001",
            BankAccountId = 1,
            OperatingYardCode = "PATIO-MTY",
            Notes = "Fondo fijo de operaciones menores en patio y maniobras de emergencia."
        };

        var f49Fund2 = new PettyCashFund
        {
            CompanyId = 2,
            FundCode = "CC-LDO-01",
            FundName = "Fondo Fijo Terminal Nuevo Laredo (Seguridad / FAST)",
            CustodianEmployeeId = 20,
            CustodianFullName = "C.P. Mónica Villarreal",
            AssignedLimitAmount = 50000.00m,
            CurrentBalance = 36200.00m,
            PendingReplenishmentAmount = 13800.00m,
            Status = "ACTIVA",
            GeneralLedgerAccount = "1105-002-001",
            BankAccountId = 2,
            OperatingYardCode = "PATIO-LDO",
            Notes = "Fondo sujeto a políticas estrictas Control Interno y arqueo quincenal."
        };

        var f49Cat1 = new PettyCashExpenseCategory
        {
            CompanyId = 1,
            CategoryCode = "MANIOBRAS_PATIO",
            CategoryName = "Maniobras Locales y Carga/Descarga Urgente",
            GeneralLedgerAccount = "6100-001-010",
            RequiresCfdiProof = false,
            RequiresManagerAuthorization = true,
            MaximumAmountAllowed = 3000.00m,
            IsActive = true
        };

        var f49Cat2 = new PettyCashExpenseCategory
        {
            CompanyId = 1,
            CategoryCode = "REFACCIONES_MENORES",
            CategoryName = "Tornillería, Abrazaderas y Focos de Emergencia",
            GeneralLedgerAccount = "6100-002-005",
            RequiresCfdiProof = true,
            RequiresManagerAuthorization = false,
            MaximumAmountAllowed = 2000.00m,
            IsActive = true
        };

        var f49Cat3 = new PettyCashExpenseCategory
        {
            CompanyId = 1,
            CategoryCode = "PAPELERIA_OFICINA",
            CategoryName = "Copias, Sellos y Papelería de Patio",
            GeneralLedgerAccount = "6100-003-001",
            RequiresCfdiProof = true,
            RequiresManagerAuthorization = false,
            MaximumAmountAllowed = 800.00m,
            IsActive = true
        };

        var f49Cat4 = new PettyCashExpenseCategory
        {
            CompanyId = 2,
            CategoryCode = "SELLOS_SEGURIDAD",
            CategoryName = "Sellos de Seguridad de Perno ISO 17712",
            GeneralLedgerAccount = "6100-004-001",
            RequiresCfdiProof = true,
            RequiresManagerAuthorization = true,
            MaximumAmountAllowed = 500.00m,
            IsActive = true
        };

        var f49Tx1 = new PettyCashTransaction
        {
            CompanyId = 1,
            PettyCashFund = f49Fund1,
            TransactionFolio = "MOV-CC-2026-00001",
            TransactionDateUtc = DateTime.UtcNow.AddDays(-3),
            TransactionType = "GASTO_COMPROBADO",
            ExpenseCategory = f49Cat2,
            BeneficiaryName = "Refaccionaria Pesada del Norte S.A.",
            SupplierRfc = "RPN980512AB3",
            SupplierName = "Refaccionaria Pesada del Norte S.A.",
            ConceptDescription = "Compra de abrazadera de mofle y par de focos LED calavera tracto T-101",
            Subtotal = 301.72m,
            TaxAmount = 48.28m,
            RetainedTaxAmount = 0m,
            TotalAmount = 350.00m,
            Status = "COMPROBADO",
            ProofTicketFolio = "FAC-A-99120",
            CfdiUuid = "11111111-2222-3333-4444-555555555555",
            RequiresWorkOrder = true,
            UnitEconomicNumber = "T-101",
            Notes = "Reemplazo de focos fundidos previo a viaje."
        };

        var f49Tx2 = new PettyCashTransaction
        {
            CompanyId = 1,
            PettyCashFund = f49Fund1,
            TransactionFolio = "MOV-CC-2026-00002",
            TransactionDateUtc = DateTime.UtcNow.AddDays(-1),
            TransactionType = "VALE_PROVISIONAL",
            ExpenseCategory = f49Cat1,
            BeneficiaryEmployeeId = 1,
            BeneficiaryName = "Juan Pérez González",
            ConceptDescription = "Anticipo en efectivo para pago de cargadores en descarga nocturna",
            Subtotal = 1200.00m,
            TaxAmount = 0m,
            RetainedTaxAmount = 0m,
            TotalAmount = 1200.00m,
            Status = "PENDIENTE_COMPROBAR",
            ProofTicketFolio = "VALE-PROV-0042",
            RequiresWorkOrder = false,
            Notes = "Vale con vigencia de 5 días hábiles conforme a política."
        };

        var f49Tx3 = new PettyCashTransaction
        {
            CompanyId = 2,
            PettyCashFund = f49Fund2,
            TransactionFolio = "MOV-CC-2026-00003",
            TransactionDateUtc = DateTime.UtcNow.AddHours(-6),
            TransactionType = "GASTO_COMPROBADO",
            ExpenseCategory = f49Cat4,
            BeneficiaryName = "Suministros Industriales Laredo S.A.",
            SupplierRfc = "SIL030415KZ9",
            SupplierName = "Suministros Industriales Laredo S.A.",
            ConceptDescription = "Compra de 10 sellos de seguridad de perno ISO 17712 para cajas Seguridad",
            Subtotal = 413.79m,
            TaxAmount = 66.21m,
            RetainedTaxAmount = 0m,
            TotalAmount = 480.00m,
            Status = "AUTORIZADO",
            AuthorizedBy = "C.P. Mónica Villarreal",
            AuthorizedAtUtc = DateTime.UtcNow.AddHours(-5),
            ProofTicketFolio = "CFDI-B-8831",
            CfdiUuid = "AAAAAAAA-BBBB-CCCC-DDDD-EEEEEEEEEEEE",
            RequiresWorkOrder = false,
            Notes = "Aprobado con doble firma conforme a política Control Interno."
        };

        var f49Replenishment1 = new PettyCashReplenishment
        {
            CompanyId = 1,
            PettyCashFund = f49Fund1,
            ReplenishmentFolio = "REP-CC-2026-00001",
            RequestDateUtc = DateTime.UtcNow.AddDays(-2),
            RequestedBy = "Lic. Roberto Garza",
            TotalExpensesCount = 4,
            TotalReplenishmentAmount = 6550.00m,
            Status = "SOLICITADA",
            Notes = "Reposición programada al alcanzar umbral del 30%."
        };

        var f49Audit1 = new PettyCashAuditCount
        {
            CompanyId = 1,
            PettyCashFund = f49Fund1,
            AuditFolio = "ARQ-CC-2026-00001",
            AuditDateUtc = DateTime.UtcNow.AddDays(-4),
            AuditorName = "C.P. Fernando Valdés (Contraloría)",
            CashCountedAmount = 18450.00m,
            PendingVouchersAmount = 1200.00m,
            PendingInvoicesAmount = 5350.00m,
            TotalPhysicalBalance = 25000.00m,
            BookBalance = 25000.00m,
            DifferenceAmount = 0.00m,
            AuditResult = "CUADRADA",
            CustodianSignatureToken = "TOKEN-FIRMA-GARZA-CUSTODIO",
            AuditorSignatureToken = "TOKEN-FIRMA-VALDES-AUDITOR",
            Notes = "Arqueo mensual ordinario sin diferencias encontradas."
        };

        _context.PettyCashFunds.AddRange(f49Fund1, f49Fund2);
        _context.PettyCashExpenseCategories.AddRange(f49Cat1, f49Cat2, f49Cat3, f49Cat4);
        _context.PettyCashTransactions.AddRange(f49Tx1, f49Tx2, f49Tx3);
        _context.PettyCashReplenishments.Add(f49Replenishment1);
        _context.PettyCashAuditCounts.Add(f49Audit1);
    }
}
