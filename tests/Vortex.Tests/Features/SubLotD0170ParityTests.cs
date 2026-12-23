using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.BorderCrossing.Services;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Features.Treasury.Validators;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0170ParityTests
{
    private static VortexDbContext CreateDb(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new VortexDbContext(options);
    }

    private static TreasuryService CreateTreasuryService(VortexDbContext db, int companyId = 1, string user = "ADMIN")
    {
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<ITreasuryPolicy>(It.IsAny<int>())).Returns(new DefaultTreasuryPolicy());
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenantMock.Setup(t => t.CurrentUser).Returns(user);

        return new TreasuryService(
            db, pp.Object, tenantMock.Object, new PacTimbradoEmulatorService(),
            NullLogger<TreasuryService>.Instance,
            new CreateBankAccountValidator(), new CreateBankMovementValidator(),
            new ReconcileBankMovementValidator(), new CreatePaymentComplementValidator());
    }

    [Fact]
    public async Task AbcMovimientoCuentaaCuenta_ValidatesInflowAccount_ExchangeRate_AndClosedPeriod()
    {
        using var db = CreateDb("D0170_AccountToAccount_Tests");
        var service = CreateTreasuryService(db);

        // 1. Missing inflow account
        var reqNoInflow = new CreateAccountToAccountTransferLegacyRequest(
            0, "REF-E01", "REF-I01", DateTime.UtcNow, 15000m, 1, 0, 1.0m, "FOL-001", "TEST_USER", 1);
        var resNoInflow = await service.SaveAccountToAccountTransferLegacyAsync(reqNoInflow);
        resNoInflow.IsSuccess.Should().BeFalse();
        resNoInflow.Error.Should().Be("Debe seleccionar la cuenta de ingreso.");

        // 2. Missing exchange rate
        var reqNoExchange = new CreateAccountToAccountTransferLegacyRequest(
            0, "REF-E01", "REF-I01", DateTime.UtcNow, 15000m, 1, 2, 0m, "FOL-001", "TEST_USER", 1);
        var resNoExchange = await service.SaveAccountToAccountTransferLegacyAsync(reqNoExchange);
        resNoExchange.IsSuccess.Should().BeFalse();
        resNoExchange.Error.Should().Be("El tipo de cambio es requerido, favor de capturarlo.");

        // 3. Closed period
        var reqClosed = new CreateAccountToAccountTransferLegacyRequest(
            0, "REF-E01", "REF-I01", DateTime.UtcNow, 15000m, 1, 2, 1.0m, "FOL-001", "TEST_USER", 1, PeriodClosed: true);
        var resClosed = await service.SaveAccountToAccountTransferLegacyAsync(reqClosed);
        resClosed.IsSuccess.Should().BeFalse();
        resClosed.Error.Should().Be("El periodo esta cerrado, favor de verificar con contabilidad.!");

        // 4. Successful transfer
        var reqValid = new CreateAccountToAccountTransferLegacyRequest(
            0, "REF-E01", "REF-I01", DateTime.UtcNow, 15000m, 1, 2, 1.0m, "FOL-001", "TEST_USER", 1);
        var resValid = await service.SaveAccountToAccountTransferLegacyAsync(reqValid);
        resValid.IsSuccess.Should().BeTrue();
        resValid.Value.Message.Should().Be("Traspaso de cuenta generado correctamente.");
        resValid.Value.Id.Should().BeGreaterThan(0);
        resValid.Value.IdPolizaContable.Should().NotBeNull();
    }

    [Fact]
    public async Task AbcMovimientoCuentaaCuenta_V2_SupportsDollarExchange_AndClosedPeriods()
    {
        using var db = CreateDb("D0170_AccountToAccountV2_Tests");
        var service = CreateTreasuryService(db);

        // 1. Inflow period closed in dollar buy/sell
        var reqClosedInflow = new SaveAccountToAccountTransferV2LegacyRequest(
            0, "FOL-EG-1", "REF-EG-1", DateTime.UtcNow, 1000m, 20.0m,
            "FOL-IN-1", "REF-IN-1", DateTime.UtcNow, 20000m, 1.0m,
            EsCompraVentaDolar: true, MonedaEgreso: "DOLARES", MonedaIngreso: "PESOS",
            IdBancoA: 1, IdBancoB: 2, User: "ADMIN", CompanyId: 1,
            PeriodClosedEgreso: false, PeriodClosedIngreso: true);

        var resClosedInflow = await service.SaveAccountToAccountTransferV2LegacyAsync(reqClosedInflow);
        resClosedInflow.IsSuccess.Should().BeFalse();
        resClosedInflow.Error.Should().Be("El periodo esta cerrado, favor de verificar con contabilidad.!");

        // 2. Successful creation and retrieval
        var reqSuccess = new SaveAccountToAccountTransferV2LegacyRequest(
            0, "FOL-EG-1", "REF-EG-1", DateTime.UtcNow, 1000m, 20.0m,
            "FOL-IN-1", "REF-IN-1", DateTime.UtcNow, 20000m, 1.0m,
            EsCompraVentaDolar: true, MonedaEgreso: "DOLARES", MonedaIngreso: "PESOS",
            IdBancoA: 1, IdBancoB: 2, User: "ADMIN", CompanyId: 1);

        var resSuccess = await service.SaveAccountToAccountTransferV2LegacyAsync(reqSuccess);
        resSuccess.IsSuccess.Should().BeTrue();
        resSuccess.Value.Message.Should().Be("Traspaso Realizado.");
        resSuccess.Value.IdDepositoEgreso.Should().NotBeNull();
        resSuccess.Value.IdDepositoIngreso.Should().NotBeNull();
        resSuccess.Value.IdPolizaDiario.Should().NotBeNull();

        var getRes = await service.GetAccountToAccountTransferV2ByIdLegacyAsync(1, resSuccess.Value.Id);
        getRes.IsSuccess.Should().BeTrue();
        getRes.Value.FolioMovimientoEgreso.Should().Be("FOL-EG-1");

        // 3. Deletion
        var delRes = await service.DeleteAccountToAccountTransferV2LegacyAsync(1, resSuccess.Value.Id, "ADMIN");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be("Traspaso Eliminado.");
    }

    [Fact]
    public async Task AbcMovimientoEnFalso_MarksTransferDeadheadTrip()
    {
        using var db = CreateDb("D0170_Deadhead_Tests");
        var pp = new Mock<ITenantPolicyProvider>();
        var service = new BorderCrossingService(db, pp.Object);

        var req = new MarkDeadheadMovementLegacyRequest(
            IdMovimientoTransfer: 789,
            IdViaje: 101,
            IdTracto: 202,
            IdOperador: 303,
            Motivo: "Cancelación de embarque en aduana americana",
            User: "DISPATCHER",
            CompanyId: 1);

        var res = await service.MarkDeadheadMovementLegacyAsync(req);
        res.IsSuccess.Should().BeTrue();
        res.Value.Message.Should().Be("Movimiento transfer marcado en falso correctamente.");
        res.Value.Id.Should().BeGreaterThan(0);

        var record = await db.BorderCrossingDeadheadMovementRecords.FirstOrDefaultAsync(x => x.Id == res.Value.Id);
        record.Should().NotBeNull();
        record!.EsFalso.Should().BeTrue();
        record.UserMovimientoEnFalso.Should().Be("DISPATCHER");
    }

    [Fact]
    public async Task AbcMovimientoPatio_ValidatesRequiredFields_AndExecutesMovements()
    {
        using var db = CreateDb("D0170_YardMovement_Tests");
        var pp = new Mock<ITenantPolicyProvider>();
        var tenant = new Mock<ITenantContext>();
        tenant.Setup(t => t.CurrentCompanyId).Returns(1);
        tenant.Setup(t => t.CurrentUser).Returns("ADMIN");

        var service = new YardManagementService(
            db, pp.Object, tenant.Object, NullLogger<YardManagementService>.Instance);

        // 1. Missing all required fields
        var reqEmpty = new SaveYardMovementLegacyRequest(
            0, "", default, null, null, 0, null, null, null, null, "CARGADA", 0, 0, null, null, false, null, null, "ADMIN", 1);
        var resEmpty = await service.SaveYardMovementLegacyAsync(reqEmpty);
        resEmpty.IsSuccess.Should().BeFalse();
        resEmpty.Error.Should().Contain("Debe capturar los siguientes campos obligatorios: <br>");
        resEmpty.Error.Should().Contain("- Tipo de Movimiento <br>");
        resEmpty.Error.Should().Contain("- Fecha de Movimiento<br>");
        resEmpty.Error.Should().Contain("- Tracto<br>");
        resEmpty.Error.Should().Contain("- Operador<br>");
        resEmpty.Error.Should().Contain("- Patio Origen<br>");
        resEmpty.Error.Should().Contain("- Patio Destino<br>");

        // 2. Equipment search
        var searchTrailer = await service.FindYardTrailerByEconomicNumberLegacyAsync(1, "REM-999");
        searchTrailer.IsSuccess.Should().BeTrue();
        searchTrailer.Value.EconomicNumber.Should().Be("REM-999");

        var searchTractor = await service.FindYardTractorByEconomicNumberLegacyAsync(1, "TRAC-888");
        searchTractor.IsSuccess.Should().BeTrue();
        searchTractor.Value.EconomicNumber.Should().Be("TRAC-888");

        // 3. Save valid yard movement
        var reqValid = new SaveYardMovementLegacyRequest(
            0, "ACOMODO", DateTime.UtcNow, "14", "30", 501, 601, "JUAN PEREZ", 701, "PROPIA",
            "CARGADA", 10, 20, 300, 400, false, "Movimiento a rampa de carga", null, "ADMIN", 1);
        var resValid = await service.SaveYardMovementLegacyAsync(reqValid);
        resValid.IsSuccess.Should().BeTrue();
        resValid.Value.Message.Should().Be($"Movimiento de patio {resValid.Value.Id} guardado correctamente.");

        // 4. Delete yard movement
        var delRes = await service.DeleteYardMovementLegacyAsync(1, resValid.Value.Id, "ADMIN");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be($"Movimiento de patio {resValid.Value.Id} eliminado correctamente.");
    }

    [Fact]
    public async Task AbcMovimientosCajaChica_InsertsMovement_AddsTaxes_AndDeletesProperly()
    {
        using var db = CreateDb("D0170_PettyCash_Tests");
        var pp = new Mock<ITenantPolicyProvider>();
        var service = new PettyCashService(db, pp.Object);

        // 1. Insert Movement
        var req = new SavePettyCashMovementLegacyRequest(
            0, 10, 50, 60, "FOL-CC-001", DateTime.UtcNow, 5, "FACTURA", "Gasto de papeleria",
            1160m, 1000m, null, null, true, "CASHIER", 1);
        var res = await service.SavePettyCashMovementLegacyAsync(req);
        res.IsSuccess.Should().BeTrue();
        res.Value.Message.Should().Be($" Movimiento Caja Chica {res.Value.Id} Guardado.");
        var movementId = res.Value.Id;

        // 2. Add Tax
        var taxReq = new SavePettyCashMovementTaxLegacyRequest(
            0, movementId, "IVA", 1.0m, 16.0m, 160.0m, "CASHIER");
        var taxRes = await service.AddPettyCashMovementTaxLegacyAsync(taxReq);
        taxRes.IsSuccess.Should().BeTrue();
        taxRes.Value.Message.Should().Be($"Impuesto {taxRes.Value.Id} Guardado");

        // 3. Get with taxes
        var getRes = await service.GetPettyCashMovementLegacyByIdAsync(1, movementId);
        getRes.IsSuccess.Should().BeTrue();
        getRes.Value.Neto.Should().Be(1160m);
        getRes.Value.Impuestos.Should().HaveCount(1);

        // 4. Delete Tax
        var delTaxRes = await service.DeletePettyCashMovementTaxLegacyAsync(taxRes.Value.Id, "CASHIER");
        delTaxRes.IsSuccess.Should().BeTrue();
        delTaxRes.Value.Should().Be($"El registro <b>{taxRes.Value.Id}</b> fue Cancelado!.");

        // 5. Delete Movement
        var delMovRes = await service.DeletePettyCashMovementLegacyAsync(1, movementId, "CASHIER");
        delMovRes.IsSuccess.Should().BeTrue();
        delMovRes.Value.Should().Be($" Movimiento {movementId} Eliminado.");
    }
}
