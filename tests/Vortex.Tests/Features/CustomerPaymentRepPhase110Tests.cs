using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Vortex.Tests.Features;

public class CustomerPaymentRepPhase110Tests : CustomerPaymentRepTestBase
{
    [Fact]
    public async Task Service_CreateDeposit_GeneratesFolioAndSavesRecord()
    {
        using var context = CreateInMemoryDbContext(nameof(Service_CreateDeposit_GeneratesFolioAndSavesRecord));
        var service = CreateService(context);

        var request = new RegisterCustomerBankDepositRequest(
            BeneficiarioId: 101,
            ClienteNombre: "Cervecería Modelo de México S.A. de C.V.",
            RfcCliente: "CMM840201ABC",
            BancoCuentaId: 5,
            BancoNombre: "BBVA Bancomer",
            CuentaBancaria: "0123456789",
            ClabeInterbancaria: "012180001234567890",
            FechaDeposito: DateTime.UtcNow,
            ReferenciaSpei: "SPEI-78921",
            ClaveRastreo: "202610150000123456789012345678",
            ImporteTotal: 100000m,
            ComisionBancaria: 0m,
            CompensacionReserva: 0m,
            Factoraje: 0m,
            Moneda: "MXN",
            TipoCambio: 1.0m,
            TipoDeposito: "Transferencia SPEI",
            Notas: "Pago fletes ruta Monterrey-Laredo"
        );

        var result = await service.CreateDepositAsync(request, companyId: 1, user: "TEST_USER");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Folio.Should().StartWith("DEP-");
        result.Value.ImporteTotal.Should().Be(100000m);
        result.Value.SaldoDisponible.Should().Be(100000m);
        result.Value.Estatus.Should().Be("Pendiente");

        var audit = await context.CustomerPaymentAuditLogs.FirstOrDefaultAsync(a => a.EntidadId == result.Value.Id);
        audit.Should().NotBeNull();
        audit!.Accion.Should().Be("CREAR");
        audit.DigestSha256.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Service_CreateDeposit_SpecializedRequiresClaveRastreo()
    {
        using var context = CreateInMemoryDbContext(nameof(Service_CreateDeposit_SpecializedRequiresClaveRastreo));
        var service = CreateService(context);

        var request = new RegisterCustomerBankDepositRequest(
            BeneficiarioId: 102,
            ClienteNombre: "Carrier Transicold Logística",
            RfcCliente: "CTL990101XYZ",
            BancoCuentaId: 2,
            BancoNombre: "Banamex",
            CuentaBancaria: "9876543210",
            ClabeInterbancaria: "002180009876543210",
            FechaDeposito: DateTime.UtcNow,
            ReferenciaSpei: "TRANS-001",
            ClaveRastreo: "",
            ImporteTotal: 50000m,
            ComisionBancaria: 0m,
            CompensacionReserva: 0m,
            Factoraje: 0m,
            Moneda: "MXN",
            TipoCambio: 1.0m,
            TipoDeposito: "Transferencia SPEI",
            Notas: "Prueba validación"
        );

        var result = await service.CreateDepositAsync(request, companyId: 2, user: "TEST_USER");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("mandatoria la Clave de Rastreo SPEI Banxico");
    }

    [Fact]
    public async Task Service_ReconcileDepositSpei_UpdatesStatusAndLog()
    {
        using var context = CreateInMemoryDbContext(nameof(Service_ReconcileDepositSpei_UpdatesStatusAndLog));
        var service = CreateService(context);

        var deposit = new CustomerBankDepositRecord
        {
            Folio = "DEP-202610-0001",
            CompanyId = 1,
            BeneficiarioId = 10,
            ClienteNombre = "DeAcero S.A.",
            FechaDeposito = DateTime.UtcNow,
            ImporteTotal = 80000m,
            SaldoDisponible = 80000m,
            Conciliado = false,
            CreatedBy = "INIT"
        };
        context.CustomerBankDepositRecords.Add(deposit);
        await context.SaveChangesAsync();

        var request = new ReconcileDepositSpeiRequest(
            deposit.Id,
            "202610150000BANXICO1234567890",
            "BNM840515ED1",
            DateTime.UtcNow,
            "Acreditado en Banxico CEP exitosamente"
        );

        var res = await service.ReconcileDepositSpeiAsync(request, companyId: 1, user: "AUDITOR");

        res.IsSuccess.Should().BeTrue();
        res.Value!.Conciliado.Should().BeTrue();
        res.Value.ClaveRastreo.Should().Be("202610150000BANXICO1234567890");
        res.Value.UsuarioConcilia.Should().Be("AUDITOR");
    }

    [Fact]
    public async Task Service_CreateApplication_AppliesToInvoicesAndRecalculatesBalances()
    {
        using var context = CreateInMemoryDbContext(nameof(Service_CreateApplication_AppliesToInvoicesAndRecalculatesBalances));
        var service = CreateService(context);

        var deposit = new CustomerBankDepositRecord
        {
            Folio = "DEP-202610-0010",
            CompanyId = 1,
            BeneficiarioId = 200,
            ClienteNombre = "Arca Continental",
            FechaDeposito = DateTime.UtcNow,
            ImporteTotal = 60000m,
            ImporteAplicado = 0m,
            SaldoDisponible = 60000m,
            Estatus = "Pendiente",
            CreatedBy = "INIT"
        };
        context.CustomerBankDepositRecords.Add(deposit);
        await context.SaveChangesAsync();

        var request = new CreateCustomerPaymentApplicationRequest(
            DepositoId: deposit.Id,
            BeneficiarioId: 200,
            ClienteNombre: "Arca Continental",
            MontoComision: 0m,
            MontoCompensacion: 0m,
            Notas: "Aplicación de dos facturas",
            Partidas: new List<CreatePaymentApplicationItemRequest>
            {
                new(FacturaId: 1001, SerieDR: "FLET", FolioDR: "5001", UuidFactura: Guid.NewGuid().ToString().ToUpper(), MonedaDR: "MXN", EquivalenciaDR: 1.0m, NumParcialidad: 1, ImpSaldoAnt: 33600m, ImpPagado: 33600m),
                new(FacturaId: 1002, SerieDR: "FLET", FolioDR: "5002", UuidFactura: Guid.NewGuid().ToString().ToUpper(), MonedaDR: "MXN", EquivalenciaDR: 1.0m, NumParcialidad: 1, ImpSaldoAnt: 22400m, ImpPagado: 22400m)
            }
        );

        var result = await service.CreateApplicationAsync(request, companyId: 1, user: "COBRANZA_USER");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Folio.Should().StartWith("APP-");
        result.Value.MontoTotalAplicado.Should().Be(56000m);
        result.Value.Partidas.Should().HaveCount(2);

        var p1 = result.Value.Partidas.First(p => p.FacturaId == 1001);
        p1.ImpSaldoInsoluto.Should().Be(0m);
        p1.BaseIva16.Should().Be(30000m);
        p1.ImporteIva16.Should().Be(4800m);
        p1.RetencionIva4.Should().Be(1200m);

        var updatedDep = await context.CustomerBankDepositRecords.FindAsync(deposit.Id);
        updatedDep!.ImporteAplicado.Should().Be(56000m);
        updatedDep.SaldoDisponible.Should().Be(4000m);
        updatedDep.Estatus.Should().Be("AplicadoParcial");
    }

    [Fact]
    public async Task Service_CreateApplication_FailsWhenAmountExceedsDepositBalance()
    {
        using var context = CreateInMemoryDbContext(nameof(Service_CreateApplication_FailsWhenAmountExceedsDepositBalance));
        var service = CreateService(context);

        var deposit = new CustomerBankDepositRecord
        {
            Folio = "DEP-202610-0020",
            CompanyId = 1,
            BeneficiarioId = 300,
            ClienteNombre = "Vitro Envases",
            FechaDeposito = DateTime.UtcNow,
            ImporteTotal = 20000m,
            SaldoDisponible = 20000m,
            Estatus = "Pendiente"
        };
        context.CustomerBankDepositRecords.Add(deposit);
        await context.SaveChangesAsync();

        var request = new CreateCustomerPaymentApplicationRequest(
            DepositoId: deposit.Id,
            BeneficiarioId: 300,
            ClienteNombre: "Vitro Envases",
            MontoComision: 0m,
            MontoCompensacion: 0m,
            Notas: "Intento sobregiro",
            Partidas: new List<CreatePaymentApplicationItemRequest>
            {
                new(FacturaId: 2001, SerieDR: "FAC", FolioDR: "101", UuidFactura: Guid.NewGuid().ToString().ToUpper(), MonedaDR: "MXN", EquivalenciaDR: 1.0m, NumParcialidad: 1, ImpSaldoAnt: 35000m, ImpPagado: 35000m)
            }
        );

        var result = await service.CreateApplicationAsync(request, companyId: 1, user: "TEST_USER");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("supera el saldo disponible del depósito");
    }

    [Fact]
    public async Task Service_CancelApplication_RevertsBalances_WhenNotStamped()
    {
        using var context = CreateInMemoryDbContext(nameof(Service_CancelApplication_RevertsBalances_WhenNotStamped));
        var service = CreateService(context);

        var deposit = new CustomerBankDepositRecord
        {
            Folio = "DEP-202610-0030",
            CompanyId = 1,
            BeneficiarioId = 400,
            ClienteNombre = "Ternium México",
            FechaDeposito = DateTime.UtcNow,
            ImporteTotal = 50000m,
            ImporteAplicado = 50000m,
            SaldoDisponible = 0m,
            Estatus = "AplicadoTotal"
        };
        context.CustomerBankDepositRecords.Add(deposit);
        await context.SaveChangesAsync();

        var app = new CustomerPaymentApplicationRecord
        {
            Folio = "APP-202610-0030",
            CompanyId = 1,
            DepositoId = deposit.Id,
            BeneficiarioId = 400,
            ClienteNombre = "Ternium México",
            MontoTotalAplicado = 50000m,
            Estatus = "Aplicado"
        };
        context.CustomerPaymentApplicationRecords.Add(app);
        await context.SaveChangesAsync();

        var cancelReq = new CancelPaymentApplicationRequest(app.Id, "Cancelación por aplicación a cliente erróneo");
        var res = await service.CancelApplicationAsync(cancelReq, companyId: 1, user: "SUPERVISOR");

        res.IsSuccess.Should().BeTrue();

        var updatedApp = await context.CustomerPaymentApplicationRecords.FindAsync(app.Id);
        updatedApp!.Estatus.Should().Be("Cancelado");

        var updatedDep = await context.CustomerBankDepositRecords.FindAsync(deposit.Id);
        updatedDep!.SaldoDisponible.Should().Be(50000m);
        updatedDep.ImporteAplicado.Should().Be(0m);
        updatedDep.Estatus.Should().Be("Pendiente");
    }
}
