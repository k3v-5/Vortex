using System;
using FluentValidation;
using Vortex.Application.Features.Treasury.DTOs;

namespace Vortex.Application.Features.Treasury.Validators;

public class CreateCorporateBankAccountRequestValidator : AbstractValidator<CreateCorporateBankAccountRequest>
{
    public CreateCorporateBankAccountRequestValidator()
    {
        RuleFor(x => x.AccountNumber)
            .NotEmpty().WithMessage("El número de cuenta bancaria es obligatorio.")
            .MaximumLength(50).WithMessage("El número de cuenta no puede exceder 50 caracteres.");

        RuleFor(x => x.ClabeNumber)
            .NotEmpty().WithMessage("La clave interbancaria (CLABE) es obligatoria.")
            .Length(18).WithMessage("La CLABE interbancaria debe tener exactamente 18 dígitos.")
            .Matches(@"^\d{18}$").WithMessage("La CLABE interbancaria debe componerse exclusivamente de dígitos numéricos.");

        RuleFor(x => x.BankKey)
            .NotEmpty().WithMessage("La clave de banco es obligatoria.")
            .MaximumLength(50);

        RuleFor(x => x.BankName)
            .NotEmpty().WithMessage("El nombre de la institución bancaria es obligatorio.")
            .MaximumLength(100);

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("La moneda de la cuenta es obligatoria.")
            .Length(3).WithMessage("La moneda debe expresarse en código ISO de 3 caracteres (ej. MXN, USD).");
    }
}

public class UpdateCorporateBankAccountRequestValidator : AbstractValidator<UpdateCorporateBankAccountRequest>
{
    public UpdateCorporateBankAccountRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El identificador de la cuenta bancaria debe ser positivo.");
    }
}

public class RegisterBankMovementRequestValidator : AbstractValidator<RegisterBankMovementRequest>
{
    public RegisterBankMovementRequestValidator()
    {
        RuleFor(x => x.CorporateBankAccountId)
            .GreaterThan(0).WithMessage("Debe asociarse a una cuenta bancaria corporativa válida.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("El monto del movimiento debe ser estrictamente positivo.");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("La divisa del movimiento es obligatoria.")
            .Length(3);

        RuleFor(x => x.ReferenceNumber)
            .NotEmpty().WithMessage("El número de referencia o rastreo bancario es obligatorio.");
    }
}

public class TransferBetweenAccountsRequestValidator : AbstractValidator<TransferBetweenAccountsRequest>
{
    public TransferBetweenAccountsRequestValidator()
    {
        RuleFor(x => x.SourceAccountId)
            .GreaterThan(0).WithMessage("La cuenta bancaria origen es obligatoria.");

        RuleFor(x => x.DestinationAccountId)
            .GreaterThan(0).WithMessage("La cuenta bancaria destino es obligatoria.")
            .Must((req, dest) => dest != req.SourceAccountId)
            .WithMessage("La cuenta destino debe ser distinta a la cuenta de origen.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("El monto de traspaso debe ser superior a cero.");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("La divisa del traspaso es obligatoria.");

        RuleFor(x => x.Concept)
            .NotEmpty().WithMessage("El concepto de traspaso es obligatorio.");
    }
}

public class CreateReconciliationBatchRequestValidator : AbstractValidator<CreateReconciliationBatchRequest>
{
    public CreateReconciliationBatchRequestValidator()
    {
        RuleFor(x => x.CorporateBankAccountId)
            .GreaterThan(0).WithMessage("La cuenta bancaria corporativa es obligatoria.");

        RuleFor(x => x.FiscalYear)
            .InclusiveBetween(2000, 2100).WithMessage("El año fiscal debe estar en el rango válido 2000-2100.");

        RuleFor(x => x.MonthNumber)
            .InclusiveBetween(1, 12).WithMessage("El número de mes debe estar entre 1 y 12.");
    }
}

public class ApproveReconciliationBatchRequestValidator : AbstractValidator<ApproveReconciliationBatchRequest>
{
    public ApproveReconciliationBatchRequestValidator()
    {
        RuleFor(x => x.BatchId)
            .GreaterThan(0).WithMessage("El identificador del lote de conciliación es obligatorio.");

        RuleFor(x => x.ApprovedBy)
            .NotEmpty().WithMessage("El usuario aprobador es obligatorio.");
    }
}

public class UpsertCashFlowBudgetRequestValidator : AbstractValidator<UpsertCashFlowBudgetRequest>
{
    public UpsertCashFlowBudgetRequestValidator()
    {
        RuleFor(x => x.ConceptCode)
            .NotEmpty().WithMessage("El código del concepto de flujo de efectivo es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.ConceptName)
            .NotEmpty().WithMessage("El nombre del concepto de flujo es obligatorio.")
            .MaximumLength(150);

        RuleFor(x => x.ProjectedMonthlyBudget)
            .GreaterThanOrEqualTo(0).WithMessage("El presupuesto proyectado no puede ser negativo.");
    }
}

public class GenerateTreasuryDispersalLayoutRequestValidator : AbstractValidator<GenerateTreasuryDispersalLayoutRequest>
{
    public GenerateTreasuryDispersalLayoutRequestValidator()
    {
        RuleFor(x => x.CorporateBankAccountId)
            .GreaterThan(0).WithMessage("Debe seleccionarse una cuenta bancaria origen para el layout.");

        RuleFor(x => x.BankDestinationProtocol)
            .NotEmpty().WithMessage("El protocolo o formato bancario destino es obligatorio (ej. BANORTE_PAYW, BBVA_CASH, SANTANDER_ENLACE).");

        RuleFor(x => x.MovementIds)
            .NotEmpty().WithMessage("Debe seleccionarse al menos un movimiento o transacción para el layout de dispersión.");
    }
}

public class RegisterWorkerDisabilityRequestValidator : AbstractValidator<RegisterWorkerDisabilityRequest>
{
    public RegisterWorkerDisabilityRequestValidator()
    {
        RuleFor(x => x.CertificateFolioImss)
            .NotEmpty().WithMessage("El folio del certificado médico IMSS es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El trabajador es obligatorio.");

        RuleFor(x => x.EmployeeName)
            .NotEmpty().WithMessage("El nombre del trabajador es obligatorio.");

        RuleFor(x => x.Nss)
            .NotEmpty().WithMessage("El Número de Seguridad Social (NSS) es obligatorio.")
            .Length(11).WithMessage("El NSS debe contener exactamente 11 dígitos.")
            .Matches(@"^\d{11}$").WithMessage("El NSS debe ser numérico.");

        RuleFor(x => x.DaysAuthorized)
            .GreaterThan(0).WithMessage("Los días autorizados de incapacidad deben ser al menos 1 día.");

        RuleFor(x => x.StartDate)
            .LessThanOrEqualTo(x => x.EndDate).WithMessage("La fecha de inicio debe ser menor o igual a la fecha de término.");
    }
}
