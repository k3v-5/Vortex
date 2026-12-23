using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IExpenseVoucherAuditPolicy
{
        bool ValidateVoucherDeductibility(
        decimal netAmount,
        string documentType,
        string fiscalUuid,
        string supplierRfc,
        out string validationError);

        bool ValidateVerificationTimeWindow(
        DateTime returnDate,
        DateTime submissionDate,
        out string validationError);

        bool ValidateExpenseOverdraftLimit(
        decimal disbursedAmount,
        decimal verifiedAmount,
        out decimal allowedOverdraft,
        out string validationError);

        bool ValidateExtraordinaryExpenseThreshold(
        decimal requestedAmount,
        string concept,
        out bool requiresExecutiveApproval,
        out string validationError);
}
