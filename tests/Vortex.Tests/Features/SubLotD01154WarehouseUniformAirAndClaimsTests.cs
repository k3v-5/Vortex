using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01154WarehouseUniformAirAndClaimsTests
{
    private static VortexDbContext CreateDb()
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"VortexD01154WhAir_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(opts);
    }

    private static CorporateGovernanceService CreateGovService(VortexDbContext db, int companyId = 1)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        return new CorporateGovernanceService(db, policyMock.Object, tenantMock.Object, NullLogger<CorporateGovernanceService>.Instance);
    }

    private static WorkshopService CreateWorkshopService(VortexDbContext db, int companyId = 1)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        return new WorkshopService(
            db, policyMock.Object, tenantMock.Object,
            new Mock<IValidator<CreateMaintenanceRoutinePlanRequest>>().Object,
            new Mock<IValidator<CreateWorkshopStandardTaskRequest>>().Object,
            new Mock<IValidator<CreateWorkshopAppointmentRequest>>().Object,
            new Mock<IValidator<CreateExternalWorkshopOrderRequest>>().Object,
            new Mock<IValidator<AuthorizeExternalWorkshopOrderRequest>>().Object,
            new Mock<IValidator<StartWorkshopTaskTimeLogRequest>>().Object);
    }

    private static ExecutiveBiService CreateExecService(VortexDbContext db)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        return new ExecutiveBiService(
            db, policyMock.Object,
            new Mock<IValidator<CreateKpiTargetRequest>>().Object,
            new Mock<IValidator<ResolveControlTowerAlertRequest>>().Object,
            NullLogger<ExecutiveBiService>.Instance);
    }

    [Fact]
    public async Task L808AndL809_WarehouseReturnsAndUniformTermination_ShouldValidateAvailableQtyRestoreOnDeleteAndComputePayrollDeduction()
    {
        using var db = CreateDb();
        var svc = CreateGovService(db);

        var entry = await svc.UpsertWarehouseEntryPendingReturnLegacyAsync(new UpsertWarehouseEntryPendingReturnLegacyRequest(
            1, 9001, 5001, "VTX180101AAA", "REFACCIONES INDUSTRIALES", "FLT-100", "FILTRO ACEITE",
            DateTime.UtcNow.AddDays(-1), 10m, 250m, "admin"));
        entry.IsSuccess.Should().BeTrue();

        var overQty = await svc.SubmitWarehouseSupplierReturnLegacyAsync(new SubmitWarehouseSupplierReturnLegacyRequest(
            1, 300, 5000m, "Pieza incorrecta", DateTime.UtcNow,
            [new WarehouseSupplierReturnLineLegacyDto(entry.Value!.Id, 12m, 250m)], "admin"));
        overQty.IsFailure.Should().BeTrue();

        var validRet = await svc.SubmitWarehouseSupplierReturnLegacyAsync(new SubmitWarehouseSupplierReturnLegacyRequest(
            1, 300, 5000m, "Pieza dañada en recepción", DateTime.UtcNow,
            [new WarehouseSupplierReturnLineLegacyDto(entry.Value.Id, 4m, 250m)], "admin"));
        validRet.IsSuccess.Should().BeTrue();
        validRet.Value!.TotalReturnedAmount.Should().Be(1000m);
        validRet.Value.RemainingCreditNoteBalance.Should().Be(4000m);

        var retId = validRet.Value.Returns[0].Id;
        var deleted = await svc.DeleteWarehouseSupplierReturnLegacyAsync(1, retId, "admin");
        deleted.IsSuccess.Should().BeTrue();

        var entriesAfter = await svc.ListEligibleWarehouseEntriesForReturnLegacyAsync(1, entryFolio: 9001);
        entriesAfter.Value![0].AvailableQuantity.Should().Be(10m);

        var uniform = await svc.UpsertEmployeeUniformTerminationReturnLegacyAsync(new UpsertEmployeeUniformTerminationReturnLegacyRequest(
            1, "EMP-55", "LUIS TORRES", DateTime.UtcNow, "CH-01", "CHALECO SEGURIDAD",
            3, 1, 350m, true, "admin"));
        uniform.IsSuccess.Should().BeTrue();
        uniform.Value!.MissingQuantity.Should().Be(2);
        uniform.Value.PayrollDeductionAmount.Should().Be(700m);
        uniform.Value.ReturnStatus.Should().Be("DESCUENTO_NOMINA");
    }

    [Fact]
    public async Task L810AndL811_AirLeakDiagnosticsAndAdjusterDictamen_ShouldFlagCriticalAndComputeNetExposure()
    {
        using var db = CreateDb();
        var workshop = CreateWorkshopService(db);
        var exec = CreateExecService(db);

        var leak = await workshop.UpsertPneumaticAirLeakDiagnosticLegacyAsync(new UpsertPneumaticAirLeakDiagnosticLegacyRequest(
            1, "FUGA-810", "U-900", "REMOLQUE_FRENOS", "VALVULA RELAY TRASERA",
            95m, 80m, 6.2m, "DETECTADA", "OT-770", DateTime.UtcNow, "admin"));
        leak.IsSuccess.Should().BeTrue();
        leak.Value!.Severity.Should().Be("CRITICA");
        leak.Value.RequiresOutOfService.Should().BeTrue();

        var claim = await exec.UpsertInsuranceAdjusterDictamenLegacyAsync(new UpsertInsuranceAdjusterDictamenLegacyRequest(
            1, "SIN-811", "BIT-441", "U-900", "CARLOS RUIZ", "AJUSTADOR LOPEZ",
            "QUALITAS", "POL-998877", DateTime.UtcNow.AddDays(-3), DateTime.UtcNow,
            "TERCERO_RESPONSABLE", 48000m, 5000m, 30000m, "EN_DICTAMEN", "Pendiente pago tercero", "admin"));
        claim.IsSuccess.Should().BeTrue();
        claim.Value!.NetExposureAmount.Should().Be(18000m);
    }
}
