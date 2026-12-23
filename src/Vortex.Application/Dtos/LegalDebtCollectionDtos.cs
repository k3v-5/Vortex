using FluentValidation;

namespace Vortex.Application.Dtos;

public record CommercialLitigationCaseDto(
    int Id,
    int CompanyId,
    string CaseFolio,
    int CustomerId,
    string CustomerName,
    string CustomerRfc,
    string LawFirmOrAttorneyName,
    string CourtJurisdiction,
    string DocketNumber,
    decimal TotalDebtClaimedMxn,
    decimal InterestRateMoratoriaMonthlyPercentage,
    decimal AccumulatedMoratoriumInterestMxn,
    string LitigationStage,
    DateTime FilingDateUtc,
    DateTime? LastActionDateUtc,
    DateTime? ClosedDateUtc,
    string LegalStrategyNotes,
    string DigitalSignatureSha256,
    string Status,
    int InvoicesCount,
    int EmbargoesCount,
    int AgreementsCount
);

public record LitigationInvoiceAttachmentDto(
    int Id,
    int LitigationCaseId,
    int InvoiceId,
    string InvoiceSeries,
    string InvoiceFolio,
    string FiscalUuid,
    DateTime EmissionDateUtc,
    DateTime DueDateUtc,
    decimal InvoicedAmountMxn,
    decimal OutstandingBalanceMxn,
    int OverdueDaysCount,
    bool IsIncludedInLawsuit,
    string Notes
);

public record PrecautionaryEmbargoAssetDto(
    int Id,
    int LitigationCaseId,
    string EmbargoFolio,
    string AssetType,
    string AssetDescription,
    decimal EstimatedAssetValueMxn,
    DateTime EmbargoDateUtc,
    string OfficialActuatorName,
    string DepositaryTrusteeName,
    string CourtOrderFolio,
    bool IsSecured,
    DateTime? ReleasedDateUtc,
    string? ReleaseCourtOrderFolio,
    string DigitalSealSha256,
    string Status
);

public record RestructuredDebtAgreementDto(
    int Id,
    int CompanyId,
    string AgreementFolio,
    int? LitigationCaseId,
    int CustomerId,
    string CustomerName,
    string AgreementType,
    decimal OriginalTotalDebtMxn,
    decimal AgreedDiscountQuitaMxn,
    decimal NetRestructuredDebtMxn,
    int InstallmentsCount,
    string PaymentFrequency,
    DateTime FirstDueDateUtc,
    bool IsPromissoryNoteBacked,
    int PromissoryNoteCount,
    bool IsApprovedByCourt,
    DateTime? CourtApprovalDateUtc,
    string CourtAgreementFolio,
    bool IsSuspendedDueToDefault,
    DateTime? SuspendedDateUtc,
    string? SuspensionReason,
    string DigitalSignatureSha256,
    string Status,
    decimal TotalPaidMxn,
    decimal RemainingBalanceMxn
);

public record PromissoryNoteInstallmentDto(
    int Id,
    int AgreementId,
    int InstallmentNumber,
    string PromissoryNoteFolio,
    DateTime DueDateUtc,
    decimal PrincipalAmountMxn,
    decimal InterestAmountMxn,
    decimal TotalInstallmentAmountMxn,
    decimal PaidAmountMxn,
    decimal RemainingBalanceMxn,
    DateTime? PaymentDateUtc,
    string? BankDepositReference,
    string Status
);

public record UncollectibleDebtWriteOffDto(
    int Id,
    int CompanyId,
    string WriteOffFolio,
    int CustomerId,
    string CustomerName,
    int InvoiceId,
    string InvoiceFolio,
    decimal OutstandingAmountMxn,
    string UncollectibleReason,
    bool TaxDeductionApproved,
    string AccountingJournalEntryFolio,
    string AuthorizedByUser,
    DateTime AuthorizedAtUtc,
    string Notes,
    string DigitalSealSha256,
    string Status
);

public record LegalDebtCollectionKpisDto(
    decimal TotalDebtInLitigationMxn,
    decimal TotalOverdueDebtAbove90DaysMxn,
    int ActiveLitigationCasesCount,
    int ActivePrecautionaryEmbargoesCount,
    int ActiveDebtAgreementsCount,
    decimal TotalRecoveredLitigationAmountMxn,
    decimal TotalWrittenOffAmountMxn,
    decimal LitigationRecoveryRatePercentage
);

public record CreateLitigationCaseRequest(
    int CustomerId,
    string CustomerName,
    string CustomerRfc,
    string LawFirmOrAttorneyName,
    string CourtJurisdiction,
    string DocketNumber,
    decimal TotalDebtClaimedMxn,
    decimal InterestRateMoratoriaMonthlyPercentage,
    DateTime FilingDateUtc,
    string LegalStrategyNotes,
    List<AttachInvoiceItemDto>? InvoicesToAttach
);

