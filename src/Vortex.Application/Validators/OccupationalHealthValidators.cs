using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateDriverMedicalExamDtoValidator : AbstractValidator<CreateDriverMedicalExamDto>
{
    public CreateDriverMedicalExamDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El identificador de empleado es obligatorio.");
        RuleFor(x => x.EmployeeFullName).NotEmpty().MaximumLength(200).WithMessage("El nombre completo del operador o empleado es obligatorio.");
        RuleFor(x => x.EmployeeRfc).NotEmpty().Length(12, 13).WithMessage("El RFC debe contener 12 o 13 caracteres.");
        RuleFor(x => x.EmployeeCurp).NotEmpty().Length(18).WithMessage("La CURP debe contener 18 caracteres alfanuméricos.");
        RuleFor(x => x.Age).InclusiveBetween(18, 80).WithMessage("La edad debe ser entre 18 y 80 años.");
        RuleFor(x => x.SystolicBloodPressure).InclusiveBetween(70, 250).WithMessage("La presión sistólica debe ser entre 70 y 250 mmHg.");
        RuleFor(x => x.DiastolicBloodPressure).InclusiveBetween(40, 160).WithMessage("La presión diastólica debe ser entre 40 y 160 mmHg.");
        RuleFor(x => x.HeartRateBpm).InclusiveBetween(40, 200).WithMessage("La frecuencia cardíaca debe ser entre 40 y 200 bpm.");
        RuleFor(x => x.WeightKg).InclusiveBetween(35.0m, 250.0m).WithMessage("El peso en kilogramos debe estar en un rango válido.");
        RuleFor(x => x.HeightCm).InclusiveBetween(120.0m, 230.0m).WithMessage("La estatura en centímetros debe estar en un rango válido.");
        RuleFor(x => x.ExaminingPhysicianName).NotEmpty().MaximumLength(150).WithMessage("El nombre del médico examinador es obligatorio.");
        RuleFor(x => x.PhysicianProfessionalLicense).NotEmpty().MaximumLength(50).WithMessage("La cédula profesional del médico es obligatoria.");
    }
}

public class AddMedicalExamCriterionDtoValidator : AbstractValidator<AddMedicalExamCriterionDto>
{
    public AddMedicalExamCriterionDtoValidator()
    {
        RuleFor(x => x.CategoryName).NotEmpty().MaximumLength(100).WithMessage("La categoría de evaluación es obligatoria.");
        RuleFor(x => x.CriterionName).NotEmpty().MaximumLength(100).WithMessage("El criterio o rubro evaluado es obligatorio.");
    }
}

public class CreateDrugAlcoholTestDtoValidator : AbstractValidator<CreateDrugAlcoholTestDto>
{
    public CreateDrugAlcoholTestDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El identificador de empleado es obligatorio.");
        RuleFor(x => x.EmployeeFullName).NotEmpty().MaximumLength(200).WithMessage("El nombre del empleado evaluado es obligatorio.");
        RuleFor(x => x.BreathAlcoholLevel).GreaterThanOrEqualTo(0.00m).WithMessage("El nivel de alcohol en aliento no puede ser negativo.");
        RuleFor(x => x.CertifiedLaboratoryName).NotEmpty().MaximumLength(150).WithMessage("El nombre del laboratorio certificado es obligatorio.");
        RuleFor(x => x.ChainOfCustodyFolio).NotEmpty().MaximumLength(50).WithMessage("El folio de la cadena de custodia es obligatorio.");
        RuleFor(x => x.MedicalReviewOfficerName).NotEmpty().MaximumLength(150).WithMessage("El médico revisor (MRO) es obligatorio.");
    }
}

