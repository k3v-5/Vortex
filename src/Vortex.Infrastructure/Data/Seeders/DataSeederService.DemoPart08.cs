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
    private async Task SeedDemoPart08Async(CancellationToken cancellationToken)
    {

        var stmt1 = new BankStatementItem
        {
            Id = 1,
            CompanyId = 1,
            BankAccountId = 1,
            BankAccountAlias = "Concentradora BBVA Monterrey",
            BankReference = "DEP-SPEI-001",
            OperationDateUtc = DateTime.UtcNow.AddDays(-2),
            ValueDateUtc = DateTime.UtcNow.AddDays(-2),
            MovementType = "ABONO",
            Amount = 45000.0m,
            Concept = "ABONO SPEI DEPOSITO CLIENTE FME910712ABC",
            SpeiTrackingKey = "SPEI-BBVA-8821004",
            Status = "CONCILIADO_AUTOMATICO",
            BankReconciliationRecordId = 1,
            MatchedBankMovementId = 1,
            MatchedAtUtc = DateTime.UtcNow.AddDays(-1),
            MatchedBy = "SISTEMA_AUTO_MATCH"
        };

        var stmt2 = new BankStatementItem
        {
            Id = 2,
            CompanyId = 1,
            BankAccountId = 1,
            BankAccountAlias = "Concentradora BBVA Monterrey",
            BankReference = "CARGO-SPEI-002",
            OperationDateUtc = DateTime.UtcNow.AddDays(-1),
            ValueDateUtc = DateTime.UtcNow.AddDays(-1),
            MovementType = "CARGO",
            Amount = 32500.0m,
            Concept = "CARGO SPEI PAGO OPERADOR LIQ-2026-0001",
            SpeiTrackingKey = "SPEI-882310492",
            Status = "CONCILIADO_AUTOMATICO",
            BankReconciliationRecordId = 1,
            MatchedBankMovementId = 2,
            MatchedAtUtc = DateTime.UtcNow.AddDays(-1),
            MatchedBy = "SISTEMA_AUTO_MATCH"
        };

        var stmt3 = new BankStatementItem
        {
            Id = 3,
            CompanyId = 1,
            BankAccountId = 1,
            BankAccountAlias = "Concentradora BBVA Monterrey",
            BankReference = "COM-BANC-003",
            OperationDateUtc = DateTime.UtcNow.AddDays(-1),
            ValueDateUtc = DateTime.UtcNow.AddDays(-1),
            MovementType = "CARGO",
            Amount = 350.0m,
            Concept = "COMISION BANCARIA MANEJO DE CUENTA ELECTRONICA",
            SpeiTrackingKey = "COM-BBVA-0291",
            Status = "PENDIENTE"
        };

        var stmt4 = new BankStatementItem
        {
            Id = 4,
            CompanyId = 2,
            BankAccountId = 2,
            BankAccountAlias = "Operativa Banorte Bajío",
            BankReference = "DEP-SPEI-004",
            OperationDateUtc = DateTime.UtcNow,
            ValueDateUtc = DateTime.UtcNow,
            MovementType = "ABONO",
            Amount = 60000.0m,
            Concept = "PAGO FACTURA ANTICIPADA LCB150320KL9",
            SpeiTrackingKey = "SPEI-992144510",
            Status = "PENDIENTE"
        };

        var rec1 = new BankReconciliationRecord
        {
            Id = 1,
            CompanyId = 1,
            BankAccountId = 1,
            BankAccountAlias = "Concentradora BBVA Monterrey",
            Folio = "CONC-2026-02-001",
            PeriodYear = 2026,
            PeriodMonth = 2,
            PeriodStartDateUtc = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc),
            PeriodEndDateUtc = new DateTime(2026, 2, 28, 23, 59, 59, DateTimeKind.Utc),
            InitialStatementBalance = 100000.0m,
            FinalStatementBalance = 112500.0m,
            InitialBookBalance = 100000.0m,
            FinalBookBalance = 112150.0m,
            DifferenceAmount = 350.0m,
            ReconciledItemsCount = 2,
            TotalStatementItemsCount = 3,
            Status = "CONCILIANDO",
            AuditNotes = "Conciliación mensual en progreso. Pendiente ajuste de comisión bancaria de $350.00."
        };

        rec1.Matches.Add(new BankReconciliationMatch
        {
            Id = 1,
            BankReconciliationRecordId = 1,
            BankMovementId = 1,
            BankStatementItemId = 1,
            StatementAmount = 45000.0m,
            BookAmount = 45000.0m,
            VarianceAmount = 0.0m,
            MatchType = "AUTOMATICO_EXACTO_REFERENCIA",
            Status = "CONCILIADO",
            AuthorizedBy = "SISTEMA_AUTO_MATCH"
        });

        rec1.Matches.Add(new BankReconciliationMatch
        {
            Id = 2,
            BankReconciliationRecordId = 1,
            BankMovementId = 2,
            BankStatementItemId = 2,
            StatementAmount = 32500.0m,
            BookAmount = 32500.0m,
            VarianceAmount = 0.0m,
            MatchType = "AUTOMATICO_EXACTO_REFERENCIA",
            Status = "CONCILIADO",
            AuthorizedBy = "SISTEMA_AUTO_MATCH"
        });

        var rec2 = new BankReconciliationRecord
        {
            Id = 2,
            CompanyId = 2,
            BankAccountId = 2,
            BankAccountAlias = "Operativa Banorte Bajío",
            Folio = "CONC-2026-02-002",
            PeriodYear = 2026,
            PeriodMonth = 2,
            PeriodStartDateUtc = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc),
            PeriodEndDateUtc = new DateTime(2026, 2, 28, 23, 59, 59, DateTimeKind.Utc),
            InitialStatementBalance = 500000.0m,
            FinalStatementBalance = 560000.0m,
            InitialBookBalance = 500000.0m,
            FinalBookBalance = 560000.0m,
            DifferenceAmount = 0.0m,
            ReconciledItemsCount = 0,
            TotalStatementItemsCount = 1,
            Status = "BORRADOR",
            AuditNotes = "Apertura de expediente mensual para auditoría OEA / Seguridad Nivel 4."
        };

        var fcast1 = new CashFlowForecastItem
        {
            Id = 1,
            CompanyId = 1,
            BankAccountId = 1,
            BankAccountAlias = "Concentradora BBVA Monterrey",
            ForecastDateUtc = DateTime.UtcNow.AddDays(3),
            ForecastWeekNumber = 43,
            ForecastYear = 2026,
            FlowType = "INGRESO",
            Category = "COBRANZA_CLIENTES_FLETES",
            ProjectedAmountMxn = 85000.0m,
            ActualExecutedAmountMxn = 0.0m,
            CertaintyLevel = "ALTO",
            Status = "PROYECTADO",
            Concept = "Cobro estimado factura A-1002 Aceros Monclova"
        };

        var fcast2 = new CashFlowForecastItem
        {
            Id = 2,
            CompanyId = 1,
            BankAccountId = 1,
            BankAccountAlias = "Concentradora BBVA Monterrey",
            ForecastDateUtc = DateTime.UtcNow.AddDays(5),
            ForecastWeekNumber = 43,
            ForecastYear = 2026,
            FlowType = "EGRESO",
            Category = "PAGO_PROVEEDORES_REFACCIONES",
            ProjectedAmountMxn = 37120.0m,
            ActualExecutedAmountMxn = 0.0m,
            CertaintyLevel = "ALTO",
            Status = "PROYECTADO",
            Concept = "Dispersión contra-recibo CR-2026-0001 refacciones diésel"
        };

        var fcast3 = new CashFlowForecastItem
        {
            Id = 3,
            CompanyId = 1,
            BankAccountId = 1,
            BankAccountAlias = "Concentradora BBVA Monterrey",
            ForecastDateUtc = DateTime.UtcNow.AddDays(7),
            ForecastWeekNumber = 43,
            ForecastYear = 2026,
            FlowType = "EGRESO",
            Category = "PAGO_NOMINA_OPERADORES",
            ProjectedAmountMxn = 65000.0m,
            ActualExecutedAmountMxn = 0.0m,
            CertaintyLevel = "MEDIO",
            Status = "PROYECTADO",
            Concept = "Pre-nómina estimada operadores semana 43"
        };

        var fcast4 = new CashFlowForecastItem
        {
            Id = 4,
            CompanyId = 2,
            BankAccountId = 2,
            BankAccountAlias = "Operativa Banorte Bajío",
            ForecastDateUtc = DateTime.UtcNow.AddDays(2),
            ForecastWeekNumber = 43,
            ForecastYear = 2026,
            FlowType = "INGRESO",
            Category = "COBRANZA_CLIENTES_FLETES",
            ProjectedAmountMxn = 120000.0m,
            ActualExecutedAmountMxn = 0.0m,
            CertaintyLevel = "ALTO",
            Status = "PROYECTADO",
            Concept = "Factura F-2001 Flextronics cruce transfer"
        };

        _context.BankStatementItems.AddRange(stmt1, stmt2, stmt3, stmt4);
        _context.BankReconciliationRecords.AddRange(rec1, rec2);
        _context.CashFlowForecastItems.AddRange(fcast1, fcast2, fcast3, fcast4);
    }
}
