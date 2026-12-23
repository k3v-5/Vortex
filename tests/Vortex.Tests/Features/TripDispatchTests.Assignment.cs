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
    [Fact]
    public async Task ReleaseDispatchAtGate_Company2_ShouldSucceedWithIso17712Seals_AndRecordActualDeparture()
    {
        var (context, service) = CreateContextAndService(nameof(ReleaseDispatchAtGate_Company2_ShouldSucceedWithIso17712Seals_AndRecordActualDeparture));

        var createDto = new CreateTripDispatchAuthorizationDto(
            CompanyId: 2,
            FreightOrderId: 15,
            FreightOrderFolio: "PED-2026-0015",
            AssignmentOrderId: 25,
            AssignmentOrderFolio: "ASG-2026-0025",
            DriverEmployeeId: 2,
            DriverFullName: "Carlos Mendoza Ramos",
            TractorUnitCode: "TR-202",
            Trailer1Code: "REM-502",
            Trailer2Code: null,
            RouteOrigin: "Nuevo Laredo, TAM",
            RouteDestination: "San Antonio, TX",
            ScheduledDepartureTimeUtc: DateTime.UtcNow.AddHours(1),
            CartaPorteInvoiced: true,
            CartaPorteFiscalUuid: "CCCC3333-4444-5555-6666-777788889999",
            SecuritySealNumber1: "ISO-17712-A100",
            SecuritySealNumber2: "ISO-17712-A101",
            Notes: "Salida internacional"
        );

        var created = await service.CreateDispatchAsync(createDto);
        var authorized = await service.AuthorizeDispatchAsync(new AuthorizeTripDispatchDto(created.Value.Id, "SUPERVISOR_E2", true, "ISO-17712-A100", "ISO-17712-A101"));
        authorized.IsSuccess.Should().BeTrue();

        await service.CreateRouteStretchAsync(new AddTripRouteStretchDto(
            DispatchAuthorizationId: created.Value.Id,
            DispatchFolio: created.Value.DispatchFolio,
            StretchOrder: 1,
            OriginLocationName: "Nuevo Laredo, TAM",
            DestinationLocationName: "Laredo, TX",
            DistanceKm: 25.5m,
            EstimatedHours: 1.5m,
            IsTollHighway: true,
            IsCriticalRiskRoute: false
        ));

        var releaseDto = new ReleaseTripDispatchDto(
            DispatchId: created.Value.Id,
            GateOfficerUser: "OFICIAL_CASETA",
            DepartureOdometerKm: 125000m,
            SecuritySealVerified: "ISO-17712-A100",
            Notes: "Sellos verificados físicamente"
        );

        var releaseResult = await service.ReleaseDispatchAtGateAsync(releaseDto);

        releaseResult.IsSuccess.Should().BeTrue();
        releaseResult.Value.Status.Should().Be(TripDispatchStatus.DespachadoEnRuta);
        releaseResult.Value.ActualDepartureTimeUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task CancelDispatch_ShouldSetStatusToCancelled()
    {
        var (context, service) = CreateContextAndService(nameof(CancelDispatch_ShouldSetStatusToCancelled));

        var createDto = new CreateTripDispatchAuthorizationDto(
            CompanyId: 1,
            FreightOrderId: 16,
            FreightOrderFolio: "PED-2026-0016",
            AssignmentOrderId: 26,
            AssignmentOrderFolio: "ASG-2026-0026",
            DriverEmployeeId: 1,
            DriverFullName: "Juan Pérez",
            TractorUnitCode: "TR-101",
            Trailer1Code: "REM-501",
            Trailer2Code: null,
            RouteOrigin: "Monterrey, NL",
            RouteDestination: "Saltillo, COAH",
            ScheduledDepartureTimeUtc: DateTime.UtcNow.AddHours(2),
            CartaPorteInvoiced: false,
            CartaPorteFiscalUuid: null,
            SecuritySealNumber1: null,
            SecuritySealNumber2: null,
            Notes: "Viaje para cancelar"
        );

        var created = await service.CreateDispatchAsync(createDto);
        created.IsSuccess.Should().BeTrue();

        var cancelResult = await service.CancelDispatchAsync(created.Value.Id, "Cancelación por avería de unidad", "JEFE_MANTTO");

        cancelResult.IsSuccess.Should().BeTrue();

        var fetched = await service.GetDispatchByIdAsync(created.Value.Id);
        fetched.IsSuccess.Should().BeTrue();
        fetched.Value.Status.Should().Be(TripDispatchStatus.Cancelado);
    }

    [Fact]
    public async Task SaveDocumentRequirement_And_GetDocumentRequirements_ShouldPersistAndFilter()
    {
        var (context, service) = CreateContextAndService(nameof(SaveDocumentRequirement_And_GetDocumentRequirements_ShouldPersistAndFilter));

        var saveDto = new SaveDispatchDocumentRequirementDto(
            CompanyId: 1,
            DocumentType: DispatchDocumentType.LicenciaFederalOperador,
            DocumentName: "Licencia Federal SICT Tipo B",
            Description: "Acreditación vigente de conductor de carga general",
            IsMandatory: true,
            AppliesToHazmatOnly: false,
            AppliesToCrossBorderOnly: false,
            FileExtensionAllowed: "PDF,JPG",
            IsActive: true
        );

        var saveResult = await service.UpdateDocumentRequirementAsync(saveDto);

        saveResult.IsSuccess.Should().BeTrue();
        saveResult.Value.DocumentName.Should().Be("Licencia Federal SICT Tipo B");

        var listResult = await service.GetDocumentRequirementsAsync(1);
        listResult.IsSuccess.Should().BeTrue();
        listResult.Value.Should().ContainSingle(x => x.DocumentName == "Licencia Federal SICT Tipo B");
    }

    [Fact]
    public async Task AddRouteStretch_And_RecordCheckpointArrival_ShouldUpdateCheckpoint()
    {
        var (context, service) = CreateContextAndService(nameof(AddRouteStretch_And_RecordCheckpointArrival_ShouldUpdateCheckpoint));

        var createDto = new CreateTripDispatchAuthorizationDto(
            CompanyId: 1,
            FreightOrderId: 17,
            FreightOrderFolio: "PED-2026-0017",
            AssignmentOrderId: 27,
            AssignmentOrderFolio: "ASG-2026-0027",
            DriverEmployeeId: 1,
            DriverFullName: "Juan Pérez",
            TractorUnitCode: "TR-101",
            Trailer1Code: "REM-501",
            Trailer2Code: null,
            RouteOrigin: "Monterrey, NL",
            RouteDestination: "Matehuala, SLP",
            ScheduledDepartureTimeUtc: DateTime.UtcNow.AddHours(2),
            CartaPorteInvoiced: true,
            CartaPorteFiscalUuid: "UUID-ROUTE-01",
            SecuritySealNumber1: "SEAL-01",
            SecuritySealNumber2: null,
            Notes: "Ruta con tramos"
        );

        var created = await service.CreateDispatchAsync(createDto);

        var stretchDto = new AddTripRouteStretchDto(
            DispatchAuthorizationId: created.Value.Id,
            DispatchFolio: created.Value.DispatchFolio,
            StretchOrder: 1,
            OriginLocationName: "Monterrey, NL",
            DestinationLocationName: "Saltillo, COAH",
            DistanceKm: 85m,
            EstimatedHours: 1.2m,
            IsTollHighway: true,
            IsCriticalRiskRoute: false
        );

        var stretchResult = await service.CreateRouteStretchAsync(stretchDto);
        stretchResult.IsSuccess.Should().BeTrue();
        stretchResult.Value.DistanceKm.Should().Be(85m);

        var checkpointDto = new RecordCheckpointArrivalDto(
            StretchLogId: stretchResult.Value.Id,
            ArrivalTimeUtc: DateTime.UtcNow,
            CheckpointComments: "Paso de caseta Los Chorros sin contratiempos",
            ReportedByUser: "OPERADOR_1"
        );

        var checkResult = await service.CreateCheckpointArrivalAsync(checkpointDto);
        checkResult.IsSuccess.Should().BeTrue();
        checkResult.Value.CheckpointArrivalUtc.Should().NotBeNull();
        checkResult.Value.CheckpointComments.Should().Be("Paso de caseta Los Chorros sin contratiempos");
    }

    [Fact]
    public async Task ReportException_And_ResolveException_And_RegisterYardExpressDeparture_ShouldSucceed()
    {
        var (context, service) = CreateContextAndService(nameof(ReportException_And_ResolveException_And_RegisterYardExpressDeparture_ShouldSucceed));

        var createDto = new CreateTripDispatchAuthorizationDto(
            CompanyId: 1,
            FreightOrderId: 18,
            FreightOrderFolio: "PED-2026-0018",
            AssignmentOrderId: 28,
            AssignmentOrderFolio: "ASG-2026-0028",
            DriverEmployeeId: 1,
            DriverFullName: "Juan Pérez",
            TractorUnitCode: "TR-101",
            Trailer1Code: "REM-501",
            Trailer2Code: null,
            RouteOrigin: "Monterrey, NL",
            RouteDestination: "Reynosa, TAM",
            ScheduledDepartureTimeUtc: DateTime.UtcNow.AddHours(2),
            CartaPorteInvoiced: true,
            CartaPorteFiscalUuid: "UUID-EXP-01",
            SecuritySealNumber1: "SEAL-EXP-1",
            SecuritySealNumber2: null,
            Notes: "Viaje con excepción"
        );

        var created = await service.CreateDispatchAsync(createDto);

        var excDto = new ReportDispatchExceptionDto(
            CompanyId: 1,
            DispatchAuthorizationId: created.Value.Id,
            DispatchFolio: created.Value.DispatchFolio,
            ExceptionReasonCode: "LLANTA_BAJA",
            Description: "Llanta con baja presión en remolque antes de salida",
            DelayMinutes: 30m,
            ReportedByUser: "OPERADOR_1"
        );

        var reportResult = await service.ReportExceptionAsync(excDto);
        reportResult.IsSuccess.Should().BeTrue();
        reportResult.Value.IsResolved.Should().BeFalse();

        var resolveDto = new ResolveDispatchExceptionDto(
            ExceptionId: reportResult.Value.Id,
            ResolutionNotes: "Calibrada presión en taller de patio",
            ResolvedByUser: "JEFE_PATIO"
        );

        var resolveResult = await service.ResolveExceptionAsync(resolveDto);
        resolveResult.IsSuccess.Should().BeTrue();
        resolveResult.Value.IsResolved.Should().BeTrue();

        var expressDto = new RegisterYardExpressDepartureDto(
            CompanyId: 1,
            DispatchAuthorizationId: created.Value.Id,
            DispatchFolio: created.Value.DispatchFolio,
            DepartureType: YardDepartureType.SalidaExpressPatio,
            TractorUnitCode: "TR-101",
            TrailerCode: "REM-501",
            DriverEmployeeId: 1,
            DriverFullName: "Juan Pérez",
            DepartureOdometerKm: 98500m,
            SecuritySealNumber: "SEAL-EXP-1",
            GateOfficerUser: "OFICIAL_02",
            YardGateLocationCode: "CASETA_PRINCIPAL"
        );

        var expressResult = await service.CreateYardExpressDepartureAsync(expressDto);
        expressResult.IsSuccess.Should().BeTrue();
        expressResult.Value.DepartureFolio.Should().StartWith("SAL-EXP-");
        expressResult.Value.DepartureHashSha256.Should().NotBeNullOrEmpty();
    }
}
