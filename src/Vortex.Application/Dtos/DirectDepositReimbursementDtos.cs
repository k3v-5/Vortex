using System;
using System.Collections.Generic;
using FluentValidation;

namespace Vortex.Application.Dtos;

public record DirectDepositRequestDto(
    int Id,
    int CompanyId,
    string Folio,
    DateTime RequestDateUtc,
    int ApplicantUserId,
    string ApplicantName,
    int BeneficiaryId,
    string BeneficiaryName,
    string BeneficiaryCategory,
    string BeneficiaryBankName,
    string BeneficiaryAccountNumber,
    string BeneficiaryClabe,
    string BeneficiaryRfc,
    string BeneficiaryAccountingAccount,
    decimal Amount,
    string Currency,
    string Concept,
    string PaymentType,
    int? ExpenseConceptId,
    int? DirectPaymentConceptId,
    int? TripAssignmentId,
    string? TractorUnitCode,
    int? BankAgreementId,
    int? AccountingPolicyId,
    string Status,
    string? BankReference,
    DateTime? DispersalDateUtc,
    string? DispersedByUser,
    bool RequiresPriorAudit,
    bool IsAuthorized,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string? CancellationReason,
    string SecurityHash,
    DateTime CreatedAtUtc
);

public record RouteExpenseReimbursementDto(
    int Id,
    int CompanyId,
    string Folio,
    DateTime ExpenseDateUtc,
    DateTime RequestDateUtc,
    int OperatorId,
    string OperatorName,
    string OperatorRfc,
    int? TripAssignmentId,
    string? WaybillFolio,
    string? UnitCode,
    string ReimbursementCategory,
    string Description,
    decimal ClaimedAmount,
    decimal ApprovedAmount,
    bool HasFiscalInvoice,
    string? InvoiceFolioOrReceiptNumber,
    string? FiscalUuid,
    string? SupplierName,
    string? SupplierRfc,
    string Status,
    string? ReviewComments,
    string? ApprovedBy,
    DateTime? ApprovedAtUtc,
    int? DirectDepositRequestId,
    DateTime CreatedAtUtc
);

public record DepositReturnRecordDto(
    int Id,
    int CompanyId,
    string Folio,
    DateTime ReturnDateUtc,
    int? OriginalDepositId,
    string EntityType,
    int BeneficiaryId,
    string BeneficiaryName,
    decimal OriginalDepositAmount,
    decimal ReturnedAmount,
    decimal RemainingBalance,
    string ReturnReason,
    string ReturnMethod,
    string? BankReference,
    string? DestinationBankName,
    string? DestinationClabe,
    string Status,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    DateTime CreatedAtUtc
);

public record AdditionalViaticoDepositDto(
    int Id,
    int CompanyId,
    string Folio,
    DateTime RequestDateUtc,
    int TripAssignmentId,
    string WaybillNumber,
    int OperatorId,
    string OperatorName,
    string TractorUnitCode,
    string ContingencyReason,
    string Justification,
    decimal RequestedAmount,
    decimal AuthorizedAmount,
    string Status,
    string? BankReference,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    int? DirectDepositRequestId,
    DateTime CreatedAtUtc
);

public record PettyCashTreasuryDisbursementDto(
    int Id,
    int CompanyId,
    string Folio,
    int PettyCashBoxId,
    string PettyCashBoxName,
    int CustodianUserId,
    string CustodianName,
    decimal DisbursementAmount,
    string PaymentMethod,
    int BankId,
    string BankName,
    string BankAccountNumber,
    string BankLayoutFormat,
    string? BankLayoutToken,
    string? RequestToken,
    DateTime? LayoutGeneratedAtUtc,
    string? LayoutGeneratedBy,
    int? AccountingPolicyId,
    string? ReferenceNumber,
    string Status,
    DateTime? DispersalDateUtc,
    string? DispersedBy,
    DateTime CreatedAtUtc
);

