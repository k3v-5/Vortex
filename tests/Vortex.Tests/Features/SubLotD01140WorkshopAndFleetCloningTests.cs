using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01140WorkshopAndFleetCloningTests
{
    private static (VortexDbContext db, WorkshopService workshopService, FleetMasterService fleetService) CreateHarness()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"SubLotD01140WkspFleet_{Guid.NewGuid()}")
            .Options;

        var db = new VortexDbContext(options);
        var tenantCtxMock = new Mock<ITenantContext>();
        tenantCtxMock.Setup(c => c.CurrentCompanyId).Returns(1);
        tenantCtxMock.Setup(c => c.CurrentUser).Returns("test_admin");
        var tenantCtx = tenantCtxMock.Object;

        var workshopService = new WorkshopService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            tenantCtx,
            Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(),
            Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
            Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(),
            Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>(),
            Mock.Of<IValidator<UpdateWorkshopStandardTaskRequest>>());

        var fleetService = new FleetMasterService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            tenantCtx,
            NullLogger<FleetMasterService>.Instance,
            Mock.Of<IValidator<CreateUnitRequest>>(),
            Mock.Of<IValidator<UpdateUnitRequest>>(),
            Mock.Of<IValidator<CreateCompanyRequest>>(),
            Mock.Of<IValidator<UpdateCompanyRequest>>());

        return (db, workshopService, fleetService);
    }

    [Fact]
    public async Task L722_WorkshopCalendar_ShouldComputePreventiveColorsUpdateAndSoftDelete()
    {
        var (_, workshopService, _) = CreateHarness();
        var now = DateTime.UtcNow;
        var overdueDate = new DateTime(now.Year, now.Month, 1, 10, 0, 0, DateTimeKind.Utc).AddDays(-5);
        var futureDate = now.Date.AddDays(3).AddHours(9);

        var overdueAppt = await workshopService.SaveOrUpdateWorkshopCalendarAppointmentAsync(
            new SaveWorkshopCalendarAppointmentLegacyRequest(
                0, 1, 101, "TR-140", 5, "Taller Monterrey", overdueDate, 125000m, "Preventivo 10k", "planner"));
        overdueAppt.IsSuccess.Should().BeTrue();
        overdueAppt.Value.PreventiveAlertStatus.Should().Be("VENCIDA");
        overdueAppt.Value.CalendarColor.Should().Be("#dc2626");

        var futureAppt = await workshopService.SaveOrUpdateWorkshopCalendarAppointmentAsync(
            new SaveWorkshopCalendarAppointmentLegacyRequest(
                0, 1, 102, "TR-141", 5, "Taller Monterrey", futureDate, 98000m, "Frenos", "planner"));
        futureAppt.IsSuccess.Should().BeTrue();
        futureAppt.Value.PreventiveAlertStatus.Should().Be("EN_TIEMPO");
        futureAppt.Value.CalendarColor.Should().Be("#2563eb");

        // Edición modal abcCitasMtto
        var updated = await workshopService.SaveOrUpdateWorkshopCalendarAppointmentAsync(
            new SaveWorkshopCalendarAppointmentLegacyRequest(
                futureAppt.Value.Id, 1, 102, "TR-141", 7, "Taller Saltillo", futureDate.AddHours(2), 98200m, "Ajuste reprogramado", "supervisor"));
        updated.IsSuccess.Should().BeTrue();
        updated.Value.WorkshopName.Should().Be("Taller Saltillo");
        updated.Value.OdometerKm.Should().Be(98200m);

        var monthView = await workshopService.GetWorkshopCalendarMonthAsync(
            new WorkshopCalendarFilterLegacyRequest(1, futureDate.Year, futureDate.Month, "Saltillo"));
        monthView.IsSuccess.Should().BeTrue();
        monthView.Value.TotalMonthCount.Should().Be(1);
        monthView.Value.Days.Should().HaveCount(1);

        var deleted = await workshopService.DeleteWorkshopCalendarAppointmentAsync(
            new DeleteWorkshopCalendarAppointmentLegacyRequest(1, futureAppt.Value.Id, "admin"));
        deleted.IsSuccess.Should().BeTrue();

        var afterDelete = await workshopService.GetWorkshopCalendarAppointmentByIdAsync(1, futureAppt.Value.Id);
        afterDelete.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task L727_InteractiveChecklist_ShouldUpsertDraftAndCompleteWithSanitizedHtml()
    {
        var (db, workshopService, _) = CreateHarness();

        var tpl = await workshopService.SaveDynamicChecklistTemplateAsync(
            new SaveDynamicChecklistTemplateLegacyRequest(
                0, 1, "Inspección Pre-Viaje L727", "Formato operativo",
                "[{\"id\":\"c1\",\"type\":\"checkbox\",\"text\":\"Presión llantas OK\"}]", "designer"));
        tpl.IsSuccess.Should().BeTrue();

        var draft1 = await workshopService.SaveChecklistDraftProgressAsync(
            new SaveChecklistDraftProgressLegacyRequest(1, tpl.Value.Id, "[{\"id\":\"c1\",\"checked\":false}]", "tecnico1"));
        draft1.IsSuccess.Should().BeTrue();

        var draft2 = await workshopService.SaveChecklistDraftProgressAsync(
            new SaveChecklistDraftProgressLegacyRequest(1, tpl.Value.Id, "[{\"id\":\"c1\",\"checked\":true}]", "tecnico1"));
        draft2.IsSuccess.Should().BeTrue();
        draft2.Value.Id.Should().Be(draft1.Value.Id);

        var form = await workshopService.GetInteractiveChecklistForCompletionAsync(1, tpl.Value.Id);
        form.IsSuccess.Should().BeTrue();
        form.Value.DraftStatus.Should().Be("EN PROCESO");
        form.Value.DraftFormDataJson.Should().Contain("true");

        var completion = await workshopService.CompleteChecklistInteractiveAsync(
            new CompleteChecklistInteractiveLegacyRequest(
                1, tpl.Value.Id, "Checklist TR-140 <script>alert(1)</script>",
                "[{\"id\":\"c1\",\"type\":\"checkbox\",\"text\":\"Presión <xss>\",\"checked\":true}]",
                null, "inspector1"));
        completion.IsSuccess.Should().BeTrue();
        completion.Value.RenderedHtml.Should().Contain("&lt;script&gt;");
        completion.Value.RenderedHtml.Should().NotContain("<script>");

        var progressInDb = await db.DynamicChecklistProgressRecords.FirstAsync(x => x.Id == draft1.Value.Id);
        progressInDb.Status.Should().Be("COMPLETADO");
    }

    [Fact]
    public async Task L723_BatchCloneOrder_ShouldEnforceCompanyLimitAndRequireBookingContainerOnUpdate()
    {
        var (db, _, fleetService) = CreateHarness();

        var sourceOrder = new CustomerFreightOrder
        {
            CompanyId = 1,
            Folio = "PED-900",
            BookingReference = "BK-ORIG",
            CustomerId = 10,
            CustomerName = "ACERO NORTE SA",
            ScheduledLoadingDateUtc = DateTime.UtcNow.AddDays(1),
            EstimatedDeliveryDateUtc = DateTime.UtcNow.AddDays(3),
            ContainerNumber = "CONT-00",
            FreightRateAmount = 15000m,
            TotalAmount = 16800m,
            CreatedBy = "seed",
            Products = new List<FreightOrderItemProduct>
            {
                new() { Description = "Rollo Acero", Quantity = 2m, WeightKg = 20000m, CreatedBy = "seed" }
            },
            Charges = new List<FreightOrderCommercialCharge>
            {
                new() { ConceptCode = "FLT", ConceptDescription = "Flete Base", Subtotal = 15000m, TotalAmount = 16800m }
            }
        };
        db.CustomerFreightOrders.Add(sourceOrder);
        db.CompanyParameterSettings.Add(new CompanyParameterSetting
        {
            CompanyId = 1,
            ParameterKey = "CANTIDAD_PEDIDO_CLONAR",
            ParameterName = "Máximo Clonación Pedidos",
            ParameterValue = "3",
            CreatedBy = "seed"
        });
        await db.SaveChangesAsync();

        var header = await fleetService.GetOrderCloningHeaderAsync(1, sourceOrder.Id);
        header.IsSuccess.Should().BeTrue();
        header.Value.MaxCloneAllowed.Should().Be(3);

        var exceeded = await fleetService.BatchCloneFreightOrderAsync(
            new BatchCloneFreightOrderLegacyRequest(1, sourceOrder.Id, 4, "BK-NEW-01", "CONT", null, "op_log"));
        exceeded.IsSuccess.Should().BeFalse();
        exceeded.ErrorCode.Should().Be("CLONE_LIMIT_EXCEEDED");

        var cloned = await fleetService.BatchCloneFreightOrderAsync(
            new BatchCloneFreightOrderLegacyRequest(1, sourceOrder.Id, 2, "BK-NEW-01", "CONT", null, "op_log"));
        cloned.IsSuccess.Should().BeTrue();
        cloned.Value.Should().HaveCount(2);
        cloned.Value[0].Folio.Should().Be("PED-900-C01");
        cloned.Value[1].Folio.Should().Be("PED-900-C02");
        (await db.FreightOrderCloningLogs.CountAsync(l => l.SourceFreightOrderId == sourceOrder.Id)).Should().Be(2);

        var updated = await fleetService.UpdateClonedOrderBookingAndContainerAsync(
            new UpdateClonedOrderBookingContainerLegacyRequest(1, cloned.Value[0].Id, "BK-UPDATED", "MSCU1234567", "admin"));
        updated.IsSuccess.Should().BeTrue();
        updated.Value.BookingReference.Should().Be("BK-UPDATED");
        updated.Value.ContainerNumber.Should().Be("MSCU1234567");

        var search = await fleetService.SearchClonedOrdersAsync(
            new ClonedOrderSearchFilterLegacyRequest(1, sourceOrder.Id, "UPDATED", "MSCU"));
        search.IsSuccess.Should().BeTrue();
        search.Value.Should().ContainSingle(r => r.Id == cloned.Value[0].Id);
    }
}