public record AttachInvoiceItemDto(
    int InvoiceId,
    string InvoiceSeries,
    string InvoiceFolio,
    string FiscalUuid,
    DateTime EmissionDateUtc,
    DateTime DueDateUtc,
    decimal InvoicedAmountMxn,
    decimal OutstandingBalanceMxn,
    int OverdueDaysCount
);

public record UpdateLitigationStageRequest(
    string NewStage,
    string ActionNotes,
    DateTime ActionDateUtc
);

public record RegisterPrecautionaryEmbargoRequest(
    string AssetType,
    string AssetDescription,
    decimal EstimatedAssetValueMxn,
    DateTime EmbargoDateUtc,
    string OfficialActuatorName,
    string DepositaryTrusteeName,
    string CourtOrderFolio
);

public record ReleasePrecautionaryEmbargoRequest(
    string ReleaseCourtOrderFolio,
    string JustificationReason,
    DateTime ReleaseDateUtc
);

public record CreateRestructuredDebtAgreementRequest(
    int? LitigationCaseId,
    int CustomerId,
    string CustomerName,
    string AgreementType,
    decimal OriginalTotalDebtMxn,
    decimal AgreedDiscountQuitaMxn,
    int InstallmentsCount,
    string PaymentFrequency,
    DateTime FirstDueDateUtc,
    bool IsPromissoryNoteBacked,
    string CourtAgreementFolio
);

public record RecordPromissoryNotePaymentRequest(
    int InstallmentId,
    decimal PaidAmountMxn,
    DateTime PaymentDateUtc,
    string BankDepositReference
);

public record SuspendAgreementRequest(
    string SuspensionReason,
    DateTime SuspensionDateUtc
);

public record AuthorizeDebtWriteOffRequest(
    int CustomerId,
    string CustomerName,
    int InvoiceId,
    string InvoiceFolio,
    decimal OutstandingAmountMxn,
    string UncollectibleReason,
    bool TaxDeductionApproved,
    string AccountingJournalEntryFolio,
    string AuthorizedByUser,
    string Notes
);

public class CreateLitigationCaseValidator : AbstractValidator<CreateLitigationCaseRequest>
{
    public CreateLitigationCaseValidator()
    {
        RuleFor(x => x.CustomerId).GreaterThan(0).WithMessage("El cliente demandado es obligatorio.");
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(200).WithMessage("La razón social del cliente es obligatoria.");
        RuleFor(x => x.CustomerRfc).NotEmpty().Length(12, 13).WithMessage("El RFC del deudor debe contener 12 o 13 caracteres.");
        RuleFor(x => x.CourtJurisdiction).NotEmpty().MaximumLength(250).WithMessage("El juzgado de radicación es obligatorio.");
        RuleFor(x => x.DocketNumber).NotEmpty().MaximumLength(100).WithMessage("El número de expediente judicial es obligatorio.");
        RuleFor(x => x.TotalDebtClaimedMxn).GreaterThan(0).WithMessage("El monto de deuda demandada debe ser mayor a cero.");
        RuleFor(x => x.InterestRateMoratoriaMonthlyPercentage).GreaterThanOrEqualTo(0).LessThanOrEqualTo(20).WithMessage("La tasa moratoria mensual debe oscilar entre 0% y 20%.");
    }
}

public class UpdateLitigationStageValidator : AbstractValidator<UpdateLitigationStageRequest>
{
    private static readonly string[] AllowedStages = new[]
    {
        "DemandDrafted", "FiledInCourt", "NotificationServed", "EmbargoExecuted", 
        "HearingScheduled", "SentenceAwarded", "JudicialSettlement", "ClosedRecovered", "ClosedUncollectibleWriteOff"
    };

    public UpdateLitigationStageValidator()
    {
        RuleFor(x => x.NewStage)
            .NotEmpty()
            .Must(s => AllowedStages.Contains(s))
            .WithMessage("La etapa procesal especificada no es válida.");
        RuleFor(x => x.ActionNotes).NotEmpty().MaximumLength(1000).WithMessage("La nota de actuación procesal es obligatoria.");
    }
}

public class RegisterPrecautionaryEmbargoValidator : AbstractValidator<RegisterPrecautionaryEmbargoRequest>
{
    private static readonly string[] AllowedAssetTypes = new[]
    {
        "BankAccounts", "RealEstateProperty", "MotorVehicles", "InventoryStock", "IndustrialMachinery", "ThirdPartyAccountsReceivable"
    };

