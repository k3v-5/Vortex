using System;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Policies;

namespace Vortex.Tests.Features;

public class HumanResourcesVacationTests : HumanResourcesTestBase
{
    [Theory]
    [InlineData(1, 12)]
    [InlineData(2, 14)]
    [InlineData(3, 16)]
    [InlineData(4, 18)]
    [InlineData(5, 20)]
    [InlineData(8, 22)]
    [InlineData(12, 24)]
    [InlineData(18, 26)]
    [InlineData(23, 28)]
    [InlineData(28, 30)]
    [InlineData(33, 32)]
    public void DefaultPolicy_CalculatesVacationDaysAccordingToLft(int years, int expectedDays)
    {
        var policy = new DefaultHumanResourcesPolicy();
        int days = policy.CalculateEntitledVacationDays(years);
        days.Should().Be(expectedDays);
    }

    [Theory]
    [InlineData(1, 14)]
    [InlineData(2, 16)]
    [InlineData(5, 22)]
    [InlineData(10, 24)]
    public void StrictProfilePolicy_CalculatesSuperiorVacationDays(int years, int expectedDays)
    {
        var policy = new StrictProfileHumanResourcesPolicy();
        int days = policy.CalculateEntitledVacationDays(years);
        days.Should().Be(expectedDays);
    }

    [Fact]
    public void MultiTenantPolicies_VacationBonusAndAdvanceNoticeDifferences()
    {
        var defaultPolicy = new DefaultHumanResourcesPolicy();
        var specializedPolicy = new StrictProfileHumanResourcesPolicy();

        defaultPolicy.GetVacationBonusPercentage().Should().Be(25.0m);
        defaultPolicy.GetEntitledAnnualBonusDays().Should().Be(15);
        defaultPolicy.GetDaysAdvanceNoticeForVacations().Should().Be(7);
        defaultPolicy.RequiresBackupDriverForVacation().Should().BeFalse();
        defaultPolicy.GetUnjustifiedAbsenceToleranceBeforeSanction().Should().Be(3);
        defaultPolicy.RequiresImssDigitalValidation().Should().BeFalse();

        specializedPolicy.GetVacationBonusPercentage().Should().Be(50.0m);
        specializedPolicy.GetEntitledAnnualBonusDays().Should().Be(30);
        specializedPolicy.GetDaysAdvanceNoticeForVacations().Should().Be(15);
        specializedPolicy.RequiresBackupDriverForVacation().Should().BeTrue();
        specializedPolicy.GetUnjustifiedAbsenceToleranceBeforeSanction().Should().Be(1);
        specializedPolicy.RequiresImssDigitalValidation().Should().BeTrue();
    }

    [Fact]
    public async Task CreateOrUpdateVacationBalance_CalculatesSeniorityAndEntitledDays()
    {
        var dto = new CreateEmployeeVacationBalanceDto(
            CompanyId: 1,
            EmployeeId: 101,
            EmployeeNumber: "EMP-101",
            EmployeeFullName: "Carlos Fuentes Mora",
            JobPosition: "Operador de Quinta Rueda",
            Department: "Operaciones",
            HireDateUtc: DateTime.UtcNow.AddYears(-3),
            DailyBaseSalary: 750.00m,
            Notes: "Registro inicial de saldo"
        );

        var result = await _service.CreateOrUpdateVacationBalanceAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.SeniorityYears.Should().Be(3);
        result.Value.EntitledVacationDays.Should().Be(16);
        result.Value.DaysPendingEnjoyment.Should().Be(16);
        result.Value.VacationBonusPercentage.Should().Be(25.0m);
        result.Value.VacationBonusAmount.Should().Be(3000.00m);
    }

    [Fact]
    public async Task SubmitVacationRequest_FailsWhenDaysExceedPendingBalance()
    {
        var balanceDto = new CreateEmployeeVacationBalanceDto(
            CompanyId: 1,
            EmployeeId: 102,
            EmployeeNumber: "EMP-102",
            EmployeeFullName: "Arturo Méndez Trejo",
            JobPosition: "Mecánico Diesel",
            Department: "Mantenimiento",
            HireDateUtc: DateTime.UtcNow.AddYears(-1),
            DailyBaseSalary: 600.00m,
            Notes: "Saldo inicial"
        );
        var balanceResult = await _service.CreateOrUpdateVacationBalanceAsync(balanceDto);
        balanceResult.IsSuccess.Should().BeTrue();

        var requestDto = new SubmitVacationRequestDto(
            CompanyId: 1,
            VacationBalanceId: balanceResult.Value.Id,
            EmployeeId: 102,
            EmployeeFullName: "Arturo Méndez Trejo",
            StartDateUtc: DateTime.UtcNow.AddDays(10),
            EndDateUtc: DateTime.UtcNow.AddDays(25),
            ReturnToWorkDateUtc: DateTime.UtcNow.AddDays(26),
            DaysRequested: 15,
            SubstituteEmployeeId: null,
            SubstituteEmployeeName: null,
            Notes: "Vacaciones de verano"
        );

        var requestResult = await _service.SubmitVacationRequestAsync(requestDto);

        requestResult.IsSuccess.Should().BeFalse();
        requestResult.Error.Should().Contain("exceden el saldo disponible");
    }

