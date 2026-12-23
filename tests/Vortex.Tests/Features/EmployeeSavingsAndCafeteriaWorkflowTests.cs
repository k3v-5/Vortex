using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Vortex.Tests.Features;

public class EmployeeSavingsAndCafeteriaWorkflowTests : EmployeeSavingsAndCafeteriaTestBase
{
    [Fact]
    public async Task CreateContribution_ValidatesAndRecordsAuditLog()
    {
        var service = CreateService();
        var req = new CreateSavingsContributionRequest(
            SavingsAccountId: 1,
            EmployeeId: 101,
            ContributionType: "ORDINARIA_NOMINA",
            RequestedAmount: 1500m,
            MonthlySalary: 20000m,
            UmaDailyValue: 108.57m,
            Notes: "Aportación quincenal regular"
        );

        var result = await service.CreateContributionAsync(req, 1);

        result.Should().NotBeNull();
        result.ContributionFolio.Should().StartWith("APOR-");
        result.Status.Should().Be("REGISTRADA");
        result.AuthorizedAmount.Should().Be(1500m);

        var account = await _dbContext.EmployeeSavingsAccounts.FindAsync(1);
        account!.TotalAccumulatedSavings.Should().BeGreaterThan(15000m);

        var audit = await _dbContext.SavingsAndCafeteriaAuditLogs.FirstOrDefaultAsync(a => a.Action == "CREATE_CONTRIBUTION");
        audit.Should().NotBeNull();
        audit!.HmacSignature.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task BatchAuthorizeContributions_UpdatesAllToApplied()
    {
        var service = CreateService();
        var c10 = new SavingsContribution
        {
            CompanyId = 1,
            ContributionFolio = "APOR-2026-00010",
            SavingsAccountId = 1,
            EmployeeId = 101,
            ContributionType = "ORDINARIA",
            ContributionAmount = 1000m,
            Status = "REGISTRADA"
        };
        var c11 = new SavingsContribution
        {
            CompanyId = 1,
            ContributionFolio = "APOR-2026-00011",
            SavingsAccountId = 1,
            EmployeeId = 101,
            ContributionType = "ORDINARIA",
            ContributionAmount = 1000m,
            Status = "REGISTRADA"
        };
        _dbContext.SavingsContributions.AddRange(c10, c11);
        await _dbContext.SaveChangesAsync();

        var batchReq = new BatchAuthorizeContributionsRequest(
            ContributionIds: new List<int> { c10.Id, c11.Id },
            ApprovedBy: "TESORERO_TEST"
        );

        var count = await service.BatchAuthorizeContributionsAsync(batchReq, 1);

        count.Should().Be(2);
        var res10 = await _dbContext.SavingsContributions.FindAsync(c10.Id);
        var res11 = await _dbContext.SavingsContributions.FindAsync(c11.Id);
        res10!.Status.Should().Be("APLICADA");
        res11!.Status.Should().Be("APLICADA");
    }

    [Fact]
    public async Task CreateSavingsCycle_And_EnrollAllEmployees_RegistersAccounts()
    {
        var service = CreateService();
        var cycleReq = new CreateSavingsPeriodCycleRequest(
            CycleCode: "CAJA-2027-STD",
            CycleName: "Fondo y Caja 2027 Estándar",
            StartDateUtc: new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDateUtc: new DateTime(2027, 12, 15, 0, 0, 0, DateTimeKind.Utc),
            SettlementDateUtc: new DateTime(2027, 12, 20, 0, 0, 0, DateTimeKind.Utc),
            MaxMonthlySavingsAmount: 6000m,
            AnnualLoanInterestRatePercentage: 11.5m,
            PresidentUserId: "USR_PRES",
            TreasurerUserId: "USR_TES",
            CommissionerUserId: "USR_COM",
            Notes: "Ciclo proyectado"
        );

        var cycle = await service.CreateSavingsCycleAsync(cycleReq, 1);
        cycle.Should().NotBeNull();
        cycle.CycleCode.Should().Be("CAJA-2027-STD");

        var enrollReq = new EnrollAllEmployeesToSavingsCycleRequest(
            SavingsCycleId: cycle.Id,
            DefaultSavingsPercentage: 8m,
            DefaultFixedAmount: 1200m,
            SavingsDeductionType: "PORCENTAJE_SUELDO"
        );
        var count = await service.EnrollAllEmployeesToCycleAsync(enrollReq, 1);

        count.Should().BeGreaterThanOrEqualTo(2);
        var accounts = await _dbContext.EmployeeSavingsAccounts.Where(a => a.SavingsCycleId == cycle.Id).ToListAsync();
        accounts.Should().HaveCount(count);
    }

    [Fact]
    public async Task RequestLoan_And_TripartiteApprove_VerifiesCommitteeSignatures()
    {
        _tenantContext.CurrentCompanyId = 2;
        var service = CreateService();

        var loanReq = new RequestSavingsLoanApplication(
            SavingsAccountId: 2,
            EmployeeId: 201,
            PrincipalAmount: 15000m,
            TermInstallmentsCount: 12,
            DeductionPeriodicity: "QUINCENAL",
            LoanType: "ORDINARIO",
            Notes: "Préstamo personal para remodelación"
        );

        var loan = await service.RequestLoanAsync(loanReq, 2);
        loan.Should().NotBeNull();
        loan.Status.Should().Be("SOLICITADO");
        loan.RequiresTripartiteApproval.Should().BeTrue();

        var app1 = await service.TripartiteApproveLoanAsync(new TripartiteApproveLoanRequest(
            LoanId: loan.Id,
            ApproverRole: "PRESIDENTE",
            ApproverUserId: "USR_PRES_VTX",
            SecretKey: "KEY_PRES",
            Comments: "Vo.Bo. Presidente"
        ), 2);
        app1.PresidentApproved.Should().BeTrue();
        app1.Status.Should().Be("SOLICITADO");

        var app2 = await service.TripartiteApproveLoanAsync(new TripartiteApproveLoanRequest(
            LoanId: loan.Id,
            ApproverRole: "TESORERO",
            ApproverUserId: "USR_TES_VTX",
            SecretKey: "KEY_TES",
            Comments: "Fondos disponibles validados"
        ), 2);
        app2.TreasurerApproved.Should().BeTrue();
        app2.Status.Should().Be("SOLICITADO");

        var app3 = await service.TripartiteApproveLoanAsync(new TripartiteApproveLoanRequest(
            LoanId: loan.Id,
            ApproverRole: "COMISARIO",
            ApproverUserId: "USR_COM_VTX",
            SecretKey: "KEY_COM",
            Comments: "Auditoría conforme"
        ), 2);
        app3.CommissionerApproved.Should().BeTrue();
        app3.Status.Should().Be("AUTORIZADO_COMITE");
    }

    [Fact]
    public async Task RecordLoanPayment_ReducesLoanAndAccountBalance()
    {
        var service = CreateService();
        var loan = new SavingsLoan
        {
            CompanyId = 1,
            LoanFolio = "PREST-2026-00050",
            SavingsAccountId = 1,
            EmployeeId = 101,
            EmployeeFullName = "Roberto Gómez Bolaños",
            PrincipalAmount = 10000m,
            InterestRatePercentage = 12m,
            TotalInterestAmount = 1200m,
            TotalAmountPayable = 11200m,
            TermInstallmentsCount = 10,
            InstallmentAmount = 1120m,
            DeductionPeriodicity = "QUINCENAL",
            LoanType = "ORDINARIO",
            TotalAmountPaid = 0m,
            Status = "AUTORIZADO_COMITE"
        };
        _dbContext.SavingsLoans.Add(loan);
        await _dbContext.SaveChangesAsync();

        var paymentReq = new RecordLoanPaymentRequest(
            LoanId: loan.Id,
            PaymentAmount: 1120m,
            PaymentSource: "DESCUENTO_NOMINA",
            BankDepositReference: null,
            Notes: "Primer abono quincenal"
        );

        var result = await service.RecordLoanPaymentAsync(paymentReq, 1);

        result.Should().NotBeNull();
        result.TotalAmountPaid.Should().Be(1120m);
        result.OutstandingBalance.Should().Be(11200m - 1120m);
        result.Status.Should().Be("EN_AMORTIZACION");

        var payment = await _dbContext.SavingsLoanPayments.FirstOrDefaultAsync(p => p.SavingsLoanId == loan.Id);
        payment.Should().NotBeNull();
        payment!.PaymentFolio.Should().StartWith("ABON-");
    }

    [Fact]
    public async Task GenerateFinancialRunProjection_CalculatesActuarialEquity()
    {
        var service = CreateService();

        var projection = await service.GenerateFinancialRunProjectionAsync(1, 1);

        projection.Should().NotBeNull();
        projection.RunFolio.Should().StartWith("CORR-");
        projection.InitialSavingsBalance.Should().Be(15000m);
        projection.ScheduledMonthlyContribution.Should().Be(1500m);
        projection.EmployerMatchContribution.Should().Be(750m);
        projection.ProjectedFinalEquity.Should().BeGreaterThan(15000m);
    }

    [Fact]
    public async Task CafeteriaMenuItems_CrudOperations()
    {
        var service = CreateService();
        var createReq = new CreateCafeteriaMenuItemRequest(
            ItemCode: "MENU-CEN-01",
            Name: "Cena Ligera de Patio",
            Description: "Sándwich integral, fruta y té",
            Category: "CENA",
            BasePrice: 60m,
            EmployerSubsidyPercentage: 60m,
            DisplayOrder: 3
        );

        var item = await service.CreateCafeteriaMenuItemAsync(createReq, 1);
        item.Should().NotBeNull();
        item.EmployeePrice.Should().Be(24m);

        var updateReq = new UpdateCafeteriaMenuItemRequest(
            Name: "Cena Ligera Plus",
            Description: "Sándwich doble con jamón de pavo",
            Category: "CENA",
            BasePrice: 65m,
            EmployerSubsidyPercentage: 60m,
            DisplayOrder: 3,
            IsAvailable: true,
            Status: "ACTIVO"
        );
        var updated = await service.UpdateCafeteriaMenuItemAsync(item.Id, updateReq, 1);
        updated.Name.Should().Be("Cena Ligera Plus");
        updated.EmployeePrice.Should().Be(26m);

        var deleted = await service.DeleteCafeteriaMenuItemAsync(item.Id, 1);
        deleted.Should().BeTrue();
    }

    [Fact]
    public async Task IssueMealTicket_And_ConfirmConsumption_Lifecycle()
    {
        var service = CreateService();
        var issueReq = new IssueMealTicketRequest(
            EmployeeId: 101,
            IsExternalGuest: false,
            ExternalGuestName: null,
            ExternalAuthorizedBy: null,
            MenuItemId: 1,
            Quantity: 1,
            CurrentUmaDaily: 108.57m,
            DiningHallLocation: "PATIO_MATRIZ"
        );

        var ticket = await service.IssueMealTicketAsync(issueReq, 1);
        ticket.Should().NotBeNull();
        ticket.TicketFolio.Should().StartWith("TCK-");
        ticket.TicketToken.Should().NotBeNullOrEmpty();
        ticket.Status.Should().Be("EMITIDO");
        ticket.MeetsImssExemptionRule.Should().BeTrue();

        var confirmReq = new ConfirmMealTicketConsumptionRequest(
            TicketTokenOrQr: ticket.TicketToken,
            ConfirmedBy: "GUARDIA_COMEDOR_01",
            DiningHallLocation: "PATIO_MATRIZ"
        );
        var confirmed = await service.ConfirmMealTicketConsumptionAsync(confirmReq, 1);
        confirmed.Status.Should().Be("CONFIRMADO_CONSUMIDO");
        confirmed.ConsumedDateUtc.Should().NotBeNull();
        confirmed.ConsumedConfirmedBy.Should().Be("GUARDIA_COMEDOR_01");

        var actDouble = async () => await service.ConfirmMealTicketConsumptionAsync(confirmReq, 1);
        await actDouble.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*ya fue consumido*");
    }

    [Fact]
    public async Task CalculateOperatorAnnualDeduction_ConciliatesImssAndPrevision()
    {
        var service = CreateService();
        var req = new CalculateOperatorAnnualDeductionRequest(
            FiscalYear: 2026,
            EmployeeId: 101,
            TotalDaysWorked: 360m,
            DailyBaseWage: 500m,
            DailyIntegratedWageSbc: 550m,
            AccumulatedSavingsWorker: 18000m,
            AccumulatedCafeteriaWorker: 7200m,
            UmaDaily: 108.57m
        );

        var result = await service.CalculateOperatorAnnualDeductionAsync(req, 1);

        result.Should().NotBeNull();
        result.FiscalYear.Should().Be(2026);
        result.AnnualGrossWage.Should().Be(180000m);
        result.TotalImssWorkerDeduction.Should().BeGreaterThan(0m);
        result.TotalImssEmployerQuota.Should().BeGreaterThan(0m);
        result.TotalSavingsDeductionsWorker.Should().Be(18000m);
        result.TotalSavingsContributionsEmployer.Should().Be(9000m);
        result.TotalCafeteriaDeductionsWorker.Should().Be(7200m);
        result.TotalCafeteriaSubsidiesEmployer.Should().Be(10800m);
        result.ConciliationStatus.Should().Be("CONCILIADO");
    }
}
