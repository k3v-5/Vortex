using System;
using System.Threading.Tasks;
using Vortex.Application.Features.CommercialChannels.Dtos;
using Vortex.Application.Features.CommercialChannels.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Vortex.Tests.Features;

public class CommercialChannelsPhase200Tests
{
    private class MockTenantContext : ITenantContext
    {
        public int CurrentCompanyId { get; set; } = 1;
        public string CurrentUser { get; set; } = "TEST_USER";

        public void SetTenant(int companyId, string user = "SYSTEM")
        {
            CurrentCompanyId = companyId;
            CurrentUser = user;
        }
    }

    private (ICommercialChannelsExecutiveService service, VortexDbContext db, MockTenantContext tenantContext) CreateTestSetup(int companyId = 1)
    {
        var services = new ServiceCollection();
        services.AddTransient<DefaultCommercialChannelsExecutivePolicy>();
        services.AddTransient<StrictProfileCommercialChannelsExecutivePolicy>();
        var sp = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();

        var policyProvider = new TenantPolicyProvider(sp);
        var tenantContext = new MockTenantContext { CurrentCompanyId = companyId };

        var dbOptions = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Vortex_Phase200_TestDb_{Guid.NewGuid()}")
            .Options;

        var db = new VortexDbContext(dbOptions, tenantContext);
        var service = new CommercialChannelsExecutiveService(db, policyProvider, tenantContext);

        return (service, db, tenantContext);
    }

    [Fact]
    public async Task CreateSalesChannel_WithValidCommission_ShouldSucceed()
    {
        var (service, _, _) = CreateTestSetup(companyId: 1);

        var request = new CreateCommercialSalesChannelRequest(
            "CAN-DIR",
            "Venta Directa Corporativa",
            "Canal de atención directa a cuentas estratégicas",
            2.50m,
            false
        );

        var result = await service.CreateSalesChannelAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.ChannelCode.Should().Be("CAN-DIR");
        result.Value.DefaultCommissionRatePercent.Should().Be(2.50m);
        result.Value.Status.Should().Be("ACTIVO");
    }

    [Fact]
    public async Task CreateSalesChannel_WithExcessiveCommission_ShouldFailByPolicy()
    {

        var (service, _, _) = CreateTestSetup(companyId: 2);

        var request = new CreateCommercialSalesChannelRequest(
            "CAN-BROK",
            "Brokeraje Externo",
            "Canal de brokers mayoristas",
            4.50m, 
            false
        );

        var result = await service.CreateSalesChannelAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("excede el límite permitido");
    }

    [Fact]
    public async Task CreateReturnReason_ValidParameters_ShouldSucceed()
    {
        var (service, _, _) = CreateTestSetup(companyId: 1);

        var request = new CreateCommercialReturnReasonRequest(
            "DEV-RECH-01",
            "Rechazo de mercancía por empaque mojado",
            "DANIO_MERCANCIA",
            true,
            true
        );

        var result = await service.CreateReturnReasonAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.ReturnTypeCode.Should().Be("DEV-RECH-01");
        result.Value.GeneratesCreditNote.Should().BeTrue();
    }

    [Fact]
    public async Task AssignAccountExecutive_ValidRelationship_ShouldSucceed()
    {
        var (service, _, _) = CreateTestSetup(companyId: 1);

        var request = new AssignAccountExecutiveRequest(
            "EJEC-007",
            "Lic. Fernando Montes",
            "fmontes@vortex.com",
            105,
            "Ternium Aceros de México SA de CV",
            100.00m
        );

        var result = await service.AssignAccountExecutiveAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.ExecutiveCode.Should().Be("EJEC-007");
        result.Value.CommissionSplitPercent.Should().Be(100.00m);
    }

    [Fact]
    public async Task RegisterCommissionAgent_ValidData_ShouldSucceed()
    {
        var (service, _, _) = CreateTestSetup(companyId: 1);

        var request = new RegisterCommissionAgentRequest(
            "AGT-99",
            "Agencia Logística y Aduanal del Norte",
            "ALA010203XX1",
            "012180001234567890"
        );

        var result = await service.CreateCommissionAgentAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.AgentCode.Should().Be("AGT-99");
        result.Value.TaxIdRfc.Should().Be("ALA010203XX1");
        result.Value.Status.Should().Be("ACTIVO");
    }

    [Fact]
    public async Task CreateRemittance_Company1_ShouldUseSupervisorSignoff()
    {
        var (service, _, _) = CreateTestSetup(companyId: 1);

        var request = new CreateRemittanceRequest(
            "REM-2026-001",
            "Terminal Monterrey",
            "Terminal Laredo",
            45000.00m,
            "DHL-TRACK-9921"
        );

        var result = await service.CreateRemittanceAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.AuthorizedByUserId.Should().Be("SUPERVISOR_PATIO");
        result.Value.Status.Should().Be("EN_TRANSITO");
    }

