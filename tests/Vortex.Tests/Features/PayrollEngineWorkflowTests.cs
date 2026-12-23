using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Vortex.Application.Features.Payroll;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Xunit;

namespace Vortex.Tests.Features;

public class PayrollEngineWorkflowTests : PayrollEngineTestBase
{
    [Fact]
    public async Task CreatePeriod_And_CalculateReceipt_ShouldCalculateCorrectTaxesAndDeductions()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var createPeriodReq = new CreatePayrollEnginePeriodRequest(
            PeriodCode: "2026-Q01",
            FiscalYear: 2026,
            PeriodNumber: 1,
            PeriodType: PayrollPeriodType.Quincenal,
            StartDateUtc: new DateTime(2026, 1, 1),
            EndDateUtc: new DateTime(2026, 1, 15),
            PaymentDateUtc: new DateTime(2026, 1, 15),
            Notes: "Primera quincena 2026"
        );

        var periodResult = await service.CreatePeriodAsync(createPeriodReq);
        periodResult.IsSuccess.Should().BeTrue();
        var period = periodResult.Value;

        var calculateReceiptReq = new CalculatePayrollEngineReceiptRequest(
            PayrollPeriodId: period.Id,
            EmployeeId: 101,
            EmployeeNumber: "OP-00101",
            EmployeeName: "Juan Pérez Operador",
            EmployeeRfc: "PERJ850101HA1",
            EmployeeCurp: "PERJ850101HDFRRN01",
            EmployeeNss: "12345678901",
            JobPosition: "Operador Quinta Rueda T3S3",
            Department: "Operaciones Foráneas",
            DailySalary: 650m,
            YearsSeniority: 3,
            DaysWorked: 15,
            BankName: "BBVA Bancomer",
            BankClabe: "012180001234567890",
            AdditionalBonuses: 1500m,
            OvertimePay: 500m,
            AdditionalDeductions: 300m
        );

        var receiptResult = await service.CalculateAndSaveReceiptAsync(calculateReceiptReq);
        receiptResult.IsSuccess.Should().BeTrue();

        var receipt = receiptResult.Value;
        receipt.TotalGrossPerceptions.Should().Be(650m * 15 + 1500m + 500m);
        receipt.TotalTaxWithheldIsr.Should().BeGreaterThan(0m);
        receipt.SocialSecurityEmployeeWithheldImss.Should().BeGreaterThan(0m);
        receipt.NetSalaryToPay.Should().Be(receipt.TotalGrossPerceptions - receipt.TotalDeductions);
        receipt.Status.Should().Be(PayrollReceiptStatus.Calculado);
        receipt.Perceptions.Should().NotBeEmpty();
        receipt.Deductions.Should().NotBeEmpty();

