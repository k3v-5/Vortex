using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Vortex.Tests.Features;

public partial class WorkshopTests
{
    internal readonly DefaultWorkshopManagementPolicy _defaultPolicy = new();
    internal readonly StrictProfileWorkshopManagementPolicy _specializedPolicy = new();

    internal static (VortexDbContext Context, IWorkshopService Service, ITenantPolicyProvider PolicyProvider) CreateTestEnvironment(int companyId = 1)
    {
        var services = new ServiceCollection();
        var dbName = Guid.NewGuid().ToString();
        services.AddDbContext<VortexDbContext>(options =>
            options.UseInMemoryDatabase(dbName));

        services.AddScoped<ITenantContext>(_ =>
        {
            var tc = new TenantContext();
            tc.SetTenant(companyId);
            return tc;
        });

        services.AddTransient<DefaultWorkshopManagementPolicy>();
        services.AddTransient<StrictProfileWorkshopManagementPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

        services.AddScoped<IValidator<CreateMaintenanceRoutinePlanRequest>, CreateMaintenanceRoutinePlanRequestValidator>();
        services.AddScoped<IValidator<CreateWorkshopStandardTaskRequest>, CreateWorkshopStandardTaskRequestValidator>();
        services.AddScoped<IValidator<CreateWorkshopAppointmentRequest>, CreateWorkshopAppointmentRequestValidator>();
        services.AddScoped<IValidator<CreateExternalWorkshopOrderRequest>, CreateExternalWorkshopOrderRequestValidator>();
        services.AddScoped<IValidator<AuthorizeExternalWorkshopOrderRequest>, AuthorizeExternalWorkshopOrderRequestValidator>();
        services.AddScoped<IValidator<StartWorkshopTaskTimeLogRequest>, StartWorkshopTaskTimeLogRequestValidator>();

        services.AddScoped<IWorkshopService, WorkshopService>();

        var provider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<IWorkshopService>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        return (context, service, policyProvider);
    }

    [Fact]
    public void Policy_DefaultCompany1_HasExpectedTolerancesAndLimits()
    {
        _defaultPolicy.CompanyId.Should().Be(1);
        _defaultPolicy.PreventiveKmOverdueTolerance.Should().Be(2000);
        _defaultPolicy.ExternalOrderAutoAuthorizationLimit.Should().Be(15000m);
        _defaultPolicy.StandardLaborHourRate.Should().Be(350m);
        _defaultPolicy.RequiresDualAuthorizationForExternalOrders.Should().BeFalse();
        _defaultPolicy.PostServiceChecklistItemsCount.Should().Be(10);
    }

    [Fact]
    public void Policy_SpecializedCompany2_HasStrictToleranceAndDualAuthorizationRule()
    {
        _specializedPolicy.CompanyId.Should().Be(2);
        _specializedPolicy.PreventiveKmOverdueTolerance.Should().Be(500);
        _specializedPolicy.ExternalOrderAutoAuthorizationLimit.Should().Be(5000m);
        _specializedPolicy.StandardLaborHourRate.Should().Be(500m);
        _specializedPolicy.RequiresDualAuthorizationForExternalOrders.Should().BeTrue();
        _specializedPolicy.PostServiceChecklistItemsCount.Should().Be(25);
    }

    [Fact]
    public void Policy_VehicleBlocked_WhenKilometersExceedTolerance()
    {

        _defaultPolicy.IsVehicleBlockedForTrip(101500, 100000).Should().BeFalse();

        _defaultPolicy.IsVehicleBlockedForTrip(102500, 100000).Should().BeTrue();

        _specializedPolicy.IsVehicleBlockedForTrip(100600, 100000).Should().BeTrue();
    }

    [Fact]
    public void Policy_ExternalOrderAuthorization_ValidatesDualSignaturesInCompany2()
    {

        _specializedPolicy.ValidateExternalOrderAuthorization(8000m, null).Should().BeFalse();
        _specializedPolicy.ValidateExternalOrderAuthorization(8000m, "").Should().BeFalse();

        _specializedPolicy.ValidateExternalOrderAuthorization(8000m, "GERENTE_FINANZAS").Should().BeTrue();

        _specializedPolicy.ValidateExternalOrderAuthorization(4000m, null).Should().BeTrue();
    }

