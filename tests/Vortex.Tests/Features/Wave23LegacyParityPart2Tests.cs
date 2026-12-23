using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave23LegacyParityPart2Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave23Part2_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L131ToL208_YardGateWorkshopEcmPayrollUniformsGovernanceAndFleetConcepts_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();

        var yardSvc = new YardManagementService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<YardManagementService>.Instance);
        (await yardSvc.SaveYardConfigOrGateAccessWave23Async(new YardConfigGateEntryExitWave23Request(CompanyOne, 1, "GATE_ENTRADA", "ECO-23")))
            .IsSuccess.Should().BeTrue();

        var woSvc = new WorkshopService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(),
            Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(),
            Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
            Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(),
            Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>());
        (await woSvc.RegisterEcmDieselOrWarehouseEntryWave23Async(new WorkshopEcmDieselWarehouseEntryWave23Request(CompanyOne, "ENTRADA_ALMACEN", "EA-23", 12m)))
            .IsSuccess.Should().BeTrue();

        var paySvc = new PayrollService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(),
            Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(),
            Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
            Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(),
            Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());
        (await paySvc.RegisterCafeteriaUniformOrSchoolConceptWave23Async(new PayrollCafeteriaUniformSchoolWave23Request(CompanyOne, 5, "UNIFORME", 450m)))
            .IsSuccess.Should().BeTrue();

        var govSvc = new CorporateGovernanceService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<CorporateGovernanceService>.Instance);
        (await govSvc.ManageIsoDeviceOrEquipmentCatalogWave23Async(new GovernanceIsoDeviceEquipmentStateWave23Request(CompanyOne, "ISO_JERARQUIA", "ISO-01", "Procedimiento")))
            .IsSuccess.Should().BeTrue();

        var aoSvc = new AssignmentOrderService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<AssignmentOrderService>.Instance);
        (await aoSvc.ManageTripConceptDollyOrUnitStatusWave23Async(new FleetTripConceptsDollyStatusWave23Request(CompanyOne, "DOLLY", "DOL-23", "Dolly 2 ejes")))
            .IsSuccess.Should().BeTrue();

        new TireEntryConditionDamageWave23RequestValidator()
            .Validate(new TireEntryConditionDamageWave23Request(CompanyOne, "DELETE", null, "C", "N")).IsValid.Should().BeFalse();
    }
}