    [Fact]
    public async Task CreateRemittance_Company2_ShouldRequireCentralAuditorSignoff()
    {
        var (service, _, _) = CreateTestSetup(companyId: 2);

        var request = new CreateRemittanceRequest(
            "REM-2026-002",
            "Terminal Altamira",
            "Terminal Querétaro",
            75000.00m,
            "FEDEX-TRK-7711"
        );

        var result = await service.CreateRemittanceAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.AuthorizedByUserId.Should().Be("AUDITOR_GERENCIA_CENTRAL");
    }

    [Fact]
    public async Task AssignFuelCard_WithinPolicyLimit_ShouldSucceed()
    {
        var (service, _, _) = CreateTestSetup(companyId: 1);

        var request = new AssignFuelCardRequest(
            "************4412",
            "EFECTIVALE",
            "77-AA-2B",
            "T-101",
            60000.00m,
            DateTime.UtcNow.AddYears(2)
        );

        var result = await service.AssignFuelCardAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.AvailableBalanceMxn.Should().Be(60000.00m);
        result.Value.Status.Should().Be("ACTIVA");
    }

    [Fact]
    public async Task AssignFuelCard_ExceedingCompany2PolicyLimit_ShouldFail()
    {

        var (service, _, _) = CreateTestSetup(companyId: 2);

        var request = new AssignFuelCardRequest(
            "************9988",
            "EDENRED",
            "88-BB-3C",
            "T-202",
            55000.00m, 
            DateTime.UtcNow.AddYears(1)
        );

        var result = await service.AssignFuelCardAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("excede el máximo permitido por la política");
    }

    [Fact]
    public async Task LogWeeklyKilometers_ValidOdometers_CalculatesCorrectEfficiency()
    {
        var (service, _, _) = CreateTestSetup(companyId: 1);

        var request = new LogWeeklyKilometersRequest(
            "T-505",
            42,
            2026,
            120000.00m,
            123500.00m, 
            1250.00m, 
            "MONTERREY - NUEVO LAREDO"
        );

        var result = await service.LogWeeklyKilometersAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalTraveledKm.Should().Be(3500.00m);
        result.Value.FuelEfficiencyKmPerLiter.Should().Be(2.80m);
    }

    [Fact]
    public async Task LogWeeklyKilometers_InvalidOdometers_ShouldFail()
    {
        var (service, _, _) = CreateTestSetup(companyId: 1);

        var request = new LogWeeklyKilometersRequest(
            "T-505",
            42,
            2026,
            125000.00m,
            120000.00m, 
            1000.00m,
            "CORREDOR CENTRAL"
        );

        var result = await service.LogWeeklyKilometersAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("no puede ser menor al odómetro inicial");
    }

    [Fact]
    public async Task CreateTraineePayrollPeriod_AboveGraduationGrade_ShouldBePaid()
    {
        var (service, _, _) = CreateTestSetup(companyId: 1);

        var request = new CreateTraineePayrollPeriodRequest(
            "ESC-2026-10",
            "ESCUELITA_OPERADORES",
            DateTime.UtcNow.AddDays(-15),
            DateTime.UtcNow,
            12,
            48000.00m,
            88.50m 
        );

        var result = await service.CreateTraineePayrollPeriodAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("PAGADO");
        result.Value.EnrolledTraineesCount.Should().Be(12);
    }

    [Fact]
    public async Task CreateTraineePayrollPeriod_Company2_BelowGraduationGrade_ShouldHaveAuditObservations()
    {

        var (service, _, _) = CreateTestSetup(companyId: 2);

        var request = new CreateTraineePayrollPeriodRequest(
            "ESC-2026-11",
            "AMARRADORES_PLATAFORMA",
            DateTime.UtcNow.AddDays(-15),
            DateTime.UtcNow,
            8,
            32000.00m,
            85.00m 
        );

        var result = await service.CreateTraineePayrollPeriodAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("OBSERVACIONES_AUDITORIA");
    }

    [Fact]
    public async Task GetKpiSummary_ShouldReturnConsistentMetrics()
    {
        var (service, _, _) = CreateTestSetup(companyId: 1);

        await service.CreateSalesChannelAsync(new CreateCommercialSalesChannelRequest("CAN-1", "Canal 1", "Desc", 2.0m, false));
        await service.AssignFuelCardAsync(new AssignFuelCardRequest("****1111", "EFECTIVALE", "11-AA-1A", "T-01", 40000m, DateTime.UtcNow.AddYears(1)));

        var kpiResult = await service.GetKpiSummaryAsync();

        kpiResult.IsSuccess.Should().BeTrue();
        kpiResult.Value.ActiveSalesChannelsCount.Should().Be(1);
        kpiResult.Value.ActiveFuelCardsCount.Should().Be(1);
    }
}
