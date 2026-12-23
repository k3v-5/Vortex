using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0142ParityTests
{
    private static VortexDbContext CreateDb(string scope) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{scope}_{Guid.NewGuid()}")
            .Options);

    private static DirectDepositReimbursementService CreateViaticoService(VortexDbContext db)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<IDirectDepositReimbursementPolicy>(It.IsAny<int>()))
            .Returns(new DefaultDirectDepositReimbursementPolicy());
        return new DirectDepositReimbursementService(db, pp.Object);
    }

    private static CustomerPaymentApplicationService CreateCustomerDepositService(VortexDbContext db)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        return new CustomerPaymentApplicationService(
            db,
            NullLogger<CustomerPaymentApplicationService>.Instance,
            new RegisterCustomerBankDepositValidator(),
            new ReconcileDepositSpeiValidator(),
            new CreateCustomerPaymentApplicationValidator(),
            new GeneratePaymentComplementRepValidator(),
            pp.Object);
    }

    [Fact]
    public async Task AbcDepositoAdicionalViatico_Validation_FailsWhenTripAssignmentOrAmountInvalid()
    {
        using var db = CreateDb("ViaticoValidation");
        var service = CreateViaticoService(db);

        var badTrip = await service.SaveAdditionalViaticoDepositLegacyAsync(
            new SaveAdditionalViaticoDepositLegacyRequest(0, 1, 0, DateTime.UtcNow, 1500m, "DESVIO", "Ruta cerrada", "TEST_DISPATCHER"), 1, "TEST_DISPATCHER");
        badTrip.IsSuccess.Should().BeFalse();
        badTrip.Error.Should().Be("Debe especificar una solicitud de viáticos válida.");

        var badAmount = await service.SaveAdditionalViaticoDepositLegacyAsync(
            new SaveAdditionalViaticoDepositLegacyRequest(0, 1, 101, DateTime.UtcNow, 0m, "DESVIO", "Ruta cerrada", "TEST_DISPATCHER"), 1, "TEST_DISPATCHER");
        badAmount.IsSuccess.Should().BeFalse();
        badAmount.Error.Should().Be("El importe del viático adicional debe ser mayor a 0.");
    }

    [Fact]
    public async Task AbcDepositoAdicionalViatico_SaveAndCancel_ParitySemanticMessages()
    {
        using var db = CreateDb("ViaticoSaveCancel");
        var service = CreateViaticoService(db);

        // 1. Insert new additional viatico deposit
        var insertResult = await service.SaveAdditionalViaticoDepositLegacyAsync(
            new SaveAdditionalViaticoDepositLegacyRequest(0, 1, 550, DateTime.UtcNow, 2500.50m, "DESVIO_RUTA", "Cierre por clima", "DISPATCHER_1"), 1, "DISPATCHER_1");

        insertResult.IsSuccess.Should().BeTrue();
        insertResult.Value.Message.Should().Be($"Deposito Adicional {insertResult.Value.Id} Guardada");
        insertResult.Value.RequestedAmount.Should().Be(2500.50m);
        insertResult.Value.TripAssignmentId.Should().Be(550);
        insertResult.Value.Folio.Should().StartWith("VIA-");

        var viaticoId = insertResult.Value.Id;

        // 2. Query by trip assignment
        var listResult = await service.GetAdditionalViaticosByTripAssignmentAsync(550, 1);
        listResult.IsSuccess.Should().BeTrue();
        listResult.Value.Should().ContainSingle(v => v.Id == viaticoId);

        // 3. Update existing
        var updateResult = await service.SaveAdditionalViaticoDepositLegacyAsync(
            new SaveAdditionalViaticoDepositLegacyRequest(viaticoId, 1, 550, DateTime.UtcNow, 3000.00m, "DESVIO_RUTA", "Cierre extendido", "DISPATCHER_1"), 1, "DISPATCHER_1");
        updateResult.IsSuccess.Should().BeTrue();
        updateResult.Value.Id.Should().Be(viaticoId);
        updateResult.Value.RequestedAmount.Should().Be(3000.00m);

        // 4. Cancel viatico (soft delete with canonical legacy message)
        var cancelResult = await service.CancelAdditionalViaticoDepositLegacyAsync(viaticoId, 1, "DISPATCHER_1");
        cancelResult.IsSuccess.Should().BeTrue();
        cancelResult.Value.Should().Be($"El registro <b>{viaticoId}</b> fue Cancelado!.");

        var afterCancel = await service.GetAdditionalViaticosByTripAssignmentAsync(550, 1);
        afterCancel.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcDepositosCliente_Validation_FailsWhenClientAccountOrAmountInvalid()
    {
        using var db = CreateDb("CustomerDepositValidation");
        var service = CreateCustomerDepositService(db);

        var badClient = await service.SaveCustomerBankDepositLegacyAsync(
            new SaveCustomerBankDepositLegacyRequest(0, 1, 0, "CLIENTE", 10, "12345", "123456789012345678", "03", 1m, 1000m, DateTime.UtcNow, "REF1", null, 0, 0, 0, 0, false, "MXN", 0, "USR"), 1, "USR");
        badClient.IsSuccess.Should().BeFalse();
        badClient.Error.Should().Be("Debe seleccionar un cliente.");

        var badAccount = await service.SaveCustomerBankDepositLegacyAsync(
            new SaveCustomerBankDepositLegacyRequest(0, 1, 20, "CLIENTE", 0, "12345", "123456789012345678", "03", 1m, 1000m, DateTime.UtcNow, "REF1", null, 0, 0, 0, 0, false, "MXN", 0, "USR"), 1, "USR");
        badAccount.IsSuccess.Should().BeFalse();
        badAccount.Error.Should().Be("Debe tener una cuenta seleccionada.");

        var badAmount = await service.SaveCustomerBankDepositLegacyAsync(
            new SaveCustomerBankDepositLegacyRequest(0, 1, 20, "CLIENTE", 10, "12345", "123456789012345678", "03", 1m, 0m, DateTime.UtcNow, "REF1", null, 0, 0, 0, 0, false, "MXN", 0, "USR"), 1, "USR");
        badAmount.IsSuccess.Should().BeFalse();
        badAmount.Error.Should().Be("El importe del depósito debe ser mayor a 0.");
    }

    [Fact]
    public async Task AbcDepositosCliente_SaveAndSoftDelete_ParitySemanticMessagesAndArithmetic()
    {
        using var db = CreateDb("CustomerDepositSaveDelete");
        var service = CreateCustomerDepositService(db);

        // 1. Insert deposit with arithmetic reconciliation
        var insertResult = await service.SaveCustomerBankDepositLegacyAsync(
            new SaveCustomerBankDepositLegacyRequest(
                Id: 0,
                CompanyId: 1,
                BeneficiarioId: 42,
                ClienteNombre: "ACME LOGISTICS SA DE CV",
                BancoCuentaId: 5,
                CuentaBancaria: "0192837465",
                ClabeInterbancaria: "012180001928374650",
                TipoDeposito: "03",
                TipoCambio: 1m,
                ImporteTotal: 50000m,
                FechaDeposito: DateTime.UtcNow,
                Referencia: "SPEI-78901",
                Observaciones: "Pago flete internacional",
                Comision: 500m,
                Compensacion: 200m,
                Factoraje: 100m,
                AnticipoCliente: 0m,
                EsAnticipo: false,
                Moneda: "MXN",
                ComisionBancaria: 500m,
                User: "TREASURY_USER"
            ),
            companyId: 1,
            user: "TREASURY_USER"
        );

        insertResult.IsSuccess.Should().BeTrue();
        insertResult.Value.Message.Should().Be($"Deposito Cliente {insertResult.Value.Id} Guardado");
        insertResult.Value.ImporteTotal.Should().Be(50000m);
        // SaldoDisponible = 50000 - 500 + 200 - 100 = 49600m
        insertResult.Value.SaldoDisponible.Should().Be(49600m);

        var depositId = insertResult.Value.Id;

        // 2. Delete deposit
        var deleteResult = await service.DeleteCustomerBankDepositLegacyAsync(depositId, 1, "TREASURY_USER");
        deleteResult.IsSuccess.Should().BeTrue();
        deleteResult.Value.Should().Be($"Deposito Cliente {depositId} Eliminado");

        // Verify soft delete in DB
        var inDb = await db.CustomerBankDepositRecords.IgnoreQueryFilters().FirstOrDefaultAsync(d => d.Id == depositId);
        inDb.Should().NotBeNull();
        inDb!.IsDeleted.Should().BeTrue();
        inDb.Estatus.Should().Be("Eliminado");
    }

    [Fact]
    public async Task AbcDepositosCliente_PickAndTenantIsolation()
    {
        const int tenantA = 1;
        const int tenantB = 2;
        using var db = CreateDb("CustomerDepositPickIsolation");
        var service = CreateCustomerDepositService(db);

        // Add 2 deposits for company 1 and 1 for company 2
        await service.SaveCustomerBankDepositLegacyAsync(
            new SaveCustomerBankDepositLegacyRequest(0, tenantA, 10, "CLIENTE NORTE", 1, "111", "CLABE1", "03", 1m, 10000m, DateTime.UtcNow, "REF-N1", null, 0, 0, 0, 0, false, "MXN", 0, "USR"), tenantA, "USR");

        await service.SaveCustomerBankDepositLegacyAsync(
            new SaveCustomerBankDepositLegacyRequest(0, tenantA, 11, "CLIENTE SUR", 1, "222", "CLABE2", "03", 1m, 20000m, DateTime.UtcNow, "REF-S1", null, 0, 0, 0, 0, false, "MXN", 0, "USR"), tenantA, "USR");

        await service.SaveCustomerBankDepositLegacyAsync(
            new SaveCustomerBankDepositLegacyRequest(0, tenantB, 99, "CLIENTE OTRO", 2, "999", "CLABE9", "03", 1m, 30000m, DateTime.UtcNow, "REF-O1", null, 0, 0, 0, 0, false, "MXN", 0, "USR"), tenantB, "USR");

        // Pick company 1
        var paged1 = await service.PickCustomerBankDepositsLegacyAsync(null, tenantA, page: 1, pageSize: 10);
        paged1.TotalCount.Should().Be(2);
        paged1.Items.Should().OnlyContain(d => d.CompanyId == tenantA);

        // Filter by text
        var pagedFiltered = await service.PickCustomerBankDepositsLegacyAsync("NORTE", tenantA, page: 1, pageSize: 10);
        pagedFiltered.TotalCount.Should().Be(1);
        pagedFiltered.Items[0].ClienteNombre.Should().Be("CLIENTE NORTE");

        // Pick company 2
        var paged2 = await service.PickCustomerBankDepositsLegacyAsync(null, tenantB, page: 1, pageSize: 10);
        paged2.TotalCount.Should().Be(1);
        paged2.Items[0].CompanyId.Should().Be(tenantB);
    }
}
