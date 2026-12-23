using Vortex.Application.Features.ImssAffiliation.DTOs;
using FluentValidation;

namespace Vortex.Application.Features.ImssAffiliation.Validators;

public class CreateImssAffiliationMovementRequestValidator : AbstractValidator<CreateImssAffiliationMovementRequest>
{
    public CreateImssAffiliationMovementRequestValidator()
    {
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El ID del trabajador es obligatorio.");
        RuleFor(x => x.EmployeeCode).NotEmpty().WithMessage("El código del trabajador es obligatorio.").MaximumLength(50);
        RuleFor(x => x.EmployeeFullName).NotEmpty().WithMessage("El nombre completo del trabajador es obligatorio.").MaximumLength(200);
        RuleFor(x => x.Nss).NotEmpty().WithMessage("El Número de Seguridad Social (NSS) es obligatorio.").Length(11).WithMessage("El NSS debe contener exactamente 11 dígitos.");
        RuleFor(x => x.Curp).NotEmpty().WithMessage("La CURP es obligatoria.").Length(18).WithMessage("La CURP debe contener exactamente 18 caracteres.");
        RuleFor(x => x.Rfc).NotEmpty().WithMessage("El RFC es obligatorio.").MinimumLength(12).MaximumLength(13).WithMessage("El RFC debe contener 12 o 13 caracteres.");
        RuleFor(x => x.MovementType).NotEmpty().WithMessage("El tipo de movimiento es obligatorio (ALTA, REINGRESO, BAJA, MODIFICACION_SALARIO).");
        RuleFor(x => x.DailyIntegratedSalary).GreaterThan(0).WithMessage("El Salario Diario Integrado (SDI) debe ser mayor a cero.");
        RuleFor(x => x.BaseSalary).GreaterThan(0).WithMessage("El salario base debe ser mayor a cero.");
        RuleFor(x => x.EmployerRegistration).NotEmpty().WithMessage("El registro patronal ante el IMSS es obligatorio.");
    }
}

public class CreateMedicalDisabilityRequestValidator : AbstractValidator<CreateMedicalDisabilityRequest>
{
    public CreateMedicalDisabilityRequestValidator()
    {
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El ID del trabajador es obligatorio.");
        RuleFor(x => x.CertificateFolio).NotEmpty().WithMessage("El folio de certificado de incapacidad es obligatorio.").MaximumLength(50);
        RuleFor(x => x.DisabilityBranch).NotEmpty().WithMessage("La rama de incapacidad es obligatoria (RIESGO_TRABAJO, ENFERMEDAD_GENERAL, MATERNIDAD, TRAYECTO).");
        RuleFor(x => x.DaysSubsidized).GreaterThan(0).WithMessage("Los días subsidiados deben ser mayores a cero.");
        RuleFor(x => x.MedicalUnit).NotEmpty().WithMessage("La unidad médica o clínica emisora es obligatoria.");
        RuleFor(x => x.EndDate).GreaterThanOrEqualTo(x => x.StartDate).WithMessage("La fecha final de incapacidad debe ser igual o posterior a la fecha inicial.");
    }
}

public class CreateOperatorSalaryCategoryRequestValidator : AbstractValidator<CreateOperatorSalaryCategoryRequest>
{
    public CreateOperatorSalaryCategoryRequestValidator()
    {
        RuleFor(x => x.CategoryCode).NotEmpty().WithMessage("El código de categoría es obligatorio.").MaximumLength(50);
        RuleFor(x => x.CategoryName).NotEmpty().WithMessage("El nombre de categoría es obligatorio.").MaximumLength(150);
        RuleFor(x => x.TripType).NotEmpty().WithMessage("El tipo de viaje asignado es obligatorio.");
        RuleFor(x => x.BaseDailySalary).GreaterThan(0).WithMessage("El salario diario base debe ser mayor a cero.");
        RuleFor(x => x.PerformanceBonusPercentage).GreaterThanOrEqualTo(0).WithMessage("El bono de rendimiento no puede ser negativo.");
    }
}

