using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public partial class TripDispatchTests
{
    internal (VortexDbContext dbContext, TripDispatchService service) CreateContextAndService(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var dbContext = new VortexDbContext(options);

        var serviceProviderMock = new ServiceCollection()
            .AddTransient<DefaultTripDispatchPolicy>()
            .AddTransient<StrictProfileTripDispatchPolicy>()
            .BuildServiceProvider();

        var policyProvider = new TenantPolicyProvider(serviceProviderMock, Vortex.Tests.Helpers.TenantTestRuleHelper.CreateStrictProfileCache(2));
        var service = new TripDispatchService(dbContext, policyProvider, NullLogger<TripDispatchService>.Instance);

        return (dbContext, service);
    }

    [Fact]
    public async Task CreateDispatchAsync_ShouldCreatePendingDispatch_ForCompany2_WhenCartaPorteNotReady()
    {
        var (context, service) = CreateContextAndService(nameof(CreateDispatchAsync_ShouldCreatePendingDispatch_ForCompany2_WhenCartaPorteNotReady));

        var dto = new CreateTripDispatchAuthorizationDto(
            CompanyId: 2,
            FreightOrderId: 10,
            FreightOrderFolio: "PED-2026-0010",
            AssignmentOrderId: 20,
            AssignmentOrderFolio: "ASG-2026-0020",
            DriverEmployeeId: 1,
            DriverFullName: "Carlos Delgado Mendoza",
            TractorUnitCode: "TR-202",
            Trailer1Code: "REM-601",
            Trailer2Code: null,
            RouteOrigin: "Nuevo Laredo, TAM",
            RouteDestination: "Laredo, TX",
            ScheduledDepartureTimeUtc: DateTime.UtcNow.AddHours(2),
            CartaPorteInvoiced: false,
            CartaPorteFiscalUuid: null,
            SecuritySealNumber1: "SEAL-01",
            SecuritySealNumber2: null,
            Notes: "Despacho esperando timbrado CFDI"
        );

        var result = await service.CreateDispatchAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.DispatchFolio.Should().StartWith("DSP-");
        result.Value.Status.Should().Be(TripDispatchStatus.PendienteDocumentacion);
        result.Value.DigitalSignatureSha256.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task AuthorizeDispatch_Company1_ShouldAllowEvenWithoutCartaPorte_WhenPolicyPermits()
    {
        var (context, service) = CreateContextAndService(nameof(AuthorizeDispatch_Company1_ShouldAllowEvenWithoutCartaPorte_WhenPolicyPermits));

        var createDto = new CreateTripDispatchAuthorizationDto(
            CompanyId: 1,
            FreightOrderId: 11,
            FreightOrderFolio: "PED-2026-0011",
            AssignmentOrderId: 21,
            AssignmentOrderFolio: "ASG-2026-0021",
            DriverEmployeeId: 1,
            DriverFullName: "Juan Manuel Pérez Delgado",
            TractorUnitCode: "TR-101",
            Trailer1Code: "REM-501",
            Trailer2Code: null,
            RouteOrigin: "Monterrey, NL",
            RouteDestination: "Querétaro, QRO",
            ScheduledDepartureTimeUtc: DateTime.UtcNow.AddHours(3),
            CartaPorteInvoiced: false,
            CartaPorteFiscalUuid: null,
            SecuritySealNumber1: "SEAL-11",
            SecuritySealNumber2: null,
            Notes: "Despacho con CFDI en proceso"
        );

        var created = await service.CreateDispatchAsync(createDto);
        created.IsSuccess.Should().BeTrue();

        var authDto = new AuthorizeTripDispatchDto(
            DispatchId: created.Value.Id,
            AuthorizerUser: "JEFE_TURNO",
            Approved: true,
            SecuritySealNumber1: "SEAL-11",
            SecuritySealNumber2: null,
            Notes: "Autorizado por política flexible Empresa 1"
        );

        var authResult = await service.AuthorizeDispatchAsync(authDto);

        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.Status.Should().Be(TripDispatchStatus.ListoParaDespacho);
        authResult.Value.AuthorizedBy.Should().Be("JEFE_TURNO");
    }

    [Fact]
    public async Task AuthorizeDispatch_Company2_ShouldFailWithoutCartaPorte_WhenPolicyEnforcesRule()
    {
        var (context, service) = CreateContextAndService(nameof(AuthorizeDispatch_Company2_ShouldFailWithoutCartaPorte_WhenPolicyEnforcesRule));

        var createDto = new CreateTripDispatchAuthorizationDto(
            CompanyId: 2,
            FreightOrderId: 12,
            FreightOrderFolio: "PED-2026-0012",
            AssignmentOrderId: 22,
            AssignmentOrderFolio: "ASG-2026-0022",
            DriverEmployeeId: 2,
            DriverFullName: "Carlos Mendoza Ramos",
            TractorUnitCode: "TR-202",
            Trailer1Code: "REM-502",
            Trailer2Code: null,
            RouteOrigin: "Nuevo Laredo, TAM",
            RouteDestination: "Laredo, TX",
            ScheduledDepartureTimeUtc: DateTime.UtcNow.AddHours(1),
            CartaPorteInvoiced: false,
            CartaPorteFiscalUuid: null,
            SecuritySealNumber1: "ISO-17712-01",
            SecuritySealNumber2: null,
            Notes: "Intento de salida sin timbrado"
        );

        var created = await service.CreateDispatchAsync(createDto);
        created.IsSuccess.Should().BeTrue();

        var authDto = new AuthorizeTripDispatchDto(
            DispatchId: created.Value.Id,
            AuthorizerUser: "SUPERVISOR_E2",
            Approved: true,
            SecuritySealNumber1: "ISO-17712-01",
            SecuritySealNumber2: null,
            Notes: "Intentando autorizar sin timbrar"
        );

        var authResult = await service.AuthorizeDispatchAsync(authDto);

        authResult.IsSuccess.Should().BeFalse();
        authResult.Error.Should().Contain("DESPACHARSINTIMBRARFACTURA");
    }

    [Fact]
    public async Task AuthorizeDispatch_Company2_ShouldSucceedWhenCartaPorteIsStamped()
    {
        var (context, service) = CreateContextAndService(nameof(AuthorizeDispatch_Company2_ShouldSucceedWhenCartaPorteIsStamped));

        var createDto = new CreateTripDispatchAuthorizationDto(
            CompanyId: 2,
            FreightOrderId: 13,
            FreightOrderFolio: "PED-2026-0013",
            AssignmentOrderId: 23,
            AssignmentOrderFolio: "ASG-2026-0023",
            DriverEmployeeId: 2,
            DriverFullName: "Carlos Mendoza Ramos",
            TractorUnitCode: "TR-202",
            Trailer1Code: "REM-502",
            Trailer2Code: null,
            RouteOrigin: "Nuevo Laredo, TAM",
            RouteDestination: "Laredo, TX",
            ScheduledDepartureTimeUtc: DateTime.UtcNow.AddHours(1),
            CartaPorteInvoiced: true,
            CartaPorteFiscalUuid: "AAAA1111-2222-3333-4444-555566667777",
            SecuritySealNumber1: "ISO-17712-A100",
            SecuritySealNumber2: null,
            Notes: "Viaje con timbrado SAT"
        );

        var created = await service.CreateDispatchAsync(createDto);
        created.IsSuccess.Should().BeTrue();

        var authDto = new AuthorizeTripDispatchDto(
            DispatchId: created.Value.Id,
            AuthorizerUser: "SUPERVISOR_E2",
            Approved: true,
            SecuritySealNumber1: "ISO-17712-A100",
            SecuritySealNumber2: null,
            Notes: "Autorizado con CFDI validado"
        );

        var authResult = await service.AuthorizeDispatchAsync(authDto);

        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.Status.Should().Be(TripDispatchStatus.ListoParaDespacho);
    }

    [Fact]
    public async Task ReleaseDispatchAtGate_Company2_ShouldFailWithoutVerifiedSeal()
    {
        var (context, service) = CreateContextAndService(nameof(ReleaseDispatchAtGate_Company2_ShouldFailWithoutVerifiedSeal));

        var createDto = new CreateTripDispatchAuthorizationDto(
            CompanyId: 2,
            FreightOrderId: 14,
            FreightOrderFolio: "PED-2026-0014",
            AssignmentOrderId: 24,
            AssignmentOrderFolio: "ASG-2026-0024",
            DriverEmployeeId: 2,
            DriverFullName: "Carlos Mendoza Ramos",
            TractorUnitCode: "TR-202",
            Trailer1Code: "REM-502",
            Trailer2Code: null,
            RouteOrigin: "Nuevo Laredo, TAM",
            RouteDestination: "San Antonio, TX",
            ScheduledDepartureTimeUtc: DateTime.UtcNow.AddHours(1),
            CartaPorteInvoiced: true,
            CartaPorteFiscalUuid: "BBBB2222-3333-4444-5555-666677778888",
            SecuritySealNumber1: "ISO-17712-A100",
            SecuritySealNumber2: null,
            Notes: "Salida para validar caseta"
        );

        var created = await service.CreateDispatchAsync(createDto);
        var authorized = await service.AuthorizeDispatchAsync(new AuthorizeTripDispatchDto(created.Value.Id, "SUPERVISOR_E2", true, "ISO-17712-A100"));
        authorized.IsSuccess.Should().BeTrue();

        var releaseDto = new ReleaseTripDispatchDto(
            DispatchId: created.Value.Id,
            GateOfficerUser: "OFICIAL_CASETA",
            DepartureOdometerKm: 125000m,
            SecuritySealVerified: "", 
            Notes: "Sin sello verificado"
        );

        var releaseResult = await service.ReleaseDispatchAtGateAsync(releaseDto);

        releaseResult.IsSuccess.Should().BeFalse();
        releaseResult.Error.Should().Contain("sello de seguridad");
    }

}
