using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.CostAccountingAndBudget.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0136ParityTests
{
    private static VortexDbContext CreateDbContext(string name)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    private static ITenantPolicyProvider CreatePolicyProvider()
    {
        var services = new ServiceCollection();
        services.AddTransient<DefaultFuelAndDieselPolicy>();
        services.AddTransient<StrictProfileFuelAndDieselPolicy>();
        services.AddTransient<DefaultCostAccountingAndBudgetPolicy>();
        services.AddTransient<StrictProfileCostAccountingAndBudgetPolicy>();
        services.AddScoped<ICostAccountingAndBudgetPolicy, DefaultCostAccountingAndBudgetPolicy>();
        services.AddTransient<DefaultTripProfitabilityPolicy>();
        services.AddTransient<StrictProfileTripProfitabilityPolicy>();
        return new TenantPolicyProvider(services.BuildServiceProvider());
    }

    [Fact]
    public async Task AbcCosteoDieselCompras_V1_Should_EnforceValidations_PersistAndCascadeSoftDelete()
    {
        using var db = CreateDbContext("D0136_CosteoV1");
        var service = new FuelAndDieselService(db, CreatePolicyProvider(), NullLogger<FuelAndDieselService>.Instance);

        var header = await service.SaveFuelPurchaseCostingV1LegacyAsync(2, new SaveFuelPurchaseCostingHeaderLegacyRequest(
            0, 105, "Cliente Norte SA", "CORREDOR-SUR", new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc), "ANALYST", 2), "ANALYST");
        header.IsSuccess.Should().BeTrue();
        header.Value!.Message.Should().Be("Registro guardado correctamente");

        var missingAgreement = await service.SaveFuelPurchaseCostingDetailV1LegacyAsync(2, new SaveFuelPurchaseCostingDetailV1Request(
            header.Value.Id, 105, DateTime.UtcNow, "CORREDOR-SUR", 0, 22.50m, 2.8, 19.2m, "Obs", false, false, "ANALYST", 2), "ANALYST");
        missingAgreement.IsSuccess.Should().BeFalse();
        missingAgreement.Error.Should().Be("Seleccione el convenio");

        var zeroCost = await service.SaveFuelPurchaseCostingDetailV1LegacyAsync(2, new SaveFuelPurchaseCostingDetailV1Request(
            header.Value.Id, 105, DateTime.UtcNow, "CORREDOR-SUR", 44, 0.00m, 2.8, 19.2m, "Obs", false, false, "ANALYST", 2), "ANALYST");
        zeroCost.IsSuccess.Should().BeFalse();
        zeroCost.Error.Should().Be("Indique el costo del combustible");

        var savedDetail = await service.SaveFuelPurchaseCostingDetailV1LegacyAsync(2, new SaveFuelPurchaseCostingDetailV1Request(
            header.Value.Id, 105, DateTime.UtcNow, "CORREDOR-SUR", 44, 23.85m, 2.75, 19.45m, "Tarifa vigente", true, true, "ANALYST", 2), "ANALYST");
        savedDetail.IsSuccess.Should().BeTrue();
        savedDetail.Value!.CostoCombustible.Should().Be(23.85m);

        var list = await service.GetFuelPurchaseCostingDetailsV1LegacyAsync(2, header.Value.Id);
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().ContainSingle(x => x.IdConvenio == 44 && x.UnaSolaLinea && x.NoCalcularKms);

        var delDetail = await service.DeleteFuelPurchaseCostingDetailV1LegacyAsync(2, savedDetail.Value.Id, "ANALYST");
        delDetail.IsSuccess.Should().BeTrue();
        delDetail.Value.Should().Be("Se eliminó correctamente");

        var delHeader = await service.DeleteFuelPurchaseCostingLegacyAsync(2, header.Value.Id, "ANALYST");
        delHeader.IsSuccess.Should().BeTrue();
        delHeader.Value.Should().Be($"El registro <b>{header.Value.Id}</b> fue eliminado.");

        var fetched = await service.GetFuelPurchaseCostingByIdLegacyAsync(2, header.Value.Id);
        fetched.IsSuccess.Should().BeTrue();
        fetched.Value.Should().BeNull();
    }

    [Fact]
    public async Task AbcCosteoDieselCompras_V2_Should_ValidateCurrencyDatesAndBulkDelete()
    {
        using var db = CreateDbContext("D0136_CosteoV2");
        var service = new FuelAndDieselService(db, CreatePolicyProvider(), NullLogger<FuelAndDieselService>.Instance);

        var missingHeader = await service.SaveFuelPurchaseCostingV2LegacyAsync(3, new SaveFuelPurchaseCostingHeaderLegacyRequest(
            999, 200, "Cliente V2", null, null, "ADMIN", 3), "ADMIN");
        missingHeader.IsSuccess.Should().BeFalse();
        missingHeader.Error.Should().Be("Ocurrió un error al intentar ejecutar esta acción. [A01]");

        var header = await service.SaveFuelPurchaseCostingV2LegacyAsync(3, new SaveFuelPurchaseCostingHeaderLegacyRequest(
            0, 200, "Cliente V2", null, null, "ADMIN", 3), "ADMIN");
        header.IsSuccess.Should().BeTrue();

        var noConvenio = await service.SaveFuelPurchaseCostingDetailV2LegacyAsync(3, new SaveFuelPurchaseCostingDetailV2Request(
            header.Value!.Id, 200, 0, 1.15m, 2.9m, 1.2m, "PESOS", "Obs", "01/04/2026", "30/04/2026", false, "ADMIN", 3), "ADMIN");
        noConvenio.IsSuccess.Should().BeFalse();
        noConvenio.Error.Should().Be("Seleccione el convenio");

        var badCurrency = await service.SaveFuelPurchaseCostingDetailV2LegacyAsync(3, new SaveFuelPurchaseCostingDetailV2Request(
            header.Value.Id, 200, 88, 1.15m, 2.9m, 1.2m, "EUR", "Obs", "01/04/2026", "30/04/2026", false, "ADMIN", 3), "ADMIN");
        badCurrency.IsSuccess.Should().BeFalse();
        badCurrency.Error.Should().Be("Seleccione la Moneda");

        var invertedDates = await service.SaveFuelPurchaseCostingDetailV2LegacyAsync(3, new SaveFuelPurchaseCostingDetailV2Request(
            header.Value.Id, 200, 88, 1.15m, 2.9m, 1.2m, "DOLARES", "Obs", "15/05/2026", "01/05/2026", false, "ADMIN", 3), "ADMIN");
        invertedDates.IsSuccess.Should().BeFalse();
        invertedDates.Error.Should().Be("Fecha Final tiene que ser mayor que la Fecha a Partir.");

        var allConveniosDetail = await service.SaveFuelPurchaseCostingDetailV2LegacyAsync(3, new SaveFuelPurchaseCostingDetailV2Request(
            header.Value.Id, 200, 0, 1.25m, 3.1m, 0.95m, "PESOS", "Todos convenios", "2026-04-01", "2026-04-30", true, "ADMIN", 3), "ADMIN");
        allConveniosDetail.IsSuccess.Should().BeTrue();

        var specificDetail = await service.SaveFuelPurchaseCostingDetailV2LegacyAsync(3, new SaveFuelPurchaseCostingDetailV2Request(
            header.Value.Id, 200, 88, 1.10m, 2.85m, 0.85m, "DOLARES", "Convenio 88", "2026-04-01", "2026-04-30", false, "ADMIN", 3), "ADMIN");
        specificDetail.IsSuccess.Should().BeTrue();

        var efficiency = await service.GetAgreementEfficiencyLegacyAsync(3, 88);
        efficiency.IsSuccess.Should().BeTrue();
        efficiency.Value!.RendimientoConvenio.Should().Be(2.85m);

        var bulkDelete = await service.DeleteAllFuelPurchaseCostingDetailsV2LegacyAsync(3, header.Value.Id, "ADMIN");
        bulkDelete.IsSuccess.Should().BeTrue();
        bulkDelete.Value.Should().Be("Se eliminó correctamente");

        var remaining = await service.GetFuelPurchaseCostingDetailsV2LegacyAsync(3, header.Value.Id);
        remaining.IsSuccess.Should().BeTrue();
        remaining.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcCostoIeps_Should_CrudAndReturnLegacyErrors()
    {
        using var db = CreateDbContext("D0136_Ieps");
        db.CommercialPricingLookupItems.Add(new CommercialPricingLookupItem
        {
            CompanyId = 4,
            LookupType = "FUEL_TYPE",
            Code = "1",
            Name = "DIESEL",
            IsActive = true,
            CreatedBy = "SEED"
        });
        await db.SaveChangesAsync();

        var service = new CostAccountingAndBudgetService(
            db,
            CreatePolicyProvider(),
            NullLogger<CostAccountingAndBudgetService>.Instance);

        var catalog = await service.GetFuelTypesCatalogLegacyAsync(4);
        catalog.IsSuccess.Should().BeTrue();
        catalog.Value.Should().ContainSingle(c => c.Clave == "1" && c.Nombre == "DIESEL");

        var created = await service.CreateTaxFuelIepsParameterAsync(new CreateTaxFuelIepsCostParameterRequest(
            4, 1, "DIESEL",
            new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 3, 2, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 3, 8, 0, 0, 0, DateTimeKind.Utc),
            1.25m, 6.70m, "DOF-2026-10", "Semana 1"), "FISCAL");
        created.IsSuccess.Should().BeTrue();

        var updated = await service.UpdateTaxFuelIepsLegacyAsync(4, created.Value!.Id, new SaveTaxFuelIepsLegacyRequest(
            created.Value.Id, 1, "DIESEL ULTRA",
            new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 3, 2, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 3, 8, 0, 0, 0, DateTimeKind.Utc),
            1.10m, 6.75m, "DOF-2026-10-MOD", "Ajuste", "FISCAL", 4), "FISCAL");
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.FuelTypeDescription.Should().Be("DIESEL ULTRA");
        updated.Value.NetEffectiveFuelTaxPerLiter.Should().Be(5.65m);

        var missingUpdate = await service.UpdateTaxFuelIepsLegacyAsync(4, 99999, new SaveTaxFuelIepsLegacyRequest(
            99999, 1, "X", DateTime.UtcNow, DateTime.UtcNow, DateTime.UtcNow, 0m, 5m, null, null, "FISCAL", 4), "FISCAL");
        missingUpdate.IsSuccess.Should().BeFalse();
        missingUpdate.Error.Should().Be("No se pudo guardar el costo IEPS");

        var deleted = await service.DeleteTaxFuelIepsLegacyAsync(4, created.Value.Id, "FISCAL");
        deleted.IsSuccess.Should().BeTrue();

        var missingDelete = await service.DeleteTaxFuelIepsLegacyAsync(4, created.Value.Id, "FISCAL");
        missingDelete.IsSuccess.Should().BeFalse();
        missingDelete.Error.Should().Be("No se pudo eliminar el costo IEPS");
    }

    [Fact]
    public async Task AbcCostosViaje_Should_ValidateMandatoryDate_Persist23Fields_AndDeleteCleanly()
    {
        using var db = CreateDbContext("D0136_CostosViaje");
        var service = new TripProfitabilityService(db, CreatePolicyProvider());

        var invalidDate = await service.SaveTripCostMatrixLegacyAsync(5, new SaveTripCostMatrixLegacyRequest(
            2.1m, 1.8m, 0.9m, 0.7m, 150m, 100m, 0m, "", 3, "B", 3.5m, true, "TRACTO",
            2.2m, 1.9m, 0.95m, 0.75m, 3.1m, 2.6m, 1.1m, 0.9m, "FORANEO", "PROPIO", "ADMIN", 5), "ADMIN");
        invalidDate.IsSuccess.Should().BeFalse();
        invalidDate.Error.Should().Be("El campo fecha \"a partir de:\" es obligatorio. Se debe de capturar una fecha valida");

        var saved = await service.SaveTripCostMatrixLegacyAsync(5, new SaveTripCostMatrixLegacyRequest(
            2.15m, 1.85m, 0.92m, 0.72m, 180m, 80m, 20m, "2026-04-01", 3, "FED-B", 3.65m, true, "FULL",
            2.25m, 1.95m, 0.95m, 0.75m, 3.25m, 2.75m, 1.25m, 1.05m, "FORANEO", "PROPIO", "ADMIN", 5), "ADMIN");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("Guardado Correctamente");
        saved.Value.KmOperadorCargadoFull.Should().Be(3.25m);
        saved.Value.TipoOperacionParaSueldo.Should().Be("FORANEO");
        saved.Value.TipoActivo.Should().Be("PROPIO");

        var top1 = await service.GetTop1TripCostMatrixLegacyAsync(5);
        top1.IsSuccess.Should().BeTrue();
        top1.Value!.Id.Should().Be(saved.Value.Id);

        var deleted = await service.DeleteTripCostMatrixLegacyAsync(5, saved.Value.Id, "ADMIN");
        deleted.IsSuccess.Should().BeTrue();

        var afterDelete = await service.GetTop1TripCostMatrixLegacyAsync(5);
        afterDelete.IsSuccess.Should().BeTrue();
        afterDelete.Value.Should().BeNull();
    }
}
