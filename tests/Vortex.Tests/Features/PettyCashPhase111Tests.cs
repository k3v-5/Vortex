using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class PettyCashPhase111Tests
{
    private readonly VortexDbContext _context;
    private readonly Mock<ITenantPolicyProvider> _mockPolicyProvider;
    private readonly PettyCashService _service;

    public PettyCashPhase111Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"PettyCashPhase111Db_{Guid.NewGuid()}")
            .Options;

        _context = new VortexDbContext(options);
        _mockPolicyProvider = new Mock<ITenantPolicyProvider>();

        _mockPolicyProvider
            .Setup(p => p.GetPolicy<IPettyCashPolicy>(1))
            .Returns(new DefaultPettyCashPolicy());

        _mockPolicyProvider
            .Setup(p => p.GetPolicy<IPettyCashPolicy>(2))
            .Returns(new StrictProfilePettyCashPolicy());

        _service = new PettyCashService(_context, _mockPolicyProvider.Object);
    }

    private async Task<PettyCashFund> SeedFundAsync(int companyId = 1, decimal limit = 10000m, decimal balance = 10000m)
    {
        var fund = new PettyCashFund
        {
            CompanyId = companyId,
            FundCode = "FF-MTY-01",
            FundName = "Caja Chica Patio Monterrey",
            CustodianEmployeeId = 101,
            CustodianFullName = "Juan Pérez Custodio",
            AssignedLimitAmount = limit,
            CurrentBalance = balance,
            PendingReplenishmentAmount = 0m,
            Status = "ACTIVA",
            GeneralLedgerAccount = "1105-001-001"
        };
        _context.PettyCashFunds.Add(fund);
        await _context.SaveChangesAsync();
        return fund;
    }

    private async Task<PettyCashTransaction> SeedTransactionAsync(int fundId, int companyId = 1, decimal amount = 1500m, string type = "VALE_PROVISIONAL", string status = "PENDIENTE_COMPROBAR")
    {
        var trans = new PettyCashTransaction
        {
            CompanyId = companyId,
            PettyCashFundId = fundId,
            TransactionFolio = $"TX-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
            TransactionDateUtc = DateTime.UtcNow,
            TransactionType = type,
            BeneficiaryName = "Operador En Ruta 45",
            ConceptDescription = "Gastos menores de maniobra y báscula",
            Subtotal = amount,
            TaxAmount = 0m,
            TotalAmount = amount,
            Status = status
        };
        _context.PettyCashTransactions.Add(trans);
        await _context.SaveChangesAsync();
        return trans;
    }

    [Fact]
    public async Task VerifyExpenseProof_WithValidCfdi_UpdatesTransactionAndAdjustsFundBalance()
    {
        var fund = await SeedFundAsync(1, 10000m, 8500m);
        var trans = await SeedTransactionAsync(fund.Id, 1, 1500m);

        var verifyDto = new VerifyExpenseProofDto(
            TransactionId: trans.Id,
            CompanyId: 1,
            VerifiedBy: "AuditorFiscal",
            CfdiUuid: "A1B2C3D4-E5F6-7890-ABCD-1234567890EF",
            SupplierRfc: "BASC800101XYZ",
            SupplierName: "Básculas y Maniobras del Norte SA",
            Subtotal: 1000m,
            VatAmount: 160m,
            RetainedVatAmount: 0m,
            RetainedIsrAmount: 0m,
            TotalAmount: 1160m,
            ReturnedCashAmount: 340m,
            AdditionalCashGivenAmount: 0m,
            Notes: "Comprobante verificado con SAT",
            Items: new List<PettyCashTransactionItemDto>
            {
                new(1, "Pesaje de tractocamión", 1, 1000m, 1000m, 0.16m, 160m, 0m, 0m, 1160m, "A1B2C3D4-E5F6-7890-ABCD-1234567890EF", "6100-001-001")
            }
        );

        var result = await _service.VerifyExpenseProofAsync(verifyDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("COMPROBADO");
        result.Value.CfdiUuid.Should().Be("A1B2C3D4-E5F6-7890-ABCD-1234567890EF");
        result.Value.TotalAmount.Should().Be(1160m);

        fund.CurrentBalance.Should().Be(8840m);

        var savedItems = await _context.PettyCashTransactionItems.Where(i => i.PettyCashTransactionId == trans.Id).ToListAsync();
        savedItems.Should().HaveCount(1);
        savedItems[0].ConceptDescription.Should().Be("Pesaje de tractocamión");

        var audit = await _context.PettyCashAuditLogs.FirstOrDefaultAsync(a => a.EntityId == trans.Id && a.Action == "VERIFY_EXPENSE_PROOF");
        audit.Should().NotBeNull();
        audit!.SecurityHashHmacSha256.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task VerifyExpenseProof_WhenTransactionNotFound_ReturnsFailure()
    {
        var verifyDto = new VerifyExpenseProofDto(
            TransactionId: 99999,
            CompanyId: 1,
            VerifiedBy: "Auditor",
            CfdiUuid: "A1B2C3D4-E5F6-7890-ABCD-1234567890EF",
            SupplierRfc: "BASC800101XYZ",
            SupplierName: "Proveedor",
            Subtotal: 100m,
            VatAmount: 16m,
            RetainedVatAmount: 0m,
            RetainedIsrAmount: 0m,
            TotalAmount: 116m,
            ReturnedCashAmount: 0m,
            AdditionalCashGivenAmount: 0m,
            Notes: null,
            Items: null
        );

        var result = await _service.VerifyExpenseProofAsync(verifyDto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("no existe");
    }

    [Fact]
    public async Task ReviewComprobacion_Accept_SetsStatusAuthorized()
    {
        var fund = await SeedFundAsync();
        var trans = await SeedTransactionAsync(fund.Id, status: "COMPROBADO");

        var reviewDto = new ReviewComprobacionDto(
            TransactionId: trans.Id,
            CompanyId: 1,
            Reviewer: "ContralorGeneral",
            Decision: "ACEPTAR",
            RejectionReason: null,
            Notes: "Gasto justificado para operación de patio"
        );

        var result = await _service.ReviewComprobacionAsync(reviewDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("AUTORIZADO");
        result.Value.AuthorizedBy.Should().Be("ContralorGeneral");
        result.Value.AuthorizedAtUtc.Should().NotBeNull();

        var audit = await _context.PettyCashAuditLogs.FirstOrDefaultAsync(a => a.EntityId == trans.Id && a.Action == "CONTRALORIA_REVIEW_ACEPTAR");
        audit.Should().NotBeNull();
    }

    [Fact]
    public async Task ReviewComprobacion_Reject_SetsStatusRejectedWithReason()
    {
        var fund = await SeedFundAsync();
        var trans = await SeedTransactionAsync(fund.Id, status: "COMPROBADO");

        var reviewDto = new ReviewComprobacionDto(
            TransactionId: trans.Id,
            CompanyId: 1,
            Reviewer: "AuditorInterno",
            Decision: "RECHAZAR",
            RejectionReason: "CFDI con RFC emisor incorrecto",
            Notes: null
        );

        var result = await _service.ReviewComprobacionAsync(reviewDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("RECHAZADO");
        result.Value.Notes.Should().Contain("Rechazado por AuditorInterno: CFDI con RFC emisor incorrecto");
    }

    [Fact]
    public async Task GenerateBankReplenishmentLayout_Banorte_GeneratesTokenAndFormat()
    {
        var fund = await SeedFundAsync();
        var trans = await SeedTransactionAsync(fund.Id, amount: 2500m, status: "AUTORIZADO");

        var replenishment = new PettyCashReplenishment
        {
            CompanyId = 1,
            PettyCashFundId = fund.Id,
            ReplenishmentFolio = "REP-2026-0001",
            RequestDateUtc = DateTime.UtcNow,
            RequestedBy = "Custodio1",
            TotalExpensesCount = 1,
            TotalReplenishmentAmount = 2500m,
            Status = "SOLICITADA",
            IncludedTransactions = new List<PettyCashTransaction> { trans }
        };
        _context.PettyCashReplenishments.Add(replenishment);
        await _context.SaveChangesAsync();

        var layoutDto = new GeneratePettyCashBankLayoutDto(
            ReplenishmentId: replenishment.Id,
            CompanyId: 1,
            BankCode: "BANORTE",
            GeneratedBy: "Tesorero1",
            Notes: "Dispersión semanal"
        );

        var result = await _service.GenerateBankReplenishmentLayoutAsync(layoutDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.BankCode.Should().Be("BANORTE");
        result.Value.LayoutToken.Should().StartWith("LAY-PC-BANORTE");
        result.Value.LayoutContent.Should().Contain("01|VORTEX|");
        result.Value.LayoutContent.Should().Contain("2500.00");
        result.Value.TotalDisbursed.Should().Be(2500m);

        replenishment.Status.Should().Be("AUTORIZADA_TESORERIA");
        replenishment.BankLayoutToken.Should().Be(result.Value.LayoutToken);
    }
}
