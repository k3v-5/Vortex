using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class VendorInvoicingAuthorizationTests
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    private readonly Mock<ITenantContext> _tenantContextMock;

    public VendorInvoicingAuthorizationTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"VendorInvoicingAuthDb_{Guid.NewGuid()}")
            .Options;

        _tenantContextMock = new Mock<ITenantContext>();
        _tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(0);

        _dbContext = new VortexDbContext(options, _tenantContextMock.Object);

        _policyProviderMock = new Mock<ITenantPolicyProvider>();
        _policyProviderMock
            .Setup(p => p.GetPolicy<IVendorInvoicingPolicy>(1))
            .Returns(new DefaultVendorInvoicingPolicy());

        _policyProviderMock
            .Setup(p => p.GetPolicy<IVendorInvoicingPolicy>(2))
            .Returns(new StrictProfileVendorInvoicingPolicy());
    }

    [Fact]
    public async Task AuthorizeVendorInvoiceAsync_Fails_WhenCarrierComplementMissingForStrictTenant()
    {
        var service = new VendorInvoicingService(_dbContext, _policyProviderMock.Object, _tenantContextMock.Object, NullLogger<VendorInvoicingService>.Instance);

        var inv = new VendorTaxInvoice
        {
            CompanyId = 2,
            InternalFolio = "CXP-202610-0004",
            InvoiceFolio = "PROV-CARRIER-NO-CP",
            FiscalUuid = Guid.NewGuid().ToString(),
            VendorRfc = "TRN010101ABC",
            VendorLegalName = "Transportista Tercero S.A.",
            ExpenseCategory = VendorExpenseCategory.FletePermisionarioTercero,
            TotalAmount = 18000.0m,
            OutstandingBalance = 18000.0m,
            SatStatus = VendorInvoiceSatStatus.Vigente,
            ApprovalStatus = VendorInvoiceApprovalStatus.EnAprobacion
        };
        _dbContext.VendorTaxInvoices.Add(inv);
        await _dbContext.SaveChangesAsync();

        var authReq = new AuthorizeVendorInvoiceRequest(
            InvoiceId: inv.Id,
            AuthorizerUsername: "gerente_cxp",
            Notes: "Intento de autorización sin Carta Porte",
            DualApprovalGranted: true
        );

        var res = await service.AuthorizeVendorInvoiceAsync(authReq);

        res.IsSuccess.Should().BeFalse();
        res.Error.Should().Contain("Carta Porte");
    }

    [Fact]
    public async Task AuthorizeVendorInvoiceAsync_Fails_WhenDualApprovalRequiredAndNotGranted()
    {
        var service = new VendorInvoicingService(_dbContext, _policyProviderMock.Object, _tenantContextMock.Object, NullLogger<VendorInvoicingService>.Instance);

        var inv = new VendorTaxInvoice
        {
            CompanyId = 2,
            InternalFolio = "CXP-202610-0005",
            InvoiceFolio = "PROV-HIGH-AMOUNT",
            FiscalUuid = Guid.NewGuid().ToString(),
            VendorRfc = "DIE010101XYZ",
            VendorLegalName = "Combustibles del Norte S.A.",
            ExpenseCategory = VendorExpenseCategory.CombustibleDiesel,
            TotalAmount = 65000.0m,
            OutstandingBalance = 65000.0m,
            SatStatus = VendorInvoiceSatStatus.Vigente,
            ApprovalStatus = VendorInvoiceApprovalStatus.EnAprobacion
        };
        _dbContext.VendorTaxInvoices.Add(inv);
        await _dbContext.SaveChangesAsync();

        var authReq = new AuthorizeVendorInvoiceRequest(
            InvoiceId: inv.Id,
            AuthorizerUsername: "analista_cxp",
            Notes: "Aprobación simple sin firma dual",
            DualApprovalGranted: false
        );

        var res = await service.AuthorizeVendorInvoiceAsync(authReq);

        res.IsSuccess.Should().BeFalse();
        res.Error.Should().Contain("Doble Autorización Mancomunada Obligatoria");
    }

    [Fact]
    public async Task AuthorizeVendorInvoiceAsync_Succeeds_AndGeneratesSha256DigitalSeal()
    {
        var service = new VendorInvoicingService(_dbContext, _policyProviderMock.Object, _tenantContextMock.Object, NullLogger<VendorInvoicingService>.Instance);

        var inv = new VendorTaxInvoice
        {
            CompanyId = 1,
            InternalFolio = "CXP-202610-0006",
            InvoiceFolio = "PROV-AUTH-OK",
            FiscalUuid = Guid.NewGuid().ToString(),
            VendorRfc = "REF990101ABC",
            VendorLegalName = "Refacciones Kenworth S.A.",
            ExpenseCategory = VendorExpenseCategory.RefaccionesTaller,
            TotalAmount = 12000.0m,
            OutstandingBalance = 12000.0m,
            SatStatus = VendorInvoiceSatStatus.Vigente,
            ApprovalStatus = VendorInvoiceApprovalStatus.EnAprobacion
        };
        _dbContext.VendorTaxInvoices.Add(inv);
        await _dbContext.SaveChangesAsync();

        var authReq = new AuthorizeVendorInvoiceRequest(
            InvoiceId: inv.Id,
            AuthorizerUsername: "jefe_compras",
            Notes: "Factura revisada contra remisión de almacén",
            DualApprovalGranted: false
        );

        var res = await service.AuthorizeVendorInvoiceAsync(authReq);

        res.IsSuccess.Should().BeTrue();
        res.Value.ApprovalStatus.Should().Be(VendorInvoiceApprovalStatus.Aprobada);
        res.Value.DigitalSealSha256.Should().NotBeNullOrWhiteSpace();
        res.Value.DigitalSealSha256!.Length.Should().Be(64);
    }

    [Fact]
    public async Task BatchPostToAccountingAsync_PostsApprovedInvoices_AndGeneratesJournalFolios()
    {
        var service = new VendorInvoicingService(_dbContext, _policyProviderMock.Object, _tenantContextMock.Object, NullLogger<VendorInvoicingService>.Instance);

        var inv1 = new VendorTaxInvoice
        {
            CompanyId = 1,
            InternalFolio = "CXP-202610-0007",
            InvoiceFolio = "FAC-POST-01",
            FiscalUuid = Guid.NewGuid().ToString(),
            VendorRfc = "PRV010101AA1",
            VendorLegalName = "Proveedor 1",
            TotalAmount = 15000.0m,
            OutstandingBalance = 15000.0m,
            ApprovalStatus = VendorInvoiceApprovalStatus.Aprobada
        };

        var inv2 = new VendorTaxInvoice
        {
            CompanyId = 1,
            InternalFolio = "CXP-202610-0008",
            InvoiceFolio = "FAC-POST-02",
            FiscalUuid = Guid.NewGuid().ToString(),
            VendorRfc = "PRV010101AA2",
            VendorLegalName = "Proveedor 2",
            TotalAmount = 22000.0m,
            OutstandingBalance = 22000.0m,
            ApprovalStatus = VendorInvoiceApprovalStatus.Aprobada
        };

        _dbContext.VendorTaxInvoices.AddRange(inv1, inv2);
        await _dbContext.SaveChangesAsync();

        var postReq = new BatchPostVendorInvoicesRequest(
            CompanyId: 1,
            InvoiceIds: new List<int> { inv1.Id, inv2.Id },
            PostedByUsername: "contador_general",
            AccountingPeriodCode: "2026-10"
        );

        var res = await service.ProcessPostToAccountingAsync(postReq);

        res.IsSuccess.Should().BeTrue();
        res.Value.TotalProcessed.Should().Be(2);
        res.Value.TotalSucceeded.Should().Be(2);
        res.Value.TotalFailed.Should().Be(0);

        var updated1 = await _dbContext.VendorTaxInvoices.FindAsync(inv1.Id);
        updated1!.ApprovalStatus.Should().Be(VendorInvoiceApprovalStatus.Contabilizada);
        updated1.AccountingJournalEntryFolio.Should().StartWith("POL-CXP-");
    }

    [Fact]
    public async Task RecordCancellationAsync_UpdatesStatusAndAppendsLog()
    {
        var service = new VendorInvoicingService(_dbContext, _policyProviderMock.Object, _tenantContextMock.Object, NullLogger<VendorInvoicingService>.Instance);

        var inv = new VendorTaxInvoice
        {
            CompanyId = 1,
            InternalFolio = "CXP-202610-0009",
            InvoiceFolio = "FAC-CANCELAR",
            FiscalUuid = Guid.NewGuid().ToString(),
            VendorRfc = "PRV010101CC1",
            VendorLegalName = "Proveedor de Prueba",
            TotalAmount = 18000.0m,
            OutstandingBalance = 18000.0m,
            SatStatus = VendorInvoiceSatStatus.Vigente,
            ApprovalStatus = VendorInvoiceApprovalStatus.Aprobada
        };
        _dbContext.VendorTaxInvoices.Add(inv);
        await _dbContext.SaveChangesAsync();

        var cancelReq = new RecordVendorInvoiceCancellationRequest(
            InvoiceId: inv.Id,
            SatCancellationReasonCode: "02",
            ReplacementFiscalUuid: null,
            RequestedByUsername: "auditor_fiscal",
            CancellationReceiptXmlSnippet: "<acuseCancelacion></acuseCancelacion>",
            CancellationNotes: "Factura cancelada por proveedor por error en método de pago"
        );

        var res = await service.CreateCancellationAsync(cancelReq);

        res.IsSuccess.Should().BeTrue();
        res.Value.SatStatus.Should().Be(VendorInvoiceSatStatus.Cancelado);
        res.Value.ApprovalStatus.Should().Be(VendorInvoiceApprovalStatus.Rechazada);

        var logs = await _dbContext.VendorInvoiceCancellationLogs.Where(l => l.VendorTaxInvoiceId == inv.Id).ToListAsync();
        logs.Should().HaveCount(1);
        logs[0].SatCancellationReasonCode.Should().Be("02");
    }
}
