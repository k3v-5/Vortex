using System;
using System.Threading.Tasks;
using Vortex.Application.Features.BankReconciliation.DTOs;
using Vortex.Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Vortex.Tests.Features;

public class BankReconciliationAndCashFlowTests : BankReconciliationAndCashFlowTestBase
{
    [Fact]
    public async Task CreateStatementItem_ValidRequest_PersistsAndReturnsDto()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var req = new CreateBankStatementItemRequest
        {
            BankAccountId = 1,
            BankAccountAlias = "Concentradora BBVA Monterrey",
            OperationDateUtc = DateTime.UtcNow,
            ValueDateUtc = DateTime.UtcNow,
            BankReference = "TEST-REF-100",
            SpeiTrackingKey = "SPEI-TEST-100",
            CheckNumber = "",
            TransactionCode = "TFR",
            MovementType = "ABONO",
            Concept = "Depósito de prueba",
            DetailedDescription = "Transferencia electrónica vía SPEI",
            CounterpartyName = "Cliente Monterrey SA",
            CounterpartyRfc = "CMO010101XYZ",
            Amount = 15000.0m,
            RunningBalance = 115000.0m,
            Currency = "MXN",
            Notes = "Prueba unitaria"
        };

        var result = await service.CreateStatementItemAsync(1, req);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Amount.Should().Be(15000.0m);
        result.Value.Status.Should().Be("PENDIENTE");

