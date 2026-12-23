using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Tests.Features;

public class EmployeeSavingsPolicyAndAccountTests : EmployeeSavingsTestBase
{
    [Fact]
    public void DefaultPolicy_ShouldHaveStandardCompany1Rules()
    {
        var policy = new DefaultEmployeeSavingsPolicy();

        policy.GetMaxMonthlySavingsLimit().Should().Be(10000.00m);
        policy.GetAnnualLoanInterestRate().Should().Be(12.00m);
        policy.GetMaxLoanRatioAgainstSavings().Should().Be(2.50m);
        policy.GetMaxLoanTermMonths().Should().Be(12);
        policy.RequiresThreeCommitteeSignatures(10000.00m).Should().BeFalse();
        policy.RequiresThreeCommitteeSignatures(20000.00m).Should().BeTrue();
        policy.AllowsExtraordinaryContributions().Should().BeTrue();
        policy.RequiresSpeiOnlyForExtraordinaryContributions().Should().BeFalse();
    }

    [Fact]
    public void SpecializedPolicy_ShouldHaveCompany2Rules()
    {
        var policy = new StrictProfileEmployeeSavingsPolicy();

        policy.GetMaxMonthlySavingsLimit().Should().Be(15000.00m);
        policy.GetAnnualLoanInterestRate().Should().Be(6.00m);
        policy.GetMaxLoanRatioAgainstSavings().Should().Be(3.00m);
        policy.GetMaxLoanTermMonths().Should().Be(18);
        policy.RequiresThreeCommitteeSignatures(5000.00m).Should().BeTrue();
        policy.RequiresThreeCommitteeSignatures(50000.00m).Should().BeTrue();
        policy.AllowsExtraordinaryContributions().Should().BeTrue();
        policy.RequiresSpeiOnlyForExtraordinaryContributions().Should().BeTrue();
    }

    [Fact]
    public async Task CreateCycle_ShouldPersistSuccessfully()
    {
        var (context, service) = CreateTestContext(1);

        var dto = new CreateSavingsFundCycleDto(
            CycleCode: "CYC-2027-TEST",
            CycleName: "Ciclo Fondo 2027 Test",
            StartDateUtc: new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDateUtc: new DateTime(2027, 12, 15, 0, 0, 0, DateTimeKind.Utc),
            SettlementDateUtc: new DateTime(2027, 12, 20, 0, 0, 0, DateTimeKind.Utc),
            MaxMonthlySavingsAmount: 10000.00m,
            AnnualLoanInterestRatePercentage: 12.00m,
            PresidentUserId: "PRES_01",
            TreasurerUserId: "TESO_01",
            CommissionerUserId: "COMI_01",
            Notes: "Ciclo de pruebas unitarias."
        );

        var created = await service.CreateSavingsCycleAsync(dto, 1);

        created.CycleCode.Should().Be("CYC-2027-TEST");
        created.Status.Should().Be("ACTIVO");

        var dbCycle = await context.SavingsFundCycles.FirstOrDefaultAsync(c => c.CycleCode == "CYC-2027-TEST");
        dbCycle.Should().NotBeNull();
        dbCycle!.MaxMonthlySavingsAmount.Should().Be(10000.00m);
    }

    [Fact]
    public async Task EnrollAccount_ShouldPersistAccount()
    {
        var (context, service) = CreateTestContext(1);

        var cycleDto = new CreateSavingsFundCycleDto(
            CycleCode: "CYC-2026-NTE",
            CycleName: "Ciclo Fondo 2026",
            StartDateUtc: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDateUtc: new DateTime(2026, 12, 15, 0, 0, 0, DateTimeKind.Utc),
            SettlementDateUtc: new DateTime(2026, 12, 20, 0, 0, 0, DateTimeKind.Utc),
            MaxMonthlySavingsAmount: 10000.00m,
            AnnualLoanInterestRatePercentage: 12.00m,
            PresidentUserId: null,
            TreasurerUserId: null,
            CommissionerUserId: null,
            Notes: null
        );
        var cycle = await service.CreateSavingsCycleAsync(cycleDto, 1);

        var enrollDto = new EnrollEmployeeSavingsAccountDto(
            EmployeeId: 10,
            EmployeeFullName: "Carlos Mendoza Silva",
            EmployeeRfc: "MESC800101XYZ",
            EmployeePosition: "OPERADOR",
            SavingsCycleId: cycle.Id,
            SavingsDeductionType: "MONTO_FIJO",
            ScheduledDeductionAmount: 1500.00m,
            Notes: "Apertura en campaña enero"
        );

        var createdAccount = await service.EnrollSavingsAccountAsync(enrollDto, 1);

        createdAccount.EmployeeFullName.Should().Be("Carlos Mendoza Silva");
        createdAccount.AccountNumber.Should().StartWith("CTA-AHORRO-");
        createdAccount.ScheduledDeductionAmount.Should().Be(1500.00m);
        createdAccount.Status.Should().Be("ACTIVO");
    }

    [Fact]
    public async Task RegisterBeneficiary_ShouldValidateAllocationPercentage()
    {
        var (context, service) = CreateTestContext(1);

        var cycle = new SavingsFundCycle
        {
            CompanyId = 1,
            CycleCode = "CYC-2026",
            CycleName = "Ciclo 2026",
            StartDateUtc = DateTime.UtcNow,
            EndDateUtc = DateTime.UtcNow.AddMonths(11),
            SettlementDateUtc = DateTime.UtcNow.AddMonths(12),
            MaxMonthlySavingsAmount = 10000m,
            Status = "ACTIVO"
        };
        context.SavingsFundCycles.Add(cycle);
        await context.SaveChangesAsync();

        var account = new EmployeeSavingsAccount
        {
            CompanyId = 1,
            SavingsCycleId = cycle.Id,
            EmployeeId = 10,
            EmployeeFullName = "Carlos Mendoza Silva",
            EmployeeRfc = "MESC800101XYZ",
            AccountNumber = "CTA-AHORRO-2026-0099",
            EnrollmentDateUtc = DateTime.UtcNow,
            SavingsDeductionType = "MONTO_FIJO",
            ScheduledDeductionAmount = 1000m,
            Status = "ACTIVO"
        };
        context.EmployeeSavingsAccounts.Add(account);
        await context.SaveChangesAsync();

        var b1Dto = new CreateSavingsBeneficiaryDto(
            SavingsAccountId: account.Id,
            FullName: "Laura Garza Fuentes",
            Relationship: "CONYUGE",
            Age: 38,
            AllocationPercentage: 70.00m,
            ContactPhone: "8180001122"
        );
        var b1 = await service.CreateBeneficiaryAsync(b1Dto, 1);
        b1.AllocationPercentage.Should().Be(70.00m);

        var b2ExceedDto = new CreateSavingsBeneficiaryDto(
            SavingsAccountId: account.Id,
            FullName: "Mateo Mendoza Garza",
            Relationship: "HIJO",
            Age: 12,
            AllocationPercentage: 40.00m,
            ContactPhone: "8180001122"
        );
        var actExceed = () => service.CreateBeneficiaryAsync(b2ExceedDto, 1);
        await actExceed.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*100%*");

        var b2ValidDto = new CreateSavingsBeneficiaryDto(
            SavingsAccountId: account.Id,
            FullName: "Mateo Mendoza Garza",
            Relationship: "HIJO",
            Age: 12,
            AllocationPercentage: 30.00m,
            ContactPhone: "8180001122"
        );
        var b2 = await service.CreateBeneficiaryAsync(b2ValidDto, 1);
        b2.AllocationPercentage.Should().Be(30.00m);
    }

}
