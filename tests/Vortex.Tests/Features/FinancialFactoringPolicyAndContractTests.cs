using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Tests.Features;

public class FinancialFactoringPolicyAndContractTests : FinancialFactoringTestBase
{
    [Fact]
    public void Policy_Default_ShouldAllowFlexibleFactoringRules()
    {
        var policy = new DefaultFinancialFactoringPolicy();

        policy.PolicyCode.Should().Be("VTX-FACTORING-STANDARD");
        policy.MaxFinancingAdvancePercentage.Should().Be(85.0m);
        policy.MinimumRetentionPercentage.Should().Be(15.0m);
        policy.RequiresRecourseRecission.Should().BeFalse();
        policy.MaxDaysForPaymentReceiptIssuance.Should().Be(5);
        policy.EnforceInstantSameDayReconciliation.Should().BeFalse();

        var calc = policy.CalculateFactoringDisbursement(100_000m, 3.5m, 15m);
        calc.TotalInvoiced.Should().Be(100_000m);
        calc.ReserveAmount.Should().Be(15_000m);
        calc.FinancedAmount.Should().Be(85_000m);
        calc.InterestAmount.Should().Be(2_975m);
        calc.NetDisbursement.Should().Be(82_025m);
    }

    [Fact]
    public void Policy_StrictProfile_ShouldEnforceStrictNonRecourseAnd20PercentRetention()
    {
        var policy = new StrictProfileFinancialFactoringPolicy();

        policy.PolicyCode.Should().Be("VTX-FACTORING-SPECIALIZED");
        policy.MaxFinancingAdvancePercentage.Should().Be(80.0m);
        policy.MinimumRetentionPercentage.Should().Be(20.0m);
        policy.RequiresRecourseRecission.Should().BeTrue();
        policy.MaxDaysForPaymentReceiptIssuance.Should().Be(0);
        policy.EnforceInstantSameDayReconciliation.Should().BeTrue();

        var invalidContract = new FinancialFactoringContract
        {
            CompanyId = 2,
            FactoringType = "CON_RECURSO",
            RetentionReservePercentage = 20m,
            TotalAssignedInvoicesAmount = 50_000m
        };

        var validation1 = policy.ValidateContractCreation(invalidContract);
        validation1.IsAllowed.Should().BeFalse();
        validation1.Message.Should().Contain("SIN RECURSO");

        var lowReserveContract = new FinancialFactoringContract
        {
            CompanyId = 2,
            FactoringType = "SIN_RECURSO",
            RetentionReservePercentage = 10m,
            TotalAssignedInvoicesAmount = 50_000m
        };

        var validation2 = policy.ValidateContractCreation(lowReserveContract);
        validation2.IsAllowed.Should().BeFalse();
        validation2.Message.Should().Contain("menor al 20");
    }

    [Fact]
    public void Policy_Specialized_ValidNonRecourseContract_ShouldGenerateSha256Seal()
    {
        var policy = new StrictProfileFinancialFactoringPolicy();
        var validContract = new FinancialFactoringContract
        {
            CompanyId = 2,
            Folio = "FACT-2026-0001",
            FactoringType = "SIN_RECURSO",
            RetentionReservePercentage = 20m,
            TotalAssignedInvoicesAmount = 200_000m,
            TotalFinancedAmount = 160_000m,
            TotalReserveAmount = 40_000m,
            CreatedAtUtc = DateTime.UtcNow
        };

        var validation = policy.ValidateContractCreation(validContract);
        validation.IsAllowed.Should().BeTrue();
        validation.DigitalSealSha256.Should().NotBeNullOrWhiteSpace();
        validation.DigitalSealSha256.Length.Should().Be(64);
    }

    [Fact]
    public void Policy_ShouldGenerateDepositAuditSeal_Successfully()
    {
        var policy = new DefaultFinancialFactoringPolicy();
        var deposit = new ClientBankDeposit
        {
            CompanyId = 1,
            DepositFolio = "DEP-2026-0001",
            CustomerId = 10,
            TotalDepositAmount = 150_000m,
            AvailableBalance = 150_000m,
            DepositDateUtc = DateTime.UtcNow
        };

        var seal = policy.GenerateDepositAuditSeal(deposit);
        seal.Should().NotBeNullOrWhiteSpace();
        seal.Length.Should().Be(64);
    }

