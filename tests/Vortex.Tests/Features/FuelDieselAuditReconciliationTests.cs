using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class FuelDieselAuditReconciliationTests
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    private readonly Mock<ITenantContext> _tenantContextMock;
    private readonly IFuelDieselAuditService _service;

    public FuelDieselAuditReconciliationTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"FuelDieselAuditReconciliationDb_{Guid.NewGuid()}")
            .Options;

        _tenantContextMock = new Mock<ITenantContext>();
        _tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(0);
        _tenantContextMock.Setup(t => t.CurrentUser).Returns("AUDITOR_COMBUSTIBLE");

        _dbContext = new VortexDbContext(options, _tenantContextMock.Object);

        _policyProviderMock = new Mock<ITenantPolicyProvider>();
        _policyProviderMock
            .Setup(p => p.GetPolicy<IFuelDieselAuditPolicy>(1))
            .Returns(new DefaultFuelDieselAuditPolicy());
        _policyProviderMock
            .Setup(p => p.GetPolicy<IFuelDieselAuditPolicy>(2))
            .Returns(new StrictProfileFuelDieselAuditPolicy());

        var createVoucherValidator = new CreateFuelVoucherRequestValidator();
        var dispensationValidator = new RegisterFuelDispensationRequestValidator();
        var ecmAuditValidator = new AuditEcmPerformanceRequestValidator();
        var anomalyValidator = new InvestigateFuelAnomalyRequestValidator();
        var reconcileValidator = new ReconcileFuelWithVendorInvoiceRequestValidator();
        var externalCardValidator = new ImportExternalCardBatchRequestValidator();
        var upsertPricingValidator = new UpsertFuelPricingRequestValidator();

        _service = new FuelDieselAuditService(
            _dbContext,
            _policyProviderMock.Object,
            _tenantContextMock.Object,
            createVoucherValidator,
            dispensationValidator,
            ecmAuditValidator,
            anomalyValidator,
            reconcileValidator,
            externalCardValidator,
            upsertPricingValidator
        );
    }

    [Fact]
    public async Task ReconcileFuelWithVendorInvoice_Company1_ToleratesUpTo50Mxn_Succeeds()
    {
        var voucher = new FuelVoucher
        {
            CompanyId = 1,
            VoucherFolio = "VAL-COMB-202610-00088",
            Status = "DESPACHADO"
        };
        _dbContext.FuelVouchers.Add(voucher);
        await _dbContext.SaveChangesAsync();

        var dispensation = new FuelDispensation
        {
            CompanyId = 1,
            FuelVoucherId = voucher.Id,
            DispensationTicketFolio = "TCK-RECON-01",
            DispensedLiters = 428.57m,
            PricePerLiter = 24.50m,
            TotalAmountMxn = 10500m,
            Status = "SURTIDO",
            IsReconciledWithVendorInvoice = false
        };
        _dbContext.FuelDispensations.Add(dispensation);
        await _dbContext.SaveChangesAsync();

        var request = new ReconcileFuelWithVendorInvoiceRequest(
            CompanyId: 1,
            VendorInvoiceId: 889,
            VendorInvoiceFolio: "FACT-PEMEX-77881",
            FuelDispensationIds: new List<int> { dispensation.Id },
            InvoiceTotalAmount: 10535m,
            ReconciledByUsername: "ANALISTA_CXP"
        );

        var result = await _service.ReconcileFuelWithVendorInvoiceAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.IsReconciledSuccessfully.Should().BeTrue();
        result.Value.VarianceAmount.Should().Be(35m);
        result.Value.ReconciledDispensationsCount.Should().Be(1);

        var updatedDisp = await _dbContext.FuelDispensations.FindAsync(dispensation.Id);
        updatedDisp!.IsReconciledWithVendorInvoice.Should().BeTrue();
        updatedDisp.Status.Should().Be("CONCILIADO_CXP");

        var updatedVoucher = await _dbContext.FuelVouchers.FindAsync(voucher.Id);
        updatedVoucher!.Status.Should().Be("CONCILIADO");
    }

    [Fact]
    public async Task ReconcileFuelWithVendorInvoice_Company2_ZeroTolerance_FailsOnAnyMismatch()
    {
        var voucher = new FuelVoucher
        {
            CompanyId = 2,
            VoucherFolio = "VAL-COMB-202610-00099",
            Status = "DESPACHADO"
        };
        _dbContext.FuelVouchers.Add(voucher);
        await _dbContext.SaveChangesAsync();

        var dispensation = new FuelDispensation
        {
            CompanyId = 2,
            FuelVoucherId = voucher.Id,
            DispensationTicketFolio = "TCK-RECON-02",
            DispensedLiters = 400m,
            PricePerLiter = 25.00m,
            TotalAmountMxn = 10000m,
            Status = "SURTIDO",
            IsReconciledWithVendorInvoice = false
        };
        _dbContext.FuelDispensations.Add(dispensation);
        await _dbContext.SaveChangesAsync();

        var request = new ReconcileFuelWithVendorInvoiceRequest(
            CompanyId: 2,
            VendorInvoiceId: 990,
            VendorInvoiceFolio: "FACT-SHELL-9988",
            FuelDispensationIds: new List<int> { dispensation.Id },
            InvoiceTotalAmount: 10010m,
            ReconciledByUsername: "AUDITOR_CXP"
        );

        var result = await _service.ReconcileFuelWithVendorInvoiceAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Diferencia en factura de combustible");
    }

    [Fact]
    public async Task ImportExternalCardBatch_ImportsTransactions_Successfully()
    {
        var transactions = new List<ExternalCardItemDto>
        {
            new(
                CardNumberMasked: "**** **** **** 4491",
                AuthorizationNumber: "AUTH-88912",
                TransactionExternalId: "TX-EDENRED-001",
                TransactionDateUtc: DateTime.UtcNow.AddDays(-1),
                MerchantEstablishmentName: "Servicio San Juanito SA de CV",
                MerchantRfc: "SSJ920101AA1",
                MerchantLocationCity: "Querétaro, Qro.",
                LitersPurchased: 350m,
                UnitPrice: 24.60m,
                TotalAmountChargedMxn: 8610m,
                AssociatedUnitTractorId: 101,
                TractorEconomicNumber: "T-101"
            ),
            new(
                CardNumberMasked: "**** **** **** 4492",
                AuthorizationNumber: "AUTH-88913",
                TransactionExternalId: "TX-EDENRED-002",
                TransactionDateUtc: DateTime.UtcNow.AddDays(-1),
                MerchantEstablishmentName: "Gasolinera San Luis Potosí",
                MerchantRfc: "GSL850505BB2",
                MerchantLocationCity: "San Luis Potosí, S.L.P.",
                LitersPurchased: 200m,
                UnitPrice: 24.70m,
                TotalAmountChargedMxn: 4940m,
                AssociatedUnitTractorId: 102,
                TractorEconomicNumber: "T-102"
            )
        };

        var request = new ImportExternalCardBatchRequest(
            CompanyId: 1,
            ProviderCardType: "EDENRED",
            Transactions: transactions
        );

        var result = await _service.ImportExternalCardBatchAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(2);

        var targetCompanyId = request.CompanyId;
        var saved = await _dbContext.ExternalFuelCardTransactions.Where(t => t.CompanyId == targetCompanyId).ToListAsync();
        saved.Count.Should().Be(2);
        saved.Should().Contain(t => t.TransactionExternalId == "TX-EDENRED-001");
    }

    [Fact]
    public async Task UpsertTerminalPricing_ReplacesActivePrice_AndCalculatesTaxesCorrectly()
    {
        var oldPrice = new FuelTerminalPricing
        {
            CompanyId = 1,
            TerminalZoneCode = "TAR-CADEREYTA",
            TerminalZoneName = "Terminal Cadereyta N.L.",
            FuelBrand = "PEMEX",
            BasePricePerLiterExTax = 18.00m,
            IepsFiscalRate = 0.10m,
            IvaTaxRate = 0.16m,
            FinalPumpPriceWithTax = 22.9680m,
            EffectiveDateUtc = DateTime.UtcNow.AddDays(-15),
            IsCurrentActivePrice = true
        };
        _dbContext.FuelTerminalPricings.Add(oldPrice);
        await _dbContext.SaveChangesAsync();

        var request = new UpsertFuelPricingRequest(
            CompanyId: 1,
            TerminalZoneCode: "TAR-CADEREYTA",
            TerminalZoneName: "Terminal Cadereyta N.L.",
            FuelBrand: "PEMEX",
            BasePricePerLiterExTax: 19.00m,
            IepsFiscalRate: 0.10m,
            IvaTaxRate: 0.16m,
            EffectiveDateUtc: DateTime.UtcNow
        );

        var result = await _service.UpdateTerminalPricingAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.FinalPumpPriceWithTax.Should().Be(24.2440m);
        result.Value.IsCurrentActivePrice.Should().BeTrue();

        var targetPricingCompanyId = request.CompanyId;
        var pricings = await _dbContext.FuelTerminalPricings
            .Where(p => p.CompanyId == targetPricingCompanyId && p.TerminalZoneCode == "TAR-CADEREYTA")
            .ToListAsync();

        pricings.Count.Should().Be(2);
        pricings.First(p => p.Id == oldPrice.Id).IsCurrentActivePrice.Should().BeFalse();
        pricings.First(p => p.Id == result.Value.Id).IsCurrentActivePrice.Should().BeTrue();
    }
}
