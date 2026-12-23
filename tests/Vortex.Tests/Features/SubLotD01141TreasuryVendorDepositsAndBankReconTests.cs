using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01141TreasuryVendorDepositsAndBankReconTests
{
    private static (VortexDbContext db, TreasuryService treasuryService) CreateHarness()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"SubLotD01141TreasBank_{Guid.NewGuid()}")
            .Options;

        var db = new VortexDbContext(options);
        var tenantCtxMock = new Mock<ITenantContext>();
        tenantCtxMock.Setup(c => c.CurrentCompanyId).Returns(1);
        tenantCtxMock.Setup(c => c.CurrentUser).Returns("tesoreria_user");

        var treasuryService = new TreasuryService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            tenantCtxMock.Object,
            Mock.Of<IPacTimbradoService>(),
            NullLogger<TreasuryService>.Instance,
            Mock.Of<IValidator<CreateBankAccountRequest>>(),
            Mock.Of<IValidator<CreateBankMovementRequest>>(),
            Mock.Of<IValidator<ReconcileBankMovementRequest>>(),
            Mock.Of<IValidator<CreatePaymentComplementRequest>>());

        return (db, treasuryService);
    }

    [Fact]
    public async Task L729AndL730_VendorInvoicesAndDepositsBrowser_ShouldFilterAndMapRelatedItems()
    {
        var (db, treasuryService) = CreateHarness();

        db.VendorInvoices.AddRange(
            new VendorInvoice
            {
                CompanyId = 1,
                VendorId = 50,
                VendorRfc = "PRO010101AAA",
                VendorLegalName = "DIESEL NORTE SA",
                Series = "DN",
                Folio = "910",
                Uuid = "UUID-DN-910",
                IssueDateUtc = DateTime.UtcNow.AddDays(-5),
                DueDateUtc = DateTime.UtcNow.AddDays(15),
                Subtotal = 5000m,
                TotalAmount = 5800m,
                CurrentBalance = 5800m,
                Status = "RECIBIDA",
                CreatedBy = "seed"
            },
            new VendorInvoice
            {
                CompanyId = 1,
                VendorId = 51,
                VendorRfc = "PAG010101BBB",
                VendorLegalName = "LLANTAS SUR SA",
                Series = "LS",
                Folio = "911",
                Uuid = "UUID-LS-911",
                IssueDateUtc = DateTime.UtcNow.AddDays(-10),
                DueDateUtc = DateTime.UtcNow,
                TotalAmount = 2000m,
                CurrentBalance = 0m,
                Status = "PAGADA",
                CreatedBy = "seed"
            });

        var deposit = new CustomerBankDepositRecord
        {
            CompanyId = 1,
            Folio = "DEP-001",
            BeneficiarioId = 80,
            ClienteNombre = "LOGISTICA INTEGRAL SA",
            FechaDeposito = DateTime.UtcNow.AddDays(-2),
            ReferenciaSpei = "SPEI-7788",
            ClaveRastreo = "RASTREO-9901",
            ImporteTotal = 11600m,
            ImporteAplicado = 5800m,
            SaldoDisponible = 5800m,
            CreatedBy = "seed"
        };
        db.CustomerBankDepositRecords.Add(deposit);
        await db.SaveChangesAsync();

        var app = new CustomerPaymentApplicationRecord
        {
            CompanyId = 1,
            Folio = "APL-730",
            DepositoId = deposit.Id,
            BeneficiarioId = 80,
            ClienteNombre = "LOGISTICA INTEGRAL SA",
            FechaAplicacion = DateTime.UtcNow.AddDays(-1),
            MontoTotalAplicado = 5800m,
            SaldoRestanteDeposito = 5800m,
            Estatus = "Aplicado",
            Partidas = new List<CustomerPaymentApplicationItemRecord>
            {
                new()
                {
                    FacturaId = 10,
                    SerieDR = "FA",
                    FolioDR = "440",
                    UuidFactura = "UUID-FA-440",
                    NumParcialidad = 1,
                    ImpSaldoAnt = 10000m,
                    ImpPagado = 5800m,
                    ImpSaldoInsoluto = 4200m,
                    CreatedBy = "seed"
                }
            },
            CreatedBy = "seed"
        };
        db.CustomerPaymentApplicationRecords.Add(app);
        await db.SaveChangesAsync();

        var vendors = await treasuryService.BrowseVendorInvoicesLegacyAsync(
            new VendorInvoiceBrowserFilterLegacyRequest(1, Filter: "DIESEL", OnlyPending: true));
        vendors.IsSuccess.Should().BeTrue();
        vendors.Value.Should().ContainSingle(v => v.VendorLegalName == "DIESEL NORTE SA" && v.CurrentBalance == 5800m);

        var deposits = await treasuryService.BrowseDepositCollectionApplicationsAsync(
            new DepositCollectionApplicationFilterLegacyRequest(1, Filter: "RASTREO-9901"));
        deposits.IsSuccess.Should().BeTrue();
        deposits.Value.Should().ContainSingle(d => d.InvoiceFolio == "FA-440" && d.RemainingBalance == 4200m);
    }

    [Fact]
    public async Task L731AndL732_BankReconciliationLifecycleAutoMatchDossierValidation_ShouldMaintainParity()
    {
        var (db, treasuryService) = CreateHarness();
        var account = new BankAccount
        {
            CompanyId = 1,
            BankName = "BBVA Bancomer",
            AccountNumber = "0123456789",
            Clabe = "012580012345678901",
            Alias = "BBVA Operativa MXN",
            CurrentBalance = 50000m
        };
        db.BankAccounts.Add(account);
        db.CompanyParameterSettings.Add(new CompanyParameterSetting
        {
            CompanyId = 1,
            ParameterKey = "CONCILIACION_BANCARIA_VARIACION_AUTOMATICA",
            ParameterName = "Variación Automática",
            ParameterValue = "2.50",
            CreatedBy = "seed"
        });
        await db.SaveChangesAsync();

        var start = new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = new DateTime(2026, 11, 30, 0, 0, 0, DateTimeKind.Utc);

        var headerRes = await treasuryService.UpsertLegacyBankReconciliationHeaderAsync(
            new UpsertLegacyBankReconciliationHeaderRequest(0, 1, account.Id, 2026, 11, start, end, 1, 51200m, "DEFINITIVA", "tesoreria"));
        headerRes.IsSuccess.Should().BeTrue();

        // Duplicado en mismo periodo/cuenta/tipo debe rechazarse
        var dupRes = await treasuryService.UpsertLegacyBankReconciliationHeaderAsync(
            new UpsertLegacyBankReconciliationHeaderRequest(0, 1, account.Id, 2026, 11, start, end, 1, 51200m, "DEFINITIVA", "tesoreria"));
        dupRes.IsSuccess.Should().BeFalse();
        dupRes.ErrorCode.Should().Be("CONFLICT");

        var stmtItem = new BankStatementItem
        {
            CompanyId = 1,
            BankAccountId = account.Id,
            OperationDateUtc = start.AddDays(3),
            ValueDateUtc = start.AddDays(3),
            BankReference = "TR- 88421",
            MovementType = "ABONO",
            Amount = 1200.00m,
            Status = "PENDIENTE",
            BankReconciliationRecordId = headerRes.Value.Id,
            CreatedBy = "import"
        };
        var bookMov = new BankMovement
        {
            CompanyId = 1,
            BankAccountId = account.Id,
            MovementFolio = "MOV-88421",
            MovementType = "INGRESO",
            Category = "COBRO_CLIENTE",
            Amount = 1201.50m,
            Concept = "Transferencia cliente",
            ReferenceNumber = "88421",
            MovementDateUtc = start.AddDays(3),
            CreatedBy = "tesoreria"
        };
        db.BankStatementItems.Add(stmtItem);
        db.BankMovements.Add(bookMov);
        await db.SaveChangesAsync();

        // AutoMatch con normalización TR- y variación <= 2.50
        var matched = await treasuryService.AutoMatchLegacyBankReconciliationAsync(
            new BankReconciliationActionByIdRequest(1, headerRes.Value.Id, "tesoreria"));
        matched.IsSuccess.Should().BeTrue();
        matched.Value.Should().Be(1);

        // Cierre sin CARATULA/ANEXO1..4 debe fallar (stp_ConciliacionBancaria_validaDoctos)
        var closeFail = await treasuryService.CloseLegacyBankReconciliationAsync(
            new BankReconciliationActionByIdRequest(1, headerRes.Value.Id, "tesoreria"));
        closeFail.IsSuccess.Should().BeFalse();
        closeFail.ErrorCode.Should().Be("MISSING_DOSSIER_DOCUMENTS");

        foreach (var docType in new[] { "CARATULA", "ANEXO1", "ANEXO2", "ANEXO3", "ANEXO4" })
        {
            var docRes = await treasuryService.AttachBankReconciliationDossierDocAsync(
                new AttachBankReconciliationDossierDocRequest(1, headerRes.Value.Id, docType, $"{docType}.pdf", "SHA256-OK", 1024, "tesoreria"));
            docRes.IsSuccess.Should().BeTrue();
        }

        var closed = await treasuryService.CloseLegacyBankReconciliationAsync(
            new BankReconciliationActionByIdRequest(1, headerRes.Value.Id, "tesoreria"));
        closed.IsSuccess.Should().BeTrue();
        closed.Value.Status.Should().Be("CERRADA");
        closed.Value.CanReopen.Should().BeTrue();

        // Limpiar conciliación cerrada debe retornar -2 / CONCILIACION_CERRADA
        var clearClosed = await treasuryService.ClearLegacyBankReconciliationMatchesAsync(
            new BankReconciliationActionByIdRequest(1, headerRes.Value.Id, "tesoreria"));
        clearClosed.IsSuccess.Should().BeFalse();
        clearClosed.ErrorCode.Should().Be("CONCILIACION_CERRADA");

        var reopened = await treasuryService.ReopenLegacyBankReconciliationAsync(
            new BankReconciliationActionByIdRequest(1, headerRes.Value.Id, "supervisor"));
        reopened.IsSuccess.Should().BeTrue();
        reopened.Value.Status.Should().Be("ABIERTA");

        var unreconciled = await treasuryService.UnreconcileLegacyBankMatchAsync(
            new UnreconcileBankMatchLegacyRequest(1, headerRes.Value.Id, stmtItem.Id, "supervisor"));
        unreconciled.IsSuccess.Should().BeTrue();

        var deletedDay = await treasuryService.DeleteLegacyBankReconciliationDayAsync(
            new DeleteBankReconciliationStatementDayRequest(1, headerRes.Value.Id, start.AddDays(3), "supervisor"));
        deletedDay.IsSuccess.Should().BeTrue();
        deletedDay.Value.Should().Be(1);
    }
}
