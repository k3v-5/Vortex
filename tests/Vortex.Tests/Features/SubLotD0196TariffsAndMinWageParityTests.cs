using System;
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

public class SubLotD0196TariffsAndMinWageParityTests
{
    private static VortexDbContext CreateDb(string name)
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(opts);
    }

    private static RoutePlanningService CreateRoutePlanningService(VortexDbContext db, int companyId)
    {
        var tenant = new Mock<ITenantContext>();
        tenant.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenant.Setup(t => t.CurrentUser).Returns("TARIFF_USR");
        return new RoutePlanningService(db, Mock.Of<ITenantPolicyProvider>(), tenant.Object, NullLogger<RoutePlanningService>.Instance);
    }

    private static PayrollCompensationService CreatePayrollService(VortexDbContext db)
        => new(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<PayrollCompensationService>.Instance);

    [Fact]
    public async Task AbcRutasClientes_Should_ValidateBanderazo_CalculateConceptsAndBrands_AndSoftDelete()
    {
        using var db = CreateDb("D0196_ClientTariffs");
        db.CompanyParameterSettings.Add(new CompanyParameterSetting
        {
            CompanyId = 15,
            ParameterKey = "USA_CALCULO_MATRIZSUELDOS_X_TARIFA",
            ParameterName = "Matriz x Tarifa",
            ParameterValue = "1"
        });
        db.OperatorSalaryMatrixRuleRecords.Add(new OperatorSalaryMatrixRuleRecord
        {
            CompanyId = 15,
            BeneficiaryId = 1,
            BeneficiaryName = "MATRIZ NORESTE"
        });
        db.VehicleBrandLegacyRecords.Add(new VehicleBrandLegacyRecord
        {
            CompanyId = 15,
            BrandName = "KENWORTH",
            IsGlobal = false
        });
        await db.SaveChangesAsync();

        var service = CreateRoutePlanningService(db, 15);
        var cfg = await service.GetClientRouteTariffConfigLegacyAsync(15);
        cfg.IsSuccess.Should().BeTrue();
        cfg.Value!.UsesOperatorSalaryMatrix.Should().BeTrue();
        cfg.Value.OperatorMatrices.Should().ContainSingle(m => m.Name == "MATRIZ NORESTE");
        cfg.Value.Brands.Should().ContainSingle(b => b.Name == "KENWORTH");

        // Invalid Banderazo rejects with exact legacy message
        var badBanderazo = await service.SaveClientRouteTariffLegacyAsync(15, new SaveClientRouteTariffLegacyRequest(
            0, 15, 500, "OEM MOTORS", 1, "PLANTA", 10, 20, 19, 28, null, null, 310m, "NORTE", "A", "MXN",
            new DateTime(2026, 1, 1), 1, "Tarifa base", "POR_VIAJE", 4500m, 18000m, 25m, 100m,
            "POR_KM", 0m, 0m, 22m, 0m, 8m, "NO_NUMERICO", 300m, 950m, null), "TARIFF_USR");
        badBanderazo.IsSuccess.Should().BeFalse();
        badBanderazo.Error.Should().Be("Importe de Banderazo incorrecto");

        // Valid formatted currency Banderazo "$1,250.50" succeeds
        var added = await service.SaveClientRouteTariffLegacyAsync(15, new SaveClientRouteTariffLegacyRequest(
            0, 15, 500, "OEM MOTORS", 1, "PLANTA", 10, 20, 19, 28, 30, "PATIO ALTERNO", 310m, "NORTE", "A", "usd",
            new DateTime(2026, 1, 1), 1, "Tarifa base", "POR_VIAJE", 4500m, 18000m, 25m, 100m,
            "POR_KM", 0m, 0m, 22m, 0m, 8m, "$1,250.50", 300m, 950m, null), "TARIFF_USR");
        added.IsSuccess.Should().BeTrue();
        added.Value!.Message.Should().Be($"El registro <b>{added.Value.Id}</b> fue Agregado!.");
        added.Value.Data.Currency.Should().Be("USD");
        added.Value.Data.Rates[0].FlagfallAmount.Should().Be(1250.50m);

        var updated = await service.SaveClientRouteTariffLegacyAsync(15, new SaveClientRouteTariffLegacyRequest(
            added.Value.Id, 15, 500, "OEM MOTORS", 1, "PLANTA", 10, 20, 19, 28, null, null, 315m, "NORTE", "B", "MXN",
            new DateTime(2026, 2, 1), 1, "Actualizada", "POR_VIAJE", 4800m, 19000m, 26m, 0m,
            "POR_KM", 0m, 0m, 23m, 0m, 8m, "500.00", 250m, 980m, null), "TARIFF_USR");
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Message.Should().Be($"El registro <b>{added.Value.Id}</b> fue actualizado!.");

        // Brand validation
        var badBrand = await service.AddClientRouteTariffBrandLegacyAsync(15, added.Value.Id, new AddClientRouteTariffBrandLegacyRequest(15, 0, null, null), "TARIFF_USR");
        badBrand.IsSuccess.Should().BeFalse();
        badBrand.Error.Should().Be("Seleccionar una Marca");

        var brandAdded = await service.AddClientRouteTariffBrandLegacyAsync(15, added.Value.Id, new AddClientRouteTariffBrandLegacyRequest(15, 1, "KENWORTH", null), "TARIFF_USR");
        brandAdded.IsSuccess.Should().BeTrue();
        brandAdded.Value.Should().ContainSingle(b => b.BrandName == "KENWORTH");

        // Concepts subtotal + IVA - retencion
        await service.SaveClientRouteTariffConceptLegacyAsync(15, added.Value.Id, new SaveClientRouteTariffConceptLegacyRequest(
            15, "FLETE", "Flete Base", 10000m, 1600m, 400m, null), "TARIFF_USR");
        var concepts = await service.SaveClientRouteTariffConceptLegacyAsync(15, added.Value.Id, new SaveClientRouteTariffConceptLegacyRequest(
            15, "MANIOBRA", "Maniobra", 2000m, 320m, 0m, null), "TARIFF_USR");
        concepts.Value!.TotalImporte.Should().Be(12000m);
        concepts.Value.TotalIva.Should().Be(1920m);
        concepts.Value.TotalRetencion.Should().Be(400m);
        concepts.Value.NetoTotal.Should().Be(13520m);

        // Distributor rate + soft deletes + tenant isolation
        var dist = await service.SaveClientRouteDistributorRateLegacyAsync(15, added.Value.Id, new SaveClientRouteDistributorRateLegacyRequest(
            15, 90, "DISTRIBUIDORA SUR", 1500m, "MXN", new DateTime(2026, 1, 15), "Vigente", null), "TARIFF_USR");
        dist.Value.Should().ContainSingle(d => d.DistributorName == "DISTRIBUIDORA SUR");

        var rateId = updated.Value.Data.Rates[0].Id;
        var delRate = await service.DeleteClientRouteTariffRateLegacyAsync(15, added.Value.Id, rateId, "TARIFF_USR");
        delRate.Value.Should().Be($" Importe {rateId} Eliminado.");

        (await service.GetClientRouteTariffByIdLegacyAsync(99, added.Value.Id)).IsSuccess.Should().BeFalse();
        var delTariff = await service.DeleteClientRouteTariffLegacyAsync(15, added.Value.Id, "TARIFF_USR");
        delTariff.Value.Should().Be($"El registro <b>{added.Value.Id}</b> fue Eliminado!.");
    }

    [Fact]
    public async Task AbcSalarioMinimo_Should_SaveListAndSoftDeleteWithExactMessages_AndIsolateTenants()
    {
        using var db = CreateDb("D0196_MinWageSimple");
        var service = CreatePayrollService(db);

        (await service.SaveSimpleMinimumWageLegacyAsync(0, new SaveMinimumWageScheduleLegacyRequest(
            0, 0, new DateTime(2026, 1, 1), 278.80m, null, null), "HR")).IsSuccess.Should().BeFalse();
        (await service.SaveSimpleMinimumWageLegacyAsync(21, new SaveMinimumWageScheduleLegacyRequest(
            0, 21, new DateTime(2026, 1, 1), 0m, null, null), "HR")).IsSuccess.Should().BeFalse();

        var saved = await service.SaveSimpleMinimumWageLegacyAsync(21, new SaveMinimumWageScheduleLegacyRequest(
            0, 21, new DateTime(2026, 1, 1), 278.80m, "Salario mínimo 2026", null), "HR");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("Salario Mínimo Guardado Correctamente");
        saved.Value.Data.Importe.Should().Be(278.80m);

        var fetched = await service.GetSimpleMinimumWageByIdLegacyAsync(21, saved.Value.Id);
        fetched.IsSuccess.Should().BeTrue();
        fetched.Value!.Fecha.Should().Be(new DateTime(2026, 1, 1));

        (await service.ListSimpleMinimumWagesLegacyAsync(99)).Value.Should().BeEmpty();
        (await service.ListSimpleMinimumWagesLegacyAsync(21)).Value.Should().ContainSingle();

        var deleted = await service.DeleteSimpleMinimumWageLegacyAsync(21, saved.Value.Id, "HR");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Salario Mínimo Eliminado Correctamente");
        (await service.GetSimpleMinimumWageByIdLegacyAsync(21, saved.Value.Id)).IsSuccess.Should().BeFalse();
    }
}
