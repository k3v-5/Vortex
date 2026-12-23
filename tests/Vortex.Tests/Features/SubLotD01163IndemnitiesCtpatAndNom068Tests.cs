using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01163IndemnitiesCtpatAndNom068Tests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"D01163_BiFleet_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L862_And_L865_InsuranceIndemnitiesAndNom068_ShouldComputeNetAndOutOfService()
    {
        await using var db = CreateDbContext();
        var biSvc = new ExecutiveBiService(
            db, Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<IValidator<CreateKpiTargetRequest>>(),
            Mock.Of<IValidator<ResolveControlTowerAlertRequest>>(),
            NullLogger<ExecutiveBiService>.Instance);

        var badDeductible = await biSvc.UpsertInsuranceIndemnityRecoveryLegacyAsync(new UpsertInsuranceIndemnityRecoveryLegacyRequest(
            0, 1, 70, "Qualitas", "Robo Parcial", 10000m, 12000m, "SPEI-ERR", DateTime.UtcNow, "siniestros"));
        badDeductible.IsSuccess.Should().BeFalse();
        badDeductible.ErrorCode.Should().Be("DEDUCTIBLE_EXCEEDS_GROSS");

        var valid = await biSvc.UpsertInsuranceIndemnityRecoveryLegacyAsync(new UpsertInsuranceIndemnityRecoveryLegacyRequest(
            0, 1, 70, "Qualitas", "Colision Lateral", 85000m, 15000m, "SPEI-778899", DateTime.UtcNow, "siniestros"));
        valid.IsSuccess.Should().BeTrue();
        valid.Value!.NetRecoveredAmount.Should().Be(70000m);

        var summary = await biSvc.QueryInsuranceIndemnityRecoveriesLegacyAsync(1, carrierName: "Qualitas");
        summary.Value!.TotalNetRecoveredAmount.Should().Be(70000m);

        var rejectedNom = await biSvc.UpsertNom068InspectionLegacyAsync(new UpsertNom068PhysicalMechanicalInspectionLegacyRequest(
            0, 1, "NOM-91", "T-91", "J. LOPEZ", "ING. REYES", DateTime.UtcNow, "NOM068", "RECHAZADO", false, 440, "Fuga aire eje trasero", "inspector"));
        rejectedNom.IsSuccess.Should().BeTrue();
        rejectedNom.Value!.IsOutOfService.Should().BeTrue();

        var nomSummary = await biSvc.QueryNom068InspectionsLegacyAsync(1, onlyOutOfService: true);
        nomSummary.Value!.OutOfServiceCount.Should().Be(1);
    }

    [Fact]
    public async Task L864_CtpatInspection_ShouldDispatchSecurityAlertOnIncompletePointsOrTamperedSeal()
    {
        await using var db = CreateDbContext();
        var fleetSvc = new FleetMasterService(
            db, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<FleetMasterService>.Instance,
            new Vortex.Application.Features.FleetMaster.Validators.CreateUnitValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.UpdateUnitValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.CreateCompanyValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.UpdateCompanyValidator());

        var alertCase = await fleetSvc.UpsertCtpatSecurityInspectionLegacyAsync(new UpsertCtpatSecurityInspectionLegacyRequest(
            0, 1, "CTP-01", DateTime.UtcNow, "T-12", "R-12", "CAJA_53", "ISO-001", false, true, false, 16, "R. DIAZ", "SEG. PEREZ", "guard"));
        alertCase.IsSuccess.Should().BeTrue();
        alertCase.Value!.SecurityAlertDispatched.Should().BeTrue();
        alertCase.Value.Status.Should().Be("RECHAZADA_ALERTA");

        var passCase = await fleetSvc.UpsertCtpatSecurityInspectionLegacyAsync(new UpsertCtpatSecurityInspectionLegacyRequest(
            0, 1, "CTP-02", DateTime.UtcNow, "T-14", "R-14", "CAJA_53", "ISO-002", true, true, false, 17, "M. LUNA", "SEG. PEREZ", "guard"));
        passCase.Value!.SecurityAlertDispatched.Should().BeFalse();
        passCase.Value.Status.Should().Be("APROBADA_SEGURIDAD");
    }
}
