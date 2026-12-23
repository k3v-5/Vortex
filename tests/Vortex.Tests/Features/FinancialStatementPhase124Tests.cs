using System;
using System.Threading.Tasks;
using Vortex.Application.Contracts;
using Vortex.Application.Features.FinancialStatements.Dtos;
using Vortex.Application.Features.FinancialStatements.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

using Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

namespace Vortex.Tests.Features;

public class FinancialStatementPhase124Tests
{
    private static (FinancialStatementService Service, VortexDbContext DbContext) CreateServiceWithDb(int activeCompanyId = 1)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(activeCompanyId);

        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Phase124_FinancialStatements_{Guid.NewGuid()}")
            .Options;

        var dbContext = new VortexDbContext(options, tenantMock.Object);

        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        policyProviderMock
            .Setup(p => p.GetPolicy<IFinancialStatementPolicy>(1))
            .Returns(new FinancialStatementDefaultPolicy());
        policyProviderMock
            .Setup(p => p.GetPolicy<IFinancialStatementPolicy>(2))
            .Returns(new FinancialStatementSpecializedPolicy());

        FinancialStatementCatalogSeeder.SeedAsync(dbContext, 1, policyProviderMock.Object).GetAwaiter().GetResult();
        FinancialStatementCatalogSeeder.SeedAsync(dbContext, 2, policyProviderMock.Object).GetAwaiter().GetResult();
        var service = new FinancialStatementService(
            dbContext,
            policyProviderMock.Object,
            new CreateFinancialStatementConfigurationValidator(),
            new UpdateCompanyAccountingParameterValidator(),
            new CloseAccountingPeriodValidator(),
            new GenerateFinancialStatementReportValidator(),
            new TransferPolicyDetailMovementValidator());
        return (service, dbContext);
    }

    private static FinancialStatementService CreateService(int activeCompanyId = 1)
        => CreateServiceWithDb(activeCompanyId).Service;

    [Fact]
    public void Policies_ShouldDifferentiateRules_BetweenDefaultAndSpecialized()
    {
        var defaultPolicy = new FinancialStatementDefaultPolicy();
        var specializedPolicy = new FinancialStatementSpecializedPolicy();

        defaultPolicy.PolicyCode.Should().Be("POL-FIN-STMT-VTX-01");
        defaultPolicy.MaxAllowedBudgetVariancePercent.Should().Be(10.0m);
        defaultPolicy.MaxDaysForMonthlyClosingGracePeriod.Should().Be(10);
        defaultPolicy.RequireHmacSha256ApprovalForFinancialStatements.Should().BeFalse();
        defaultPolicy.ThresholdAmountForDualSignatureReclassificationMxn.Should().Be(50000.0m);

        specializedPolicy.PolicyCode.Should().Be("POL-FIN-STMT-VTX-SPEC");
        specializedPolicy.MaxAllowedBudgetVariancePercent.Should().Be(3.0m);
        specializedPolicy.MaxDaysForMonthlyClosingGracePeriod.Should().Be(5);
        specializedPolicy.RequireHmacSha256ApprovalForFinancialStatements.Should().BeTrue();
        specializedPolicy.ThresholdAmountForDualSignatureReclassificationMxn.Should().Be(15000.0m);
    }

    [Fact]
    public void Policy_ValidateFinancialStatementPublishing_ShouldEnforceRulesForSpecialized()
    {
        var specializedPolicy = new FinancialStatementSpecializedPolicy();

        var resNoHmac = specializedPolicy.ValidateFinancialStatementPublishing(
            statementType: "EstadoResultados",
            fiscalYear: 2026,
            fiscalMonth: 10,
            totalAssets: 1000000m,
            totalLiabilitiesAndEquity: 1000000m,
            approvalTokenHmac: null
        );
        resNoHmac.IsSuccess.Should().BeFalse();
        resNoHmac.ErrorCode.Should().Be("VTX_FINANCIAL_APPROVAL_REQUIRED");

        var resWithHmac = specializedPolicy.ValidateFinancialStatementPublishing(
            statementType: "BalanceGeneral",
            fiscalYear: 2026,
            fiscalMonth: 10,
            totalAssets: 1000000m,
            totalLiabilitiesAndEquity: 1000000m,
            approvalTokenHmac: "HMAC-SECRET-TOKEN-9981"
        );
        resWithHmac.IsSuccess.Should().BeTrue();

        var resUnbalanced = specializedPolicy.ValidateFinancialStatementPublishing(
            statementType: "BalanceGeneral",
            fiscalYear: 2026,
            fiscalMonth: 10,
            totalAssets: 1000500m,
            totalLiabilitiesAndEquity: 1000000m,
            approvalTokenHmac: "HMAC-SECRET-TOKEN-9981"
        );
        resUnbalanced.IsSuccess.Should().BeFalse();
        resUnbalanced.ErrorCode.Should().Be("VTX_SOX_UNBALANCED_SHEET");
    }

    [Fact]
    public async Task GetFinancialKpisAsync_ShouldReturnValidKpisForCompany()
    {
        var service = CreateService(1);

        var kpis = await service.GetFinancialKpisAsync(1, 2026, 10);
        kpis.IsSuccess.Should().BeTrue();
        kpis.Value!.NetRevenueMxn.Should().BeGreaterThan(0m);
        kpis.Value.GrossMarginPercent.Should().BeGreaterThan(0m);
        kpis.Value.TotalAssetsMxn.Should().BeGreaterThan(0m);
        kpis.Value.IsFiscalTrialBalanced.Should().BeTrue();
        kpis.Value.OpenPeriodsCount.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task Configurations_Crud_ShouldWorkProperly()
    {
        var service = CreateService(1);

        var createCmd = new CreateFinancialStatementConfigurationCommand(
            Name: "P&L División Frigorífica 2026",
            StatementType: "EstadoResultados",
            AccountantName: "C.P. Ana Karen Treviño",
            ProfessionalLicense: "CP-448190-NL",
            AuthorizerName: "Lic. Manuel Garza",
            AuthorizerPosition: "Director de Administración",
            ReportLegend: "Cifras auditadas NIF B-3",
            CompareAgainstBudget: true
        );

        var created = await service.CreateConfigurationAsync(1, createCmd, "Admin");
        created.IsSuccess.Should().BeTrue();
        created.Value!.Name.Should().Be("P&L División Frigorífica 2026");

        var list = await service.GetConfigurationsAsync(1, "EstadoResultados");
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().Contain(c => c.Name == "P&L División Frigorífica 2026");

        var updateCmd = new UpdateFinancialStatementConfigurationCommand(
            Name: "P&L División Frigorífica y Congelados 2026",
            AccountantName: "C.P. Ana Karen Treviño",
            ProfessionalLicense: "CP-448190-NL",
            AuthorizerName: "Lic. Manuel Garza",
            AuthorizerPosition: "Director de Operaciones",
            ReportLegend: "Revisado por auditoría externa",
            CompareAgainstBudget: true,
            Status: "Activo"
        );

        var updated = await service.UpdateConfigurationAsync(created.Value.Id, updateCmd, "Admin");
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Name.Should().Be("P&L División Frigorífica y Congelados 2026");

        var deleted = await service.DeleteConfigurationAsync(created.Value.Id, "Admin");
        deleted.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task GenerateIncomeStatementReport_ShouldCalculateTotalsAndVariances()
    {
        var (service, dbContext) = CreateServiceWithDb(1);
        var now = DateTime.UtcNow;
        var entry = new AccountingJournalEntry
        {
            CompanyId = 1,
            Folio = "POL-INC-10",
            Series = "IG",
            EntryType = JournalEntryType.Diario,
            EntryDateUtc = new DateTime(2026, 10, 15, 12, 0, 0, DateTimeKind.Utc),
            FiscalYear = 2026,
            FiscalMonth = 10,
            Concept = "Reconocimiento de ingresos y costos operativos octubre 2026",
            TotalDebits = 140000m,
            TotalCredits = 140000m,
            Status = JournalEntryStatus.Applied,
            CreatedAtUtc = now,
            CreatedBy = "TEST"
        };
        entry.Items.Add(new AccountingJournalEntryItem { LineNumber = 1, AccountCode = "1101-001", AccountName = "Bancos", Debit = 100000m, Credit = 0m, Reference = "F-100", LineConcept = "Cobro flete", CreatedAtUtc = now, CreatedBy = "TEST" });
        entry.Items.Add(new AccountingJournalEntryItem { LineNumber = 2, AccountCode = "4101-001", AccountName = "Ingresos por Fletes Carretera Nacional", Debit = 0m, Credit = 100000m, Reference = "F-100", LineConcept = "Ingreso flete", CreatedAtUtc = now, CreatedBy = "TEST" });
        entry.Items.Add(new AccountingJournalEntryItem { LineNumber = 3, AccountCode = "5101-001", AccountName = "Consumo de Combustible Diésel en Ruta", Debit = 40000m, Credit = 0m, Reference = "D-200", LineConcept = "Costo combustible", CreatedAtUtc = now, CreatedBy = "TEST" });
        entry.Items.Add(new AccountingJournalEntryItem { LineNumber = 4, AccountCode = "1101-001", AccountName = "Bancos", Debit = 0m, Credit = 40000m, Reference = "D-200", LineConcept = "Pago combustible", CreatedAtUtc = now, CreatedBy = "TEST" });
        dbContext.AccountingJournalEntries.Add(entry);
        await dbContext.SaveChangesAsync();

        var configs = await service.GetConfigurationsAsync(1, "EstadoResultados");
        configs.IsSuccess.Should().BeTrue();
        configs.Value.Should().NotBeEmpty();
        var configId = configs.Value[0].Id;

        var query = new GenerateFinancialStatementReportQuery(
            ConfigurationId: configId,
            FiscalYear: 2026,
            FiscalMonth: 10,
            CostCenterCode: "CC-MTY-01",
            IncludeComparisonWithBudget: true,
            ApprovalTokenHmac: null
        );

        var report = await service.GenerateIncomeStatementReportAsync(1, query);
        report.IsSuccess.Should().BeTrue();
        report.Value!.TotalRevenuesMxn.Should().Be(100000m);
        report.Value.TotalCostOfSalesMxn.Should().Be(40000m);
        report.Value.GrossProfitMxn.Should().Be(60000m);
        report.Value.Sections.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GenerateBalanceSheetReport_ShouldEnforceBalancedPatrimony()
    {
        var service = CreateService(1);

        var configs = await service.GetConfigurationsAsync(1, "BalanceGeneral");
        configs.IsSuccess.Should().BeTrue();
        configs.Value.Should().NotBeEmpty();
        var configId = configs.Value[0].Id;

        var query = new GenerateFinancialStatementReportQuery(
            ConfigurationId: configId,
            FiscalYear: 2026,
            FiscalMonth: 10,
            CostCenterCode: null,
            IncludeComparisonWithBudget: false,
            ApprovalTokenHmac: null
        );

        var report = await service.GenerateBalanceSheetReportAsync(1, query);
        report.IsSuccess.Should().BeTrue();
        report.Value!.TotalAssetsMxn.Should().Be(report.Value.TotalLiabilitiesMxn + report.Value.TotalEquityMxn);
        report.Value.IsBalanced.Should().BeTrue();
    }

    [Fact]
    public async Task GenerateFiscalTrialBalance_ShouldReturnSatGroupedAccounts()
    {
        var service = CreateService(1);

        var query = new GenerateTrialBalanceReportQuery(
            FiscalYear: 2026,
            FiscalMonth: 10,
            StartAccountCode: null,
            EndAccountCode: null,
            MaxAccountLevel: 1,
            OnlyAccountsWithMovements: false
        );

        var trial = await service.GenerateFiscalTrialBalanceReportAsync(1, query);
        trial.IsSuccess.Should().BeTrue();
        trial.Value!.TotalDebitsMxn.Should().Be(trial.Value.TotalCreditsMxn);
        trial.Value.IsBalanced.Should().BeTrue();
        trial.Value.Items.Should().NotBeEmpty();
        trial.Value.Items[0].SatGroupingCode.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task AccountingPeriods_ClosePeriod_ShouldEnforcePolicyRules()
    {
        var service = CreateService(1);

        var periods = await service.GetAccountingPeriodsAsync(1, 2026);
        periods.IsSuccess.Should().BeTrue();
        periods.Value.Should().HaveCount(12);

        var cmd = new CloseAccountingPeriodCommand(
            FiscalYear: 2026,
            FiscalMonth: 10,
            AuthorizationTokenHmac: "CLOSING-TOKEN-AUTH"
        );

        var closed = await service.ClosePeriodAsync(1, cmd, "ContadorGeneral");
        closed.IsSuccess.Should().BeTrue();
        closed.Value!.Status.Should().Be("Cerrado");
        closed.Value.ClosingHashSha256.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task CorporateAccountingParameters_ShouldUpdateProperly()
    {
        var service = CreateService(1);

        var parameters = await service.GetAccountingParametersAsync(1, null);
        parameters.IsSuccess.Should().BeTrue();
        parameters.Value.Should().NotBeEmpty();

        var firstParam = parameters.Value[0];
        var updateCmd = new UpdateCompanyAccountingParameterCommand(
            ParameterValue: "3201-099",
            AccountId: 3299,
            AccountCode: "3201-099",
            AccountName: "Cuenta de Ajuste de Ejercicio",
            Status: "ACTIVO"
        );

        var updated = await service.UpdateAccountingParameterAsync(firstParam.Id, updateCmd, "Admin");
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.ParameterValue.Should().Be("3201-099");
    }

    [Fact]
    public async Task AuxiliaryLedger_And_TransferMovement_ShouldSucceedWithValidation()
    {
        var service = CreateService(1);

        var query = new AccountingAuxiliaryLedgerQuery(
            StartAccountCode: "4101-001",
            EndAccountCode: "5101-999",
            StartDateUtc: DateTime.UtcNow.AddDays(-30),
            EndDateUtc: DateTime.UtcNow,
            BeneficiaryName: null,
            Reference: null,
            PolicyType: null,
            OnlyFiscal: true
        );

        var ledger = await service.GetAuxiliaryLedgerAsync(1, query);
        ledger.IsSuccess.Should().BeTrue();
        ledger.Value!.Entries.Should().NotBeEmpty();

        var entryToTransfer = ledger.Value.Entries[0];
        var transferCmd = new TransferPolicyDetailMovementCommand(
            SourceMovementId: entryToTransfer.Id,
            SourceAccountCode: entryToTransfer.AccountCode,
            TargetAccountCode: "4101-002",
            AmountMxn: 12500m,
            ReclassificationReason: "Ajuste contable por reclasificación a flete transfer",
            AuthorizationTokenHmac: null
        );

        var transferResult = await service.TransferJournalDetailMovementAsync(1, transferCmd, "Reclasificador");
        transferResult.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public void DynamicLookupAndBrowserRegistry_ShouldIncludePhase124Registrations()
    {
        var sqlExecutorMock = new Mock<ISqlProcedureExecutor>();
        var lookupService = new DynamicLookupService(sqlExecutorMock.Object);
        var browserService = new DynamicBrowserService(sqlExecutorMock.Object);

        string[] expectedLookups = {
            "pick-abc-estado-resultados-mayor",
            "pick-estado-resultados-titulo",
            "pick-estado-resultados-detalle-concepto",
            "pick-estado-resultados-detalle-polizas",
            "pick-cuentas-contables-estado-resultados",
            "pick-aux-contable",
            "pick-aux-contable-fiscal",
            "pick-cuenta-contable-beneficiario",
            "pick-cuenta-contable-cierre",
            "pick-list-cuentas-contables-afectables",
            "pick-cuenta-contable-traspaso-detalle-poliza"
        };

        var availableLookups = lookupService.GetAvailableLookupKeys();
        foreach (var lookupKey in expectedLookups)
        {
            availableLookups.Should().Contain(lookupKey, $"El lookup '{lookupKey}' debe estar registrado.");
        }

        string[] expectedBrowsers = {
            "brw-estado-resultados",
            "brw-balance-general",
            "brw-balance-general-periodos",
            "brw-reporte-balanza-fiscal",
            "brw-reportes-contables-periodos",
            "brw-detalle-de-auxiliar"
        };

        var availableBrowsers = browserService.GetAvailableBrowserKeys();
        foreach (var browserKey in expectedBrowsers)
        {
            availableBrowsers.Should().Contain(browserKey, $"El browser '{browserKey}' debe estar registrado.");
        }
    }
}
