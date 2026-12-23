using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Contracts;
using Vortex.Application.Dtos;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

using Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

namespace Vortex.Tests.Features;

public class SeveranceSettlementsPhase120Tests
{
    private readonly VortexDbContext _dbContext;
    private readonly ISeveranceSettlementPolicy _tcuPolicy;
    private readonly ISeveranceSettlementPolicy _rloPolicy;

    public SeveranceSettlementsPhase120Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"SeverancePhase120Db_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);
        Vortex.Tests.Helpers.TenantTestRuleHelper.SeedStrictProfile(_dbContext, 2);
        SeveranceSettlementCatalogSeeder.SeedAsync(_dbContext, 1).GetAwaiter().GetResult();
        SeveranceSettlementCatalogSeeder.SeedAsync(_dbContext, 2).GetAwaiter().GetResult();
        _tcuPolicy = new SeveranceSettlementDefaultPolicy();
        _rloPolicy = new SeveranceSettlementSpecializedPolicy();
    }

    private SeveranceSettlementService CreateService()
    {
        var policies = new ISeveranceSettlementPolicy[] { _tcuPolicy, _rloPolicy };
        return new SeveranceSettlementService(_dbContext, policies);
    }

    [Fact]
    public async Task GetTerminationCauses_ReturnsDefaultSeededCauses()
    {

        var service = CreateService();

        var causes = await service.GetTerminationCausesAsync(1);

        causes.Should().NotBeNull();
        causes.Count.Should().BeGreaterThanOrEqualTo(4);
        causes.Should().Contain(c => c.Code == "REN_VOL" && c.RequiresSeveranceIndemnity == false);
        causes.Should().Contain(c => c.Code == "DESP_INJ" && c.RequiresSeveranceIndemnity == true);
    }

    [Fact]
    public async Task CreateTerminationRequest_And_Authorize_FullWorkflow()
    {

        var service = CreateService();
        var causes = await service.GetTerminationCausesAsync(1);
        var cause = causes.First(c => c.Code == "DESP_INJ");

        var createReq = new CreateEmployeeTerminationRequest(
            EmployeeId: 99,
            EmployeeCode: "TRAB-099",
            EmployeeFullName: "Roberto Martínez Morales",
            DepartmentName: "Operaciones",
            PositionTitle: "Operador Foráneo",
            HireDate: new DateTime(2021, 6, 1),
            TerminationDate: new DateTime(2026, 10, 15),
            TerminationCauseId: cause.Id,
            ResignationLetterProof: "ACTA-ADMIN-2026-099.pdf",
            AssetsReturned: true,
            AssetsChecklistNotes: "Entregó llave maestra de unidad T-504, tarjeta de combustible y tablet"
        );

        var created = await service.CreateTerminationRequestAsync(1, createReq);

        created.Should().NotBeNull();
        created.Status.Should().Be("PendingSettlement");
        created.EmployeeCode.Should().Be("TRAB-099");
        created.AssetsReturned.Should().BeTrue();

        var authReq = new AuthorizeEmployeeTerminationRequest(
            RequestId: created.Id,
            ApprovalType: "HR",
            ApprovedBy: "Lic. Claudia Morales (RRHH)",
            Comments: "Baja autorizada conforme a LFT y presupuesto aprobado"
        );
        var authorized = await service.AuthorizeTerminationRequestAsync(1, authReq);

        authorized.Should().NotBeNull();
        authorized.HrApprovalStatus.Should().Be("Approved");
        authorized.HrApprovedBy.Should().Be("Lic. Claudia Morales (RRHH)");
        authorized.HrApprovedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task CalculateSettlement_Resignation_Standard_Policy_NoIndemnity()
    {

        var service = CreateService();
        var causes = await service.GetTerminationCausesAsync(1);
        var causeRen = causes.First(c => c.Code == "REN_VOL");

        var calcReq = new CalculateEmployeeSeveranceRequest(
            EmployeeId: 201,
            EmployeeCode: "TRAB-201",
            EmployeeFullName: "Carlos Fuentes López",
            DepartmentName: "Mantenimiento",
            PositionTitle: "Mecánico Diesel",
            HireDate: new DateTime(2023, 1, 1),
            TerminationDate: new DateTime(2026, 6, 30),
            DailySalary: 600.00m,
            IntegratedDailySalary: 680.00m,
            TerminationCauseId: causeRen.Id,
            IsFullSeveranceIndemnity: false,
            WorkedDaysInPeriod: 5.0m,
            ScheduledLoansDeduction: 500.00m,
            OtherDeductionsAmount: 0m,
            NonFiscalCompensationBonus: 0m,
            LaborConciliationRatificationFolio: null
        );

        var settlement = await service.CalculateSettlementAsync(1, calcReq);

        settlement.Should().NotBeNull();
        settlement.PendingSalaryAmount.Should().Be(3000.00m); 
        settlement.ProportionalAguinaldoAmount.Should().BeGreaterThan(0m);
        settlement.ProportionalVacationAmount.Should().BeGreaterThan(0m);
        settlement.ProportionalVacationPremiumAmount.Should().BeGreaterThan(0m);
        settlement.ConstitutionalIndemnityAmount.Should().Be(0m);
        settlement.TwentyDaysPerYearAmount.Should().Be(0m);
        settlement.SeniorityPremiumAmount.Should().Be(0m);
        settlement.NetFiscalPayable.Should().BeGreaterThan(0m);
        settlement.TotalDeductions.Should().BeGreaterThanOrEqualTo(500.00m);
    }

    [Fact]
    public async Task CalculateSettlement_FullIndemnity_Standard_Includes_Art48_Art50_And_SeniorityPremium()
    {

        var service = CreateService();
        var causes = await service.GetTerminationCausesAsync(1);
        var causeDesp = causes.First(c => c.Code == "DESP_INJ");

        var calcReq = new CalculateEmployeeSeveranceRequest(
            EmployeeId: 505,
            EmployeeCode: "TRAB-505",
            EmployeeFullName: "Alejandro Ruiz Sánchez",
            DepartmentName: "Tráfico",
            PositionTitle: "Coordinador de Logística",
            HireDate: new DateTime(2021, 1, 1),
            TerminationDate: new DateTime(2026, 1, 1), 
            DailySalary: 800.00m,
            IntegratedDailySalary: 920.00m,
            TerminationCauseId: causeDesp.Id,
            IsFullSeveranceIndemnity: true,
            WorkedDaysInPeriod: 0m,
            ScheduledLoansDeduction: 0m,
            OtherDeductionsAmount: 0m,
            NonFiscalCompensationBonus: 0m,
            LaborConciliationRatificationFolio: "CFCRL-2026-EXP-001"
        );

        var settlement = await service.CalculateSettlementAsync(1, calcReq);

        settlement.Should().NotBeNull();
        settlement.IsFullSeveranceIndemnity.Should().BeTrue();
        settlement.ConstitutionalIndemnityAmount.Should().Be(90m * 920.00m); 
        settlement.TwentyDaysPerYearAmount.Should().Be(5m * 20m * 920.00m); 

        settlement.SeniorityPremiumAmount.Should().Be(33456.00m);
        settlement.IsrSeveranceRetained.Should().BeGreaterThan(0m);
        settlement.TotalNetPayable.Should().Be(settlement.NetFiscalPayable + settlement.NetNonFiscalPayable);
    }

    [Fact]
    public async Task MultiTenant_Policy_Difference_Standard_vs_Specialized()
    {

        var service = CreateService();

        var causes = await service.GetTerminationCausesAsync(1);
        var causeDesp = causes.First(c => c.Code == "DESP_INJ");

        var baseReq = new CalculateEmployeeSeveranceRequest(
            EmployeeId: 777,
            EmployeeCode: "TRAB-777",
            EmployeeFullName: "Martín Godínez Vega",
            DepartmentName: "Operaciones",
            PositionTitle: "Operador Tráiler",
            HireDate: new DateTime(2023, 1, 1),
            TerminationDate: new DateTime(2025, 12, 31),
            DailySalary: 700.00m,
            IntegratedDailySalary: 800.00m,
            TerminationCauseId: causeDesp.Id,
            IsFullSeveranceIndemnity: true,
            WorkedDaysInPeriod: 0m,
            ScheduledLoansDeduction: 0m,
            OtherDeductionsAmount: 0m,
            NonFiscalCompensationBonus: 0m,
            LaborConciliationRatificationFolio: "CFCRL-VTX-2026-002"
        );

        var settlementTcu = await service.CalculateSettlementAsync(1, baseReq);
        var settlementRlo = await service.CalculateSettlementAsync(2, baseReq);

        _tcuPolicy.VacationPremiumPercentage.Should().Be(0.25m);
        _rloPolicy.VacationPremiumPercentage.Should().Be(0.35m);
        settlementRlo.ProportionalVacationPremiumAmount.Should().BeGreaterThan(settlementTcu.ProportionalVacationPremiumAmount);

        settlementRlo.OtherCompensationsAmount.Should().Be(3000.00m);
        settlementTcu.OtherCompensationsAmount.Should().Be(0m);
    }

    [Fact]
    public async Task AuthorizeSettlement_Requires_Valid_Hmac_And_CFCRL_When_Threshold_Exceeded()
    {

        var service = CreateService();
        var causes = await service.GetTerminationCausesAsync(2);
        var causeDesp = causes.First(c => c.Code == "DESP_INJ");

        var calcReq = new CalculateEmployeeSeveranceRequest(
            EmployeeId: 888,
            EmployeeCode: "TRAB-EXEC",
            EmployeeFullName: "Guillermo Del Toro",
            DepartmentName: "Dirección",
            PositionTitle: "Gerente Operativo",
            HireDate: new DateTime(2020, 1, 1),
            TerminationDate: new DateTime(2026, 1, 1),
            DailySalary: 1200.00m,
            IntegratedDailySalary: 1400.00m,
            TerminationCauseId: causeDesp.Id,
            IsFullSeveranceIndemnity: true,
            WorkedDaysInPeriod: 0m,
            ScheduledLoansDeduction: 0m,
            OtherDeductionsAmount: 0m,
            NonFiscalCompensationBonus: 0m,
            LaborConciliationRatificationFolio: null
        );

        var settlement = await service.CalculateSettlementAsync(2, calcReq);
        settlement.TotalNetPayable.Should().BeGreaterThan(15000.00m);

        var invalidReqNoCfcrl = new AuthorizeEmployeeSeveranceRequest(
            SettlementId: settlement.Id,
            AuthorizedBy: "Director General",
            HmacToken: "HMAC-TOKEN-VALIDO-TEST",
            LaborConciliationFolio: null
        );
        var actNoCfcrl = () => service.AuthorizeSettlementAsync(2, invalidReqNoCfcrl);
        await actNoCfcrl.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*CFCRL*");

        var validReq = new AuthorizeEmployeeSeveranceRequest(
            SettlementId: settlement.Id,
            AuthorizedBy: "Director General",
            HmacToken: "AUTH-VTX-SPEC-999",
            LaborConciliationFolio: "CFCRL-NL-2026-EXP-1102"
        );
        var authorized = await service.AuthorizeSettlementAsync(2, validReq);
        authorized.SettlementStatus.Should().Be("Authorized");
        authorized.AuthorizedBy.Should().Be("Director General");
        authorized.LaborConciliationRatificationFolio.Should().Be("CFCRL-NL-2026-EXP-1102");
    }

    [Fact]
    public async Task TreasuryDisbursement_And_CFDI_Stamping_FullWorkflow()
    {

        var service = CreateService();
        var settlements = await service.GetSettlementsAsync(1);
        var targetSettlement = settlements.First(s => s.SettlementStatus == "Authorized");

        var disbReq = new CreateSeveranceDisbursementRequest(
            SeveranceSettlementId: targetSettlement.Id,
            DisbursementType: "Fiscal",
            PaymentMethod: "SPEI",
            BankAccountSource: "012180001234567890 (BBVA)",
            EmployeeDestinationClabe: "072180009876543210 (Banorte)",
            DisbursedBy: "Tesorera General"
        );
        var disbursement = await service.CreateTreasuryDisbursementAsync(1, disbReq);

        disbursement.Should().NotBeNull();
        disbursement.Status.Should().Be("Disbursed");
        disbursement.AmountDisbursed.Should().Be(targetSettlement.NetFiscalPayable);
        disbursement.SpeiTrackingKey.Should().NotBeNullOrWhiteSpace();

        var stampReq = new StampSeveranceSettlementRequest(
            SettlementId: targetSettlement.Id,
            PacProvider: "Edicom PAC CFDI 4.0"
        );
        var stamped = await service.StampSettlementCfdiAsync(1, stampReq);

        stamped.Should().NotBeNull();
        stamped.IsStampedCfdi.Should().BeTrue();
        stamped.FiscalUuid.Should().NotBeNullOrWhiteSpace();
        stamped.PacProvider.Should().Be("Edicom PAC CFDI 4.0");
    }

    [Fact]
    public async Task Reports_And_KpiSummary_ReturnConsistentData()
    {

        var service = CreateService();

        var kpis = await service.GetKpiSummaryAsync(1);
        var deptSummaries = await service.GetDepartmentSummariesAsync(1);
        var payrollList = await service.GetPayrollListReportAsync(1);
        var obligations = await service.GetEmployerObligationsAsync(1, 1);

        kpis.Should().NotBeNull();
        kpis.TotalSettlementsCalculated.Should().BeGreaterThan(0);
        deptSummaries.Should().NotBeEmpty();
        payrollList.Should().NotBeEmpty();
        obligations.Should().NotBeEmpty();
        obligations.First().TotalAmount.Should().BeGreaterThan(0m);
    }
}
