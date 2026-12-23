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

public class SubLotD01140BillingAndTreasuryRepTests
{
    private static (VortexDbContext db, CommercialAgreementsPricingService commercialService, TreasuryService treasuryService, InvoiceService invoiceService) CreateHarness()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"SubLotD01140BillTreas_{Guid.NewGuid()}")
            .Options;

        var db = new VortexDbContext(options);
        var tenantCtxMock = new Mock<ITenantContext>();
        tenantCtxMock.Setup(c => c.CurrentCompanyId).Returns(1);
        tenantCtxMock.Setup(c => c.CurrentUser).Returns("test_admin");
        var tenantCtx = tenantCtxMock.Object;

        var commercialService = new CommercialAgreementsPricingService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            NullLogger<CommercialAgreementsPricingService>.Instance);

        var treasuryService = new TreasuryService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            tenantCtx,
            Mock.Of<IPacTimbradoService>(),
            NullLogger<TreasuryService>.Instance,
            Mock.Of<IValidator<CreateBankAccountRequest>>(),
            Mock.Of<IValidator<CreateBankMovementRequest>>(),
            Mock.Of<IValidator<ReconcileBankMovementRequest>>(),
            Mock.Of<IValidator<CreatePaymentComplementRequest>>());

        var invoiceService = new InvoiceService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<IPacTimbradoService>());

        return (db, commercialService, treasuryService, invoiceService);
    }

    [Fact]
    public async Task L724_CollectionVsPayableComparison_ShouldComputeBucketsAndValidateVendorBankAndBalance()
    {
        var (db, commercialService, _, _) = CreateHarness();
        var cutoff = new DateTime(2026, 11, 18, 0, 0, 0, DateTimeKind.Utc);

        db.AccountsReceivableInvoices.AddRange(
            new AccountsReceivableInvoice
            {
                CompanyId = 1,
                InvoiceFolio = "FA-01",
                FiscalUuid = "UUID-AR-1",
                CustomerId = 10,
                CustomerName = "CLIENTE A",
                IssuedAtUtc = cutoff.AddDays(-35),
                DueDateUtc = cutoff.AddDays(-5),
                TotalAmount = 5000m,
                OutstandingBalance = 5000m,
                CreatedBy = "seed"
            },
            new AccountsReceivableInvoice
            {
                CompanyId = 1,
                InvoiceFolio = "FA-02",
                FiscalUuid = "UUID-AR-2",
                CustomerId = 10,
                CustomerName = "CLIENTE A",
                IssuedAtUtc = cutoff.AddDays(-10),
                DueDateUtc = cutoff.AddDays(5),
                TotalAmount = 8000m,
                OutstandingBalance = 8000m,
                CreatedBy = "seed"
            },
            new AccountsReceivableInvoice
            {
                CompanyId = 1,
                InvoiceFolio = "FA-03",
                FiscalUuid = "UUID-AR-3",
                CustomerId = 10,
                CustomerName = "CLIENTE A",
                IssuedAtUtc = cutoff.AddDays(-2),
                DueDateUtc = cutoff.AddDays(45),
                TotalAmount = 12000m,
                OutstandingBalance = 12000m,
                CreatedBy = "seed"
            });

        var vendorInvValid = new VendorInvoice
        {
            CompanyId = 1,
            VendorId = 200,
            VendorRfc = "PROV010101AAA",
            VendorLegalName = "REFACCIONES NORTE",
            Series = "FP",
            Folio = "7701",
            Uuid = "UUID-AP-7701",
            PurchaseOrderFolio = "OC-990",
            IssueDateUtc = cutoff.AddDays(-5),
            DueDateUtc = cutoff.AddDays(10),
            TotalAmount = 10000m,
            CurrentBalance = 6000m,
            Status = "RECIBIDA",
            CreatedBy = "seed"
        };
        var vendorInvNoBank = new VendorInvoice
        {
            CompanyId = 1,
            VendorId = 201,
            VendorRfc = "SINB010101BBB",
            VendorLegalName = "SIN CUENTA SA",
            Series = "FP",
            Folio = "7702",
            Uuid = "UUID-AP-7702",
            PurchaseOrderFolio = "OC-991",
            IssueDateUtc = cutoff.AddDays(-15),
            DueDateUtc = cutoff.AddDays(-1),
            TotalAmount = 4000m,
            CurrentBalance = 4000m,
            Status = "RECIBIDA",
            CreatedBy = "seed"
        };
        db.VendorInvoices.AddRange(vendorInvValid, vendorInvNoBank);

        db.BeneficiaryBankAccounts.Add(new BeneficiaryBankAccount
        {
            CompanyId = 1,
            BeneficiaryId = 200,
            BeneficiaryName = "REFACCIONES NORTE",
            BankId = 1,
            AccountNumber = "1234567890",
            Clabe = "012580012345678901",
            Status = "ACTIVA",
            CreatedBy = "seed"
        });
        await db.SaveChangesAsync();

        var comparison = await commercialService.GetCollectionVsPayableComparisonAsync(
            new CollectionVsPayableComparisonFilterLegacyRequest(1, cutoff, IntervalDays: 10));
        comparison.IsSuccess.Should().BeTrue();
        comparison.Value.TotalArOverdue.Should().Be(5000m);
        comparison.Value.TotalArProjected.Should().Be(20000m);
        comparison.Value.TotalArPortfolio.Should().Be(25000m);
        comparison.Value.TotalApScheduledBalance.Should().Be(10000m);
        comparison.Value.NetCashPosition.Should().Be(10000m);

        // Regla PickPagosCompras: ValidarSiTieneCuenta
        var noBankCheck = await commercialService.ValidatePayablePaymentSelectionAsync(
            new ValidatePayablePaymentSelectionLegacyRequest(1, vendorInvNoBank.Id, 1000m));
        noBankCheck.IsSuccess.Should().BeFalse();
        noBankCheck.Error.Should().Contain("cuenta de banco activa");

        // Regla PickPagosCompras: ValidaPago (> CurrentBalance)
        var overpayCheck = await commercialService.ValidatePayablePaymentSelectionAsync(
            new ValidatePayablePaymentSelectionLegacyRequest(1, vendorInvValid.Id, 7500m));
        overpayCheck.IsSuccess.Should().BeFalse();
        overpayCheck.Error.Should().Contain("mayor al total de la factura");

        var validCheck = await commercialService.ValidatePayablePaymentSelectionAsync(
            new ValidatePayablePaymentSelectionLegacyRequest(1, vendorInvValid.Id, 6000m));
        validCheck.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task L725AndL726_PaymentComplementBrowserSatSyncAndMonitor_ShouldMaintainStrictParity()
    {
        var (db, _, treasuryService, invoiceService) = CreateHarness();

        var company = new Company { BusinessName = "Vortex Logistics", Rfc = "VLO200101AAA", IsActive = true };
        db.Companies.Add(company);
        await db.SaveChangesAsync();

        var rep = new PaymentComplement
        {
            CompanyId = company.Id,
            Folio = "REP-140",
            Series = "REP",
            ClientId = 10,
            ClientRfc = "CTE010101AAA",
            ClientBusinessName = "CLIENTE REP SA",
            TotalAmountPaid = 11600m,
            Status = "EN PROCESO DE CANCELACION",
            Stamp = new PaymentComplementStamp
            {
                SatUuid = "UUID-COMP-140",
                SatCertificateNumber = "30001000000400002434"
            },
            CreatedBy = "seed"
        };
        db.PaymentComplements.Add(rep);
        await db.SaveChangesAsync();

        var cfdiRep = new CfdiPaymentComplementRep
        {
            CompanyId = company.Id,
            Serie = "PAG",
            Folio = "900",
            RfcEmisor = "VLO200101AAA",
            NombreEmisor = "Vortex Logistics",
            RfcReceptor = "CTE010101AAA",
            NombreReceptor = "CLIENTE REP SA",
            MontoTotal = 11600m,
            UuidSat = "UUID-CFDI-REP-900",
            EstatusTimbrado = "Timbrado",
            CreatedBy = "seed"
        };
        db.CfdiPaymentComplementReps.Add(cfdiRep);
        await db.SaveChangesAsync();

        var doctoRel = new PaymentComplementDoctoRelacionado
        {
            ComplementoId = cfdiRep.Id,
            IdDocumentoDR = "OLD-DOC-UUID",
            SerieDR = "A",
            FolioDR = "100",
            MonedaDR = "MXN",
            ObjetoImpDR = "02",
            CreatedBy = "seed"
        };
        db.PaymentComplementDoctoRelacionados.Add(doctoRel);

        db.PaymentReceiptComplements.Add(new PaymentReceiptComplement
        {
            CompanyId = company.Id,
            Folio = "RCP-500",
            Serie = "REP",
            CustomerId = 10,
            CustomerName = "CLIENTE MONITOR",
            CustomerRfc = "MON010101AAA",
            TotalAmountPaid = 5800m,
            FiscalUuid = "UUID-MON-500",
            IsReconciled = true,
            CreatedBy = "seed"
        });
        await db.SaveChangesAsync();

        // L725: Solicitud rechazada + Vigente debe revertir a TIMBRADO
        var rejectedCancel = await treasuryService.UpdatePaymentComplementSatCheckStatusAsync(
            new UpdatePaymentComplementSatCheckStatusLegacyRequest(
                company.Id, "UUID-COMP-140", "S - Comprobante obtenido satisfactoriamente.",
                "Vigente", "Cancelable con aceptación", "Solicitud rechazada",
                "200", false, false, false, "TIMBRADO", "Rechazo cliente", false, "sat_sync"));
        rejectedCancel.IsSuccess.Should().BeTrue();
        rejectedCancel.Value.Status.Should().Be("TIMBRADO");

        // L725: Actualizar campos Documento Relacionado
        var relUpdate = await treasuryService.UpdatePaymentComplementRelDocSatFieldsAsync(
            new UpdatePaymentComplementRelDocSatFieldsLegacyRequest(
                company.Id, doctoRel.Id, "NEW-DOC-UUID-40", "B", "205", "USD", "02", "admin"));
        relUpdate.IsSuccess.Should().BeTrue();
        (await db.PaymentComplementDoctoRelacionados.FirstAsync(d => d.Id == doctoRel.Id)).IdDocumentoDR.Should().Be("NEW-DOC-UUID-40");

        // L725: Browser query
        var browsed = await treasuryService.BrowsePaymentComplementsAsync(
            new PaymentComplementBrowserFilterLegacyRequest(company.Id, Search: "UUID-COMP-140"));
        browsed.IsSuccess.Should().BeTrue();
        browsed.Value.Should().ContainSingle(x => x.SatState == "Vigente");

        // L726: Monitor + pending SAT check by UUID
        var monitored = await invoiceService.MonitorPaymentComplementsAsync(
            new PaymentComplementMonitorFilterLegacyRequest(company.Id, CustomerRfc: "MON010101AAA"));
        monitored.IsSuccess.Should().BeTrue();
        monitored.Value.Should().ContainSingle(x => x.Folio == "RCP-500");

        var pendingSat = await invoiceService.GetPendingSatStatusCheckComplementsAsync(company.Id, "UUID-COMP-140");
        pendingSat.IsSuccess.Should().BeTrue();
        pendingSat.Value.Should().ContainSingle(x => x.FiscalUuid == "UUID-COMP-140" && x.IssuerRfc == "VLO200101AAA");
    }
}
