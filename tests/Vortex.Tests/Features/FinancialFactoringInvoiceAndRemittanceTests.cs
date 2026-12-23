using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Tests.Features;

public class FinancialFactoringInvoiceAndRemittanceTests : FinancialFactoringTestBase
{
    [Fact]
    public async Task Service_CreateClientBankDeposit_ShouldInitializeBalanceAndStatus()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var request = new CreateClientBankDepositRequest(
            BankMovementReference: "SPEI-789456123",
            DepositDate: DateTime.UtcNow,
            BankAccountId: 5,
            BankName: "BBVA Bancomer",
            BankAccountNumber: "012345678901234567",
            CustomerId: 200,
            CustomerName: "Acme Logistics S.A.",
            CustomerRfc: "ALO120101ABC",
            TotalDepositAmount: 250_000m,
            DepositType: "SPEI",
            Currency: "MXN",
            ExchangeRate: 1.0m,
            Notes: "Pago correspondiente a facturas primera quincena"
        );

        var result = await service.CreateClientBankDepositAsync(request, 1, "TreasuryUser");

        result.IsSuccess.Should().BeTrue();
        result.Value.DepositFolio.Should().StartWith("DEP-");
        result.Value.TotalDepositAmount.Should().Be(250_000m);
        result.Value.AvailableBalance.Should().Be(250_000m);
        result.Value.AppliedAmount.Should().Be(0m);
        result.Value.ReconciliationStatus.Should().Be("PENDIENTE");
        result.Value.DigitalSignatureSha256.Should().NotBeNullOrWhiteSpace();

