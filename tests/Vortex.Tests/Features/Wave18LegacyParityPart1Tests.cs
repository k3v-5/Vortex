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
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave18LegacyParityPart1Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave18Part1_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1392ToL1422_ReopenTripImssSuaWorkshopKioskCxpQrAndTicket_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var closedStart = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var closedEnd = new DateTime(2026, 1, 31, 23, 59, 59, DateTimeKind.Utc);
        ctx.AccountingPeriods.Add(new AccountingPeriod
        {
            CompanyId = CompanyOne,
            FiscalYear = 2026,
            PeriodNumber = 1,
            StartDateUtc = closedStart,
            EndDateUtc = closedEnd,
            Status = "CERRADO",
            CreatedBy = "seed"
        });
        var trip = new TripLog
        {
            CompanyId = CompanyOne,
            AssignmentOrderId = 1,
            AssignmentOrderFolio = "BIT-18",
            Origin = "MTY",
            Destination = "GDL",
            ScheduledDepartureUtc = new DateTime(2026, 2, 10, 0, 0, 0, DateTimeKind.Utc),
            ScheduledArrivalUtc = new DateTime(2026, 2, 11, 0, 0, 0, DateTimeKind.Utc),
            CurrentStatus = OperationalTripStatus.FINALIZADO
        };
        ctx.TripLogs.Add(trip);
        var wo = new WorkOrder(CompanyOne, "OS-W18-1", "CORRECTIVO", 1, "ECO-1", 1, "TALLER", 1000, "Falla", null, "seed");
        ctx.WorkOrders.Add(wo);
        var po = new PurchaseOrder(CompanyOne, "OC-W18-1", 1, "Prov", 1, "Solicitante", 1, "Alm", "MTY", "MXN", null, "seed");
        ctx.PurchaseOrders.Add(po);
        await ctx.SaveChangesAsync();

        var aoSvc = new AssignmentOrderService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<AssignmentOrderService>.Instance);
        (await aoSvc.ReopenTripOrEditDatesWave18Async(new ReopenTripOrEditDatesWave18Request(CompanyOne, trip.Id, true, new DateTime(2026, 2, 12, 0, 0, 0, DateTimeKind.Utc), null)))
            .Error.Should().Contain("El viaje ha sido facturado");
        (await aoSvc.ReopenTripOrEditDatesWave18Async(new ReopenTripOrEditDatesWave18Request(CompanyOne, trip.Id, false, new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc), null)))
            .Error.Should().Contain("periodo cerrado");
        var reopened = await aoSvc.ReopenTripOrEditDatesWave18Async(new ReopenTripOrEditDatesWave18Request(CompanyOne, trip.Id, false, new DateTime(2026, 2, 15, 0, 0, 0, DateTimeKind.Utc), null, "Operador Nuevo"));
        reopened.IsSuccess.Should().BeTrue();
        reopened.Value.Should().Be("El viaje ha sido abierto exitosamente");

        var payrollSvc = new PayrollService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(),
            Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(),
            Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
            Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(),
            Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());
        var imssRes = await payrollSvc.RegisterImssSuaMovementWave18Async(new ImssSuaMovementWave18Request(CompanyOne, 7, "Juan Perez", "08", "12345678901", 450m));
        imssRes.IsSuccess.Should().BeTrue();

        var woSvc = new WorkshopService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(),
            Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(),
            Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
            Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(),
            Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>());
        (await woSvc.AddWorkshopKioskTaskOrKitWave18Async(new WorkshopKioskTaskKitWave18Request(CompanyOne, wo.Id, 1, null, 5m, "Kit")))
            .Error.Should().Be("La cantidad no debe estar vacia.");
        (await woSvc.AddWorkshopKioskTaskOrKitWave18Async(new WorkshopKioskTaskKitWave18Request(CompanyOne, wo.Id, 1, 8m, 5m, "Kit")))
            .Error.Should().Be("La cantidad debe ser menor o igual a la existencia.");
        (await woSvc.AddWorkshopKioskTaskOrKitWave18Async(new WorkshopKioskTaskKitWave18Request(CompanyOne, wo.Id, 1, 2m, 5m, "Kit Frenos")))
            .IsSuccess.Should().BeTrue();
        (await woSvc.ReconcileWorkshopInvoiceOrCxpWave18Async(new WorkshopInvoiceCxpReconcileWave18Request(CompanyOne, wo.Id, null, false)))
            .Error.Should().Be("Debe seleccionar primero un factura.");
        (await woSvc.ReconcileWorkshopInvoiceOrCxpWave18Async(new WorkshopInvoiceCxpReconcileWave18Request(CompanyOne, wo.Id, null, true)))
            .Error.Should().Be("Debe Seleccionar un registro a eliminar!.");
        (await woSvc.ReconcileWorkshopInvoiceOrCxpWave18Async(new WorkshopInvoiceCxpReconcileWave18Request(CompanyOne, wo.Id, 99, false)))
            .IsSuccess.Should().BeTrue();
        (await woSvc.RegisterWorkshopPurchaseOrderDispatchWave18Async(CompanyOne, po.Id, "EMAIL", "compras@vortex.test"))
            .IsSuccess.Should().BeTrue();

        var sdSvc = new ServiceDeskService(ctx, Mock.Of<ITenantPolicyProvider>());
        var tktRes = await sdSvc.QuickCreateTicketAndAlertWave18Async(new QuickCreateTicketWave18Request(CompanyOne, "Falla impresora", "No imprime QR"));
        tktRes.IsSuccess.Should().BeTrue();
        tktRes.Value.Should().StartWith("Ticket Enviado");

        new QuickCreateTicketWave18RequestValidator().Validate(new QuickCreateTicketWave18Request(0, "", "")).IsValid.Should().BeFalse();
    }
}
