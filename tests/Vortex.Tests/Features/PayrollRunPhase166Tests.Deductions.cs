using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Features.PayrollRuns.DTOs;
using Vortex.Application.Features.PayrollRuns.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public partial class PayrollRunPhase166Tests
{
    [Fact]
    public async Task Service_StampReceiptCfdi_GeneratesUuidAndFiscalStamp()
    {
        var createReq = new CreatePayrollRunRequest(
            FiscalYear: 2026,
            PeriodNumber: 20,
            PeriodType: PayrollPeriodType.Quincenal,
            Description: "Nómina para Timbrado Fiscal",
            StartDate: new DateTime(2026, 10, 1),
            EndDate: new DateTime(2026, 10, 15),
            PaymentDate: new DateTime(2026, 10, 15),
            CutoffDate: new DateTime(2026, 10, 14)
        );
        var created = await _service.CreatePayrollRunAsync(1, createReq);
        await _service.CalculatePayrollRunAsync(1, new CalculatePayrollRunRequest(created.Value.Id, "NL", 108.57m));
        var receipts = await _service.GetReceiptsByRunPagedAsync(1, created.Value.Id, 1, 1);
        receipts.Items.Should().NotBeEmpty();

        var firstReceiptId = receipts.Items[0].Id;
        var stampResult = await _service.StampReceiptCfdiAsync(1, firstReceiptId);

        stampResult.IsSuccess.Should().BeTrue();
        stampResult.Value.Status.Should().Be(PayrollReceiptStatus.Timbrado);
        stampResult.Value.CfdiUuid.Should().NotBeNullOrWhiteSpace();
        stampResult.Value.StampedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task Service_CalculateVariability_ComputesVariableSbcAndApplies25UmaCap()
    {
        var req = new CalculateVariabilityRequest(
            FiscalYear: 2026,
            BiMonth: VariabilityBiMonth.JulAgo,
            UmaDailyValue: 108.57m
        );

        var result = await _service.CalculateVariabilityAsync(1, req);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeEmpty();

        decimal maxCap = 108.57m * 25m; 
        foreach (var item in result.Value)
        {
            item.CappedSbcApplied.Should().BeLessOrEqualTo(maxCap);
            item.BiMonth.Should().Be(VariabilityBiMonth.JulAgo);
            item.FiscalYear.Should().Be(2026);
        }
    }

    [Fact]
    public async Task Service_ImportSuaConfronta_DetectsDiscrepancies()
    {
        var items = new List<SuaConfrontaItemInput>
        {
            new(
                EmployeeId: 101,
                EmployeeNumber: "EMP-001",
                EmployeeName: "Juan Pérez",
                Nss: "12345678901",
                InfonavitCreditNumber: "INF-998877",
                InternalPayrollAmount: 1500.00m,
                SuaEmittedAmount: 1500.00m,
                ImssCedulaAmount: 1500.00m,
                InfonavitEbaAmount: 1500.00m,
                ExplanationNotes: "Sin diferencias"
            ),
            new(
                EmployeeId: 102,
                EmployeeNumber: "EMP-002",
                EmployeeName: "Carlos Gómez",
                Nss: "98765432109",
                InfonavitCreditNumber: "INF-112233",
                InternalPayrollAmount: 2000.00m,
                SuaEmittedAmount: 2300.00m, 
                ImssCedulaAmount: 2300.00m,
                InfonavitEbaAmount: 2300.00m,
                ExplanationNotes: "Ajuste bimestral pendiente"
            )
        };

        var req = new ImportSuaConfrontaRequest(
            FiscalYear: 2026,
            MonthNumber: 8,
            EmployerRegistrationNumber: "Y521234510",
            Items: items
        );

        var importResult = await _service.ImportSuaConfrontaAsync(1, req);

        importResult.IsSuccess.Should().BeTrue();
        importResult.Value.Should().Be(2);

        var paged = await _service.GetConfrontaPagedAsync(1, 2026, 8, 1, 10);
        paged.TotalCount.Should().Be(2);
        paged.Items.Any(i => i.DifferenceType != ConfrontaDifferenceType.Coincidente).Should().BeTrue();
    }

    [Fact]
    public async Task Service_CrossBorderBatch_ValidatesExchangeRateAndUsdDispersal()
    {
        var req = new GenerateCrossBorderBatchRequest(
            FiscalYear: 2026,
            PeriodNumber: 34,
            Description: "Cross-border US Transfer drivers dispatch",
            ExchangeRateUsdMxn: 18.75m
        );

        var result = await _service.GenerateCrossBorderBatchAsync(1, req);

        result.IsSuccess.Should().BeTrue();
        result.Value.BatchFolio.Should().StartWith("USA-");
        result.Value.ExchangeRateUsdMxn.Should().Be(18.75m);
        result.Value.TotalGrossMxnEquivalent.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task Service_StateTaxConfig_UpsertsAndRetrieves()
    {
        var req = new UpsertStateTaxConfigRequest(
            StateCode: "NL",
            StateName: "Nuevo León",
            TaxRatePercentage: 3.00m,
            SurchargeOrEcologicalRatePercentage: 0m,
            AllowsExemptBonuses: true,
            LegalTreasuryKey: "NL-FIN-01"
        );

        var upsertResult = await _service.UpdateStateTaxConfigAsync(1, req);

        upsertResult.IsSuccess.Should().BeTrue();
        upsertResult.Value.TaxRatePercentage.Should().Be(3.00m);

        var list = await _service.GetStateTaxConfigsAsync(1);
        list.Should().Contain(c => c.StateCode == "NL" && c.TaxRatePercentage == 3.00m);
    }

    [Fact]
    public async Task Service_OperatorSalaryBand_UpsertsAndRetrieves()
    {
        var req = new UpsertOperatorSalaryBandRequest(
            CategoryCode: "OP-FULL-TRAINER",
            CategoryName: "Operador Full Master Trainer",
            OperationType: "Full Carretero",
            BaseSalaryWeekly: 4550.00m,
            GuaranteedDailyRate: 650.00m,
            RatePerKilometer: 2.85m,
            PerformanceFuelBonusTarget: 2.95m,
            FuelBonusAmountPerTarget: 800.00m
        );

        var upsertResult = await _service.UpdateOperatorSalaryBandAsync(1, req);

        upsertResult.IsSuccess.Should().BeTrue();
        upsertResult.Value.CategoryCode.Should().Be("OP-FULL-TRAINER");
        upsertResult.Value.BaseSalaryWeekly.Should().Be(4550.00m);

        var list = await _service.GetOperatorSalaryBandsAsync(1);
        list.Should().Contain(b => b.CategoryCode == "OP-FULL-TRAINER");
    }

    [Fact]
    public async Task MultiTenant_Isolation_And_CostCenterDistribution()
    {
        var req1 = new CreatePayrollRunRequest(
            FiscalYear: 2026,
            PeriodNumber: 21,
            PeriodType: PayrollPeriodType.Quincenal,
            Description: "Nómina Co1",
            StartDate: new DateTime(2026, 11, 1),
            EndDate: new DateTime(2026, 11, 15),
            PaymentDate: new DateTime(2026, 11, 15),
            CutoffDate: new DateTime(2026, 11, 14)
        );
        var r1 = await _service.CreatePayrollRunAsync(1, req1);
        r1.IsSuccess.Should().BeTrue();

        var req2 = new CreatePayrollRunRequest(
            FiscalYear: 2026,
            PeriodNumber: 21,
            PeriodType: PayrollPeriodType.Quincenal,
            Description: "Nómina Co2",
            StartDate: new DateTime(2026, 11, 1),
            EndDate: new DateTime(2026, 11, 15),
            PaymentDate: new DateTime(2026, 11, 15),
            CutoffDate: new DateTime(2026, 11, 14)
        );
        var r2 = await _service.CreatePayrollRunAsync(2, req2);
        r2.IsSuccess.Should().BeTrue();

        var pagedCo1 = await _service.GetPayrollRunsPagedAsync(1, 1, 50);
        const int expectedCompanyId = 1;
        pagedCo1.Items.All(x => x.CompanyId == expectedCompanyId).Should().BeTrue();
        pagedCo1.Items.Any(x => x.Id == r1.Value.Id).Should().BeTrue();
        pagedCo1.Items.Any(x => x.Id == r2.Value.Id).Should().BeFalse();

        var costCenters = await _service.GetCostCenterDistributionAsync(1);
        costCenters.Should().NotBeNull();
    }

}
