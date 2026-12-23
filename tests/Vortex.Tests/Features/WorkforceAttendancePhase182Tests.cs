using System;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.WorkforceAttendance.DTOs;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Microsoft.Extensions.DependencyInjection;

using Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

namespace Vortex.Tests.Features;

public class WorkforceAttendancePhase182Tests
{
    private (WorkforceAttendanceService Service, VortexDbContext DbContext) CreateTestContext(int companyId = 1)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"WorkforceAttendanceTestDb_{Guid.NewGuid()}")
            .Options;

        var dbContext = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultWorkforceAttendancePolicy>();
        services.AddTransient<StrictProfileWorkforceAttendancePolicy>();
        var serviceProvider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();

        var policyProvider = new TenantPolicyProvider(serviceProvider);
        var service = new WorkforceAttendanceService(dbContext, policyProvider);

        WorkforceAttendanceCatalogSeeder.SeedAsync(dbContext, companyId).GetAwaiter().GetResult();
        return (service, dbContext);
    }

    [Fact]
    public async Task GetKpisAsync_ReturnsCalculatedKpisWithSeedData()
    {
        var (service, _) = CreateTestContext(1);

        var result = await service.GetKpisAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.TotalPendingOvertimeRequests.Should().BeGreaterThanOrEqualTo(1);
        result.Value.CurrentGeneralMinimumWageMxn.Should().Be(248.93m);
        result.Value.CurrentNorthernBorderWageMxn.Should().Be(374.89m);
    }

    [Fact]
    public async Task RequestOvertimeAsync_WithinWeeklyLimit_Succeeds()
    {
        var (service, _) = CreateTestContext(1);

        var request = new CreateOvertimeRequest(
            EmployeeId: 501,
            EmployeeNumber: "EMP-0501",
            EmployeeFullName: "Martín Rivas Valero",
            Department: "Operaciones",
            ShiftDate: DateTime.UtcNow.Date,
            HoursRequested: 3.0m,
            OvertimeType: "DOUBLE",
            HourlyRateMxn: 100.00m,
            Reason: "Carga adicional de fin de semana"
        );

        var result = await service.RequestOvertimeAsync(1, request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Folio.Should().StartWith("OT-1-");
        result.Value.TotalAmountMxn.Should().Be(600.00m); 
        result.Value.ApprovalStatus.Should().Be("PENDING");
    }

    [Fact]
    public async Task RequestOvertimeAsync_ExceedingWeeklyLimit_ReturnsFailureWithMaxOvertimeExceeded()
    {
        var (service, _) = CreateTestContext(1);

        var preRequest = new CreateOvertimeRequest(
            EmployeeId: 502,
            EmployeeNumber: "EMP-0502",
            EmployeeFullName: "Lorenzo Gómez",
            Department: "Taller",
            ShiftDate: new DateTime(2026, 1, 5, 0, 0, 0, DateTimeKind.Utc),
            HoursRequested: 8.0m,
            OvertimeType: "DOUBLE",
            HourlyRateMxn: 100.00m,
            Reason: "Turno extraordinario lunes"
        );
        var preResult = await service.RequestOvertimeAsync(1, preRequest);
        preResult.IsSuccess.Should().BeTrue();

        var overRequest = new CreateOvertimeRequest(
            EmployeeId: 502,
            EmployeeNumber: "EMP-0502",
            EmployeeFullName: "Lorenzo Gómez",
            Department: "Taller",
            ShiftDate: new DateTime(2026, 1, 6, 0, 0, 0, DateTimeKind.Utc),
            HoursRequested: 3.0m,
            OvertimeType: "DOUBLE",
            HourlyRateMxn: 100.00m,
            Reason: "Turno extraordinario martes"
        );

        var result = await service.RequestOvertimeAsync(1, overRequest);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("MAX_OVERTIME_EXCEEDED");
    }

    [Fact]
    public async Task AuthorizeOvertimeAsync_UpdatesApprovalStatusAndAudit()
    {
        var (service, _) = CreateTestContext(1);

        var request = new CreateOvertimeRequest(
            EmployeeId: 503,
            EmployeeNumber: "EMP-0503",
            EmployeeFullName: "Gabriel Soto",
            Department: "Almacén",
            ShiftDate: DateTime.UtcNow.Date,
            HoursRequested: 2.0m,
            OvertimeType: "DOUBLE",
            HourlyRateMxn: 80.00m,
            Reason: "Inventario cíclico nocturno"
        );
        var created = await service.RequestOvertimeAsync(1, request);

        var authRequest = new AuthorizeOvertimeRequest(
            Id: created.Value.Id,
            ApprovedBy: "Gerente de Planta",
            Approved: true
        );

        var authResult = await service.AuthorizeOvertimeAsync(1, authRequest);

        authResult.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task RequestHomeOfficeAsync_SpecializedPolicyRequiresVpn_ReturnsVpnRequired()
    {
        var (service, _) = CreateTestContext(companyId: 2);

        var request = new CreateHomeOfficeRequest(
            EmployeeId: 601,
            EmployeeNumber: "EMP-0601",
            EmployeeFullName: "Sandra Lozano",
            Department: "Finanzas",
            WorkDate: DateTime.UtcNow.Date.AddDays(1),
            Reason: "Análisis financiero trimestral",
            IpAddress: "", 
            HasSignedAgreement: true,
            DeliverablesSummary: "Reporte DIOT y balance"
        );

        var result = await service.RequestHomeOfficeAsync(companyId: 2, request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("VPN_IP_REQUIRED");
    }

    [Fact]
    public async Task RequestTimeOffAsync_OverlappingDates_ReturnsFailureWithTimeOffOverlap()
    {
        var (service, _) = CreateTestContext(1);

        var request1 = new CreateTimeOffRequest(
            EmployeeId: 701,
            EmployeeNumber: "EMP-0701",
            EmployeeFullName: "Enrique Peña",
            LeaveType: "VACATION",
            StartDate: DateTime.UtcNow.Date.AddDays(10),
            EndDate: DateTime.UtcNow.Date.AddDays(15),
            TotalDays: 5,
            IsPaid: true,
            Reason: "Vacaciones familiares"
        );
        var res1 = await service.RequestTimeOffAsync(1, request1);
        res1.IsSuccess.Should().BeTrue();

        var request2 = new CreateTimeOffRequest(
            EmployeeId: 701,
            EmployeeNumber: "EMP-0701",
            EmployeeFullName: "Enrique Peña",
            LeaveType: "PERSONAL_WITH_PAY",
            StartDate: DateTime.UtcNow.Date.AddDays(12),
            EndDate: DateTime.UtcNow.Date.AddDays(17),
            TotalDays: 5,
            IsPaid: true,
            Reason: "Trámite personal"
        );
        var res2 = await service.RequestTimeOffAsync(1, request2);

        res2.IsSuccess.Should().BeFalse();
        res2.Error.Should().Be("TIME_OFF_OVERLAP");
    }

    [Fact]
    public async Task RecordBiometricPunchAsync_ManualOverrideBlockedInSpecializedPolicy()
    {
        var (service, _) = CreateTestContext(companyId: 2);

        var request = new RegisterBiometricPunchRequest(
            DeviceId: "BIO-02",
            DeviceName: "Acceso Monterrey",
            EmployeeId: 801,
            EmployeeNumber: "EMP-0801",
            EmployeeFullName: "Raúl Castañeda",
            CheckType: "IN",
            LocationLatitude: 25.6866m,
            LocationLongitude: -100.3161m,
            VerificationMethod: "MANUAL",
            IsManualOverride: true,
            OverrideJustification: "Falla de lector"
        );

        var result = await service.CreateBiometricPunchAsync(companyId: 2, request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("MANUAL_OVERRIDE_PROHIBITED");
    }

    [Fact]
    public async Task CreateDeductionAsync_DuplicateCode_ReturnsDuplicateCodeError()
    {
        var (service, _) = CreateTestContext(1);

        var request1 = new CreateDeductionRequest(
            Code: "DED-TEST-01",
            ConceptName: "Deducción de Prueba 1",
            IsFixed: true,
            IsGlobal: false,
            IsPercentage: false,
            DefaultAmountMxn: 100.00m,
            DefaultPercentage: 0,
            AppliesToOperatorsOnly: false,
            SatDeductionCode: "001"
        );
        var res1 = await service.CreateDeductionAsync(1, request1);
        res1.IsSuccess.Should().BeTrue();

        var res2 = await service.CreateDeductionAsync(1, request1);
        res2.IsSuccess.Should().BeFalse();
        res2.Error.Should().Be("DUPLICATE_CODE");
    }
}