    [Fact]
    public void Validator_CreateRoutinePlan_DetectsEmptyFields()
    {
        var validator = new CreateMaintenanceRoutinePlanRequestValidator();
        var invalid = new CreateMaintenanceRoutinePlanRequest(
            RoutineCode: "",
            RoutineName: "",
            VehicleTargetType: "",
            EveryKilometers: -10,
            EveryEngineHours: 0,
            EveryDays: 0,
            WarningNoticeKm1: 0,
            WarningNoticeKm2: 0,
            EstimatedStandardCost: -50,
            EstimatedDurationMinutes: 0,
            BlocksVehicleOnOverdue: true,
            Notes: ""
        );

        var result = validator.Validate(invalid);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "RoutineCode");
        result.Errors.Should().Contain(e => e.PropertyName == "RoutineName");
        result.Errors.Should().Contain(e => e.PropertyName == "VehicleTargetType");
        result.Errors.Should().Contain(e => e.PropertyName == "EveryKilometers");
        result.Errors.Should().Contain(e => e.PropertyName == "EstimatedDurationMinutes");
    }

    [Fact]
    public void Validator_CreateStandardTask_ValidatesMinutesAndCode()
    {
        var validator = new CreateWorkshopStandardTaskRequestValidator();
        var invalid = new CreateWorkshopStandardTaskRequest(
            MaintenanceRoutinePlanId: null,
            TaskCode: "",
            TaskName: "",
            SpecialtyCategory: "",
            Description: "",
            StandardMinutes: 0,
            StandardLaborRatePerHour: -10,
            RequiresSpareParts: false,
            IsMandatorySecurityPoint: false,
            RequiredParts: null
        );

        var result = validator.Validate(invalid);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "TaskCode");
        result.Errors.Should().Contain(e => e.PropertyName == "TaskName");
        result.Errors.Should().Contain(e => e.PropertyName == "StandardMinutes");
    }

    [Fact]
    public void Validator_CreateAppointment_ValidatesUnitAndBay()
    {
        var validator = new CreateWorkshopAppointmentRequestValidator();
        var invalid = new CreateWorkshopAppointmentRequest(
            UnitId: 0,
            EconomicNumber: "",
            VehicleType: "Tracto",
            WorkshopFacilityId: 0,
            WorkshopName: "",
            ScheduledDateTimeUtc: default,
            ServiceType: MaintenanceType.Preventivo,
            RoutinePlanId: null,
            BayAssigned: "",
            OperatorName: "Juan",
            ReasonForVisit: "Servicio A",
            Notes: ""
        );

        var result = validator.Validate(invalid);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "UnitId");
        result.Errors.Should().Contain(e => e.PropertyName == "EconomicNumber");
        result.Errors.Should().Contain(e => e.PropertyName == "BayAssigned");
    }

    [Fact]
    public void Validator_CreateExternalOrder_ValidatesRfcAndQuotedAmount()
    {
        var validator = new CreateExternalWorkshopOrderRequestValidator();
        var invalid = new CreateExternalWorkshopOrderRequest(
            UnitId: 10,
            EconomicNumber: "ECO-101",
            CurrentOdometerKm: 250000,
            VendorSupplierId: 5,
            VendorSupplierName: "Kenworth del Centro",
            VendorRfc: "INVALID_RFC", 
            VendorContactPhone: "555-1234",
            BreakdownLocation: "Carretera 57 km 180",
            FailureDescription: "",
            QuotedAmount: -100m,
            ServiceDateUtc: DateTime.UtcNow,
            PromisedDeliveryDateUtc: null,
            Notes: ""
        );

        var result = validator.Validate(invalid);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "VendorRfc");
        result.Errors.Should().Contain(e => e.PropertyName == "FailureDescription");
        result.Errors.Should().Contain(e => e.PropertyName == "QuotedAmount");
    }

}
