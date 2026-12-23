using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class EmployeeVacationIncidentTests
{
    private readonly VortexDbContext _dbContext;
    private readonly TenantPolicyProvider _policyProvider;
    private readonly EmployeeVacationIncidentService _service;

    public EmployeeVacationIncidentTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"VacationIncidentTestDb_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultVacationIncidentPolicy>();
        services.AddTransient<StrictProfileVacationIncidentPolicy>();
        var serviceProvider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();

        _policyProvider = new TenantPolicyProvider(serviceProvider);
        var loggerMock = new Mock<ILogger<EmployeeVacationIncidentService>>();

        _service = new EmployeeVacationIncidentService(
            _dbContext,
            _policyProvider,
            loggerMock.Object,
            new CreateOrUpdateVacationLeaveBalanceRequestValidator(),
            new CreateVacationLeaveRequestDtoValidator(),
            new ApproveVacationLeaveRequestDtoValidator(),
            new RejectVacationLeaveRequestDtoValidator(),
            new CreateVacationNonTakenSettlementRequestValidator(),
            new CreateWorkIncidentTypeRequestValidator(),
            new CreateEmployeeWorkIncidentRequestValidator(),
            new CreateOfficialHolidayRequestValidator()
        );
    }

    [Fact]
    public void DefaultVacationIncidentPolicy_ShouldFollow_LFT_VacacionesDignas_Table()
    {

        var policy = new DefaultVacationIncidentPolicy();

        policy.CalculateEarnedVacationDays(1).Should().Be(12);
        policy.CalculateEarnedVacationDays(2).Should().Be(14);
        policy.CalculateEarnedVacationDays(3).Should().Be(16);
        policy.CalculateEarnedVacationDays(4).Should().Be(18);
        policy.CalculateEarnedVacationDays(5).Should().Be(20);
        policy.CalculateEarnedVacationDays(6).Should().Be(22);
        policy.CalculateEarnedVacationDays(10).Should().Be(22);
        policy.CalculateEarnedVacationDays(11).Should().Be(24);

        policy.GetVacationBonusRate().Should().Be(0.25m);
        policy.RequiresDualApproval().Should().BeFalse();
        policy.CalculateHolidayOvertimeMultiplier().Should().Be(2.0m);
    }

    [Fact]
    public void StrictProfileVacationIncidentPolicy_ShouldGrant_Superior_Benefits()
    {

        var policy = new StrictProfileVacationIncidentPolicy();

        policy.CalculateEarnedVacationDays(1).Should().Be(14);
        policy.CalculateEarnedVacationDays(2).Should().Be(16);
        policy.CalculateEarnedVacationDays(3).Should().Be(18);
        policy.CalculateEarnedVacationDays(5).Should().Be(22);

        policy.GetVacationBonusRate().Should().Be(0.50m);
        policy.RequiresDualApproval().Should().BeTrue();
        policy.CalculateHolidayOvertimeMultiplier().Should().Be(2.5m);
    }

    [Fact]
    public async Task CalculateOrUpdateBalanceAsync_ShouldCalculateEarnedDaysAndBonusCorrectly()
    {

        var request = new CreateOrUpdateVacationLeaveBalanceRequest(
            CompanyId: 1,
            EmployeeId: 101,
            EmployeeNumber: "EMP-101",
            EmployeeFullName: "Juan Pérez García",
            JobPosition: "Operador Tracto",
            HireDate: DateTime.UtcNow.AddYears(-3),
            SeniorityYears: 3,
            DailySalary: 600.00m
        );

        var result = await _service.CalculateOrUpdateBalanceAsync(request, "TEST_USER");

        result.IsSuccess.Should().BeTrue();
        var balance = result.Value;
        balance.TotalEarnedDays.Should().Be(16); 
        balance.VacationBonusRate.Should().Be(0.25m);
        balance.VacationBonusAmount.Should().Be(2400.00m); 
        balance.RemainingDaysBalance.Should().Be(16);
    }

    [Fact]
    public async Task CreateVacationRequestAsync_ShouldSucceed_AndReduce_RemainingDays()
    {

        await _service.CalculateOrUpdateBalanceAsync(new CreateOrUpdateVacationLeaveBalanceRequest(
            CompanyId: 1,
            EmployeeId: 101,
            EmployeeNumber: "EMP-101",
            EmployeeFullName: "Juan Pérez García",
            JobPosition: "Operador",
            HireDate: DateTime.UtcNow.AddYears(-2),
            SeniorityYears: 2,
            DailySalary: 500.00m
        ), "TEST_USER");

        var reqDto = new CreateVacationLeaveRequestDto(
            CompanyId: 1,
            EmployeeId: 101,
            EmployeeNumber: "EMP-101",
            EmployeeFullName: "Juan Pérez García",
            EmployeePosition: "Operador",
            StartDate: DateTime.UtcNow.AddDays(10),
            EndDate: DateTime.UtcNow.AddDays(15),
            ReturnToWorkDate: DateTime.UtcNow.AddDays(16),
            RequestedDays: 6,
            IncludeVacationBonusPayment: true,
            Notes: "Primer periodo vacacional"
        );

        var result = await _service.CreateVacationRequestAsync(reqDto, "TEST_USER");

        result.IsSuccess.Should().BeTrue();
        var created = result.Value;
        created.Folio.Should().StartWith("VAC-");
        created.RequestedDays.Should().Be(6);
        created.DigitalSignatureHash.Should().NotBeNullOrEmpty();
        created.VacationBonusPaymentAmount.Should().Be(750.00m); 

        var balance = (await _service.GetBalanceByEmployeeIdAsync(101, 1)).Value;
        balance.DaysPending.Should().Be(6);
        balance.RemainingDaysBalance.Should().Be(8); 
    }

    [Fact]
    public async Task CreateVacationRequestAsync_ShouldFail_WhenRequestedDays_Exceed_AvailableBalance()
    {

        await _service.CalculateOrUpdateBalanceAsync(new CreateOrUpdateVacationLeaveBalanceRequest(
            CompanyId: 1,
            EmployeeId: 102,
            EmployeeNumber: "EMP-102",
            EmployeeFullName: "Carlos Gómez",
            JobPosition: "Mecánico",
            HireDate: DateTime.UtcNow.AddYears(-1),
            SeniorityYears: 1,
            DailySalary: 400.00m
        ), "TEST_USER");

        var reqDto = new CreateVacationLeaveRequestDto(
            CompanyId: 1,
            EmployeeId: 102,
            EmployeeNumber: "EMP-102",
            EmployeeFullName: "Carlos Gómez",
            EmployeePosition: "Mecánico",
            StartDate: DateTime.UtcNow.AddDays(10),
            EndDate: DateTime.UtcNow.AddDays(25),
            ReturnToWorkDate: DateTime.UtcNow.AddDays(26),
            RequestedDays: 16, 
            IncludeVacationBonusPayment: false,
            Notes: "Exceso de días"
        );

        var result = await _service.CreateVacationRequestAsync(reqDto, "TEST_USER");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("exceden el saldo vacacional disponible");
    }

    [Fact]
    public async Task ApproveVacationRequest_WithJefe_InDefaultPolicy_ShouldApproveDirectly()
    {

        await _service.CalculateOrUpdateBalanceAsync(new CreateOrUpdateVacationLeaveBalanceRequest(
            1, 103, "EMP-103", "Pedro Ramírez", "Operador", DateTime.UtcNow.AddYears(-2), 2, 500m
        ), "TEST_USER");

        var created = (await _service.CreateVacationRequestAsync(new CreateVacationLeaveRequestDto(
            1, 103, "EMP-103", "Pedro Ramírez", "Operador",
            DateTime.UtcNow.AddDays(5), DateTime.UtcNow.AddDays(9), DateTime.UtcNow.AddDays(10), 5, false, null
        ), "TEST_USER")).Value;

        var approveResult = await _service.ApproveVacationRequestAsync(new ApproveVacationLeaveRequestDto(
            RequestId: created.Id,
            CompanyId: 1,
            ApproverRole: "JEFE",
            ApproverId: 10,
            ApproverName: "Ing. Ramiro Garza"
        ), "TEST_USER");

        approveResult.IsSuccess.Should().BeTrue();
        approveResult.Value.Status.Should().Be(VacationLeaveStatus.AprobadoRH);

        var balance = (await _service.GetBalanceByEmployeeIdAsync(103, 1)).Value;
        balance.DaysTaken.Should().Be(5);
        balance.DaysPending.Should().Be(0);
    }

    [Fact]
    public async Task ApproveVacationRequest_InSpecializedPolicy_ShouldRequireDualApproval()
    {

        await _service.CalculateOrUpdateBalanceAsync(new CreateOrUpdateVacationLeaveBalanceRequest(
            2, 201, "EMP-201", "Miguel Sánchez", "Operador FAST", DateTime.UtcNow.AddYears(-2), 2, 800m
        ), "TEST_USER");

        var created = (await _service.CreateVacationRequestAsync(new CreateVacationLeaveRequestDto(
            2, 201, "EMP-201", "Miguel Sánchez", "Operador FAST",
            DateTime.UtcNow.AddDays(10), DateTime.UtcNow.AddDays(15), DateTime.UtcNow.AddDays(16), 6, true, null
        ), "TEST_USER")).Value;

        var jefeApprove = await _service.ApproveVacationRequestAsync(new ApproveVacationLeaveRequestDto(
            created.Id, 2, "JEFE", 15, "Supervisor Patio"
        ), "TEST_USER");

        jefeApprove.IsSuccess.Should().BeTrue();
        jefeApprove.Value.Status.Should().Be(VacationLeaveStatus.AprobadoJefe);

        var rhApprove = await _service.ApproveVacationRequestAsync(new ApproveVacationLeaveRequestDto(
            created.Id, 2, "RH", 5, "Gerente RH"
        ), "TEST_USER");

        rhApprove.IsSuccess.Should().BeTrue();
        rhApprove.Value.Status.Should().Be(VacationLeaveStatus.AprobadoRH);
    }

    [Fact]
    public async Task RejectVacationRequest_ShouldRestore_RemainingDaysBalance()
    {

        await _service.CalculateOrUpdateBalanceAsync(new CreateOrUpdateVacationLeaveBalanceRequest(
            1, 104, "EMP-104", "Sofía Morales", "Despachadora", DateTime.UtcNow.AddYears(-1), 1, 450m
        ), "TEST_USER");

        var created = (await _service.CreateVacationRequestAsync(new CreateVacationLeaveRequestDto(
            1, 104, "EMP-104", "Sofía Morales", "Despachadora",
            DateTime.UtcNow.AddDays(5), DateTime.UtcNow.AddDays(8), DateTime.UtcNow.AddDays(9), 4, false, null
        ), "TEST_USER")).Value;

        var rejectResult = await _service.RejectVacationRequestAsync(new RejectVacationLeaveRequestDto(
            created.Id, 1, 10, "Ing. Garza", "Operación alta carga esa semana"
        ), "TEST_USER");

        rejectResult.IsSuccess.Should().BeTrue();
        rejectResult.Value.Status.Should().Be(VacationLeaveStatus.Rechazado);
        rejectResult.Value.RejectionReason.Should().Be("Operación alta carga esa semana");

        var balance = (await _service.GetBalanceByEmployeeIdAsync(104, 1)).Value;
        balance.DaysPending.Should().Be(0);
        balance.RemainingDaysBalance.Should().Be(12); 
    }

    [Fact]
    public async Task CreateSettlementAsync_ShouldCalculate_Compensation_And_Bonus()
    {

        var settlementReq = new CreateVacationNonTakenSettlementRequest(
            CompanyId: 1,
            EmployeeId: 105,
            EmployeeNumber: "EMP-105",
            EmployeeFullName: "Mario Castillo",
            DaysSettledCount: 10,
            DailySalaryRate: 500.00m,
            Reason: "Baja voluntaria",
            Notes: "Liquidación por finiquito"
        );

        var result = await _service.CreateSettlementAsync(settlementReq, "TEST_USER");

        result.IsSuccess.Should().BeTrue();
        var settlement = result.Value;
        settlement.TotalCompensationAmount.Should().Be(5000.00m); 
        settlement.VacationBonusCompensationAmount.Should().Be(1250.00m); 
        settlement.GrandTotalSettlement.Should().Be(6250.00m); 
        settlement.SettlementFolio.Should().StartWith("VNT-");
    }

    [Fact]
    public async Task OfficialHoliday_And_WorkIncident_Flow_ShouldWorkProperly()
    {

        var typeResult = await _service.CreateIncidentTypeAsync(new CreateWorkIncidentTypeRequest(
            CompanyId: 1,
            Code: "PERM-TEST",
            Name: "Permiso de Examen",
            Description: "Permiso escolar",
            Category: IncidentCategory.PermisoConGoce,
            AffectsPayrollAttendance: false,
            RequiresJustificationFile: true
        ), "TEST_USER");

        typeResult.IsSuccess.Should().BeTrue();

        var incResult = await _service.CreateIncidentAsync(new CreateEmployeeWorkIncidentRequest(
            CompanyId: 1,
            EmployeeId: 106,
            EmployeeNumber: "EMP-106",
            EmployeeFullName: "Luis Ochoa",
            EmployeePosition: "Operador",
            IncidentTypeId: typeResult.Value.Id,
            IncidentDate: DateTime.UtcNow.Date,
            IncidentEndDate: null,
            DaysCount: 1,
            SupervisorNotes: "Presenta justificante universitario",
            JustificationEvidenceUrl: "https://docs.vortex.mx/evidencias/examen.pdf"
        ), "TEST_USER");

        incResult.IsSuccess.Should().BeTrue();
        incResult.Value.Folio.Should().StartWith("INC-");
        incResult.Value.Status.Should().Be(IncidentStatus.Registrada);

        var approveInc = await _service.ApproveIncidentAsync(new ApproveEmployeeWorkIncidentRequest(
            incResult.Value.Id, 1, "Lic. Patricia Mendoza"
        ), "TEST_USER");

        approveInc.IsSuccess.Should().BeTrue();
        approveInc.Value.Status.Should().Be(IncidentStatus.Aprobada);

        var holidayResult = await _service.CreateHolidayAsync(new CreateOfficialHolidayRequest(
            CompanyId: 1,
            FiscalYear: 2026,
            HolidayDate: new DateTime(2026, 5, 1),
            Name: "Día del Trabajo",
            Description: "Art. 74 Fracc. IV",
            IsMandatoryLftArt74: true,
            IsContractualUnionDay: false,
            OvertimePremiumMultiplier: 2.0m
        ), "TEST_USER");

        holidayResult.IsSuccess.Should().BeTrue();
        holidayResult.Value.OvertimePremiumMultiplier.Should().Be(2.0m);
    }
}
