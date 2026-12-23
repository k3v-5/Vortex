using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Xunit;

namespace Vortex.Tests.Features;

public partial class TripDispatchTests
{
    [Fact]
    public async Task CreateDispatchAsync_ShouldFail_WhenOperatorHasExpiredSctLicense()
    {
        var (context, service) = CreateContextAndService(nameof(CreateDispatchAsync_ShouldFail_WhenOperatorHasExpiredSctLicense));

        var expiredLicense = new EmployeeDriverLicense
        {
            CompanyId = 1,
            EmployeeId = 101,
            LicenseNumber = "LIC-EXP-001",
            LicenseType = "FEDERAL_B",
            IssueDate = DateTime.UtcNow.AddYears(-3),
            ExpirationDate = DateTime.UtcNow.AddDays(-10),
            IssuingAuthority = "SICT",
            IsDeleted = false
        };
        context.EmployeeDriverLicenses.Add(expiredLicense);
        await context.SaveChangesAsync();

        var dto = new CreateTripDispatchAuthorizationDto(
            CompanyId: 1,
            FreightOrderId: 201,
            FreightOrderFolio: "PED-2026-0201",
            AssignmentOrderId: 301,
            AssignmentOrderFolio: "ASG-2026-0301",
            DriverEmployeeId: 101,
            DriverFullName: "Roberto Garza Sánchez",
            TractorUnitCode: "TR-105",
            Trailer1Code: "REM-701",
            Trailer2Code: null,
            RouteOrigin: "Monterrey, NL",
            RouteDestination: "Nuevo Laredo, TAM",
            ScheduledDepartureTimeUtc: DateTime.UtcNow.AddHours(2),
            CartaPorteInvoiced: true,
            CartaPorteFiscalUuid: "11112222-3333-4444-5555-666677778888",
            SecuritySealNumber1: "SEAL-01",
            SecuritySealNumber2: null,
            Notes: "Prueba licencia vencida"
        );

        var result = await service.CreateDispatchAsync(dto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("stp_DesapachoViajes_ValidaOperadores");
        result.Error.Should().Contain("vencida");
    }

    [Fact]
    public async Task CreateDispatchAsync_ShouldFail_WhenOperatorHasExpiredMedicalCertificate()
    {
        var (context, service) = CreateContextAndService(nameof(CreateDispatchAsync_ShouldFail_WhenOperatorHasExpiredMedicalCertificate));

        var expiredMedical = new EmployeeDriverLicense
        {
            CompanyId = 1,
            EmployeeId = 102,
            LicenseNumber = "LIC-MED-002",
            LicenseType = "FEDERAL_E",
            IssueDate = DateTime.UtcNow.AddYears(-1),
            ExpirationDate = DateTime.UtcNow.AddYears(1),
            MedicalCertificateNumber = "MED-SCT-9999",
            MedicalCertificateExpirationDate = DateTime.UtcNow.AddDays(-2),
            IssuingAuthority = "SICT",
            IsDeleted = false
        };
        context.EmployeeDriverLicenses.Add(expiredMedical);
        await context.SaveChangesAsync();

        var dto = new CreateTripDispatchAuthorizationDto(
            CompanyId: 1,
            FreightOrderId: 202,
            FreightOrderFolio: "PED-2026-0202",
            AssignmentOrderId: 302,
            AssignmentOrderFolio: "ASG-2026-0302",
            DriverEmployeeId: 102,
            DriverFullName: "Esteban Quiroga",
            TractorUnitCode: "TR-106",
            Trailer1Code: "REM-702",
            Trailer2Code: null,
            RouteOrigin: "Guadalajara, JAL",
            RouteDestination: "Manzanillo, COL",
            ScheduledDepartureTimeUtc: DateTime.UtcNow.AddHours(4),
            CartaPorteInvoiced: true,
            CartaPorteFiscalUuid: "22223333-4444-5555-6666-777788889999",
            SecuritySealNumber1: "SEAL-02",
            SecuritySealNumber2: null,
            Notes: "Prueba examen psicofísico vencido"
        );

        var result = await service.CreateDispatchAsync(dto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("stp_DesapachoViajes_ValidaOperadores");
        result.Error.Should().Contain("examen médico");
    }

    [Fact]
    public async Task CreateDispatchAsync_ShouldFail_WhenOperatorHasActiveTripInRoute()
    {
        var (context, service) = CreateContextAndService(nameof(CreateDispatchAsync_ShouldFail_WhenOperatorHasActiveTripInRoute));

        var activeTrip = new TripDispatchAuthorization
        {
            CompanyId = 1,
            FreightOrderId = 100,
            FreightOrderFolio = "PED-2026-0100",
            AssignmentOrderId = 200,
            AssignmentOrderFolio = "ASG-2026-0200",
            DispatchFolio = "DSP-2026-00100",
            DriverEmployeeId = 103,
            DriverFullName = "Alejandro Morales",
            TractorUnitCode = "TR-107",
            Status = TripDispatchStatus.DespachadoEnRuta,
            ActualDepartureTimeUtc = DateTime.UtcNow.AddHours(-3),
            IsDeleted = false
        };
        context.TripDispatchAuthorizations.Add(activeTrip);
        await context.SaveChangesAsync();

        var dto = new CreateTripDispatchAuthorizationDto(
            CompanyId: 1,
            FreightOrderId: 203,
            FreightOrderFolio: "PED-2026-0203",
            AssignmentOrderId: 303,
            AssignmentOrderFolio: "ASG-2026-0303",
            DriverEmployeeId: 103,
            DriverFullName: "Alejandro Morales",
            TractorUnitCode: "TR-108",
            Trailer1Code: "REM-703",
            Trailer2Code: null,
            RouteOrigin: "San Luis Potosí, SLP",
            RouteDestination: "Querétaro, QRO",
            ScheduledDepartureTimeUtc: DateTime.UtcNow.AddHours(1),
            CartaPorteInvoiced: true,
            CartaPorteFiscalUuid: "33334444-5555-6666-7777-888899990000",
            SecuritySealNumber1: "SEAL-03",
            SecuritySealNumber2: null,
            Notes: "Prueba operador con viaje activo"
        );

        var result = await service.CreateDispatchAsync(dto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("stp_DesapachoViajes_ValidaOperadores");
        result.Error.Should().Contain("ya cuenta con un despacho activo");
    }

    [Fact]
    public async Task CreateDispatchAsync_ShouldFail_WhenTractorHasOpenCorrectiveWorkOrder()
    {
        var (context, service) = CreateContextAndService(nameof(CreateDispatchAsync_ShouldFail_WhenTractorHasOpenCorrectiveWorkOrder));

        var openCorrective = new WorkOrder(
            companyId: 1,
            folio: "OT-2026-0501",
            orderType: "CORRECTIVO",
            unitId: 50,
            unitEconomicNumber: "TR-IMMOBILIZED",
            workshopId: 1,
            workshopName: "Taller Central Monterrey",
            mileage: 350000,
            failureReported: "Falla de compresor y fuga de aire",
            comments: "Unidad inmovilizada",
            currentUser: "MECANICO_JEFE"
        );
        context.WorkOrders.Add(openCorrective);
        await context.SaveChangesAsync();

        var dto = new CreateTripDispatchAuthorizationDto(
            CompanyId: 1,
            FreightOrderId: 204,
            FreightOrderFolio: "PED-2026-0204",
            AssignmentOrderId: 304,
            AssignmentOrderFolio: "ASG-2026-0304",
            DriverEmployeeId: 104,
            DriverFullName: "Daniel Ortiz",
            TractorUnitCode: "TR-IMMOBILIZED",
            Trailer1Code: "REM-704",
            Trailer2Code: null,
            RouteOrigin: "Monterrey, NL",
            RouteDestination: "Reynosa, TAM",
            ScheduledDepartureTimeUtc: DateTime.UtcNow.AddHours(2),
            CartaPorteInvoiced: true,
            CartaPorteFiscalUuid: "44445555-6666-7777-8888-999900001111",
            SecuritySealNumber1: "SEAL-04",
            SecuritySealNumber2: null,
            Notes: "Prueba unidad en taller"
        );

        var result = await service.CreateDispatchAsync(dto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("udf_Workshop_GetUnidadesConPreventivosPasados_Calculate");
        result.Error.Should().Contain("correctiva en progreso");
    }

    [Fact]
    public async Task CancelDispatchAsync_ShouldFail_WhenTripHasGeneratedSettlement()
    {
        var (context, service) = CreateContextAndService(nameof(CancelDispatchAsync_ShouldFail_WhenTripHasGeneratedSettlement));

        var dispatch = new TripDispatchAuthorization
        {
            CompanyId = 1,
            FreightOrderId = 205,
            FreightOrderFolio = "PED-2026-0205",
            AssignmentOrderId = 777,
            AssignmentOrderFolio = "ASG-2026-0777",
            DispatchFolio = "DSP-2026-00777",
            DriverEmployeeId = 105,
            DriverFullName = "Héctor Valdés",
            TractorUnitCode = "TR-109",
            Status = TripDispatchStatus.ListoParaDespacho,
            IsDeleted = false
        };
        context.TripDispatchAuthorizations.Add(dispatch);

        var settlement = new TripSettlement
        {
            CompanyId = 1,
            Folio = "LIQ-2026-0050",
            AssignmentOrderId = 777,
            AssignmentOrderFolio = "ASG-2026-0777",
            OperatorId = 105,
            OperatorName = "Héctor Valdés",
            UnitEconomicNumber = "TR-109",
            Status = "GENERADA",
            IsDeleted = false
        };
        context.TripSettlements.Add(settlement);
        await context.SaveChangesAsync();

        var cancelResult = await service.CancelDispatchAsync(dispatch.Id, "Cancelación solicitada por cliente", "SUPERVISOR");

        cancelResult.IsSuccess.Should().BeFalse();
        cancelResult.Error.Should().Contain("trg_Treasury_TReOrdenAsignacionNoEliminarConLiquidacion_Delete");
        cancelResult.Error.Should().Contain("liquidaci");
    }

    [Fact]
    public async Task CreateDispatchAsync_ShouldFail_WhenTractorIsAlreadyInTransit_ParityTest()
    {
        var (context, service) = CreateContextAndService(nameof(CreateDispatchAsync_ShouldFail_WhenTractorIsAlreadyInTransit_ParityTest));

        var activeTripWithTractor = new TripDispatchAuthorization
        {
            CompanyId = 1,
            FreightOrderId = 110,
            FreightOrderFolio = "PED-2026-0110",
            AssignmentOrderId = 210,
            AssignmentOrderFolio = "ASG-2026-0210",
            DispatchFolio = "DSP-2026-00110",
            DriverEmployeeId = 108,
            DriverFullName = "Juan Pérez",
            TractorUnitCode = "TR-ACTIVE-99",
            Status = TripDispatchStatus.DespachadoEnRuta,
            ActualDepartureTimeUtc = DateTime.UtcNow.AddHours(-1),
            IsDeleted = false
        };
        context.TripDispatchAuthorizations.Add(activeTripWithTractor);
        await context.SaveChangesAsync();

        var dto = new CreateTripDispatchAuthorizationDto(
            CompanyId: 1,
            FreightOrderId: 211,
            FreightOrderFolio: "PED-2026-0211",
            AssignmentOrderId: 311,
            AssignmentOrderFolio: "ASG-2026-0311",
            DriverEmployeeId: 109,
            DriverFullName: "Carlos Delgado",
            TractorUnitCode: "TR-ACTIVE-99",
            Trailer1Code: "REM-888",
            Trailer2Code: null,
            RouteOrigin: "Monterrey, NL",
            RouteDestination: "Saltillo, COAH",
            ScheduledDepartureTimeUtc: DateTime.UtcNow.AddHours(2),
            CartaPorteInvoiced: true,
            CartaPorteFiscalUuid: "55556666-7777-8888-9999-000011112222",
            SecuritySealNumber1: "SEAL-99",
            SecuritySealNumber2: null,
            Notes: "Prueba unidad en transito"
        );

        var result = await service.CreateDispatchAsync(dto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("stp_PedidosPendientes_ValidaViajeEnTransito");
        result.Error.Should().Contain("ya se encuentra en un viaje activo en ruta");
    }

    [Fact]
    public async Task CreateDispatchAsync_ShouldFail_WhenTrailerIsAlreadyInTransit_ParityTest()
    {
        var (context, service) = CreateContextAndService(nameof(CreateDispatchAsync_ShouldFail_WhenTrailerIsAlreadyInTransit_ParityTest));

        var activeTripWithTrailer = new TripDispatchAuthorization
        {
            CompanyId = 1,
            FreightOrderId = 120,
            FreightOrderFolio = "PED-2026-0120",
            AssignmentOrderId = 220,
            AssignmentOrderFolio = "ASG-2026-0220",
            DispatchFolio = "DSP-2026-00120",
            DriverEmployeeId = 111,
            DriverFullName = "Mario Gómez",
            TractorUnitCode = "TR-201",
            Trailer1Code = "REM-BUSY-77",
            Status = TripDispatchStatus.DespachadoEnRuta,
            ActualDepartureTimeUtc = DateTime.UtcNow.AddHours(-2),
            IsDeleted = false
        };
        context.TripDispatchAuthorizations.Add(activeTripWithTrailer);
        await context.SaveChangesAsync();

        var dto = new CreateTripDispatchAuthorizationDto(
            CompanyId: 1,
            FreightOrderId: 221,
            FreightOrderFolio: "PED-2026-0221",
            AssignmentOrderId: 321,
            AssignmentOrderFolio: "ASG-2026-0321",
            DriverEmployeeId: 112,
            DriverFullName: "Fernando Ruiz",
            TractorUnitCode: "TR-202",
            Trailer1Code: "REM-BUSY-77",
            Trailer2Code: null,
            RouteOrigin: "México, CDMX",
            RouteDestination: "Toluca, MEX",
            ScheduledDepartureTimeUtc: DateTime.UtcNow.AddHours(3),
            CartaPorteInvoiced: true,
            CartaPorteFiscalUuid: "66667777-8888-9999-0000-111122223333",
            SecuritySealNumber1: "SEAL-77",
            SecuritySealNumber2: null,
            Notes: "Prueba remolque en transito"
        );

        var result = await service.CreateDispatchAsync(dto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("EsRemolqueEnTransito");
        result.Error.Should().Contain("ya se encuentra en un viaje activo en ruta");
    }
}
