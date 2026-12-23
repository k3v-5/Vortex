using Vortex.Application.Features.SpecializedDispatch.Dtos;
using Vortex.Application.Features.SpecializedDispatch.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class SpecializedDispatchPhase192Tests
{
    private VortexDbContext CreateInMemoryDbContext(int companyId = 0)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"Vortex_TestDb_{Guid.NewGuid()}")
            .Options;

        var mockTenantContext = new Mock<ITenantContext>();
        mockTenantContext.Setup(m => m.CurrentCompanyId).Returns(companyId);

        return new VortexDbContext(options, mockTenantContext.Object);
    }

    [Fact]
    public void Policy_DefaultSpecializedDispatchPolicy_ReturnsStandardTolerances()
    {

        var policy = new DefaultSpecializedDispatchPolicy();

        policy.GetMaxAllowedFreeHoursAtClient(1).Should().Be(12.0m);
        policy.GetHourlyDemurrageCharge(1).Should().Be(350.0m);
        policy.RequiresSupervisorAuthForReverseLogistics(1).Should().BeFalse();
        policy.GetMaxFuelVariancePercentage(1).Should().Be(5.0m);
        policy.GetMinGpsSignalIntervalMinutes(1).Should().Be(30);
        policy.RequiresTollReceiptValidation(1).Should().BeFalse();
    }

    [Fact]
    public void Policy_StrictProfileDispatchPolicy_ReturnsStrictSpecializedRules()
    {

        var policy = new StrictProfileDispatchPolicy();

        policy.GetMaxAllowedFreeHoursAtClient(2).Should().Be(6.0m);
        policy.GetHourlyDemurrageCharge(2).Should().Be(750.0m);
        policy.RequiresSupervisorAuthForReverseLogistics(2).Should().BeTrue();
        policy.GetMaxFuelVariancePercentage(2).Should().Be(2.5m);
        policy.GetMinGpsSignalIntervalMinutes(2).Should().Be(10);
        policy.RequiresTollReceiptValidation(2).Should().BeTrue();
    }

    [Fact]
    public void Policy_CalculateExtraDieselLiters_ComputesExpectedMargin()
    {

        var policy = new DefaultSpecializedDispatchPolicy();
        decimal distanceKm = 500m;
        decimal benchmarkKmPerL = 2.5m; 
        decimal roadDifficulty = 1.15m; 

        var extraLiters = policy.CalculateExtraDieselLiters(distanceKm, benchmarkKmPerL, roadDifficulty);

        extraLiters.Should().Be(30.0m); 
    }

    [Fact]
    public void Validator_CreateSpecializedDispatchRequest_ValidatesMandatoryFields()
    {

        var validator = new CreateSpecializedDispatchRequestValidator();
        var invalidReq = new CreateSpecializedDispatchRequest(
            ServiceOrderId: 0,
            TripReference: "",
            CustomerId: 0,
            CustomerName: "",
            OriginLocation: "",
            DestinationLocation: "",
            DispatchType: "AGRUPACION",
            VehicleCount: 0,
            CotizacionId: null,
            UnitId: null,
            UnitEconomicNumber: "",
            OperatorId: null,
            OperatorName: "",
            DepartureDateUtc: DateTime.UtcNow,
            AgreementCode: "",
            Notes: ""
        );

        var result = validator.Validate(invalidReq);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "ServiceOrderId");
        result.Errors.Should().Contain(e => e.PropertyName == "TripReference");
        result.Errors.Should().Contain(e => e.PropertyName == "CustomerId");
        result.Errors.Should().Contain(e => e.PropertyName == "OriginLocation");
        result.Errors.Should().Contain(e => e.PropertyName == "DestinationLocation");
        result.Errors.Should().Contain(e => e.PropertyName == "VehicleCount");
    }

    [Fact]
    public void Validator_ReallocateUnitBaseRequest_PreventsSameSourceAndDestination()
    {

        var validator = new ReallocateUnitBaseRequestValidator();
        var invalidReq = new ReallocateUnitBaseRequest(
            UnitId: 10,
            UnitEconomicNumber: "ECO-101",
            PreviousBaseId: 5,
            PreviousBaseName: "Base Monterrey",
            TargetBaseId: 5, 
            TargetBaseName: "Base Monterrey",
            Reason: "Reubicación de flota"
        );

        var result = validator.Validate(invalidReq);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "TargetBaseId");
    }

    [Fact]
    public async Task Service_GetSummaryAsync_ComputesAccurateMetricsAndDemurrage()
    {

        using var dbContext = CreateInMemoryDbContext();
        var mockPolicyProvider = new Mock<ITenantPolicyProvider>();
        var defaultPolicy = new DefaultSpecializedDispatchPolicy();
        mockPolicyProvider.Setup(p => p.GetPolicy<ISpecializedDispatchPolicy>(1)).Returns(defaultPolicy);
        var mockLogger = new Mock<ILogger<SpecializedDispatchService>>();

        var service = new SpecializedDispatchService(dbContext, mockPolicyProvider.Object, mockLogger.Object);

        dbContext.SpecializedDispatchOrders.Add(new SpecializedDispatchOrder
        {
            Folio = "DISP-202610-0001",
            CompanyId = 1,
            Status = "EN_RUTA",
            TripReference = "VIAJE-9901",
            CustomerName = "Cliente Monterrey",
            OriginLocation = "MTY",
            DestinationLocation = "CDMX",
            DispatchType = "AGRUPACION"
        });

        dbContext.UnitClientRetentionHolds.Add(new UnitClientRetentionHold
        {
            UnitId = 1,
            UnitEconomicNumber = "TR-204",
            CustomerId = 1,
            CustomerName = "Cliente Industrial",
            DestinationFacility = "Patio Apodaca",
            HoursOnSite = 16.0m,
            MaxAllowedFreeHours = 12.0m,
            HasDemurrageCharge = true,
            DemurrageAmountEstimated = 1400.0m,
            ReleaseStatus = "RETENIDA",
            CompanyId = 1
        });

        dbContext.MyScaniaTelemetrySnapshots.Add(new MyScaniaTelemetrySnapshot
        {
            UnitEconomicNumber = "TR-204",
            Vin = "3V9TR204XMC991024",
            SyncStatus = "SINCRONIZADO",
            CompanyId = 1
        });

        await dbContext.SaveChangesAsync();

        var result = await service.GetSummaryAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.TotalActiveDispatches.Should().Be(1);
        result.Value.UnitsHeldAtClients.Should().Be(1);
        result.Value.MyScaniaSyncedUnits.Should().Be(1);
        result.Value.TotalDemurrageEstimated.Should().Be(1400.0m);
    }

    [Fact]
    public async Task Service_CreateReturnTripAsync_AppliesMultiTenantPolicy()
    {

        using var dbContext = CreateInMemoryDbContext(2);
        var mockPolicyProvider = new Mock<ITenantPolicyProvider>();
        var company2Policy = new StrictProfileDispatchPolicy();
        mockPolicyProvider.Setup(p => p.GetPolicy<ISpecializedDispatchPolicy>(2)).Returns(company2Policy);
        var mockLogger = new Mock<ILogger<SpecializedDispatchService>>();

        var service = new SpecializedDispatchService(dbContext, mockPolicyProvider.Object, mockLogger.Object);

        var req = new CreateReturnTripRequest(
            OriginalServiceOrderId: 501,
            OriginalTripReference: "VIAJE-ORIG-501",
            CustomerId: 80,
            CustomerName: "Aceros del Norte",
            ReturnType: "RECHAZO_PARCIAL",
            OriginLocation: "Saltillo",
            DestinationLocation: "Monterrey",
            InvertedSegmentsCount: 2,
            TotalDistanceKm: 85.0m,
            AgreementId: 10,
            AgreementNumber: "CONV-RET-88",
            Notes: "Devolución de 4 rollos laminados"
        );

        var result = await service.CreateReturnTripAsync(2, "OPERADOR_TEST", req);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.ReturnStatus.Should().Be("BORRADOR"); 
        result.Value.AuthorizationCode.Should().BeEmpty();

        var authResult = await service.AuthorizeReturnTripAsync(result.Value.Id, 2, "SUPERVISOR_TEST", new AuthorizeReturnTripRequest("SUP-PASS-772", "Aprobado por jefe de patio"));
        authResult.IsSuccess.Should().BeTrue();
        authResult.Value!.ReturnStatus.Should().Be("AUTORIZADO");
        authResult.Value.AuthorizedBy.Should().Be("SUPERVISOR_TEST");
        authResult.Value.AuthorizationCode.Should().Be("SUP-PASS-772");
    }

    [Fact]
    public async Task Service_RegisterAndReleaseRetentionHold_OperatesCorrectly()
    {

        using var dbContext = CreateInMemoryDbContext();
        var mockPolicyProvider = new Mock<ITenantPolicyProvider>();
        var defaultPolicy = new DefaultSpecializedDispatchPolicy();
        mockPolicyProvider.Setup(p => p.GetPolicy<ISpecializedDispatchPolicy>(1)).Returns(defaultPolicy);
        var mockLogger = new Mock<ILogger<SpecializedDispatchService>>();

        var service = new SpecializedDispatchService(dbContext, mockPolicyProvider.Object, mockLogger.Object);

        var req = new RegisterUnitRetentionHoldRequest(
            UnitId: 55,
            UnitEconomicNumber: "TR-550",
            CustomerId: 12,
            CustomerName: "Cervecería Modelo",
            DestinationFacility: "Patio Central Ramos Arizpe",
            ArrivalAtFacilityUtc: DateTime.UtcNow.AddHours(-15),
            HoursOnSite: 15.0m 
        );

        var registerResult = await service.CreateRetentionHoldAsync(1, "TRAFICO_USER", req);

        registerResult.IsSuccess.Should().BeTrue();
        registerResult.Value!.HasDemurrageCharge.Should().BeTrue();
        registerResult.Value.DemurrageAmountEstimated.Should().Be(1050.0m);
        registerResult.Value.ReleaseStatus.Should().Be("RETENIDA");

        var releaseResult = await service.ReleaseRetentionHoldAsync(registerResult.Value.Id, 1, "TRAFICO_USER", new ReleaseUnitHoldRequest("Descarga completada y sellos firmados"));
        releaseResult.IsSuccess.Should().BeTrue();
        releaseResult.Value!.ReleaseStatus.Should().Be("LIBERADA");
        releaseResult.Value.ReleasedAtUtc.Should().NotBeNull();
        releaseResult.Value.ReleaseNotes.Should().Be("Descarga completada y sellos firmados");
    }
}
