using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.PayrollExecution.DTOs;
using Vortex.Domain.Entities;
using Xunit;

namespace Vortex.Tests.Features;

public class PayrollExecutionTests : PayrollExecutionTestBase
{
    [Fact]
    public async Task CreatePeriodAsync_CreatesNewPeriodSuccessfully()
    {
        var request = new CreatePayrollPeriodRequest(
            CompanyId: 1,
            Code: "SEM-2026-45",
            PeriodType: "SEMANAL",
            FiscalYear: 2026,
            PeriodNumber: 45,
            StartDate: DateTime.UtcNow.AddDays(7),
            EndDate: DateTime.UtcNow.AddDays(13),
            PaymentDate: DateTime.UtcNow.AddDays(13));

        var result = await _service.CreatePeriodAsync(request, "TEST_USER");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeGreaterThan(0);

        var period = await _context.PayrollPeriods.FindAsync(result.Value);
        period.Should().NotBeNull();
        period!.Code.Should().Be("SEM-2026-45");
        period.Status.Should().Be("ABIERTO");
    }

    [Fact]
    public async Task CreatePeriodAsync_RejectsDuplicateCode()
    {
        var request = new CreatePayrollPeriodRequest(
            CompanyId: 1,
            Code: "SEM-2026-46",
            PeriodType: "SEMANAL",
            FiscalYear: 2026,
            PeriodNumber: 46,
            StartDate: DateTime.UtcNow,
            EndDate: DateTime.UtcNow.AddDays(6),
            PaymentDate: DateTime.UtcNow.AddDays(6));

        await _service.CreatePeriodAsync(request, "USER1");
        var duplicateResult = await _service.CreatePeriodAsync(request, "USER2");

        duplicateResult.IsSuccess.Should().BeFalse();
        duplicateResult.Error.Should().Contain("Ya existe un periodo");
    }

    [Fact]
    public async Task CalculateReceiptAsync_ComputesPerceptionsDeductionsAndNetCorrectly()
    {
        var period = new PayrollPeriod
        {
            CompanyId = 1,
            Code = "SEM-2026-50",
            PeriodType = "SEMANAL",
            FiscalYear = 2026,
            PeriodNumber = 50,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddDays(6),
            PaymentDate = DateTime.UtcNow.AddDays(6),
            Status = "ABIERTO"
        };
        _context.PayrollPeriods.Add(period);
        await _context.SaveChangesAsync();

        var request = new CalculatePayrollReceiptRequest(
            CompanyId: 1,
            PayrollPeriodId: period.Id,
            EmployeeId: 10,
            DaysWorked: 7m,
            KilometersTraveled: 1500m,
            CompletedTrips: 3,
            SafetyInspectionPassed: true,
            RequestedLoanDeduction: 400m);

        var result = await _service.CalculateReceiptAsync(request, "CALC_USER");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeGreaterThan(0);

        var receipt = await _context.PayrollReceipts
            .Include(r => r.Items)
            .FirstOrDefaultAsync(r => r.Id == result.Value);

        receipt.Should().NotBeNull();
        receipt!.Status.Should().Be("CALCULADO");
        receipt.TotalPerceptions.Should().BeGreaterThan(0);
        receipt.TotalDeductions.Should().BeGreaterThan(0);
        receipt.NetPay.Should().Be(receipt.TotalPerceptions - receipt.TotalDeductions);
        receipt.Items.Should().Contain(i => i.ConceptCode == "P001");
        receipt.Items.Should().Contain(i => i.ConceptCode == "P049");
        receipt.Items.Should().Contain(i => i.ConceptCode == "P038");
        receipt.Items.Should().Contain(i => i.ConceptCode == "D001");
        receipt.Items.Should().Contain(i => i.ConceptCode == "D004");
    }

    [Fact]
    public async Task AuthorizeReceiptAsync_UpdatesStatusToAuthorized()
    {
        var period = new PayrollPeriod
        {
            CompanyId = 1,
            Code = "SEM-2026-51",
            PeriodType = "SEMANAL",
            FiscalYear = 2026,
            PeriodNumber = 51,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddDays(6),
            PaymentDate = DateTime.UtcNow.AddDays(6),
            Status = "EN_CALCULO"
        };
        _context.PayrollPeriods.Add(period);

        var receipt = new PayrollReceipt
        {
            CompanyId = 1,
            PayrollPeriodId = period.Id,
            EmployeeId = 12,
            EmployeeNumber = "EMP-0012",
            EmployeeName = "Guillermo Treviño",
            Status = "CALCULADO",
            NetPay = 6000m
        };
        _context.PayrollReceipts.Add(receipt);
        await _context.SaveChangesAsync();

        var authResult = await _service.AuthorizeReceiptAsync(new AuthorizePayrollReceiptRequest(receipt.Id, "RH_DIRECTOR"));

        authResult.IsSuccess.Should().BeTrue();

        var updated = await _context.PayrollReceipts.FindAsync(receipt.Id);
        updated!.Status.Should().Be("AUTORIZADO");
        updated.AuthorizedBy.Should().Be("RH_DIRECTOR");
    }

