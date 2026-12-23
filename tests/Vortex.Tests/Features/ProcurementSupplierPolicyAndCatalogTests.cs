using System;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Procurement.DTOs;
using Vortex.Infrastructure.Policies;

namespace Vortex.Tests.Features;

public class ProcurementSupplierPolicyAndCatalogTests : ProcurementSupplierPhase156TestBase
{
    [Fact]
    public void Policy_Default_ValidatePriceListDiscount_WithinLimit_ReturnsTrueAndCalculatesNet()
    {
        var policy = new DefaultSupplierProcurementPolicy();
        bool valid = policy.ValidatePriceListDiscount(1000m, 25.0m, out decimal netPrice, out string error);

        valid.Should().BeTrue();
        error.Should().BeEmpty();
        netPrice.Should().Be(750.0m);
    }

    [Fact]
    public void Policy_Default_ValidatePriceListDiscount_Exceeds50Percent_ReturnsFalse()
    {
        var policy = new DefaultSupplierProcurementPolicy();
        bool valid = policy.ValidatePriceListDiscount(1000m, 55.0m, out decimal netPrice, out string error);

        valid.Should().BeFalse();
        error.Should().Contain("entre 0% y 50%");
    }

    [Fact]
    public void Policy_StrictProfile_ValidatePriceListDiscount_AllowsUpTo40PercentOnly()
    {
        var policy = new StrictProfileSupplierProcurementPolicy();
        bool valid35 = policy.ValidatePriceListDiscount(1000m, 35.0m, out decimal net35, out string error35);
        bool valid45 = policy.ValidatePriceListDiscount(1000m, 45.0m, out decimal net45, out string error45);

        valid35.Should().BeTrue();
        net35.Should().Be(650.0m);
        error35.Should().BeEmpty();

        valid45.Should().BeFalse();
        error45.Should().Contain("no puede exceder el 40%");
    }

    [Fact]
    public void Policy_Default_ValidateRequisitionUrgency_NormalOrUrgentWithoutUnit_ReturnsTrue()
    {
        var policy = new DefaultSupplierProcurementPolicy();
        bool validNormal = policy.ValidateRequisitionUrgency("NORMAL", null, out string errNormal);
        bool validUrgente = policy.ValidateRequisitionUrgency("URGENTE", null, out string errUrgente);

        validNormal.Should().BeTrue();
        validUrgente.Should().BeTrue();
    }

    [Fact]
    public void Policy_Default_ValidateRequisitionUrgency_EmergenciaEnRutaWithoutUnit_ReturnsFalse()
    {
        var policy = new DefaultSupplierProcurementPolicy();
        bool valid = policy.ValidateRequisitionUrgency("EMERGENCIA_EN_RUTA", null, out string error);

        valid.Should().BeFalse();
        error.Should().Contain("especificar obligatoriamente la unidad");
    }

    [Fact]
    public void Policy_StrictProfile_ValidateRequisitionUrgency_UrgenteRequiresUnit()
    {
        var policy = new StrictProfileSupplierProcurementPolicy();
        bool validWithoutUnit = policy.ValidateRequisitionUrgency("URGENTE", null, out string errWithout);
        bool validWithUnit = policy.ValidateRequisitionUrgency("URGENTE", 15, out string errWith);

        validWithoutUnit.Should().BeFalse();
        errWithout.Should().Contain("exige vincular la unidad motriz");
        validWithUnit.Should().BeTrue();
    }

    [Fact]
    public void Policy_Default_ValidateDirectReceipt_WithinLimit_ReturnsTrue()
    {
        var policy = new DefaultSupplierProcurementPolicy();
        bool valid = policy.ValidateDirectWarehouseReceipt(12000.0m, "Pieza de emergencia en carretera", out string error);

        valid.Should().BeTrue();
        error.Should().BeEmpty();
    }

    [Fact]
    public void Policy_Default_ValidateDirectReceipt_ExceedsLimit_ReturnsFalse()
    {
        var policy = new DefaultSupplierProcurementPolicy();
        bool valid = policy.ValidateDirectWarehouseReceipt(18000.0m, "Compra regular", out string error);

        valid.Should().BeFalse();
        error.Should().Contain("límite permitido de $15,000 MXN");
    }

