using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave14LegacyParityPart1Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave14Part1_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L2379ToL2433_CcpDocsUnitAttachmentsWorkersSavingsAndWorkshopReceivers_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var fOrder = new CustomerFreightOrder { CompanyId = CompanyOne, Folio = "PED-1401", OriginLocationName = "MTY", DestinationLocationName = "GDL", CreatedBy = "seed" };
        ctx.CustomerFreightOrders.Add(fOrder);
        var att = new DigitalAttachmentRecord { CompanyId = CompanyOne, EntityType = "UNIDAD", EntityId = "1", Folio = "DOC-14", DocumentTypeName = "POLIZA", FileName = "pol.pdf", ValidationStatus = "Pendiente", CreatedBy = "seed" };
        ctx.DigitalAttachmentRecords.Add(att);
        ctx.Employees.Add(new Employee(0, CompanyOne, "E-1401", "Mario", null, "Diaz", null, "DIAM880101AAA", "DIAM880101HMNLXX01", "MECANICO", "m@vortex.mx", "8110001111"));
        ctx.EmployeeSavingsAccounts.Add(new EmployeeSavingsAccount { CompanyId = CompanyOne, AccountNumber = "CA-1401", EmployeeId = 1, EmployeeFullName = "Mario Diaz", EmployeeRfc = "DIAM880101AAA", TotalAccumulatedSavings = 5000m, Status = "ACTIVA", CreatedBy = "seed" });
        var wo = new WorkOrder(CompanyOne, "OT-1401", "CORRECTIVO", 1, "U-14", 1, "Taller", 120000, "Ajuste", "Obs", "seed");
        ctx.WorkOrders.Add(wo);
        var reqPart = new WorkOrderPartRequisition { CompanyId = CompanyOne, WorkOrderId = 1, ProductPartId = 1, ProductCode = "P-14", PartDescription = "Balata", QuantityRequested = 2m, Status = "Pendiente", CreatedBy = "seed" };
        ctx.WorkOrderPartRequisitions.Add(reqPart);
        await ctx.SaveChangesAsync();

        var policy = Mock.Of<ITenantPolicyProvider>();
        var tenant = Mock.Of<ITenantContext>();

        // 1. FreightOrder CCP pending docs & Control Desk validation
        var foSvc = new FreightOrderService(ctx, policy);
        (await foSvc.ManagePendingOrderCcpDocumentWave14Async(CompanyOne, new ManagePendingOrderCcpDocWave14Request(CompanyOne, fOrder.Id, "ADD", "CCP_XML", "ccp14.xml", 450m, "TRAN850101AAA"))).IsSuccess.Should().BeTrue();
        (await ctx.CustomerFreightOrders.FirstAsync(x => x.Id == fOrder.Id)).EstimatedKm.Should().Be(450m);
        (await foSvc.ValidateControlDeskAttachmentWave14Async(CompanyOne, new ControlDeskAttachmentWave14Request(CompanyOne, att.Id, true, 3, "Legible"))).IsSuccess.Should().BeTrue();
        (await ctx.DigitalAttachmentRecords.FirstAsync(x => x.Id == att.Id)).ValidationStatus.Should().Be("Validado");

        // 2. Fleet unit attachment validity
        var flSvc = new FleetMasterService(ctx, policy, tenant, NullLogger<FleetMasterService>.Instance,
            Mock.Of<IValidator<CreateUnitRequest>>(), Mock.Of<IValidator<UpdateUnitRequest>>(),
            Mock.Of<IValidator<CreateCompanyRequest>>(), Mock.Of<IValidator<UpdateCompanyRequest>>());
        (await flSvc.UpdateUnitAttachmentValidityWave14Async(CompanyOne, new UpdateUnitAttachmentValidityWave14Request(CompanyOne, att.Id, DateTime.UtcNow.AddYears(1), "Vigente", "Renovada"))).IsSuccess.Should().BeTrue();

        // 3. Payroll workers lookup modes + EmployeeSavings workers lookup
        var paySvc = new PayrollService(ctx, policy, tenant,
            Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(), Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(), Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
            Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(), Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());
        (await paySvc.LookupWorkersByModeWave14Async(CompanyOne, "MANTENIMIENTO", null, "Mario")).Value.Should().ContainSingle(w => w.EmployeeNumber == "E-1401");

        var savSvc = new EmployeeSavingsService(ctx, policy,
            Mock.Of<IValidator<CreateSavingsFundCycleDto>>(), Mock.Of<IValidator<UpdateSavingsFundCycleDto>>(),
            Mock.Of<IValidator<EnrollEmployeeSavingsAccountDto>>(), Mock.Of<IValidator<UpdateEmployeeSavingsAccountDto>>(),
            Mock.Of<IValidator<CreateSavingsBeneficiaryDto>>(), Mock.Of<IValidator<CreateSavingsContributionDto>>(),
            Mock.Of<IValidator<RequestSavingsLoanDto>>(), Mock.Of<IValidator<AuthorizeSavingsLoanDto>>(),
            Mock.Of<IValidator<DisburseSavingsLoanDto>>(), Mock.Of<IValidator<RecordSavingsLoanPaymentDto>>());
        (await savSvc.LookupSavingsWorkersWave14Async(CompanyOne, "Mario")).Value.Should().ContainSingle(w => w.AccountNumber == "CA-1401");

        // 4. Workshop task worker assign/remove & requisition receiver assign/clear
        var wkSvc = new WorkshopService(ctx, policy, tenant,
            Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(), Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
            Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(), Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(), Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>(), null);
        (await wkSvc.AssignOrRemoveTaskWorkerWave14Async(CompanyOne, new AssignWorkshopTaskWorkerWave14Request(CompanyOne, wo.Id, 101, 5, "Mario Diaz"))).IsSuccess.Should().BeTrue();
        (await wkSvc.AssignOrRemoveTaskWorkerWave14Async(CompanyOne, new AssignWorkshopTaskWorkerWave14Request(CompanyOne, wo.Id, 101, 5, "Mario Diaz", true))).IsSuccess.Should().BeTrue();
        (await wkSvc.AssignOrClearRequisitionReceiverWave14Async(CompanyOne, new AssignRequisitionReceiverWave14Request(CompanyOne, reqPart.Id, "Juan Receptor"))).IsSuccess.Should().BeTrue();
        (await ctx.WorkOrderPartRequisitions.FirstAsync(r => r.Id == reqPart.Id)).DispatchedBy.Should().Be("Juan Receptor");
    }
}