public class CreatePayrollDeductionConceptRequestValidator : AbstractValidator<CreatePayrollDeductionConceptRequest>
{
    public CreatePayrollDeductionConceptRequestValidator()
    {
        RuleFor(x => x.DeductionCode).NotEmpty().WithMessage("El código del concepto de deducción es obligatorio.").MaximumLength(50);
        RuleFor(x => x.ConceptName).NotEmpty().WithMessage("El nombre del concepto de deducción es obligatorio.").MaximumLength(150);
        RuleFor(x => x.DeductionCategory).NotEmpty().WithMessage("La categoría de deducción es obligatoria.");
    }
}

public class CreateGroupDeductionRuleRequestValidator : AbstractValidator<CreateGroupDeductionRuleRequest>
{
    public CreateGroupDeductionRuleRequestValidator()
    {
        RuleFor(x => x.DeductionConceptId).GreaterThan(0).WithMessage("El concepto de deducción es obligatorio.");
        RuleFor(x => x.TargetGroup).NotEmpty().WithMessage("El grupo laboral objetivo es obligatorio.");
        RuleFor(x => x.RuleType).NotEmpty().WithMessage("El tipo de regla de descuento es obligatorio.");
        RuleFor(x => x.RateValue).GreaterThan(0).WithMessage("El valor del descuento debe ser mayor a cero.");
        RuleFor(x => x.Periodicity).NotEmpty().WithMessage("La periodicidad de descuento es obligatoria.");
    }
}

public class CreateMinimumWageRateRequestValidator : AbstractValidator<CreateMinimumWageRateRequest>
{
    public CreateMinimumWageRateRequestValidator()
    {
        RuleFor(x => x.EffectiveYear).GreaterThan(2000).WithMessage("El año de vigencia debe ser válido.");
        RuleFor(x => x.ZoneType).NotEmpty().WithMessage("La zona geográfica es obligatoria (GENERAL, FRONTERA_NORTE).");
        RuleFor(x => x.DailyWage).GreaterThan(0).WithMessage("El salario mínimo diario debe ser mayor a cero.");
        RuleFor(x => x.UmaDailyValue).GreaterThan(0).WithMessage("El valor diario de la UMA debe ser mayor a cero.");
        RuleFor(x => x.UmiDailyValue).GreaterThan(0).WithMessage("El valor diario de la UMI debe ser mayor a cero.");
    }
}

public class CreateAlimonyPensionOrderRequestValidator : AbstractValidator<CreateAlimonyPensionOrderRequest>
{
    public CreateAlimonyPensionOrderRequestValidator()
    {
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El trabajador demandado es obligatorio.");
        RuleFor(x => x.CourtFileNumber).NotEmpty().WithMessage("El número de expediente judicial u oficio es obligatorio.").MaximumLength(100);
        RuleFor(x => x.JudicialAuthority).NotEmpty().WithMessage("El juzgado o autoridad judicial es obligatoria.").MaximumLength(150);
        RuleFor(x => x.BeneficiaryName).NotEmpty().WithMessage("El nombre de la persona beneficiaria es obligatorio.").MaximumLength(200);
        RuleFor(x => x.PensionCalculationType).NotEmpty().WithMessage("El método de cálculo de pensión es obligatorio.");
        RuleFor(x => x.PercentageOrAmount).GreaterThan(0).WithMessage("El porcentaje o monto de pensión debe ser mayor a cero.");
    }
}


public class SaveLegacyOperatorSalaryAccountCategoryRequestValidator : AbstractValidator<SaveLegacyOperatorSalaryAccountCategoryRequest>
{
    public SaveLegacyOperatorSalaryAccountCategoryRequestValidator()
    {
        RuleFor(x => x.CategoryName).NotEmpty().WithMessage("El nombre es requerido.").MaximumLength(150);
        RuleFor(x => x.AccountingAccountId).NotNull().GreaterThan(0).WithMessage("La cuenta contable es requerida.");
    }
}

public class SaveLegacyOperatorClassificationRequestValidator : AbstractValidator<SaveLegacyOperatorClassificationRequest>
{
    public SaveLegacyOperatorClassificationRequestValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty().WithMessage("Nombre es requerido").MaximumLength(150);
    }
}
