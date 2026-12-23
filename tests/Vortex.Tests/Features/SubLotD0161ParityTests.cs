using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0161ParityTests
{
    private static VortexDbContext CreateDb(string name) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options);

    private static ITenantContext CreateTenant(int companyId, string user = "AUDITOR_D0161")
    {
        var mock = new Mock<ITenantContext>();
        mock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        mock.Setup(t => t.CurrentUser).Returns(user);
        return mock.Object;
    }

    private static WorkshopExternalServicesService CreateWorkshopService(VortexDbContext db, int companyId) =>
        new(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            CreateTenant(companyId),
            NullLogger<WorkshopExternalServicesService>.Instance,
            Mock.Of<IValidator<CreateExternalRepairWorkOrderDto>>(),
            Mock.Of<IValidator<AuthorizeExternalWorkOrderDto>>(),
            Mock.Of<IValidator<CompleteExternalWorkOrderDto>>(),
            Mock.Of<IValidator<CreateShopBayAppointmentDto>>(),
            Mock.Of<IValidator<ConfirmShopBayAppointmentDto>>(),
            Mock.Of<IValidator<ReceiveUnitAtShopBayDto>>(),
            Mock.Of<IValidator<CreatePreventativeScheduleDto>>(),
            Mock.Of<IValidator<CreateMaintenanceTaskStandardDto>>(),
            Mock.Of<IValidator<CreateTaskRequiredSupplyDto>>());

    private static CorporateGovernanceService CreateGovService(VortexDbContext db, int companyId) =>
        new(db, Mock.Of<ITenantPolicyProvider>(), CreateTenant(companyId), NullLogger<CorporateGovernanceService>.Instance);

    [Fact]
    public async Task TaskActionSupplies_SaveHeaderListAndCancel_PreservesActionTaskAndTenantIsolation()
    {
        await using var db = CreateDb(nameof(TaskActionSupplies_SaveHeaderListAndCancel_PreservesActionTaskAndTenantIsolation));
        var task = new MaintenanceTaskStandard
        {
            CompanyId = 17,
            TaskCode = "MTTO-ACT-01",
            TaskName = "Cambio de Filtros Diésel",
            Description = "Paquete de afinación preventiva",
            StandardHours = 2,
            VehicleSystemCode = "MOTOR",
            IsActive = true
        };
        db.MaintenanceTaskStandards.Add(task);
        await db.SaveChangesAsync();

        var svc = CreateWorkshopService(db, 17);
        var save = await svc.SaveMaintenanceTaskActionSupplyLegacyAsync(
            17,
            new SaveMaintenanceTaskActionSupplyLegacyRequest(
                null, 17, task.Id, 901, "Grupo Motor Pesado", 502, "FIL-502",
                "Filtro Separador Agua", 3, 1, "PZA", 2m, true, "MECANICO_01"),
            "MECANICO_01");

        save.IsSuccess.Should().BeTrue();
        save.Value!.Message.Should().Be("Articulo Filtro Separador Agua Guardado");
        save.Value.Detail.ActionTaskId.Should().Be(901);

        var header = await svc.GetMaintenanceTaskActionSupplyHeaderLegacyAsync(17, task.Id, 901);
        header.IsSuccess.Should().BeTrue();
        header.Value!.TaskGroupName.Should().Be("Grupo Motor Pesado");
        header.Value.Supplies.Should().ContainSingle();

        var wrongTenantList = await svc.ListMaintenanceTaskActionSuppliesLegacyAsync(99, task.Id, 901);
        wrongTenantList.IsSuccess.Should().BeTrue();
        wrongTenantList.Value.Should().BeEmpty();

        var cancel = await svc.CancelMaintenanceTaskActionSupplyLegacyAsync(17, save.Value.Id, "MECANICO_01");
        cancel.IsSuccess.Should().BeTrue();
        cancel.Value.Should().Be($"El registro <b>{save.Value.Id}</b> fue Cancelado!.");

        var afterCancel = await svc.ListMaintenanceTaskActionSuppliesLegacyAsync(17, task.Id, 901);
        afterCancel.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task ContainerInventory_CatalogsSearchUpdateDateAttachmentsAndCancel_WorkEndToEnd()
    {
        await using var db = CreateDb(nameof(ContainerInventory_CatalogsSearchUpdateDateAttachmentsAndCancel_WorkEndToEnd));
        var svc = new EquipmentChecklistService(db, Mock.Of<ITenantPolicyProvider>());

        var catalogs = await svc.GetContainerLegacyCatalogsAsync(22);
        catalogs.IsSuccess.Should().BeTrue();
        catalogs.Value!.Sizes.Should().NotBeEmpty();
        catalogs.Value.TripTypes.Should().NotBeEmpty();
        catalogs.Value.SubStatuses.Should().NotBeEmpty();

        var save = await svc.SaveContainerLegacyAsync(
            22,
            new SaveContainerInventoryLegacyRequest(
                null, 22, "MSCU4819201", "40_HC", "MSC", null, "BUENO", false, null,
                "PATIO-B2", "AVAILABLE", "GUARDIA_1", 101, "TR-101", 102, "TR-102",
                500, "Cliente Demo", 501, "Sucursal Norte", "CP-8821", "IMPORTACION",
                "BK-9901", "SEAL-77", "MANZANILLO", "EN_PATIO", true, "40_HC", "PIES",
                "Contenedor refrigerado", DateTime.UtcNow.AddHours(-6), null, null, null, null, "USER_PATIO"),
            "USER_PATIO");

        save.IsSuccess.Should().BeTrue();
        save.Value!.Message.Should().Be("Registro almacenado correctamente");

        var dup = await svc.SaveContainerLegacyAsync(
            22,
            new SaveContainerInventoryLegacyRequest(
                null, 22, "mscu4819201", "40_HC", "MSC", null, "BUENO", false, null,
                null, null, null, null, null, null, null, null, null, null, null,
                null, null, null, null, null, null, false, null, null, null,
                null, null, null, null, null, "USER_PATIO"),
            "USER_PATIO");
        dup.IsSuccess.Should().BeFalse();

        var search = await svc.SearchContainersLegacyAsync(
            22,
            new SearchContainerInventoryLegacyRequest(
                "MSCU", null, null, 500, null, null, "CP-8821", "IMPORTACION", "BK-9901",
                "SEAL-77", null, null, "EN_PATIO", "PATIO-B2", true, "40_HC", null,
                null, null, null, null));
        search.IsSuccess.Should().BeTrue();
        search.Value.Should().ContainSingle();

        var newDate = new DateTime(2026, 11, 10, 8, 30, 0, DateTimeKind.Utc);
        var upd = await svc.UpdateContainerEntryDateLegacyAsync(22, save.Value.Id, new UpdateContainerEntryDateLegacyRequest(newDate, "SUP_1"), "SUP_1");
        upd.IsSuccess.Should().BeTrue();
        upd.Value!.EntryDateUtc.Should().Be(newDate);

        var attach = await svc.AddContainerAttachmentLegacyAsync(
            22, save.Value.Id,
            new AddContainerAttachmentLegacyRequest("eir_recepcion.pdf", "https://files.local/eir.pdf", "application/pdf", 12040, "USER_PATIO"),
            "USER_PATIO");
        attach.IsSuccess.Should().BeTrue();
        var listAtt = await svc.GetContainerAttachmentsLegacyAsync(22, save.Value.Id);
        listAtt.Value.Should().ContainSingle();

        var delAtt = await svc.DeleteContainerAttachmentLegacyAsync(22, save.Value.Id, attach.Value!.Id, "USER_PATIO");
        delAtt.IsSuccess.Should().BeTrue();
        (await svc.GetContainerAttachmentsLegacyAsync(22, save.Value.Id)).Value.Should().BeEmpty();

        var cancel = await svc.CancelContainerLegacyAsync(22, save.Value.Id, "USER_PATIO");
        cancel.IsSuccess.Should().BeTrue();
        cancel.Value.Should().Be($"El registro <b>{save.Value.Id}</b> fue Cancelado!.");
    }

    [Fact]
    public async Task RequisitionChecklistItems_CatalogsUppercaseSaveAndSoftDelete_MatchLegacyRules()
    {
        await using var db = CreateDb(nameof(RequisitionChecklistItems_CatalogsUppercaseSaveAndSoftDelete_MatchLegacyRules));
        var sec = new RequisitionChecklistSection
        {
            CompanyId = 31,
            SectionCode = "DOC_LEG",
            SectionName = "Documentos Legales",
            Order = 1,
            TargetWorkerCategory = "OPERADOR",
            IsMandatory = true,
            Status = "ACTIVO"
        };
        db.RequisitionChecklistSections.Add(sec);
        await db.SaveChangesAsync();

        var svc = CreateGovService(db, 31);
        var catalogs = await svc.GetChecklistItemCatalogsLegacyAsync(31);
        catalogs.IsSuccess.Should().BeTrue();
        catalogs.Value!.Sections.Should().ContainSingle();
        catalogs.Value.WorkerApplicabilities.Should().NotBeEmpty();

        var invalid = await svc.SaveChecklistItemLegacyAsync(
            31,
            new SaveRequisitionChecklistItemLegacyRequest(null, 31, sec.Id, catalogs.Value.WorkerApplicabilities[0].Id, null, "   ", null, 1, true, true, false, "RH_1"),
            "RH_1");
        invalid.IsSuccess.Should().BeFalse();
        invalid.Error.Should().Be("¡Error al agregar a Items! ");

        var workerTypeId = catalogs.Value.WorkerApplicabilities[0].Id;
        var save = await svc.SaveChecklistItemLegacyAsync(
            31,
            new SaveRequisitionChecklistItemLegacyRequest(null, 31, sec.Id, workerTypeId, "LIC_FED", "licencia federal vigente", "FEDERAL", 2, true, true, true, "RH_1"),
            "RH_1");

        save.IsSuccess.Should().BeTrue();
        save.Value!.Message.Should().Be($"¡Se agrego correctamente el elemento {save.Value.Id} a Items!");
        save.Value.Item.ConceptDescription.Should().Be("LICENCIA FEDERAL VIGENTE");
        save.Value.Item.ApplicabilityTypeId.Should().Be(workerTypeId);

        var loaded = await svc.GetChecklistItemLegacyByIdAsync(31, save.Value.Id);
        loaded.IsSuccess.Should().BeTrue();
        loaded.Value!.SectionName.Should().Be("Documentos Legales");

        var del = await svc.DeleteChecklistItemLegacyAsync(31, save.Value.Id, "RH_1");
        del.IsSuccess.Should().BeTrue();
        del.Value.Should().Be($"¡Se Eliminó el Item! {save.Value.Id}");
        (await svc.ListChecklistItemsLegacyAsync(31, sec.Id, workerTypeId)).Value.Should().BeEmpty();
    }

    [Fact]
    public async Task WeeklyKilometers_ValidatesInputsRejectsDuplicatesAndDeletesLogically()
    {
        await using var db = CreateDb(nameof(WeeklyKilometers_ValidatesInputsRejectsDuplicatesAndDeletesLogically));
        var svc = new CommercialChannelsExecutiveService(db, Mock.Of<ITenantPolicyProvider>(), CreateTenant(44));

        var weeks = await svc.GetWeeklyKilometerWeeksLegacyAsync(44, 2026);
        weeks.IsSuccess.Should().BeTrue();
        weeks.Value!.Count.Should().BeGreaterThanOrEqualTo(52);
        var w1 = weeks.Value[0];

        var missingKm = await svc.SaveWeeklyKilometerLegacyAsync(
            44, new SaveWeeklyKilometerLegacyRequest(null, 44, w1.Id, 0m, null, null, "OP_1"), "OP_1");
        missingKm.IsSuccess.Should().BeFalse();
        missingKm.Error.Should().Be("Favor de capturar los klómetros semanal");

        var missingWk = await svc.SaveWeeklyKilometerLegacyAsync(
            44, new SaveWeeklyKilometerLegacyRequest(null, 44, 0, 12500m, null, null, "OP_1"), "OP_1");
        missingWk.IsSuccess.Should().BeFalse();
        missingWk.Error.Should().Be("Favor de seleccionar la semana");

        var save = await svc.SaveWeeklyKilometerLegacyAsync(
            44, new SaveWeeklyKilometerLegacyRequest(null, 44, w1.Id, 18450m, "FLOTA", "CORREDOR NORTE", "OP_1"), "OP_1");
        save.IsSuccess.Should().BeTrue();
        save.Value!.Message.Should().Be("Registro guardado");

        var dup = await svc.SaveWeeklyKilometerLegacyAsync(
            44, new SaveWeeklyKilometerLegacyRequest(null, 44, w1.Id, 19000m, "FLOTA", "CORREDOR NORTE", "OP_1"), "OP_1");
        dup.IsSuccess.Should().BeFalse();
        dup.Error.Should().Be("No se puede registrar varias veces la misma semana");

        var editSame = await svc.SaveWeeklyKilometerLegacyAsync(
            44, new SaveWeeklyKilometerLegacyRequest(save.Value.Id, 44, w1.Id, 19200m, "FLOTA", "CORREDOR NORTE", "OP_1"), "OP_1");
        editSame.IsSuccess.Should().BeTrue();

        var filtered = await svc.ListWeeklyKilometersLegacyAsync(44, w1.StartDateUtc.AddDays(-1), w1.EndDateUtc.AddDays(1));
        filtered.Value.Should().ContainSingle(x => x.TotalTraveledKm == 19200m);

        var del = await svc.DeleteWeeklyKilometerLegacyAsync(44, save.Value.Id, "OP_1");
        del.IsSuccess.Should().BeTrue();
        del.Value.Should().Be("Registro eliminado");
        (await svc.ListWeeklyKilometersLegacyAsync(44, null, null)).Value.Should().BeEmpty();
    }

    [Fact]
    public async Task ProductKits_SaveHeaderAddItemsAndSoftDelete_UpdatesTotalCostAndMessages()
    {
        await using var db = CreateDb(nameof(ProductKits_SaveHeaderAddItemsAndSoftDelete_UpdatesTotalCostAndMessages));
        var svc = new IndustrialFormulasWarehouseService(db, Mock.Of<ITenantPolicyProvider>());

        var header = await svc.SaveProductKitHeaderLegacyAsync(
            55,
            new SaveProductKitHeaderLegacyRequest(null, 55, "KIT-AFIN-01", "Kit Afinación Mayor", "Incluye filtros y empaque", "ALM_1"),
            "ALM_1");
        header.IsSuccess.Should().BeTrue();
        header.Value!.Message.Should().Be($"El registro <b>{header.Value.Id}</b> fue Agregado!.");

        var item1 = await svc.SaveProductKitItemLegacyAsync(
            55,
            new SaveProductKitItemLegacyRequest(null, 55, header.Value.Id, 1001, "FLT-A", "Filtro Aceite", 2m, 1, "PZA", 250m, true, "ALM_1"),
            "ALM_1");
        var item2 = await svc.SaveProductKitItemLegacyAsync(
            55,
            new SaveProductKitItemLegacyRequest(null, 55, header.Value.Id, 1002, "EMP-B", "Empaque Cárter", 1m, 1, "PZA", 120m, false, "ALM_1"),
            "ALM_1");

        item1.IsSuccess.Should().BeTrue();
        item2.IsSuccess.Should().BeTrue();

        var kitLoaded = await svc.GetProductKitLegacyByIdAsync(55, header.Value.Id);
        kitLoaded.IsSuccess.Should().BeTrue();
        kitLoaded.Value!.EstimatedTotalCost.Should().Be(620m);
        kitLoaded.Value.Items.Should().HaveCount(2);

        var del = await svc.DeleteProductKitItemLegacyAsync(55, header.Value.Id, item2.Value!.Id, "ALM_1");
        del.IsSuccess.Should().BeTrue();
        del.Value.Should().Be("El Articulo fue Eliminado!.");

        var afterDel = await svc.GetProductKitLegacyByIdAsync(55, header.Value.Id);
        afterDel.Value!.Items.Should().ContainSingle(i => i.ProductCode == "FLT-A");
        afterDel.Value.EstimatedTotalCost.Should().Be(500m);
    }
}