    [Fact]
    public async Task SubmitVacationRequest_FailsWhenAdvanceNoticeInsufficient()
    {
        var balanceDto = new CreateEmployeeVacationBalanceDto(
            CompanyId: 1,
            EmployeeId: 103,
            EmployeeNumber: "EMP-103",
            EmployeeFullName: "Mario Alberto Ruiz",
            JobPosition: "Operador Foráneo",
            Department: "Operaciones",
            HireDateUtc: DateTime.UtcNow.AddYears(-2),
            DailyBaseSalary: 700.00m,
            Notes: "Saldo inicial"
        );
        var balanceResult = await _service.CreateOrUpdateVacationBalanceAsync(balanceDto);

        var requestDto = new SubmitVacationRequestDto(
            CompanyId: 1,
            VacationBalanceId: balanceResult.Value.Id,
            EmployeeId: 103,
            EmployeeFullName: "Mario Alberto Ruiz",
            StartDateUtc: DateTime.UtcNow.AddDays(3),
            EndDateUtc: DateTime.UtcNow.AddDays(8),
            ReturnToWorkDateUtc: DateTime.UtcNow.AddDays(9),
            DaysRequested: 5,
            SubstituteEmployeeId: null,
            SubstituteEmployeeName: null,
            Notes: "Urgente vacaciones"
        );

        var requestResult = await _service.SubmitVacationRequestAsync(requestDto);

        requestResult.IsSuccess.Should().BeFalse();
        requestResult.Error.Should().Contain("anticipación");
    }

    [Fact]
    public async Task SubmitVacationRequest_FailsWhenCompany2RequiresBackupDriverAndNoneProvided()
    {
        var balanceDto = new CreateEmployeeVacationBalanceDto(
            CompanyId: 2,
            EmployeeId: 201,
            EmployeeNumber: "EMP-C201",
            EmployeeFullName: "Raúl Vázquez Soto",
            JobPosition: "Operador Transfer Certificado",
            Department: "Operaciones Seguridad",
            HireDateUtc: DateTime.UtcNow.AddYears(-2),
            DailyBaseSalary: 950.00m,
            Notes: "Saldo Vortex"
        );
        var balanceResult = await _service.CreateOrUpdateVacationBalanceAsync(balanceDto);

        var requestDto = new SubmitVacationRequestDto(
            CompanyId: 2,
            VacationBalanceId: balanceResult.Value.Id,
            EmployeeId: 201,
            EmployeeFullName: "Raúl Vázquez Soto",
            StartDateUtc: DateTime.UtcNow.AddDays(20),
            EndDateUtc: DateTime.UtcNow.AddDays(26),
            ReturnToWorkDateUtc: DateTime.UtcNow.AddDays(27),
            DaysRequested: 6,
            SubstituteEmployeeId: null,
            SubstituteEmployeeName: null,
            Notes: "Vacaciones anuales sin backup"
        );

        var requestResult = await _service.SubmitVacationRequestAsync(requestDto);

        requestResult.IsSuccess.Should().BeFalse();
        requestResult.Error.Should().Contain("exige designar un operador o empleado sustituto");
    }

    [Fact]
    public async Task SubmitVacationRequest_SucceedsWhenValid()
    {
        var balanceDto = new CreateEmployeeVacationBalanceDto(
            CompanyId: 1,
            EmployeeId: 104,
            EmployeeNumber: "EMP-104",
            EmployeeFullName: "Guillermo Pineda Soto",
            JobPosition: "Monitorista GPS",
            Department: "Seguridad Patrimonial",
            HireDateUtc: DateTime.UtcNow.AddYears(-2),
            DailyBaseSalary: 550.00m,
            Notes: "Saldo regular"
        );
        var balanceResult = await _service.CreateOrUpdateVacationBalanceAsync(balanceDto);

        var requestDto = new SubmitVacationRequestDto(
            CompanyId: 1,
            VacationBalanceId: balanceResult.Value.Id,
            EmployeeId: 104,
            EmployeeFullName: "Guillermo Pineda Soto",
            StartDateUtc: DateTime.UtcNow.AddDays(10),
            EndDateUtc: DateTime.UtcNow.AddDays(16),
            ReturnToWorkDateUtc: DateTime.UtcNow.AddDays(17),
            DaysRequested: 6,
            SubstituteEmployeeId: 105,
            SubstituteEmployeeName: "Juan Monitorista Backup",
            Notes: "Vacaciones programadas"
        );

        var requestResult = await _service.SubmitVacationRequestAsync(requestDto);

        requestResult.IsSuccess.Should().BeTrue();
        requestResult.Value.RequestFolio.Should().StartWith("VAC-");
        requestResult.Value.Status.Should().Be("Solicitada");
        requestResult.Value.VacationSalaryAmount.Should().Be(550.00m * 6);
        requestResult.Value.VacationBonusCalculated.Should().Be((550.00m * 6) * 0.25m);
    }