        var inDb = await context.BankStatementItems.FindAsync(result.Value.Id);
        inDb.Should().NotBeNull();
        inDb!.BankReference.Should().Be("TEST-REF-100");
    }

    [Fact]
    public async Task ExecuteAutoMatching_FindsMatch_LinksStatementAndMovement()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var account = new BankAccount(1, 1, "BBVA", "0123456789", "012180001234567890", "Concentradora BBVA", "CHEQUES", "MXN", 100000m);
        context.BankAccounts.Add(account);

        var testDate = new DateTime(2026, 2, 15, 12, 0, 0, DateTimeKind.Utc);

        var mov = new BankMovement(100, 1, 1, "MOV-100", "INGRESO", "COBRO_CLIENTE", 40000m, "Pago de flete industrial", "REF-MATCH-001", "Cliente SA", "CLI010101ABC")
        {
            MovementDateUtc = testDate
        };
        context.BankMovements.Add(mov);

        var stmt = new BankStatementItem
        {
            Id = 100,
            CompanyId = 1,
            BankAccountId = 1,
            BankAccountAlias = "Concentradora BBVA",
            BankReference = "REF-MATCH-001",
            SpeiTrackingKey = "REF-MATCH-001",
            Amount = 40000m,
            MovementType = "ABONO",
            ValueDateUtc = testDate,
            Status = "PENDIENTE"
        };
        context.BankStatementItems.Add(stmt);

        var rec = new BankReconciliationRecord
        {
            Id = 100,
            CompanyId = 1,
            BankAccountId = 1,
            Folio = "CONC-TEST-001",
            PeriodYear = 2026,
            PeriodMonth = 2,
            PeriodStartDateUtc = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc),
            PeriodEndDateUtc = new DateTime(2026, 2, 28, 23, 59, 59, DateTimeKind.Utc),
            InitialStatementBalance = 100000m,
            FinalStatementBalance = 140000m,
            InitialBookBalance = 100000m,
            FinalBookBalance = 140000m,
            DifferenceAmount = 0.0m,
            Status = "BORRADOR"
        };
        context.BankReconciliationRecords.Add(rec);
        await context.SaveChangesAsync();

        var result = await service.ProcessAutoMatchingAsync(1, 100);

        result.IsSuccess.Should().BeTrue();
        result.Value.MatchedCount.Should().Be(1);

        var updatedStmt = await context.BankStatementItems.FindAsync(100);
        updatedStmt!.Status.Should().Be("CONCILIADO_AUTOMATICO");
        updatedStmt.MatchedBankMovementId.Should().Be(100);

        var updatedRec = await context.BankReconciliationRecords.Include(r => r.Matches).FirstOrDefaultAsync(r => r.Id == 100);
        updatedRec!.Matches.Should().HaveCount(1);
        updatedRec.ReconciledItemsCount.Should().Be(1);
        updatedRec.DifferenceAmount.Should().Be(0.0m);
    }

    [Fact]
    public async Task CloseReconciliationRecord_WhenReady_ClosesAndAudits()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var rec = new BankReconciliationRecord
        {
            Id = 200,
            CompanyId = 1,
            BankAccountId = 1,
            Folio = "CONC-2026-02-CLOSE",
            PeriodYear = 2026,
            PeriodMonth = 2,
            PeriodStartDateUtc = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc),
            PeriodEndDateUtc = new DateTime(2026, 2, 28, 23, 59, 59, DateTimeKind.Utc),
            InitialStatementBalance = 100000m,
            FinalStatementBalance = 150000m,
            InitialBookBalance = 100000m,
            FinalBookBalance = 150000m,
            DifferenceAmount = 0.0m,
            Status = "CONCILIANDO"
        };
        context.BankReconciliationRecords.Add(rec);
        await context.SaveChangesAsync();

        var closeReq = new CloseBankReconciliationRequest
        {
            ClosedBy = "AUDITOR_TEST",
            AuditNotes = "Cierre mensual auditado conforme a libros y banco."
        };
        var result = await service.CloseReconciliationRecordAsync(1, 200, closeReq);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("CERRADO_AUDITADO");
        result.Value.ClosedAtUtc.Should().NotBeNull();
        result.Value.AuditNotes.Should().Contain("Cierre mensual auditado");
    }

    [Fact]
    public async Task GetCashFlowProjection_AggregatesInflowsOutflowsAndCalculatesNet()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var account = new BankAccount(1, 1, "BBVA", "0123456789", "012180001234567890", "Concentradora BBVA", "CHEQUES", "MXN", 500000m);
        context.BankAccounts.Add(account);

        var f1 = new CashFlowForecastItem
        {
            Id = 1,
            CompanyId = 1,
            BankAccountId = 1,
            ForecastDateUtc = DateTime.UtcNow.AddDays(5),
            ForecastWeekNumber = 43,
            ForecastYear = 2026,
            FlowType = "INGRESO",
            Category = "COBRANZA_CLIENTES_FLETES",
            ProjectedAmountMxn = 200000m,
            ActualExecutedAmountMxn = 0m,
            CertaintyLevel = "ALTO",
            Status = "PROYECTADO",
            Concept = "Cobro factura A"
        };

        var f2 = new CashFlowForecastItem
        {
            Id = 2,
            CompanyId = 1,
            BankAccountId = 1,
            ForecastDateUtc = DateTime.UtcNow.AddDays(7),
            ForecastWeekNumber = 43,
            ForecastYear = 2026,
            FlowType = "EGRESO",
            Category = "PAGO_COMBUSTIBLE_DIESEL",
            ProjectedAmountMxn = 80000m,
            ActualExecutedAmountMxn = 0m,
            CertaintyLevel = "ALTO",
            Status = "PROYECTADO",
            Concept = "Diésel semanal"
        };

        context.CashFlowForecastItems.AddRange(f1, f2);
        await context.SaveChangesAsync();

        var result = await service.GetCashFlowProjectionAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.CurrentOperatingBalanceMxn.Should().Be(500000m);
        result.Value.TotalProjectedInflowsMxn.Should().Be(200000m);
        result.Value.TotalProjectedOutflowsMxn.Should().Be(80000m);
        result.Value.FinalProjectedBalanceMxn.Should().Be(620000m);
        result.Value.GlobalLiquidityStatus.Should().Be("OPTIMO");
    }

    [Fact]
    public async Task GetDashboardSummary_CalculatesAccurateExecutiveMetrics()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var stmt1 = new BankStatementItem
        {
            Id = 1,
            CompanyId = 1,
            BankAccountId = 1,
            Amount = 10000m,
            MovementType = "ABONO",
            Status = "CONCILIADO_AUTOMATICO"
        };

        var stmt2 = new BankStatementItem
        {
            Id = 2,
            CompanyId = 1,
            BankAccountId = 1,
            Amount = 5000m,
            MovementType = "CARGO",
            Status = "PENDIENTE"
        };

        var rec = new BankReconciliationRecord
        {
            Id = 1,
            CompanyId = 1,
            Folio = "CONC-001",
            DifferenceAmount = 5000m,
            Status = "CONCILIANDO"
        };

        context.BankStatementItems.AddRange(stmt1, stmt2);
        context.BankReconciliationRecords.Add(rec);
        await context.SaveChangesAsync();

        var result = await service.GetDashboardSummaryAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalPendingStatementItemsCount.Should().Be(1);
        result.Value.ActiveReconciliationRecordsCount.Should().Be(1);
        result.Value.TotalReconciliationDifferenceMxn.Should().Be(5000m);
    }
}
