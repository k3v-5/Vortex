using System;
using FluentValidation;
using Vortex.Application.Features.BeneficiaryMaster.Dtos;

namespace Vortex.Application.Features.BeneficiaryMaster.Validators;

public class CreateBeneficiaryMasterRequestValidator : AbstractValidator<CreateBeneficiaryMasterRequest>
{
    public CreateBeneficiaryMasterRequestValidator()
    {
        RuleFor(x => x.LegalName)
            .NotEmpty().WithMessage("La razón social o nombre legal del beneficiario es obligatorio.")
            .MaximumLength(250).WithMessage("La razón social no puede exceder 250 caracteres.");

        RuleFor(x => x.TaxId)
            .NotEmpty().WithMessage("El RFC es requerido")
            .Must(t => string.IsNullOrEmpty(t) || (t.Trim().Length >= 12 && t.Trim().Length <= 13))
            .WithMessage("El RFC no corresponde a una persona moral o física.");

        RuleFor(x => x)
            .Custom((req, context) =>
            {
                if (string.IsNullOrWhiteSpace(req.TaxId)) return;
                var cleanTaxId = req.TaxId.Trim().ToUpperInvariant();
                if (cleanTaxId.Length < 12 || cleanTaxId.Length > 13) return;

                if (cleanTaxId.Length == 13)
                {
                    if (cleanTaxId != "XEXX010101000" && cleanTaxId != "XAXX010101000")
                    {
                        if (req.PersonType == "MORAL")
                        {
                            context.AddFailure("TaxId", "El RFC registrado no es válido o no corresponde a una persona moral, verifique bien la información y vuelva a capturar.");
                            return;
                        }

                        if (!ValidateRfcDate(cleanTaxId, isPersonaFisica: true))
                        {
                            context.AddFailure("TaxId", "El RFC de la persona física no contiene una fecha válida en sus datos, verifique bien la información y vuelva a capturar.");
                        }
                    }
                }
                else if (cleanTaxId.Length == 12)
                {
                    if (req.PersonType == "FISICA")
                    {
                        context.AddFailure("TaxId", "El RFC registrado no es válido o no corresponde a una persona física, verifique bien la información y vuelva a capturar.");
                        return;
                    }

                    if (!ValidateRfcDate(cleanTaxId, isPersonaFisica: false))
                    {
                        context.AddFailure("TaxId", "El RFC de la persona moral no contiene una fecha válida en sus datos, verifique bien la información y vuelva a capturar.");
                    }
                }
            });

        RuleFor(x => x)
            .Must(x => !x.IsCustomer || (x.TimbrarCcpIngreso || x.TimbrarCcpTraslado))
            .WithMessage("Timbrado Ingreso o Traslado es requerido. Si el Beneficiario es tipo cliente debe especificar si su timbrado será tipo ingreso, o traslado o ambos.");

        RuleFor(x => x)
            .Must(x => x.Nationality == "MÉXICO" || x.Nationality == "MEXICANA" || !string.IsNullOrWhiteSpace(x.ForeignTaxId))
            .WithMessage("El registro tributario es requerido");

        RuleFor(x => x.PersonType)
            .Must(p => p == "FISICA" || p == "MORAL")
            .WithMessage("El tipo de persona debe ser 'FISICA' o 'MORAL'.");

        RuleFor(x => x.PostalCode)
            .NotEmpty().WithMessage("El código postal del domicilio fiscal es obligatorio.")
            .Length(5).WithMessage("El código postal debe contener exactamente 5 dígitos.");

        RuleFor(x => x.CreditDays)
            .GreaterThanOrEqualTo(0).WithMessage("Los días de crédito no pueden ser negativos.");
    }

    private static bool ValidateRfcDate(string cleanRfc, bool isPersonaFisica)
    {
        try
        {
            if (isPersonaFisica)
            {
                if (cleanRfc.Length != 13) return false;
                string day = cleanRfc.Substring(8, 2);
                string month = cleanRfc.Substring(6, 2);
                string year = cleanRfc.Substring(4, 2);
                return DateTime.TryParse($"{day}/{month}/{year}", out _);
            }
            else
            {
                if (cleanRfc.Length != 12) return false;
                string day = cleanRfc.Substring(7, 2);
                string month = cleanRfc.Substring(5, 2);
                string year = cleanRfc.Substring(3, 2);
                return DateTime.TryParse($"{day}/{month}/{year}", out _);
            }
        }
        catch
        {
            return false;
        }
    }
}

public class UpdateBeneficiaryMasterRequestValidator : AbstractValidator<UpdateBeneficiaryMasterRequest>
{
    public UpdateBeneficiaryMasterRequestValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El ID del beneficiario debe ser válido.");

        RuleFor(x => x.LegalName)
            .NotEmpty().WithMessage("La razón social no puede quedar vacía.");

