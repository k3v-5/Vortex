using System;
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

public class Wave09LegacyParityPart1Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave09Part1_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1656_L1677_L1688_L1691_L1703_L1717_L1720_L1765ToL1796_DispatchBillingCommercialTreasuryPettyCash_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        var order = new AssignmentOrder(CompanyOne, "OA", "BIT-901", "SENCILLO", "MTY", "GDL");
        ctx.AssignmentOrders.Add(order);
        var mov = new BankMovement { CompanyId = CompanyOne, BankAccountId = 1, MovementFolio = "BAN-901", Amount = 2500m, MovementDateUtc = now, Concept = "Cobro", CreatedBy = "seed" };
        ctx.BankMovements.Add(mov);
        var cfdi = new CfdiBillingDocument { CompanyId = CompanyOne, Serie = "A", Folio = "901", UuidSat = "11111111-1111-1111-1111-111111111901", RfcEmisor = "VTX010101AAA", RazonSocialEmisor = "Vortex", RfcReceptor = "CLI010101AAA", RazonSocialReceptor = "Cliente", Subtotal = 500m, Total = 580m, EstadoTimbrado = "Timbrado", CreatedBy = "seed" };
        ctx.CfdiBillingDocuments.Add(cfdi);
        var quote = new CommercialQuoteAuthorizationRecord { CompanyId = CompanyOne, QuoteFolio = "COT-901", CustomerId = 10, CustomerName = "Automotriz SA", TotalFreightRate = 12000m, NetFreightRate = 11500m, RequestedBy = "sales", CreatedBy = "seed" };
        ctx.CommercialQuoteAuthorizationRecords.Add(quote);
        var ben = new BeneficiaryMaster { CompanyId = CompanyOne, BeneficiaryCode = "DIST-901", LegalName = "Distribuidor Bajio", TaxId = "DBAJ850101AA1", IsCustomer = true, CreatedBy = "seed" };
        ctx.BeneficiaryMasters.Add(ben);
        var fund = new PettyCashFund { CompanyId = CompanyOne, FundCode = "CC-09", FundName = "Caja 9", CustodianFullName = "Ana", AssignedLimitAmount = 10000m, CurrentBalance = 1000m, PendingReplenishmentAmount = 400m, CreatedBy = "seed" };
        ctx.PettyCashFunds.Add(fund);
        await ctx.SaveChangesAsync();

        var tx = new PettyCashTransaction { CompanyId = CompanyOne, PettyCashFundId = fund.Id, TransactionFolio = "PC-901", BeneficiaryName = "Ana", ConceptDescription = "Viatico", Subtotal = 200m, TotalAmount = 200m, CreatedBy = "seed" };
        ctx.PettyCashTransactions.Add(tx);
        var auth = new PettyCashMovementAuthRecord { CompanyId = CompanyOne, MovementFolio = "REP-901", PettyCashBoxName = fund.FundName, ApplicantName = "Ana", ConceptName = "Reposicion", Amount = 400m, Status = "AUTORIZADA", CreatedBy = "seed" };
        ctx.PettyCashMovementAuthRecords.Add(auth);
        await ctx.SaveChangesAsync();

        var policy = Mock.Of<ITenantPolicyProvider>();
        var tenant = Mock.Of<ITenantContext>();

        // 1. Dispatch bind agreement + bank deposit link
        var aoSvc = new AssignmentOrderService(ctx, policy, NullLogger<AssignmentOrderService>.Instance);
        (await aoSvc.BindAgreementToTripBitacoraWave09Async(CompanyOne, new BindAgreementToTripBitacoraWave09Request(CompanyOne, order.Id, 12, "CONV-12"))).IsSuccess.Should().BeTrue();
        (await aoSvc.LinkBankDepositToTripBitacoraWave09Async(CompanyOne, new LinkDepositToTripBitacoraWave09Request(CompanyOne, order.Id, mov.Id))).IsSuccess.Should().BeTrue();

        // 2. Invoices search + link cancelled CFDI replacement
        var invSvc = new InvoiceService(ctx, policy, Mock.Of<IPacTimbradoService>());
        var vouchers = await invSvc.SearchCfdiVouchersWave09Async(CompanyOne, "Timbrado", "901");
        vouchers.Value.Should().ContainSingle(v => v.Id == cfdi.Id);
        (await invSvc.LinkCancelledReplacementCfdiWave09Async(CompanyOne, new LinkCancelledCfdiReplacementWave09Request(CompanyOne, cfdi.Id, "00000000-0000-0000-0000-000000000099"))).IsSuccess.Should().BeTrue();

        // 3. Commercial cargo COFEPRIS/customs + quote conversion + 3rd-party deposit VAT + distributor
        var comSvc = new CommercialAgreementsPricingService(ctx, policy, NullLogger<CommercialAgreementsPricingService>.Instance);
        var cargo = await comSvc.UpsertOrDeleteAgreementCargoItemWave09Async(CompanyOne, new UpsertAgreementCargoItemWave09Request(CompanyOne, 77, null, "10101500", "Medicamento", 10m, 50m, "STCC-1", "COF-1", "30049099", "UUID-EXT-1"));
        cargo.IsSuccess.Should().BeTrue();
        var conv = await comSvc.ConvertQuoteRouteToAgreementWave09Async(CompanyOne, new ConvertQuoteToAgreementWave09Request(CompanyOne, quote.Id, 45));
        conv.IsSuccess.Should().BeTrue();
        conv.Value!.BaseTariffAmount.Should().Be(11500m);
        (await comSvc.AddThirdPartyDepositChargeWave09Async(CompanyOne, new ThirdPartyDepositChargeWave09Request(CompanyOne, conv.Value.AgreementId, 100m, true))).IsSuccess.Should().BeTrue();
        (await ctx.CommercialCustomerAgreements.FirstAsync(a => a.Id == conv.Value.AgreementId)).BaseTariffAmount.Should().Be(11616m);
        (await comSvc.LinkClientDistributorWave09Async(CompanyOne, new LinkClientDistributorWave09Request(CompanyOne, ben.Id, "DB-01", "BAJIO", 5m))).IsSuccess.Should().BeTrue();

        // 4. Treasury manual reconciliation + Petty cash delivery/replenishment confirmation
        var trSvc = new TreasuryService(ctx, policy, tenant, Mock.Of<IPacTimbradoService>(), NullLogger<TreasuryService>.Instance,
            Mock.Of<IValidator<CreateBankAccountRequest>>(), Mock.Of<IValidator<CreateBankMovementRequest>>(),
            Mock.Of<IValidator<ReconcileBankMovementRequest>>(), Mock.Of<IValidator<CreatePaymentComplementRequest>>());
        var rec = await trSvc.ManualBankReconcileMovementWave09Async(CompanyOne, new ManualBankReconciliationWave09Request(CompanyOne, mov.Id, null, "CONCILIAR"));
        rec.Value!.Status.Should().Be("CONCILIADO");

        var pcSvc = new PettyCashService(ctx, policy);
        var deliv = await pcSvc.ConfirmPettyCashDeliveryWave09Async(CompanyOne, new ConfirmPettyCashDeliveryWave09Request(CompanyOne, tx.Id, "jefe.caja"));
        deliv.IsSuccess.Should().BeTrue();
        var repConf = await pcSvc.ConfirmPettyCashReplenishmentWave09Async(CompanyOne, new ConfirmPettyCashReplenishmentWave09Request(CompanyOne, auth.Id, fund.Id, "auditor"));
        repConf.Value.Should().Be("Confirmacion de Recepcion de Caja Chica Realizada.");
        (await ctx.PettyCashFunds.FirstAsync(f => f.Id == fund.Id)).CurrentBalance.Should().Be(1400m);
    }
}
