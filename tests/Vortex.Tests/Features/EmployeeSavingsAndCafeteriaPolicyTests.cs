using System;
using System.Linq;
using Vortex.Application.Contracts;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class EmployeeSavingsAndCafeteriaPolicyTests
{
    [Fact]
    public void StandardPolicy_CalculateContribution_EnforcesLimitsAndMatching()
    {
        var policy = new SavingsAndCafeteriaStandardPolicy();
        decimal salary = 20000m;
        decimal requested = 3000m;
        decimal uma = 108.57m;

        var result = policy.CalculateContribution(salary, requested, uma);

        result.Should().NotBeNull();
        result.EmployeeAllowedContribution.Should().Be(2000m);
        result.EmployerMatchingContribution.Should().Be(1000m);
        result.TotalContribution.Should().Be(3000m);
        result.IsWithinLisrLimit.Should().BeTrue();
    }

    [Fact]
    public void SpecializedPolicy_CalculateContribution_EnforcesSoxAnd100PercentMatching()
    {
        var policy = new SavingsAndCafeteriaSpecializedPolicy();
        decimal salary = 25000m;
        decimal requested = 2000m;
        decimal uma = 108.57m;

        var result = policy.CalculateContribution(salary, requested, uma);

        result.Should().NotBeNull();
        result.EmployeeAllowedContribution.Should().Be(2000m);
        result.EmployerMatchingContribution.Should().Be(2000m);
        result.TotalContribution.Should().Be(4000m);
        result.IsWithinLisrLimit.Should().BeTrue();
        result.ComplianceNotes.Should().Contain("Control Interno");
    }

    [Fact]
    public void Policies_GenerateAmortizationSchedule_ProducesDecreasingBalance()
    {
        var policy = new SavingsAndCafeteriaStandardPolicy();
        decimal principal = 12000m;
        int installments = 12;
        string periodicity = "MENSUAL";
        var startDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        var schedule = policy.GenerateAmortizationSchedule(principal, installments, periodicity, startDate);

        schedule.Should().NotBeNull();
        schedule.Count.Should().Be(12);
        schedule.First().PrincipalAmount.Should().Be(1000m);
        schedule.Last().RemainingBalance.Should().Be(0m);
        schedule.First().TotalInstallmentAmount.Should().BeGreaterThan(schedule.Last().TotalInstallmentAmount);
    }

    [Fact]
    public void CafeteriaMealPricing_ValidatesImssSbcExemption()
    {
        var policy = new SavingsAndCafeteriaStandardPolicy();
        decimal basePrice = 100m;
        decimal uma = 108.57m;

        var result = policy.CalculateMealPricing(basePrice, uma);

        result.Should().NotBeNull();
        result.EmployerSubsidyAmount.Should().Be(60m);
        result.EmployeeChargeAmount.Should().Be(40m);
        result.IsExemptFromSbcIntegration.Should().BeTrue();
        result.ComplianceNotes.Should().Contain("Exento de integración a SBC IMSS");
    }

    [Fact]
    public void DynamicLookupService_ContainsAllPhase121Lookups()
    {
        var mockSql = new Mock<ISqlProcedureExecutor>();
        var lookupService = new DynamicLookupService(mockSql.Object);

        var keys = lookupService.GetAvailableLookupKeys();

        keys.Should().Contain("pick-caja-ahorro");
        keys.Should().Contain("pick-caja-ahorro-anexar-trabajadores");
        keys.Should().Contain("pick-caja-ahorro-pago-prestamo");
        keys.Should().Contain("pick-trabajador-caja-ahorro");
        keys.Should().Contain("pick-trabajador-caja-ahorro-prestamo");
        keys.Should().Contain("pick-caja-ahorro-periodo-trabajador");
        keys.Should().Contain("pick-solicitud-prestamo-caja-ahorro");
        keys.Should().Contain("pick-menu-comedor");
        keys.Should().Contain("pick-comedor-ticket");
        keys.Should().Contain("pick-de-prestamos");
    }

    [Fact]
    public void DynamicBrowserService_ContainsAllPhase121Browsers()
    {
        var mockSql = new Mock<ISqlProcedureExecutor>();
        var browserService = new DynamicBrowserService(mockSql.Object);

        var keys = browserService.GetAvailableBrowserKeys();

        keys.Should().Contain("brw-autorizar-aportacion-caja-ahorro");
        keys.Should().Contain("brw-detalle-corrida-caja-ahorro");
        keys.Should().Contain("brw-solicitud-prestamo-caja-ahorro");
        keys.Should().Contain("brw-reporte-prestamos-caja-ahorro");
        keys.Should().Contain("brw-confirmar-ticket-comedor");
        keys.Should().Contain("brw-calculo-deduccion-seguro-social-anual-operador");
    }
}
