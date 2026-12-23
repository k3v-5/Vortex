using System;
using System.Collections.Generic;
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

public class DriverSettlementPayrollWorkflowTests
{
    private readonly VortexDbContext _context;
    private readonly DriverSettlementPayrollService _service;
    private readonly IDriverSettlementPayrollPolicy _defaultPolicy;
    private readonly IDriverSettlementPayrollPolicy _specializedPolicy;

    public DriverSettlementPayrollWorkflowTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"DriverSettlementPayrollWorkflowTestDb_{Guid.NewGuid()}")
            .Options;

        _context = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultDriverSettlementPayrollPolicy>();
        services.AddTransient<StrictProfileDriverSettlementPayrollPolicy>();
        var serviceProvider = services.BuildServiceProvider();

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
    public async Task RevokeSettlement_WhenAuthorized_SetsStatusToUnderReview()
    {
        var settlement = new DriverPayrollSettlement
        {
            CompanyId = 1,
            SettlementFolio = "LIQ-2026-TEST03",
            DriverEmployeeId = 1,
            DriverFullName = "Juan Pérez",
            TractorUnitCode = "TR-101",
            TotalPerceptions = 10000m,
            TotalDeductions = 2000m,
            NetPayableAmount = 8000m,
            Status = DriverPayrollSettlementStatus.Authorized,
            AuthorizedByUser = "JEFE_LIQ"
        };
        _context.DriverPayrollSettlements.Add(settlement);
        await _context.SaveChangesAsync();

        var revokeDto = new RevokeDriverPayrollSettlementDto(settlement.Id, "AUDITOR_CONTRALORIA", "Aclaración de flete");
        var result = await _service.RevokeSettlementAsync(revokeDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(DriverPayrollSettlementStatus.UnderReview);
        result.Value.RevocationReason.Should().Be("Aclaración de flete");
        result.Value.AuthorizedByUser.Should().BeNull();
    }

    [Fact]
    public async Task CancelSettlement_WhenCalculated_SetsStatusToCancelled()
    {
        var settlement = new DriverPayrollSettlement
        {
            CompanyId = 1,
            SettlementFolio = "LIQ-2026-TEST04",
            DriverEmployeeId = 1,
            DriverFullName = "Juan Pérez",
            TractorUnitCode = "TR-101",
            TotalPerceptions = 5000m,
            TotalDeductions = 1000m,
            NetPayableAmount = 4000m,
            Status = DriverPayrollSettlementStatus.Calculated
        };
        _context.DriverPayrollSettlements.Add(settlement);
        await _context.SaveChangesAsync();

        var cancelDto = new CancelDriverPayrollSettlementDto(settlement.Id, "ADMIN_OPERATIVO", "Error en selección de viaje");
        var result = await _service.CancelSettlementAsync(cancelDto);

        result.IsSuccess.Should().BeTrue();
        var reloaded = await _context.DriverPayrollSettlements.FindAsync(settlement.Id);
        reloaded!.Status.Should().Be(DriverPayrollSettlementStatus.Cancelled);
    }

    [Fact]
    public async Task AddBonus_IncreasesTotalPerceptionsAndNetPayable()
    {
        var settlement = new DriverPayrollSettlement
        {
            CompanyId = 1,
            SettlementFolio = "LIQ-2026-TEST05",
            DriverEmployeeId = 1,
            DriverFullName = "Juan Pérez",
            TractorUnitCode = "TR-101",
            TotalPerceptions = 8000m,
            TotalDeductions = 2000m,
            NetPayableAmount = 6000m,
            Status = DriverPayrollSettlementStatus.Calculated
        };
        _context.DriverPayrollSettlements.Add(settlement);
        await _context.SaveChangesAsync();

        var bonusDto = new AddSettlementBonusDto(
            CompanyId: 1,
            DriverPayrollSettlementId: settlement.Id,
            BonusType: DriverSettlementBonusType.SafetyZeroAccidentBonus,
            BonusDescription: "Bono por Cero Accidentes Trimestral",
            TargetMetricValue: 100m,
            ActualMetricValue: 100m,
            BonusAmount: 1500m,
            ApprovedByUser: "SEGURIDAD_VIAL",
            IsFiscalExempt: false,
            Notes: "Manejo defensivo acreditado"
        );

        var result = await _service.CreateBonusAsync(bonusDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.BonusAmount.Should().Be(1500m);

        var reloaded = await _context.DriverPayrollSettlements.FindAsync(settlement.Id);
        reloaded!.TotalPerceptions.Should().Be(9500m);
        reloaded.PerformanceBonuses.Should().Be(1500m);
        reloaded.NetPayableAmount.Should().Be(7500m);
    }

    [Fact]
    public async Task AddExpense_Reimbursable_IncreasesNetPayable()
    {
        var settlement = new DriverPayrollSettlement
        {
            CompanyId = 1,
            SettlementFolio = "LIQ-2026-TEST06",
            DriverEmployeeId = 1,
            DriverFullName = "Juan Pérez",
            TractorUnitCode = "TR-101",
            TotalPerceptions = 8000m,
            TotalDeductions = 2000m,
            NetPayableAmount = 6000m,
            Status = DriverPayrollSettlementStatus.Calculated
        };
        _context.DriverPayrollSettlements.Add(settlement);
        await _context.SaveChangesAsync();

        var expDto = new AddSettlementExpenseDto(
            CompanyId: 1,
            DriverPayrollSettlementId: settlement.Id,
            ExpenseCategory: DriverSettlementExpenseCategory.ScaleWeighing,
            TicketInvoiceNumber: "TCK-BASC-001",
            StationOrVendorName: "Báscula San Roberto",
            ExpenseAmount: 400m,
            IsReimbursable: true,
            VoucherFolio: "VMN-001",
            ApprovedByUser: "AUDITOR_GASTOS",
            Justification: "Pesaje obligatorio SCT"
        );

        var result = await _service.CreateExpenseAsync(expDto);

        result.IsSuccess.Should().BeTrue();
        var reloaded = await _context.DriverPayrollSettlements.FindAsync(settlement.Id);
        reloaded!.ExtraordinaryReimbursements.Should().Be(400m);
        reloaded.NetPayableAmount.Should().Be(6400m);
    }

    [Fact]
    public async Task GenerateBankBatch_WithAuthorizedSettlements_GeneratesBatchAndMarksDisbursed()
    {
        var s1 = new DriverPayrollSettlement
        {
            CompanyId = 1,
            SettlementFolio = "LIQ-2026-TEST07",
            DriverEmployeeId = 1,
            DriverFullName = "Juan Pérez",
            TractorUnitCode = "TR-101",
            TotalPerceptions = 10000m,
            TotalDeductions = 3000m,
            NetPayableAmount = 7000m,
            Status = DriverPayrollSettlementStatus.Authorized
        };
        var s2 = new DriverPayrollSettlement
        {
            CompanyId = 1,
            SettlementFolio = "LIQ-2026-TEST08",
            DriverEmployeeId = 2,
            DriverFullName = "Pedro Ramos",
            TractorUnitCode = "TR-102",
            TotalPerceptions = 12000m,
            TotalDeductions = 4000m,
            NetPayableAmount = 8000m,
            Status = DriverPayrollSettlementStatus.Authorized
        };

        _context.DriverPayrollSettlements.AddRange(s1, s2);
        await _context.SaveChangesAsync();

        var batchDto = new GenerateBankBatchDto(
            CompanyId: 1,
            BankCode: DriverSettlementBankCode.Banorte,
            SourceAccount: "0192837465",
            SettlementIds: new List<int> { s1.Id, s2.Id },
            DispersedByUser: "TESORERIA_CENTRAL"
        );

        var result = await _service.GenerateBankBatchAsync(batchDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.SettlementsCount.Should().Be(2);
        result.Value.TotalAmountDisbursed.Should().Be(15000m);
        result.Value.BatchFolio.Should().StartWith("SPEI-");

        var reloaded1 = await _context.DriverPayrollSettlements.FindAsync(s1.Id);
        reloaded1!.Status.Should().Be(DriverPayrollSettlementStatus.DisbursedSpei);
        reloaded1.BankLayoutToken.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void CalculateDieselPerformanceBonus_CalculatesCorrectlyPerCompanyPolicy()
    {
        var bonusE1 = _defaultPolicy.CalculateDieselPerformanceBonus(2.50m, 2.30m, 500m, 24.50m);
        bonusE1.Should().BeGreaterThan(0);

        var noBonus = _defaultPolicy.CalculateDieselPerformanceBonus(2.10m, 2.30m, 500m, 24.50m);
        noBonus.Should().Be(0.0m);

        var bonusE2 = _specializedPolicy.CalculateDieselPerformanceBonus(2.60m, 2.40m, 500m, 24.50m);
        bonusE2.Should().BeGreaterThan(0);
    }
}