        var dbDeposit = await context.ClientBankDeposits.FindAsync(result.Value.Id);
        dbDeposit.Should().NotBeNull();
        dbDeposit!.AvailableBalance.Should().Be(250_000m);
    }

    [Fact]
    public async Task Service_ApplyPaymentToInvoices_PartialApplication_ShouldUpdateBalancesCorrectly()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var deposit = new ClientBankDeposit
        {
            CompanyId = 1,
            DepositFolio = "DEP-2026-0010",
            BankMovementReference = "SPEI-55555",
            BankAccountId = 1,
            BankName = "Banamex",
            BankAccountNumber = "12345",
            CustomerId = 300,
            CustomerName = "Cervecería Modelo",
            CustomerRfc = "CME800101XYZ",
            TotalDepositAmount = 100_000m,
            AvailableBalance = 100_000m,
            AppliedAmount = 0m,
            ReconciliationStatus = "PENDIENTE",
            DigitalSignatureSha256 = "DEPOSITSEAL123",
            Token = "TOKEN123"
        };
        context.ClientBankDeposits.Add(deposit);
        await context.SaveChangesAsync();

        var applyRequest = new ApplyPaymentToInvoicesRequest(
            ClientBankDepositId: deposit.Id,
            InvoicesToApply: new List<ApplyInvoicePaymentItemDto>
            {
                new(10, "44444444-5555-6666-7777-888888888888", "F", "501", 60_000m, 40_000m, 0m),
                new(11, "55555555-6666-7777-8888-999999999999", "F", "502", 50_000m, 30_000m, 0m)
            }
        );

        var result = await service.ApplyPaymentToInvoicesAsync(applyRequest, 1, "Accountant");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(2);

        result.Value[0].OutstandingBalance.Should().Be(20_000m);
        result.Value[0].AmountPaid.Should().Be(40_000m);

        result.Value[1].OutstandingBalance.Should().Be(20_000m);
        result.Value[1].AmountPaid.Should().Be(30_000m);

        var updatedDeposit = await context.ClientBankDeposits
            .Include(d => d.PaymentApplications)
            .FirstOrDefaultAsync(d => d.Id == deposit.Id);

        updatedDeposit!.AvailableBalance.Should().Be(30_000m);
        updatedDeposit.AppliedAmount.Should().Be(70_000m);
        updatedDeposit.ReconciliationStatus.Should().Be("PARCIALMENTE_APLICADO");
        updatedDeposit.PaymentApplications.Should().HaveCount(2);
    }

    [Fact]
    public async Task Service_ApplyPaymentToInvoices_FullApplication_ShouldMarkTotalmenteAplicado()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var deposit = new ClientBankDeposit
        {
            CompanyId = 1,
            DepositFolio = "DEP-2026-0020",
            BankMovementReference = "SPEI-99999",
            BankAccountId = 1,
            BankName = "Banamex",
            BankAccountNumber = "12345",
            CustomerId = 300,
            CustomerName = "Cervecería Modelo",
            CustomerRfc = "CME800101XYZ",
            TotalDepositAmount = 50_000m,
            AvailableBalance = 50_000m,
            AppliedAmount = 0m,
            ReconciliationStatus = "PENDIENTE",
            DigitalSignatureSha256 = "DEPOSITSEAL999",
            Token = "TOKEN999"
        };
        context.ClientBankDeposits.Add(deposit);
        await context.SaveChangesAsync();

        var applyRequest = new ApplyPaymentToInvoicesRequest(
            ClientBankDepositId: deposit.Id,
            InvoicesToApply: new List<ApplyInvoicePaymentItemDto>
            {
                new(20, "66666666-7777-8888-9999-000000000000", "F", "601", 50_000m, 50_000m, 0m)
            }
        );

        var result = await service.ApplyPaymentToInvoicesAsync(applyRequest, 1, "Accountant");

        result.IsSuccess.Should().BeTrue();
        result.Value[0].OutstandingBalance.Should().Be(0m);

        var updatedDeposit = await context.ClientBankDeposits.FindAsync(deposit.Id);
        updatedDeposit!.AvailableBalance.Should().Be(0m);
        updatedDeposit.AppliedAmount.Should().Be(50_000m);
        updatedDeposit.ReconciliationStatus.Should().Be("TOTALMENTE_APLICADO");
    }

    [Fact]
    public async Task Service_ApplyPaymentToInvoices_ShouldFail_WhenAmountExceedsAvailableBalance()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var deposit = new ClientBankDeposit
        {
            CompanyId = 1,
            DepositFolio = "DEP-2026-0030",
            BankMovementReference = "SPEI-33333",
            BankAccountId = 1,
            BankName = "Banamex",
            BankAccountNumber = "12345",
            CustomerId = 300,
            CustomerName = "Cervecería Modelo",
            CustomerRfc = "CME800101XYZ",
            TotalDepositAmount = 20_000m,
            AvailableBalance = 20_000m,
            AppliedAmount = 0m,
            ReconciliationStatus = "PENDIENTE",
            DigitalSignatureSha256 = "DEPOSITSEAL333",
            Token = "TOKEN333"
        };
        context.ClientBankDeposits.Add(deposit);
        await context.SaveChangesAsync();

        var applyRequest = new ApplyPaymentToInvoicesRequest(
            ClientBankDepositId: deposit.Id,
            InvoicesToApply: new List<ApplyInvoicePaymentItemDto>
            {
                new(30, "77777777-8888-9999-0000-111111111111", "F", "701", 50_000m, 25_000m, 0m)
            }
        );

        var result = await service.ApplyPaymentToInvoicesAsync(applyRequest, 1, "Accountant");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("excede el saldo disponible");
    }

    [Fact]
    public async Task Service_AttachDepositDocument_ShouldSucceed()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var deposit = new ClientBankDeposit
        {
            CompanyId = 1,
            DepositFolio = "DEP-2026-0040",
            BankMovementReference = "SPEI-44444",
            BankAccountId = 1,
            BankName = "Santander",
            BankAccountNumber = "98765",
            CustomerId = 400,
            CustomerName = "Vortex Transportes",
            CustomerRfc = "TDN900101ABC",
            TotalDepositAmount = 80_000m,
            AvailableBalance = 80_000m,
            AppliedAmount = 0m,
            ReconciliationStatus = "PENDIENTE",
            DigitalSignatureSha256 = "SEAL444",
            Token = "TOKEN444"
        };
        context.ClientBankDeposits.Add(deposit);
        await context.SaveChangesAsync();

        var docRequest = new AttachDepositDocumentRequest(
            ClientBankDepositId: deposit.Id,
            FileName: "ComprobanteSPEI_12345.pdf",
            DocumentType: "COMPROBANTE_SPEI",
            FileSizeBytes: 104_857,
            FileSha256: "E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855",
            StoragePath: "/storage/deposits/2026/10/ComprobanteSPEI_12345.pdf",
            ContentType: "application/pdf"
        );

        var result = await service.AttachDepositDocumentAsync(docRequest, 1, "ScannerClerk");

        result.IsSuccess.Should().BeTrue();
        result.Value.FileName.Should().Be("ComprobanteSPEI_12345.pdf");
        result.Value.DocumentType.Should().Be("COMPROBANTE_SPEI");

        var dbDoc = await context.ClientDepositDocuments.FirstOrDefaultAsync(d => d.ClientBankDepositId == deposit.Id);
        dbDoc.Should().NotBeNull();
        dbDoc!.FileName.Should().Be("ComprobanteSPEI_12345.pdf");
    }

    [Fact]
    public async Task Service_GetSummaryMetrics_ShouldAggregateCorrectly()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        context.FinancialFactoringContracts.Add(new FinancialFactoringContract
        {
            CompanyId = 1,
            Folio = "FACT-01",
            ContractStatus = "AUTORIZADO",
            TotalAssignedInvoicesAmount = 100_000m,
            TotalFinancedAmount = 85_000m,
            TotalReserveAmount = 15_000m,
            AuditDigestSha256 = "SEAL1"
        });
        context.FinancialFactoringContracts.Add(new FinancialFactoringContract
        {
            CompanyId = 1,
            Folio = "FACT-02",
            ContractStatus = "CEDIDO",
            TotalAssignedInvoicesAmount = 200_000m,
            TotalFinancedAmount = 170_000m,
            TotalReserveAmount = 30_000m,
            AuditDigestSha256 = "SEAL2"
        });

        context.ClientBankDeposits.Add(new ClientBankDeposit
        {
            CompanyId = 1,
            DepositFolio = "DEP-01",
            TotalDepositAmount = 50_000m,
            AvailableBalance = 20_000m,
            AppliedAmount = 30_000m,
            ReconciliationStatus = "PARCIALMENTE_APLICADO",
            DigitalSignatureSha256 = "SEAL3",
            Token = "TOK1"
        });
        context.ClientBankDeposits.Add(new ClientBankDeposit
        {
            CompanyId = 1,
            DepositFolio = "DEP-02",
            TotalDepositAmount = 80_000m,
            AvailableBalance = 80_000m,
            AppliedAmount = 0m,
            ReconciliationStatus = "PENDIENTE",
            DigitalSignatureSha256 = "SEAL4",
            Token = "TOK2"
        });

        context.ClientPaymentApplications.Add(new ClientPaymentApplication
        {
            CompanyId = 1,
            ClientBankDepositId = 1,
            AmountPaid = 30_000m,
            ApplicationDateUtc = DateTime.UtcNow,
            Status = "APLICADO",
            AuditSha256 = "SEAL5"
        });

        await context.SaveChangesAsync();

        var result = await service.GetSummaryMetricsAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalActiveContracts.Should().Be(2);
        result.Value.TotalFinancedPortfolioAmount.Should().Be(255_000m);
        result.Value.TotalRetainedReservesAmount.Should().Be(45_000m);
        result.Value.TotalPendingDepositsCount.Should().Be(2);
        result.Value.TotalUnallocatedDepositBalance.Should().Be(100_000m);
        result.Value.TotalPaymentApplicationsMonthCount.Should().Be(1);
        result.Value.TotalCollectedMonthAmount.Should().Be(30_000m);
    }
}
