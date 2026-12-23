using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.CommercialAgreementsPricing.Dtos;
using Vortex.Application.Features.FreightBilling.Dtos;
using Vortex.Application.Features.YardOperationsYms.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0133ParityTests
{
    private VortexDbContext CreateDbContext(string name, int companyId = 1)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenantMock.Setup(t => t.CurrentUser).Returns("TEST_USER");
        return new VortexDbContext(options, tenantMock.Object);
    }

    private (Mock<ITenantContext>, Mock<ITenantPolicyProvider>) CreateMocks(int companyId = 1)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenantMock.Setup(t => t.CurrentUser).Returns("TEST_USER");

        var policyMock = new Mock<ITenantPolicyProvider>();
        return (tenantMock, policyMock);
    }

    [Fact]
    public async Task AbcCondicionesLlantas_Should_SaveReadUpdateAndDeleteWithLegacyMessages()
    {
        using var db = CreateDbContext("D0133_CondicionesLlantas", 1);
        var (tenantMock, policyMock) = CreateMocks(1);
        var service = new AdvancedTireRfidService(
            db,
            tenantMock.Object,
            policyMock.Object,
            NullLogger<AdvancedTireRfidService>.Instance);

        var created = await service.SaveTireConditionLegacyAsync(new SaveTireConditionLegacyDto(0, "SEMINUEVA TRACCION", "USR_LLANTAS"));
        created.IsSuccess.Should().BeTrue();
        created.Value!.Message.Should().Be($"El registro <b>{created.Value.Id}</b> fue actualizado!.");

        var loaded = await service.GetTireConditionByIdLegacyAsync(created.Value.Id);
        loaded.IsSuccess.Should().BeTrue();
        loaded.Value!.Nombre.Should().Be("SEMINUEVA TRACCION");

        var updated = await service.SaveTireConditionLegacyAsync(new SaveTireConditionLegacyDto(created.Value.Id, "RENOVADA DIRECCION", "USR_LLANTAS"));
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Nombre.Should().Be("RENOVADA DIRECCION");
        updated.Value.Message.Should().Be($"El registro <b>{created.Value.Id}</b> fue actualizado!.");

        var deleted = await service.DeleteTireConditionLegacyAsync(created.Value.Id, "USR_LLANTAS");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("El Registro fue eliminado exitosamente");
    }

    [Fact]
    public async Task AbcConfiguracionConvenioAliados_Should_ValidateRulesCalculatePickupsAndSearch()
    {
        using var db = CreateDbContext("D0133_ConvenioAliados", 1);
        var (tenantMock, policyMock) = CreateMocks(1);
        var service = new CustomerAgreementService(
            db,
            policyMock.Object,
            tenantMock.Object,
            NullLogger<CustomerAgreementService>.Instance,
            Mock.Of<IValidator<CreateCustomerCommercialAgreementDto>>(),
            Mock.Of<IValidator<AuthorizeCustomerCommercialAgreementDto>>(),
            Mock.Of<IValidator<CreateAgreementRouteTariffDto>>(),
            Mock.Of<IValidator<CreatePartnerCarrierAgreementDto>>(),
            Mock.Of<IValidator<CreateDifferentialRateTariffDto>>(),
            Mock.Of<IValidator<CreateB1FreightSettlementDto>>(),
            Mock.Of<IValidator<AuthorizeB1SettlementDto>>());

        var validDate = DateTime.UtcNow.Date;

        var noAlly = await service.SaveAllyPaymentConfigLegacyAsync(
            new SaveAllyAgreementPaymentConfigLegacyRequest(0, 1, 0, null, 10, "CONV-MTY", 5000m, 120m, 450m, validDate, 2, 300m, "USR"));
        noAlly.Error.Should().Be("Es necesario seleccionar un Aliado.");

        var noConv = await service.SaveAllyPaymentConfigLegacyAsync(
            new SaveAllyAgreementPaymentConfigLegacyRequest(0, 1, 5, "ALIADO NORTE", 0, null, 5000m, 120m, 450m, validDate, 2, 300m, "USR"));
        noConv.Error.Should().Be("Es necesario seleccionar un convenio.");

        var badDate = await service.SaveAllyPaymentConfigLegacyAsync(
            new SaveAllyAgreementPaymentConfigLegacyRequest(0, 1, 5, "ALIADO NORTE", 10, "CONV-MTY", 5000m, 120m, 450m, validDate.AddMonths(2), 2, 300m, "USR"));
        badDate.Error.Should().Be("La fecha seleccionada no es valida.");

        var zeroAmt = await service.SaveAllyPaymentConfigLegacyAsync(
            new SaveAllyAgreementPaymentConfigLegacyRequest(0, 1, 5, "ALIADO NORTE", 10, "CONV-MTY", 0m, 120m, 450m, validDate, 2, 300m, "USR"));
        zeroAmt.Error.Should().Be("El importe debe ser mayor a cero.");

        var zeroDiesel = await service.SaveAllyPaymentConfigLegacyAsync(
            new SaveAllyAgreementPaymentConfigLegacyRequest(0, 1, 5, "ALIADO NORTE", 10, "CONV-MTY", 5000m, 0m, 450m, validDate, 2, 300m, "USR"));
        zeroDiesel.Error.Should().Be("Los litros de diesel deben ser mayor a cero.");

        var zeroTolls = await service.SaveAllyPaymentConfigLegacyAsync(
            new SaveAllyAgreementPaymentConfigLegacyRequest(0, 1, 5, "ALIADO NORTE", 10, "CONV-MTY", 5000m, 120m, 0m, validDate, 2, 300m, "USR"));
        zeroTolls.Error.Should().Be("El campo caseta es obligatorio.");

        var saved = await service.SaveAllyPaymentConfigLegacyAsync(
            new SaveAllyAgreementPaymentConfigLegacyRequest(0, 1, 5, "TRANSPORTES ALIADOS", 10, "RUTA NLD-MTY", 5500m, 140m, 890m, validDate, 3, 250m, "USR_COM"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("El registro fué actualizado.");
        saved.Value.ImporteRecolecciones.Should().Be(750m);

        var search = await service.SearchAllyPaymentConfigsLegacyAsync(1, "NLD", "ALIADOS");
        search.IsSuccess.Should().BeTrue();
        search.Value!.Should().ContainSingle(x => x.Id == saved.Value.Id && x.PrecioXRecoleccion == 250m);

        var deleted = await service.DeleteAllyPaymentConfigLegacyAsync(saved.Value.Id, 1, "USR_COM");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("El registro fué eliminado.");
    }

    [Fact]
    public async Task AbcConfiguracionFactura_Should_PreventDuplicateCustomerAndManageDynamicConceptsAndObservations()
    {
        using var db = CreateDbContext("D0133_ConfigFactura", 1);
        var (_, policyMock) = CreateMocks(1);
        var service = new FreightBillingService(db, policyMock.Object, NullLogger<FreightBillingService>.Instance);

        var created = await service.SaveCustomerInvoiceConfigLegacyAsync(new SaveCustomerInvoiceConfigLegacyRequest(
            0, 1, 44, "AUTOMOTRIZ NORTE", "PPD", "99", "G03", "MXN", true, "02", "credito 30 dias", false, 12,
            "Entregar con sello de caseta", "USR_FACT"));
        created.IsSuccess.Should().BeTrue();
        created.Value!.Message.Should().Be($"El registro {created.Value.Id} fue actualizado!.");
        created.Value.CondicionesPago.Should().Be("CREDITO 30 DIAS");
        created.Value.ObjetoImp.Should().Be("02");
        created.Value.Observaciones.Should().Be("Entregar con sello de caseta");

        var duplicate = await service.SaveCustomerInvoiceConfigLegacyAsync(new SaveCustomerInvoiceConfigLegacyRequest(
            0, 1, 44, "AUTOMOTRIZ NORTE", "PPD", "99", "G03", "MXN", false, null, "CONTADO", false, null, null, "USR_FACT"));
        duplicate.IsSuccess.Should().BeFalse();
        duplicate.Error.Should().Be("Ya existe una configuracin para este cliente!");

        var addConceptNoCfg = await service.SaveDynamicConceptLegacyAsync(new SaveInvoiceDynamicConceptLegacyRequest(1, 0, 5, "FLETE", "USR"));
        addConceptNoCfg.Error.Should().Be("Selecciona una configuracin de factura primero");

        var addConceptNoBase = await service.SaveDynamicConceptLegacyAsync(new SaveInvoiceDynamicConceptLegacyRequest(1, created.Value.Id, 0, "FLETE", "USR"));
        addConceptNoBase.Error.Should().Be("Selecciona un concepto base para poder continuar");

        var addConceptNoDesc = await service.SaveDynamicConceptLegacyAsync(new SaveInvoiceDynamicConceptLegacyRequest(1, created.Value.Id, 5, " ", "USR"));
        addConceptNoDesc.Error.Should().Be("Escribe un concepto para poder continuar");

        var dynAdded = await service.SaveDynamicConceptLegacyAsync(
            new SaveInvoiceDynamicConceptLegacyRequest(1, created.Value.Id, 5, "FLETE {FOLIO}", "USR"));
        dynAdded.IsSuccess.Should().BeTrue();
        dynAdded.Value!.Resultado.Should().Be(1);
        dynAdded.Value.Message.Should().Be("El concepto fue agregado exitosamente.");

        var dynUpdated = await service.SaveDynamicConceptLegacyAsync(
            new SaveInvoiceDynamicConceptLegacyRequest(1, created.Value.Id, 5, "FLETE NACIONAL {FOLIO}", "USR"));
        dynUpdated.IsSuccess.Should().BeTrue();
        dynUpdated.Value!.Resultado.Should().Be(2);
        dynUpdated.Value.Message.Should().Be("El concepto fue actualizado exitosamente.");

        var incOnly = await service.UpdateFiscalIncomeConceptOnlyAsync(1, created.Value.Id, 99, "USR");
        incOnly.IsSuccess.Should().BeTrue();
        incOnly.Value!.IdConceptoComprobanteFiscal.Should().Be(99);
        incOnly.Value.ConceptosDinamicos.Should().ContainSingle(c => c.Descripcion == "FLETE NACIONAL {FOLIO}");

        var delDyn = await service.DeleteDynamicConceptLegacyAsync(1, created.Value.Id, 5, "USR");
        delDyn.IsSuccess.Should().BeTrue();

        var deleted = await service.DeleteCustomerInvoiceConfigLegacyAsync(1, created.Value.Id, "USR");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Registro eliminado");
    }

    [Fact]
    public async Task AbcConfiguracionPatios_Should_ProtectOccupiedVinsOnResize_AndEnforceUniqueBlockStallNames()
    {
        using var db = CreateDbContext("D0133_ConfigPatios", 1);
        var (_, policyMock) = CreateMocks(1);
        var service = new YardOperationsYmsService(db, policyMock.Object, NullLogger<YardOperationsYmsService>.Instance);

        var patio = await service.SavePatioLayoutConfigLegacyAsync(
            new SavePatioLayoutConfigLegacyRequest(0, 1, "PATIO NUEVO LAREDO", 2, 2, 3, "USR_YMS"));
        patio.IsSuccess.Should().BeTrue();
        patio.Value!.StatusCode.Should().Be(200);
        patio.Value.Bloques.Should().HaveCount(2);
        patio.Value.Cajones.Should().HaveCount(12);

        // Occupy stall at Block 2, Row 2, Column 3
        var targetStall = patio.Value.Cajones.First(c => c.NoBloque == 2 && c.NoFila == 2 && c.NoCajon == 3);
        var dbSlot = await db.YardParkingBaySlots.FirstAsync(s => s.Id == targetStall.Id);
        dbSlot.OccupancyStatus = "OCCUPIED";
        dbSlot.CurrentVehicleVin = "3HGCM82633A004352";
        await db.SaveChangesAsync();

        // Attempting resize that excludes occupied slot must fail listing the VIN
        var shrinkBlocked = await service.SavePatioLayoutConfigLegacyAsync(
            new SavePatioLayoutConfigLegacyRequest(patio.Value.Id, 1, "PATIO NUEVO LAREDO", 1, 2, 3, "USR_YMS"));
        shrinkBlocked.IsSuccess.Should().BeFalse();
        shrinkBlocked.Error.Should().Contain("VIN: 3HGCM82633A004352 se encuentra en el Bloque 2, Cajón 3, Fila 2");

        // Block & Stall rename rules
        var block1 = patio.Value.Bloques.First(b => b.NoBloque == 1);
        var block2 = patio.Value.Bloques.First(b => b.NoBloque == 2);

        var sameNameBlk = await service.RenamePatioBlockLegacyAsync(
            new RenamePatioBlockLegacyRequest(patio.Value.Id, block1.Id, block1.NoBloque, 1, block1.Nombre, block1.Nombre, "USR"));
        sameNameBlk.Error.Should().Be("No hubo cambios en el nombre del Bloque");

        var dupBlk = await service.RenamePatioBlockLegacyAsync(
            new RenamePatioBlockLegacyRequest(patio.Value.Id, block1.Id, block1.NoBloque, 1, block1.Nombre, block2.Nombre, "USR"));
        dupBlk.Error.Should().Be("Ya existe un Bloque con ese nombre, favor de elegir uno único");

        var renamedBlk = await service.RenamePatioBlockLegacyAsync(
            new RenamePatioBlockLegacyRequest(patio.Value.Id, block1.Id, block1.NoBloque, 1, block1.Nombre, "ZONA EXPORTACION", "USR"));
        renamedBlk.IsSuccess.Should().BeTrue();
        renamedBlk.Value!.Nombre.Should().Be("ZONA EXPORTACION");

        var stall1 = patio.Value.Cajones.First(c => c.ZoneBlockId == block1.Id && c.NoCajon == 1 && c.NoFila == 1);
        var stall2 = patio.Value.Cajones.First(c => c.ZoneBlockId == block1.Id && c.NoCajon == 2 && c.NoFila == 1);

        var sameStall = await service.RenamePatioStallLegacyAsync(
            new RenamePatioStallLegacyRequest(patio.Value.Id, stall1.Id, stall1.NoCajon, 1, stall1.Nombre, stall1.Nombre, "USR"));
        sameStall.Error.Should().Be("No hubo cambios en el nombre del Cajón");

        var dupStall = await service.RenamePatioStallLegacyAsync(
            new RenamePatioStallLegacyRequest(patio.Value.Id, stall1.Id, stall1.NoCajon, 1, stall1.Nombre, stall2.Nombre, "USR"));
        dupStall.Error.Should().Be("Ya existe un Cajón con ese nombre, favor de elegir uno único");

        var renamedStall = await service.RenamePatioStallLegacyAsync(
            new RenamePatioStallLegacyRequest(patio.Value.Id, stall1.Id, stall1.NoCajon, 1, stall1.Nombre, "EXP-01", "USR"));
        renamedStall.IsSuccess.Should().BeTrue();
        renamedStall.Value!.Nombre.Should().Be("EXP-01");

        // Deleting occupied patio must fail until vacated
        var blockedDelete = await service.DeletePatioLayoutConfigLegacyAsync(patio.Value.Id, 1, "USR");
        blockedDelete.IsSuccess.Should().BeFalse();

        dbSlot.OccupancyStatus = "AVAILABLE";
        dbSlot.CurrentVehicleVin = null;
        await db.SaveChangesAsync();

        var deletedOk = await service.DeletePatioLayoutConfigLegacyAsync(patio.Value.Id, 1, "USR");
        deletedOk.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task AbcConfiguracionPlantillaPdfCotizaciones_Should_ValidateTermsAndTrailerCostMatrix()
    {
        using var db = CreateDbContext("D0133_PlantillaPdfCot", 1);
        var (_, policyMock) = CreateMocks(1);
        var service = new CommercialAgreementsPricingService(db, policyMock.Object, NullLogger<CommercialAgreementsPricingService>.Instance);

        var emptyTerms = await service.SaveQuotationPdfTermsLegacyAsync(1, new SaveQuotationPdfTermsLegacyRequest(string.Empty, "USR_COM"));
        emptyTerms.Error.Should().Be("Para guardar, el campo de terminos y condiciones no debe estár vacío.");

        var savedTerms = await service.SaveQuotationPdfTermsLegacyAsync(
            1, new SaveQuotationPdfTermsLegacyRequest("Vigencia de 15 días hábiles.", "USR_COM"));
        savedTerms.IsSuccess.Should().BeTrue();
        savedTerms.Value!.Message.Should().Be("Guardado correctamente.");

        var loadedTerms = await service.GetQuotationPdfTermsLegacyAsync(1);
        loadedTerms.Value!.TerminosYCondiciones.Should().Be("Vigencia de 15 días hábiles.");

        var noAcc = await service.SaveQuotationTrailerCostLegacyAsync(1, new SaveQuotationPdfTrailerCostLegacyRequest(0, "", "Desc", 100m, 200m, 300m, "USR"));
        noAcc.Error.Should().Be("El campo <b>Accesoriales Aplicables</b> es requerido");

        var noDesc = await service.SaveQuotationTrailerCostLegacyAsync(1, new SaveQuotationPdfTrailerCostLegacyRequest(0, "ESTADIA", "", 100m, 200m, 300m, "USR"));
        noDesc.Error.Should().Be("El campo <b>Descripción</b> es requerido");

        var no35 = await service.SaveQuotationTrailerCostLegacyAsync(1, new SaveQuotationPdfTrailerCostLegacyRequest(0, "ESTADIA", "Por hora", 0m, 200m, 300m, "USR"));
        no35.Error.Should().Be("El campo <b>3.5 TON</b> es requerido");

        var noRabon = await service.SaveQuotationTrailerCostLegacyAsync(1, new SaveQuotationPdfTrailerCostLegacyRequest(0, "ESTADIA", "Por hora", 150m, 0m, 300m, "USR"));
        noRabon.Error.Should().Be("El campo <b>RABÓN</b> es requerido");

        var noPlat = await service.SaveQuotationTrailerCostLegacyAsync(1, new SaveQuotationPdfTrailerCostLegacyRequest(0, "ESTADIA", "Por hora", 150m, 250m, 0m, "USR"));
        noPlat.Error.Should().Be("El campo <b>CAJA 53/PLATAFORMA</b> es requerido");

        var savedCost = await service.SaveQuotationTrailerCostLegacyAsync(
            1, new SaveQuotationPdfTrailerCostLegacyRequest(0, "MANIOBRA", "Carga/Descarga", 1200m, 1800m, 2600m, "USR"));
        savedCost.IsSuccess.Should().BeTrue();

        var fetchedCost = await service.GetQuotationTrailerCostByIdLegacyAsync(1, savedCost.Value!.Id);
        fetchedCost.IsSuccess.Should().BeTrue();
        fetchedCost.Value!.Plataforma.Should().Be(2600m);

        var deletedCost = await service.DeleteQuotationTrailerCostLegacyAsync(1, savedCost.Value.Id, "USR");
        deletedCost.IsSuccess.Should().BeTrue();
        deletedCost.Value.Should().Be("Configuración eliminada correctamente.");
    }
}
