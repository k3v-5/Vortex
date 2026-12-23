using System;
using System.Collections.Generic;
using FluentValidation;

namespace Vortex.Application.Dtos;

public record FinancialFactoringContractDto(
    int Id,
    int CompanyId,
    string Folio,
    int FactoringInstitutionId,
    string FactoringInstitutionName,
    string FactoringInstitutionRfc,
    string FactoringType,
    string ContractNumber,
    decimal DiscountRatePercentage,
    decimal RetentionReservePercentage,
    decimal BankCommissionPercentage,
    decimal TotalAssignedInvoicesAmount,
    decimal TotalFinancedAmount,
    decimal TotalInterestAmount,
    decimal TotalBankCommissionAmount,
    decimal TotalReserveAmount,
    int OwnBankAccountId,
    string OwnBankAccountNumber,
    int FactoringBankAccountId,
    string FactoringBankAccountNumber,
    string ContractStatus,
    DateTime ContractDateUtc,
    DateTime? SettlementDateUtc,
    bool IsAuthorized,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string AuditDigestSha256,
    int AssignedInvoicesCount,
    DateTime CreatedAtUtc
);

public record FactoringInvoiceAssignmentDto(
    int Id,
    int CompanyId,
    int FinancialFactoringContractId,
    int InvoiceId,
    string InvoiceSeries,
    string InvoiceFolio,
    string InvoiceUuid,
    int CustomerId,
    string CustomerName,
    string CustomerRfc,
    decimal InvoiceTotal,
    decimal FinancedAmount,
    decimal InterestAmount,
    decimal ReserveAmount,
    DateTime AssignmentDateUtc,
    string Status,
    int ParcialidadNumber
);

public record ClientBankDepositDto(
    int Id,
    int CompanyId,
    string DepositFolio,
    string BankMovementReference,
    DateTime DepositDateUtc,
    int BankAccountId,
    string BankName,
    string BankAccountNumber,
    int CustomerId,
    string CustomerName,
    string CustomerRfc,
    decimal TotalDepositAmount,
    decimal AvailableBalance,
    decimal AppliedAmount,
    string DepositType,
    string Currency,
    decimal ExchangeRate,
    string ReconciliationStatus,
    string DigitalSignatureSha256,
    string Token,
    string? Notes,
    int ApplicationsCount,
    int DocumentsCount,
    DateTime CreatedAtUtc
);

public record ClientPaymentApplicationDto(
    int Id,
    int CompanyId,
    int ClientBankDepositId,
    int InvoiceId,
    string InvoiceUuid,
    string InvoiceSeries,
    string InvoiceFolio,
    int? PaymentReceiptComplementId,
    int InstallmentNumber,
    decimal PreviousBalanceAmount,
    decimal AmountPaid,
    decimal OutstandingBalance,
    decimal CommissionDeductionAmount,
    string TaxTreatmentCode,
    DateTime ApplicationDateUtc,
    string Currency,
    decimal ExchangeRate,
    string Status,
    string? FiscalReceiptUuid,
    string AuditSha256
);

public record ClientDepositDocumentDto(
    int Id,
    int CompanyId,
    int ClientBankDepositId,
    string FileName,
    string FileExtension,
    string StoragePath,
    string DocumentType,
    long FileSizeBytes,
    string FileSha256,
    string ContentType,
    DateTime CreatedAtUtc
);

public record FactoringAuditLogDto(
    int Id,
    int CompanyId,
    int? FinancialFactoringContractId,
    int? ClientBankDepositId,
    int? ClientPaymentApplicationId,
    string ActionType,
    string Description,
    DateTime EventTimestampUtc,
    string IntegrityHash,
    string PerformedBy
);

public record FactoringSummaryMetricsDto(
    int TotalActiveContracts,
    decimal TotalFinancedPortfolioAmount,
    decimal TotalRetainedReservesAmount,
    int TotalPendingDepositsCount,
    decimal TotalUnallocatedDepositBalance,
    int TotalPaymentApplicationsMonthCount,
    decimal TotalCollectedMonthAmount
);

