using System;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Vortex.Tests.Features;

public class DriverSettlementTests
{
    private readonly DefaultDriverSettlementPolicy _defaultPolicy = new();
    private readonly StrictProfileDriverSettlementPolicy _specializedPolicy = new();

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
    public void DriverSettlementPolicy_DefaultVsSpecialized_EnforcesAppropriateRatesAndRules()
    {
        _defaultPolicy.CompanyId.Should().Be(1);
        _defaultPolicy.CompanyName.Should().Be("Vortex Transportes");
        _defaultPolicy.DefaultSettlementMode.Should().Be("COMISION_FLETE");
        _defaultPolicy.DefaultCommissionFreightPercent.Should().Be(15.0m);
        _defaultPolicy.DefaultRatePerKmLoaded.Should().Be(2.80m);
        _defaultPolicy.DefaultRatePerKmEmpty.Should().Be(1.80m);
        _defaultPolicy.GuaranteedBaseSalaryPerDay.Should().Be(450.0m);
        _defaultPolicy.TargetFuelEconomyKmPerLiter.Should().Be(2.45m);
        _defaultPolicy.RequiresMandatoryCfdiNominaStamping().Should().BeFalse();

        _specializedPolicy.CompanyId.Should().Be(2);
        _specializedPolicy.CompanyName.Should().Be("Vortex Logistics");
        _specializedPolicy.DefaultSettlementMode.Should().Be("KILOMETRAJE_DESTADO");
        _specializedPolicy.DefaultCommissionFreightPercent.Should().Be(16.5m);
        _specializedPolicy.DefaultRatePerKmLoaded.Should().Be(3.50m);
        _specializedPolicy.DefaultRatePerKmEmpty.Should().Be(2.50m);
        _specializedPolicy.GuaranteedBaseSalaryPerDay.Should().Be(600.0m);
        _specializedPolicy.TargetFuelEconomyKmPerLiter.Should().Be(2.70m);
        _specializedPolicy.RequiresMandatoryCfdiNominaStamping().Should().BeTrue();
    }

    [Fact]
    public void DriverSettlementValidators_EnforceRequiredFields()
    {
        var createValidator = new CreateDriverTripSettlementValidator();
        var invalidCreate = new CreateDriverTripSettlementDto(
            OperatorEmployeeId: 0,
            OperatorName: "",
            OperatorRfc: "INVALID_RFC",
            SettlementType: "",
            FiscalPeriodYear: 1990,
            FiscalPeriodWeekOrMonth: 0,
            PeriodStartDateUtc: DateTime.UtcNow,
            PeriodEndDateUtc: DateTime.UtcNow.AddDays(-1),
            InitialOdometerKm: 500m,
            FinalOdometerKm: 400m,
            Currency: "MXN",
            PaymentMethod: "",
            BankAccountOrClabe: "",
            Notes: ""
        );
        var createRes = createValidator.Validate(invalidCreate);
        createRes.IsValid.Should().BeFalse();
        createRes.Errors.Should().Contain(e => e.PropertyName == "OperatorEmployeeId");
        createRes.Errors.Should().Contain(e => e.PropertyName == "OperatorName");
        createRes.Errors.Should().Contain(e => e.PropertyName == "OperatorRfc");
        createRes.Errors.Should().Contain(e => e.PropertyName == "SettlementType");
        createRes.Errors.Should().Contain(e => e.PropertyName == "FinalOdometerKm");
        createRes.Errors.Should().Contain(e => e.PropertyName == "PaymentMethod");

        var legValidator = new AddRouteLegPaymentValidator();
        var invalidLeg = new AddRouteLegPaymentDto(
            DriverTripSettlementId: 0,
            AssignmentOrderId: 0,
            AssignmentOrderFolio: "",
            RouteOrigin: "MTY",
            RouteDestination: "NLD",
            DistanceKm: -10m,
            IsLoadedLeg: true,
            FreightBilledAmount: -500m
        );
        var legRes = legValidator.Validate(invalidLeg);
        legRes.IsValid.Should().BeFalse();
        legRes.Errors.Should().Contain(e => e.PropertyName == "DriverTripSettlementId");
        legRes.Errors.Should().Contain(e => e.PropertyName == "AssignmentOrderId");
        legRes.Errors.Should().Contain(e => e.PropertyName == "AssignmentOrderFolio");
        legRes.Errors.Should().Contain(e => e.PropertyName == "DistanceKm");
        legRes.Errors.Should().Contain(e => e.PropertyName == "FreightBilledAmount");

        var percValidator = new AddPerceptionValidator();
        var invalidPerc = new AddPerceptionDto(
            DriverTripSettlementId: 0,
            PerceptionType: "",
            Description: "Bono",
            Quantity: 0m,
            UnitRate: -1m,
            SatPerceptionCode: "",
            IsFiscalExempt: false
        );
        var percRes = percValidator.Validate(invalidPerc);
        percRes.IsValid.Should().BeFalse();
        percRes.Errors.Should().Contain(e => e.PropertyName == "DriverTripSettlementId");
        percRes.Errors.Should().Contain(e => e.PropertyName == "PerceptionType");
        percRes.Errors.Should().Contain(e => e.PropertyName == "Quantity");
        percRes.Errors.Should().Contain(e => e.PropertyName == "UnitRate");
        percRes.Errors.Should().Contain(e => e.PropertyName == "SatPerceptionCode");

        var dedValidator = new AddDeductionValidator();
        var invalidDed = new AddDeductionDto(
            DriverTripSettlementId: 0,
            DeductionType: "",
            Description: "Anticipo",
            Amount: -50m,
            SatDeductionCode: "",
            IsFiscalDeduction: false,
            SourceEntityId: null,
            SourceReferenceFolio: null
        );
        var dedRes = dedValidator.Validate(invalidDed);
        dedRes.IsValid.Should().BeFalse();
        dedRes.Errors.Should().Contain(e => e.PropertyName == "DriverTripSettlementId");
        dedRes.Errors.Should().Contain(e => e.PropertyName == "DeductionType");
        dedRes.Errors.Should().Contain(e => e.PropertyName == "Amount");
        dedRes.Errors.Should().Contain(e => e.PropertyName == "SatDeductionCode");
    }

