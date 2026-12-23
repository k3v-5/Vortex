using System;
using System.Collections.Generic;
using FluentValidation;

namespace Vortex.Application.Dtos;

public record SaveSimpleDirectDepositLegacyRequest(
    int Id,
    int? CompanyId,
    int RequesterId,
    string RequesterName,
    int BeneficiaryId,
    string BeneficiaryTable,
    string BeneficiaryName,
    string BeneficiaryBankAccount,
    string BeneficiaryBankName,
    string? BeneficiaryAccountingAccount,
    decimal Amount,
    string? Concept,
    int? DirectPaymentConceptId,
    string? PaymentType,
    string? BeneficiaryRfc,
    int? OperatorAgreementId,
    string? User
);

public record SimpleDirectDepositLegacyDto(
    int Id,
    int CompanyId,
    string Folio,
    int RequesterId,
    string RequesterName,
    int BeneficiaryId,
    string BeneficiaryTable,
    string BeneficiaryName,
    string BeneficiaryBankAccount,
    string BeneficiaryBankName,
    string BeneficiaryAccountingAccount,
    decimal Amount,
    string Concept,
    int? DirectPaymentConceptId,
    string PaymentType,
    string BeneficiaryRfc,
    int? OperatorAgreementId,
    int? TreasuryDepositId,
    string Status
);

public record DirectDepositBankAccountLookupDto(
    int Id,
    string BankName,
    string AccountNumber,
    string Clabe,
    string Currency,
    string Alias,
    bool NoGeneraPoliza,
    int? CheckFormatId
);

public record CxpExpenseConceptLookupDto(
    int Id,
    string ConceptCode,
    string ConceptName,
    string? AccountingAccountCode,
    bool IsActive
);

public record NextCheckNumberResultDto(
    int BankAccountId,
    int LastCheckNumber,
    int NextCheckNumber
);

public record SaveCompleteDirectDepositLegacyRequest(
    int Id,
    int? CompanyId,
    int RequesterId,
    string RequesterName,
    int BeneficiaryId,
    string BeneficiaryTable,
    string BeneficiaryName,
    string BeneficiaryBankAccount,
    string BeneficiaryBankName,
    string? BeneficiaryAccountingAccount,
    decimal Amount,
    string? Concept,
    int? DirectPaymentConceptId,
    string? PaymentType,
    string? BeneficiaryRfc,
    int? OperatorAgreementId,
    int? WithdrawalBankAccountId,
    string? Currency,
    decimal ExchangeRate,
    int? CheckNumber,
    string? CheckFormatCode,
    DateTime DepositDateUtc,
    int? ExpenseConceptId,
    string? DepositReference,
    bool GeneratePolicy,
    bool CreateVendorPayableCxp,
    bool IsBalanceCompensation,
    decimal CompensationAmount,
    string? CompensationNotes,
    string? User
);

public record CompleteDirectDepositLegacyDto(
    int Id,
    int CompanyId,
    string Folio,
    string Status,
    decimal Amount,
    string Currency,
    decimal ExchangeRate,
    int? WithdrawalBankAccountId,
    int? CheckNumber,
    string CheckFormatCode,
    DateTime DepositDateUtc,
    int? ExpenseConceptId,
    int? OperatorAgreementId,
    string? DepositReference,
    int? TreasuryDepositId,
    int? LinkedJournalVoucherId,
    int? LinkedBankMovementId,
    int? LinkedVendorPayableId,
    bool IsBalanceCompensation,
    decimal CompensationAmount,
    bool SkipPolicyByBankAccount,
    int EvidenceCount,
    int LabelPrintCount
);

public record DirectDepositEvidenceDto(
    int Id,
    int CompanyId,
    int DirectDepositRequestId,
    string FileName,
    string ContentType,
    string FileExtension,
    long FileSizeBytes,
    string Description,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record UploadDirectDepositEvidenceLegacyRequest(
    int DirectDepositRequestId,
    string FileName,
    string? ContentType,
    string? FileBase64,
    string? StoragePath,
    string? Description,
    string? User
);

public record DirectDepositLabelPrintDto(
    int Id,
    int CompanyId,
    int DirectDepositRequestId,
    int? BankAccountId,
    int? CheckNumber,
    string LabelFormatName,
    string PrintedBy,
    DateTime PrintedAtUtc,
    string Comments
);

public record RecordDirectDepositLabelPrintRequest(
    int DirectDepositRequestId,
    int? BankAccountId,
    int? CheckNumber,
    string? LabelFormatName,
    string? Comments,
    string? User
);

public record SaveReimbursementDepositRequestLegacy(
    int Id,
    int? CompanyId,
    int EmployeeId,
    string EmployeeName,
    string? CostCenterOrArea,
    string ExpenseConceptName,
    string? ReimbursementCategory,
    string? PeriodLabel,
    decimal Amount,
    string? Currency,
    string? Observations,
    string? User
);

public record DirectDepositReimbursementRequestDto(
    int Id,
    int CompanyId,
    string Folio,
    int EmployeeId,
    string EmployeeName,
    string CostCenterOrArea,
    string ExpenseConceptName,
    string ReimbursementCategory,
    string PeriodLabel,
    decimal Amount,
    string Currency,
    string WorkflowStatus,
    DateTime? RequestedAtUtc,
    string? RequestedBy,
    bool NotificationDispatched,
    int? LinkedDirectDepositRequestId,
    string Observations,
    string AuditDigestSha256
);

public class SaveSimpleDirectDepositLegacyRequestValidator : AbstractValidator<SaveSimpleDirectDepositLegacyRequest>
{
    public SaveSimpleDirectDepositLegacyRequestValidator()
    {
        RuleFor(x => x.RequesterName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.BeneficiaryName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("El monto debe ser mayor a cero.");
    }
}

public class SaveCompleteDirectDepositLegacyRequestValidator : AbstractValidator<SaveCompleteDirectDepositLegacyRequest>
{
    public SaveCompleteDirectDepositLegacyRequestValidator()
    {
        RuleFor(x => x.BeneficiaryName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("El monto del depósito directo debe ser mayor a cero.");
        RuleFor(x => x.ExchangeRate).GreaterThan(0).WithMessage("El tipo de cambio debe ser mayor a cero.");
    }
}

public class SaveReimbursementDepositRequestLegacyValidator : AbstractValidator<SaveReimbursementDepositRequestLegacy>
{
    public SaveReimbursementDepositRequestLegacyValidator()
    {
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El solicitante es requerido.");
        RuleFor(x => x.EmployeeName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ExpenseConceptName).NotEmpty().MaximumLength(250);
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("El importe de reembolso debe ser mayor a cero.");
    }
}