public record AssignInvoiceItemDto(
    int InvoiceId,
    string InvoiceSeries,
    string InvoiceFolio,
    string InvoiceUuid,
    int CustomerId,
    string CustomerName,
    string CustomerRfc,
    decimal InvoiceTotal
);

public record CreateFactoringContractRequest(
    int FactoringInstitutionId,
    string FactoringInstitutionName,
    string FactoringInstitutionRfc,
    string FactoringType, 
    string ContractNumber,
    decimal DiscountRatePercentage,
    decimal RetentionReservePercentage,
    decimal BankCommissionPercentage,
    int OwnBankAccountId,
    string OwnBankAccountNumber,
    int FactoringBankAccountId,
    string FactoringBankAccountNumber,
    List<AssignInvoiceItemDto> Invoices
);

public record AuthorizeFactoringContractRequest(
    int ContractId,
    string? Notes
);

public record CreateClientBankDepositRequest(
    string BankMovementReference,
    DateTime DepositDate,
    int BankAccountId,
    string BankName,
    string BankAccountNumber,
    int CustomerId,
    string CustomerName,
    string CustomerRfc,
    decimal TotalDepositAmount,
    string DepositType, 
    string Currency,    
    decimal ExchangeRate,
    string? Notes
);

public record ApplyInvoicePaymentItemDto(
    int InvoiceId,
    string InvoiceUuid,
    string InvoiceSeries,
    string InvoiceFolio,
    decimal PreviousBalance,
    decimal AmountToApply,
    decimal CommissionDeduction
);

public record ApplyPaymentToInvoicesRequest(
    int ClientBankDepositId,
    List<ApplyInvoicePaymentItemDto> InvoicesToApply
);

public record AttachDepositDocumentRequest(
    int ClientBankDepositId,
    string FileName,
    string DocumentType,
    long FileSizeBytes,
    string FileSha256,
    string StoragePath,
    string ContentType
);

public class CreateFactoringContractValidator : AbstractValidator<CreateFactoringContractRequest>
{
    public CreateFactoringContractValidator()
    {
        RuleFor(x => x.FactoringInstitutionId).GreaterThan(0).WithMessage("Debe especificar la institución financiera o factorista.");
        RuleFor(x => x.FactoringInstitutionName).NotEmpty().MaximumLength(200).WithMessage("El nombre del factorista es requerido.");
        RuleFor(x => x.FactoringInstitutionRfc).NotEmpty().Matches(@"^[A-Z&Ñ]{3,4}[0-9]{6}[A-Z0-9]{3}$").WithMessage("El RFC de la entidad financiera no tiene un formato válido.");
        RuleFor(x => x.FactoringType).Must(t => t == "SIN_RECURSO" || t == "CON_RECURSO").WithMessage("El tipo de factoraje debe ser SIN_RECURSO o CON_RECURSO.");
        RuleFor(x => x.ContractNumber).NotEmpty().MaximumLength(100).WithMessage("El número de contrato bancario es obligatorio.");
        RuleFor(x => x.DiscountRatePercentage).GreaterThanOrEqualTo(0m).LessThan(100m).WithMessage("La tasa de descuento debe ser entre 0% y 100%.");
        RuleFor(x => x.RetentionReservePercentage).GreaterThanOrEqualTo(0m).LessThan(100m).WithMessage("La reserva retenida debe ser entre 0% y 100%.");
        RuleFor(x => x.OwnBankAccountNumber).NotEmpty().WithMessage("La cuenta receptora propia es obligatoria.");
        RuleFor(x => x.Invoices).NotEmpty().WithMessage("Debe incluir al menos una factura fiscal para ceder al contrato.");
    }
}