        var updatedPeriod = await service.GetPeriodByIdAsync(period.Id);
        updatedPeriod.Value.TotalEmployeesCount.Should().Be(1);
        updatedPeriod.Value.TotalGrossPerceptions.Should().Be(receipt.TotalGrossPerceptions);
        updatedPeriod.Value.TotalNetDisbursed.Should().Be(receipt.NetSalaryToPay);
    }

    [Fact]
    public async Task TenantPolicy_DualAuthorization_ShouldEnforceSecondApprover_InStrictProfilePolicy()
    {
        var (context, service, _) = CreateTestEnvironment(2);

        var periodResult = await service.CreatePeriodAsync(new CreatePayrollEnginePeriodRequest(
            PeriodCode: "2026-RL-Q01",
            FiscalYear: 2026,
            PeriodNumber: 1,
            PeriodType: PayrollPeriodType.Quincenal,
            StartDateUtc: new DateTime(2026, 1, 1),
            EndDateUtc: new DateTime(2026, 1, 15),
            PaymentDateUtc: new DateTime(2026, 1, 15),
            Notes: "Nómina especial Seguridad"
        ), companyId: 2);

        int periodId = periodResult.Value.Id;

        var singleAuthReq = new AuthorizePayrollEnginePeriodRequest(
            AuthorizedByUser: "director.operaciones",
            SecondAuthorizedByUser: null
        );

        var singleAuthResult = await service.AuthorizePeriodAsync(periodId, singleAuthReq, companyId: 2);
        singleAuthResult.IsSuccess.Should().BeFalse();
        singleAuthResult.Error.Should().Contain("segunda autorización");

        var dualAuthReq = new AuthorizePayrollEnginePeriodRequest(
            AuthorizedByUser: "director.operaciones",
            SecondAuthorizedByUser: "director.finanzas"
        );

        var dualAuthResult = await service.AuthorizePeriodAsync(periodId, dualAuthReq, companyId: 2);
        dualAuthResult.IsSuccess.Should().BeTrue();
        dualAuthResult.Value.Status.Should().Be(PayrollPeriodStatus.Autorizado);
        dualAuthResult.Value.DigitalAuthorizationSealSha256.Should().NotBeNullOrWhiteSpace();
        dualAuthResult.Value.SecondAuthorizedByUser.Should().Be("director.finanzas");
    }

    [Fact]
    public async Task DefaultPolicy_SingleAuthorization_ShouldSucceed_InCompany1()
    {
        var (_, service, _) = CreateTestEnvironment(1);

        var periodResult = await service.CreatePeriodAsync(new CreatePayrollEnginePeriodRequest(
            PeriodCode: "2026-TDN-Q01",
            FiscalYear: 2026,
            PeriodNumber: 1,
            PeriodType: PayrollPeriodType.Quincenal,
            StartDateUtc: new DateTime(2026, 1, 1),
            EndDateUtc: new DateTime(2026, 1, 15),
            PaymentDateUtc: new DateTime(2026, 1, 15),
            Notes: "Nómina general"
        ), companyId: 1);

        var authReq = new AuthorizePayrollEnginePeriodRequest(
            AuthorizedByUser: "gerente.rh",
            SecondAuthorizedByUser: null
        );

        var authResult = await service.AuthorizePeriodAsync(periodResult.Value.Id, authReq, companyId: 1);
        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.Status.Should().Be(PayrollPeriodStatus.Autorizado);
        authResult.Value.DigitalAuthorizationSealSha256.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task StampReceipt_ShouldGenerateSha256SealsAndUuid()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var periodResult = await service.CreatePeriodAsync(new CreatePayrollEnginePeriodRequest(
            PeriodCode: "2026-Q02",
            FiscalYear: 2026,
            PeriodNumber: 2,
            PeriodType: PayrollPeriodType.Quincenal,
            StartDateUtc: new DateTime(2026, 1, 16),
            EndDateUtc: new DateTime(2026, 1, 31),
            PaymentDateUtc: new DateTime(2026, 1, 31),
            Notes: "Segunda quincena enero"
        ));

        var receiptResult = await service.CalculateAndSaveReceiptAsync(new CalculatePayrollEngineReceiptRequest(
            PayrollPeriodId: periodResult.Value.Id,
            EmployeeId: 102,
            EmployeeNumber: "OP-00102",
            EmployeeName: "Carlos Gómez Despachador",
            EmployeeRfc: "GOEC880202TT5",
            EmployeeCurp: "GOEC880202HDFRRN02",
            EmployeeNss: "98765432101",
            JobPosition: "Despachador Operativo",
            Department: "Tráfico y Logística",
            DailySalary: 500m,
            YearsSeniority: 2,
            DaysWorked: 15,
            BankName: "Banorte",
            BankClabe: "072180001234567890",
            AdditionalBonuses: 800m,
            OvertimePay: 0m,
            AdditionalDeductions: 0m
        ));

        var stampResult = await service.StampReceiptAsync(receiptResult.Value.Id);

        stampResult.IsSuccess.Should().BeTrue();
        stampResult.Value.FiscalUuid.Should().NotBeNullOrWhiteSpace();
        stampResult.Value.DigitalSealCfd.Should().NotBeNullOrWhiteSpace();
        stampResult.Value.DigitalSealSat.Should().NotBeNullOrWhiteSpace();
        stampResult.Value.PacProvider.Should().Be("EDICOM-PAC-SAT");

        var updatedReceipt = await service.GetReceiptByIdAsync(receiptResult.Value.Id);
        updatedReceipt.Value.Status.Should().Be(PayrollReceiptStatus.Timbrado);
        updatedReceipt.Value.FiscalUuid.Should().Be(stampResult.Value.FiscalUuid);
    }

    [Fact]
    public async Task StampAllReceiptsInPeriodAsync_ShouldStampAllAuthorizedReceipts()
    {
        var (_, service, _) = CreateTestEnvironment(1);

        var periodResult = await service.CreatePeriodAsync(new CreatePayrollEnginePeriodRequest(
            PeriodCode: "2026-Q03",
            FiscalYear: 2026,
            PeriodNumber: 3,
            PeriodType: PayrollPeriodType.Quincenal,
            StartDateUtc: new DateTime(2026, 2, 1),
            EndDateUtc: new DateTime(2026, 2, 15),
            PaymentDateUtc: new DateTime(2026, 2, 15),
            Notes: "Primera quincena febrero"
        ));

        int periodId = periodResult.Value.Id;

        await service.CalculateAndSaveReceiptAsync(new CalculatePayrollEngineReceiptRequest(
            PayrollPeriodId: periodId,
            EmployeeId: 103,
            EmployeeNumber: "OP-00103",
            EmployeeName: "Roberto Mecánico",
            EmployeeRfc: "MECR900101AB1",
            EmployeeCurp: "MECR900101HDFRRN03",
            EmployeeNss: "11223344556",
            JobPosition: "Mecánico Diesel",
            Department: "Mantenimiento",
            DailySalary: 450m,
            YearsSeniority: 1,
            DaysWorked: 15,
            BankName: "Santander",
            BankClabe: "014180001234567890",
            AdditionalBonuses: 200m,
            OvertimePay: 0m,
            AdditionalDeductions: 0m
        ));

        await service.CalculateAndSaveReceiptAsync(new CalculatePayrollEngineReceiptRequest(
            PayrollPeriodId: periodId,
            EmployeeId: 104,
            EmployeeNumber: "OP-00104",
            EmployeeName: "Laura Supervisora",
            EmployeeRfc: "SUPX920202CD2",
            EmployeeCurp: "SUPX920202MDFRRN04",
            EmployeeNss: "66778899001",
            JobPosition: "Supervisora de Patio",
            Department: "Operaciones",
            DailySalary: 600m,
            YearsSeniority: 4,
            DaysWorked: 15,
            BankName: "BBVA Bancomer",
            BankClabe: "012180009876543210",
            AdditionalBonuses: 500m,
            OvertimePay: 0m,
            AdditionalDeductions: 0m
        ));

        var stampAllResult = await service.StampAllReceiptsInPeriodAsync(periodId);
        stampAllResult.IsSuccess.Should().BeTrue();
        stampAllResult.Value.Should().Be(2);

        var receipts = await service.GetReceiptsByPeriodAsync(periodId);
        receipts.Value.Should().HaveCount(2);
        receipts.Value.All(r => r.Status == PayrollReceiptStatus.Timbrado).Should().BeTrue();
        receipts.Value.All(r => !string.IsNullOrEmpty(r.FiscalUuid)).Should().BeTrue();
    }

    [Fact]
    public async Task DashboardSummary_ShouldAggregateTotalsAccurately()
    {
        var (_, service, _) = CreateTestEnvironment(1);

        var periodResult = await service.CreatePeriodAsync(new CreatePayrollEnginePeriodRequest(
            PeriodCode: "2026-SUM-Q01",
            FiscalYear: 2026,
            PeriodNumber: 1,
            PeriodType: PayrollPeriodType.Quincenal,
            StartDateUtc: new DateTime(2026, 1, 1),
            EndDateUtc: new DateTime(2026, 1, 15),
            PaymentDateUtc: new DateTime(2026, 1, 15),
            Notes: "Resumen dashboard"
        ));

        await service.CalculateAndSaveReceiptAsync(new CalculatePayrollEngineReceiptRequest(
            PayrollPeriodId: periodResult.Value.Id,
            EmployeeId: 201,
            EmployeeNumber: "OP-00201",
            EmployeeName: "Pedro Resumen",
            EmployeeRfc: "RESP800101AA1",
            EmployeeCurp: "RESP800101HDFRRN01",
            EmployeeNss: "33445566778",
            JobPosition: "Operador",
            Department: "Operaciones",
            DailySalary: 500m,
            YearsSeniority: 2,
            DaysWorked: 15,
            BankName: "BBVA",
            BankClabe: "012180001234567890",
            AdditionalBonuses: 0m,
            OvertimePay: 0m,
            AdditionalDeductions: 0m
        ));

        var dashboardResult = await service.GetDashboardSummaryAsync();
        dashboardResult.IsSuccess.Should().BeTrue();
        var summary = dashboardResult.Value;

        summary.ActivePeriodsCount.Should().BeGreaterOrEqualTo(1);
        summary.TotalEmployeesInPayroll.Should().BeGreaterOrEqualTo(1);
        summary.TotalGrossPerceptionsDisbursed.Should().BeGreaterThan(0m);
        summary.TotalNetDisbursed.Should().BeGreaterThan(0m);
    }
}
