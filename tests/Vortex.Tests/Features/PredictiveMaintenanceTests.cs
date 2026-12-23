using FluentAssertions;
using Vortex.Domain.Policies;
using Xunit;

namespace Vortex.Tests.Features
{
    public class PredictiveMaintenanceTests
    {
        [Fact]
        public void DefaultPolicy_RedStopLamp_ShouldTriggerCriticalSeverityAndBlockDispatch()
        {
            var policy = new DefaultPredictiveMaintenancePolicy();

            var (severity, blockDispatch, message) = policy.EvaluateDtcSeverity("RED_STOP_LAMP", derateRisk: true, "MOTOR");

            severity.Should().Be("CRITICA");
            blockDispatch.Should().BeTrue();
            message.Should().Contain("FALLA_CRITICA_RED_STOP");
        }

        [Fact]
        public void DefaultPolicy_AmberWarning_ShouldAllowDispatchWithMediumSeverity()
        {
            var policy = new DefaultPredictiveMaintenancePolicy();

            var (severity, blockDispatch, message) = policy.EvaluateDtcSeverity("AMBER_WARNING", derateRisk: false, "EMISIONES_AFTERTREATMENT");

            severity.Should().Be("MEDIA");
            blockDispatch.Should().BeFalse();
            message.Should().Contain("FALLA_MENOR_AMBER_WARNING");
        }

        [Fact]
        public void DefaultPolicy_PredictiveService_ShouldProvide1000KmGraceOverdue()
        {
            var policy = new DefaultPredictiveMaintenancePolicy();
            decimal interval = 25000.0m;
            decimal advanceWarning = 2000.0m;

            var normal = policy.EvaluatePredictiveService(currentOdometerKm: 15000.0m, lastServiceOdometerKm: 0m, intervalKm: interval, advanceWarningKm: advanceWarning);
            normal.Status.Should().Be("NORMAL");
            normal.RequiresWorkshopAppointment.Should().BeFalse();
            normal.IsOverdue.Should().BeFalse();

            var upcoming = policy.EvaluatePredictiveService(currentOdometerKm: 23500.0m, lastServiceOdometerKm: 0m, intervalKm: interval, advanceWarningKm: advanceWarning);
            upcoming.Status.Should().Be("PROXIMO_A_VENCER");
            upcoming.RequiresWorkshopAppointment.Should().BeTrue();
            upcoming.IsOverdue.Should().BeFalse();

            var grace = policy.EvaluatePredictiveService(currentOdometerKm: 25500.0m, lastServiceOdometerKm: 0m, intervalKm: interval, advanceWarningKm: advanceWarning);
            grace.Status.Should().Be("VENCIDO_EN_GRACIA");
            grace.IsOverdue.Should().BeTrue();

            var lockout = policy.EvaluatePredictiveService(currentOdometerKm: 26500.0m, lastServiceOdometerKm: 0m, intervalKm: interval, advanceWarningKm: advanceWarning);
            lockout.Status.Should().Be("VENCIDO_FUERA_SERVICIO");
            lockout.IsOverdue.Should().BeTrue();
        }

        [Fact]
        public void DefaultPolicy_DefUrea_ShouldAlertAt15PercentAndBlockAt5Percent()
        {
            var policy = new DefaultPredictiveMaintenancePolicy();

            var ok = policy.EvaluateDefUreaLevel(30.0m);
            ok.IsLowDefAlert.Should().BeFalse();
            ok.BlockForDefDerate.Should().BeFalse();

            var low = policy.EvaluateDefUreaLevel(12.0m);
            low.IsLowDefAlert.Should().BeTrue();
            low.BlockForDefDerate.Should().BeFalse();

            var derate = policy.EvaluateDefUreaLevel(4.0m);
            derate.IsLowDefAlert.Should().BeTrue();
            derate.BlockForDefDerate.Should().BeTrue();
        }

        [Fact]
        public void SpecializedPolicy_Ctpat_AmberWarningOnBrakes_ShouldBlockDispatch()
        {
            var policy = new StrictProfilePredictiveMaintenancePolicy();

            var (severity, blockDispatch, message) = policy.EvaluateDtcSeverity("AMBER_WARNING", derateRisk: false, "FRENOS_ABS");

            severity.Should().Be("ALTA");
            blockDispatch.Should().BeTrue();
            message.Should().Contain("BLOQUEO_SEGURIDAD_CRITICA");
        }

        [Fact]
        public void SpecializedPolicy_Ctpat_ZeroGraceOverdue_ShouldLockImmediately()
        {
            var policy = new StrictProfilePredictiveMaintenancePolicy();
            decimal interval = 30000.0m;

            var evaluation = policy.EvaluatePredictiveService(currentOdometerKm: 30001.0m, lastServiceOdometerKm: 0m, intervalKm: interval, advanceWarningKm: 3000.0m);

            evaluation.Status.Should().Be("VENCIDO_FUERA_SERVICIO");
            evaluation.IsOverdue.Should().BeTrue();
            evaluation.RequiresWorkshopAppointment.Should().BeTrue();
        }

        [Fact]
        public void SpecializedPolicy_DefUrea_ShouldBlockAt10Percent()
        {
            var policy = new StrictProfilePredictiveMaintenancePolicy();

            var eval = policy.EvaluateDefUreaLevel(9.5m);
            eval.IsLowDefAlert.Should().BeTrue();
            eval.BlockForDefDerate.Should().BeTrue();
        }
    }
}
