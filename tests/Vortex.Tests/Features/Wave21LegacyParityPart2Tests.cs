using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;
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

public class Wave21LegacyParityPart2Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave21Part2_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L18ToL49_SavingsPayrollTreasuryApplicationsAndBeneficiaries_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var acct = new BankAccount(0, CompanyOne, "Santander", "55667788", "014180005566778800", "Banco 21");
        ctx.BankAccounts.Add(acct);
        await ctx.SaveChangesAsync();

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
        (await savSvc.EnrollWorkerOrRecordContributionWave21Async(new SavingsFundWorkerContributionWave21Request(CompanyOne, 4, "Maria Solis", 500m, "SEM-21")))
            .IsSuccess.Should().BeTrue();

        var paySvc = new PayrollService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(),
            Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(),
            Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
            Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(),
            Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());
        (await paySvc.RegisterBonusMooringOrUnionSupportWave21Async(new PayrollBonusMooringUnionWave21Request(CompanyOne, 4, "APOYO_SINDICAL", "SIND-01", 300m, false)))
            .IsSuccess.Should().BeTrue();

        var trSvc = new TreasuryService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), Mock.Of<IPacTimbradoService>(),
            NullLogger<TreasuryService>.Instance,
            Mock.Of<IValidator<CreateBankAccountRequest>>(),
            Mock.Of<IValidator<CreateBankMovementRequest>>(),
            Mock.Of<IValidator<ReconcileBankMovementRequest>>(),
            Mock.Of<IValidator<CreatePaymentComplementRequest>>());
        (await trSvc.ApplyPaymentCreditNoteOrBankAdvanceWave21Async(new TreasuryAdvancesPaymentsBalanceWave21Request(CompanyOne, acct.Id, "APLICACION_NC", 1200m, "NC-21", true)))
            .Value.Should().Contain("NOTA_CREDITO");

        var invSvc = new InvoiceService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<IPacTimbradoService>());
        (await invSvc.SaveBeneficiaryStampingConfigWave21Async(new InvoiceBeneficiaryStampingWave21Request(CompanyOne, 99, "Beneficiario 21", "ADD21", false)))
            .IsSuccess.Should().BeTrue();
        (await invSvc.SaveBeneficiaryStampingConfigWave21Async(new InvoiceBeneficiaryStampingWave21Request(CompanyOne, 99, "Beneficiario 21", "ADD21", false)))
            .Error.Should().Be("Elimine el registro anterior para poder guardar nuevamente.");
        (await invSvc.SaveBeneficiaryStampingConfigWave21Async(new InvoiceBeneficiaryStampingWave21Request(CompanyOne, 99, "Beneficiario 21", "ADD21", true)))
            .IsSuccess.Should().BeTrue();

        new TreasuryAdvancesPaymentsBalanceWave21RequestValidator()
            .Validate(new TreasuryAdvancesPaymentsBalanceWave21Request(CompanyOne, 0, "OP", 0m, "")).IsValid.Should().BeFalse();
    }
}