    [Fact]
    public async Task Service_CreateFactoringContract_ShouldSucceedForCompany1()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var request = new CreateFactoringContractRequest(
            FactoringInstitutionId: 101,
            FactoringInstitutionName: "Banco Banorte S.A.",
            FactoringInstitutionRfc: "BBA830831LJ2",
            FactoringType: "CON_RECURSO",
            ContractNumber: "CTR-BANORTE-8899",
            DiscountRatePercentage: 3.5m,
            RetentionReservePercentage: 15.0m,
            BankCommissionPercentage: 0.5m,
            OwnBankAccountId: 1,
            OwnBankAccountNumber: "0123456789",
            FactoringBankAccountId: 2,
            FactoringBankAccountNumber: "9876543210",
            Invoices: new List<AssignInvoiceItemDto>
            {
                new(1, "A", "1001", "11111111-2222-3333-4444-555555555555", 50, "Cliente A", "XAXX010101000", 60_000m),
                new(2, "A", "1002", "22222222-3333-4444-5555-666666666666", 51, "Cliente B", "XBXX010101000", 40_000m)
            }
        );

        var result = await service.CreateFactoringContractAsync(request, 1, "FactoringSpecialist");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Folio.Should().StartWith("FACT-");
        result.Value.TotalAssignedInvoicesAmount.Should().Be(100_000m);
        result.Value.TotalReserveAmount.Should().Be(15_000m);
        result.Value.TotalFinancedAmount.Should().Be(85_000m);
        result.Value.TotalInterestAmount.Should().Be(2_975m);
        result.Value.ContractStatus.Should().Be("BORRADOR");
        result.Value.AssignedInvoicesCount.Should().Be(2);

        var dbContract = await context.FinancialFactoringContracts
            .Include(c => c.AssignedInvoices)
            .FirstOrDefaultAsync(c => c.Id == result.Value.Id);

        dbContract.Should().NotBeNull();
        dbContract!.AssignedInvoices.Should().HaveCount(2);

        var audit = await context.FactoringAuditLogs.FirstOrDefaultAsync(a => a.ActionType == "CONTRATO_CREADO");
        audit.Should().NotBeNull();
        audit!.PerformedBy.Should().Be("FactoringSpecialist");
    }

    [Fact]
    public async Task Service_CreateFactoringContract_ShouldFailForCompany2_WhenRecoursePolicyViolated()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var request = new CreateFactoringContractRequest(
            FactoringInstitutionId: 102,
            FactoringInstitutionName: "Santander Factoraje",
            FactoringInstitutionRfc: "BSM970519DU8",
            FactoringType: "CON_RECURSO",
            ContractNumber: "CTR-SANT-9900",
            DiscountRatePercentage: 4.0m,
            RetentionReservePercentage: 20.0m,
            BankCommissionPercentage: 0.5m,
            OwnBankAccountId: 1,
            OwnBankAccountNumber: "0123456789",
            FactoringBankAccountId: 2,
            FactoringBankAccountNumber: "9876543210",
            Invoices: new List<AssignInvoiceItemDto>
            {
                new(1, "B", "2001", "33333333-4444-5555-6666-777777777777", 60, "Cliente C", "XCXX010101000", 50_000m)
            }
        );

        var result = await service.CreateFactoringContractAsync(request, 2, "RiskAnalyst");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("SIN RECURSO");
    }

    [Fact]
    public async Task Service_AuthorizeFactoringContract_ShouldTransitionToAutorizado()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var contract = new FinancialFactoringContract
        {
            CompanyId = 1,
            Folio = "FACT-2026-0005",
            FactoringInstitutionId = 101,
            FactoringInstitutionName = "Banorte",
            FactoringInstitutionRfc = "BBA830831LJ2",
            FactoringType = "CON_RECURSO",
            ContractNumber = "CTR-005",
            TotalAssignedInvoicesAmount = 100_000m,
            TotalFinancedAmount = 85_000m,
            TotalReserveAmount = 15_000m,
            ContractStatus = "BORRADOR",
            AuditDigestSha256 = "HASH1234567890",
            CreatedBy = "Tester"
        };
        context.FinancialFactoringContracts.Add(contract);
        await context.SaveChangesAsync();

        var authRequest = new AuthorizeFactoringContractRequest(contract.Id, "Autorización aprobada por comité de crédito");
        var result = await service.AuthorizeFactoringContractAsync(authRequest, 1, "CreditDirector");

        result.IsSuccess.Should().BeTrue();
        result.Value.ContractStatus.Should().Be("AUTORIZADO");
        result.Value.IsAuthorized.Should().BeTrue();
        result.Value.AuthorizedBy.Should().Be("CreditDirector");

        var dbContract = await context.FinancialFactoringContracts.FindAsync(contract.Id);
        dbContract!.ContractStatus.Should().Be("AUTORIZADO");
        dbContract.IsAuthorized.Should().BeTrue();
    }
}
