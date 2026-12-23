using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0158ParityTests
{
    private static VortexDbContext CreateDb(string dbName)
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new VortexDbContext(opts);
    }

    private static ITenantPolicyProvider CreatePolicyProvider()
    {
        var mock = new Mock<ITenantPolicyProvider>();
        mock.Setup(p => p.GetPolicy<IOccupationalHealthPolicy>(It.IsAny<int>()))
            .Returns(new DefaultOccupationalHealthPolicy());
        mock.Setup(p => p.GetPolicy<IDriverShiftAndAvailabilityPolicy>(It.IsAny<int>()))
            .Returns(new DefaultDriverShiftAndAvailabilityPolicy());
        mock.Setup(p => p.GetPolicy<IFleetPreventiveMaintenancePolicy>(It.IsAny<int>()))
            .Returns(new DefaultFleetPreventiveMaintenancePolicy());
        mock.Setup(p => p.GetPolicy<ITreasuryReconciliationPolicy>(It.IsAny<int>()))
            .Returns(new DefaultTreasuryReconciliationPolicy());
        return mock.Object;
    }

    private static OccupationalHealthService CreateOccupationalService(VortexDbContext db) =>
        new(
            db,
            CreatePolicyProvider(),
            new CreateDriverMedicalExamDtoValidator(),
            new AddMedicalExamCriterionDtoValidator(),
            new CreateDrugAlcoholTestDtoValidator(),
            new CreateOccupationalDisabilityDtoValidator(),
            new AuthorizeDisabilityDtoValidator(),
            new CreateFatigueAssessmentDtoValidator(),
            new CreateConsultationPrescriptionDtoValidator());

    [Fact]
    public async Task Incapacidades_LegacyParity_EnforcesIncapacidadDatesComputesEndDateAndSoftDeletes()
    {
        using var db = CreateDb(nameof(Incapacidades_LegacyParity_EnforcesIncapacidadDatesComputesEndDateAndSoftDeletes));
        var svc = CreateOccupationalService(db);

        var missingDates = await svc.SaveDisabilityLegacyAsync(new SaveOccupationalDisabilityLegacyRequest(
            null, 1, 77, "OPERADOR UNO", "ENF", "Enfermedad", "INCAPACIDAD",
            new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc), null, 3, "Obs", "ACTIVO",
            "INICIAL", "FOL-01", null, null, false, 3, "EG", null, null, null, "USR1"));
        missingDates.IsSuccess.Should().BeFalse();

        var saved = await svc.SaveDisabilityLegacyAsync(new SaveOccupationalDisabilityLegacyRequest(
            null, 1, 77, "OPERADOR UNO", "RT", "Riesgo Trabajo", "INCAPACIDAD",
            new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc), null, 5, "Fractura brazo", "ACTIVO",
            "INICIAL", "ST7-900", new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 6, 5, 0, 0, 0, DateTimeKind.Utc), true, 5, "RT", "S52", "Dr. Diaz", "UMF-14", "USR1"));

        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("El registro se ha guardado correctamente.");
        saved.Value.EndDateUtc.Date.Should().Be(new DateTime(2026, 6, 5));
        saved.Value.AuthorizedDays.Should().Be(5);
        saved.Value.IsWorkRisk.Should().BeTrue();

        var list = await svc.GetDisabilitiesLegacyAsync(1, 77, "INCAPACIDAD", null);
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().ContainSingle(x => x.ImssFolio == "ST7-900");

        var del = await svc.DeleteDisabilityLegacyAsync(saved.Value.Id, 1, "USR1");
        del.IsSuccess.Should().BeTrue();
        del.Value.Should().Be("El registro <b></b> fue Eliminado!.");
    }

    [Fact]
    public async Task IncapacidadesTrabajador_LegacyParity_BlocksOverlapSupportsAuthorizeAndDeauthorize()
    {
        using var db = CreateDb(nameof(IncapacidadesTrabajador_LegacyParity_BlocksOverlapSupportsAuthorizeAndDeauthorize));
        var svc = new TreasuryReconciliationService(db, CreatePolicyProvider(), NullLogger<TreasuryReconciliationService>.Instance);

        var badCause = await svc.SaveWorkerDisabilityLegacyAsync(1, new SaveWorkerDisabilityLegacyRequest(
            null, 1, 101, "E101", "Juan Perez", "12345678901", "0", null,
            "ENFERMEDAD GENERAL", "Inicial", false, false, 0, null, null, null, null,
            new DateTime(2026, 7, 1, 0, 0, 0, DateTimeKind.Utc), null, 3, null, 500m, "ADMIN"));
        badCause.IsSuccess.Should().BeFalse();
        badCause.Error.Should().Be("¡Debe Seleccionar un Tipo de Incidencia!");

        var first = await svc.SaveWorkerDisabilityLegacyAsync(1, new SaveWorkerDisabilityLegacyRequest(
            null, 1, 101, "E101", "Juan Perez", "12345678901", "INC_EG", "Enfermedad General",
            "ENFERMEDAD GENERAL", "Inicial", false, false, 3, "EG", "INICIAL", "ACTIVO", "Reposo",
            new DateTime(2026, 7, 1, 0, 0, 0, DateTimeKind.Utc), null, 4, "IMSS-771", 500m, "ADMIN"));
        first.IsSuccess.Should().BeTrue();
        first.Value!.Message.Should().Be("El registro fue Agregado!.");
        first.Value.EndDateUtc.Date.Should().Be(new DateTime(2026, 7, 4));
        first.Value.DaysAuthorized.Should().Be(4);

        var overlap = await svc.SaveWorkerDisabilityLegacyAsync(1, new SaveWorkerDisabilityLegacyRequest(
            null, 1, 101, "E101", "Juan Perez", "12345678901", "INC_EG", "Enfermedad General",
            "ENFERMEDAD GENERAL", "Subsecuente", false, false, 2, "EG", "SUBSECUENTE", "ACTIVO", "Otro",
            new DateTime(2026, 7, 3, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 6, 0, 0, 0, DateTimeKind.Utc),
            null, "IMSS-772", 500m, "ADMIN"));
        overlap.IsSuccess.Should().BeFalse();
        overlap.Error.Should().Be("Ya existe una incidencia en ese rango de Fechas. Favor de Eliminarla.");

        var auth = await svc.AuthorizeWorkerDisabilityLegacyAsync(1, first.Value.Id, true, "SUPERVISOR");
        auth.IsSuccess.Should().BeTrue();
        auth.Value!.AuthorizationStatus.Should().Be("AUTORIZADO");
        auth.Value.CanAuthorize.Should().BeFalse();
        auth.Value.CanDeauthorize.Should().BeTrue();

        var deauth = await svc.AuthorizeWorkerDisabilityLegacyAsync(1, first.Value.Id, false, "SUPERVISOR");
        deauth.IsSuccess.Should().BeTrue();
        deauth.Value!.AuthorizationStatus.Should().Be("DESAUTORIZADO");
        deauth.Value.CanAuthorize.Should().BeTrue();

        var del = await svc.DeleteWorkerDisabilityLegacyAsync(1, first.Value.Id, "SUPERVISOR");
        del.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task AvisoPrevio_And_IncidenciasOperaciones_LegacyParity_SumsCostsLinksCatalogAndSendsEmail()
    {
        using var db = CreateDb(nameof(AvisoPrevio_And_IncidenciasOperaciones_LegacyParity_SumsCostsLinksCatalogAndSendsEmail));
        var svc = new FleetPreventiveMaintenanceService(db, CreatePolicyProvider());

        var badDel = await svc.DeleteOperationsIncidentCatalogAsync(0, 1, "ADMIN");
        badDel.IsSuccess.Should().BeFalse();
        badDel.Error.Should().Be("Para eliminar Incidencia debe ingresar el id");

        var opCat = await svc.SaveOperationsIncidentCatalogAsync(1, new SaveOperationsIncidentCatalogRequest(
            null, 1, "ALCANCE LATERAL", "Impacto en espejo o costado", "ACTIVO", "ADMIN"));
        opCat.IsSuccess.Should().BeTrue();
        opCat.Value!.Message.Should().Be("Incidencia Guardada con éxito");

        var missingTrailer1 = await svc.SaveNoticeOfFaultLegacyAsync(1, new SaveNoticeOfFaultLegacyRequest(
            null, 1, 44, "T-120", "TRACTO", 88, "Pedro Lopez", 12, "Monitor Uno",
            DateTime.UtcNow, opCat.Value.Id, null, "MTY", "", "", 25.68m, -100.31m,
            null, null, null, null, 202, "R-202", "Obs", "Com", null, null, null, null,
            false, false, false, null, null, null, null, null, null, null, null,
            100m, 0m, 0m, 0m, 0m, false, "MEDIA", "ADMIN"));
        missingTrailer1.IsSuccess.Should().BeFalse();
        missingTrailer1.Error.Should().Be("Seleccione el Remolque1");

        var saved = await svc.SaveNoticeOfFaultLegacyAsync(1, new SaveNoticeOfFaultLegacyRequest(
            null, 1, 44, "T-120", "TRACTO", 88, "Pedro Lopez", 12, "Monitor Uno",
            new DateTime(2026, 8, 2, 14, 30, 0, DateTimeKind.Utc), opCat.Value.Id, null, "MTY", string.Empty, string.Empty,
            25.68m, -100.31m, null, null, 201, "R-201", null, null, "Choque menor", "Sin lesionados",
            "SIN-99", "REP-55", "Men", "Men", true, false, false, "ACCIDENTE", "GNP", "CLIENTE A",
            "Defensa", "N/A", "N/A", "N/A", "Detalle siniestro",
            1200.50m, 300m, 500m, 850.25m, 150m, true, "ALTA", "ADMIN"));

        saved.IsSuccess.Should().BeTrue();
        saved.Value!.OperationsIncidentName.Should().Be("ALCANCE LATERAL");
        saved.Value.CompanyTotalCost.Should().Be(3000.75m);
        saved.Value.ShowNoTripWarning.Should().BeTrue();
        saved.Value.Message.Should().Be($"El registro {saved.Value.Id} fue guardado!.");

        var email = await svc.SendNoticeOfFaultEmailLegacyAsync(saved.Value.Id, 1, "ADMIN");
        email.IsSuccess.Should().BeTrue();
        email.Value!.EmailSentCount.Should().Be(1);
        email.Value.Message.Should().Be("¡Correo enviado correctamente!");

        var delCat = await svc.DeleteOperationsIncidentCatalogAsync(opCat.Value.Id, 1, "ADMIN");
        delCat.IsSuccess.Should().BeTrue();
        delCat.Value.Should().Be("Incidencia Eliminada");
    }

    [Fact]
    public async Task TipoAusencia_LegacyParity_EnforcesMutuallyExclusiveDiscountModes()
    {
        using var db = CreateDb(nameof(TipoAusencia_LegacyParity_EnforcesMutuallyExclusiveDiscountModes));
        var svc = new DriverShiftAndAvailabilityService(db, CreatePolicyProvider(), NullLogger<DriverShiftAndAvailabilityService>.Instance);

        var badPct = await svc.SaveAbsenceTypeLegacyAsync(new SaveDriverAbsenceTypeLegacyRequest(
            null, 1, "P50", "Medio dia", "Desc", "AUSENCIA", "PORCENTAJE", 100, 0m, true, true, false, "ADMIN"));
        badPct.IsSuccess.Should().BeFalse();

        var fullDiscount = await svc.SaveAbsenceTypeLegacyAsync(new SaveDriverAbsenceTypeLegacyRequest(
            null, 1, "FI", "Falta Injustificada", "Descuento 100%", "AUSENCIA", "DESCUENTO", 0, 999m, true, true, false, "ADMIN"));
        fullDiscount.IsSuccess.Should().BeTrue();
        fullDiscount.Value!.PaidDayPercentage.Should().Be(100);
        fullDiscount.Value.FixedAmountMxn.Should().Be(0m);
        fullDiscount.Value.Message.Should().Be("Se ha guardado el registro.");

        var fixedAmt = await svc.SaveAbsenceTypeLegacyAsync(new SaveDriverAbsenceTypeLegacyRequest(
            null, 1, "MF", "Bono Descuento", "Monto fijo", "AUSENCIA", "MONTO", 50, 350.50m, false, true, true, "ADMIN"));
        fixedAmt.IsSuccess.Should().BeTrue();
        fixedAmt.Value!.PaidDayPercentage.Should().Be(0);
        fixedAmt.Value.FixedAmountMxn.Should().Be(350.50m);
        fixedAmt.Value.AllowOverlap.Should().BeTrue();

        var del = await svc.DeleteAbsenceTypeLegacyAsync(fixedAmt.Value.Id, 1, "ADMIN");
        del.IsSuccess.Should().BeTrue();
    }
}
