using Vortex.Application.Contracts;
using Vortex.Application.Features.CostAccountingAndBudget.DTOs;
using Vortex.Application.Features.CostAccountingAndBudget.Services;
using Vortex.Application.Features.CostAccountingAndBudget.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class CostAccountingAndBudgetPhase174Tests
{
    private readonly VortexDbContext _dbContext;
    private readonly TenantPolicyProvider _tenantPolicyProvider;
    private readonly CostAccountingAndBudgetService _service;

    public CostAccountingAndBudgetPhase174Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"TestDb_Phase174_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultCostAccountingAndBudgetPolicy>();
        services.AddTransient<StrictProfileCostAccountingAndBudgetPolicy>();
        services.AddScoped<ICostAccountingAndBudgetPolicy, DefaultCostAccountingAndBudgetPolicy>();
        services.AddScoped<ICostAccountingAndBudgetPolicy, StrictProfileCostAccountingAndBudgetPolicy>();
        var serviceProvider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();

        _tenantPolicyProvider = new TenantPolicyProvider(serviceProvider);
        _service = new CostAccountingAndBudgetService(_dbContext, _tenantPolicyProvider, NullLogger<CostAccountingAndBudgetService>.Instance);
    }

    [Fact]
    public async Task CostCenter_Creation_And_Retrieval_Success()
    {

        var request = new CreateCostCenterRequest(
            CompanyId: 1,
            Code: "CC-LOG-01",
            Name: "Centro de Costos Logística Noreste",
            Description: "Costos de fletes y transporte pesado",
            BusinessUnitId: 10,
            BusinessUnitName: "División Noreste",
            Address: "Terminal Monterrey",
            CostType: "Logistica"
        );

        var result = await _service.CreateCostCenterAsync(request, "ContadorTest");
        var listResult = await _service.GetCostCentersAsync(1);
        var getById = await _service.GetCostCenterByIdAsync(result.Value.Id, 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Code.Should().Be("CC-LOG-01");
        listResult.IsSuccess.Should().BeTrue();
        listResult.Value.TotalCount.Should().Be(1);
        getById.IsSuccess.Should().BeTrue();
        getById.Value.Name.Should().Be("Centro de Costos Logística Noreste");
    }

    [Fact]
    public async Task CostCenter_Creation_Duplicate_Code_Fails()
    {

        var req1 = new CreateCostCenterRequest(1, "CC-DUP-01", "Centro Uno", "Desc", null, "", "", "Operativo");
        var req2 = new CreateCostCenterRequest(1, "CC-DUP-01", "Centro Dos", "Desc", null, "", "", "Operativo");

        var res1 = await _service.CreateCostCenterAsync(req1, "User");
        var res2 = await _service.CreateCostCenterAsync(req2, "User");

        res1.IsSuccess.Should().BeTrue();
        res2.IsSuccess.Should().BeFalse();
        res2.Error.Should().Contain("Ya existe un centro de costos");
    }

    [Fact]
    public async Task AnnualBudget_Creation_And_RecordExecution_Success()
    {

        var request = new CreateAnnualBudgetRequest(
            CompanyId: 1,
            FiscalYear: 2026,
            AccountId: 5010,
            AccountCode: "5010-001",
            AccountDescription: "Mantenimiento Preventivo de Tractores",
            CostCenterId: 1,
            CostCenterCode: "CC-LOG-01",
            January: 10000m, February: 10000m, March: 10000m, April: 10000m,
            May: 10000m, June: 10000m, July: 10000m, August: 10000m,
            September: 10000m, October: 10000m, November: 10000m, December: 10000m,
            Observations: "Presupuesto anual autorizado"
        );

        var created = await _service.CreateAnnualBudgetAsync(request, "DirectorFinanzas");
        var execResult = await _service.CreateBudgetExecutionAsync(created.Value.Id, 125000m, 1, "Tesorero");

        created.IsSuccess.Should().BeTrue();
        created.Value.TotalAnnualBudget.Should().Be(120000m);

        execResult.IsSuccess.Should().BeTrue();
        execResult.Value.TotalExecutedAmount.Should().Be(125000m);
        execResult.Value.ExecutionVariancePercentage.Should().BeApproximately(4.17m, 0.05m);
    }

    [Fact]
    public async Task AnnualBudget_Exceeding_VarianceTolerance_Fails_By_Policy()
    {

        var request = new CreateAnnualBudgetRequest(
            CompanyId: 2,
            FiscalYear: 2026,
            AccountId: 5020,
            AccountCode: "5020-001",
            AccountDescription: "Combustible Diesel Extra",
            CostCenterId: 2,
            CostCenterCode: "CC-FLT-02",
            January: 100000m, February: 0m, March: 0m, April: 0m,
            May: 0m, June: 0m, July: 0m, August: 0m,
            September: 0m, October: 0m, November: 0m, December: 0m,
            Observations: "Presupuesto estricto empresa 2"
        );

        var created = await _service.CreateAnnualBudgetAsync(request, "DirectorFinanzas");

        var execResult = await _service.CreateBudgetExecutionAsync(created.Value.Id, 110000m, 2, "Tesorero");

        created.IsSuccess.Should().BeTrue();
        execResult.IsSuccess.Should().BeFalse();
        execResult.Error.Should().Contain("supera la tolerancia estricta corporativa");
    }

    [Fact]
    public async Task BudgetOperationalGoal_Creation_And_Retrieval_Success()
    {

        var request = new CreateBudgetGoalRequest(
            CompanyId: 1,
            FiscalYear: 2026,
            ConceptId: 101,
            ConceptCode: "MET-KML-01",
            ConceptName: "Rendimiento Promedio Flota Madrinas",
            UnitOfMeasure: "KM_L",
            TargetCategory: "Rendimiento",
            JanuaryTarget: 2.8m, FebruaryTarget: 2.8m, MarchTarget: 2.85m, AprilTarget: 2.85m,
            MayTarget: 2.9m, JuneTarget: 2.9m, JulyTarget: 2.9m, AugustTarget: 2.9m,
            SeptemberTarget: 2.95m, OctoberTarget: 2.95m, NovemberTarget: 3.0m, DecemberTarget: 3.0m
        );

        var created = await _service.CreateBudgetGoalAsync(request, "GerenteOperaciones");
        var list = await _service.GetBudgetGoalsAsync(1, 2026);

        created.IsSuccess.Should().BeTrue();
        created.Value.ConceptCode.Should().Be("MET-KML-01");
        created.Value.AnnualTargetTotal.Should().BeApproximately(34.80m, 0.01m);
        list.IsSuccess.Should().BeTrue();
        list.Value.TotalCount.Should().Be(1);
    }

    [Fact]
    public async Task FinancialRatios_Calculation_A_Grade_And_Formulas()
    {

        var request = new CalculateFinancialRatiosRequest(
            CompanyId: 1,
            FiscalPeriod: "2026-Q1",
            CurrentAssets: 5000000m,
            CurrentLiabilities: 2500000m,
            InventoryAmount: 500000m,
            TotalLiabilities: 4000000m,
            StockholdersEquity: 6000000m,
            NetSales: 15000000m,
            OperatingIncome: 2500000m,
            NetIncome: 1800000m,
            TotalAssets: 10000000m,
            EvaluatorUser: "AnalistaFinanciero",
            ExecutiveSummaryNotes: "Resultados del primer trimestre 2026 con liquidez sólida"
        );

        var result = await _service.CalculateFinancialRatiosAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.LiquidityRatio.Should().Be(2.0000m); 
        result.Value.AcidTestRatio.Should().Be(1.8000m);  
        result.Value.WorkingCapital.Should().Be(2500000m);
        result.Value.OperatingMarginPercentage.Should().BeApproximately(16.67m, 0.05m);
        result.Value.NetMarginPercentage.Should().Be(12.00m); 
        result.Value.FinancialHealthGrade.Should().Be("A+");
    }

    [Fact]
    public async Task CashFlowForecast_Creation_And_Reconciliation_Success()
    {

        var createRequest = new CreateCashFlowForecastRequest(
            CompanyId: 1,
            ForecastType: "Cobranza",
            PartnerId: 2001,
            PartnerName: "Cliente Automotriz Global SA de CV",
            InvoiceNumber: "FAC-9921",
            InvoiceFiscalUuid: "A1B2C3D4-5678-90AB-CDEF-112233445566",
            DueDateUtc: DateTime.UtcNow.AddDays(15),
            ForecastedPaymentDateUtc: DateTime.UtcNow.AddDays(12),
            ExpectedAmount: 750000m,
            Currency: "MXN",
            ProbabilityPercentage: 95,
            Notes: "Pago confirmado para el día 12"
        );

        var created = await _service.CreateCashFlowForecastAsync(createRequest, "Tesoreria");
        var reconcileRequest = new ReconcileCashFlowForecastRequest(
            ForecastId: created.Value.Id,
            CompanyId: 1,
            ActualReceivedAmount: 750000m,
            PaymentDateUtc: DateTime.UtcNow.AddDays(12),
            Notes: "Transferencia SPEI recibida exitosamente"
        );
        var reconciled = await _service.ReconcileCashFlowForecastAsync(reconcileRequest, "Auditor");

        created.IsSuccess.Should().BeTrue();
        created.Value.Status.Should().Be("Programado");

        reconciled.IsSuccess.Should().BeTrue();
        reconciled.Value.Status.Should().Be("Conciliado");
        reconciled.Value.ActualReceivedAmount.Should().Be(750000m);
        reconciled.Value.VarianceAmount.Should().Be(0m);
    }

    [Fact]
    public async Task TaxFuelIeps_Incentive_Within_Limit_Success()
    {

        var request = new CreateTaxFuelIepsCostParameterRequest(
            CompanyId: 1,
            FuelTypeId: 1,
            FuelTypeDescription: "Diesel Automotriz",
            DecreeDateUtc: DateTime.UtcNow,
            EffectiveStartDateUtc: DateTime.UtcNow,
            EffectiveEndDateUtc: DateTime.UtcNow.AddDays(7),
            IncentiveAmountPerLiter: 2.4550m,
            QuotaAmountPerLiter: 6.7865m,
            LegalDecreeReference: "DOF 2026-OCT-17",
            Observations: "Cuota semanal SHCP"
        );

        var result = await _service.CreateTaxFuelIepsParameterAsync(request, "EspecialistaFiscal");

        result.IsSuccess.Should().BeTrue();
        result.Value.NetEffectiveFuelTaxPerLiter.Should().BeApproximately(4.3315m, 0.0001m);
        result.Value.Status.Should().Be("Vigente");
    }

    [Fact]
    public async Task TaxFuelIeps_Exceeding_SubsidyCap_Fails_By_Policy()
    {

        var request = new CreateTaxFuelIepsCostParameterRequest(
            CompanyId: 1,
            FuelTypeId: 1,
            FuelTypeDescription: "Diesel Ultra Bajo Azufre",
            DecreeDateUtc: DateTime.UtcNow,
            EffectiveStartDateUtc: DateTime.UtcNow,
            EffectiveEndDateUtc: DateTime.UtcNow.AddDays(7),
            IncentiveAmountPerLiter: 15.0000m, 
            QuotaAmountPerLiter: 6.7865m,
            LegalDecreeReference: "DOF INVALID",
            Observations: "Monto inválido"
        );

        var result = await _service.CreateTaxFuelIepsParameterAsync(request, "Fiscal");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("supera el tope fiscal decretado");
    }

    [Fact]
    public void Lookups_And_Browsers_Phase174_Registered()
    {

        var sqlMock = Mock.Of<ISqlProcedureExecutor>();
        var lookupService = new DynamicLookupService(sqlMock);
        var browserService = new DynamicBrowserService(sqlMock);

        var lookupKeys = lookupService.GetAvailableLookupKeys();
        lookupKeys.Should().Contain("pick-centros-costo");
        lookupKeys.Should().Contain("pick-cuentas-centro-costo");
        lookupKeys.Should().Contain("pick-presupuestos-anuales");
        lookupKeys.Should().Contain("pick-conceptos-metas");
        lookupKeys.Should().Contain("pick-cuentas-sat-agrupador");
        lookupKeys.Should().Contain("pick-pronosticos-cobranza");
        lookupKeys.Should().Contain("pick-pronosticos-pagos");
        lookupKeys.Should().Contain("pick-costo-ieps-combustible");

        var browserKeys = browserService.GetAvailableBrowserKeys();
        browserKeys.Should().Contain("centros-costo-grid");
        browserKeys.Should().Contain("presupuestos-anuales-grid");
        browserKeys.Should().Contain("metas-presupuestales-grid");
        browserKeys.Should().Contain("razones-financieras-grid");
        browserKeys.Should().Contain("pronosticos-cobranza-grid");
        browserKeys.Should().Contain("pronosticos-pagos-grid");
        browserKeys.Should().Contain("libro-mayor-polizas-grid");
        browserKeys.Should().Contain("parametros-ieps-combustible-grid");
    }

    [Fact]
    public async Task Kpis_Calculation_Aggregates_Accurately()
    {

        await _service.CreateCostCenterAsync(new CreateCostCenterRequest(1, "CC-1", "Centro 1", "", null, "", "", "Op"), "User");
        await _service.CreateCostCenterAsync(new CreateCostCenterRequest(1, "CC-2", "Centro 2", "", null, "", "", "Op"), "User");

        await _service.CreateCashFlowForecastAsync(new CreateCashFlowForecastRequest(1, "Cobranza", 10, "Cli", "F1", "", DateTime.UtcNow, DateTime.UtcNow, 500000m, "MXN", 90, ""), "User");
        await _service.CreateCashFlowForecastAsync(new CreateCashFlowForecastRequest(1, "Pago", 20, "Prov", "P1", "", DateTime.UtcNow, DateTime.UtcNow, 200000m, "MXN", 90, ""), "User");

        var kpis = await _service.GetKpisAsync(1);

        kpis.IsSuccess.Should().BeTrue();
        kpis.Value.TotalActiveCostCenters.Should().Be(2);
        kpis.Value.NetCashFlowForecastMxn.Should().Be(300000m); 
        kpis.Value.PendingCollectionCommitments.Should().Be(1);
        kpis.Value.PendingPaymentCommitments.Should().Be(1);
    }
}
