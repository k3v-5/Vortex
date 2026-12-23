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

public class PettyCashWorkflowTests
{
    private readonly VortexDbContext _context;
    private readonly Mock<ITenantPolicyProvider> _mockPolicyProvider;
    private readonly PettyCashService _service;

    public PettyCashWorkflowTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"PettyCashWorkflowDb_{Guid.NewGuid()}")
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
    public async Task GenerateBankReplenishmentLayout_BBVA_GeneratesValidFormat()
    {
        var fund = await SeedFundAsync();
        var replenishment = new PettyCashReplenishment
        {
            CompanyId = 1,
            PettyCashFundId = fund.Id,
            ReplenishmentFolio = "REP-BBVA-01",
            RequestDateUtc = DateTime.UtcNow,
            RequestedBy = "Custodio1",
            TotalExpensesCount = 1,
            TotalReplenishmentAmount = 3000m,
            Status = "SOLICITADA"
        };
        _context.PettyCashReplenishments.Add(replenishment);
        await _context.SaveChangesAsync();

        var layoutDto = new GeneratePettyCashBankLayoutDto(
            ReplenishmentId: replenishment.Id,
            CompanyId: 1,
            BankCode: "BBVA",
            GeneratedBy: "TesoreroBBVA",
            Notes: null
        );

        var result = await _service.GenerateBankReplenishmentLayoutAsync(layoutDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.BankCode.Should().Be("BBVA");
        result.Value.LayoutContent.Should().Contain("BBVA|PAGOPROV|");
        result.Value.LayoutContent.Should().Contain("3000.00");
    }

    [Fact]
    public async Task GenerateBankReplenishmentLayout_Santander_GeneratesValidFormat()
    {
        var fund = await SeedFundAsync();
        var replenishment = new PettyCashReplenishment
        {
            CompanyId = 1,
            PettyCashFundId = fund.Id,
            ReplenishmentFolio = "REP-SAN-01",
            RequestDateUtc = DateTime.UtcNow,
            RequestedBy = "Custodio1",
            TotalExpensesCount = 1,
            TotalReplenishmentAmount = 4500m,
            Status = "SOLICITADA"
        };
        _context.PettyCashReplenishments.Add(replenishment);
        await _context.SaveChangesAsync();

        var layoutDto = new GeneratePettyCashBankLayoutDto(
            ReplenishmentId: replenishment.Id,
            CompanyId: 1,
            BankCode: "SANTANDER",
            GeneratedBy: "TesoreroSAN",
            Notes: null
        );

        var result = await _service.GenerateBankReplenishmentLayoutAsync(layoutDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.BankCode.Should().Be("SANTANDER");
        result.Value.LayoutContent.Should().Contain("SAN|01|VORTEX|");
        result.Value.LayoutContent.Should().Contain("4500.00");
    }

    [Fact]
    public async Task GetAccountStatement_CalculatesAccurateBalanceAndPendingVouchers()
    {
        var fund = await SeedFundAsync(1, 20000m, 12000m);
        await SeedTransactionAsync(fund.Id, 1, 3000m, "VALE_PROVISIONAL", "PENDIENTE_COMPROBAR");
        await SeedTransactionAsync(fund.Id, 1, 5000m, "GASTO_COMPROBADO", "EN_REPOSICION");

        var result = await _service.GetAccountStatementAsync(fund.Id, 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.FundCode.Should().Be("FF-MTY-01");
        result.Value.AssignedLimit.Should().Be(20000m);
        result.Value.CurrentBalance.Should().Be(12000m);
        result.Value.PendingVouchersTotal.Should().Be(3000m);
        result.Value.InReplenishmentTotal.Should().Be(5000m);
        result.Value.RecentMovements.Should().HaveCount(2);
    }

    [Fact]
    public async Task UploadEvidenceAttachment_StoresAttachmentAndGeneratesHmacAuditLog()
    {
        var fund = await SeedFundAsync();
        var trans = await SeedTransactionAsync(fund.Id);

        var uploadDto = new UploadPettyCashEvidenceDto(
            PettyCashTransactionId: trans.Id,
            CompanyId: 1,
            FileName: "ticket_gasolina_123.jpg",
            FileType: "JPEG",
            FilePath: "/storage/pettycash/ticket_123.jpg",
            FileSizeBytes: 1048576,
            DocumentFolio: "TICK-9988",
            UserComments: "Foto de ticket de gastos en ruta"
        );

        var result = await _service.UploadEvidenceAttachmentAsync(uploadDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.FileName.Should().Be("ticket_gasolina_123.jpg");
        result.Value.FileType.Should().Be("JPEG");
        result.Value.DocumentFolio.Should().Be("TICK-9988");

        var evidences = await _service.GetEvidenceAttachmentsAsync(trans.Id, 1);
        evidences.Should().HaveCount(1);
        evidences[0].FileName.Should().Be("ticket_gasolina_123.jpg");

        var audit = await _context.PettyCashAuditLogs.FirstOrDefaultAsync(a => a.Action == "UPLOAD_EVIDENCE" && a.EntityId == result.Value.Id);
        audit.Should().NotBeNull();
        audit!.SecurityHashHmacSha256.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task GetPendingReplenishmentAuthorizations_ReturnsOnlyActivePackages()
    {
        var fund = await SeedFundAsync();

        var rep1 = new PettyCashReplenishment
        {
            CompanyId = 1,
            PettyCashFundId = fund.Id,
            ReplenishmentFolio = "REP-PEND-01",
            RequestDateUtc = DateTime.UtcNow,
            RequestedBy = "Custodio1",
            TotalExpensesCount = 2,
            TotalReplenishmentAmount = 1800m,
            Status = "SOLICITADA"
        };
        var rep2 = new PettyCashReplenishment
        {
            CompanyId = 1,
            PettyCashFundId = fund.Id,
            ReplenishmentFolio = "REP-AUD-02",
            RequestDateUtc = DateTime.UtcNow,
            RequestedBy = "Custodio2",
            TotalExpensesCount = 3,
            TotalReplenishmentAmount = 2900m,
            Status = "AUDITADA"
        };
        var repDispersed = new PettyCashReplenishment
        {
            CompanyId = 1,
            PettyCashFundId = fund.Id,
            ReplenishmentFolio = "REP-DISP-03",
            RequestDateUtc = DateTime.UtcNow,
            RequestedBy = "Custodio1",
            TotalExpensesCount = 1,
            TotalReplenishmentAmount = 5000m,
            Status = "DISPERSADA_BANCO"
        };

        _context.PettyCashReplenishments.AddRange(rep1, rep2, repDispersed);
        await _context.SaveChangesAsync();

        var list = await _service.GetPendingReplenishmentAuthorizationsAsync(1);

        list.Should().HaveCount(2);
        list.Select(r => r.ReplenishmentFolio).Should().Contain(new[] { "REP-PEND-01", "REP-AUD-02" });
        list.Select(r => r.ReplenishmentFolio).Should().NotContain("REP-DISP-03");
    }

    [Fact]
    public void PolicyValidation_Company1_AllowsUpTo2000WithoutCfdi()
    {
        var policy = new DefaultPettyCashPolicy();

        var valid = policy.ValidateExpense(1800m, hasCfdi: false, null);
        valid.IsAllowed.Should().BeTrue();

        var invalid = policy.ValidateExpense(2500m, hasCfdi: false, null);
        invalid.IsAllowed.Should().BeFalse();
        invalid.ErrorMessage.Should().Contain("superior");
    }

    [Fact]
    public void PolicyValidation_Company2_StrictLimitRejectsAbove500WithoutCfdi()
    {
        var policy = new StrictProfilePettyCashPolicy();

        var valid = policy.ValidateExpense(450m, hasCfdi: false, null);
        valid.IsAllowed.Should().BeTrue();

        var invalid = policy.ValidateExpense(600m, hasCfdi: false, null);
        invalid.IsAllowed.Should().BeFalse();
        invalid.ErrorMessage.Should().Contain("Control Interno/Seguridad");
    }
}
