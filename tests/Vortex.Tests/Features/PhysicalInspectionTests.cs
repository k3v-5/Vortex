using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.PhysicalInspection;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Vortex.Tests.Features;

public class PhysicalInspectionTests
{
    private readonly DefaultPhysicalInspectionPolicy _defaultPolicy = new();
    private readonly StrictProfilePhysicalInspectionPolicy _specializedPolicy = new();

    private static (VortexDbContext Context, IPhysicalInspectionService Service, ITenantPolicyProvider PolicyProvider) CreateTestEnvironment(int companyId = 1)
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

        services.AddTransient<DefaultPhysicalInspectionPolicy>();
        services.AddTransient<StrictProfilePhysicalInspectionPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

        services.AddScoped<IValidator<CreatePhysicalInspectionFormatCommand>, CreatePhysicalInspectionFormatCommandValidator>();
        services.AddScoped<IValidator<CreatePhysicalMechanicalInspectionCommand>, CreatePhysicalMechanicalInspectionCommandValidator>();
        services.AddScoped<IValidator<CreatePhysicalInspectionChecklistItemCommand>, CreatePhysicalInspectionChecklistItemCommandValidator>();
        services.AddScoped<IValidator<CreatePreTripInspectionRecordCommand>, CreatePreTripInspectionRecordCommandValidator>();
        services.AddScoped<IValidator<CreatePreTripInspectionItemCommand>, CreatePreTripInspectionItemCommandValidator>();
        services.AddScoped<IValidator<CreateInspectionDamageEvidenceCommand>, CreateInspectionDamageEvidenceCommandValidator>();
        services.AddScoped<IValidator<VerifyTirePressureCommand>, VerifyTirePressureCommandValidator>();

        services.AddScoped<IPhysicalInspectionService>(sp =>
            new PhysicalInspectionService(
                sp.GetRequiredService<VortexDbContext>(),
                sp.GetRequiredService<ITenantPolicyProvider>(),
                sp.GetRequiredService<IValidator<CreatePhysicalInspectionFormatCommand>>(),
                sp.GetRequiredService<IValidator<CreatePhysicalMechanicalInspectionCommand>>(),
                sp.GetRequiredService<IValidator<CreatePreTripInspectionRecordCommand>>(),
                sp.GetRequiredService<IValidator<CreateInspectionDamageEvidenceCommand>>(),
                sp.GetRequiredService<IValidator<VerifyTirePressureCommand>>(),
                NullLogger<PhysicalInspectionService>.Instance));

