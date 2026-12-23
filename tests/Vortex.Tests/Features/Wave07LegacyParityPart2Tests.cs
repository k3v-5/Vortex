using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Dtos;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave07LegacyParityPart2Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave07Part2_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1460_L1470ToL1529_FleetFuelPayrollSavingsViaticosTrainingAndAgreements_ShouldEnforceRules()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        var unit = new Unit(0, "T-700", "VIN700", "PL700", "Kenworth", 2025, "TRACTO", CompanyOne);
        ctx.Units.Add(unit);
        var emp = new Employee(0, CompanyOne, "EMP-W7", "Jorge", null, "Mendez", "Lara", "MELJ850101AAA", "MELJ850101HDFNZL01", "OPERADOR", "jm@vortex.mx", "5552223344");
        emp.SetStatus("INACTIVO", "seed");
        ctx.Employees.Add(emp);
        var menuNode = new MenuNavigationNode { Code = "MOD-W7", TitleEs = "Modulo W7", RoutePath = "/w7", IsActive = false, CreatedBy = "seed" };
        ctx.MenuNavigationNodes.Add(menuNode);
        var adv = new TripAdvanceRequest { CompanyId = CompanyOne, AdvanceFolio = "VIA-W7", AssignmentOrderFolio = "BIT-W7", OperatorName = "Jorge", UnitEconomicNumber = "T-700", TotalRequestedAmount = 2000m, TotalDisbursedAmount = 2000m, Status = "AUTORIZADO", CreatedBy = "seed" };
        ctx.TripAdvanceRequests.Add(adv);
        var course = new TrainingCourse { CourseCode = "CUR-W7", CourseName = "Seguridad Vial", CreatedBy = "seed" };
        ctx.TrainingCourses.Add(course);
        ctx.CustomerCommercialAgreements.Add(new CustomerCommercialAgreement { CompanyId = CompanyOne, AgreementFolio = "CONV-W7", CustomerId = 1, CustomerName = "OEM Norte", AuthorizedBy = null, Status = "PENDIENTE", CreatedBy = "seed" });
        await ctx.SaveChangesAsync();

        var fleetSvc = new FleetMasterService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<FleetMasterService>.Instance, Mock.Of<IValidator<CreateUnitRequest>>(), Mock.Of<IValidator<UpdateUnitRequest>>(), Mock.Of<IValidator<CreateCompanyRequest>>(), Mock.Of<IValidator<UpdateCompanyRequest>>());
        var acl = await fleetSvc.UpsertOrCancelTollDisputeWave07Async(CompanyOne, new UpsertTollDisputeWave07Request(null, "IAVE-70", "Cobro duplicado", 320m));
        (await fleetSvc.UpsertOrCancelTollDisputeWave07Async(CompanyOne, new UpsertTollDisputeWave07Request(acl.Value!.AffectedId, "IAVE-70", "Cancelada", 320m, CancelDispute: true))).IsSuccess.Should().BeTrue();
        (await fleetSvc.AttachOrDeleteUnitDocumentWave07Async(CompanyOne, new AttachOrDeleteUnitDocWave07Request(null, unit.Id, "GARANTIA", "poliza.pdf", "/pol.pdf")))
            .Value!.Message.Should().Be("Archivo Cargado Correctamente");
        (await fleetSvc.AddLocalityPostalCodeWave07Async(CompanyOne, new AddLocalityPostalCodeWave07Request(1, "64000", 1, "Monterrey"))).IsSuccess.Should().BeTrue();
        (await fleetSvc.AddLocalityPostalCodeWave07Async(CompanyOne, new AddLocalityPostalCodeWave07Request(1, "64000", 1, "Monterrey"))).IsFailure.Should().BeTrue();
        (await fleetSvc.ToggleMenuReportModuleAccessWave07Async(CompanyOne, new ToggleMenuOrReportAccessWave07Request("MODULE", menuNode.Id, true))).IsSuccess.Should().BeTrue();
        (await fleetSvc.AssignOrDismountUnitTireWave07Async(CompanyOne, new AssignOrDismountTireWave07Request(10, "LL-10", unit.Id, "E1-IZQ", 14m))).IsSuccess.Should().BeTrue();
        (await fleetSvc.AssignOrDismountUnitTireWave07Async(CompanyOne, new AssignOrDismountTireWave07Request(10, "LL-10", unit.Id, "E1-IZQ", 14m, Dismount: true))).IsSuccess.Should().BeTrue();
        (await fleetSvc.ToggleUnitMaintenanceRelationWave07Async(CompanyOne, new ToggleUnitMaintenanceRelationWave07Request("GARANTIA", unit.Id, 1, "Motor"))).IsSuccess.Should().BeTrue();

        var fuelSvc = new FuelDieselService(ctx, Mock.Of<ITenantContext>(), Mock.Of<ITenantPolicyProvider>());
        var pv = await fuelSvc.GetOrModifyAgreementPreFuelVoucherWave07Async(CompanyOne, new AgreementPreFuelVoucherWave07Request(null, unit.Id, unit.EconomicNumber, emp.Id, emp.FullName, 300m, "Convenio"));
        (await fuelSvc.GetOrModifyAgreementPreFuelVoucherWave07Async(CompanyOne, new AgreementPreFuelVoucherWave07Request(pv.Value!.AffectedId, unit.Id, unit.EconomicNumber, emp.Id, emp.FullName, 0m, "", Delete: true))).IsSuccess.Should().BeTrue();

        var paySvc = new PayrollService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(), Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(), Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(), Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(), Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(), Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());
        (await paySvc.ReactivateWorkerWave07Async(CompanyOne, new ReactivateWorkerWave07Request(emp.Id))).IsSuccess.Should().BeTrue();

        var savSvc = new EmployeeSavingsService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<IValidator<CreateSavingsFundCycleDto>>(), Mock.Of<IValidator<UpdateSavingsFundCycleDto>>(), Mock.Of<IValidator<EnrollEmployeeSavingsAccountDto>>(), Mock.Of<IValidator<UpdateEmployeeSavingsAccountDto>>(), Mock.Of<IValidator<CreateSavingsBeneficiaryDto>>(), Mock.Of<IValidator<CreateSavingsContributionDto>>(), Mock.Of<IValidator<RequestSavingsLoanDto>>(), Mock.Of<IValidator<AuthorizeSavingsLoanDto>>(), Mock.Of<IValidator<DisburseSavingsLoanDto>>(), Mock.Of<IValidator<RecordSavingsLoanPaymentDto>>());
        (await savSvc.EnrollEmployeeToSavingsWave07Async(CompanyOne, new EnrollSavingsWorkerWave07Request(emp.Id, 1, 250m))).IsSuccess.Should().BeTrue();
        (await savSvc.EnrollEmployeeToSavingsWave07Async(CompanyOne, new EnrollSavingsWorkerWave07Request(emp.Id, 1, 250m))).IsFailure.Should().BeTrue();

        var tripSvc = new TripAdvanceService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<TripAdvanceService>.Instance);
        var exp = await tripSvc.ManageAdvanceMovementFileWave07Async(CompanyOne, new ManageAdvanceMovementFileWave07Request(null, adv.Id, "ATTACH_OR_ADD", "CASETA", 500m, "ticket.pdf"));
        (await tripSvc.GetTripAdvanceDetailsAndBitacoraWave07Async(CompanyOne, "BITACORA", adv.Id)).Value!.Should().HaveCount(1);
        (await tripSvc.ManageAdvanceMovementFileWave07Async(CompanyOne, new ManageAdvanceMovementFileWave07Request(exp.Value!.AffectedId, adv.Id, "REVIEW"))).IsSuccess.Should().BeTrue();
        (await tripSvc.ManageAdvanceMovementFileWave07Async(CompanyOne, new ManageAdvanceMovementFileWave07Request(exp.Value.AffectedId, adv.Id, "DELETE"))).IsSuccess.Should().BeTrue();

        var trSvc = new EmployeeTrainingService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<EmployeeTrainingService>.Instance);
        (await trSvc.AddCourseAttendeeWave07Async(CompanyOne, new AddCourseAttendeeWave07Request(course.Id, emp.Id))).IsSuccess.Should().BeTrue();
        (await trSvc.AddCourseAttendeeWave07Async(CompanyOne, new AddCourseAttendeeWave07Request(course.Id, emp.Id))).IsFailure.Should().BeTrue();

        var agSvc = new CommercialAgreementsPricingService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<CommercialAgreementsPricingService>.Instance);
        (await agSvc.GetPendingAgreementsToAuthorizeWave07Async(CompanyOne)).Value!.Should().HaveCount(1);
    }
}
