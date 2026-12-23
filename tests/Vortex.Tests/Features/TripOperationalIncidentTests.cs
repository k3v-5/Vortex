using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Microsoft.Extensions.DependencyInjection;

namespace Vortex.Tests.Features;

public partial class TripOperationalIncidentTests
{
    internal readonly VortexDbContext _dbContext;
    internal readonly ITenantPolicyProvider _tenantPolicyProvider;
    internal readonly ITenantContext _tenantContext;
    internal readonly TripOperationalIncidentService _service;

    public TripOperationalIncidentTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"TripOperationalIncidentTestDb_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultTripOperationalIncidentPolicy>();
        services.AddTransient<StrictProfileTripOperationalIncidentPolicy>();
        var serviceProvider = services.BuildServiceProvider();

        _tenantPolicyProvider = new TenantPolicyProvider(serviceProvider);
        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(1);

        _service = new TripOperationalIncidentService(
            _dbContext,
            _tenantContext,
            _tenantPolicyProvider,
            NullLogger<TripOperationalIncidentService>.Instance
        );
    }

    [Fact]
    public void DefaultPolicy_AssessIncidentSeverity_WhenLowDelayAndCost_ShouldBeMedia()
    {
        var policy = new DefaultTripOperationalIncidentPolicy();
        var (severity, requiresEscalation, requiresNotice) = policy.AssessIncidentSeverity("MEC_PONCHADURA", 45, 1500m);
        severity.Should().Be("MEDIA");
        requiresNotice.Should().BeTrue();
    }

    [Fact]
    public void SpecializedPolicy_AssessIncidentSeverity_WhenHighDelay_ShouldBeCritica()
    {
        var policy = new StrictProfileTripOperationalIncidentPolicy();
        var (severity, requiresEscalation, requiresNotice) = policy.AssessIncidentSeverity("VIAL_BLOQUEO", 120, 2000m);
        severity.Should().Be("CRITICA");
        requiresEscalation.Should().BeTrue();
    }

    [Fact]
    public void SpecializedPolicy_RequirePoliceReportOnRoadAccidents_ShouldBeTrue()
    {
        var policy = new StrictProfileTripOperationalIncidentPolicy();
        policy.RequirePoliceReportOnRoadAccidents.Should().BeTrue();
        policy.MaxNotificationGraceMinutes.Should().Be(15);
    }

    [Fact]
    public void DefaultPolicy_RequirePoliceReportOnRoadAccidents_ShouldBeFalse()
    {
        var policy = new DefaultTripOperationalIncidentPolicy();
        policy.RequirePoliceReportOnRoadAccidents.Should().BeFalse();
        policy.MaxNotificationGraceMinutes.Should().Be(30);
    }

    [Fact]
    public void CreateTripOperationalIncidentValidator_WhenValid_ShouldHaveNoErrors()
    {
        var validator = new CreateTripOperationalIncidentValidator();
        var dto = new CreateTripOperationalIncidentDto(
            AssignmentOrderId: 1,
            AssignmentOrderFolio: "OA-2026-0001",
            UnitId: 10,
            UnitEconomicNumber: "T-101",
            TrailerId: 20,
            TrailerEconomicNumber: "R-101",
            OperatorId: 5,
            OperatorFullName: "Juan Pérez",
            CustomerId: 101,
            CustomerName: "Walmart México",
            IncidentDateUtc: DateTime.UtcNow,
            IncidentLocation: "Fed 57 km 142",
            Latitude: 23.5m,
            Longitude: -100.5m,
            IncidentTypeId: 1,
            IncidentTypeCode: "MEC_PONCHADURA",
            EstimatedDelayMinutes: 60,
            EstimatedEconomicCost: 2000m,
            Description: "Neumático dañado en carretera",
            ImmediateActionTaken: "Abanderamiento de unidad"
        );

        var result = validator.Validate(dto);
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void CreateTripOperationalIncidentValidator_WhenMissingAssignmentOrder_ShouldFail()
    {
        var validator = new CreateTripOperationalIncidentValidator();
        var dto = new CreateTripOperationalIncidentDto(
            AssignmentOrderId: 0,
            AssignmentOrderFolio: "",
            UnitId: 10,
            UnitEconomicNumber: "T-101",
            TrailerId: null,
            TrailerEconomicNumber: null,
            OperatorId: 5,
            OperatorFullName: "Juan Pérez",
            CustomerId: 101,
            CustomerName: "Walmart México",
            IncidentDateUtc: DateTime.UtcNow,
            IncidentLocation: "Fed 57",
            Latitude: null,
            Longitude: null,
            IncidentTypeId: 1,
            IncidentTypeCode: "MEC_PONCHADURA",
            EstimatedDelayMinutes: 60,
            EstimatedEconomicCost: 2000m,
            Description: "Neumático dañado",
            ImmediateActionTaken: "Abanderamiento"
        );

        var result = validator.Validate(dto);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "AssignmentOrderId");
    }

    [Fact]
    public async Task CreateIncidentAsync_WhenValid_ShouldPersistIncidentAndGenerateFolio()
    {
        var dto = new CreateTripOperationalIncidentDto(
            AssignmentOrderId: 101,
            AssignmentOrderFolio: "OA-2026-0101",
            UnitId: 10,
            UnitEconomicNumber: "T-101",
            TrailerId: null,
            TrailerEconomicNumber: null,
            OperatorId: 12,
            OperatorFullName: "Pedro Juárez",
            CustomerId: 55,
            CustomerName: "Soriana CEDIS",
            IncidentDateUtc: DateTime.UtcNow,
            IncidentLocation: "Arco Norte km 45",
            Latitude: 19.8m,
            Longitude: -99.2m,
            IncidentTypeId: 1,
            IncidentTypeCode: "MEC_PONCHADURA",
            EstimatedDelayMinutes: 90,
            EstimatedEconomicCost: 1800m,
            Description: "Ponchadura en autopista",
            ImmediateActionTaken: "Llamada a auxilio vial"
        );

        var result = await _service.CreateIncidentAsync(dto, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.IncidentFolio.Should().StartWith("INC-");
        result.Value.Status.Should().Be("ABIERTA");

        var entity = await _dbContext.TripOperationalIncidents.FirstOrDefaultAsync(i => i.Id == result.Value.Id);
        entity.Should().NotBeNull();
        entity!.CompanyId.Should().Be(1);
    }

}
