using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateBankInternalTransferRequestValidator : AbstractValidator<CreateBankInternalTransferRequest>
{
    public CreateBankInternalTransferRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.SourceBankAccountId).GreaterThan(0).WithMessage("La cuenta bancaria origen es obligatoria.");
        RuleFor(x => x.DestinationBankAccountId).GreaterThan(0).WithMessage("La cuenta bancaria destino es obligatoria.");
        RuleFor(x => x.DestinationBankAccountId).NotEqual(x => x.SourceBankAccountId)
            .WithMessage("La cuenta destino debe ser diferente a la cuenta origen.");
        RuleFor(x => x.TransferAmount).GreaterThan(0).WithMessage("El importe a transferir debe ser mayor a cero.");
        RuleFor(x => x.Concept).NotEmpty().MaximumLength(250).WithMessage("El concepto de traspaso es obligatorio.");
        RuleFor(x => x.PurposeCategory).NotEmpty().WithMessage("La categoría del traspaso es obligatoria.");
    }
}

public class ImportBankStatementRequestValidator : AbstractValidator<ImportBankStatementRequest>
{
    public ImportBankStatementRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.BankAccountId).GreaterThan(0).WithMessage("La cuenta bancaria es obligatoria.");
        RuleFor(x => x.PeriodYear).InclusiveBetween(2000, 2100).WithMessage("Año de periodo no válido.");
        RuleFor(x => x.PeriodMonth).InclusiveBetween(1, 12).WithMessage("Mes de periodo no válido.");
        RuleFor(x => x.SourceFileName).NotEmpty().WithMessage("El nombre de archivo extracto es obligatorio.");
        RuleFor(x => x.Items).NotNull().WithMessage("El extracto debe contener al menos un movimiento.");
    }
}

public class RegisterBankBeneficiaryAccountRequestValidator : AbstractValidator<RegisterBankBeneficiaryAccountRequest>
{
    public RegisterBankBeneficiaryAccountRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.BeneficiaryName).NotEmpty().MaximumLength(200).WithMessage("El nombre del beneficiario es obligatorio.");
        RuleFor(x => x.BeneficiaryRfc).NotEmpty().Matches(@"^[A-Z&Ñ]{3,4}\d{6}[A-V1-9][A-Z1-9][0-9A]$")
            .WithMessage("El RFC del beneficiario no cumple con el formato oficial SAT.");
        RuleFor(x => x.Clabe18Digits).NotEmpty().Length(18).Matches(@"^\d{18}$")
            .WithMessage("La CLABE interbancaria debe tener exactamente 18 dígitos numéricos.");
        RuleFor(x => x.InstitutionName).NotEmpty().WithMessage("El nombre de la institución financiera es obligatorio.");
    }
}

public class GenerateDisbursementLayoutRequestValidator : AbstractValidator<GenerateDisbursementLayoutRequest>
{
    public GenerateDisbursementLayoutRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.SourceBankAccountId).GreaterThan(0).WithMessage("La cuenta bancaria origen es obligatoria.");
        RuleFor(x => x.BankFormatCode).NotEmpty().WithMessage("El formato bancario de layout es obligatorio.");
        RuleFor(x => x.BeneficiaryAccountIds).NotEmpty().WithMessage("Debe incluir al menos una cuenta de beneficiario para la dispersión.");
    }
}

public class CloseBankConciliationRequestValidator : AbstractValidator<CloseBankConciliationRequest>
{
    public CloseBankConciliationRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.BankAccountId).GreaterThan(0).WithMessage("La cuenta bancaria es obligatoria.");
        RuleFor(x => x.PeriodCode).NotEmpty().Matches(@"^\d{4}-(0[1-9]|1[0-2])$")
            .WithMessage("El formato de periodo debe ser YYYY-MM.");
        RuleFor(x => x.ClosedByUsername).NotEmpty().WithMessage("El usuario que cierra la conciliación es obligatorio.");
    }
}
