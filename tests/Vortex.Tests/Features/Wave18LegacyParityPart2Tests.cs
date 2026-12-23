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
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave18LegacyParityPart2Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave18Part2_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1423ToL2509_AttachmentsTreasuryPermissionsSavingsTireConditionsAndPricing_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var acct = new BankAccount(0, CompanyOne, "BBVA", "0123456789", "012180001234567890", "Cuenta Principal");
        ctx.BankAccounts.Add(acct);
        var loan = new SavingsLoan
        {
            CompanyId = CompanyOne,
            LoanFolio = "PREST-18",
            SavingsAccountId = 1,
            EmployeeId = 1,
            EmployeeFullName = "Carlos Ruiz",
            PrincipalAmount = 5000m,
            Status = "SOLICITADO",
            CreatedBy = "seed"
        };
        ctx.SavingsLoans.Add(loan);
        ctx.TireConditionCatalogRecords.Add(new TireConditionCatalogRecord
        {
            CompanyId = CompanyOne,
            ConditionCode = "DESG-IRREG",
            ConditionName = "Desgaste Irregular",
            IsActive = true,
            CreatedBy = "seed"
        });
        var agr = new CommercialAgreement
        {
            CompanyId = CompanyOne,
            AgreementFolio = "CONV-18",
            CustomerId = 1,
            CustomerName = "Cliente 18",
            CustomerRfc = "CLI180101AAA",
            CreatedBy = "seed"
        };
        ctx.CommercialAgreements.Add(agr);
        await ctx.SaveChangesAsync();

        var foSvc = new FreightOrderService(ctx, Mock.Of<ITenantPolicyProvider>());
        var addAtt = await foSvc.ManageFreightOrderAttachmentWave18Async(new FreightOrderAttachmentManageWave18Request(CompanyOne, 50, "UPLOAD", "carta_porte.pdf"));
        addAtt.IsSuccess.Should().BeTrue();
        var delAtt = await foSvc.ManageFreightOrderAttachmentWave18Async(new FreightOrderAttachmentManageWave18Request(CompanyOne, 50, "DELETE", null, addAtt.Value));
        delAtt.IsSuccess.Should().BeTrue();

        var trSvc = new TreasuryService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), Mock.Of<IPacTimbradoService>(),
            NullLogger<TreasuryService>.Instance,
            Mock.Of<IValidator<CreateBankAccountRequest>>(),
            Mock.Of<IValidator<CreateBankMovementRequest>>(),
            Mock.Of<IValidator<ReconcileBankMovementRequest>>(),
            Mock.Of<IValidator<CreatePaymentComplementRequest>>());
        (await trSvc.ManageUserBankAccountPermissionOrReconcileWave18Async(new UserBankAccountPermissionWave18Request(CompanyOne, acct.Id, "tesorero", true), false))
            .IsSuccess.Should().BeTrue();
        (await trSvc.ManageUserBankAccountPermissionOrReconcileWave18Async(new UserBankAccountPermissionWave18Request(CompanyOne, acct.Id, "tesorero", true), true))
            .Value.Should().Contain("Conciliacion bancaria procesada");

        var savSvc = new EmployeeSavingsService(
            ctx, Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<IValidator<CreateSavingsFundCycleDto>>(),
            Mock.Of<IValidator<UpdateSavingsFundCycleDto>>(),
            Mock.Of<IValidator<EnrollEmployeeSavingsAccountDto>>(),
            Mock.Of<IValidator<UpdateEmployeeSavingsAccountDto>>(),
            Mock.Of<IValidator<CreateSavingsBeneficiaryDto>>(),
            Mock.Of<IValidator<CreateSavingsContributionDto>>(),
            Mock.Of<IValidator<RequestSavingsLoanDto>>(),
            Mock.Of<IValidator<AuthorizeSavingsLoanDto>>(),
            Mock.Of<IValidator<DisburseSavingsLoanDto>>(),
            Mock.Of<IValidator<RecordSavingsLoanPaymentDto>>());
        (await savSvc.AuthorizeOrRejectSavingsLoanWave18Async(new AuthorizeSavingsLoanWave18Request(CompanyOne, loan.Id, false, "")))
            .IsSuccess.Should().BeFalse();
        (await savSvc.AuthorizeOrRejectSavingsLoanWave18Async(new AuthorizeSavingsLoanWave18Request(CompanyOne, loan.Id, true, "OK")))
            .Value.Should().Contain("AUTORIZADO");

        var tireSvc = new TireManagementService(ctx, Mock.Of<ITenantContext>(), Mock.Of<ITenantPolicyProvider>());
        var conds = await tireSvc.GetTireConditionsCatalogWave18Async(CompanyOne);
        conds.IsSuccess.Should().BeTrue();
        conds.Value.Should().ContainSingle(c => c.ConditionCode == "DESG-IRREG");

        var prcSvc = new CommercialAgreementsPricingService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<CommercialAgreementsPricingService>.Instance);
        (await prcSvc.ManagePricingQuoteOrAgreementWave18Async(new ManagePricingQuoteOrAgreementWave18Request(CompanyOne, "QUOTE", null, "MTY", "CDMX", 12500m)))
            .IsSuccess.Should().BeTrue();
        (await prcSvc.ManagePricingQuoteOrAgreementWave18Async(new ManagePricingQuoteOrAgreementWave18Request(CompanyOne, "DELETE_AGREEMENT", agr.Id, "Cliente 18", "CDMX", 0m)))
            .IsSuccess.Should().BeTrue();

        new ManagePricingQuoteOrAgreementWave18RequestValidator()
            .Validate(new ManagePricingQuoteOrAgreementWave18Request(0, "QUOTE", null, "", "", 0m)).IsValid.Should().BeFalse();
    }
}
