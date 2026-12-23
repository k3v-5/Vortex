using System;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public abstract class BankingTreasuryTestBase
{
    protected readonly VortexDbContext _dbContext;
    protected readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    protected readonly Mock<ITenantContext> _tenantContextMock;
    protected readonly IBankingTreasuryService _service;

    protected BankingTreasuryTestBase()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"BankingTreasuryDb_{Guid.NewGuid()}")
            .Options;

        _tenantContextMock = new Mock<ITenantContext>();
        _tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(1);

        _dbContext = new VortexDbContext(options, _tenantContextMock.Object);

        _policyProviderMock = new Mock<ITenantPolicyProvider>();
        _policyProviderMock
            .Setup(p => p.GetPolicy<IBankingTreasuryPolicy>(1))
            .Returns(new DefaultBankingTreasuryPolicy());
        _policyProviderMock
            .Setup(p => p.GetPolicy<IBankingTreasuryPolicy>(2))
            .Returns(new StrictProfileBankingTreasuryPolicy());

        var transferValidator = new CreateBankInternalTransferRequestValidator();
        var importValidator = new ImportBankStatementRequestValidator();
        var beneficiaryValidator = new RegisterBankBeneficiaryAccountRequestValidator();
        var layoutValidator = new GenerateDisbursementLayoutRequestValidator();
        var conciliationValidator = new CloseBankConciliationRequestValidator();

        _service = new BankingTreasuryService(
            _dbContext,
            _policyProviderMock.Object,
            _tenantContextMock.Object,
            transferValidator,
            importValidator,
            beneficiaryValidator,
            layoutValidator,
            conciliationValidator
        );

        SeedInitialData();
    }

    private void SeedInitialData()
    {
        var account1 = new BankAccount(
            id: 1,
            companyId: 1,
            bankName: "BBVA México",
            accountNumber: "0123456789",
            clabe: "012180001234567899",
            alias: "BBVA Operativa Principal",
            accountType: "CHEQUES",
            currency: "MXN",
            initialBalance: 1_500_000.00m
        );

        var account2 = new BankAccount(
            id: 2,
            companyId: 1,
            bankName: "Citibanamex",
            accountNumber: "9876543210",
            clabe: "002180009876543212",
            alias: "Banamex Tesorería Dispersión",
            accountType: "CHEQUES",
            currency: "MXN",
            initialBalance: 450_000.00m
        );

        var accountE2 = new BankAccount(
            id: 3,
            companyId: 2,
            bankName: "Santander México",
            accountNumber: "5544332211",
            clabe: "014180005544332210",
            alias: "Santander Seguridad E2",
            accountType: "CHEQUES",
            currency: "MXN",
            initialBalance: 300_000.00m
        );

        _dbContext.BankAccounts.AddRange(account1, account2, accountE2);

        var movement1 = new BankMovement(
            id: 101,
            companyId: 1,
            bankAccountId: 1,
            movementFolio: "MOV-202610-0001",
            movementType: "EGRESO",
            category: "PAGO_PROVEEDOR",
            amount: 45_000.00m,
            concept: "Liquidación combustible flete",
            referenceNumber: "SPEI-COMB-88912",
            beneficiaryOrClientName: "Combustibles del Norte SA",
            beneficiaryRfc: "CNO980214AA1"
        )
        {
            MovementDateUtc = DateTime.UtcNow.AddDays(-1),
            Status = "REGISTRADO"
        };

        var movement2 = new BankMovement(
            id: 102,
            companyId: 1,
            bankAccountId: 1,
            movementFolio: "MOV-202610-0002",
            movementType: "INGRESO",
            category: "COBRANZA_CLIENTE",
            amount: 120_000.00m,
            concept: "Cobranza Factura F-9901",
            referenceNumber: "REF-CLI-77612",
            beneficiaryOrClientName: "Logística Internacional SA",
            beneficiaryRfc: "LIN010320BB2"
        )
        {
            MovementDateUtc = DateTime.UtcNow.AddDays(-1),
            Status = "REGISTRADO"
        };

        _dbContext.BankMovements.AddRange(movement1, movement2);
        _dbContext.SaveChanges();
    }
}
