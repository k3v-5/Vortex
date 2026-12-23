using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

using Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

namespace Vortex.Tests.Features
{
    public class PayrollFiscalPhase117Tests
    {
        private readonly VortexDbContext _dbContext;
        private readonly PayrollFiscalService _service;

        public PayrollFiscalPhase117Tests()
        {
            var options = new DbContextOptionsBuilder<VortexDbContext>()
                .UseInMemoryDatabase(databaseName: $"PayrollFiscalDb_{Guid.NewGuid()}")
                .Options;

            _dbContext = new VortexDbContext(options);
            Vortex.Tests.Helpers.TenantTestRuleHelper.SeedStrictProfile(_dbContext, 2);
            PayrollFiscalCatalogSeeder.SeedAsync(_dbContext, 1).GetAwaiter().GetResult();
            PayrollFiscalCatalogSeeder.SeedAsync(_dbContext, 2).GetAwaiter().GetResult();

            var policies = new List<IPayrollFiscalPolicy>
            {
                new PayrollFiscalDefaultPolicy(),
                new PayrollFiscalSpecializedPolicy()
            };

            _service = new PayrollFiscalService(_dbContext, policies);
        }

        [Fact]
        public async Task GetDashboardSummaryAsync_ShouldReturnValidKpis()
        {

            var summary = await _service.GetDashboardSummaryAsync(companyId: 1);

            summary.Should().NotBeNull();
            summary.CurrentUmaDaily.Should().Be(117.89m);
            summary.CurrentUmiDaily.Should().Be(109.45m);
            summary.MinimumWageGeneral.Should().Be(278.80m);
            summary.MinimumWageBorder.Should().Be(419.88m);
            summary.TotalTaxBracketsConfigured.Should().BeGreaterThan(0);
            summary.ImssAverageEmployerRate.Should().BeGreaterThan(20m);
            summary.WorkersWithBimonthlyVariability.Should().BeGreaterThan(0);
        }

        [Fact]
        public async Task GetTaxBracketsAsync_ShouldReturnSeededMonthlyAndWeeklyBrackets()
        {

            var monthlyIsr = await _service.GetTaxBracketsAsync(companyId: 1, fiscalYear: 2026, bracketType: "ISR", periodicity: "Monthly");
            var weeklyIsr = await _service.GetTaxBracketsAsync(companyId: 1, fiscalYear: 2026, bracketType: "ISR", periodicity: "Weekly");
            var subsidies = await _service.GetTaxBracketsAsync(companyId: 1, fiscalYear: 2026, bracketType: "EMPLOYMENT_SUBSIDY", periodicity: "Monthly");

            monthlyIsr.Should().HaveCount(11);
            monthlyIsr.First().LowerLimit.Should().Be(0.01m);
            monthlyIsr.First().OverLimitPercentage.Should().Be(1.92m);

            weeklyIsr.Should().HaveCount(11);
            subsidies.Should().NotBeEmpty();
            subsidies.First().EmploymentSubsidyAmount.Should().Be(390.12m);
        }

        [Fact]
        public async Task UpsertTaxBracketAsync_ShouldCreateOrUpdateBracket()
        {

            var req = new UpsertTaxBracketRequest(
                FiscalYear: 2026,
                BracketType: "ISR",
                Periodicity: "Monthly",
                LowerLimit: 50000.00m,
                UpperLimit: 75000.00m,
                FixedFee: 9500.00m,
                OverLimitPercentage: 30.00m,
                EmploymentSubsidyAmount: 0m,
                Notes: "Ajuste anual de retención fiscal."
            );

            var result = await _service.UpsertTaxBracketAsync(companyId: 1, req, user: "TAX_DIRECTOR");

            result.Should().NotBeNull();
            result.LowerLimit.Should().Be(50000.00m);
            result.FixedFee.Should().Be(9500.00m);
            result.OverLimitPercentage.Should().Be(30.00m);
        }

        [Fact]
        public async Task GetSocialSecurityRatesAsync_ShouldReturnKeyBranches()
        {

            var rates = await _service.GetSocialSecurityRatesAsync(companyId: 1, fiscalYear: 2026);

            rates.Should().NotBeEmpty();
            rates.Should().Contain(r => r.InsuranceBranchCode == "EYM_FIJA" && r.EmployerRatePercentage == 20.40m);
            rates.Should().Contain(r => r.InsuranceBranchCode == "RT" && r.RiskClassLevel == "V");
            rates.Should().Contain(r => r.InsuranceBranchCode == "INFONAVIT" && r.EmployerRatePercentage == 5.00m);
        }