    public RegisterPrecautionaryEmbargoValidator()
    {
        RuleFor(x => x.AssetType)
            .NotEmpty()
            .Must(t => AllowedAssetTypes.Contains(t))
            .WithMessage("El tipo de bien embargado no es válido.");
        RuleFor(x => x.AssetDescription).NotEmpty().MaximumLength(500).WithMessage("La descripción del bien embargado es obligatoria.");
        RuleFor(x => x.EstimatedAssetValueMxn).GreaterThan(0).WithMessage("El valor estimado del bien embargado debe ser mayor a cero.");
        RuleFor(x => x.CourtOrderFolio).NotEmpty().MaximumLength(100).WithMessage("El oficio o mandamiento judicial de embargo es obligatorio.");
    }
}

public class ReleasePrecautionaryEmbargoValidator : AbstractValidator<ReleasePrecautionaryEmbargoRequest>
{
    public ReleasePrecautionaryEmbargoValidator()
    {
        RuleFor(x => x.ReleaseCourtOrderFolio).NotEmpty().MaximumLength(100).WithMessage("El mandamiento judicial de levantamiento de embargo es obligatorio.");
        RuleFor(x => x.JustificationReason).NotEmpty().MaximumLength(500).WithMessage("El motivo o acuerdo de levantamiento es obligatorio.");
    }
}

public class CreateRestructuredDebtAgreementValidator : AbstractValidator<CreateRestructuredDebtAgreementRequest>
{
    private static readonly string[] AllowedFrequencies = new[] { "Weekly", "Biweekly", "Monthly" };
    private static readonly string[] AllowedTypes = new[] { "ExtrajudicialPaymentPlan", "JudicialCourtSettlement", "BankruptcyMediationAgreement" };

    public CreateRestructuredDebtAgreementValidator()
    {
        RuleFor(x => x.CustomerId).GreaterThan(0).WithMessage("El cliente es obligatorio.");
        RuleFor(x => x.AgreementType)
            .NotEmpty()
            .Must(t => AllowedTypes.Contains(t))
            .WithMessage("El tipo de convenio de adeudo no es válido.");
        RuleFor(x => x.OriginalTotalDebtMxn).GreaterThan(0).WithMessage("El adeudo original debe ser mayor a cero.");
        RuleFor(x => x.AgreedDiscountQuitaMxn).GreaterThanOrEqualTo(0).WithMessage("La quita o descuento no puede ser negativa.");
        RuleFor(x => x.InstallmentsCount).InclusiveBetween(1, 36).WithMessage("El número de cuotas debe situarse entre 1 y 36.");
        RuleFor(x => x.PaymentFrequency)
            .NotEmpty()
            .Must(f => AllowedFrequencies.Contains(f))
            .WithMessage("La frecuencia de pago debe ser Weekly, Biweekly o Monthly.");
    }
}

public class RecordPromissoryNotePaymentValidator : AbstractValidator<RecordPromissoryNotePaymentRequest>
{
    public RecordPromissoryNotePaymentValidator()
    {
        RuleFor(x => x.InstallmentId).GreaterThan(0).WithMessage("La cuota o pagaré a amortizar es obligatoria.");
        RuleFor(x => x.PaidAmountMxn).GreaterThan(0).WithMessage("El importe abonado debe ser mayor a cero.");
        RuleFor(x => x.BankDepositReference).NotEmpty().MaximumLength(100).WithMessage("La referencia del depósito o transferencia bancaria es obligatoria.");
    }
}

public class SuspendAgreementValidator : AbstractValidator<SuspendAgreementRequest>
{
    public SuspendAgreementValidator()
    {
        RuleFor(x => x.SuspensionReason).NotEmpty().MaximumLength(500).WithMessage("El motivo de rescisión o suspensión por incumplimiento es obligatorio.");
    }
}

public class AuthorizeDebtWriteOffValidator : AbstractValidator<AuthorizeDebtWriteOffRequest>
{
    private static readonly string[] AllowedReasons = new[]
    {
        "PrescriptionLawLimit", "DebtorInsolvencyBankruptcy", "CostExceedsDebtThreshold", "CourtSentenceDenial", "CommercialSettlementDiscountQuita"
    };

    public AuthorizeDebtWriteOffValidator()
    {
        RuleFor(x => x.CustomerId).GreaterThan(0).WithMessage("El cliente es obligatorio.");
        RuleFor(x => x.InvoiceId).GreaterThan(0).WithMessage("La factura a castigar es obligatoria.");
        RuleFor(x => x.OutstandingAmountMxn).GreaterThan(0).WithMessage("El saldo incobrable a castigar debe ser mayor a cero.");
        RuleFor(x => x.UncollectibleReason)
            .NotEmpty()
            .Must(r => AllowedReasons.Contains(r))
            .WithMessage("La causa de incobrabilidad / quebranto fiscal especificada no es válida.");
        RuleFor(x => x.AuthorizedByUser).NotEmpty().MaximumLength(100).WithMessage("El usuario autorizador con facultades fiscales es obligatorio.");
    }
}