    [Fact]
    public async Task DriverSettlementService_CreateSettlement_CalculatesGuaranteedBaseSalary()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var dto = new CreateDriverTripSettlementDto(
            OperatorEmployeeId: 10,
            OperatorName: "Carlos Almaguer",
            OperatorRfc: "ALMC800101XYZ",
            SettlementType: "KILOMETRAJE_DESTADO",
            FiscalPeriodYear: 2026,
            FiscalPeriodWeekOrMonth: 42,
            PeriodStartDateUtc: DateTime.UtcNow.AddDays(-7),
            PeriodEndDateUtc: DateTime.UtcNow,
            InitialOdometerKm: 100000m,
            FinalOdometerKm: 101200m,
            Currency: "MXN",
            PaymentMethod: "SPEI",
            BankAccountOrClabe: "012580012345678901",
            Notes: "Liquidación semanal con garantía de ley LFT Art. 257"
        );

        var result = await service.CreateSettlementAsync(dto, 1, "test_user", CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        var settlement = result.Value!;
        settlement.SettlementFolio.Should().StartWith("LIQ-");
        settlement.Status.Should().Be("BORRADOR");
        settlement.TotalDistanceKm.Should().Be(1200m);

        settlement.BaseSalaryAmount.Should().Be(3150m);
        settlement.TotalPerceptionsAmount.Should().Be(3150m);
        settlement.NetPayableAmount.Should().Be(3150m);
    }

    [Fact]
    public async Task DriverSettlementService_AddRouteLeg_CalculatesLoadedAndEmptyEarnings()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var settlementDto = new CreateDriverTripSettlementDto(
            OperatorEmployeeId: 11,
            OperatorName: "Gerardo Medina",
            OperatorRfc: "MEDG820515AB1",
            SettlementType: "KILOMETRAJE_DESTADO",
            FiscalPeriodYear: 2026,
            FiscalPeriodWeekOrMonth: 42,
            PeriodStartDateUtc: DateTime.UtcNow.AddDays(-5),
            PeriodEndDateUtc: DateTime.UtcNow,
            InitialOdometerKm: 50000m,
            FinalOdometerKm: 51000m,
            Currency: "MXN",
            PaymentMethod: "SPEI",
            BankAccountOrClabe: "012580012345678901",
            Notes: "Viaje redondo MTY - NLD"
        );
        var createResult = await service.CreateSettlementAsync(settlementDto, 1, "test_user", CancellationToken.None);
        createResult.IsSuccess.Should().BeTrue();
        var settlementId = createResult.Value!.Id;

        var loadedLeg = new AddRouteLegPaymentDto(
            DriverTripSettlementId: settlementId,
            AssignmentOrderId: 101,
            AssignmentOrderFolio: "OA-101",
            RouteOrigin: "Monterrey, NL",
            RouteDestination: "Nuevo Laredo, Tamps",
            DistanceKm: 500m,
            IsLoadedLeg: true,
            FreightBilledAmount: 30000m
        );
        var legRes1 = await service.CreateRouteLegAsync(loadedLeg, 1, "test_user", CancellationToken.None);
        legRes1.IsSuccess.Should().BeTrue();
        legRes1.Value!.SubtotalLegEarnings.Should().Be(500m * 2.80m);

        var emptyLeg = new AddRouteLegPaymentDto(
            DriverTripSettlementId: settlementId,
            AssignmentOrderId: 101,
            AssignmentOrderFolio: "OA-101",
            RouteOrigin: "Nuevo Laredo, Tamps",
            RouteDestination: "Monterrey, NL",
            DistanceKm: 500m,
            IsLoadedLeg: false,
            FreightBilledAmount: 0m
        );
        var legRes2 = await service.CreateRouteLegAsync(emptyLeg, 1, "test_user", CancellationToken.None);
        legRes2.IsSuccess.Should().BeTrue();
        legRes2.Value!.SubtotalLegEarnings.Should().Be(500m * 1.80m);

        var updatedResult = await service.GetSettlementByIdAsync(settlementId, 1, CancellationToken.None);
        updatedResult.IsSuccess.Should().BeTrue();
        var updatedSettlement = updatedResult.Value!;
        updatedSettlement.TotalLoadedDistanceKm.Should().Be(500m);
        updatedSettlement.TotalEmptyDistanceKm.Should().Be(500m);

        updatedSettlement.TotalPerceptionsAmount.Should().Be(2250m + 1400m + 900m);
    }
}