public record BankDepositAgreementDto(
    int Id,
    int CompanyId,
    string AgreementCode,
    string BankCode,
    string BankName,
    string AgreementNumber,
    string DispersalAccount,
    string DispersalClabe,
    decimal DailyDispersalLimit,
    decimal SingleTransactionLimit,
    bool RequiresTokenValidation,
    bool IsActive,
    string SupportedServiceType,
    DateTime CreatedAtUtc
);

public record DirectDepositAuditLogDto(
    int Id,
    int CompanyId,
    string EntityType,
    int EntityId,
    string Folio,
    string ActionType,
    DateTime EventTimestampUtc,
    string PerformedByUser,
    string DetailsJson,
    string SecurityVerificationDigest
);

public record DirectDepositSummaryDto(
    int TotalDirectDepositsCount,
    decimal TotalDirectDepositsAmount,
    int PendingDirectDepositsCount,
    decimal PendingDirectDepositsAmount,
    int TotalReimbursementsCount,
    decimal TotalReimbursementsAmount,
    int PendingReimbursementsCount,
    decimal PendingReimbursementsAmount,
    int AdditionalViaticosCount,
    decimal AdditionalViaticosAmount,
    int PettyCashDisbursementsCount,
    decimal PettyCashDisbursementsAmount
);

public record CreateDirectDepositRequestDto(
    int ApplicantUserId,
    string ApplicantName,
    int BeneficiaryId,
    string BeneficiaryName,
    string BeneficiaryCategory,
    string BeneficiaryBankName,
    string BeneficiaryAccountNumber,
    string BeneficiaryClabe,
    string BeneficiaryRfc,
    string BeneficiaryAccountingAccount,
    decimal Amount,
    string Currency,
    string Concept,
    string PaymentType,
    int? ExpenseConceptId,
    int? DirectPaymentConceptId,
    int? TripAssignmentId,
    string? TractorUnitCode,
    int? BankAgreementId
);

public record AuthorizeDirectDepositRequestDto(
    int Id,
    bool Approved,
    string? Comments,
    string? DigitalSignature
);

public record DisperseDirectDepositRequestDto(
    int Id,
    string BankReference,
    string? DispersalAccount,
    string? Token
);

public record CreateRouteExpenseReimbursementDto(
    int OperatorId,
    string OperatorName,
    string OperatorRfc,
    int? TripAssignmentId,
    string? WaybillFolio,
    string? UnitCode,
    DateTime ExpenseDateUtc,
    string ReimbursementCategory,
    string Description,
    decimal ClaimedAmount,
    bool HasFiscalInvoice,
    string? InvoiceFolioOrReceiptNumber,
    string? FiscalUuid,
    string? SupplierName,
    string? SupplierRfc
);

public record ReviewRouteExpenseReimbursementDto(
    int Id,
    bool Approved,
    decimal ApprovedAmount,
    string? Comments
);

public record CreateDepositReturnRecordDto(
    int? OriginalDepositId,
    string EntityType,
    int BeneficiaryId,
    string BeneficiaryName,
    decimal OriginalDepositAmount,
    decimal ReturnedAmount,
    string ReturnReason,
    string ReturnMethod,
    string? BankReference,
    string? DestinationBankName,
    string? DestinationClabe
);

public record CreateAdditionalViaticoDepositDto(
    int TripAssignmentId,
    string WaybillNumber,
    int OperatorId,
    string OperatorName,
    string TractorUnitCode,
    string ContingencyReason,
    string Justification,
    decimal RequestedAmount
);

public record AuthorizeAdditionalViaticoDepositDto(
    int Id,
    bool Approved,
    decimal AuthorizedAmount,
    string? Comments
);

public record CreatePettyCashTreasuryDisbursementDto(
    int PettyCashBoxId,
    string PettyCashBoxName,
    int CustodianUserId,
    string CustodianName,
    decimal DisbursementAmount,
    string PaymentMethod,
    int BankId,
    string BankName,
    string BankAccountNumber,
    string BankLayoutFormat
);