    [Fact]
    public async Task ApproveVacationRequest_ManagerApprovalSetsAprobadaJefe()
    {
        var balanceDto = new CreateEmployeeVacationBalanceDto(
            CompanyId: 1,
            EmployeeId: 105,
            EmployeeNumber: "EMP-105",
            EmployeeFullName: "Jorge Ramos Castillo",
            JobPosition: "Operador de Patio",
            Department: "Operaciones",
            HireDateUtc: DateTime.UtcNow.AddYears(-1),
            DailyBaseSalary: 620.00m,
            Notes: "Saldo inicial"
        );
        var balanceResult = await _service.CreateOrUpdateVacationBalanceAsync(balanceDto);

        var requestDto = new SubmitVacationRequestDto(
            CompanyId: 1,
            VacationBalanceId: balanceResult.Value.Id,
            EmployeeId: 105,
            EmployeeFullName: "Jorge Ramos Castillo",
            StartDateUtc: DateTime.UtcNow.AddDays(12),
            EndDateUtc: DateTime.UtcNow.AddDays(17),
            ReturnToWorkDateUtc: DateTime.UtcNow.AddDays(18),
            DaysRequested: 5,
            SubstituteEmployeeId: null,
            SubstituteEmployeeName: null,
            Notes: "Solicitud de turno"
        );
        var requestResult = await _service.SubmitVacationRequestAsync(requestDto);

        var approveDto = new ApproveVacationRequestDto(
            RequestId: requestResult.Value.Id,
            ApproverName: "Ing. Roberto Jefe Tráfico",
            ApproverRole: "MANAGER",
            Action: "APROBAR",
            Notes: "Turnos cubiertos correctamente"
        );

        var approvalResult = await _service.ApproveOrRejectVacationRequestAsync(approveDto, 1);

        approvalResult.IsSuccess.Should().BeTrue();
        approvalResult.Value.Status.Should().Be("AprobadaJefe");
        approvalResult.Value.ApprovedByManager.Should().Be("Ing. Roberto Jefe Tráfico");
        approvalResult.Value.ApprovedByManagerAtUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task ApproveVacationRequest_HrApprovalDeductsPendingDays()
    {
        var balanceDto = new CreateEmployeeVacationBalanceDto(
            CompanyId: 1,
            EmployeeId: 106,
            EmployeeNumber: "EMP-106",
            EmployeeFullName: "Diana Laura Vega",
            JobPosition: "Analista de Facturación",
            Department: "Administración",
            HireDateUtc: DateTime.UtcNow.AddYears(-1),
            DailyBaseSalary: 650.00m,
            Notes: "Saldo inicial"
        );
        var balanceResult = await _service.CreateOrUpdateVacationBalanceAsync(balanceDto);

        var requestDto = new SubmitVacationRequestDto(
            CompanyId: 1,
            VacationBalanceId: balanceResult.Value.Id,
            EmployeeId: 106,
            EmployeeFullName: "Diana Laura Vega",
            StartDateUtc: DateTime.UtcNow.AddDays(14),
            EndDateUtc: DateTime.UtcNow.AddDays(19),
            ReturnToWorkDateUtc: DateTime.UtcNow.AddDays(20),
            DaysRequested: 6,
            SubstituteEmployeeId: null,
            SubstituteEmployeeName: null,
            Notes: "Periodo 1 de vacaciones"
        );
        var requestResult = await _service.SubmitVacationRequestAsync(requestDto);

        var approveDto = new ApproveVacationRequestDto(
            RequestId: requestResult.Value.Id,
            ApproverName: "Lic. Andrea Recursos Humanos",
            ApproverRole: "HR",
            Action: "APROBAR",
            Notes: "Autorizada nómina y finanzas"
        );

        var approvalResult = await _service.ApproveOrRejectVacationRequestAsync(approveDto, 1);

        approvalResult.IsSuccess.Should().BeTrue();
        approvalResult.Value.Status.Should().Be("AutorizadaRH");
        approvalResult.Value.AuthorizedByHR.Should().Be("Lic. Andrea Recursos Humanos");

        var updatedBalance = await _service.GetVacationBalanceByIdAsync(balanceResult.Value.Id, 1);
        updatedBalance.Value.DaysEnjoyed.Should().Be(6);
        updatedBalance.Value.DaysPendingEnjoyment.Should().Be(6);
    }
}
