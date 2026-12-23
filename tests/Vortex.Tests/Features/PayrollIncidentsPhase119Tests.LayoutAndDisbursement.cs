using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Vortex.Application.Dtos;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public partial class PayrollIncidentsPhase119Tests
{
    [Fact]
    public async Task ProcessLayoutBatch_ShouldCalculateTotalsAndStoreItems()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var rows = new List<ProcessPayrollLayoutRowItem>
        {
            new(1, "EMP-0101", "Roberto Morales", "P001", "Bono Distancia", "Percepcion", 2000.0m, 0, "KM-800"),
            new(2, "EMP-0102", "Miguel Zavala", "P002", "Bono Maniobra", "Percepcion", 1200.0m, 0, "MAN-01"),
            new(3, "EMP-0103", "Carlos Peña", "D001", "Deducción Calzado", "Deduccion", 850.0m, 0, "CALZ-01"),
            new(4, "", "Invalido", "P001", "Error", "Percepcion", 500.0m, 0, "")
        };

        var batchReq = new ProcessPayrollLayoutRequest(
            PayrollPeriodId: 110,
            PeriodCode: "SEM-2026-45",
            FileName: "Import_Bonos_Nov2026.xlsx",
            LayoutType: "Ordinario",
            Rows: rows
        );

        var batchResult = await service.ProcessLayoutBatchAsync(1, batchReq, "Admin");
        batchResult.IsSuccess.Should().BeTrue();
        batchResult.Value.TotalRows.Should().Be(4);
        batchResult.Value.ValidRows.Should().Be(3);
        batchResult.Value.ErrorRows.Should().Be(1);
        batchResult.Value.TotalAmountPerceptions.Should().Be(3200.0m);
        batchResult.Value.TotalAmountDeductions.Should().Be(850.0m);
        batchResult.Value.Status.Should().Be("PartiallyValid");

        var items = await service.GetLayoutBatchItemsAsync(batchResult.Value.Id, 1);
        items.IsSuccess.Should().BeTrue();
        items.Value.Should().HaveCount(4);
        items.Value.Should().Contain(x => !x.IsValid && x.RowNumber == 4);
    }

    [Fact]
    public async Task NonFiscalTreasuryDisbursement_ShouldCreateDisbursementAndCxpRecord()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var req = new CreateNonFiscalTreasuryDisbursementRequest(
            PayrollPeriodId: 120,
            PeriodCode: "SEM-2026-50",
            DisbursementDate: DateTime.UtcNow,
            TotalAmount: 25000.0m,
            BankAccountId: 2,
            BankAccountNumber: "SANT-9876543210",
            PaymentMethod: "InternalTransfer",
            DisbursedBy: "Tesorero Regional",
            Comments: "Apoyo operativo semanal a cuadrillas foráneas"
        );

        var result = await service.CreateNonFiscalDisbursementAsync(1, req);
        result.IsSuccess.Should().BeTrue();
        result.Value.TotalAmount.Should().Be(25000.0m);
        result.Value.DisbursementStatus.Should().Be("Disbursed");

        var apList = await service.GetNonFiscalAccountsPayableAsync(1, 120);
        apList.IsSuccess.Should().BeTrue();
        apList.Value.Should().ContainSingle(x => x.TotalAmount == 25000.0m && x.Status == "Paid");
    }

    [Fact]
    public async Task AnalyticalSummariesAndKpis_ShouldReturnRealisticAggregations()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var depts = await service.GetDepartmentSummariesAsync(1);
        depts.IsSuccess.Should().BeTrue();
        depts.Value.Should().NotBeEmpty();
        depts.Value.Sum(x => x.TotalEmployees).Should().BeGreaterThan(100);

        var ccs = await service.GetCostCenterSummariesAsync(1);
        ccs.IsSuccess.Should().BeTrue();
        ccs.Value.Should().NotBeEmpty();
        ccs.Value.Should().Contain(x => x.CostCenterCode == "CC-OPS-01");

        var kpi = await service.GetKpiSummaryAsync(1);
        kpi.IsSuccess.Should().BeTrue();
        kpi.Value.ActiveIncidentTypes.Should().BeGreaterThan(0);
        kpi.Value.ScheduledDeductionsActive.Should().BeGreaterThan(0);
    }

    [Fact]
    public void DynamicLookupAndBrowserRegistrations_ShouldIncludePhase119Keys()
    {
        var mockSql = new Moq.Mock<Vortex.Application.Contracts.ISqlProcedureExecutor>();
        var lookupService = new DynamicLookupService(mockSql.Object);
        var browserService = new DynamicBrowserService(mockSql.Object);

        var lookupKeys = lookupService.GetAvailableLookupKeys();
        lookupKeys.Should().Contain("pick-nomina-multiples-incidencias");
        lookupKeys.Should().Contain("pick-tipo-incidencia");
        lookupKeys.Should().Contain("pick-ajustes-bonos-programados");
        lookupKeys.Should().Contain("pick-trabajador-deduccion");

        var browserKeys = browserService.GetAvailableBrowserKeys();
        browserKeys.Should().Contain("brw-reporte-nomina-conceptos");
        browserKeys.Should().Contain("brw-reporte-nomina-integra-liquidaciones");
        browserKeys.Should().Contain("brw-configuracion-nomina-empresa");
        browserKeys.Should().Contain("brw-nomina-centro-costos-recibo");
        browserKeys.Should().Contain("brw-nomina-totales-departamento");
        browserKeys.Should().Contain("brw-nomina-totales-trabajador-departamento");
    }
}
