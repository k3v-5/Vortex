using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01132BankingTests
{
    private static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"Vortex_SubLotD01132_Bank_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    private static (TreasuryService Service, VortexDbContext Context) CreateTreasuryService()
    {
        var context = CreateInMemoryDbContext();
        var policyProvider = new Mock<ITenantPolicyProvider>();
        var tenantContext = new Mock<ITenantContext>();
        tenantContext.Setup(c => c.CurrentCompanyId).Returns(1);
        var pacService = new Mock<IPacTimbradoService>();
        var logger = new Mock<ILogger<TreasuryService>>();

        var v1 = new Mock<IValidator<CreateBankAccountRequest>>();
        var v2 = new Mock<IValidator<CreateBankMovementRequest>>();
        var v3 = new Mock<IValidator<ReconcileBankMovementRequest>>();
        var v4 = new Mock<IValidator<CreatePaymentComplementRequest>>();

        var service = new TreasuryService(
            context,
            policyProvider.Object,
            tenantContext.Object,
            pacService.Object,
            logger.Object,
            v1.Object,
            v2.Object,
            v3.Object,
            v4.Object);

        return (service, context);
    }

    [Fact]
    public async Task L677_TreasuryBankAccount_CreateUpdateAndFilter_WorksCorrectly()
    {
        var (service, context) = CreateTreasuryService();

        var createReq = new CreateTreasuryBankAccountRequest(
            1, 2, "0123456789", "012180001234567890", "MXN",
            "Lic. Juan Perez", "555-123-4567", "Cuenta principal de nómina",
            "BBVA Operativa", "CHEQUES", "102-01-001", "102-01-002",
            500000m, "CLI-9988");

        var createRes = await service.CreateTreasuryBankAccountAsync(createReq);
        createRes.IsSuccess.Should().BeTrue();
        createRes.Value.AccountNumber.Should().Be("0123456789");
        createRes.Value.CurrentBalance.Should().Be(500000m);
        createRes.Value.Status.Should().Be("ACTIVA");

        // Candado: duplicado de cuenta para la misma empresa debe fallar
        var dupRes = await service.CreateTreasuryBankAccountAsync(createReq);
        dupRes.IsSuccess.Should().BeFalse();
        dupRes.Error.Should().Contain("ya existe");

        // Actualización
        var updateReq = new UpdateTreasuryBankAccountRequest(
            "Lic. Juan Perez Gomez", "555-999-8888", "Comentario actualizado",
            "ACTIVA", "BBVA Maestra", "102-01-001", "102-01-002", true, true);
        var updateRes = await service.UpdateTreasuryBankAccountAsync(createRes.Value.Id, updateReq);
        updateRes.IsSuccess.Should().BeTrue();
        updateRes.Value.AccountAlias.Should().Be("BBVA Maestra");
        updateRes.Value.ContactPhone.Should().Be("555-999-8888");

        // Consulta
        var listRes = await service.GetTreasuryBankAccountsAsync(new TreasuryBankAccountFilterRequest(1));
        listRes.IsSuccess.Should().BeTrue();
        listRes.Value.Should().HaveCount(1);
    }

    [Fact]
    public async Task L678_TreasuryBankStatement_ImportAndQueryItems_WorksCorrectly()
    {
        var (service, context) = CreateTreasuryService();

        var importReq = new TreasuryImportBankStatementBatchRequest(
            1,
            "0123456789",
            new DateTime(2026, 11, 15),
            new List<TreasuryImportBankStatementItemDto>
            {
                new TreasuryImportBankStatementItemDto(
                    "DEP-001", 12500m, 1, new DateTime(2026, 11, 15),
                    "DEPOSITO EN EFECTIVO", "Deposito sucursal centro",
                    "TR01", "SUC-01", 512500m, null),
                new TreasuryImportBankStatementItemDto(
                    "SPEI-002", 4500m, 2, new DateTime(2026, 11, 15),
                    "TRANSFERENCIA SPEI ENVIADA", "Pago a proveedor ref 4432",
                    "TR02", "SUC-01", 508000m, "CH-101")
            }
        );

        var importRes = await service.ImportBankStatementAsync(importReq);
        importRes.IsSuccess.Should().BeTrue();
        importRes.Value.Should().Be(2);

        var filterReq = new TreasuryBankStatementFilterRequest(1, "0123456789");
        var listRes = await service.GetTreasuryBankStatementsAsync(filterReq);
        listRes.IsSuccess.Should().BeTrue();
        listRes.Value.Should().HaveCount(2);
        listRes.Value[0].MovementName.Should().BeOneOf("ABONO", "CARGO");
    }

    [Fact]
    public async Task L679_TreasuryBankTransactions_CreateUpdatesRunningBalanceAndConciliationWorks()
    {
        var (service, context) = CreateTreasuryService();

        var bankAccount = new TreasuryBankAccountCatalogRecord
        {
            CompanyId = 1,
            BankId = 1,
            AccountNumber = "0987654321",
            InitialBalance = 200000m,
            CurrentBalance = 200000m,
            Status = "ACTIVA"
        };
        context.TreasuryBankAccountCatalogRecords.Add(bankAccount);
        await context.SaveChangesAsync();

        var transReq = new CreateTreasuryBankTransactionRequest(
            1, 50000m, "Pago de flete internacional",
            DateTime.UtcNow, "0987654321", 2, "PAGO PROVEEDOR",
            "1122334455", null, 10, "Vortex Logistics",
            "REF-TX-001", 15m, 1.0m, 1001);

        var createRes = await service.CreateTreasuryBankTransactionAsync(transReq);
        createRes.IsSuccess.Should().BeTrue();
        createRes.Value.Status.Should().Be("REGISTRADO");
        createRes.Value.IsConciliated.Should().BeFalse();
        createRes.Value.RunningBalance.Should().Be(150000m);

        // Conciliación
        var concReq = new ConciliateBankTransactionRequest(1, createRes.Value.Id, "Conciliado con estado de cuenta 15-Nov", "AuditorTesoreria");
        var concRes = await service.ConciliateBankTransactionAsync(concReq);
        concRes.IsSuccess.Should().BeTrue();
        concRes.Value.Should().BeTrue();

        // Candado: doble conciliación debe fallar
        var doubleConc = await service.ConciliateBankTransactionAsync(concReq);
        doubleConc.IsSuccess.Should().BeFalse();
        doubleConc.Error.Should().Contain("ya se encuentra conciliada");
    }
}
