using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.CommercialAgreementsPricing.Dtos;
using Vortex.Application.Features.Procurement;
using Vortex.Application.Features.Procurement.DTOs;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Features.Treasury.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Vortex.PacEmulator.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0137ParityTests
{
    private static (VortexDbContext Db, ITenantPolicyProvider PolicyProvider) CreateContextAndPolicy(string scopeName)
    {
        var dbName = $"{scopeName}_{Guid.NewGuid()}";
        var options = new DbContextOptionsBuilder<VortexDbContext>().UseInMemoryDatabase(dbName).Options;
        var db = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddDbContext<VortexDbContext>(o => o.UseInMemoryDatabase(dbName));
        services.AddTransient<DefaultTripProfitabilityPolicy>();
        services.AddTransient<StrictProfileTripProfitabilityPolicy>();
        services.AddTransient<DefaultCommercialPricingPolicy>();
        services.AddTransient<StrictProfileCommercialPricingPolicy>();
        services.AddTransient<DefaultSupplierProcurementPolicy>();
        services.AddTransient<StrictProfileSupplierProcurementPolicy>();
        services.AddTransient<DefaultTreasuryPolicy>();
        services.AddTransient<StrictProfileTreasuryPolicy>();

        var policyProvider = new TenantPolicyProvider(services.BuildServiceProvider());
        return (db, policyProvider);
    }

    [Fact]
    public async Task AbcCostosViajeV2_Should_ValidateDateAndCurrency_UpsertById_AndDelete()
    {
        var (db, policy) = CreateContextAndPolicy("D0137_CostosViajeV2");
        using var _ = db;
        var service = new TripProfitabilityService(db, policy);

        var badDate = await service.SaveTripCostMatrixV2LegacyAsync(2, new SaveTripCostMatrixV2LegacyRequest(
            0, 2.1m, 1.8m, 0.9m, 0.7m, 150m, 80m, 20m, "", 4, "B", 3.5m, true, "TRACTO",
            1.9m, 0.8m, 3.1m, 2.6m, 1.1m, 0.9m, "FORANEO", "PROPIO", 100m, 500m, "MXN", "USR", 2), "USR");
        badDate.IsSuccess.Should().BeFalse();
        badDate.Error.Should().Be("El campo fecha \"a partir de:\" es obligatorio. Se debe de capturar una fecha valida");

        var noCurrency = await service.SaveTripCostMatrixV2LegacyAsync(2, new SaveTripCostMatrixV2LegacyRequest(
            0, 2.1m, 1.8m, 0.9m, 0.7m, 150m, 80m, 20m, "2026-05-01", 4, "B", 3.5m, true, "TRACTO",
            1.9m, 0.8m, 3.1m, 2.6m, 1.1m, 0.9m, "FORANEO", "PROPIO", 100m, 500m, "", "USR", 2), "USR");
        noCurrency.IsSuccess.Should().BeFalse();
        noCurrency.Error.Should().Be("Favor de seleccionar la moneda.");

        var created = await service.SaveTripCostMatrixV2LegacyAsync(2, new SaveTripCostMatrixV2LegacyRequest(
            0, 2.2m, 1.9m, 0.95m, 0.75m, 180m, 75m, 25m, "2026-05-01", 4, "FED-B", 3.7m, true, "FULL",
            2.0m, 0.85m, 3.2m, 2.7m, 1.2m, 1.0m, "FORANEO", "PROPIO", 120m, 850m, "USD", "USR", 2), "USR");
        created.IsSuccess.Should().BeTrue();
        created.Value!.Message.Should().Be("Tarifas Guardadas Correctamente");
        created.Value.KmMinimos.Should().Be(120m);
        created.Value.KmMaximos.Should().Be(850m);
        created.Value.Moneda.Should().Be("USD");

        var updated = await service.SaveTripCostMatrixV2LegacyAsync(2, new SaveTripCostMatrixV2LegacyRequest(
            created.Value.Id, 2.4m, 2.0m, 1.0m, 0.8m, 190m, 70m, 30m, "2026-05-10", 4, "FED-E", 3.9m, false, "SENCILLO",
            2.1m, 0.9m, 3.3m, 2.8m, 1.3m, 1.1m, "LOCAL", "PROPIO", 150m, 900m, "MXN", "USR", 2), "USR");
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Id.Should().Be(created.Value.Id);
        updated.Value.KmMinimos.Should().Be(150m);
        updated.Value.Moneda.Should().Be("MXN");

        var list = await service.ListTripCostMatricesV2LegacyAsync(2);
        list.Value.Should().ContainSingle(x => x.Id == created.Value.Id);

        var deleted = await service.DeleteTripCostMatrixV2LegacyAsync(2, created.Value.Id, "USR");
        deleted.IsSuccess.Should().BeTrue();

        var afterDelete = await service.GetTop1TripCostMatrixV2LegacyAsync(2);
        afterDelete.Value.Should().BeNull();
    }

    [Fact]
    public async Task AbcCotizacion_Should_ValidateFields_EnforceDynamicAuthAndConvertToAgreement()
    {
        var (db, policy) = CreateContextAndPolicy("D0137_Cotizacion");
        using var _ = db;
        db.TenantBusinessRules.Add(new TenantBusinessRule(3, "AUTORIZA_COTIZACIONES_VENTA", "1", true, "SEED"));
        await db.SaveChangesAsync();

        var service = new CommercialAgreementsPricingService(
            db, policy, NullLogger<CommercialAgreementsPricingService>.Instance);

        var noClave = await service.SaveSalesQuotationLegacyAsync(3, new SaveSalesQuotationLegacyRequest(
            0, "", "Cot", "2026-05-01", "2026-05-31", "LOG", 10, "Cli SA", "A", "NL", "MTY", 1, "MTY", 2, "CDMX",
            "MXN", 1000m, 160m, 40m, 1120m, 0m, 0m, "N", 1, "Ley", "30D", "DED", "REP", "2", "USR", 3), "USR");
        noClave.Error.Should().Be("Clave es requerido");

        var noCliente = await service.SaveSalesQuotationLegacyAsync(3, new SaveSalesQuotationLegacyRequest(
            0, "COT-01", "Cotizacion Norte", "2026-05-01", "2026-05-31", "LOG", 0, "", "A", "NL", "MTY", 1, "MTY", 2, "CDMX",
            "MXN", 1000m, 160m, 40m, 1120m, 0m, 0m, "N", 1, "Ley", "30D", "DED", "REP", "2", "USR", 3), "USR");
        noCliente.Error.Should().Be("Cliente es requerido");

        var saved = await service.SaveSalesQuotationLegacyAsync(3, new SaveSalesQuotationLegacyRequest(
            0, "COT-01", "Cotizacion Norte", "2026-05-01", "2026-05-31", "LOG", 10, "Cliente Norte SA", "CN",
            "NL", "MTY", 1, "MTY", 2, "CDMX", "MXN", 10000m, 1600m, 400m, 11200m, 5m, 500m, "Notas",
            1, "Vigencia 30 dias", "CONTADO", "FLETE DEDICADO", "REP-1", "2", "USR", 3), "USR");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("Registro Guardado.");

        var amt = await service.SaveSalesQuotationAmountLegacyAsync(3, new SaveSalesQuotationAmountLegacyRequest(
            0, saved.Value.Id, null, 5, 1, 5000m, 800m, 16m, 200m, 4m, "MXN", 5600m, "FLETE", "USR"), "USR");
        amt.IsSuccess.Should().BeTrue();

        var route = await service.SaveSalesQuotationRouteLegacyAsync(3, new SaveSalesQuotationRouteLegacyRequest(
            0, saved.Value.Id, 10, 1, "MTY", 2, "CDMX", 5000m, 800m, 200m, 0m, 0m, 5600m, "MXN", "Ruta principal", "USR"), "USR");
        route.IsSuccess.Should().BeTrue();

        var unauthorized = await service.AuthorizeSalesQuotationLegacyAsync(
            3, new AuthorizeSalesQuotationLegacyRequest(saved.Value.Id, 55, "OPERADOR", 3), "OPERADOR");
        unauthorized.IsSuccess.Should().BeFalse();
        unauthorized.Error.Should().Be("No cuenta con el permiso para autorizar cotizaciones. Favor de revisar.");

        var convBlocked = await service.ConvertSalesQuotationToAgreementLegacyAsync(3, saved.Value.Id, "OPERADOR");
        convBlocked.IsSuccess.Should().BeFalse();
        convBlocked.Error.Should().Be("No tiene la autorización para convertir a Convenio. Revise.");

        db.UserPermissionOverrides.Add(new UserPermissionOverride(
            0, 77, 3, null, "PERMITIR_AUTORIZA_COTIZACIONES_VENTA", true));
        await db.SaveChangesAsync();

        var authorized = await service.AuthorizeSalesQuotationLegacyAsync(
            3, new AuthorizeSalesQuotationLegacyRequest(saved.Value.Id, 77, "DIR_COMERCIAL", 3), "DIR_COMERCIAL");
        authorized.IsSuccess.Should().BeTrue();
        authorized.Value!.Autorizado.Should().BeTrue();
        authorized.Value.Message.Should().Be("Autorización guardada.");

        var converted = await service.ConvertSalesQuotationToAgreementLegacyAsync(3, saved.Value.Id, "DIR_COMERCIAL");
        converted.IsSuccess.Should().BeTrue();
        converted.Value!.AgreementFolio.Should().Be("COT-01-CONV");

        var deleted = await service.DeleteSalesQuotationLegacyAsync(3, saved.Value.Id, "DIR_COMERCIAL");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Registro eliminado.");
    }

    [Fact]
    public async Task AbcCotizacionArticulo_Should_SaveUppercaseObservationsAndSoftDelete()
    {
        var (db, policy) = CreateContextAndPolicy("D0137_CotArticulo");
        using var _ = db;
        var service = new ProcurementSupplierService(
            db, policy, NullLogger<ProcurementSupplierService>.Instance);

        var saved = await service.SaveProductQuotationLegacyAsync(4, new SaveProductSupplierQuotationLegacyRequest(
            0, 22, 305, 485.50m, "MXN", "Filtro diesel OEM", "2026-05-01", "2026-06-30", "entrega inmediata en patio", "COMP", 4), "COMP");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Observaciones.Should().Be("ENTREGA INMEDIATA EN PATIO");
        saved.Value.Message.Should().Be($"Cotizacion {saved.Value.Id} Guardada");

        var list = await service.GetProductQuotationsLegacyAsync(4, 305);
        list.Value.Should().ContainSingle(x => x.IdProveedor == 22 && x.Precio == 485.50m);

        var deleted = await service.DeleteProductQuotationLegacyAsync(4, saved.Value.Id, "COMP");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be($"El registro <b>{saved.Value.Id}</b> fue eliminado!.");

        var remaining = await service.GetProductQuotationsLegacyAsync(4, 305);
        remaining.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcCotizacionesProveedores_Should_EnforceRequiredFieldsLimitAndAuthDeleteBlock()
    {
        var (db, policy) = CreateContextAndPolicy("D0137_CotProv");
        using var _ = db;

        var req = new PurchaseRequisition { CompanyId = 5, Folio = "REQ-0001", CreatedBy = "SEED" };
        db.PurchaseRequisitions.Add(req);
        db.TenantBusinessRules.Add(new TenantBusinessRule(5, "MAX_COTIZACIONES_POR_REQUISICION", "1", true, "SEED"));
        await db.SaveChangesAsync();

        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(5);
        tenantMock.Setup(t => t.CurrentUser).Returns("COMPRAS");

        var service = new ProcurementService(
            db, policy, tenantMock.Object,
            new CreatePurchaseRequisitionRequestValidator(),
            new CreateVendorQuotationRequestValidator(),
            new CreateProcurementOrderRequestValidator(),
            new ApproveProcurementOrderRequestValidator());

        var badDate = await service.SaveVendorQuotationLegacyAsync(5, new SaveVendorQuotationLegacyRequest(
            0, 1, req.Id, 11, "Prov 1", "", "Obs", "MXN"), "COMPRAS");
        badDate.Error.Should().Be("El campo Fecha es requerido.");

        var noReq = await service.SaveVendorQuotationLegacyAsync(5, new SaveVendorQuotationLegacyRequest(
            0, 1, 0, 11, "Prov 1", "2026-05-01", "Obs", "MXN"), "COMPRAS");
        noReq.Error.Should().Be("El campo Requisición es requerido.");

        var noProv = await service.SaveVendorQuotationLegacyAsync(5, new SaveVendorQuotationLegacyRequest(
            0, 1, req.Id, 0, "", "2026-05-01", "Obs", "MXN"), "COMPRAS");
        noProv.Error.Should().Be("El campo Proveedor es requerido.");

        var first = await service.SaveVendorQuotationLegacyAsync(5, new SaveVendorQuotationLegacyRequest(
            0, 1001, req.Id, 11, "Proveedor Uno", "2026-05-01", "Cotizacion 1", "MXN",
            new List<SaveVendorQuotationDetailLegacyRequest>
            {
                new(0, 1, 2, 50, "ART-50", "Llanta 22.5", 4m, 6200m, 1, "Entrega en MTY")
            }), "COMPRAS");
        first.IsSuccess.Should().BeTrue();
        first.Value!.Message.Should().Be($"Cotización guardada con el ID {first.Value.Id}");
        first.Value.Detalle.Should().ContainSingle(d => d.IdArticulo == 50 && d.Observacion == "Entrega en MTY");

        var secondBlocked = await service.SaveVendorQuotationLegacyAsync(5, new SaveVendorQuotationLegacyRequest(
            0, 1002, req.Id, 12, "Proveedor Dos", "2026-05-02", "Cotizacion 2", "MXN"), "COMPRAS");
        secondBlocked.IsSuccess.Should().BeFalse();
        secondBlocked.Error.Should().Be("No se puede guardar la cotización. Se alcanzó el limite de cotizaciones en una requisicion.");

        var auth = await service.AuthorizeVendorQuotationLegacyAsync(5, first.Value.Id, "GERENTE");
        auth.IsSuccess.Should().BeTrue();
        auth.Value!.Estatus.Should().Be("AUTORIZADO");

        var blockedDelete = await service.DeleteVendorQuotationLegacyAsync(5, first.Value.Id, "COMPRAS");
        blockedDelete.IsSuccess.Should().BeFalse();
        blockedDelete.Error.Should().Be("No se puede eliminar la cotización. Ya se encuentra autorizada.");
    }

    [Fact]
    public async Task AbcCuentaBanco_Should_ValidateDigitsAccountingUsdLayoutCollisionsAndMovementDelete()
    {
        var (db, policy) = CreateContextAndPolicy("D0137_CuentaBanco");
        using var _ = db;

        db.TenantBusinessRules.Add(new TenantBusinessRule(
            6, "GENERA.POLIZAS.POR.BANCO.GASTOSYANTICIPOS", "1", true, "SEED"));
        await db.SaveChangesAsync();

        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(6);
        tenantMock.Setup(t => t.CurrentUser).Returns("TESORERIA");

        var service = new TreasuryService(
            db, policy, tenantMock.Object, new PacTimbradoEmulatorService(),
            NullLogger<TreasuryService>.Instance,
            new CreateBankAccountValidator(), new CreateBankMovementValidator(),
            new ReconcileBankMovementValidator(), new CreatePaymentComplementValidator());

        var badDigits = await service.SaveBankAccountLegacyAsync(6, new SaveBankAccountLegacyRequest(
            0, 1, "BBVA", "123-ABC", "012180001234567890", "PESOS", "Contacto", "811", "0", "Com", "ACTIVO",
            "BBVA MXN", "CHEQUES", "102-01-01", "", "BBVA-MOV", true, "2026-01-01", 50000m, 1, 1, false,
            true, true, false, false, true, true, true, true, true, false, false), "TESORERIA");
        badDigits.Error.Should().Be("La cuenta bancaria solo debe contener números.");

        var missingAcct = await service.SaveBankAccountLegacyAsync(6, new SaveBankAccountLegacyRequest(
            0, 1, "BBVA", "0123456789", "012180001234567890", "PESOS", "", "", "", "", "ACTIVO",
            "BBVA MXN", "CHEQUES", "", "", "", false, null, 0m, null, null, false,
            true, false, false, false, false, false, false, false, false, false, false), "TESORERIA");
        missingAcct.Error.Should().Be("Cuenta contable es requerida.");

        var missingUsdComp = await service.SaveBankAccountLegacyAsync(6, new SaveBankAccountLegacyRequest(
            0, 1, "BBVA", "0123456789", "012180001234567890", "DOLARES", "", "", "", "", "ACTIVO",
            "BBVA USD", "CHEQUES", "102-02-01", "", "", false, null, 0m, null, null, false,
            false, false, false, false, false, false, true, false, false, false, false), "TESORERIA");
        missingUsdComp.Error.Should().Be("Cuenta complementaria es requerida.");

        var firstAcct = await service.SaveBankAccountLegacyAsync(6, new SaveBankAccountLegacyRequest(
            0, 1, "BBVA", "9876543210", "012180009876543210", "PESOS", "", "", "", "", "ACTIVO",
            "BBVA PRINCIPAL", "CHEQUES", "102-01-01", "", "", false, "2026-01-01", 100000m, 1, 1, false,
            true, false, false, false, false, false, true, true, false, false, false), "TESORERIA");
        firstAcct.IsSuccess.Should().BeTrue();
        firstAcct.Value!.Message.Should().Be($"El registro {firstAcct.Value.Id} fue actualizado!.");

        var repeatWithoutLayout = await service.SaveBankAccountLegacyAsync(6, new SaveBankAccountLegacyRequest(
            0, 1, "BBVA", "9876543210", "012180009876543210", "PESOS", "", "", "", "", "ACTIVO",
            "BBVA DUP", "CHEQUES", "102-01-02", "", "", false, null, 0m, 1, 1, false,
            true, false, false, false, false, false, false, false, false, false, false), "TESORERIA");
        repeatWithoutLayout.Error.Should().Be("No puede repetir la cuenta si no ha configurado un layout en la registrada previamente.");

        var updLayout = await service.SaveBankAccountLegacyAsync(6, new SaveBankAccountLegacyRequest(
            firstAcct.Value.Id, 1, "BBVA", "9876543210", "012180009876543210", "PESOS", "", "", "", "", "ACTIVO",
            "BBVA PRINCIPAL", "CHEQUES", "102-01-01", "", "", false, "2026-01-01", 100000m, 1, 1, false,
            true, false, false, false, false, false, true, true, false, false, false,
            new List<BankAccountLayoutSelectionDto> { new("ANTICIPOS GASTOS", 10) }), "TESORERIA");
        updLayout.IsSuccess.Should().BeTrue();

        var sameLayoutDup = await service.SaveBankAccountLegacyAsync(6, new SaveBankAccountLegacyRequest(
            0, 1, "BBVA", "9876543210", "012180009876543210", "PESOS", "", "", "", "", "ACTIVO",
            "BBVA DUP2", "CHEQUES", "102-01-02", "", "", false, null, 0m, 1, 1, false,
            true, false, false, false, false, false, false, false, false, false, false,
            new List<BankAccountLayoutSelectionDto> { new("ANTICIPOS GASTOS", 10) }), "TESORERIA");
        sameLayoutDup.Error.Should().Be("Para registrar la cuenta debe elegir un layot diferente al anterior");

        var diffLayoutOk = await service.SaveBankAccountLegacyAsync(6, new SaveBankAccountLegacyRequest(
            0, 1, "BBVA", "9876543210", "012180009876543210", "PESOS", "", "", "", "", "ACTIVO",
            "BBVA PROV", "CHEQUES", "102-01-02", "", "", false, null, 0m, 1, 1, false,
            true, false, false, false, false, false, false, false, false, false, false,
            new List<BankAccountLayoutSelectionDto> { new("ANTICIPOS GASTOS", 25) }), "TESORERIA");
        diffLayoutOk.IsSuccess.Should().BeTrue();

        var mov = new BankMovement(0, 6, firstAcct.Value.Id, "MOV-001", "EGRESO", "PAGO", 500m, "Prueba", "REF-1");
        db.BankMovements.Add(mov);
        await db.SaveChangesAsync();

        var blockedDel = await service.DeleteBankAccountLegacyAsync(6, firstAcct.Value.Id, "TESORERIA");
        blockedDel.IsSuccess.Should().BeFalse();
        blockedDel.Error.Should().Be("No es posible eliminar la cuenta ya que se encuentra relacionada a un movimiento bancario");

        mov.IsDeleted = true;
        await db.SaveChangesAsync();

        var delOk = await service.DeleteBankAccountLegacyAsync(6, firstAcct.Value.Id, "TESORERIA");
        delOk.IsSuccess.Should().BeTrue();
        delOk.Value.Should().Be("El registro fue eliminado!.");
    }
}