    [Fact]
    public async Task StampReceiptAsync_SimulatesPacCertificationAndGeneratesUuid()
    {
        var period = new PayrollPeriod
        {
            CompanyId = 1,
            Code = "SEM-2026-52",
            PeriodType = "SEMANAL",
            FiscalYear = 2026,
            PeriodNumber = 52,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddDays(6),
            PaymentDate = DateTime.UtcNow.AddDays(6)
        };
        _context.PayrollPeriods.Add(period);

        var receipt = new PayrollReceipt
        {
            CompanyId = 1,
            PayrollPeriodId = period.Id,
            EmployeeId = 15,
            EmployeeNumber = "EMP-0015",
            EmployeeName = "Martín Salazar",
            Rfc = "SAMM800512HN1",
            Curp = "SAMM800512HNLRYR01",
            Nss = "12984578901",
            Folio = "NOM-SEM-2026-52-EMP-0015-01",
            Status = "AUTORIZADO",
            TotalPerceptions = 7500m,
            TotalDeductions = 1000m,
            NetPay = 6500m,
            Items = new List<PayrollReceiptItem>
            {
                new() { CompanyId = 1, ItemType = "PERCEPCION", Amount = 7500m },
                new() { CompanyId = 1, ItemType = "DEDUCCION", Amount = 1000m }
            }
        };
        _context.PayrollReceipts.Add(receipt);
        await _context.SaveChangesAsync();

        var stampResult = await _service.StampReceiptAsync(receipt.Id, "PAC_AGENT");

        stampResult.IsSuccess.Should().BeTrue();
        stampResult.Value.Uuid.Should().NotBeNullOrWhiteSpace();
        stampResult.Value.Status.Should().Be("VIGENTE");

        var updated = await _context.PayrollReceipts.Include(r => r.Stamp).FirstOrDefaultAsync(r => r.Id == receipt.Id);
        updated!.Status.Should().Be("TIMBRADO");
        updated.Stamp.Should().NotBeNull();
        updated.Stamp!.Uuid.Should().Be(stampResult.Value.Uuid);
    }

    [Fact]
    public async Task ClosePeriodAsync_CalculatesAggregatesAndChangesStatusToClosed()
    {
        var period = new PayrollPeriod
        {
            CompanyId = 1,
            Code = "SEM-2026-53",
            PeriodType = "SEMANAL",
            FiscalYear = 2026,
            PeriodNumber = 53,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddDays(6),
            PaymentDate = DateTime.UtcNow.AddDays(6),
            Status = "EN_CALCULO"
        };
        _context.PayrollPeriods.Add(period);

        var r1 = new PayrollReceipt
        {
            CompanyId = 1,
            PayrollPeriod = period,
            TotalPerceptions = 8000m,
            TotalDeductions = 1000m,
            NetPay = 7000m,
            Status = "TIMBRADO"
        };
        var r2 = new PayrollReceipt
        {
            CompanyId = 1,
            PayrollPeriod = period,
            TotalPerceptions = 6000m,
            TotalDeductions = 800m,
            NetPay = 5200m,
            Status = "TIMBRADO"
        };
        _context.PayrollReceipts.AddRange(r1, r2);
        await _context.SaveChangesAsync();

        var closeResult = await _service.ClosePeriodAsync(period.Id, "AUDITOR_NOMINA");

        closeResult.IsSuccess.Should().BeTrue();

        var updatedPeriod = await _context.PayrollPeriods.FindAsync(period.Id);
        updatedPeriod!.Status.Should().Be("CERRADO");
        updatedPeriod.TotalEmployees.Should().Be(2);
        updatedPeriod.TotalGrossPay.Should().Be(14000m);
        updatedPeriod.TotalDeductions.Should().Be(1800m);
        updatedPeriod.TotalNetPay.Should().Be(12200m);
    }

    [Fact]
    public async Task CreateLoanAsync_CalculatesInstallmentAmountAndStoresActiveLoan()
    {
        var request = new CreateEmployeeLoanRequest(
            CompanyId: 1,
            EmployeeId: 20,
            EmployeeNumber: "EMP-0020",
            EmployeeName: "Javier Corona",
            LoanType: "PERSONAL",
            PrincipalAmount: 12000m,
            TotalInstallments: 24,
            AuthorizedBy: "DIRECTOR_FINANZAS");

        var result = await _service.CreateLoanAsync(request, "LOAN_ADMIN");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeGreaterThan(0);

        var loan = await _context.EmployeeLoans.FindAsync(result.Value);
        loan.Should().NotBeNull();
        loan!.InstallmentAmount.Should().Be(500m);
        loan.RemainingBalance.Should().Be(12000m);
        loan.Status.Should().Be("ACTIVO");
    }

    [Fact]
    public async Task GetDashboardSummaryAsync_ReturnsAggregatedMetrics()
    {
        var summaryResult = await _service.GetDashboardSummaryAsync(1);

        summaryResult.IsSuccess.Should().BeTrue();
        summaryResult.Value.Should().NotBeNull();
        summaryResult.Value.OpenPeriodsCount.Should().BeGreaterThanOrEqualTo(0);
        summaryResult.Value.TotalReceiptsCount.Should().BeGreaterThanOrEqualTo(0);
    }
}
