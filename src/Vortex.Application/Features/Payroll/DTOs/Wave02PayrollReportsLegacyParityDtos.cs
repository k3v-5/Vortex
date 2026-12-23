using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.Payroll.Dtos;

public sealed record AguinaldoProvisionItemWave02Dto(
    int CalculationId,
    int FiscalYear,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string? Department,
    string? Rfc,
    int DaysWorkedInYear,
    decimal DailyBaseSalary,
    int EntitledBonusDays,
    decimal GrossBonusAmount,
    decimal ExemptBonusAmount,
    decimal TaxableBonusAmount,
    decimal IsrWithholdingAmount,
    decimal NetBonusAmountToPay,
    string Status);

public sealed record AguinaldoProvisionsReportWave02Dto(
    int CompanyId,
    int FiscalYear,
    int TotalCount,
    decimal TotalGross,
    decimal TotalExempt,
    decimal TotalTaxable,
    decimal TotalIsr,
    decimal TotalNet,
    IReadOnlyList<AguinaldoProvisionItemWave02Dto> Items);

public sealed record StampedPayrollReceiptItemWave02Dto(
    int ReceiptId,
    int PayrollPeriodId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Department,
    string Series,
    string Folio,
    DateTime ReceiptDateUtc,
    decimal TotalPerceptions,
    decimal TotalDeductions,
    decimal NetPay,
    string Status,
    DateTime? AuthorizedAtUtc);

public sealed record StampedPayrollReceiptsReportWave02Dto(
    int CompanyId,
    int TotalCount,
    decimal TotalNetPay,
    IReadOnlyList<StampedPayrollReceiptItemWave02Dto> Items);

public sealed record StampPayrollReceiptsWave02Request(
    List<int> ReceiptIds,
    string? PerformedBy = null);

public sealed record StampPayrollReceiptsWave02Response(
    int StampedCount,
    string Message);

public sealed record PayrollXmlStampingItemWave02Dto(
    int ReceiptId,
    int PayrollPeriodId,
    string PeriodCode,
    string PeriodType,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Department,
    string Series,
    string Folio,
    DateTime ReceiptDateUtc,
    decimal NetPay,
    string Status);

public sealed record PayrollXmlStampingReportWave02Dto(
    int CompanyId,
    int? DefaultPeriodId,
    string? DefaultPeriodCode,
    int TotalCount,
    decimal TotalNetPay,
    IReadOnlyList<PayrollXmlStampingItemWave02Dto> Items);

public sealed record WorkerMasterReportItemWave02Dto(
    int EmployeeId,
    string EmployeeNumber,
    string FullName,
    string Rfc,
    string Curp,
    string? Nss,
    string? Department,
    string? Position,
    string JobTitle,
    string? Clabe,
    string? BankAccount,
    string PostalCode,
    decimal DailySalary,
    string Status);

public sealed record WorkersMasterReportWave02Dto(
    int CompanyId,
    int TotalCount,
    IReadOnlyList<WorkerMasterReportItemWave02Dto> Items);
