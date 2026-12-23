using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Vortex.Tests.Features;

public class DriverSettlementWorkflowTests
{
    private static (VortexDbContext Context, IDriverSettlementService Service, ITenantPolicyProvider PolicyProvider) CreateTestEnvironment(int companyId = 1)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        var dbName = Guid.NewGuid().ToString();
        services.AddDbContext<VortexDbContext>(options =>
            options.UseInMemoryDatabase(dbName));

        services.AddScoped<ITenantContext>(_ =>
        {
            var tc = new TenantContext();
            tc.SetTenant(companyId);
            return tc;
        });

        services.AddTransient<DefaultDriverSettlementPolicy>();
        services.AddTransient<StrictProfileDriverSettlementPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();
        services.AddScoped<IDriverSettlementService, DriverSettlementService>();

        var provider = services.BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<IDriverSettlementService>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        return (context, service, policyProvider);
    }

    [Fact]
    public async Task DriverSettlementService_AddPerceptionAndDeduction_RecalculatesNetPayable()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var settlementDto = new CreateDriverTripSettlementDto(
            OperatorEmployeeId: 12,
            OperatorName: "Mateo Villalobos",
            OperatorRfc: "VILM870202TT1",
            SettlementType: "KILOMETRAJE_DESTADO",
            FiscalPeriodYear: 2026,
            FiscalPeriodWeekOrMonth: 42,
            PeriodStartDateUtc: DateTime.UtcNow.AddDays(-3),
            PeriodEndDateUtc: DateTime.UtcNow,
            InitialOdometerKm: 80000m,
            FinalOdometerKm: 80500m,
            Currency: "MXN",
            PaymentMethod: "SPEI",
            BankAccountOrClabe: "012580012345678901",
            Notes: ""
        );
        var createResult = await service.CreateSettlementAsync(settlementDto, 1, "test_user", CancellationToken.None);
        var settlementId = createResult.Value!.Id;

        var percDto = new AddPerceptionDto(
            DriverTripSettlementId: settlementId,
            PerceptionType: "BONO_MANIOBRA",
            Description: "Apoyo maniobra de descarga en cedis",
            Quantity: 1m,
            UnitRate: 600m,
            SatPerceptionCode: "038",
            IsFiscalExempt: false
        );
        var percRes = await service.CreatePerceptionAsync(percDto, 1, "test_user", CancellationToken.None);
        percRes.IsSuccess.Should().BeTrue();

        var dedDto = new AddDeductionDto(
            DriverTripSettlementId: settlementId,
            DeductionType: "AMORTIZACION_ANTICIPO",
            Description: "Descuento anticipo ANT-2026-999",
            Amount: 1200m,
            SatDeductionCode: "004",
            IsFiscalDeduction: true,
            SourceEntityId: 999,
            SourceReferenceFolio: "ANT-2026-999"
        );
        var dedRes = await service.CreateDeductionAsync(dedDto, 1, "test_user", CancellationToken.None);
        dedRes.IsSuccess.Should().BeTrue();

        var updatedResult = await service.GetSettlementByIdAsync(settlementId, 1, CancellationToken.None);
        updatedResult.IsSuccess.Should().BeTrue();
        var updated = updatedResult.Value!;

        updated.TotalPerceptionsAmount.Should().Be(1950m);
        updated.TotalDeductionsAmount.Should().Be(1200m);
        updated.NetPayableAmount.Should().Be(1950m - 1200m);
    }

    [Fact]
    public async Task DriverSettlementService_FuelEconomyEvaluation_AwardsBonusWhenEfficient()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var settlementDto = new CreateDriverTripSettlementDto(
            OperatorEmployeeId: 15,
            OperatorName: "Esteban Rivas",
            OperatorRfc: "RIVE830808MM3",
            SettlementType: "KILOMETRAJE_DESTADO",
            FiscalPeriodYear: 2026,
            FiscalPeriodWeekOrMonth: 42,
            PeriodStartDateUtc: DateTime.UtcNow.AddDays(-7),
            PeriodEndDateUtc: DateTime.UtcNow,
            InitialOdometerKm: 200000m,
            FinalOdometerKm: 201000m,
            Currency: "MXN",
            PaymentMethod: "SPEI",
            BankAccountOrClabe: "012580012345678901",
            Notes: ""
        );
        var createResult = await service.CreateSettlementAsync(settlementDto, 1, "test_user", CancellationToken.None);
        var settlementId = createResult.Value!.Id;

        var evalDto = new CalculateFuelEconomyDto(
            DriverTripSettlementId: settlementId,
            TotalDieselLitersReal: 380m,
            FuelPricePerLiter: 25.00m
        );

        var evalResult = await service.CalculateFuelEconomyAsync(evalDto, 1, "combustible_supervisor", CancellationToken.None);
        evalResult.IsSuccess.Should().BeTrue();

        var updatedResult = await service.GetSettlementByIdAsync(settlementId, 1, CancellationToken.None);
        updatedResult.IsSuccess.Should().BeTrue();
        var updated = updatedResult.Value!;
        updated.TotalDieselLitersReal.Should().Be(380m);
        updated.AverageFuelEconomyKmPerLiter.Should().BeGreaterThan(2.5m);
        updated.FuelBonusOrPenaltyAmount.Should().BeGreaterThan(0m);

        updated.Perceptions.Should().Contain(p => p.PerceptionType == "BONO_COMBUSTIBLE");
    }

    [Fact]
    public async Task DriverSettlementService_AuthorizationAndFiscalStamping_CompletesWorkflow()
    {
        var (context, service, _) = CreateTestEnvironment(2);

        var settlementDto = new CreateDriverTripSettlementDto(
            OperatorEmployeeId: 20,
            OperatorName: "Armando Paredes",
            OperatorRfc: "PAAR900101890",
            SettlementType: "COMISION_FLETE",
            FiscalPeriodYear: 2026,
            FiscalPeriodWeekOrMonth: 42,
            PeriodStartDateUtc: DateTime.UtcNow.AddDays(-7),
            PeriodEndDateUtc: DateTime.UtcNow,
            InitialOdometerKm: 150000m,
            FinalOdometerKm: 151500m,
            Currency: "MXN",
            PaymentMethod: "SPEI",
            BankAccountOrClabe: "072580019283746501",
            Notes: ""
        );
        var createResult = await service.CreateSettlementAsync(settlementDto, 2, "test_user", CancellationToken.None);
        var settlementId = createResult.Value!.Id;

        var authResult = await service.AuthorizeSettlementAsync(
            settlementId,
            new AuthorizeSettlementDto(true, "Gerente_Operaciones", null),
            2,
            "Gerente_Operaciones",
            CancellationToken.None);
        authResult.IsSuccess.Should().BeTrue();
        authResult.Value!.Status.Should().Be("AUTORIZADO");
        authResult.Value!.AuthorizedBy.Should().Be("Gerente_Operaciones");

        var stampResult = await service.StampSettlementFiscalCfdiAsync(
            settlementId,
            2,
            "Contador_Fiscal",
            CancellationToken.None);
        stampResult.IsSuccess.Should().BeTrue();
        stampResult.Value!.StampingStatus.Should().Be("TIMBRADO_VALIDO");
        stampResult.Value!.Uuid.Should().NotBeNullOrWhiteSpace();

        var stampedSettlementResult = await service.GetSettlementByIdAsync(settlementId, 2, CancellationToken.None);
        stampedSettlementResult.IsSuccess.Should().BeTrue();
        var stampedSettlement = stampedSettlementResult.Value!;
        stampedSettlement.Status.Should().Be("TIMBRADO");
        stampedSettlement.FiscalStamp.Should().NotBeNull();
        stampedSettlement.FiscalStamp!.Uuid.Should().Be(stampResult.Value!.Uuid);

        var payResult = await service.DisburseSettlementAsync(
            settlementId,
            "DISP-2026-901",
            2,
            "Tesoreria",
            CancellationToken.None);
        payResult.IsSuccess.Should().BeTrue();
        payResult.Value!.Status.Should().Be("PAGADO");
        payResult.Value!.BankReference.Should().Be("DISP-2026-901");
    }

    [Fact]
    public async Task MultiTenantQueryFilter_DriverSettlement_IsolatesDataBetweenCompanies()
    {
        var (context1, service1, _) = CreateTestEnvironment(1);
        var (_, service2, _) = CreateTestEnvironment(2);

        var liqCompany1 = new DriverTripSettlement
        {
            CompanyId = 1,
            SettlementFolio = "LIQ-EMP1-ONLY",
            OperatorEmployeeId = 1,
            OperatorName = "Operador E1",
            OperatorRfc = "OPEE111111AA1",
            SettlementType = "KILOMETRAJE_DESTADO",
            FiscalPeriodYear = 2026,
            FiscalPeriodWeekOrMonth = 42,
            PeriodStartDateUtc = DateTime.UtcNow.AddDays(-7),
            PeriodEndDateUtc = DateTime.UtcNow,
            InitialOdometerKm = 1000m,
            FinalOdometerKm = 2000m,
            TotalDistanceKm = 1000m,
            BaseSalaryAmount = 3150m,
            TotalPerceptionsAmount = 3150m,
            TotalDeductionsAmount = 0m,
            NetPayableAmount = 3150m,
            Currency = "MXN",
            PaymentMethod = "SPEI",
            BankAccountOrClabe = "012345678901234567",
            BankReference = "REF-1",
            Notes = "",
            Status = "BORRADOR",
            CreatedBy = "admin"
        };
        context1.DriverTripSettlements.Add(liqCompany1);
        await context1.SaveChangesAsync();

        var list1 = await service1.GetSettlementsAsync(1, 1, 20, null, null, CancellationToken.None);
        list1.Items.Should().Contain(s => s.SettlementFolio == "LIQ-EMP1-ONLY");

        var list2 = await service2.GetSettlementsAsync(2, 1, 20, null, null, CancellationToken.None);
        list2.Items.Should().NotContain(s => s.SettlementFolio == "LIQ-EMP1-ONLY");
    }
}
