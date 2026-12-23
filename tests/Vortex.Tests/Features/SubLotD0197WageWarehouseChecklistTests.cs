using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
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

public class SubLotD0197WageWarehouseChecklistTests
{
    private static VortexDbContext CreateDb(string name)
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(opts);
    }

    [Fact]
    public async Task AbcSalarioMinimoV2_Should_ListWorkRiskClasses_PersistUmaUmiProfessional_Update_AndSoftDelete()
    {
        using var db = CreateDb("D0197_MinWageV2");
        db.WorkRiskClassCatalogs.AddRange(
            new WorkRiskClassCatalog { CompanyId = 0, Code = "C1", Name = "Clase I Riesgo Minimo", DefaultPrimeFactor = 0.54355m, IsActive = true },
            new WorkRiskClassCatalog { CompanyId = 71, Code = "C5", Name = "Clase V Transporte", DefaultPrimeFactor = 7.58875m, IsActive = true },
            new WorkRiskClassCatalog { CompanyId = 99, Code = "C9", Name = "Otro Tenant", DefaultPrimeFactor = 1.0m, IsActive = true });
        await db.SaveChangesAsync();

        var service = new PayrollCompensationService(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<PayrollCompensationService>.Instance);

        var risks = await service.ListWorkRiskClassesLegacyAsync(71);
        risks.IsSuccess.Should().BeTrue();
        risks.Value!.Should().HaveCount(2);
        var transportRisk = risks.Value!.Single(r => r.Code == "C5");

        var invalidSave = await service.SaveMinimumWageV2LegacyAsync(71, new SaveMinimumWageV2LegacyRequest(0, new DateTime(2026, 1, 1), 0m, 113m, 100m, 350m, transportRisk.Id), "ADM");
        invalidSave.IsSuccess.Should().BeFalse();

        var saved = await service.SaveMinimumWageV2LegacyAsync(
            71,
            new SaveMinimumWageV2LegacyRequest(0, new DateTime(2026, 1, 1), 278.80m, 113.14m, 100.81m, 412.50m, transportRisk.Id),
            "PAY_USR");

        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Id.Should().BeGreaterThan(0);
        saved.Value.Message.Should().Be($"El registro <b>{saved.Value.Id}</b> fue Agregado!.");
        saved.Value.Record.DailyAmount.Should().Be(278.80m);
        saved.Value.Record.DailyUmaAmount.Should().Be(113.14m);
        saved.Value.Record.DailyUmiAmount.Should().Be(100.81m);
        saved.Value.Record.ProfessionalDailySalaryAmount.Should().Be(412.50m);
        saved.Value.Record.WorkRiskClassId.Should().Be(transportRisk.Id);
        saved.Value.Record.WorkRiskClassName.Should().Be("Clase V Transporte");

        var updated = await service.SaveMinimumWageV2LegacyAsync(
            71,
            new SaveMinimumWageV2LegacyRequest(saved.Value.Id, new DateTime(2026, 2, 1), 290.00m, 117.31m, 104.00m, 430.00m, null),
            "PAY_UPD");
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Record.DailyUmaAmount.Should().Be(117.31m);
        updated.Value.Record.WorkRiskClassId.Should().BeNull();

        var otherTenantList = await service.ListMinimumWagesV2LegacyAsync(99);
        otherTenantList.Value!.Should().BeEmpty();

        var deleted = await service.DeleteMinimumWageV2LegacyAsync(71, saved.Value.Id, "PAY_DEL");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Registro eliminado correctamente.");

        var afterDelete = await service.ListMinimumWagesV2LegacyAsync(71);
        afterDelete.Value!.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcSalidaExpress_Should_ValidateStock_SerialStaging_NoRequisitionParam_AndCancelReversal()
    {
        using var db = CreateDb("D0197_ExpressIssue");
        var wh = new WarehouseLocation { CompanyId = 71, WarehouseCode = "ALM-MTY", WarehouseName = "Almacen Monterrey", Status = "ACTIVE" };
        db.WarehouseLocations.Add(wh);
        await db.SaveChangesAsync();

        var normalPart = new WarehousePartItem
        {
            CompanyId = 71,
            WarehouseId = wh.Id,
            WarehouseCode = wh.WarehouseCode,
            PartNumber = "FIL-001",
            Description = "Filtro Aceite Motor",
            CurrentStock = 10m,
            AverageUnitCost = 250m,
            RequiresSerialNumberTracking = false
        };
        var serialPart = new WarehousePartItem
        {
            CompanyId = 71,
            WarehouseId = wh.Id,
            WarehouseCode = wh.WarehouseCode,
            PartNumber = "ALT-999",
            Description = "Alternador Seriado",
            CurrentStock = 5m,
            AverageUnitCost = 1800m,
            RequiresSerialNumberTracking = true
        };
        var zeroPricePart = new WarehousePartItem
        {
            CompanyId = 71,
            WarehouseId = wh.Id,
            WarehouseCode = wh.WarehouseCode,
            PartNumber = "SIN-PRC",
            Description = "Articulo Sin Costo",
            CurrentStock = 5m,
            AverageUnitCost = 0m,
            LastPurchasePrice = 0m
        };
        db.WarehousePartItems.AddRange(normalPart, serialPart, zeroPricePart);
        await db.SaveChangesAsync();

        var service = new WarehousePartsRequisitionService(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<WarehousePartsRequisitionService>.Instance);

        var outOfStock = await service.IssueExpressPartLegacyAsync(71, new IssueExpressPartLegacyRequest(wh.Id, normalPart.Id, 25m, "UNIDAD", 10, "T-105", null, null, null), "ALM_USR");
        outOfStock.IsSuccess.Should().BeFalse();
        outOfStock.Error.Should().Be("No hay suficientes articulos en el almacén para surtir la cantidad solicitada.");

        var noPrice = await service.IssueExpressPartLegacyAsync(71, new IssueExpressPartLegacyRequest(wh.Id, zeroPricePart.Id, 1m, "UNIDAD", 10, "T-105", null, null, null), "ALM_USR");
        noPrice.IsSuccess.Should().BeFalse();
        noPrice.Error.Should().Be("No es posible generar la salida, producto no cuenta con precio.");

        var stageSerial = await service.IssueExpressPartLegacyAsync(71, new IssueExpressPartLegacyRequest(wh.Id, serialPart.Id, 1m, "TRABAJADOR", 55, "Luis Perez", null, null, "Urgente"), "ALM_USR");
        stageSerial.IsSuccess.Should().BeTrue();
        stageSerial.Value!.RequiresSerialSelection.Should().BeTrue();
        stageSerial.Value.StagingToken.Should().NotBeNullOrWhiteSpace();
        (await db.WarehousePartItems.AsNoTracking().SingleAsync(p => p.Id == serialPart.Id)).CurrentStock.Should().Be(5m);

        var serialIssued = await service.IssueExpressPartLegacyAsync(71, new IssueExpressPartLegacyRequest(wh.Id, serialPart.Id, 1m, "TRABAJADOR", 55, "Luis Perez", "SN-ALT-1001", stageSerial.Value.StagingToken, "Urgente"), "ALM_USR");
        serialIssued.IsSuccess.Should().BeTrue();
        serialIssued.Value!.RequiresSerialSelection.Should().BeFalse();
        serialIssued.Value.Message.Should().Be($"Salida {serialIssued.Value.Issue!.Id} Guardada");
        serialIssued.Value.Issue.RequisitionId.Should().NotBeNull();
        serialIssued.Value.Issue.GeneratesRequisition.Should().BeTrue();
        (await db.WarehousePartItems.AsNoTracking().SingleAsync(p => p.Id == serialPart.Id)).CurrentStock.Should().Be(4m);

        db.CompanyParameterSettings.Add(new CompanyParameterSetting
        {
            CompanyId = 71,
            ParameterKey = "NO_GENERA_REQUISICION_EN_SALIDA_EXPRESS",
            ParameterName = "Omitir Requisicion Salida Express",
            ParameterValue = "true"
        });
        await db.SaveChangesAsync();

        var noReqIssued = await service.IssueExpressPartLegacyAsync(71, new IssueExpressPartLegacyRequest(wh.Id, normalPart.Id, 3m, "TALLER", 2, "Taller Norte", null, null, "Cambio"), "ALM_USR");
        noReqIssued.IsSuccess.Should().BeTrue();
        noReqIssued.Value!.Issue!.GeneratesRequisition.Should().BeFalse();
        noReqIssued.Value.Issue.RequisitionId.Should().BeNull();
        (await db.WarehousePartItems.AsNoTracking().SingleAsync(p => p.Id == normalPart.Id)).CurrentStock.Should().Be(7m);

        var cancelled = await service.CancelExpressIssueLegacyAsync(71, noReqIssued.Value.Issue.Id, "SUP_USR");
        cancelled.IsSuccess.Should().BeTrue();
        cancelled.Value.Should().Be($"El registro <b>{noReqIssued.Value.Issue.Id}</b> fue Cancelado!.");
        (await db.WarehousePartItems.AsNoTracking().SingleAsync(p => p.Id == normalPart.Id)).CurrentStock.Should().Be(10m);
    }

    [Fact]
    public async Task AbcSalidaExpress_Should_ValidateAuthCodeHash_ApplyDofExchangeRate_AndConfirmPendingIssues()
    {
        using var db = CreateDb("D0197_ExpressConfirm");
        var wh = new WarehouseLocation { CompanyId = 71, WarehouseCode = "ALM-GDL", WarehouseName = "Almacen Guadalajara", Status = "ACTIVE" };
        db.WarehouseLocations.Add(wh);
        await db.SaveChangesAsync();

        var part = new WarehousePartItem
        {
            CompanyId = 71,
            WarehouseId = wh.Id,
            WarehouseCode = wh.WarehouseCode,
            PartNumber = "BAL-20",
            Description = "Balata Delantera",
            CurrentStock = 20m,
            AverageUnitCost = 500m
        };
        db.WarehousePartItems.Add(part);
        db.CompanyParameterSettings.Add(new CompanyParameterSetting
        {
            CompanyId = 71,
            ParameterKey = "VALIDA_TOMA_TC_DOF_PARA_SALIDAS_DE_ALMACEN",
            ParameterName = "Aplica TC DOF Salida Almacen",
            ParameterValue = "1"
        });
        db.CanonicalExchangeRates.Add(new CanonicalExchangeRate
        {
            CompanyId = 71,
            CurrencyId = 2,
            RateDate = new DateTime(2026, 3, 15, 0, 0, 0, DateTimeKind.Utc),
            BuyRate = 19.80m,
            SellRate = 20.15m,
            StatusId = 1
        });
        await db.SaveChangesAsync();

        var service = new WarehousePartsRequisitionService(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<WarehousePartsRequisitionService>.Instance);

        var issueResult = await service.IssueExpressPartLegacyAsync(71, new IssueExpressPartLegacyRequest(wh.Id, part.Id, 2m, "BASE", 1, "Base GDL", null, null, "Salida confirmable"), "CONF_USR");
        var issueId = issueResult.Value!.Issue!.Id;

        var regAuth = await service.RegisterExpressAuthCodeLegacyAsync(71, new RegisterExpressAuthCodeLegacyRequest("CONF_USR", "AUTH-9876", "Pin supervisor"), "ADMIN");
        regAuth.IsSuccess.Should().BeTrue();
        var storedAuth = await db.WarehouseExpressAuthCodeLegacyRecords.AsNoTracking().SingleAsync(a => a.CompanyId == 71);
        storedAuth.CodeSha256Hash.Should().NotBe("AUTH-9876");
        storedAuth.CodeSha256Hash.Length.Should().Be(64);

        var badAuth = await service.ConfirmExpressIssuesLegacyAsync(71, new ConfirmExpressIssuesLegacyRequest(wh.Id, "WRONG-PIN", 88, "Mario Diaz", [issueId]), "CONF_USR");
        badAuth.IsSuccess.Should().BeFalse();
        badAuth.Error.Should().Be("Codigo de Autorizacion No Valido.");

        var goodAuth = await service.ConfirmExpressIssuesLegacyAsync(71, new ConfirmExpressIssuesLegacyRequest(wh.Id, "AUTH-9876", 88, "Mario Diaz", [issueId]), "CONF_USR");
        goodAuth.IsSuccess.Should().BeTrue();
        goodAuth.Value!.Message.Should().Be("Confirmacion de Articulos Terminada");
        goodAuth.Value.ConfirmedCount.Should().Be(1);
        goodAuth.Value.AppliedDofExchangeRate.Should().Be(20.15m);
        goodAuth.Value.ConfirmedIssues.Single().IsConfirmed.Should().BeTrue();
        goodAuth.Value.ConfirmedIssues.Single().ExchangeRateDofApplied.Should().Be(20.15m);

        var cancelConfirmed = await service.CancelExpressIssueLegacyAsync(71, issueId, "SUP_USR");
        cancelConfirmed.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task AbcSeccionesChkList_Should_NormalizeUppercase_PersistOrder_AndSoftDelete()
    {
        using var db = CreateDb("D0197_ChecklistSections");
        var tenant = new Mock<ITenantContext>();
        tenant.Setup(t => t.CurrentCompanyId).Returns(71);
        var service = new CorporateGovernanceService(db, Mock.Of<ITenantPolicyProvider>(), tenant.Object, NullLogger<CorporateGovernanceService>.Instance);

        var emptyResult = await service.SaveChecklistSectionLegacyAsync(71, new SaveRequisitionChecklistSectionLegacyRequest(0, "   "), "HR_USR");
        emptyResult.IsSuccess.Should().BeFalse();
        emptyResult.Error.Should().Be("¡Error al agregar la Sección!");

        var saved = await service.SaveChecklistSectionLegacyAsync(
            71,
            new SaveRequisitionChecklistSectionLegacyRequest(0, "documentacion de ingreso operativa", "doc_ing", 2, "operador", true),
            "HR_USR");

        saved.IsSuccess.Should().BeTrue();
        saved.Value.Data.SectionName.Should().Be("DOCUMENTACION DE INGRESO OPERATIVA");
        saved.Value.Data.SectionCode.Should().Be("DOC_ING");
        saved.Value.Data.TargetWorkerCategory.Should().Be("OPERADOR");
        saved.Value.Message.Should().Be($"¡Se agrego correctamente el elemento {saved.Value.Data.Id} a Secciones!");

        var otherTenant = await service.ListChecklistSectionsLegacyAsync(72);
        otherTenant.Value!.Should().BeEmpty();

        var deleted = await service.DeleteChecklistSectionLegacyAsync(71, saved.Value.Data.Id, "HR_DEL");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be($"¡Se Eliminó la sección! {saved.Value.Data.Id}");

        var listAfterDelete = await service.ListChecklistSectionsLegacyAsync(71);
        listAfterDelete.Value!.Should().BeEmpty();
    }
}