        [Fact]
        public async Task UpdateSocialSecurityRateAsync_ShouldUpdatePercentages()
        {

            var rates = await _service.GetSocialSecurityRatesAsync(companyId: 1, fiscalYear: 2026);
            var rtRate = rates.First(r => r.InsuranceBranchCode == "RT");

            var req = new UpdateSocialSecurityRateRequest(
                EmployerRatePercentage: 7.8500m,
                EmployeeRatePercentage: 0m,
                RiskPremiumRate: 7.8500m
            );

            var updated = await _service.UpdateSocialSecurityRateAsync(companyId: 1, rtRate.Id, req, user: "SAFETY_CHIEF");

            updated.Should().NotBeNull();
            updated.EmployerRatePercentage.Should().Be(7.8500m);
            updated.RiskPremiumRate.Should().Be(7.8500m);
        }

        [Fact]
        public async Task GetCanacarTariffsAsync_ShouldReturnOperatorCategories()
        {

            var tariffs = await _service.GetCanacarTariffsAsync(companyId: 1, fiscalYear: 2026);

            tariffs.Should().NotBeEmpty();
            tariffs.Should().Contain(t => t.OperatorCategoryCode == "OPE_FORANEO_TRACTO" && t.BaseAgreedSbcDaily == 620.00m);
            tariffs.Should().Contain(t => t.OperatorCategoryCode == "OPE_LOCAL" && t.BaseAgreedSbcDaily == 450.00m);
        }

        [Fact]
        public async Task GetStatutoryReferencesAsync_ShouldReturnUmaAndUmi()
        {

            var refs = await _service.GetStatutoryReferencesAsync(companyId: 1, fiscalYear: 2026);

            refs.Should().NotBeEmpty();
            refs.Should().Contain(r => r.ReferenceTypeCode == "UMA" && r.DailyAmount == 117.89m);
            refs.Should().Contain(r => r.ReferenceTypeCode == "UMI_INFONAVIT" && r.DailyAmount == 109.45m);
        }

        [Fact]
        public async Task UpsertStatutoryReferenceAsync_ShouldUpdateReferenceValues()
        {

            var req = new UpsertStatutoryReferenceRequest(
                FiscalYear: 2026,
                ReferenceTypeCode: "UMA",
                ReferenceName: "Unidad de Medida y Actualización (UMA)",
                DailyAmount: 118.50m,
                MonthlyAmount: 3602.40m,
                AnnualAmount: 43228.80m,
                EffectiveDateUtc: new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc)
            );

            var res = await _service.UpsertStatutoryReferenceAsync(companyId: 1, req, user: "LEGAL_OFFICER");

            res.DailyAmount.Should().Be(118.50m);
            res.MonthlyAmount.Should().Be(3602.40m);
        }

        [Fact]
        public async Task GetSeniorityFactorsAsync_ShouldComputeIntegrationFactorCorrectly()
        {

            var factors = await _service.GetSeniorityFactorsAsync(companyId: 1, fiscalYear: 2026);

            factors.Should().NotBeEmpty();
            var year1 = factors.First(f => f.SeniorityYears == 1);
            year1.VacationDays.Should().Be(12); 
            year1.IntegrationFactor.Should().Be(1.049315m);

            var year2 = factors.First(f => f.SeniorityYears == 2);
            year2.VacationDays.Should().Be(14);
            year2.IntegrationFactor.Should().Be(1.050685m);
        }

        [Fact]
        public async Task CalculateBimonthlyVariabilityAsync_ShouldCalculateDailyVariableAndNewSbc()
        {

            var req = new CalculateBimonthlyVariabilityRequest(
                FiscalYear: 2026,
                BimesterNumber: 1,
                EmployeeIds: new List<int> { 101 }
            );

            var records = await _service.CalculateBimonthlyVariabilityAsync(companyId: 1, req, user: "PAYROLL_ADMIN");

            records.Should().NotBeEmpty();
            var rec = records.First(r => r.EmployeeId == 101);
            rec.DailyVariableSbc.Should().Be(245.69m); 
            rec.NewIntegratedSbc.Should().BeGreaterThan(rec.PreviousIntegratedSbc);
            rec.Status.Should().Be("Calculated");
        }

        [Fact]
        public async Task ApplyBimonthlySbcAsync_WhenTcuCompany_ShouldSucceedWithoutCryptoToken()
        {

            var records = await _service.GetBimonthlyVariabilityRecordsAsync(companyId: 1, fiscalYear: 2026, bimesterNumber: 1);
            var targetId = records.First().Id;

            var req = new ApplyBimonthlySbcRequest(
                BimesterRecordIds: new List<int> { targetId },
                CryptoToken: null
            );

            var applied = await _service.ApplyBimonthlySbcAsync(companyId: 1, req, user: "VTX_OPERATOR");

            applied.Should().Be(1);
            var updated = (await _service.GetBimonthlyVariabilityRecordsAsync(companyId: 1, fiscalYear: 2026, bimesterNumber: 1)).First(r => r.Id == targetId);
            updated.Status.Should().Be("Applied");
        }

