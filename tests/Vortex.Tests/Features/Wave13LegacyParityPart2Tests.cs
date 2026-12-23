using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.AutomatedReportsBi.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave13LegacyParityPart2Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave13Part2_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L2229ToL2378_WarehousePayrollSavingsReportsTelephonyAndServiceDesk_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        ctx.WarehouseStockItems.Add(new WarehouseStockItem
        {
            CompanyId = CompanyOne,
            WarehouseStoreId = 1,
            ProductCode = "FIL-13",
            Description = "Filtro Aceite",
            CurrentPhysicalStock = 10m,
            AvailableStock = 10m,
            AverageUnitCost = 150m,
            CreatedBy = "seed"
        });
        ctx.Employees.Add(new Employee(0, CompanyOne, "E-1301", "Ana", null, "Ruiz", null, "RUIA900101AAA", "RUIA900101MNLXX01", "OPERADOR", "ana@vortex.mx", "8111112222"));
        ctx.Employees.Add(new Employee(0, CompanyOne, "E-1302", "Luis", null, "Mora", null, "BAD", "SHORT", "OPERADOR", "luis@vortex.mx", "8111113333"));
        ctx.SavingsLoans.Add(new SavingsLoan { CompanyId = CompanyOne, LoanFolio = "PR-1301", SavingsAccountId = 1, EmployeeId = 1, EmployeeFullName = "Ana Ruiz", PrincipalAmount = 2000m, TotalAmountPayable = 2200m, LoanType = "ORDINARIO", CreatedBy = "seed" });
        var rep = new GenericReportDefinition { CompanyId = CompanyOne, Name = "RPT-13", ReportTitle = "Salidas", ProcedureName = "usp_Salidas", Status = "DISPONIBLE", CreatedBy = "seed" };
        ctx.GenericReportDefinitions.Add(rep);
        ctx.BeneficiaryMasters.Add(new BeneficiaryMaster { CompanyId = CompanyOne, BeneficiaryCode = "C-13", LegalName = "Cliente Timbrado SA", TaxId = "CTI850101AAA", IsCustomer = true, CreatedBy = "seed" });
        var dev = new MobileTelephonyDevice { CompanyId = CompanyOne, Brand = "Samsung", Model = "A55", Imei = "351111111111113", Status = "DISPONIBLE", CreatedBy = "seed" };
        var acc = new MobileTelephonyAccessory { CompanyId = CompanyOne, AccessoryType = "CARGADOR", Brand = "Samsung", SerialNumber = "ACC-13", Status = "DISPONIBLE", CreatedBy = "seed" };
        var asg = new MobileTelephonyAssignment { CompanyId = CompanyOne, AssignmentFolio = "TEL-13", EmployeeId = 1, EmployeeFullName = "Ana Ruiz", Status = "ACTIVA", CreatedBy = "seed" };
        ctx.MobileTelephonyDevices.Add(dev);
        ctx.MobileTelephonyAccessories.Add(acc);
        ctx.MobileTelephonyAssignments.Add(asg);
        var ticket = new ServiceDeskTicket { CompanyId = CompanyOne, TicketFolio = "TK-1301", Title = "Impresora", Description = "Sin red", RequesterUserName = "ana", RequesterDepartment = "OP", SlaDueAtUtc = now.AddHours(8), CreatedBy = "seed" };
        ctx.ServiceDeskTickets.Add(ticket);
        await ctx.SaveChangesAsync();

        var policy = Mock.Of<ITenantPolicyProvider>();
        var tenant = Mock.Of<ITenantContext>();

        // 1. Warehouse serial outbound & container attachments
        var whSvc = new WarehouseInventoryService(ctx, policy);
        var outRes = await whSvc.RegisterTempSerialOutboundWave13Async(CompanyOne, new SerialOutboundTempWave13Request(CompanyOne, 1, "FIL-13", "TOK-13", new List<string> { "SN1", "SN2" }));
        outRes.IsSuccess.Should().BeTrue();
        (await ctx.WarehouseStockItems.FirstAsync()).CurrentPhysicalStock.Should().Be(8m);
        (await whSvc.AttachContainerDocumentWave13Async(CompanyOne, new RegisterTypedAttachmentWave13Request(CompanyOne, 55, "EIR", "eir.pdf"))).IsSuccess.Should().BeTrue();

        // 2. Payroll stamping minimums + beneficiary doc; Savings loan pick
        var paySvc = new PayrollService(ctx, policy, tenant,
            Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(), Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(), Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
            Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(), Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());
        var workers = (await paySvc.GetWorkerStampingRequirementsWave13Async(CompanyOne)).Value!;
        workers.Should().Contain(w => w.EmployeeNumber == "E-1302" && !w.MeetsStampingMinimum && w.MissingFields.Contains("RFC"));
        (await paySvc.AttachBeneficiaryDocumentWave13Async(CompanyOne, new RegisterTypedAttachmentWave13Request(CompanyOne, 1, "CSF", "csf.pdf"))).IsSuccess.Should().BeTrue();

        var savSvc = new EmployeeSavingsService(ctx, policy,
            Mock.Of<IValidator<CreateSavingsFundCycleDto>>(), Mock.Of<IValidator<UpdateSavingsFundCycleDto>>(),
            Mock.Of<IValidator<EnrollEmployeeSavingsAccountDto>>(), Mock.Of<IValidator<UpdateEmployeeSavingsAccountDto>>(),
            Mock.Of<IValidator<CreateSavingsBeneficiaryDto>>(), Mock.Of<IValidator<CreateSavingsContributionDto>>(),
            Mock.Of<IValidator<RequestSavingsLoanDto>>(), Mock.Of<IValidator<AuthorizeSavingsLoanDto>>(),
            Mock.Of<IValidator<DisburseSavingsLoanDto>>(), Mock.Of<IValidator<RecordSavingsLoanPaymentDto>>());
        (await savSvc.GetWorkerSavingsLoanRequestsWave13Async(CompanyOne, "Ana")).Value.Should().ContainSingle(l => l.LoanFolio == "PR-1301");

        // 3. Reports assign/unassign + Client stamping requirements
        var rptSvc = new AutomatedReportsBiService(ctx, policy, tenant, NullLogger<AutomatedReportsBiService>.Instance,
            Mock.Of<IValidator<CreateAutomatedReportScheduleRequest>>(), Mock.Of<IValidator<EnqueueAsyncReportRequest>>(),
            Mock.Of<IValidator<CreateGraphicDashboardGroupRequest>>(), Mock.Of<IValidator<CreateGraphicDashboardItemRequest>>(),
            Mock.Of<IValidator<CreateAnalyticsMetricRequest>>(), Mock.Of<IValidator<QueueNotificationMessageRequest>>(),
            Mock.Of<IValidator<ExecuteBiInsightQueryRequest>>());
        (await rptSvc.ManageUserReportAssignmentWave13Async(CompanyOne, new ManageUserReportAssignmentWave13Request(CompanyOne, rep.Id, "ana", true))).Value
            .Should().ContainSingle(r => r.ReportDefinitionId == rep.Id && r.IsAssigned);
        (await rptSvc.GetClientStampingRequirementsWave13Async(CompanyOne, "Cliente")).Value.Should().ContainSingle(c => c.MeetsStampingMinimum);

        // 4. Mobile telephony lookup & accessories assignment + ServiceDesk comment/close
        var telSvc = new MobileTelephonyService(ctx, tenant, policy, NullLogger<MobileTelephonyService>.Instance);
        (await telSvc.LookupTelephonyCatalogWave13Async(CompanyOne, "EQUIPOS", "A55")).Value.Should().ContainSingle();
        (await telSvc.AssignAccessoriesToTelephonyWave13Async(CompanyOne, new AssignTelephonyAccessoriesWave13Request(CompanyOne, asg.Id, new List<int> { acc.Id }))).Value.Should().Be(1);

        var sdSvc = new ServiceDeskService(ctx, policy);
        (await sdSvc.MonitorOrCommentTicketWave13Async(CompanyOne, new TicketMonitorOrCloseWave13Request(CompanyOne, ticket.Id, "COMMENT", "Seguimiento", null))).IsSuccess.Should().BeTrue();
        var closed = await sdSvc.MonitorOrCommentTicketWave13Async(CompanyOne, new TicketMonitorOrCloseWave13Request(CompanyOne, ticket.Id, "CLOSE", "Resuelto", 5));
        closed.Value!.Status.Should().Be("Cerrado");
        closed.Value.RatingScore.Should().Be(5);
    }
}
