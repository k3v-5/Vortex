using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public record TrialBalanceEvaluationResult(
    bool IsValid,
    string Status,
    decimal TotalDebit,
    decimal TotalCredit,
    decimal ImbalanceAmount,
    IReadOnlyList<string> Observations,
    DateTime MaximumDeliveryDeadlineUtc
);

public record VoucherValidationResult(
    bool IsValid,
    string Status,
    decimal TotalDebit,
    decimal TotalCredit,
    decimal Difference,
    IReadOnlyList<string> ValidationErrors,
    bool RequiresSpeiProof,
    bool RequiresCfdiUuid
);

public record PeriodClosureValidationResult(
    bool CanClose,
    string Status,
    IReadOnlyList<string> BlockingReasons,
    bool IsReopeningAllowed,
    string ReopeningConditions
);

public interface IAccountingPolicy
{
    TrialBalanceEvaluationResult EvaluateTrialBalance(TrialBalance balance, IEnumerable<TrialBalanceItem> items);
    VoucherValidationResult ValidateVoucher(AccountingVoucher voucher, IEnumerable<AccountingVoucherEntry> entries, IEnumerable<VoucherFiscalSupport> supports);
    PeriodClosureValidationResult ValidatePeriodClosure(AccountingFiscalPeriod period, IEnumerable<AccountingVoucher> periodVouchers, bool isDefinitiveClosure = false);
    bool CanReopenPeriod(AccountingFiscalPeriod period, string userRole);
}
