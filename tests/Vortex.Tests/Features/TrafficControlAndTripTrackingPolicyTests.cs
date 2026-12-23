using FluentAssertions;
using Moq;
using Vortex.Application.Contracts;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class TrafficControlAndTripTrackingPolicyTests
{
    [Fact]
    public void Policies_Default_And_StrictProfile_Behavior_Accurate()
    {
        var defaultPolicy = new DefaultTrafficControlAndTripTrackingPolicy();
        var specializedPolicy = new StrictProfileTrafficControlAndTripTrackingPolicy();

        defaultPolicy.GetMaxMinutesWithoutGpsReport(1).Should().Be(60);
        specializedPolicy.GetMaxMinutesWithoutGpsReport(2).Should().Be(30);

        defaultPolicy.GetCheckpointArrivalToleranceMinutes(1).Should().Be(45);
        specializedPolicy.GetCheckpointArrivalToleranceMinutes(2).Should().Be(20);

        defaultPolicy.RequirePodEvidenceForTripClosure(1).Should().BeTrue();
        specializedPolicy.RequirePodEvidenceForTripClosure(2).Should().BeTrue();

        defaultPolicy.AllowInterCompanyReShipment(1).Should().BeFalse();
        specializedPolicy.AllowInterCompanyReShipment(2).Should().BeTrue();

        var negativeCheck = defaultPolicy.ValidateTripTrackingAlert("RETRASO", -10, 1);
        negativeCheck.IsValid.Should().BeFalse();

        var normalCheck = defaultPolicy.ValidateTripTrackingAlert("RETRASO", 30, 1);
        normalCheck.IsValid.Should().BeTrue();
        normalCheck.Reason.Should().Contain("normal");

        var warningCheck = defaultPolicy.ValidateTripTrackingAlert("RETRASO", 55, 1);
        warningCheck.IsValid.Should().BeTrue();
        warningCheck.Reason.Should().Contain("Advertencia Operativa");

        var criticalCheck = defaultPolicy.ValidateTripTrackingAlert("RETRASO", 120, 1);
        criticalCheck.IsValid.Should().BeTrue();
        criticalCheck.Reason.Should().Contain("Alerta Crítica");

        var sameUnit = defaultPolicy.ValidateReShipmentTransfer(1, 1, "T-100", "T-100", 1);
        sameUnit.IsValid.Should().BeFalse();

        var crossDefault = defaultPolicy.ValidateReShipmentTransfer(1, 2, "T-100", "T-200", 1);
        crossDefault.IsValid.Should().BeFalse();

        var crossSpecialized = specializedPolicy.ValidateReShipmentTransfer(1, 2, "T-100", "T-200", 2);
        crossSpecialized.IsValid.Should().BeTrue();

        var emptyUri = defaultPolicy.ValidatePodSubmission("POD", true, "", 1);
        emptyUri.IsValid.Should().BeFalse();

        var invalidType = defaultPolicy.ValidatePodSubmission("INVALID_DOC", true, "/pod/doc.pdf", 1);
        invalidType.IsValid.Should().BeFalse();

        var unsigned = defaultPolicy.ValidatePodSubmission("POD", false, "/pod/doc.pdf", 1);
        unsigned.IsValid.Should().BeFalse();

        var validPod = defaultPolicy.ValidatePodSubmission("POD", true, "/pod/doc.pdf", 1);
        validPod.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Lookups_And_Browsers_Phase175_Registered()
    {
        var sqlMock = Mock.Of<ISqlProcedureExecutor>();
        var lookupService = new DynamicLookupService(sqlMock);
        var browserService = new DynamicBrowserService(sqlMock);

        var lookupKeys = lookupService.GetAvailableLookupKeys();
        lookupKeys.Should().Contain("pick-seguimiento-estatus");
        lookupKeys.Should().Contain("pick-seguimiento-recoleccion-productos");
        lookupKeys.Should().Contain("pick-estatus-viajes-sin-tarifa");
        lookupKeys.Should().Contain("pick-lista-facturas-proveedor-viaje");
        lookupKeys.Should().Contain("pick-tipo-movimiento-viaje");
        lookupKeys.Should().Contain("pick-alertas-operativas-empresa");
        lookupKeys.Should().Contain("pick-origenes-colocacion-equipo");
        lookupKeys.Should().Contain("pick-documentos-confirmacion-pod");

        var browserKeys = browserService.GetAvailableBrowserKeys();
        browserKeys.Should().Contain("seguimiento-viajes-en-ruta-grid");
        browserKeys.Should().Contain("trafico-master-control-grid");
        browserKeys.Should().Contain("reporte-viajes-integral-grid");
        browserKeys.Should().Contain("configuracion-reembarques-grid");
        browserKeys.Should().Contain("panel-alertas-operativas-grid");
        browserKeys.Should().Contain("reporte-colocacion-equipos-grid");
        browserKeys.Should().Contain("reporte-rendimiento-operativo-grid");
        browserKeys.Should().Contain("reporte-envios-transito-grid");
    }
}
