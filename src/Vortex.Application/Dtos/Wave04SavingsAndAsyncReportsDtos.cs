using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record SavingsLoanRequestRowWave04Dto(
    int LoanId,
    string LoanFolio,
    int SavingsAccountId,
    int EmployeeId,
    string EmployeeFullName,
    decimal PrincipalAmount,
    decimal InterestRatePercentage,
    decimal TotalInterestAmount,
    decimal TotalAmountPayable,
    int TermInstallmentsCount,
    decimal InstallmentAmount,
    string DeductionPeriodicity,
    string LoanType,
    DateTime LoanDateUtc,
    string Status);

public record SavingsLoanRequestsBrowserWave04ResponseDto(
    int TotalCount,
    decimal TotalPrincipal,
    IReadOnlyList<SavingsLoanRequestRowWave04Dto> Items);

public record CreateSavingsLoanRequestWave04Request(
    int EmployeeId,
    decimal PrincipalAmount,
    int TermInstallmentsCount,
    decimal InterestRatePercentage,
    string DeductionPeriodicity = "QUINCENAL",
    string LoanType = "ORDINARIO",
    string? Notes = null);

public record AsyncReportRequestRowWave04Dto(
    int Id,
    string ReportKey,
    string ReportName,
    string ExecutedBy,
    DateTime ExecutedAtUtc,
    string OutputFormat,
    long FileSizeBytes,
    int ExecutionDurationMs,
    string Status);

public record AsyncReportsQueueWave04ResponseDto(
    int TotalCount,
    IReadOnlyList<AsyncReportRequestRowWave04Dto> Items);
