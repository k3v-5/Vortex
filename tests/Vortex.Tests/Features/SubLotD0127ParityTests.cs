using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.CostAccountingAndBudget.DTOs;
using Vortex.Application.Features.CostAccountingAndBudget.Validators;
using Vortex.Application.Features.FleetPreventiveMaintenance.Dtos;
using Vortex.Application.Features.FleetPreventiveMaintenance.Validators;
using Vortex.Application.Features.Governance.Dtos;
using Vortex.Application.Features.Governance.Validators;
using Vortex.Application.Features.IndustrialFormulasWarehouse.Dtos;
using Vortex.Application.Features.IndustrialFormulasWarehouse.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0127ParityTests
{
    private VortexDbContext CreateDbContext(string name)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    [Fact]
    public async Task AbcCentrosCosto_Should_EnforceTypeAndNameDuplicate_PaidCxpLocks_And_Delete()
    {
        using var db = CreateDbContext("D0127_CentrosCosto");
        var service = new CostAccountingAndBudgetService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            NullLogger<CostAccountingAndBudgetService>.Instance);

        var val = await new SaveLegacyCostCenterRequestValidator()
            .ValidateAsync(new SaveLegacyCostCenterRequest(0, string.Empty, null, string.Empty, null, null));
        val.IsValid.Should().BeFalse();

        var created = await service.SaveLegacyCostCenterAsync(
            2,
            new SaveLegacyCostCenterRequest(0, "Unidad", "CC-T100", "Tracto 100", "Operacion Centro", "admin"),
            "admin");
        created.IsSuccess.Should().BeTrue();
        created.Value.Message.Should().Be("Guardado exitosamente.");

        var dup = await service.SaveLegacyCostCenterAsync(
            2,
            new SaveLegacyCostCenterRequest(0, "Unidad", null, "Tracto 100", null, "admin"),
            "admin");
        dup.IsFailure.Should().BeTrue();
        dup.ErrorCode.Should().Be("-1");

        var apInvoice = new VendorPayableInvoice
        {
            CompanyId = 2,
            BeneficiaryId = 1,
            VendorRfc = "AAA010101AAA",
            VendorName = "Proveedor Combustible",
            InvoiceFolio = "F-999",
            TotalAmount = 5000m,
            PaidAmount = 5000m,
            Status = "PAID"
        };
        db.VendorPayableInvoices.Add(apInvoice);
        await db.SaveChangesAsync();

        db.VendorPayableSplitRecords.Add(new VendorPayableSplitRecord
        {
            CompanyId = 2,
            VendorPayableInvoiceId = apInvoice.Id,
            SplitSequence = 1,
            SplitAmount = 5000m,
            SplitDueDate = DateTime.UtcNow,
            CostCenterCode = "CC-T100"
        });
        await db.SaveChangesAsync();

        var updatePaidLock = await service.SaveLegacyCostCenterAsync(
            2,
            new SaveLegacyCostCenterRequest(created.Value.Id, "Departamento", "CC-T100", "Editado", null, "admin"),
            "admin");
        updatePaidLock.IsFailure.Should().BeTrue();
        updatePaidLock.ErrorCode.Should().Be("-2");
        updatePaidLock.Error.Should().Be("El centro de costo está relacionado a una CXP pagada.");

        var deleteCxpLock = await service.DeleteLegacyCostCenterAsync(2, created.Value.Id, "admin");
        deleteCxpLock.IsFailure.Should().BeTrue();
        deleteCxpLock.ErrorCode.Should().Be("-1");

        var simple = await service.SaveSimpleCostCenterAsync(
            2,
            new SaveLegacySimpleCostCenterRequest(0, "CC-SIMPLE", "Patio Guadalajara", "admin"),
            "admin");
        simple.IsSuccess.Should().BeTrue();
        simple.Value.Message.Should().Be("Se guardó correctamente.");

        var simpleDeleted = await service.DeleteSimpleCostCenterAsync(2, simple.Value.Id, "admin");
        simpleDeleted.IsSuccess.Should().BeTrue();
        simpleDeleted.Value.Should().Be("Se eliminó correctamente.");
    }

    [Fact]
    public async Task AbcCGI_Should_SaveUpdateAndSoftDeleteWarrantyCard()
    {
        using var db = CreateDbContext("D0127_Cgi");
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<IIndustrialFormulasWarehousePolicy>(It.IsAny<int>()))
            .Returns(new DefaultIndustrialFormulasWarehousePolicy());

        var service = new IndustrialFormulasWarehouseService(db, pp.Object);

        var created = await service.SaveLegacyCgiCardAsync(
            3,
            new SaveLegacyWarrantyCardCgiRequest(0, "CGI-2026-009", null, "01/11/2026", "Garantía inicial", "Cummins", 10, "REF-10", "Inyector"),
            "almacen_usr");
        created.IsSuccess.Should().BeTrue();
        created.Value.Message.Should().Be("Se ha guardado la tarjeta correctamente.");
        created.Value.ActivationDate.Should().Be(new DateTime(2026, 11, 1));

        var updated = await service.SaveLegacyCgiCardAsync(
            3,
            new SaveLegacyWarrantyCardCgiRequest(created.Value.Id, "cgi-2026-009-edit", null, "10/11/2026", "Garantía extendida", null, null, null, null),
            "almacen_usr");
        updated.IsSuccess.Should().BeTrue();
        updated.Value.CardNumber.Should().Be("CGI-2026-009-EDIT");
        updated.Value.Comments.Should().Be("Garantía extendida");

        var deleted = await service.DeleteLegacyCgiCardAsync(3, created.Value.Id, "almacen_usr");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Inventario Eliminado.");
    }

    [Fact]
    public async Task AbcChkListDocumentacionReqPersonal_Should_SaveItemStatesComputeProgressAndDelete()
    {
        using var db = CreateDbContext("D0127_ReqChecklist");
        db.PersonnelRequisitions.Add(new PersonnelRequisition
        {
            CompanyId = 4,
            Folio = "REQ-2026-0001",
            DepartmentId = 1,
            JobPositionId = 1,
            BaseId = 1,
            DirectBossName = "Jefe Operaciones",
            RequestedByName = "RH Coordinacion"
        });
        await db.SaveChangesAsync();

        var reqId = (await db.PersonnelRequisitions.FirstAsync()).Id;
        var tenant = new Mock<ITenantContext>();
        tenant.Setup(t => t.CurrentCompanyId).Returns(4);
        tenant.Setup(t => t.CurrentUser).Returns("rh_user");

        var service = new CorporateGovernanceService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            tenant.Object,
            NullLogger<CorporateGovernanceService>.Instance);

        var val = await new SaveRequisitionDocumentationChecklistRequestValidator()
            .ValidateAsync(new SaveRequisitionDocumentationChecklistRequest(0, 12, "Operador Prueba", null, new List<RequisitionChecklistDetailStateDto>()));
        val.IsValid.Should().BeFalse();

        var saved = await service.SaveRequisitionDocumentationChecklistAsync(
            new SaveRequisitionDocumentationChecklistRequest(
                reqId,
                12,
                "Operador Prueba",
                null,
                new List<RequisitionChecklistDetailStateDto>
                {
                    new(1, 101, true),
                    new(1, 102, false)
                }),
            "rh_user");
        saved.IsSuccess.Should().BeTrue();
        saved.Value.ProgressPercent.Should().Be(50.00m);
        saved.Value.Message.Should().Be("Registro guardado.");

        var loaded = await service.GetRequisitionDocumentationChecklistAsync(reqId);
        loaded.IsSuccess.Should().BeTrue();
        loaded.Value.ProgressPercent.Should().Be(50.00m);

        var deleted = await service.DeleteRequisitionDocumentationChecklistAsync(reqId, "rh_user");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("¡Requisicion de Personal eliminada correctamente!..");
    }

    [Fact]
    public async Task AbcCitasMtto_Should_LoadAndUpdateWorkshopScheduleWithUppercaseRemarks()
    {
        using var db = CreateDbContext("D0127_CitasMtto");
        var appt = new PreventiveWorkshopAppointment
        {
            CompanyId = 5,
            AppointmentFolio = "CITA-500",
            VehicleId = 77,
            EconomicNumber = "TR-077",
            PlanId = 1,
            WorkshopFacilityName = "Taller Sur",
            ScheduledStartUtc = new DateTime(2026, 11, 12, 9, 0, 0, DateTimeKind.Utc),
            ScheduledEndUtc = new DateTime(2026, 11, 12, 12, 0, 0, DateTimeKind.Utc),
            AppointmentStatus = "SCHEDULED"
        };
        db.PreventiveWorkshopAppointments.Add(appt);
        await db.SaveChangesAsync();

        var service = new FleetPreventiveMaintenanceService(db, new Mock<ITenantPolicyProvider>().Object);

        var fetched = await service.GetWorkshopAppointmentByIdAsync(appt.Id, 5);
        fetched.IsSuccess.Should().BeTrue();
        fetched.Value.ScheduledTimeHHmm.Should().Be("09:00");

        var updated = await service.UpdateWorkshopAppointmentScheduleAsync(
            5,
            new UpdateWorkshopAppointmentScheduleRequest(appt.Id, "Taller Monterrey Central", null, "15/11/2026", "14:30", "cambio de aceite y filtros", "mtto_coord"),
            "mtto_coord");
        updated.IsSuccess.Should().BeTrue();
        updated.Value.ScheduledStartUtc.Should().Be(new DateTime(2026, 11, 15, 14, 30, 0));
        updated.Value.ScheduledTimeHHmm.Should().Be("14:30");
        updated.Value.Remarks.Should().Be("CAMBIO DE ACEITE Y FILTROS");
        updated.Value.Message.Should().Be($"El registro {appt.Id} fue actualizado!.");
    }
}
