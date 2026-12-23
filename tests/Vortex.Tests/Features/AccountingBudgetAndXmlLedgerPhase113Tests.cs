using System;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class AccountingBudgetAndXmlLedgerPhase113Tests
{
    private readonly VortexDbContext _db;
    private readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    private readonly AccountingBudgetAndXmlLedgerService _service;

    public AccountingBudgetAndXmlLedgerPhase113Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"AccountingBudget_TestDb_{Guid.NewGuid()}")
            .Options;

        _db = new VortexDbContext(options);
        _policyProviderMock = new Mock<ITenantPolicyProvider>();

        _policyProviderMock
            .Setup(p => p.GetPolicy<IAccountingBudgetAndXmlLedgerPolicy>(1))
            .Returns(new DefaultAccountingBudgetAndXmlLedgerPolicy());

        _policyProviderMock
            .Setup(p => p.GetPolicy<IAccountingBudgetAndXmlLedgerPolicy>(2))
            .Returns(new StrictProfileAccountingBudgetAndXmlLedgerPolicy());

        _service = new AccountingBudgetAndXmlLedgerService(_db, _policyProviderMock.Object);
    }

    [Fact]
    public async Task GetSummaryAsync_ReturnsValidSummaryAndSeedsInitialData()
    {
        var result = await _service.GetSummaryAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.CompanyId.Should().Be(1);
        result.Value.TotalAnnualBudgetAllocated.Should().BeGreaterThan(0);
        result.Value.ActiveTenantPolicyName.Should().Contain("Vortex");
    }

    [Fact]
    public async Task CreateAnnualBudget_WithinPolicy_Succeeds()
    {
        var dto = new CreateAccountingAnnualBudgetDto(
            CompanyId: 1,
            FiscalYear: 2026,
            AccountId: 50199,
            AccountCode: "501-09-001",
            AccountName: "Gastos de Peaje y Casetas",
            CostCenterCode: "CC-RUTAS-SUR",
            MonthlyBaseBudget: 50000m,
            ExecutedAmountYtd: 200000m,
            Notes: "Partida de telepeaje IAVE"
        );

        var result = await _service.CreateAnnualBudgetAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.TotalAnnualBudget.Should().Be(600000m);
        result.Value.RemainingBudgetAmount.Should().Be(400000m);
        result.Value.ExecutionPercentage.Should().Be(33.33m);
    }

    [Fact]
    public async Task CreateAnnualBudget_Company2_ZeroToleranceOverrun_Fails()
    {
        var dto = new CreateAccountingAnnualBudgetDto(
            CompanyId: 2,
            FiscalYear: 2026,
            AccountId: 50198,
            AccountCode: "501-99-002",
            AccountName: "Partida Especial Operativa",
            CostCenterCode: "CC-ESPECIAL",
            MonthlyBaseBudget: 10000m, 
            ExecutedAmountYtd: 150000m, 
            Notes: "Intento de sobregiro"
        );

        var result = await _service.CreateAnnualBudgetAsync(dto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Cero tolerancia");
    }

    [Fact]
    public async Task UpsertPeriodBalance_Company2_ClosingWithoutSupervisor_Fails()
    {
        var dto = new CreateOrUpdatePeriodBalanceDto(
            CompanyId: 2,
            FiscalYear: 2026,
            FiscalMonth: 10,
            AccountId: 10201,
            AccountCode: "102-01-001",
            AccountName: "Bancos Nacionales",
            SatGroupCode: "102.01",
            OpeningBalance: 5000000m,
            TotalDebits: 1000000m,
            TotalCredits: 800000m,
            PeriodLockStatus: "CERRADO_DEFINITIVO",
            LockedModulesList: "BANCOS,CXP",
            AuthorizedBySupervisor: null 
        );

        var result = await _service.UpdatePeriodBalanceAsync(dto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("AuthorizedBySupervisor");
    }

    [Fact]
    public async Task UpsertPeriodBalance_WithSupervisor_Succeeds()
    {
        var dto = new CreateOrUpdatePeriodBalanceDto(
            CompanyId: 2,
            FiscalYear: 2026,
            FiscalMonth: 10,
            AccountId: 10201,
            AccountCode: "102-01-001",
            AccountName: "Bancos Nacionales",
            SatGroupCode: "102.01",
            OpeningBalance: 5000000m,
            TotalDebits: 1000000m,
            TotalCredits: 800000m,
            PeriodLockStatus: "CERRADO_DEFINITIVO",
            LockedModulesList: "BANCOS,CXP,NOMINA",
            AuthorizedBySupervisor: "CP. Roberto Gómez - Contralor General"
        );

        var result = await _service.UpdatePeriodBalanceAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.ClosingBalance.Should().Be(5200000m);
    }

    [Fact]
    public async Task GenerateSatXmlSubmission_PoliciesPeriod_MissingOrderNumber_Fails()
    {
        var dto = new GenerateSatElectronicXmlDto(
            CompanyId: 1,
            Rfc: "VTX850321B71",
            FiscalYear: 2026,
            FiscalMonth: 9,
            DocumentType: "POLIZAS_PERIODO",
            SendType: "N",
            RequestType: "AF", 
            OrderNumber: null, 
            ProcedureNumber: null,
            TotalAccountsOrPolicies: 50
        );

        var result = await _service.GenerateSatXmlSubmissionAsync(dto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Número de Orden (NumOrden) es obligatorio");
    }

    [Fact]
    public async Task GenerateSatXmlSubmission_ValidRequest_ComputesSealAndSucceeds()
    {
        var dto = new GenerateSatElectronicXmlDto(
            CompanyId: 1,
            Rfc: "VTX850321B71",
            FiscalYear: 2026,
            FiscalMonth: 9,
            DocumentType: "BALANZA_COMPROBACION",
            SendType: "N",
            RequestType: "NA",
            OrderNumber: null,
            ProcedureNumber: null,
            TotalAccountsOrPolicies: 180
        );

        var result = await _service.GenerateSatXmlSubmissionAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.SatDigitalSeal.Should().NotBeNullOrEmpty();
        result.Value.XmlContentPreview.Should().Contain("BCE:Balanza");
    }

    [Fact]
    public async Task ExecutePolicyRegenerationBatch_UnbalancedDebitsAndCredits_Fails()
    {
        var dto = new ExecutePolicyRegenerationBatchDto(
            CompanyId: 1,
            OperationType: "REGENERACION_AUTOMATICA",
            SourceModule: "FACTURACION",
            FiscalYear: 2026,
            FiscalMonth: 10,
            TotalPoliciesProcessed: 10,
            TotalDebitsAmount: 100000m,
            TotalCreditsAmount: 95000m, 
            ExecutionNotes: "Prueba descuadre"
        );

        var result = await _service.ProcessPolicyRegenerationBatchAsync(dto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Partida Doble Contable");
    }

    [Fact]
    public async Task ExecutePolicyRegenerationBatch_Balanced_SucceedsWithIntegrityHash()
    {
        var dto = new ExecutePolicyRegenerationBatchDto(
            CompanyId: 1,
            OperationType: "REGENERACION_AUTOMATICA",
            SourceModule: "FACTURACION",
            FiscalYear: 2026,
            FiscalMonth: 10,
            TotalPoliciesProcessed: 20,
            TotalDebitsAmount: 250000m,
            TotalCreditsAmount: 250000m,
            ExecutionNotes: "Pólizas de venta del mes"
        );

        var result = await _service.ProcessPolicyRegenerationBatchAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.IsBalanced.Should().BeTrue();
        result.Value.IntegritySignatureSha256.Should().NotBeNullOrEmpty();
    }
}
