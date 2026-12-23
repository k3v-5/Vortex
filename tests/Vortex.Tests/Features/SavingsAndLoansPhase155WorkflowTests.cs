using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Features.SavingsAndLoans.DTOs;
using Vortex.Application.Features.SavingsAndLoans.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public class SavingsAndLoansPhase155WorkflowTests
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ISavingsAndLoansService _service;

    public SavingsAndLoansPhase155WorkflowTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"SavingsAndLoans_TestDb_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultSavingsAndLoansPolicy>();
        services.AddTransient<StrictProfileSavingsAndLoansPolicy>();

        var provider = services.BuildServiceProvider();
        _policyProvider = new TenantPolicyProvider(provider);

        _service = new SavingsAndLoansService(
            _dbContext,
            _policyProvider,
            NullLogger<SavingsAndLoansService>.Instance);
    }

    [Fact]
    public async Task Service_CreatePeriodAndEnrollWorker_CalculatesBalanceAndLimits()
    {
        int companyId = 1;

        var periodReq = new CreateOrUpdateSavingsPeriodRequest(
            Id: null,
            PeriodCode: "CA-2026-I",
            Description: "Caja de Ahorro Periodo Anual 2026",
            StartDate: DateTime.UtcNow,
            EndDate: DateTime.UtcNow.AddMonths(12),
            SettlementDate: DateTime.UtcNow.AddMonths(12).AddDays(15),
            MaxMonthlySavingsAmount: 10000.0m,
            AnnualInterestRate: 10.5m,
            Status: "ACTIVO");

        var periodRes = await _service.CreateOrUpdatePeriodAsync(periodReq, companyId, "TEST_ADMIN");
        periodRes.IsSuccess.Should().BeTrue();
        periodRes.Value.Id.Should().BeGreaterThan(0);

        var enrollReq = new EnrollWorkerSavingsRequest(
            Id: null,
            SavingsPeriodId: periodRes.Value.Id,
            WorkerId: 101,
            WorkerNumber: "OP-101",
            WorkerFullName: "Roberto Martínez Morales",
            BiweeklyContributionAmount: 1200.0m,
            WorkerSalary: 10000.0m,
            BeneficiaryName: "María López de Martínez",
            BeneficiaryRelationship: "Esposa");

        var enrollRes = await _service.EnrollWorkerAsync(enrollReq, companyId, "TEST_ADMIN");
        enrollRes.IsSuccess.Should().BeTrue();
        enrollRes.Value.CurrentBalance.Should().Be(0m);
        enrollRes.Value.BiweeklyContributionAmount.Should().Be(1200.0m);
    }

    [Fact]
    public async Task Service_RegisterContribution_IncrementsAccountBalance()
    {
        int companyId = 1;

        var period = new SavingsFundCycle
        {
            CompanyId = companyId,
            CycleCode = "CA-2026-TEST",
            CycleName = "Test Period",
            StartDateUtc = DateTime.UtcNow,
            EndDateUtc = DateTime.UtcNow.AddMonths(6),
            SettlementDateUtc = DateTime.UtcNow.AddMonths(6),
            MaxMonthlySavingsAmount = 5000m,
            AnnualLoanInterestRatePercentage = 12m,
            Status = "ACTIVO"
        };
        _dbContext.SavingsFundCycles.Add(period);
        await _dbContext.SaveChangesAsync();

        var account = new EmployeeSavingsAccount
        {
            CompanyId = companyId,
            SavingsCycleId = period.Id,
            EmployeeId = 202,
            AccountNumber = "OP-202",
            EmployeeFullName = "Juan Manuel Pérez",
            EnrollmentDateUtc = DateTime.UtcNow,
            ScheduledDeductionAmount = 1000m,
            TotalAccumulatedSavings = 0m,
            Status = "ACTIVO"
        };
        _dbContext.EmployeeSavingsAccounts.Add(account);
        await _dbContext.SaveChangesAsync();

        var contribReq = new RegisterSavingsContributionRequest(
            AccountId: account.Id,
            WorkerId: account.EmployeeId,
            ContributionType: "NOMINA",
            Amount: 1000.0m,
            ContributionDate: DateTime.UtcNow,
            PayrollPeriodCode: "2026-Q01",
            Notes: "Descuento vía nómina quincena 1");

        var contribRes = await _service.CreateContributionAsync(contribReq, companyId, "PAYROLL_SYS");
        contribRes.IsSuccess.Should().BeTrue();

        var updatedAccount = await _dbContext.EmployeeSavingsAccounts.FindAsync(account.Id);
        updatedAccount.Should().NotBeNull();
        updatedAccount!.TotalAccumulatedSavings.Should().Be(1000.0m);
    }

    [Fact]
    public async Task Service_ApplyAndAuthorizeLoan_CreatesActiveLoanWithCalculatedInterest()
    {
        int companyId = 1;

        var account = new EmployeeSavingsAccount
        {
            CompanyId = companyId,
            SavingsCycleId = 1,
            EmployeeId = 303,
            AccountNumber = "OP-303",
            EmployeeFullName = "Alejandro Gómez Ruiz",
            EnrollmentDateUtc = DateTime.UtcNow,
            ScheduledDeductionAmount = 1500m,
            TotalAccumulatedSavings = 10000m,
            Status = "ACTIVO"
        };
        _dbContext.EmployeeSavingsAccounts.Add(account);
        await _dbContext.SaveChangesAsync();

        var applyReq = new ApplySavingsLoanRequest(
            AccountId: account.Id,
            WorkerId: account.EmployeeId,
            WorkerFullName: account.EmployeeFullName,
            SavingsPeriodId: account.SavingsCycleId,
            PrincipalAmount: 12000.0m,
            NumberOfInstallments: 12,
            LoanType: "ORDINARIO",
            Notes: "Gastos escolares");

        var applyRes = await _service.ApplyForLoanAsync(applyReq, companyId, "TEST_USER");
        applyRes.IsSuccess.Should().BeTrue();
        applyRes.Value.Status.Should().Be("SOLICITADO");
        applyRes.Value.TotalAmountToPay.Should().BeGreaterThan(12000.0m);

        var authReq = new AuthorizeSavingsLoanRequest(
            LoanId: applyRes.Value.Id,
            Approve: true,
            AuthorizedBy: "Comité de Caja de Ahorro",
            Notes: "Aprobado por solvencia");

        var authRes = await _service.AuthorizeLoanAsync(authReq, companyId, "PRESIDENTE_CAJA");
        authRes.IsSuccess.Should().BeTrue();
        authRes.Value.Status.Should().Be("ACTIVO");
        authRes.Value.AuthorizedBy.Should().Be("Comité de Caja de Ahorro");
    }

    [Fact]
    public async Task Service_RegisterLoanPayment_ReducesLoanBalanceAndLiquidatesWhenFullyPaid()
    {
        int companyId = 1;

        var loan = new SavingsLoan
        {
            CompanyId = companyId,
            SavingsAccountId = 1,
            EmployeeId = 404,
            EmployeeFullName = "Carlos Santana",
            LoanFolio = "PREST-TEST-001",
            PrincipalAmount = 5000.0m,
            InterestRatePercentage = 18.0m,
            TotalInterestAmount = 450.0m,
            TotalAmountPayable = 5450.0m,
            InstallmentAmount = 2725.0m,
            TermInstallmentsCount = 2,
            TotalAmountPaid = 0m,
            LoanDateUtc = DateTime.UtcNow,
            PresidentApprovalDateUtc = DateTime.UtcNow,
            PresidentApprovalUserId = "ADMIN",
            LoanType = "ORDINARIO",
            Status = "ACTIVO"
        };
        _dbContext.SavingsLoans.Add(loan);
        await _dbContext.SaveChangesAsync();

        var payReq1 = new RegisterLoanPaymentRequest(
            LoanId: loan.Id,
            WorkerId: loan.EmployeeId,
            AmountPaid: 2725.0m,
            PaymentMethod: "NOMINA",
            PayrollPeriodCode: "2026-Q02",
            Notes: "Abono 1 de 2");

        var payRes1 = await _service.CreateLoanPaymentAsync(payReq1, companyId, "PAYROLL_SYS");
        payRes1.IsSuccess.Should().BeTrue();

        var l1 = await _dbContext.SavingsLoans.FindAsync(loan.Id);
        l1!.TotalAmountPaid.Should().Be(2725.0m);
        l1.Status.Should().Be("ACTIVO");

        var payReq2 = new RegisterLoanPaymentRequest(
            LoanId: loan.Id,
            WorkerId: loan.EmployeeId,
            AmountPaid: 2725.0m,
            PaymentMethod: "NOMINA",
            PayrollPeriodCode: "2026-Q03",
            Notes: "Finiquito préstamo");

        var payRes2 = await _service.CreateLoanPaymentAsync(payReq2, companyId, "PAYROLL_SYS");
        payRes2.IsSuccess.Should().BeTrue();

        var l2 = await _dbContext.SavingsLoans.FindAsync(loan.Id);
        l2!.TotalAmountPaid.Should().Be(5450.0m);
        l2.Status.Should().Be("LIQUIDADO");
    }

    [Fact]
    public async Task Service_CreateEconomicSupportAndSupplierAgreement_Success()
    {
        int companyId = 1;

        var supportReq = new CreateEconomicSupportRequest(
            Id: null,
            SupportCode: "APOYO-SIND-001",
            WorkerId: 505,
            WorkerFullName: "Esteban Quiroz",
            SupportType: "DEFUNCION",
            TotalAmountApproved: 15000.0m,
            MonthlyRecoveryAmount: 0m,
            IsNonRefundable: true,
            ApprovedBy: "Sindicato Nacional de Operadores",
            Justification: "Fallecimiento de familiar directo");

        var supportRes = await _service.CreateEconomicSupportAsync(supportReq, companyId, "SIND_REP");
        supportRes.IsSuccess.Should().BeTrue();
        supportRes.Value.Status.Should().Be("ACTIVO");
        supportRes.Value.IsNonRefundable.Should().BeTrue();

        var agreeReq = new CreateOrUpdateSupplierAgreementRequest(
            Id: null,
            AgreementCode: "CONV-PROV-TALLER-01",
            SupplierId: 10,
            SupplierName: "Llantas y Servicios Monterrey S.A. de C.V.",
            StartDate: DateTime.UtcNow,
            EndDate: DateTime.UtcNow.AddYears(1),
            Currency: "MXN",
            ExchangeRate: 1.0m,
            DiscountPercent: 12.5m,
            CreditDays: 30,
            Category: "TALLER",
            Status: "ACTIVO",
            Notes: "Convenio de mantenimiento preventivo y rescates carreteros");

        var agreeRes = await _service.CreateOrUpdateSupplierAgreementAsync(agreeReq, companyId, "PURCHASING_MGR");
        agreeRes.IsSuccess.Should().BeTrue();
        agreeRes.Value.AgreementCode.Should().Be("CONV-PROV-TALLER-01");
        agreeRes.Value.DiscountPercent.Should().Be(12.5m);

        var rateReq = new CreateOrUpdateVehicleRateRequest(
            Id: null,
            AgreementId: agreeRes.Value.Id,
            VehicleCategoryCode: "TRACTO_FULL",
            VehicleCategoryName: "Tractocamión Doble Semirremolque (Full)",
            AgreedRate: 3500.0m,
            OvertimeRatePerHour: 450.0m,
            ManeuverCost: 800.0m,
            Status: "ACTIVO");

        var rateRes = await _service.UpdateVehicleRateAsync(rateReq, companyId, "PURCHASING_MGR");
        rateRes.IsSuccess.Should().BeTrue();
        rateRes.Value.AgreedRate.Should().Be(3500.0m);
    }
}
