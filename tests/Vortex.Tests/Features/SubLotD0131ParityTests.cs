using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.BillingAndSat.DTOs;
using Vortex.Application.Features.DriverTravelExpenses.Dtos;
using Vortex.Application.Features.VendorAccountsPayableMatching.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0131ParityTests
{
    private VortexDbContext CreateDbContext(string name)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    private Mock<ITenantPolicyProvider> CreatePolicyMock() => new();

    [Fact]
    public async Task AbcComplementoPago_Should_ValidateRequiredFields_CalculateExchangeEquivalenceAndTaxes_AndSoftDelete()
    {
        using var db = CreateDbContext("D0131_ComplementoPago");
        var policyMock = CreatePolicyMock();
        var service = new CustomerPaymentApplicationService(
            db,
            NullLogger<CustomerPaymentApplicationService>.Instance,
            new RegisterCustomerBankDepositValidator(),
            new ReconcileDepositSpeiValidator(),
            new CreateCustomerPaymentApplicationValidator(),
            new GeneratePaymentComplementRepValidator(),
            policyMock.Object);

        var noAcct = await service.SavePaymentComplementLegacyAsync(
            new SavePaymentComplementLegacyRequest(0, 1, 0, 10, "CLIENTE", null, null, null, "03", "MXN", 1m, 1160m, DateTime.UtcNow, "REF1", false, false, "PAG", null, "USR"), 1);
        noAcct.IsSuccess.Should().BeFalse();
        noAcct.Error.Should().Be("Debe tener una cuenta seleccionada.");

        var badTc = await service.SavePaymentComplementLegacyAsync(
            new SavePaymentComplementLegacyRequest(0, 1, 5, 10, "CLIENTE", null, null, null, "03", "MXN", 0m, 1160m, DateTime.UtcNow, "REF1", false, false, "PAG", null, "USR"), 1);
        badTc.IsSuccess.Should().BeFalse();
        badTc.Error.Should().Be("El tipo de cambio no es válido.");

        var badRef = await service.SavePaymentComplementLegacyAsync(
            new SavePaymentComplementLegacyRequest(0, 1, 5, 10, "CLIENTE", null, null, null, "03", "MXN", 1m, 1160m, DateTime.UtcNow, "", false, false, "PAG", null, "USR"), 1);
        badRef.IsSuccess.Should().BeFalse();
        badRef.Error.Should().Be("El campo Folio/Referencia es Requerido.");

        // MXN payment paying USD invoice at TipoCambioFactura = 20.00 -> Equivalencia = 1 / 20 = 0.05
        var partidas = new List<PaymentComplementInvoiceLineInput>
        {
            new(
                1001,
                "UUID-FACTURA-USD-1",
                "F",
                "101",
                "USD",
                20.00m,
                2320m,
                1160m,
                1000m,
                1160m,
                0m,
                0m,
                0m,
                new List<PaymentComplementInvoiceTaxRateInput>
                {
                    new("002", 0.16m, false),
                    new("002", 0.04m, true)
                })
        };

        var saved = await service.SavePaymentComplementLegacyAsync(
            new SavePaymentComplementLegacyRequest(
                0, 1, 5, 10, "IMPORTADORA SA", "CTA-CLI", "CLABE-P", "CLABE-T",
                "03", "MXN", 1m, 1160m, DateTime.UtcNow, "SPEI-7788", false, true, "PAG", partidas, "USR_TESORERIA"), 1);

        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("Se guardó el complemento de pago.");
        saved.Value.Doctos.Should().ContainSingle();
        var doc = saved.Value.Doctos[0];
        doc.MonedaDR.Should().Be("USD");
        doc.EquivalenciaDR.Should().Be(0.05m);
        doc.ImpSaldoInsoluto.Should().Be(1160m);

        var deleted = await service.DeletePaymentComplementLegacyAsync(saved.Value.Id, 1, "USR_TESORERIA");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("El registro se eliminó correctamente.");
    }

    [Fact]
    public async Task AbcComprobacionGastos_Should_SaveProofWithTaxLineBreakdown_AndUnlinkCfdi()
    {
        using var db = CreateDbContext("D0131_ComprobacionGastos");
        var service = new DriverTravelExpenseService(
            db,
            CreatePolicyMock().Object,
            NullLogger<DriverTravelExpenseService>.Instance);

        var saved = await service.SaveExpenseProofLegacyAsync(new SaveExpenseProofLegacyRequest(
            0, 10, 501, 20, 30, 5, "FACTURA", "F-909", DateTime.UtcNow,
            "GAS850101XYZ", "GASOLINERA DEL NORTE", "CARGA RUTA", 1000m, 1160m, true, false, false, "USR_LIQ"), 1);

        saved.Id.Should().BeGreaterThan(0);
        saved.Message.Should().Be($" Gasto {saved.Id} Guardado.");

        var proofEntity = await db.TravelExpenseProofs.FirstAsync(x => x.Id == saved.Id);
        proofEntity.FiscalUuid = "CFDI-UUID-1234";
        await db.SaveChangesAsync();

        var (taxOk, taxMsg, taxLine) = await service.AddExpenseProofTaxLineAsync(new AddExpenseProofTaxRequest(
            saved.Id, "IVA", 1, 16m, null, 1160m, "USR_LIQ"), 1);

        taxOk.Should().BeTrue();
        taxMsg.Should().Be($"Impuesto {taxLine!.Id} Guardado");
        taxLine.Importe.Should().Be(160m);

        var refreshedProof = await db.TravelExpenseProofs.FirstAsync(x => x.Id == saved.Id);
        refreshedProof.IvaAmount.Should().Be(160m);

        var unlinkMsg = await service.UnlinkCfdiFromExpenseProofAsync(saved.Id, "USR_LIQ", 1);
        unlinkMsg.Should().Be(" Tipo de Gasto Desligado CFDI.");

        refreshedProof = await db.TravelExpenseProofs.FirstAsync(x => x.Id == saved.Id);
        refreshedProof.FiscalUuid.Should().BeNull();

        var (delTaxOk, delTaxMsg) = await service.DeleteExpenseProofTaxLineAsync(taxLine.Id, "USR_LIQ", 1);
        delTaxOk.Should().BeTrue();
        delTaxMsg.Should().Be($"El registro <b>{taxLine.Id}</b> fue Cancelado!.");

        var delProofMsg = await service.DeleteExpenseProofLegacyAsync(saved.Id, false, "USR_LIQ", 1);
        delProofMsg.Should().Be($" Tipo de Gasto {saved.Id} Eliminado.");
    }

    [Fact]
    public async Task AbcComprobacionGastosSinGViaje_Should_EnforceAutorizadoLock_AndSaveDeleteWithoutTrip()
    {
        using var db = CreateDbContext("D0131_ComprobacionSinViaje");
        var service = new DriverTravelExpenseService(
            db,
            CreatePolicyMock().Object,
            NullLogger<DriverTravelExpenseService>.Instance);

        var created = await service.SaveExpenseProofLegacyAsync(new SaveExpenseProofLegacyRequest(
            0, 0, null, 88, 12, 3, "RECIBO", "R-12", DateTime.UtcNow,
            null, "CASETAS Y VIATICOS", "GASTO SIN VIAJE", 500m, 500m, false, true, true, "USR_OPS"), 1);

        created.Id.Should().BeGreaterThan(0);
        created.Message.Should().Be("Guardado Correctamente");

        var entity = await db.TravelExpenseProofs.FirstAsync(x => x.Id == created.Id);
        entity.Status = ExpenseProofStatus.AUTORIZADO_CONTABILIDAD;
        await db.SaveChangesAsync();

        var lockedUpdate = await service.SaveExpenseProofLegacyAsync(new SaveExpenseProofLegacyRequest(
            created.Id, 0, null, 88, 12, 3, "RECIBO", "R-12", DateTime.UtcNow,
            null, "INTENTO EDITAR", "MOD", 999m, 999m, false, true, true, "USR_OPS"), 1);

        lockedUpdate.Message.Should().Be("No se pudo guardar, por favor contacte a soporte");

        var deletedMsg = await service.DeleteExpenseProofLegacyAsync(created.Id, true, "USR_OPS", 1);
        deletedMsg.Should().Be("Eliminado Correctamente");
    }

    [Fact]
    public async Task AbcConceptosComprobanteFiscal_Should_ValidateSatCodeAccountAndIncomeExpense_AndManageExternalSystems()
    {
        using var db = CreateDbContext("D0131_FiscalConcepts");
        var service = new BillingAndSatPaymentService(
            db,
            CreatePolicyMock().Object,
            NullLogger<BillingAndSatPaymentService>.Instance);

        var noSat = await service.SaveBillingConceptLegacyAsync(1, new SaveFiscalConceptLegacyCommand(
            0, "", "FLETE", 10, "4000-01", null, "E48", 0.16m, 0.04m, true, "02", "SAP-1", true, false, 1, true, "USR"));
        noSat.IsSuccess.Should().BeFalse();
        noSat.Error.Should().Be("El código del sat es obligatorio.");

        var noAcc = await service.SaveBillingConceptLegacyAsync(1, new SaveFiscalConceptLegacyCommand(
            0, "78101802", "FLETE", null, null, null, "E48", 0.16m, 0.04m, true, "02", "SAP-1", true, false, 1, true, "USR"));
        noAcc.IsSuccess.Should().BeFalse();
        noAcc.Error.Should().Be("La cuenta contable es obligatoria.");

        var noType = await service.SaveBillingConceptLegacyAsync(1, new SaveFiscalConceptLegacyCommand(
            0, "78101802", "FLETE", 10, "4000-01", null, "E48", 0.16m, 0.04m, true, "02", "SAP-1", false, false, 1, true, "USR"));
        noType.IsSuccess.Should().BeFalse();
        noType.Error.Should().Be("Favor de especificar si el concepto es <b>Ingreso</b> y/o <b>Egreso</b>");

        var saved = await service.SaveBillingConceptLegacyAsync(1, new SaveFiscalConceptLegacyCommand(
            0, "78101802", "FLETE NACIONAL", 10, "4000-01", 25, "E48", 0.16m, 0.04m, true, "02", "SAP-FLETE", true, false, 2, true, "USR"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be($"El registro {saved.Value.Id} fue actualizado!.");
        saved.Value.AplicaCcp.Should().BeTrue();

        var ext1 = await service.AddBillingConceptExternalSystemAsync(1, new AddBillingConceptExternalSystemCommand(saved.Value.Id, 5, "EXT-7810", "USR"));
        ext1.IsSuccess.Should().BeTrue();

        var extDup = await service.AddBillingConceptExternalSystemAsync(1, new AddBillingConceptExternalSystemCommand(saved.Value.Id, 5, "EXT-9999", "USR"));
        extDup.IsSuccess.Should().BeFalse();
        extDup.Error.Should().Be("Ya se encuentra guardado un código para el sistema seleccionado, elimínalo e intentalo de nuevo!");

        var delExt = await service.DeleteBillingConceptExternalSystemAsync(1, ext1.Value!.Id, "USR");
        delExt.IsSuccess.Should().BeTrue();
        delExt.Value.Should().Be("Sistema Externo Eliminado Correctamente para el concepto!");

        var delConcept = await service.DeleteBillingConceptLegacyAsync(1, saved.Value.Id, "USR");
        delConcept.IsSuccess.Should().BeTrue();
        delConcept.Value.Should().Be($"El registro {saved.Value.Id} fue Eliminado!.");
    }

    [Fact]
    public async Task AbcConceptosGastosCxP_Should_SaveReadUpdateAndSoftDeleteExpenseConcept()
    {
        using var db = CreateDbContext("D0131_CxPExpenseConcepts");
        var service = new VendorAccountsPayableMatchingService(db, CreatePolicyMock().Object);

        var created = await service.SaveExpenseConceptLegacyAsync(1, new SaveVendorPayableExpenseConceptLegacyRequest(
            0, "REFACCIONES DIESEL", "Compras de refacciones preventivas", 412, "5100-004-001", "USR_CXP"));

        created.IsSuccess.Should().BeTrue();
        created.Value!.Message.Should().Be($"El registro {created.Value.Id} fue actualizado!.");
        created.Value.IdCuenta.Should().Be(412);

        var loaded = await service.GetExpenseConceptByIdLegacyAsync(created.Value.Id, 1);
        loaded.IsSuccess.Should().BeTrue();
        loaded.Value!.Concepto.Should().Be("REFACCIONES DIESEL");

        var updated = await service.SaveExpenseConceptLegacyAsync(1, new SaveVendorPayableExpenseConceptLegacyRequest(
            created.Value.Id, "REFACCIONES Y LLANTAS", "Actualizado", 415, "5100-005-001", "USR_CXP"));

        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Message.Should().Be($"El registro {created.Value.Id} fue actualizado!.");
        updated.Value.Cuenta.Should().Be("5100-005-001");

        var deleted = await service.DeleteExpenseConceptLegacyAsync(created.Value.Id, 1, "USR_CXP");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be($"El registro {created.Value.Id} fue Eliminado!.");

        var afterDelete = await service.GetExpenseConceptByIdLegacyAsync(created.Value.Id, 1);
        afterDelete.IsSuccess.Should().BeFalse();
    }
}