public class AuthorizeFactoringContractValidator : AbstractValidator<AuthorizeFactoringContractRequest>
{
    public AuthorizeFactoringContractValidator()
    {
        RuleFor(x => x.ContractId).GreaterThan(0).WithMessage("El ID del contrato de factoraje es inválido.");
    }
}

public class CreateClientBankDepositValidator : AbstractValidator<CreateClientBankDepositRequest>
{
    public CreateClientBankDepositValidator()
    {
        RuleFor(x => x.BankMovementReference).NotEmpty().MaximumLength(100).WithMessage("La referencia bancaria o clave de rastreo SPEI es obligatoria.");
        RuleFor(x => x.BankAccountId).GreaterThan(0).WithMessage("Debe seleccionar la cuenta bancaria interna recaudadora.");
        RuleFor(x => x.BankName).NotEmpty().MaximumLength(100).WithMessage("El nombre de la institución bancaria es obligatorio.");
        RuleFor(x => x.BankAccountNumber).NotEmpty().MaximumLength(50).WithMessage("El número de cuenta bancaria es obligatorio.");
        RuleFor(x => x.CustomerId).GreaterThan(0).WithMessage("Debe asociar un cliente emisor del pago.");
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(200).WithMessage("El nombre o razón social del cliente es requerido.");
        RuleFor(x => x.TotalDepositAmount).GreaterThan(0m).WithMessage("El importe total del depósito bancario debe ser estrictamente mayor a cero.");
        RuleFor(x => x.DepositType).NotEmpty().Must(t => t == "SPEI" || t == "CHEQUE" || t == "VENTANILLA" || t == "TRANSFERENCIA" || t == "FACTORAJE_LIQUIDACION").WithMessage("Tipo de depósito no válido.");
        RuleFor(x => x.Currency).Must(c => c == "MXN" || c == "USD").WithMessage("La moneda debe ser MXN o USD.");
        RuleFor(x => x.ExchangeRate).GreaterThan(0m).WithMessage("El tipo de cambio debe ser superior a cero.");
    }
}

public class ApplyPaymentToInvoicesValidator : AbstractValidator<ApplyPaymentToInvoicesRequest>
{
    public ApplyPaymentToInvoicesValidator()
    {
        RuleFor(x => x.ClientBankDepositId).GreaterThan(0).WithMessage("El ID del depósito bancario es obligatorio.");
        RuleFor(x => x.InvoicesToApply).NotEmpty().WithMessage("Debe seleccionar al menos una factura para aplicar el pago.");
        RuleForEach(x => x.InvoicesToApply).ChildRules(inv =>
        {
            inv.RuleFor(i => i.InvoiceId).GreaterThan(0).WithMessage("El ID de la factura es inválido.");
            inv.RuleFor(i => i.InvoiceUuid).NotEmpty().Length(36).WithMessage("El UUID fiscal de la factura debe tener 36 caracteres.");
            inv.RuleFor(i => i.AmountToApply).GreaterThan(0m).WithMessage("El monto a aplicar debe ser mayor a cero.");
            inv.RuleFor(i => i.PreviousBalance).GreaterThanOrEqualTo(0m).WithMessage("El saldo anterior no puede ser negativo.");
        });
    }
}

public class AttachDepositDocumentValidator : AbstractValidator<AttachDepositDocumentRequest>
{
    public AttachDepositDocumentValidator()
    {
        RuleFor(x => x.ClientBankDepositId).GreaterThan(0).WithMessage("El ID del depósito bancario es obligatorio.");
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(255).WithMessage("El nombre del archivo es obligatorio.");
        RuleFor(x => x.DocumentType).NotEmpty().WithMessage("El tipo de documento digitalizado es requerido.");
        RuleFor(x => x.FileSizeBytes).GreaterThan(0).WithMessage("El archivo no puede estar vacío.");
        RuleFor(x => x.FileSha256).NotEmpty().Length(64).WithMessage("El hash Integridad de integridad del documento es obligatorio.");
    }
}