public class CreateOccupationalDisabilityDtoValidator : AbstractValidator<CreateOccupationalDisabilityDto>
{
    public CreateOccupationalDisabilityDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.ImssFolio).NotEmpty().MaximumLength(50).WithMessage("El folio oficial de incapacidad IMSS es obligatorio.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El identificador de empleado es obligatorio.");
        RuleFor(x => x.EmployeeFullName).NotEmpty().MaximumLength(200).WithMessage("El nombre del empleado es obligatorio.");
        RuleFor(x => x.AuthorizedDays).GreaterThan(0).WithMessage("Los días autorizados de incapacidad deben ser mayores a cero.");
        RuleFor(x => x.StartDate).LessThanOrEqualTo(x => x.EndDate).WithMessage("La fecha de inicio debe ser menor o igual a la fecha de término.");
        RuleFor(x => x.MedicalDiagnosisCie10).NotEmpty().MaximumLength(250).WithMessage("El diagnóstico médico con código CIE-10 es obligatorio.");
        RuleFor(x => x.TreatingDoctorName).NotEmpty().MaximumLength(150).WithMessage("El nombre del médico tratante es obligatorio.");
        RuleFor(x => x.ImssClinicNumber).NotEmpty().MaximumLength(100).WithMessage("La clínica o unidad médica IMSS es obligatoria.");
        RuleFor(x => x.SubsidyPercentage).InclusiveBetween(0.0m, 100.0m).WithMessage("El porcentaje de subsidio debe ser entre 0% y 100%.");
    }
}

public class AuthorizeDisabilityDtoValidator : AbstractValidator<AuthorizeDisabilityDto>
{
    public AuthorizeDisabilityDtoValidator()
    {
        RuleFor(x => x.AuthorizedByHrUser).NotEmpty().MaximumLength(100).WithMessage("El usuario de Recursos Humanos es obligatorio.");
    }
}

public class CreateFatigueAssessmentDtoValidator : AbstractValidator<CreateFatigueAssessmentDto>
{
    public CreateFatigueAssessmentDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El identificador de empleado es obligatorio.");
        RuleFor(x => x.EmployeeFullName).NotEmpty().MaximumLength(200).WithMessage("El nombre del operador es obligatorio.");
        RuleFor(x => x.VehicleEconomicNumber).NotEmpty().MaximumLength(50).WithMessage("El número económico de la unidad es obligatorio.");
        RuleFor(x => x.ConsecutiveRestHours).GreaterThanOrEqualTo(0.0m).WithMessage("Las horas continuas de descanso no pueden ser negativas.");
        RuleFor(x => x.AccumulatedDrivingHoursLast24).GreaterThanOrEqualTo(0.0m).WithMessage("Las horas de conducción acumuladas no pueden ser negativas.");
        RuleFor(x => x.BreathAlcoholReading).GreaterThanOrEqualTo(0.0m).WithMessage("La lectura del alcoholímetro no puede ser negativa.");
        RuleFor(x => x.FatigueScore).InclusiveBetween(0, 10).WithMessage("El puntaje de fatiga debe ser entre 0 y 10.");
        RuleFor(x => x.InspectorOrDoctorName).NotEmpty().MaximumLength(150).WithMessage("El nombre del inspector o médico es obligatorio.");
    }
}

public class CreateConsultationPrescriptionDtoValidator : AbstractValidator<CreateConsultationPrescriptionDto>
{
    public CreateConsultationPrescriptionDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El identificador de empleado es obligatorio.");
        RuleFor(x => x.EmployeeFullName).NotEmpty().MaximumLength(200).WithMessage("El nombre del empleado es obligatorio.");
        RuleFor(x => x.ChiefComplaint).NotEmpty().MaximumLength(250).WithMessage("El motivo de consulta es obligatorio.");
        RuleFor(x => x.DiagnosisCie10).NotEmpty().MaximumLength(250).WithMessage("El diagnóstico médico CIE-10 es obligatorio.");
        RuleFor(x => x.PrescribedMedications).NotEmpty().MaximumLength(500).WithMessage("Los medicamentos prescritos son obligatorios.");
        RuleFor(x => x.TreatingDoctorName).NotEmpty().MaximumLength(150).WithMessage("El nombre del médico tratante es obligatorio.");
        RuleFor(x => x.DoctorLicenseNumber).NotEmpty().MaximumLength(50).WithMessage("La cédula profesional del médico es obligatoria.");
    }
}