public record GeneratePettyCashLayoutDto(
    int Id,
    string? SecurityToken,
    string? DualTokenSignature
);

public record CreateBankDepositAgreementDto(
    string AgreementCode,
    string BankCode,
    string BankName,
    string AgreementNumber,
    string DispersalAccount,
    string DispersalClabe,
    decimal DailyDispersalLimit,
    decimal SingleTransactionLimit,
    bool RequiresTokenValidation,
    string SupportedServiceType
);

public class CreateDirectDepositRequestDtoValidator : AbstractValidator<CreateDirectDepositRequestDto>
{
    public CreateDirectDepositRequestDtoValidator()
    {
        RuleFor(x => x.ApplicantName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.BeneficiaryName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.BeneficiaryCategory).NotEmpty().MaximumLength(50);
        RuleFor(x => x.BeneficiaryBankName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("El importe debe ser mayor a cero.");
        RuleFor(x => x.Concept).NotEmpty().MaximumLength(500);
        RuleFor(x => x.PaymentType).NotEmpty().MaximumLength(50);
    }
}

public class CreateRouteExpenseReimbursementDtoValidator : AbstractValidator<CreateRouteExpenseReimbursementDto>
{
    public CreateRouteExpenseReimbursementDtoValidator()
    {
        RuleFor(x => x.OperatorName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ClaimedAmount).GreaterThan(0).WithMessage("El monto a reembolsar debe ser mayor a cero.");
        RuleFor(x => x.ReimbursementCategory).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(500);
        When(x => x.HasFiscalInvoice, () =>
        {
            RuleFor(x => x.FiscalUuid).NotEmpty().WithMessage("El UUID fiscal es obligatorio cuando se especifica comprobante fiscal.");
        });
    }
}

public class CreateDepositReturnRecordDtoValidator : AbstractValidator<CreateDepositReturnRecordDto>
{
    public CreateDepositReturnRecordDtoValidator()
    {
        RuleFor(x => x.EntityType).NotEmpty().MaximumLength(50);
        RuleFor(x => x.BeneficiaryName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ReturnedAmount).GreaterThan(0).WithMessage("El monto de devolución debe ser mayor a cero.");
        RuleFor(x => x.ReturnReason).NotEmpty().MaximumLength(50);
        RuleFor(x => x.ReturnMethod).NotEmpty().MaximumLength(50);
    }
}

public class CreateAdditionalViaticoDepositDtoValidator : AbstractValidator<CreateAdditionalViaticoDepositDto>
{
    public CreateAdditionalViaticoDepositDtoValidator()
    {
        RuleFor(x => x.WaybillNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.OperatorName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.TractorUnitCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.ContingencyReason).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Justification).NotEmpty().MaximumLength(500);
        RuleFor(x => x.RequestedAmount).GreaterThan(0).WithMessage("El monto de viático adicional debe ser mayor a cero.");
    }
}

public class CreatePettyCashTreasuryDisbursementDtoValidator : AbstractValidator<CreatePettyCashTreasuryDisbursementDto>
{
    public CreatePettyCashTreasuryDisbursementDtoValidator()
    {
        RuleFor(x => x.PettyCashBoxName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.CustodianName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DisbursementAmount).GreaterThan(0).WithMessage("El monto de reposición de caja chica debe ser mayor a cero.");
        RuleFor(x => x.BankName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.BankAccountNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.BankLayoutFormat).NotEmpty().MaximumLength(50);
    }
}

public class CreateBankDepositAgreementDtoValidator : AbstractValidator<CreateBankDepositAgreementDto>
{
    public CreateBankDepositAgreementDtoValidator()
    {
        RuleFor(x => x.AgreementCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.BankCode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.BankName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.AgreementNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.DispersalAccount).NotEmpty().MaximumLength(50);
        RuleFor(x => x.DispersalClabe).NotEmpty().MaximumLength(30);
        RuleFor(x => x.DailyDispersalLimit).GreaterThan(0);
        RuleFor(x => x.SingleTransactionLimit).GreaterThan(0);
    }
}
