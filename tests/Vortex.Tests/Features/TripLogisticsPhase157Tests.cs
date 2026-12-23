using System;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.TripLogistics.DTOs;
using Vortex.Application.Features.TripLogistics.Services;
using Vortex.Application.Features.TripLogistics.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Vortex.Common.Results;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Vortex.Tests.Features;

public partial class TripLogisticsPhase157Tests
{
    internal (TripLogisticsService Service, VortexDbContext DbContext, IServiceProvider Provider) CreateTestEnvironment(int companyId = 1)
    {
        var services = new ServiceCollection();

        services.AddDbContext<VortexDbContext>(options =>
            options.UseInMemoryDatabase(Guid.NewGuid().ToString()));

        var tenantContext = new TestTenantContext(companyId);
        services.AddSingleton<ITenantContext>(tenantContext);

        services.AddTransient<DefaultTripLogisticsPolicy>();
        services.AddTransient<StrictProfileTripLogisticsPolicy>();
        services.AddSingleton<ITenantPolicyProvider, TenantPolicyProvider>();

        services.AddSingleton<CreateTripMasterLogRequestValidator>();
        services.AddSingleton<CreateTripTrackingRecordRequestValidator>();
        services.AddSingleton<CreateCargoLashingAssignmentRequestValidator>();
        services.AddSingleton<CreateTripEmptyLegRequestValidator>();
        services.AddSingleton<CreateTripCancellationRequestValidator>();
        services.AddSingleton<CreateTripFuelConciliationRequestValidator>();

        var provider = services.BuildServiceProvider();
        var dbContext = provider.GetRequiredService<VortexDbContext>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        var service = new TripLogisticsService(
            dbContext,
            policyProvider,
            tenantContext,
            provider.GetRequiredService<CreateTripMasterLogRequestValidator>(),
            provider.GetRequiredService<CreateTripTrackingRecordRequestValidator>(),
            provider.GetRequiredService<CreateCargoLashingAssignmentRequestValidator>(),
            provider.GetRequiredService<CreateTripEmptyLegRequestValidator>(),
            provider.GetRequiredService<CreateTripCancellationRequestValidator>(),
            provider.GetRequiredService<CreateTripFuelConciliationRequestValidator>()
        );

        return (service, dbContext, provider);
    }

    [Fact]
    public void DefaultPolicy_EmptyLeg_AllowsUpTo150Km_WithoutPriorApproval()
    {
        var policy = new DefaultTripLogisticsPolicy();
        var legUnder = new TripEmptyLegRecord { AuthorizedKm = 120, IsAuthorized = false };
        var legOver = new TripEmptyLegRecord { AuthorizedKm = 180, IsAuthorized = false };

        var resultUnder = policy.ValidateEmptyLegAuthorization(legUnder, out var errorUnder);
        var resultOver = policy.ValidateEmptyLegAuthorization(legOver, out var errorOver);

        resultUnder.Should().BeTrue();
        errorUnder.Should().BeEmpty();
        resultOver.Should().BeFalse();
        errorOver.Should().Contain("150 km");
    }

    [Fact]
    public void SpecializedPolicy_EmptyLeg_EnforcesStrict50KmLimit_ForCtpat()
    {
        var policy = new StrictProfileTripLogisticsPolicy();
        var legUnder = new TripEmptyLegRecord { AuthorizedKm = 45, ReasonConcept = "RETORNO_CONTENEDOR", IsAuthorized = false };
        var legOver = new TripEmptyLegRecord { AuthorizedKm = 60, ReasonConcept = "RETORNO_CONTENEDOR", IsAuthorized = false };

        var resultUnder = policy.ValidateEmptyLegAuthorization(legUnder, out var errorUnder);
        var resultOver = policy.ValidateEmptyLegAuthorization(legOver, out var errorOver);

        resultUnder.Should().BeTrue();
        errorUnder.Should().BeEmpty();
        resultOver.Should().BeFalse();
        errorOver.Should().Contain("50 km");
    }

    [Fact]
    public void SpecializedPolicy_MasterLog_RequiresTeamCrew_ForCorridorsOver800Km()
    {
        var policy = new StrictProfileTripLogisticsPolicy();
        var soloLongTrip = new TripMasterLog
        {
            UnitId = 101,
            PrimaryOperatorId = 201,
            OriginTerminal = "Nuevo Laredo",
            DestinationTerminal = "Querétaro",
            EstimatedTotalKm = 950,
            Corridor = "NAFTA-85",
            IsTeamCrew = false
        };

        var teamLongTrip = new TripMasterLog
        {
            UnitId = 101,
            PrimaryOperatorId = 201,
            TeamOperatorId = 202,
            OriginTerminal = "Nuevo Laredo",
            DestinationTerminal = "Querétaro",
            EstimatedTotalKm = 950,
            Corridor = "NAFTA-85",
            IsTeamCrew = true
        };

        var soloResult = policy.ValidateMasterLogActivation(soloLongTrip, out var soloError);
        var teamResult = policy.ValidateMasterLogActivation(teamLongTrip, out var teamError);

        soloResult.Should().BeFalse();
        soloError.Should().Contain("Team Crew");
        teamResult.Should().BeTrue();
        teamError.Should().BeEmpty();
    }