        RuleFor(x => x.Status)
            .Must(s => s == "ACTIVO" || s == "INACTIVO" || s == "BLOQUEADO_FISCAL" || s == "EN_REVISION")
            .WithMessage("El estado especificado no es válido.");
    }
}

public class CreateBeneficiaryBankAccountRequestValidator : AbstractValidator<CreateBeneficiaryBankAccountRequest>
{
    public CreateBeneficiaryBankAccountRequestValidator()
    {
        RuleFor(x => x.BeneficiaryId)
            .GreaterThan(0).WithMessage("Debe asociar la cuenta a un beneficiario válido.");

        RuleFor(x => x.BankName)
            .NotEmpty().WithMessage("El nombre de la institución bancaria es obligatorio.");

        RuleFor(x => x.BankCodeSat)
            .NotEmpty().WithMessage("La clave bancaria del SAT es obligatoria.")
            .Length(3).WithMessage("La clave SAT de la institución debe ser de 3 dígitos (ej. 012 BBVA, 014 Santander).");

        RuleFor(x => x.ClabeNumber)
            .NotEmpty().WithMessage("La cuenta CLABE interbancaria es obligatoria.")
            .Length(18).WithMessage("La cuenta CLABE debe contener exactamente 18 dígitos.");

        RuleFor(x => x.AccountHolderName)
            .NotEmpty().WithMessage("El titular de la cuenta bancaria es obligatorio.");
    }
}

public class VerifyBeneficiaryBankAccountRequestValidator : AbstractValidator<VerifyBeneficiaryBankAccountRequest>
{
    public VerifyBeneficiaryBankAccountRequestValidator()
    {
        RuleFor(x => x.AccountId)
            .GreaterThan(0).WithMessage("El identificador de la cuenta bancaria debe ser válido.");

        RuleFor(x => x.Decision)
            .Must(d => d == "VERIFICADA" || d == "RECHAZADA")
            .WithMessage("La decisión de verificación debe ser 'VERIFICADA' o 'RECHAZADA'.");

        RuleFor(x => x.AuthorizedByUserId)
            .GreaterThan(0).WithMessage("El identificador del usuario auditor es obligatorio.");
    }
}

public class CreateBeneficiaryContactRequestValidator : AbstractValidator<CreateBeneficiaryContactRequest>
{
    public CreateBeneficiaryContactRequestValidator()
    {
        RuleFor(x => x.BeneficiaryId)
            .GreaterThan(0).WithMessage("El beneficiario es obligatorio.");

        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("El nombre completo del contacto es obligatorio.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El correo electrónico del contacto es obligatorio.")
            .EmailAddress().WithMessage("El formato del correo electrónico es inválido.");
    }
}

public class CreateBeneficiaryDocumentRequestValidator : AbstractValidator<CreateBeneficiaryDocumentRequest>
{
    public CreateBeneficiaryDocumentRequestValidator()
    {
        RuleFor(x => x.BeneficiaryId)
            .GreaterThan(0).WithMessage("El beneficiario es obligatorio.");

        RuleFor(x => x.DocumentType)
            .NotEmpty().WithMessage("El tipo de documento es obligatorio.");

        RuleFor(x => x.FileName)
            .NotEmpty().WithMessage("El nombre del archivo es obligatorio.");
    }
}

public class CreateBeneficiaryRouteRateRequestValidator : AbstractValidator<CreateBeneficiaryRouteRateRequest>
{
    public CreateBeneficiaryRouteRateRequestValidator()
    {
        RuleFor(x => x.BeneficiaryId)
            .GreaterThan(0).WithMessage("Para guardar la tarifa, debe guardar el beneficiario primero");

        RuleFor(x => x.OriginLocalityName)
            .NotEmpty().WithMessage("Para guardar la tarifa, es necesario capturar la localidad de Origen");

        RuleFor(x => x.DestinationLocalityName)
            .NotEmpty().WithMessage("Para guardar la tarifa, es necesario capturar la localidad de Destino");

        RuleFor(x => x.RateAmount)
            .GreaterThanOrEqualTo(1m).WithMessage("Para guardar la tarifa, es necesario capturar el importe");

        RuleFor(x => x.ExchangeRate)
            .GreaterThanOrEqualTo(1m).WithMessage("Para guardar la tarifa, es necesario capturar el tipo de cambio");
    }
}


public class SaveContactClassificationRequestValidator : AbstractValidator<SaveContactClassificationRequest>
{
    public SaveContactClassificationRequestValidator()
    {
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("La descripción es obligatoria.")
            .MaximumLength(200);
    }
}

public class SaveCommercialClientLegacyRequestValidator : AbstractValidator<SaveCommercialClientLegacyRequest>
{
    public SaveCommercialClientLegacyRequestValidator()
    {
        RuleFor(x => x.LegalName)
            .NotEmpty().WithMessage("La razón social es obligatoria.")
            .MaximumLength(250);

        RuleFor(x => x.TaxId)
            .NotEmpty().WithMessage("El RFC es obligatorio.")
            .MaximumLength(20);
    }
}
