using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0192ParityTests
{
    private const int TenantA = 101;
    private const int TenantB = 202;

    private static VortexDbContext CreateDb(string name)
    {
        var db = new VortexDbContext(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options);
        db.Companies.AddRange(
            new Company(TenantA, "Vortex Norte", "Vortex Norte", "VTXN010101AAA"),
            new Company(TenantB, "Vortex Sur", "Vortex Sur", "VTXS010101AAA"));
        db.SaveChanges();
        return db;
    }

    private static CostAccountingAndBudgetService CreateBudgetService(VortexDbContext db) =>
        new(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<CostAccountingAndBudgetService>.Instance);

    private static ElectronicAccountingService CreateAccountingService(VortexDbContext db) =>
        new(db, Mock.Of<ITenantPolicyProvider>());

    private static FleetPreventiveMaintenanceService CreatePreventiveService(VortexDbContext db) =>
        new(db, Mock.Of<ITenantPolicyProvider>());

    private static WarehouseInventoryService CreateWarehouseService(VortexDbContext db) =>
        new(db, Mock.Of<ITenantPolicyProvider>());

    private static CartaPorte31Service CreateCartaPorteService(VortexDbContext db) =>
        new(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            NullLogger<CartaPorte31Service>.Instance,
            Mock.Of<IValidator<CreateCartaPorteComprobanteDto>>(),
            Mock.Of<IValidator<UpdateCartaPorteStatusDto>>(),
            Mock.Of<IValidator<AddCartaPorteLocationDto>>(),
            Mock.Of<IValidator<AddCartaPorteStretchDto>>(),
            Mock.Of<IValidator<AddCartaPorteGoodItemDto>>(),
            Mock.Of<IValidator<StampCartaPorte31Dto>>(),
            Mock.Of<IValidator<CancelCartaPorte31Dto>>(),
            Mock.Of<IValidator<ReorderCartaPorteStretchesDto>>());

    [Fact]
    public async Task AbcPresupuestoAnual_Should_ValidateAccountCatalogAndUpsertAnnualBudgets()
    {
        await using var db = CreateDb(nameof(AbcPresupuestoAnual_Should_ValidateAccountCatalogAndUpsertAnnualBudgets));
        db.AccountingAccounts.Add(new AccountingAccount
        {
            CompanyId = TenantA,
            AccountNumber = "5010-001",
            AccountName = "Combustibles y Lubricantes",
            Status = "ACTIVA"
        });
        await db.SaveChangesAsync();

        var service = CreateBudgetService(db);

        var invalid = await service.SaveAnnualBudgetBatchLegacyAsync(new SaveAnnualBudgetBatchLegacyRequest(
            TenantA, 2026, "finanzas",
            [new LegacyAnnualBudgetRowInput("9999-NOEXISTE", null, 100m, 100m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m)]));
        invalid.IsSuccess.Should().BeTrue();
        invalid.Value.Updated.Should().BeFalse();
        invalid.Value.Message.Should().Contain("Informacion no actualizada. Consulte el detalle en la pantalla.");
        invalid.Value.Errors.Should().ContainSingle(e => e.Code == "9999-NOEXISTE");

        var valid = await service.SaveAnnualBudgetBatchLegacyAsync(new SaveAnnualBudgetBatchLegacyRequest(
            TenantA, 2026, "finanzas",
            [new LegacyAnnualBudgetRowInput("5010-001", null, 1000m, 1000m, 1000m, 1000m, 1000m, 1000m, 1000m, 1000m, 1000m, 1000m, 1000m, 2000m)]));
        valid.IsSuccess.Should().BeTrue();
        valid.Value.Updated.Should().BeTrue();
        valid.Value.Message.Should().Be("Informacion actualizada correctamente.");

        var fetchedA = await service.GetAnnualBudgetLegacyByYearAsync(TenantA, 2026);
        fetchedA.Value.Should().ContainSingle(x => x.AccountCode == "5010-001" && x.TotalAnnualBudget == 13000m);

        var fetchedB = await service.GetAnnualBudgetLegacyByYearAsync(TenantB, 2026);
        fetchedB.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcPresupuestoMetas_Should_ValidateDuplicatesAndUpsertOperationalGoals()
    {
        await using var db = CreateDb(nameof(AbcPresupuestoMetas_Should_ValidateDuplicatesAndUpsertOperationalGoals));
        var service = CreateBudgetService(db);

        var dup = await service.SaveBudgetGoalsBatchLegacyAsync(new SaveBudgetGoalsBatchLegacyRequest(
            TenantA, 2026, "dir.ops",
            [
                new LegacyBudgetGoalRowInput("KMS-TOT", "Kilómetros Facturados", "KM", "Operativo", 10m, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0),
                new LegacyBudgetGoalRowInput("KMS-TOT", "Duplicado", "KM", "Operativo", 20m, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0)
            ]));
        dup.IsSuccess.Should().BeTrue();
        dup.Value.Updated.Should().BeFalse();
        dup.Value.Errors.Should().ContainSingle();

        var saved = await service.SaveBudgetGoalsBatchLegacyAsync(new SaveBudgetGoalsBatchLegacyRequest(
            TenantA, 2026, "dir.ops",
            [new LegacyBudgetGoalRowInput("VIAJES-NAL", "Viajes Nacionales", "VIAJE", "Operativo", 50m, 50m, 50m, 50m, 50m, 50m, 50m, 50m, 50m, 50m, 50m, 50m)]));
        saved.IsSuccess.Should().BeTrue();
        saved.Value.Updated.Should().BeTrue();

        var listA = await service.GetBudgetGoalsLegacyByYearAsync(TenantA, 2026);
        listA.Value.Should().ContainSingle(g => g.ConceptCode == "VIAJES-NAL" && g.AnnualTargetTotal == 600m);

        var listB = await service.GetBudgetGoalsLegacyByYearAsync(TenantB, 2026);
        listB.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcPresupuestoContabilidad_Should_BuildReorderDuplicateAndEnforceTenantIsolation()
    {
        await using var db = CreateDb(nameof(AbcPresupuestoContabilidad_Should_BuildReorderDuplicateAndEnforceTenantIsolation));
        var service = CreateAccountingService(db);

        var blankName = await service.SaveIncomeStatementNamedConfigurationLegacyAsync(
            new SaveIncomeStatementLayoutConfigurationLegacyRequest(TenantA, null, "", null, false, "contabilidad"));
        blankName.IsSuccess.Should().BeFalse();
        blankName.Error.Should().Contain("Debe ingresar un nombre");

        var cfg = await service.SaveIncomeStatementNamedConfigurationLegacyAsync(
            new SaveIncomeStatementLayoutConfigurationLegacyRequest(TenantA, null, "ER Ejecutivo 2026", null, false, "contabilidad"));
        cfg.IsSuccess.Should().BeTrue();
        var cfgId = cfg.Value.Data.Id;

        var t1 = (await service.SaveIncomeStatementTitleLegacyAsync(new SaveIncomeStatementTitleRequest(TenantA, cfgId, null, "Ingresos", null, false, "contabilidad"))).Value!;
        var t2 = (await service.SaveIncomeStatementTitleLegacyAsync(new SaveIncomeStatementTitleRequest(TenantA, cfgId, null, "Costos Directos", null, false, "contabilidad"))).Value!;
        var moved = await service.MoveIncomeStatementTitleLegacyAsync(TenantA, t2.Id, "UP", "contabilidad");
        moved.Value.Select(t => t.TitleName).Should().Equal("Costos Directos", "Ingresos");

        var sub = (await service.SaveIncomeStatementSubtitleLegacyAsync(new SaveIncomeStatementSubtitleRequest(TenantA, t1.Id, null, "Fletes", 1, "contabilidad"))).Value!;
        await service.AddIncomeStatementAccountLegacyAsync(new AddIncomeStatementAccountRequest(TenantA, sub.Id, 11, "4010-001", "Fletes Nacionales", 1, "contabilidad"));
        await service.AddIncomeStatementRelatedTitleLegacyAsync(new AddIncomeStatementRelatedTitleRequest(TenantA, t2.Id, t1.Id, "-", "contabilidad"));

        var dup = await service.DuplicateIncomeStatementConfigurationLegacyAsync(TenantA, cfgId, "contabilidad");
        dup.IsSuccess.Should().BeTrue();
        dup.Value.Message.Should().Be("Se ha duplicado correctamente la configuracion.");

        var dupTree = await service.GetIncomeStatementTreeLegacyAsync(TenantA, dup.Value.Data.Id);
        dupTree.Value.Titles.Should().HaveCount(2);
        dupTree.Value.Titles.SelectMany(t => t.Subtitles).SelectMany(s => s.Accounts).Should().ContainSingle(a => a.AccountNumber == "4010-001");

        var crossTenant = await service.GetIncomeStatementTreeLegacyAsync(TenantB, cfgId);
        crossTenant.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task AbcPreventivoFechaKms_Should_UpdateMonitoringAndSyncForecast()
    {
        await using var db = CreateDb(nameof(AbcPreventivoFechaKms_Should_UpdateMonitoringAndSyncForecast));
        db.PreventiveServiceForecasts.Add(new PreventiveServiceForecast
        {
            CompanyId = TenantA,
            VehicleId = 77,
            PlanId = 5,
            EconomicNumber = "TR-077",
            LastServiceOdometerKms = 100000,
            LastServiceDateUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        });
        await db.SaveChangesAsync();

        var service = CreatePreventiveService(db);
        var newDate = new DateTime(2026, 10, 15, 0, 0, 0, DateTimeKind.Utc);
        var saved = await service.SavePreventiveMonitoringDateKmsLegacyAsync(
            TenantA,
            new SavePreventiveMonitoringDateKmLegacyRequest(TenantA, 0, 77, 5, "TR-077", 125400, newDate, "taller"),
            "taller");

        saved.IsSuccess.Should().BeTrue();
        saved.Value.LastMaintenanceKms.Should().Be(125400);

        var forecast = await db.PreventiveServiceForecasts.FirstAsync(f => f.CompanyId == TenantA && f.VehicleId == 77);
        forecast.LastServiceOdometerKms.Should().Be(125400);
        forecast.LastServiceDateUtc.Should().Be(newDate);

        var cross = await service.GetPreventiveMonitoringDateKmsLegacyAsync(TenantB, saved.Value.Id);
        cross.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task AbcProductos_Should_EnforceTireGuardExtensionsAutoCodeReactivationAndWarehouseLock()
    {
        await using var db = CreateDb(nameof(AbcProductos_Should_EnforceTireGuardExtensionsAutoCodeReactivationAndWarehouseLock));
        db.ProductFamilies.AddRange(
            new ProductFamily { CompanyId = TenantA, Code = "LLAN", Name = "LLANTAS", CreatedBy = "seed" },
            new ProductFamily { CompanyId = TenantA, Code = "REF", Name = "REFACCIONES", CreatedBy = "seed" });
        db.WorkflowActiveValidationRules.Add(new WorkflowActiveValidationRule
        {
            CompanyId = TenantA,
            WorkflowArea = "ALMACEN",
            ValidationRuleCode = "CONFIGURACION_CODIGO_PRODUCTO_AUTOMATICO",
            ValidationRuleName = "Código automático de productos",
            IsActiveForCompany = true
        });
        await db.SaveChangesAsync();

        var llantasId = await db.ProductFamilies.Where(f => f.Code == "LLAN").Select(f => f.Id).FirstAsync();
        var refaccionesId = await db.ProductFamilies.Where(f => f.Code == "REF").Select(f => f.Id).FirstAsync();
        var service = CreateWarehouseService(db);

        var badImg = await service.SaveProductMasterLegacyAsync(new SaveProductMasterLegacyRequest(
            TenantA, 0, null, "Llanta 295/80", llantasId, 0, 1, false, 9, true, "PZA", "MXN", 4500m,
            false, null, true, 0m, "foto.png", null, null, null, "almacen"));
        badImg.IsSuccess.Should().BeFalse();

        var tire1 = await service.SaveProductMasterLegacyAsync(new SaveProductMasterLegacyRequest(
            TenantA, 0, null, "Llanta 295/80 R22.5", llantasId, 0, 1, false, 9, true, "PZA", "MXN", 4500m,
            true, "Gerente Mtto", true, 120000m, "llanta.jpg", "ficha.pdf", "Tracción", ["SN-9001"], "almacen"));
        tire1.IsSuccess.Should().BeTrue();
        tire1.Value.Code.Should().StartWith($"PRD-{TenantA:D2}-");

        var dupTire = await service.SaveProductMasterLegacyAsync(new SaveProductMasterLegacyRequest(
            TenantA, 0, "LL-DUP", "Otra Llanta", llantasId, 0, 1, false, 9, true, "PZA", "MXN", 4000m,
            false, null, false, 0m, null, null, null, null, "almacen"));
        dupTire.IsSuccess.Should().BeFalse();
        dupTire.Error.Should().Contain("ya cuenta con el tipo de llanta");

        var part = await service.SaveProductMasterLegacyAsync(new SaveProductMasterLegacyRequest(
            TenantA, 0, "FLT-100", "Filtro Diésel", refaccionesId, 0, 2, false, null, false, "PZA", "MXN", 350m,
            false, null, true, 0m, null, null, null, ["SN-FLT-1"], "almacen"));
        var dupActiveCode = await service.SaveProductMasterLegacyAsync(new SaveProductMasterLegacyRequest(
            TenantA, 0, "FLT-100", "Filtro Clon", refaccionesId, 0, 2, false, null, false, "PZA", "MXN", 350m,
            false, null, false, 0m, null, null, null, null, "almacen"));
        dupActiveCode.Value.StatusCode.Should().Be(-1);

        await service.DeleteProductMasterLegacyAsync(TenantA, part.Value.ProductId, "almacen");
        var offersReactivation = await service.SaveProductMasterLegacyAsync(new SaveProductMasterLegacyRequest(
            TenantA, 0, "FLT-100", "Filtro Reactivar", refaccionesId, 0, 2, false, null, false, "PZA", "MXN", 350m,
            false, null, false, 0m, null, null, null, null, "almacen"));
        offersReactivation.Value.StatusCode.Should().Be(-2);
        offersReactivation.Value.OffersReactivation.Should().BeTrue();

        var reactivated = await service.ReactivateProductMasterLegacyAsync(TenantA, part.Value.ProductId, "almacen");
        reactivated.IsSuccess.Should().BeTrue();
        reactivated.Value.Message.Should().Contain("fue reactivado");

        await service.AssignProductWarehouseLegacyAsync(new AssignProductWarehouseRequest(TenantA, part.Value.ProductId, 10, "Almacén Central", 5m, 1m, 20m, "A-01", "almacen"));
        var blockedUnassign = await service.UnassignProductWarehouseLegacyAsync(TenantA, part.Value.ProductId, 10, "almacen");
        blockedUnassign.IsSuccess.Should().BeFalse();

        var dupSerial = await service.SaveProductMasterLegacyAsync(new SaveProductMasterLegacyRequest(
            TenantA, 0, "FLT-200", "Filtro Serie Dup", refaccionesId, 0, 2, false, null, false, "PZA", "MXN", 300m,
            false, null, true, 0m, null, null, null, ["SN-FLT-1"], "almacen"));
        dupSerial.Value.StatusCode.Should().Be(-3);

        var crossGet = await service.GetProductMasterByIdLegacyAsync(TenantB, part.Value.ProductId);
        crossGet.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task AbcProductosCarga_Should_EnforceDensityRuleHazmatClearingAndChildPersistence()
    {
        await using var db = CreateDb(nameof(AbcProductosCarga_Should_EnforceDensityRuleHazmatClearingAndChildPersistence));
        db.WorkflowActiveValidationRules.Add(new WorkflowActiveValidationRule
        {
            CompanyId = TenantA,
            WorkflowArea = "FACTURACION",
            ValidationRuleCode = "VALIDA_DENSIDAD_PRODUCTOS_EN_LITROS",
            ValidationRuleName = "Valida densidad en litros SAT",
            IsActiveForCompany = true
        });
        await db.SaveChangesAsync();

        var service = CreateCartaPorteService(db);

        var noParentTariff = await service.AddCargoProductTariffFractionLegacyAsync(
            new AddCargoProductTariffFractionRequest(TenantA, 0, "2710.19.99", "Aceites minerales", "op"));
        noParentTariff.IsSuccess.Should().BeFalse();
        noParentTariff.Error.Should().Be("Debe guardar antes el producto de carga.");

        var missingDensity = await service.SaveCargoProductLegacyAsync(new SaveCargoProductLegacyRequest(
            TenantA, 0, 10, "DIE-ULSD", "Diésel ULSD", "15101514", "Diésel", "LTR", "Litro",
            1m, 22m, "MXN", true, "UN1202", "1A1", 0m, null, null, "trafico"));
        missingDensity.IsSuccess.Should().BeFalse();
        missingDensity.Error.Should().Be("Favor de llenar la densidad del producto");

        var savedNonHazmat = await service.SaveCargoProductLegacyAsync(new SaveCargoProductLegacyRequest(
            TenantA, 0, 11, "ACERO-01", "Rollo de Acero", "24101600", "Acero", "KGM", "Kilogramo",
            1000m, 15000m, "MXN", false, "SHOULD_CLEAR", "SHOULD_CLEAR", 0m, null, null, "trafico"));
        savedNonHazmat.IsSuccess.Should().BeTrue();
        savedNonHazmat.Value.SatHazmatKey.Should().BeNull();
        savedNonHazmat.Value.PackagingKey.Should().BeNull();

        await service.AddCargoProductTariffFractionLegacyAsync(
            new AddCargoProductTariffFractionRequest(TenantA, savedNonHazmat.Value.Id, "7208.39.01", "Laminado en caliente", "trafico"));
        await service.AddCargoProductPedimentoLegacyAsync(
            new AddCargoProductPedimentoRequest(TenantA, savedNonHazmat.Value.Id, "26  47  3812  6001234", DateTime.UtcNow, "trafico"));

        var reloaded = await service.GetCargoProductByIdLegacyAsync(TenantA, savedNonHazmat.Value.Id);
        reloaded.Value.TariffFractions.Should().ContainSingle(f => f.TariffFractionCode == "7208.39.01");
        reloaded.Value.Pedimentos.Should().ContainSingle(p => p.PedimentoNumber.Contains("6001234"));

        var crossTenant = await service.GetCargoProductByIdLegacyAsync(TenantB, savedNonHazmat.Value.Id);
        crossTenant.IsSuccess.Should().BeFalse();
    }
}