    [Fact]
    public void Policy_StrictProfile_ValidateDirectReceipt_Stricter5000Limit()
    {
        var policy = new StrictProfileSupplierProcurementPolicy();
        bool valid4000 = policy.ValidateDirectWarehouseReceipt(4000.0m, "Cambio de manguera de alta presión en puente internacional", out string err4000);
        bool valid7000 = policy.ValidateDirectWarehouseReceipt(7000.0m, "Compra de llanta de auxilio en frontera", out string err7000);

        valid4000.Should().BeTrue();
        err4000.Should().BeEmpty();
        valid7000.Should().BeFalse();
        err7000.Should().Contain("tope máximo de $5,000 MXN");
    }

    [Fact]
    public async Task Service_CreateOrUpdatePriceListAsync_Success()
    {
        var request = new CreateOrUpdateSupplierPriceListRequest(
            Id: null,
            ListCode: "LIST-2026-001",
            SupplierId: 10,
            SupplierName: "Refacciones Diésel del Norte S.A. de C.V.",
            SupplierRfc: "RDN980514AA1",
            StartDate: DateTime.UtcNow.Date,
            EndDate: DateTime.UtcNow.Date.AddMonths(12),
            Currency: "MXN",
            DefaultDiscountPercent: 15.0m,
            Status: "ACTIVA",
            Notes: "Lista negociada anual"
        );

        var result = await _service.CreateOrUpdatePriceListAsync(request, 1, "TEST_USER");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.ListCode.Should().Be("LIST-2026-001");
        result.Value.SupplierName.Should().Be("Refacciones Diésel del Norte S.A. de C.V.");

        var savedInDb = await _dbContext.SupplierPriceLists.FirstOrDefaultAsync(x => x.ListCode == "LIST-2026-001");
        savedInDb.Should().NotBeNull();
        savedInDb!.DefaultDiscountPercent.Should().Be(15.0m);
    }

    [Fact]
    public async Task Service_SavePriceListItemAsync_CalculatesFinalPriceCorrectly()
    {
        var listRequest = new CreateOrUpdateSupplierPriceListRequest(
            Id: null,
            ListCode: "LIST-FILTROS-01",
            SupplierId: 12,
            SupplierName: "Filtros y Lubricantes Fleet S.A.",
            SupplierRfc: "FLF100203KK9",
            StartDate: DateTime.UtcNow.Date,
            EndDate: DateTime.UtcNow.Date.AddMonths(6),
            Currency: "MXN",
            DefaultDiscountPercent: 10.0m,
            Status: "ACTIVA",
            Notes: null
        );
        var listResult = await _service.CreateOrUpdatePriceListAsync(listRequest, 1, "TEST_USER");
        listResult.IsSuccess.Should().BeTrue();

        var itemRequest = new CreateOrUpdatePriceListItemRequest(
            Id: null,
            PriceListId: listResult.Value.Id,
            SupplyItemId: 1,
            SupplyItemCode: "FILT-ACEITE-001",
            SupplyItemName: "Filtro de Aceite Cummins ISX15",
            ManufacturerPartNumber: "LF9009",
            BaseListPrice: 1200.0m,
            DiscountPercent: 20.0m,
            Status: "ACTIVO"
        );

        var itemResult = await _service.UpdatePriceListItemAsync(itemRequest, 1, "TEST_USER");

        itemResult.IsSuccess.Should().BeTrue();
        itemResult.Value.Should().NotBeNull();

        itemResult.Value.AgreedNetPrice.Should().Be(960.0m);
        itemResult.Value.SupplyItemCode.Should().Be("FILT-ACEITE-001");
    }

    [Fact]
    public async Task Service_CreateOrUpdateSupplyItemAsync_Success()
    {
        var request = new CreateOrUpdateSupplyItemRequest(
            Id: null,
            ItemCode: "BALAT-DEL-001",
            Name: "Juego de Balatas Delanteras Bendix",
            Category: "Frenos",
            UnitOfMeasure: "JGO",
            AverageCost: 2850.0m,
            LastPurchasePrice: 2850.0m,
            MinStock: 4,
            MaxStock: 30,
            CurrentStock: 14,
            HasWarrantyCoverage: true,
            WarrantyDays: 90,
            Status: "ACTIVO"
        );

        var result = await _service.CreateOrUpdateSupplyItemAsync(request, 1, "TEST_USER");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.ItemCode.Should().Be("BALAT-DEL-001");
        result.Value.CurrentStock.Should().Be(14);
    }
}
