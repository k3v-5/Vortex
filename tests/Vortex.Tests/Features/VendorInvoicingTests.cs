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

public class VendorInvoicingTests
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    private readonly Mock<ITenantContext> _tenantContextMock;

    public VendorInvoicingTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"VendorInvoicingDb_{Guid.NewGuid()}")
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
    public async Task RegisterVendorInvoiceAsync_Succeeds_AndCalculates4PercentIvaWithholding()
    {
        var service = new VendorInvoicingService(_dbContext, _policyProviderMock.Object, _tenantContextMock.Object, NullLogger<VendorInvoicingService>.Instance);
        var req = new RegisterVendorInvoiceRequest(
            CompanyId: 1,
            Series: "F",
            InvoiceFolio: "PROV-2026-9901",
            FiscalUuid: Guid.NewGuid().ToString(),
            IssuedAtUtc: DateTime.UtcNow,
            StampedAtUtc: DateTime.UtcNow,
            VendorId: 401,
            VendorRfc: "TFE980101XYZ",
            VendorLegalName: "Transportes Fletes Express S.A. de C.V.",
            VendorTaxRegime: "601",
            VendorPostalCode: "64000",
            ReceiverRfc: "TNO950101XYZ",
            ReceiverLegalName: "Vortex Transportes S.A.",
            CfdiUse: "G03",
            SubtotalAmount: 50000.0m,
            DiscountAmount: 0m,
            IvaAmount: 8000.0m,
            IvaWithholdingAmount: null,
            IsrWithholdingAmount: 0m,
            TotalAmount: 54000.0m,
            CurrencyCode: "MXN",
            ExchangeRate: 1.0m,
            PaymentMethod: VendorPaymentMethod.PPD,
            PaymentFormCode: "99",
            ExpenseCategory: VendorExpenseCategory.FletePermisionarioTercero,
            PurchaseOrderId: null,
            PurchaseOrderFolio: null,
            PurchaseOrderTotalExpected: null,
            XmlStorageUri: "/storage/xml/prov-9901.xml",
            PdfStorageUri: "/storage/pdf/prov-9901.pdf",
            Notes: "Flete foráneo consolidado",
            Items: new List<RegisterVendorInvoiceItemRequest>
            {
                new(1, "78101802", "E48", "SRV-FLETE", "Servicio Flete Carretero", 1, 50000m, 50000m, 0m, 16m, 8000m, 58000m, null, null, null)
            },
            AddendaFields: new Dictionary<string, string>
            {
                ["NumeroContrato"] = "CONTRATO-2026-044"
            }
        );

        var res = await service.CreateVendorInvoiceAsync(req);

        res.IsSuccess.Should().BeTrue();
        res.Value.InternalFolio.Should().StartWith("CXP-");
        res.Value.IvaWithholdingAmount.Should().Be(2000.0m);
        res.Value.Items.Should().HaveCount(1);
        res.Value.Addendas.Should().HaveCount(1);
        res.Value.SatStatus.Should().Be(VendorInvoiceSatStatus.PendienteValidacion);
    }

    [Fact]
    public async Task RegisterVendorInvoiceAsync_Fails_WhenUuidAlreadyExists()
    {
        var service = new VendorInvoicingService(_dbContext, _policyProviderMock.Object, _tenantContextMock.Object, NullLogger<VendorInvoicingService>.Instance);
        var uuid = Guid.NewGuid().ToString();

        _dbContext.VendorTaxInvoices.Add(new VendorTaxInvoice
        {
            CompanyId = 1,
            InternalFolio = "CXP-202610-0001",
            InvoiceFolio = "FAC-EXISTENTE",
            FiscalUuid = uuid,
            VendorRfc = "PRV010101AAA",
            VendorLegalName = "Proveedor Existente",
            TotalAmount = 25000.0m,
            OutstandingBalance = 25000.0m
        });
        await _dbContext.SaveChangesAsync();

        var req = new RegisterVendorInvoiceRequest(
            CompanyId: 1,
            Series: "A",
            InvoiceFolio: "FAC-DUPLICADA",
            FiscalUuid: uuid,
            IssuedAtUtc: DateTime.UtcNow,
            StampedAtUtc: DateTime.UtcNow,
            VendorId: 402,
            VendorRfc: "PRV010101AAA",
            VendorLegalName: "Proveedor Existente",
            VendorTaxRegime: "601",
            VendorPostalCode: "64000",
            ReceiverRfc: "TNO950101XYZ",
            ReceiverLegalName: "Vortex Transportes S.A.",
            CfdiUse: "G03",
            SubtotalAmount: 25000.0m,
            DiscountAmount: 0m,
            IvaAmount: 4000.0m,
            IvaWithholdingAmount: 0m,
            IsrWithholdingAmount: 0m,
            TotalAmount: 29000.0m,
            CurrencyCode: "MXN",
            ExchangeRate: 1.0m,
            PaymentMethod: VendorPaymentMethod.PUE,
            PaymentFormCode: "03",
            ExpenseCategory: VendorExpenseCategory.RefaccionesTaller,
            PurchaseOrderId: null,
            PurchaseOrderFolio: null,
            PurchaseOrderTotalExpected: null,
            XmlStorageUri: null,
            PdfStorageUri: null,
            Notes: null,
            Items: null,
            AddendaFields: null
        );

        var res = await service.CreateVendorInvoiceAsync(req);

        res.IsSuccess.Should().BeFalse();
        res.Error.Should().Contain("ya se encuentra registrada en la bóveda");
    }

    [Fact]
    public async Task RegisterVendorInvoiceAsync_Fails_WhenPurchaseOrderVarianceExceeded()
    {
        var service = new VendorInvoicingService(_dbContext, _policyProviderMock.Object, _tenantContextMock.Object, NullLogger<VendorInvoicingService>.Instance);
        var req = new RegisterVendorInvoiceRequest(
            CompanyId: 1,
            Series: "F",
            InvoiceFolio: "PROV-DISCREPANCIA",
            FiscalUuid: Guid.NewGuid().ToString(),
            IssuedAtUtc: DateTime.UtcNow,
            StampedAtUtc: DateTime.UtcNow,
            VendorId: 403,
            VendorRfc: "REF010101REF",
            VendorLegalName: "Refaccionaria Pesada S.A.",
            VendorTaxRegime: "601",
            VendorPostalCode: "64000",
            ReceiverRfc: "TNO950101XYZ",
            ReceiverLegalName: "Vortex Transportes S.A.",
            CfdiUse: "G03",
            SubtotalAmount: 80000.0m,
            DiscountAmount: 0m,
            IvaAmount: 12800.0m,
            IvaWithholdingAmount: 0m,
            IsrWithholdingAmount: 0m,
            TotalAmount: 92800.0m,
            CurrencyCode: "MXN",
            ExchangeRate: 1.0m,
            PaymentMethod: VendorPaymentMethod.PPD,
            PaymentFormCode: "99",
            ExpenseCategory: VendorExpenseCategory.RefaccionesTaller,
            PurchaseOrderId: 105,
            PurchaseOrderFolio: "OC-2026-00105",
            PurchaseOrderTotalExpected: 80000.0m,
            XmlStorageUri: null,
            PdfStorageUri: null,
            Notes: null,
            Items: null,
            AddendaFields: null
        );

        var res = await service.CreateVendorInvoiceAsync(req);

        res.IsSuccess.Should().BeFalse();
        res.Error.Should().Contain("Discrepancia en Orden de Compra");
    }

    [Fact]
    public async Task ValidateSatAndBlacklistAsync_RejectsInvoice_WhenVendorIsIn69BBlacklist()
    {
        var service = new VendorInvoicingService(_dbContext, _policyProviderMock.Object, _tenantContextMock.Object, NullLogger<VendorInvoicingService>.Instance);

        var inv = new VendorTaxInvoice
        {
            CompanyId = 1,
            InternalFolio = "CXP-202610-0002",
            InvoiceFolio = "PROV-EFOS",
            FiscalUuid = Guid.NewGuid().ToString(),
            VendorRfc = "EFO010101AAA",
            VendorLegalName = "Facturadora Fantasma S.A.",
            TotalAmount = 45000.0m,
            OutstandingBalance = 45000.0m,
            SatStatus = VendorInvoiceSatStatus.PendienteValidacion
        };
        _dbContext.VendorTaxInvoices.Add(inv);
        await _dbContext.SaveChangesAsync();

        var valReq = new ValidateVendorInvoiceSatRequest(
            InvoiceId: inv.Id,
            SatStatus: VendorInvoiceSatStatus.Vigente,
            BlacklistStatus: VendorTaxBlacklistStatus.Definitivo,
            ValidationMessage: "Contribuyente listado en DOF como EFOS Definitivo"
        );

        var res = await service.ValidateSatAndBlacklistAsync(valReq);

        res.IsSuccess.Should().BeFalse();
        res.Error.Should().Contain("EFOS Definitivo");

        var updated = await _dbContext.VendorTaxInvoices.FindAsync(inv.Id);
        updated!.SatStatus.Should().Be(VendorInvoiceSatStatus.RechazadoListaNegra69B);
        updated.ApprovalStatus.Should().Be(VendorInvoiceApprovalStatus.Rechazada);
    }

    [Fact]
    public async Task ValidateSatAndBlacklistAsync_Succeeds_WhenSatStatusVigente()
    {
        var service = new VendorInvoicingService(_dbContext, _policyProviderMock.Object, _tenantContextMock.Object, NullLogger<VendorInvoicingService>.Instance);

        var inv = new VendorTaxInvoice
        {
            CompanyId = 1,
            InternalFolio = "CXP-202610-0003",
            InvoiceFolio = "PROV-VIGENTE",
            FiscalUuid = Guid.NewGuid().ToString(),
            VendorRfc = "CUM980101XYZ",
            VendorLegalName = "Cummins México S. de R.L.",
            TotalAmount = 35000.0m,
            OutstandingBalance = 35000.0m,
            SatStatus = VendorInvoiceSatStatus.PendienteValidacion
        };
        _dbContext.VendorTaxInvoices.Add(inv);
        await _dbContext.SaveChangesAsync();

        var valReq = new ValidateVendorInvoiceSatRequest(
            InvoiceId: inv.Id,
            SatStatus: VendorInvoiceSatStatus.Vigente,
            BlacklistStatus: VendorTaxBlacklistStatus.Limpio,
            ValidationMessage: "CFDI 4.0 verificado exitosamente ante WS del SAT"
        );

        var res = await service.ValidateSatAndBlacklistAsync(valReq);

        res.IsSuccess.Should().BeTrue();
        res.Value.SatStatus.Should().Be(VendorInvoiceSatStatus.Vigente);
        res.Value.ApprovalStatus.Should().Be(VendorInvoiceApprovalStatus.EnAprobacion);
    }
}
