using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public class DriverSettlementPayrollTests
{
    private readonly VortexDbContext _context;
    private readonly DriverSettlementPayrollService _service;
    private readonly IDriverSettlementPayrollPolicy _defaultPolicy;
    private readonly IDriverSettlementPayrollPolicy _specializedPolicy;

    public DriverSettlementPayrollTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"DriverSettlementPayrollTestDb_{Guid.NewGuid()}")
            .Options;

        _context = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultDriverSettlementPayrollPolicy>();
        services.AddTransient<StrictProfileDriverSettlementPayrollPolicy>();
        var serviceProvider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();

        var policyProvider = new TenantPolicyProvider(serviceProvider);
        _defaultPolicy = new DefaultDriverSettlementPayrollPolicy();
        _specializedPolicy = new StrictProfileDriverSettlementPayrollPolicy();

        _service = new DriverSettlementPayrollService(
            _context,
            policyProvider,
            new CreateDriverPayrollSettlementDtoValidator(),
            new AuthorizeDriverPayrollSettlementDtoValidator(),
            new RevokeDriverPayrollSettlementDtoValidator(),
            new CancelDriverPayrollSettlementDtoValidator(),
            new AddSettlementBonusDtoValidator(),
            new AddSettlementExpenseDtoValidator(),
            new AuditSettlementDocumentDtoValidator(),
            new GenerateBankBatchDtoValidator()
        );
    }

    [Fact]
    public async Task CreateSettlement_WithValidData_ReturnsSuccessWithCalculatedAmounts()
    {
        var dto = new CreateDriverPayrollSettlementDto(
            CompanyId: 1,
            PeriodNumber: 42,
            PeriodStartDateUtc: DateTime.UtcNow.AddDays(-7),
            PeriodEndDateUtc: DateTime.UtcNow.AddDays(-1),
            DriverEmployeeId: 1,
            DriverFullName: "Juan Pérez",
            DriverRfc: "PERJ800101",
            TractorUnitCode: "TR-101",
            TripsCount: 2,
            TotalLoadedKm: 1400m,
            TotalEmptyKm: 200m,
            InitialOdometer: 100000m,
            FinalOdometer: 101600m,
            ActualDieselLiters: 600m,
            ExpectedDieselLiters: 650m,
            TargetYieldKmPerLiter: 2.45m,
            FreightTotalBilled: 75000m,
            TripBaseSalary: 4000m,
            MileageCommissions: 4500m,
            AdvanceAmortizations: 2500m,
            DieselExcessDeductions: 0m,
            TollDiscrepancyDeductions: 0m,
            YardAndDamageDeductions: 0m,
            PersonalLoanDeductions: 500m,
            SavingsFundDeductions: 250m,
            TaxWithholdings: 900m,
            Notes: "Liquidación regular"
        );

        var result = await _service.CreateSettlementAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.SettlementFolio.Should().StartWith("LIQ-");
        result.Value.TotalDistanceKm.Should().Be(1600m);
        result.Value.Status.Should().Be(DriverPayrollSettlementStatus.Calculated);
        result.Value.TotalPerceptions.Should().BeGreaterThan(0);
        result.Value.TotalDeductions.Should().Be(4150m);
        result.Value.NetPayableAmount.Should().Be(result.Value.TotalPerceptions - 4150m);
    }

    [Fact]
    public async Task CreateSettlement_InvalidOdometer_ReturnsValidationError()
    {
        var dto = new CreateDriverPayrollSettlementDto(
            CompanyId: 1,
            PeriodNumber: 42,
            PeriodStartDateUtc: DateTime.UtcNow.AddDays(-7),
            PeriodEndDateUtc: DateTime.UtcNow.AddDays(-1),
            DriverEmployeeId: 1,
            DriverFullName: "Juan Pérez",
            DriverRfc: "PERJ800101",
            TractorUnitCode: "TR-101",
            TripsCount: 1,
            TotalLoadedKm: 500m,
            TotalEmptyKm: 50m,
            InitialOdometer: 100000m,
            FinalOdometer: 99000m,
            ActualDieselLiters: 200m,
            ExpectedDieselLiters: 200m,
            TargetYieldKmPerLiter: 2.50m,
            FreightTotalBilled: 30000m,
            TripBaseSalary: 3000m,
            MileageCommissions: 1500m,
            AdvanceAmortizations: 1000m,
            DieselExcessDeductions: 0m,
            TollDiscrepancyDeductions: 0m,
            YardAndDamageDeductions: 0m,
            PersonalLoanDeductions: 0m,
            SavingsFundDeductions: 0m,
            TaxWithholdings: 400m,
            Notes: "Prueba odómetro inválido"
        );

        var result = await _service.CreateSettlementAsync(dto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("odómetro");
    }

    [Fact]
    public async Task AuthorizeSettlement_WhenValid_SetsStatusToAuthorized()
    {
        var settlement = new DriverPayrollSettlement
        {
            CompanyId = 1,
            SettlementFolio = "LIQ-2026-TEST01",
            DriverEmployeeId = 1,
            DriverFullName = "Juan Pérez",
            TractorUnitCode = "TR-101",
            TotalPerceptions = 10000m,
            TotalDeductions = 3000m,
            NetPayableAmount = 7000m,
            Status = DriverPayrollSettlementStatus.Calculated
        };
        _context.DriverPayrollSettlements.Add(settlement);
        await _context.SaveChangesAsync();

        var authDto = new AuthorizeDriverPayrollSettlementDto(settlement.Id, "SUPERVISOR_LIQ", false, "Todo en regla");
        var result = await _service.AuthorizeSettlementAsync(authDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(DriverPayrollSettlementStatus.Authorized);
        result.Value.AuthorizedByUser.Should().Be("SUPERVISOR_LIQ");
    }

    [Fact]
    public async Task AuthorizeSettlement_Company2_WhenPodMissing_FailsDueToPolicy()
    {
        var settlement = new DriverPayrollSettlement
        {
            CompanyId = 2,
            SettlementFolio = "LIQ-2026-TEST02",
            DriverEmployeeId = 2,
            DriverFullName = "Roberto Treviño",
            TractorUnitCode = "TR-102",
            TotalPerceptions = 8000m,
            TotalDeductions = 1500m,
            NetPayableAmount = 6500m,
            Status = DriverPayrollSettlementStatus.Calculated
        };
        settlement.DocumentAudits.Add(new DriverSettlementDocumentAudit
        {
            CompanyId = 2,
            TripFolio = "VIAJE-2026-00402",
            DocumentType = "POD_FIRMADO_CLIENTE",
            IsPhysicallyReceived = false,
            IsApprovedForSettlement = false
        });

        _context.DriverPayrollSettlements.Add(settlement);
        await _context.SaveChangesAsync();

        var authDto = new AuthorizeDriverPayrollSettlementDto(settlement.Id, "SUPERVISOR_E2", false, "Autorizar");
        var result = await _service.AuthorizeSettlementAsync(authDto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("acuse de recibo (POD)");
    }
}
