using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public partial class NormativeComplianceTests
{
    internal readonly DefaultNormativeCompliancePolicy _defaultPolicy = new();
    internal readonly StrictProfileNormativeCompliancePolicy _specializedPolicy = new();

    internal static (VortexDbContext Context, INormativeComplianceService Service, ITenantPolicyProvider PolicyProvider) CreateTestEnvironment(int companyId = 1)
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

        services.AddTransient<DefaultNormativeCompliancePolicy>();
        services.AddTransient<StrictProfileNormativeCompliancePolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

        services.AddScoped<IValidator<CreateWeightDimensionAuditRequest>, CreateWeightDimensionAuditValidator>();
        services.AddScoped<IValidator<CreateInspectionRequest>, CreateInspectionValidator>();
        services.AddScoped<IValidator<RegisterDriverDutyStatusRequest>, RegisterDriverDutyStatusValidator>();
        services.AddScoped<IValidator<RegisterSctPermitRequest>, RegisterSctPermitValidator>();

        services.AddScoped<INormativeComplianceService, NormativeComplianceService>();

        var loggerMock = new Mock<ILogger<NormativeComplianceService>>();
        services.AddSingleton(loggerMock.Object);

        var provider = services.BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<INormativeComplianceService>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        return (context, service, policyProvider);
    }

    [Fact]
    public void DefaultPolicy_AllowsOverweightWithinToleranceMargin_ReturnsAprobadoConforme()
    {

        var (status, reason) = _defaultPolicy.EvaluateWeightCompliance(
            "T3-S2",
            "ET",
            actualWeightKg: 46800.0m, 
            maxAuthorizedKg: 46500.0m,
            hasConnectivity: false);

        status.Should().Be("APROBADO_CONFORME");
        reason.Should().Contain("dentro de los límites");
    }

    [Fact]
    public void DefaultPolicy_RejectsOverweightExceedingToleranceMargin_ReturnsSobrepesoDetectado()
    {

        var (status, reason) = _defaultPolicy.EvaluateWeightCompliance(
            "T3-S2",
            "ET",
            actualWeightKg: 48000.0m,
            maxAuthorizedKg: 46500.0m,
            hasConnectivity: false);

        status.Should().Be("SOBREPESO_DETECTADO");
        reason.Should().Contain("margen de tolerancia");
    }

    [Fact]
    public void StrictProfilePolicy_RejectsEvenOneKgOverweight_ZeroTolerance()
    {

        var (status, reason) = _specializedPolicy.EvaluateWeightCompliance(
            "T3-S2",
            "ET",
            actualWeightKg: 46501.0m, 
            maxAuthorizedKg: 46500.0m,
            hasConnectivity: false);

        status.Should().Be("SOBREPESO_DETECTADO");
        reason.Should().Contain("Tolerancia Cero");
    }

    [Fact]
    public void StrictProfilePolicy_RejectsDoubleTrailerWithoutConnectivityAuthorization()
    {
        var (status, reason) = _specializedPolicy.EvaluateWeightCompliance(
            "T3-S2-R4",
            "A",
            actualWeightKg: 65000.0m,
            maxAuthorizedKg: 66500.0m,
            hasConnectivity: false); 

        status.Should().Be("FALTA_CONECTIVIDAD_SICT");
        reason.Should().Contain("Seguridad/FAST");
    }

    [Fact]
    public void DefaultPolicy_AllowsMinorDefectWithConditionedDispatch_NoOutOfService()
    {
        var items = new List<PhysicalMechanicalInspectionItem>
        {
            new() { SystemCategory = "FRENOS", ItemConcept = "Compresor", ConditionStatus = "OK" },
            new() { SystemCategory = "SISTEMA_ELECTRICO_LUCES", ItemConcept = "Foco calavera", ConditionStatus = "NG_MENOR" }
        };

        var (overallResult, isOutOfService, reason) = _defaultPolicy.EvaluateInspectionResult(items);

        overallResult.Should().Be("DEFECTO_MENOR_CONDICIONADO");
        isOutOfService.Should().BeFalse();
        reason.Should().Contain("48 horas");
    }

    [Fact]
    public void StrictProfilePolicy_DeclaresOutOfServiceOnAnyDefect_ZeroTolerance()
    {
        var items = new List<PhysicalMechanicalInspectionItem>
        {
            new() { SystemCategory = "SISTEMA_ELECTRICO_LUCES", ItemConcept = "Foco calavera", ConditionStatus = "NG_MENOR" }
        };

        var (overallResult, isOutOfService, reason) = _specializedPolicy.EvaluateInspectionResult(items);

        overallResult.Should().Be("DEFECTO_CRITICO_FUERA_SERVICIO");
        isOutOfService.Should().BeTrue();
        reason.Should().Contain("Cero Tolerancia Físico-Mecánica Seguridad/FAST");
    }

    [Fact]
    public void DefaultPolicy_EvaluatesContinuousDrivingHours_Under5HoursOk()
    {
        var (violation, isAlert, _) = _defaultPolicy.EvaluateDriverDutyHours(
            "DRIVING",
            continuousMinutes: 240, 
            accumulated24hMinutes: 480,
            restMinutes: 480);

        violation.Should().Be("NINGUNA");
        isAlert.Should().BeFalse();
    }

    [Fact]
    public void DefaultPolicy_TriggersAlertWhenExceeding5HoursDriving()
    {
        var (violation, isAlert, desc) = _defaultPolicy.EvaluateDriverDutyHours(
            "DRIVING",
            continuousMinutes: 320, 
            accumulated24hMinutes: 600,
            restMinutes: 480);

        violation.Should().Be("EXCESO_CONDUCCION_CONTINUA_5H");
        isAlert.Should().BeTrue();
        desc.Should().Contain("5 horas máximas de la Horas de Servicio");
    }

    [Fact]
    public void StrictProfilePolicy_Requires10HoursRest_FlagsViolation()
    {

        var (violation, isAlert, desc) = _specializedPolicy.EvaluateDriverDutyHours(
            "SLEEPER_BERTH",
            continuousMinutes: 0,
            accumulated24hMinutes: 0,
            restMinutes: 360); 

        violation.Should().Be("DESCANSO_INSUFICIENTE_8H");
        isAlert.Should().BeTrue();
        desc.Should().Contain("10 horas bajo política FAST");
    }

}
