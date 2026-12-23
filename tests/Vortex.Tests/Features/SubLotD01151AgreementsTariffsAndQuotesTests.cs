using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01151AgreementsTariffsAndQuotesTests
{
    private static (VortexDbContext Db, CommercialAgreementsPricingService Service) CreateSut()
    {
        var db = new VortexDbContext(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"D01151_Comm1_{Guid.NewGuid():N}")
            .Options);

        var service = new CommercialAgreementsPricingService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            NullLogger<CommercialAgreementsPricingService>.Instance);

        return (db, service);
    }

    [Fact]
    public async Task L788_SalesAgreementBrowse_ShouldEnforceLegacyEditCloneAndFiveWordDeleteRules()
    {
        var (_, service) = CreateSut();

        // Inactive edit forbidden without permission
        var inactiveDenied = await service.SaveCommercialSalesAgreementBrowseLegacyAsync(
            new SaveCommercialSalesAgreementBrowseLegacyRequest(1, null, "CONV-01", "MTY-GDL", "NORTE", "Cliente 1", "MTY", null, "GDL", "FORANEO", "SECA", "TABULADO", 25000m, 750, 760, 0m, true, false, false, "INACTIVO", false, false, "admin"));
        inactiveDenied.IsSuccess.Should().BeFalse();
        inactiveDenied.ErrorCode.Should().Be("FORBIDDEN_INACTIVE_EDIT");

        // CCP conflict with DoNotStampEmptyDispatch
        var ccpConflict = await service.SaveCommercialSalesAgreementBrowseLegacyAsync(
            new SaveCommercialSalesAgreementBrowseLegacyRequest(1, null, "CONV-01", "MTY-GDL", "NORTE", "Cliente 1", "MTY", null, "GDL", "FORANEO", "SECA", "TABULADO", 25000m, 750, 760, 0m, true, true, true, "ACTIVO", true, false, "admin"));
        ccpConflict.IsSuccess.Should().BeFalse();
        ccpConflict.ErrorCode.Should().Be("CCP_CONFLICT");

        // Billed percentage required when PORCENTAJE FACTURADO
        var missingPct = await service.SaveCommercialSalesAgreementBrowseLegacyAsync(
            new SaveCommercialSalesAgreementBrowseLegacyRequest(1, null, "CONV-01", "MTY-GDL", "NORTE", "Cliente 1", "MTY", null, "GDL", "FORANEO", "SECA", "PORCENTAJE FACTURADO", 25000m, 750, 760, 0m, true, false, false, "ACTIVO", true, false, "admin"));
        missingPct.IsSuccess.Should().BeFalse();
        missingPct.ErrorCode.Should().Be("BILLED_PERCENTAGE_REQUIRED");

        // Unstamped orders lock
        var unstamped = await service.SaveCommercialSalesAgreementBrowseLegacyAsync(
            new SaveCommercialSalesAgreementBrowseLegacyRequest(1, null, "CONV-01", "MTY-GDL", "NORTE", "Cliente 1", "MTY", null, "GDL", "FORANEO", "SECA", "TABULADO", 25000m, 750, 760, 0m, true, false, false, "ACTIVO", true, true, "admin"));
        unstamped.IsSuccess.Should().BeFalse();
        unstamped.ErrorCode.Should().Be("UNSTAMPED_ORDERS_LOCK");

        var saved = await service.SaveCommercialSalesAgreementBrowseLegacyAsync(
            new SaveCommercialSalesAgreementBrowseLegacyRequest(1, null, "CONV-01", "MTY-GDL", "NORTE", "Cliente 1", "MTY", null, "GDL", "FORANEO", "SECA", "PORCENTAJE FACTURADO", 25000m, 750, 760, 12m, true, false, false, "ACTIVO", true, false, "admin"));
        saved.IsSuccess.Should().BeTrue();

        var cloned = await service.CloneCommercialSalesAgreementBrowseLegacyAsync(1, saved.Value!.Id, "admin");
        cloned.IsSuccess.Should().BeTrue();
        cloned.Value!.AgreementCode.Should().StartWith("CONV-01-CLON");

        var shortReasonDel = await service.DeleteCommercialSalesAgreementBrowseLegacyAsync(
            new DeleteCommercialSalesAgreementBrowseLegacyRequest(1, cloned.Value.Id, "Tarifa obsoleta", false, "admin"));
        shortReasonDel.IsSuccess.Should().BeFalse();
        shortReasonDel.ErrorCode.Should().Be("REASON_MIN_WORDS");

        var validDel = await service.DeleteCommercialSalesAgreementBrowseLegacyAsync(
            new DeleteCommercialSalesAgreementBrowseLegacyRequest(1, cloned.Value.Id, "Convenio reemplazado por nueva negociacion anual", false, "admin"));
        validDel.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task L789_VehicleRouteTariffs_ShouldSaveAndBulkUpdateMatchingCorridorAndZone()
    {
        var (_, service) = CreateSut();

        var t1 = await service.UpsertVehicleRouteTariffLegacyAsync(
            new UpsertVehicleRouteTariffConfigLegacyRequest(1, null, "MADRINA", "FORANEO", "VEHICULOS", "SENCILLO", "Automotriz SA", "BAJIO", "NORTE", 35m, 18000m, 3000m, 4.5m, 1200m, 10m, 500m, false, DateTime.UtcNow, true, "Tarifa base", "admin"));
        t1.IsSuccess.Should().BeTrue();

        var bulk = await service.BulkUpdateVehicleRouteTariffsLegacyAsync(
            new BulkUpdateVehicleRouteTariffLegacyRequest(1, "Automotriz SA", "BAJIO", "NORTE", false, 38m, 19500m, 3200m, 650m, DateTime.UtcNow, "Ajuste inflacionario", "admin"));
        bulk.IsSuccess.Should().BeTrue();
        bulk.Value.Should().Be(1);

        var list = await service.ListVehicleRouteTariffsLegacyAsync(1, "Automotriz SA", null, "BAJIO", true);
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().ContainSingle(x => x.PricePerKm == 38m && x.TripRate == 19500m && x.OtherCharge == 650m);
    }

    [Fact]
    public async Task L790_FreightCostQuotation_ShouldComputeExactLegacyFormulasAndManageSegments()
    {
        var (_, service) = CreateSut();

        // Flete=50000, FleteALiquidar=40000, %=20 -> Sueldo=8000
        // Km=1000, Rend=2.5 -> LitrosTracto=400; PrecioDiesel=25 -> TotalDiesel=10000
        // Thermos=40+20=60 * 25 -> TotalThermo=1500; CasetasTramo=3500; GastosOp=2000
        // TotalGastos = 10000 + 1500 + 8000 + 3500 + 2000 = 25000; Utilidad = 25000 (50%)
        // IngXKm = 50, CostoXKm = 25
        var quote = await service.SaveFreightCostQuotationLegacyAsync(
            new SaveFreightCostQuotationLegacyRequest(1, null, 101, "Cliente Logistico", "T-10", "C-53", null, "MTY - CDMX", 50000m, 40000m, 20m, 1000m, 2.5m, 25m, 40m, 20m, 3500m, 300m, 2000m, 450m, "cotizador"));
        quote.IsSuccess.Should().BeTrue();
        var m = quote.Value!.Metrics;
        m.LitrosDieselTracto.Should().Be(400m);
        m.TotalDieselCost.Should().Be(10000m);
        m.TotalDieselThermosCost.Should().Be(1500m);
        m.SueldoOperador.Should().Be(8000m);
        m.TotalGastos.Should().Be(25000m);
        m.Utilidad.Should().Be(25000m);
        m.IngresoPorKm.Should().Be(50m);
        m.CostoPorKm.Should().Be(25m);
        m.PctGastos.Should().Be(50m);
        m.PctUtilidad.Should().Be(50m);

        var withSeg = await service.AddFreightCostQuotationSegmentLegacyAsync(
            new AddFreightCostQuotationSegmentLegacyRequest(1, quote.Value.Id, 1, "Monterrey", 2, "CDMX", "cotizador"));
        withSeg.IsSuccess.Should().BeTrue();
        withSeg.Value!.Segments.Should().HaveCount(1);

        var segId = withSeg.Value.Segments[0].Id;
        var afterDelSeg = await service.DeleteFreightCostQuotationSegmentLegacyAsync(1, segId, "cotizador");
        afterDelSeg.IsSuccess.Should().BeTrue();
        afterDelSeg.Value!.Segments.Should().BeEmpty();
    }
}