    [Fact]
    public void FuelConciliation_DiscrepancyLimits_StandardVsSpecialized()
    {
        var defaultPolicy = new DefaultTripLogisticsPolicy();
        var specializedPolicy = new StrictProfileTripLogisticsPolicy();

        var defaultResult = defaultPolicy.ValidateFuelConciliationDiscrepancy(1000m, 1100m, out var defaultError);
        var specResult = specializedPolicy.ValidateFuelConciliationDiscrepancy(1000m, 1100m, out var specError);

        defaultResult.Should().BeTrue();
        defaultError.Should().BeEmpty();
        specResult.Should().BeFalse();
        specError.Should().Contain("5%");
    }

    [Fact]
    public async Task CreateMasterLog_ValidRequest_CreatesEntitySuccessfully()
    {
        var (service, dbContext, _) = CreateTestEnvironment(1);

        var request = new CreateTripMasterLogRequest(
            Folio: "BIT-2026-001",
            Series: "BIT",
            AssignmentOrderId: 501,
            UnitId: 10,
            UnitEconomicNumber: "TR-102",
            Trailer1Id: 20,
            Trailer1Number: "REM-88",
            DollyId: null,
            Trailer2Id: null,
            Trailer2Number: null,
            PrimaryOperatorId: 30,
            PrimaryOperatorName: "Juan Pérez",
            TeamOperatorId: null,
            TeamOperatorName: null,
            IsTeamCrew: false,
            TripType: "CARGADO",
            MovementType: "FORANEO",
            Corridor: "CORREDOR-CENTRO",
            OriginTerminal: "CDMX",
            DestinationTerminal: "Monterrey",
            ScheduledDepartureUtc: DateTime.UtcNow.AddHours(2),
            ScheduledArrivalUtc: DateTime.UtcNow.AddHours(24),
            EstimatedTotalKm: 920,
            EstimatedFuelLiters: 350,
            OperatorAdvanceAmount: 3500,
            Notes: "Carga consolidada industrial"
        );

        var result = await service.CreateMasterLogAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Folio.Should().Be("BIT-2026-001");
        result.Value.Status.Should().Be("PROGRAMADA");

        var inDb = await dbContext.TripMasterLogs.FirstOrDefaultAsync(x => x.Folio == "BIT-2026-001");
        inDb.Should().NotBeNull();
        inDb!.PrimaryOperatorName.Should().Be("Juan Pérez");
    }

    [Fact]
    public async Task CreateTrackingRecord_UpdatesMasterLogStatus_WhenFinRuta()
    {
        var (service, dbContext, _) = CreateTestEnvironment(1);

        var masterLog = new TripMasterLog
        {
            CompanyId = 1,
            Folio = "BIT-2026-002",
            Series = "BIT",
            AssignmentOrderId = 502,
            UnitId = 11,
            UnitEconomicNumber = "TR-103",
            PrimaryOperatorId = 31,
            PrimaryOperatorName = "Carlos Gómez",
            OriginTerminal = "Guadalajara",
            DestinationTerminal = "Manzanillo",
            Status = "EN_TRANSITO"
        };
        dbContext.TripMasterLogs.Add(masterLog);
        await dbContext.SaveChangesAsync();

        var trackingRequest = new CreateTripTrackingRecordRequest(
            TripMasterLogId: masterLog.Id,
            AssignmentOrderId: 502,
            FolioBitacora: "BIT-2026-002",
            UnitId: 11,
            CurrentLocation: "Patio Manzanillo Muelle 3",
            OdometerKm: 145200m,
            Status: "FIN_RUTA",
            SubStatus: "DESCARGA_COMPLETADA",
            EventTimestampUtc: DateTime.UtcNow,
            DelayMinutes: 15,
            DelayCauseId: null,
            DelayCauseDescription: "Demora menor en rampa fiscal",
            IsCriticalTracking: false,
            NextReviewUtc: null,
            HasRestPeriod: false,
            RestStartUtc: null,
            RestEndUtc: null,
            Observations: "Entrega completa sin novedades"
        );

        var result = await service.CreateTrackingRecordAsync(trackingRequest);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("FIN_RUTA");

        var updatedMaster = await dbContext.TripMasterLogs.FindAsync(masterLog.Id);
        updatedMaster!.Status.Should().Be("COMPLETADA");
    }

    internal class TestTenantContext : ITenantContext
    {
        public int CurrentCompanyId { get; set; } = 1;
        public string CurrentUser { get; set; } = "TEST_USER";
        public string CurrentCompanyRfc { get; set; } = "TEST800101AA1";
        public string CurrentCompanyName { get; set; } = "Vortex Logistics Test";
        public bool IsSuperAdmin { get; set; } = false;
        public bool IsMultiTenantOperation => true;
        public TestTenantContext(int companyId) => CurrentCompanyId = companyId;

        public void SetTenant(int companyId, string user = "SYSTEM")
        {
            CurrentCompanyId = companyId;
            CurrentUser = user;
        }
    }
}