        [Fact]
        public async Task ApplyBimonthlySbcAsync_WhenRloCompanyWithoutCryptoTokenAndLargeVariation_ShouldThrowInvalidOperationException()
        {

            var summary = await _service.GetDashboardSummaryAsync(companyId: 2);
            var records = await _service.GetBimonthlyVariabilityRecordsAsync(companyId: 2, fiscalYear: 2026, bimesterNumber: 1);
            var targetId = records.First().Id;

            var req = new ApplyBimonthlySbcRequest(
                BimesterRecordIds: new List<int> { targetId },
                CryptoToken: null 
            );

            var act = async () => await _service.ApplyBimonthlySbcAsync(companyId: 2, req, user: "VTX_OPERATOR");
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*token de autorización gerencial*");
        }

        [Fact]
        public async Task ApplyBimonthlySbcAsync_WhenRloCompanyWithCryptoToken_ShouldSucceedAndGenerateSuaMovement()
        {

            var records = await _service.GetBimonthlyVariabilityRecordsAsync(companyId: 2, fiscalYear: 2026, bimesterNumber: 1);
            var targetId = records.First().Id;

            var req = new ApplyBimonthlySbcRequest(
                BimesterRecordIds: new List<int> { targetId },
                CryptoToken: "HMAC_SHA256_VALID_SOX_TOKEN_998877"
            );

            var applied = await _service.ApplyBimonthlySbcAsync(companyId: 2, req, user: "VTX_AUDITOR");

            applied.Should().Be(1);

            var suaMovements = await _service.GetSuaMovementsAsync(companyId: 2, movementTypeCode: "08", exportStatus: "Pending");
            suaMovements.Should().NotBeEmpty();
            suaMovements.Should().Contain(m => m.EmployeeId == records.First().EmployeeId);
        }

        [Fact]
        public async Task GenerateSuaMovementBatchAsync_WhenRloWithoutToken_ShouldThrowException()
        {

            var req = new GenerateSuaMovementBatchRequest(
                MovementTypeCode: "08",
                EmployeeIds: new List<int> { 101 },
                MovementDateUtc: DateTime.UtcNow,
                SeparationReasonCode: null,
                CryptoToken: null
            );

            var act = async () => await _service.GenerateSuaMovementBatchAsync(companyId: 2, req, user: "OPERATOR");
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*token de autorización*");
        }

        [Fact]
        public async Task GenerateSuaMovementBatchAsync_WhenValid_ShouldGenerateFormattedLayoutLines()
        {

            var req = new GenerateSuaMovementBatchRequest(
                MovementTypeCode: "08",
                EmployeeIds: new List<int> { 101, 102 },
                MovementDateUtc: new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc),
                SeparationReasonCode: null,
                CryptoToken: null
            );

            var batch = await _service.GenerateSuaMovementBatchAsync(companyId: 1, req, user: "VTX_OPERATOR");

            batch.Should().NotBeNull();
            batch.MovementBatchFolio.Should().StartWith("SUA-LOT-");
            batch.TotalMovements.Should().BeGreaterThan(0);
            batch.LayoutPlainTextContent.Should().Contain("4291750012308");
        }

        [Fact]
        public async Task CalculateSalaryTaxesAsync_WhenStandardGross_ShouldCalculateIsrAndImssBreakdown()
        {

            var req = new SalaryCalculatorRequest(
                GrossSalary: 25000.00m,
                Periodicity: "Monthly",
                SeniorityYears: 1,
                CalculateGrossUp: false,
                TargetNetSalary: 0m,
                CompanyId: 1
            );

            var breakdown = await _service.CalculateSalaryTaxesAsync(req);

            breakdown.Should().NotBeNull();
            breakdown.GrossSalary.Should().Be(25000.00m);
            breakdown.IsrCalculated.Should().BeGreaterThan(3000m);
            breakdown.NetIsrWithholding.Should().BeGreaterThan(3000m);
            breakdown.ImssEmployeeDeduction.Should().BeGreaterThan(500m);
            breakdown.NetSalary.Should().BeLessThan(25000.00m);
            breakdown.NetSalary.Should().Be(breakdown.GrossSalary - breakdown.NetIsrWithholding - breakdown.ImssEmployeeDeduction);
            breakdown.ImssBranches.Should().NotBeEmpty();
        }

        [Fact]
        public async Task CalculateSalaryTaxesAsync_WhenGrossUpRequested_ShouldCalculateMatchingNetSalary()
        {

            var req = new SalaryCalculatorRequest(
                GrossSalary: 0m,
                Periodicity: "Monthly",
                SeniorityYears: 1,
                CalculateGrossUp: true,
                TargetNetSalary: 20000.00m,
                CompanyId: 1
            );

            var breakdown = await _service.CalculateSalaryTaxesAsync(req);

            breakdown.Should().NotBeNull();
            breakdown.GrossSalary.Should().BeGreaterThan(20000.00m);
            Math.Abs(breakdown.NetSalary - 20000.00m).Should().BeLessThanOrEqualTo(0.50m);
        }
    }
}
