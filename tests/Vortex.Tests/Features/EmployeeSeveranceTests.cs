using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Tests.Features;

public class EmployeeSeveranceTests : EmployeeSeveranceTestBase
{
    [Fact]
    public async Task CalculateSeverance_RenunciaVoluntaria_ShouldCalculateOnlyProportionalFiniquitoAndNoConstitutionalIndemnity()
    {
        var dto = new CalculateSeveranceSettlementDto(
            CompanyId: 1,
            EmployeeId: 101,
            EmployeeNumber: "EMP-101",
            EmployeeFullName: "Mario Alberto Ruiz",
            Department: "Operaciones",
            JobPosition: "Operador Quinta Rueda",
            HireDateUtc: new DateTime(2023, 1, 1),
            TerminationDateUtc: new DateTime(2026, 1, 1),
            TerminationType: (int)TerminationType.RenunciaVoluntaria,
            DailyBaseSalary: 500.00m,
            IntegratedDailySalarySdi: 540.00m,
            WorkedDaysPendingAmount: 2500.00m,
            Notes: "Renuncia voluntaria ordinaria"
        );

        var result = await _service.CalculateSeveranceSettlementAsync(dto);

        result.IsSuccess.Should().BeTrue();
        var settlement = result.Value;

        settlement.ConstitutionalIndemnityAmount.Should().Be(0m);
        settlement.SeniorityIndemnityAmount.Should().Be(0m);
        settlement.SeniorityPremiumAmount.Should().Be(0m);
        settlement.WorkedDaysPendingAmount.Should().Be(2500.00m);
        settlement.ProportionalAnnualBonusAmount.Should().BeGreaterThan(0m);
        settlement.NetSeveranceAmountToPay.Should().BeGreaterThan(0m);
        settlement.Status.Should().Be("Calculado");
    }

    [Fact]
    public async Task CalculateSeverance_DespidoInjustificado_ShouldInclude90DaysAndSeniorityIndemnityAndSeniorityPremium()
    {
        var dto = new CalculateSeveranceSettlementDto(
            CompanyId: 1,
            EmployeeId: 102,
            EmployeeNumber: "EMP-102",
            EmployeeFullName: "Alejandro Treviño Garza",
            Department: "Mantenimiento",
            JobPosition: "Mecánico Diesel",
            HireDateUtc: new DateTime(2022, 1, 1),
            TerminationDateUtc: new DateTime(2025, 1, 1),
            TerminationType: (int)TerminationType.DespidoInjustificadoArt48,
            DailyBaseSalary: 600.00m,
            IntegratedDailySalarySdi: 650.00m,
            WorkedDaysPendingAmount: 0m,
            Notes: "Rescisión patronal injustificada"
        );

        var result = await _service.CalculateSeveranceSettlementAsync(dto);

        result.IsSuccess.Should().BeTrue();
        var settlement = result.Value;

        settlement.ConstitutionalIndemnityDays.Should().Be(90);
        settlement.ConstitutionalIndemnityAmount.Should().Be(58500.00m);
        settlement.SeniorityIndemnityAmount.Should().BeApproximately(39000.00m, 500m);
        settlement.SeniorityPremiumAmount.Should().BeGreaterThan(0m);
        settlement.Perceptions.Should().Contain(p => p.PerceptionConceptCode == "P-022");
        settlement.Perceptions.Should().Contain(p => p.PerceptionConceptCode == "P-023");
        settlement.Perceptions.Should().Contain(p => p.PerceptionConceptCode == "P-025");
    }

    [Fact]
    public async Task CalculateSeverance_SeniorityPremium_ShouldRespectCapOfTwoMinimumWagesInCompany1()
    {
        var policy = _policyProvider.GetPolicy<ISeverancePolicy>(companyId: 1);
        decimal highDailySalary = 1200.00m;
        decimal minimumDailyWage = 248.93m;

        var cappedSalary = policy.CalculateSeniorityPremiumDailySalaryCap(highDailySalary, minimumDailyWage);

        cappedSalary.Should().Be(minimumDailyWage * 2m);
    }

