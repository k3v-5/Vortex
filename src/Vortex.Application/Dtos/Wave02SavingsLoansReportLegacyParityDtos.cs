using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public sealed record SavingsFundLoanFilterItemWave02Dto(
    int LoanId,
    string LoanFolio,
    int SavingsAccountId,
    int EmployeeId,
    string EmployeeFullName,
    string LoanType,
    string DeductionPeriodicity,
    decimal PrincipalAmount,
    decimal TotalAmountPayable,
    decimal TotalAmountPaid,
    decimal RemainingBalance,
    decimal InstallmentAmount,
    int TermInstallmentsCount,
    DateTime LoanDateUtc,
    DateTime MaturityDateUtc,
    string Status);

public sealed record SavingsFundLoansFilterReportWave02Dto(
    int CompanyId,
    int TotalCount,
    decimal TotalPrincipal,
    decimal TotalPayable,
    decimal TotalRemainingBalance,
    IReadOnlyList<SavingsFundLoanFilterItemWave02Dto> Items);