        var provider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<IPhysicalInspectionService>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        return (context, service, policyProvider);
    }

    [Fact]
    public void DefaultPolicy_EvaluateNom068_ZeroDefects_ShouldPass()
    {
        var eval = _defaultPolicy.EvaluateNom068Inspection(criticalDefects: 0, minorDefects: 0);

        eval.OverallResult.Should().Be(InspectionOverallResult.Passed);
        eval.CanCirculate.Should().BeTrue();
        eval.RequiresImmediateWorkOrder.Should().BeFalse();
        eval.BlockReason.Should().BeNull();
    }

    [Fact]
    public void DefaultPolicy_EvaluateNom068_CriticalDefect_ShouldBlockAndMarkOutOfService()
    {
        var eval = _defaultPolicy.EvaluateNom068Inspection(criticalDefects: 1, minorDefects: 2);

        eval.OverallResult.Should().Be(InspectionOverallResult.OutOfServiceRejected);
        eval.CanCirculate.Should().BeFalse();
        eval.RequiresImmediateWorkOrder.Should().BeTrue();
        eval.BlockReason.Should().Contain("defecto(s) Tipo A");
    }

    [Fact]
    public void StrictProfilePolicy_EvaluateNom068_CriticalDefect_ShouldBlockImmediatelyHazMat()
    {
        var eval = _specializedPolicy.EvaluateNom068Inspection(criticalDefects: 1, minorDefects: 0);

        eval.OverallResult.Should().Be(InspectionOverallResult.OutOfServiceRejected);
        eval.CanCirculate.Should().BeFalse();
        eval.RequiresImmediateWorkOrder.Should().BeTrue();
        eval.StatusDescription.Should().Contain("BLOQUEO INMEDIATO Seguridad/HAZMAT");
    }

    [Fact]
    public void StrictProfilePolicy_EvaluatePreTrip_MoreThanOneNg_ShouldBlockDispatchRedLight()
    {
        var eval = _specializedPolicy.EvaluatePreTripInspection(notGoodItemsCount: 2, hasCriticalNg: false);

        eval.TrafficLightStatus.Should().Be("ROJO");
        eval.IsApprovedForDispatch.Should().BeFalse();
        eval.RequiresImmediateShopWorkOrder.Should().BeTrue();
        eval.BlockReason.Should().Contain("Inmovilización operativa");
    }

    [Fact]
    public void DefaultPolicy_TirePressure_WithinTolerance_ShouldBeCompliant()
    {

        bool isOk = _defaultPolicy.IsTirePressureCompliant(measuredPsi: 108, standardPsi: 100);
        bool isBad = _defaultPolicy.IsTirePressureCompliant(measuredPsi: 115, standardPsi: 100);

        isOk.Should().BeTrue();
        isBad.Should().BeFalse();
    }

    [Fact]
    public void StrictProfilePolicy_TirePressure_StrictTolerance_ShouldDetectNonCompliance()
    {

        bool isOk = _specializedPolicy.IsTirePressureCompliant(measuredPsi: 104, standardPsi: 100);
        bool isBad = _specializedPolicy.IsTirePressureCompliant(measuredPsi: 107, standardPsi: 100);

        isOk.Should().BeTrue();
        isBad.Should().BeFalse();
    }

    [Fact]
    public void TenantPolicyProvider_ShouldResolveCorrectPolicy_PerCompany()
    {
        var (_, _, policyProvider) = CreateTestEnvironment(1);

        var p1 = policyProvider.GetPolicy<IPhysicalInspectionPolicy>(1);
        var p2 = policyProvider.GetPolicy<IPhysicalInspectionPolicy>(2);

        p1.Should().BeOfType<DefaultPhysicalInspectionPolicy>();
        p2.Should().BeOfType<StrictProfilePhysicalInspectionPolicy>();
        p1.SctNom068ValidityMonths.Should().Be(6);
        p2.SctNom068ValidityMonths.Should().Be(3);
    }

    [Fact]
    public async Task Service_GetFormats_WhenNoneExists_ShouldSeedNom068Format()
    {
        var (_, service, _) = CreateTestEnvironment(1);

        var result = await service.GetFormatsAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeEmpty();
        result.Value.First().FormatCode.Should().Be("FMT-NOM068-REV3");
        result.Value.First().TotalChecklistPoints.Should().Be(54);
    }

    [Fact]
    public async Task Service_CreateInspection_ShouldCalculateSha256AndOverallResult()
    {
        var (_, service, _) = CreateTestEnvironment(1);

        var command = new CreatePhysicalMechanicalInspectionCommand(
            InspectionFormatId: 1,
            UnitId: 101,
            UnitEconomicNumber: "TR-505",
            LicensePlate: "55-AA-7B",
            Trailer1Id: null,
            Trailer1Number: null,
            Trailer2Id: null,
            Trailer2Number: null,
            DollyId: null,
            DollyNumber: null,
            InspectorUserId: 5,
            InspectorName: "Ing. Roberto Perito",
            SctVerificationCenterNumber: "UV-NOM068-044",
            CertificateNumber: "CERT-2026-505",
            InspectionDateUtc: DateTime.UtcNow,
            OdometerKm: 345000,
            SctStickerNumber: "HOL-2026-9999",
            Observations: "Inspección de rutina",
            Items: new List<CreatePhysicalInspectionChecklistItemCommand>
            {
                new(InspectionComponentCategory.Brakes, 1, "Balatas y Tambores", "Espesor mínimo 6mm", true, InspectionDefectSeverity.None, string.Empty, string.Empty),
                new(InspectionComponentCategory.Steering, 2, "Terminales de Dirección", "Cero juego axial", true, InspectionDefectSeverity.None, string.Empty, string.Empty)
            },
            Evidences: null
        );

        var result = await service.CreateInspectionAsync(1, command);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.InspectionFolio.Should().StartWith("IFM-");
        result.Value.OverallResult.Should().Be(InspectionOverallResult.Passed);
        result.Value.CanCirculate.Should().BeTrue();
        result.Value.InspectionSignatureSha256.Should().NotBeNullOrEmpty();
        result.Value.ChecklistItems.Should().HaveCount(2);
    }

    [Fact]
    public async Task Service_CreatePreTrip_WhenCriticalDefect_ShouldSetRedLightAndRequireWo()
    {
        var (_, service, _) = CreateTestEnvironment(1);

        var command = new CreatePreTripInspectionRecordCommand(
            UnitId: 102,
            UnitEconomicNumber: "TR-602",
            OperatorId: 22,
            OperatorName: "Juan Pérez Operador",
            SupervisorId: 3,
            SupervisorName: "Supervisor Patio",
            AssignmentOrderId: 501,
            OdometerKm: 210000,
            Comments: "Revisión matutina pre-viaje",
            Items: new List<CreatePreTripInspectionItemCommand>
            {
                new(1, "Nivel de Aceite", true, false, "Nivel correcto"),
                new(2, "Freno de Emergencia y Mangueras", false, true, "Fuga audible en manguera de aire")
            }
        );

        var result = await service.CreatePreTripAsync(1, command);

        result.IsSuccess.Should().BeTrue();
        result.Value.TrafficLightStatus.Should().Be("ROJO");
        result.Value.IsApprovedForDispatch.Should().BeFalse();
        result.Value.RequiresImmediateShopWorkOrder.Should().BeTrue();
        result.Value.PreTripSignatureSha256.Should().NotBeNullOrEmpty();
        result.Value.Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task Service_AddDamageEvidence_ShouldAttachToInspection()
    {
        var (_, service, _) = CreateTestEnvironment(1);

        var inspCommand = new CreatePhysicalMechanicalInspectionCommand(
            InspectionFormatId: 1,
            UnitId: 103,
            UnitEconomicNumber: "TR-703",
            LicensePlate: "88-BB-2A",
            Trailer1Id: null,
            Trailer1Number: null,
            Trailer2Id: null,
            Trailer2Number: null,
            DollyId: null,
            DollyNumber: null,
            InspectorUserId: 5,
            InspectorName: "Ing. Perito",
            SctVerificationCenterNumber: "UV-01",
            CertificateNumber: "CERT-01",
            InspectionDateUtc: DateTime.UtcNow,
            OdometerKm: 150000,
            SctStickerNumber: "HOL-01",
            Observations: "Prueba de daño",
            Items: null,
            Evidences: null
        );

        var inspResult = await service.CreateInspectionAsync(1, inspCommand);
        inspResult.IsSuccess.Should().BeTrue();

        var evCommand = new CreateInspectionDamageEvidenceCommand(
            ComponentReference: "Defensa Delantera Izquierda",
            PositionNumber: 1,
            DamageType: "Golpe y abolladura",
            PhotoEvidenceUrl: "https://blob.vortex.com/inspections/ev-703-01.jpg",
            Observations: "Impacto leve sin daño a luces",
            IsCriticalEvidence: false
        );

        var evResult = await service.CreateDamageEvidenceAsync(1, inspResult.Value.Id, evCommand);

        evResult.IsSuccess.Should().BeTrue();
        evResult.Value.ComponentReference.Should().Be("Defensa Delantera Izquierda");

        var allEvidences = await service.GetDamageEvidencesByInspectionAsync(inspResult.Value.Id, 1);
        allEvidences.IsSuccess.Should().BeTrue();
        allEvidences.Value.Should().HaveCount(1);
    }

    [Fact]
    public async Task Service_GetDashboardSummary_ShouldComputeKpisCorrectly()
    {
        var (_, service, _) = CreateTestEnvironment(1);

        var inspCommand = new CreatePhysicalMechanicalInspectionCommand(
            InspectionFormatId: 1,
            UnitId: 104,
            UnitEconomicNumber: "TR-804",
            LicensePlate: "11-CC-9D",
            Trailer1Id: null,
            Trailer1Number: null,
            Trailer2Id: null,
            Trailer2Number: null,
            DollyId: null,
            DollyNumber: null,
            InspectorUserId: 5,
            InspectorName: "Ing. Perito",
            SctVerificationCenterNumber: "UV-01",
            CertificateNumber: "CERT-02",
            InspectionDateUtc: DateTime.UtcNow,
            OdometerKm: 120000,
            SctStickerNumber: "HOL-02",
            Observations: "Dashboard test",
            Items: null,
            Evidences: null
        );
        await service.CreateInspectionAsync(1, inspCommand);

        var summary = await service.GetDashboardSummaryAsync(1);

        summary.IsSuccess.Should().BeTrue();
        summary.Value.TotalInspectionsCount.Should().BeGreaterThanOrEqualTo(1);
        summary.Value.PassedCount.Should().BeGreaterThanOrEqualTo(1);
        summary.Value.SctCompliancePercentage.Should().Be(100m);
    }
}