    [Fact]
    public async Task CalculateSeverance_Company2_ShouldUseRealSalaryForSeniorityPremiumWithoutCap()
    {
        var policy = _policyProvider.GetPolicy<ISeverancePolicy>(companyId: 2);
        decimal highDailySalary = 1200.00m;
        decimal minimumDailyWage = 248.93m;

        var calculatedSalary = policy.CalculateSeniorityPremiumDailySalaryCap(highDailySalary, minimumDailyWage);

        calculatedSalary.Should().Be(highDailySalary);
    }

    [Fact]
    public async Task CalculateSeverance_Company2_MutuoAcuerdo_ShouldInclude15DaysGratificationBonus()
    {
        var dto = new CalculateSeveranceSettlementDto(
            CompanyId: 2,
            EmployeeId: 103,
            EmployeeNumber: "EMP-103",
            EmployeeFullName: "Gustavo Cárdenas Soto",
            Department: "Operaciones Foráneas",
            JobPosition: "Operador Transfer Seguridad",
            HireDateUtc: new DateTime(2020, 1, 1),
            TerminationDateUtc: new DateTime(2026, 1, 1),
            TerminationType: (int)TerminationType.MutuoConsentimiento,
            DailyBaseSalary: 800.00m,
            IntegratedDailySalarySdi: 875.00m,
            WorkedDaysPendingAmount: 0m,
            Notes: "Convenio amistoso de retiro"
        );

        var result = await _service.CalculateSeveranceSettlementAsync(dto);

        result.IsSuccess.Should().BeTrue();
        var settlement = result.Value;

        settlement.AdditionalGratificationAmount.Should().Be(12000.00m);
        settlement.Perceptions.Should().Contain(p => p.PerceptionConceptCode == "P-050");
    }

    [Fact]
    public async Task CalculateSeverance_TaxExemption_ShouldApply90UmasPerYearOnSeverance()
    {
        var policy = _policyProvider.GetPolicy<ISeverancePolicy>(companyId: 1);
        decimal uma = 108.57m;
        int seniorityYears = 5;

        var exempt = policy.CalculateExemptSeveranceAmount(uma, seniorityYears);

        exempt.Should().Be(48856.50m);
    }

    [Fact]
    public async Task Validation_WhenSalaryIsZeroOrNegative_ShouldFailValidation()
    {
        var dto = new CalculateSeveranceSettlementDto(
            CompanyId: 1,
            EmployeeId: 111,
            EmployeeNumber: "EMP-111",
            EmployeeFullName: "Invalido",
            Department: "Operaciones",
            JobPosition: "Operador",
            HireDateUtc: new DateTime(2024, 1, 1),
            TerminationDateUtc: new DateTime(2025, 1, 1),
            TerminationType: (int)TerminationType.RenunciaVoluntaria,
            DailyBaseSalary: 0m,
            IntegratedDailySalarySdi: 0m,
            WorkedDaysPendingAmount: 0m,
            Notes: null
        );

        var result = await _service.CalculateSeveranceSettlementAsync(dto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("El salario diario base debe ser mayor a cero");
    }

    [Fact]
    public async Task Validation_WhenTerminationDateBeforeHireDate_ShouldFailValidation()
    {
        var dto = new CalculateSeveranceSettlementDto(
            CompanyId: 1,
            EmployeeId: 112,
            EmployeeNumber: "EMP-112",
            EmployeeFullName: "Invalido Fechas",
            Department: "Operaciones",
            JobPosition: "Operador",
            HireDateUtc: new DateTime(2025, 1, 1),
            TerminationDateUtc: new DateTime(2024, 1, 1),
            TerminationType: (int)TerminationType.RenunciaVoluntaria,
            DailyBaseSalary: 500m,
            IntegratedDailySalarySdi: 540m,
            WorkedDaysPendingAmount: 0m,
            Notes: null
        );

        var result = await _service.CalculateSeveranceSettlementAsync(dto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("La fecha de baja debe ser posterior o igual a la fecha de ingreso");
    }
}
