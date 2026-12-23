using System;
using Vortex.Application.Contracts;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace Vortex.Tests.Features;

public abstract class EmployeeSavingsAndCafeteriaTestBase : IDisposable
{
    protected readonly VortexDbContext _dbContext;
    protected readonly MockTenantContext _tenantContext;
    protected readonly NullLogger<EmployeeSavingsAndCafeteriaService> _logger;

    protected EmployeeSavingsAndCafeteriaTestBase()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"SavingsCafeteriaPhase121Db_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new MockTenantContext { CurrentCompanyId = 1, CurrentUser = "USR_TEST_121" };
        _dbContext = new VortexDbContext(options);
        _logger = NullLogger<EmployeeSavingsAndCafeteriaService>.Instance;

        SeedInitialData();
    }

    private void SeedInitialData()
    {
        _dbContext.Employees.AddRange(
            new Employee(101, "EMP-0101", "Roberto Gómez Bolaños", "GOGR800101AA1", "GOGR800101HDFRBN01", "OPERADOR", "LIC-101", 1),
            new Employee(102, "EMP-0102", "Carlos Villagrán", "VICA820202BB2", "VICA820202HDFRBN02", "MECANICO", null, 1),
            new Employee(201, "EMP-0201", "Ramón Valdés", "VARA750303CC3", "VARA750303HDFRBN03", "OPERADOR_SENIOR", "LIC-201", 2)
        );

        _dbContext.SavingsFundCycles.AddRange(
            new SavingsFundCycle
            {
                CompanyId = 1,
                CycleCode = "CAJA-2026-STD",
                CycleName = "Fondo y Caja de Ahorro 2026",
                StartDateUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                EndDateUtc = new DateTime(2026, 12, 15, 0, 0, 0, DateTimeKind.Utc),
                SettlementDateUtc = new DateTime(2026, 12, 20, 0, 0, 0, DateTimeKind.Utc),
                MaxMonthlySavingsAmount = 5000m,
                AnnualLoanInterestRatePercentage = 12m,
                Status = "ACTIVO"
            },
            new SavingsFundCycle
            {
                CompanyId = 2,
                CycleCode = "CAJA-2026-SPEC",
                CycleName = "Fondo de Ahorro Especializado 2026",
                StartDateUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                EndDateUtc = new DateTime(2026, 12, 15, 0, 0, 0, DateTimeKind.Utc),
                SettlementDateUtc = new DateTime(2026, 12, 20, 0, 0, 0, DateTimeKind.Utc),
                MaxMonthlySavingsAmount = 8500m,
                AnnualLoanInterestRatePercentage = 9.6m,
                Status = "ACTIVO"
            }
        );

        _dbContext.EmployeeSavingsAccounts.AddRange(
            new EmployeeSavingsAccount
            {
                CompanyId = 1,
                AccountNumber = "CTA-CAJA-2026-0001",
                EmployeeId = 101,
                EmployeeFullName = "Roberto Gómez Bolaños",
                EmployeeRfc = "GOGR800101AA1",
                EmployeePosition = "OPERADOR",
                SavingsCycleId = 1,
                ScheduledDeductionAmount = 1500m,
                SavingsDeductionType = "MONTO_FIJO",
                TotalAccumulatedSavings = 15000m,
                TotalLoansBorrowed = 0m,
                CurrentOutstandingLoanBalance = 0m,
                Status = "ACTIVO"
            },
            new EmployeeSavingsAccount
            {
                CompanyId = 2,
                AccountNumber = "CTA-CAJA-2026-0002",
                EmployeeId = 201,
                EmployeeFullName = "Ramón Valdés",
                EmployeeRfc = "VARA750303CC3",
                EmployeePosition = "OPERADOR_SENIOR",
                SavingsCycleId = 2,
                ScheduledDeductionAmount = 2500m,
                SavingsDeductionType = "MONTO_FIJO",
                TotalAccumulatedSavings = 30000m,
                TotalLoansBorrowed = 0m,
                CurrentOutstandingLoanBalance = 0m,
                Status = "ACTIVO"
            }
        );

        _dbContext.CafeteriaMenuItems.AddRange(
            new CafeteriaMenuItem
            {
                CompanyId = 1,
                ItemCode = "MENU-DES-01",
                Name = "Desayuno Operador Completo",
                Description = "Huevos al gusto, frijoles refritos, tortillas y café",
                Category = "DESAYUNO",
                BasePrice = 75m,
                EmployerSubsidyPercentage = 60m,
                EmployeePrice = 30m,
                DisplayOrder = 1,
                IsAvailable = true,
                Status = "ACTIVO"
            },
            new CafeteriaMenuItem
            {
                CompanyId = 1,
                ItemCode = "MENU-COM-01",
                Name = "Comida Corrida Industrial",
                Description = "Sopa del día, guisado fuerte, arroz y agua fresca",
                Category = "COMIDA",
                BasePrice = 90m,
                EmployerSubsidyPercentage = 60m,
                EmployeePrice = 36m,
                DisplayOrder = 2,
                IsAvailable = true,
                Status = "ACTIVO"
            }
        );

        _dbContext.SaveChanges();
    }

    protected EmployeeSavingsAndCafeteriaService CreateService()
    {
        return new EmployeeSavingsAndCafeteriaService(
            _dbContext,
            _tenantContext,
            _logger,
            new CreateSavingsContributionRequestValidator(),
            new CreateSavingsPeriodCycleValidator(),
            new RequestSavingsLoanApplicationValidator(),
            new TripartiteApproveLoanValidator(),
            new CreateCafeteriaMenuItemValidator(),
            new IssueMealTicketValidator(),
            new CalculateOperatorAnnualDeductionValidator()
        );
    }

    public void Dispose()
    {
        _dbContext.Dispose();
    }

    protected class MockTenantContext : ITenantContext
    {
        public int CurrentCompanyId { get; set; } = 1;
        public string CurrentUser { get; set; } = "SYSTEM";
        public void SetTenant(int companyId, string user = "SYSTEM")
        {
            CurrentCompanyId = companyId;
            CurrentUser = user;
        }
    }
}
