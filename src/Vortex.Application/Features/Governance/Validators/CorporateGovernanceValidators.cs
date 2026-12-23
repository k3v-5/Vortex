using FluentValidation;
using Vortex.Application.Features.Governance.Dtos;

namespace Vortex.Application.Features.Governance.Validators;

public class CreateCorporateShareholderRequestValidator : AbstractValidator<CreateCorporateShareholderRequest>
{
    public CreateCorporateShareholderRequestValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().WithMessage("El nombre o razón social del accionista es obligatorio.").MaximumLength(250);
        RuleFor(x => x.Rfc).NotEmpty().WithMessage("El RFC del accionista es obligatorio.").MaximumLength(13);
        RuleFor(x => x.ShareholdingPercentage)
            .InclusiveBetween(0.01m, 100m)
            .WithMessage("El porcentaje accionario debe estar entre 0.01% y 100%.");
        RuleFor(x => x.SharesCount).GreaterThan(0).WithMessage("El número de acciones debe ser mayor a cero.");
        RuleFor(x => x.BoardRole).NotEmpty().WithMessage("El rol en el consejo o asamblea es requerido.");
    }
}

public class CreateCorporateCompanyGroupRequestValidator : AbstractValidator<CreateCorporateCompanyGroupRequest>
{
    public CreateCorporateCompanyGroupRequestValidator()
    {
        RuleFor(x => x.GroupCode).NotEmpty().WithMessage("El código del grupo es obligatorio.").MaximumLength(30);
        RuleFor(x => x.GroupName).NotEmpty().WithMessage("El nombre del grupo corporativo es obligatorio.").MaximumLength(200);
        RuleFor(x => x.GroupType).NotEmpty().WithMessage("El tipo de grupo es requerido.");
    }
}

public class SaveCompanyParameterSettingRequestValidator : AbstractValidator<SaveCompanyParameterSettingRequest>
{
    public SaveCompanyParameterSettingRequestValidator()
    {
        RuleFor(x => x.ParameterKey).NotEmpty().WithMessage("La clave del parámetro es obligatoria.").MaximumLength(100);
        RuleFor(x => x.ParameterName).NotEmpty().WithMessage("El nombre descriptivo del parámetro es obligatorio.").MaximumLength(200);
        RuleFor(x => x.DataType).NotEmpty().WithMessage("El tipo de dato es requerido.");
        RuleFor(x => x.Category).NotEmpty().WithMessage("La categoría de parámetro es requerida.");
    }
}

public class SaveOperatingBaseParameterRequestValidator : AbstractValidator<SaveOperatingBaseParameterRequest>
{
    public SaveOperatingBaseParameterRequestValidator()
    {
        RuleFor(x => x.BaseId).GreaterThan(0).WithMessage("La base operativa seleccionada es inválida.");
        RuleFor(x => x.ParameterKey).NotEmpty().WithMessage("La clave del parámetro de base es obligatoria.").MaximumLength(100);
        RuleFor(x => x.ParameterName).NotEmpty().WithMessage("El nombre descriptivo del parámetro es obligatorio.").MaximumLength(200);
    }
}

public class CreateOperatingBaseRequestValidator : AbstractValidator<CreateOperatingBaseRequest>
{
    public CreateOperatingBaseRequestValidator()
    {
        RuleFor(x => x.Code).NotEmpty().WithMessage("El código de la base operativa es obligatorio.").MaximumLength(20);
        RuleFor(x => x.Name).NotEmpty().WithMessage("El nombre de la terminal/base es obligatorio.").MaximumLength(150);
        RuleFor(x => x.LocationCity).NotEmpty().WithMessage("La ciudad de ubicación es requerida.").MaximumLength(100);
        RuleFor(x => x.State).NotEmpty().WithMessage("El estado de ubicación es requerido.").MaximumLength(100);
        RuleFor(x => x.RadiusKm).GreaterThanOrEqualTo(0).WithMessage("El radio operativo en KM no puede ser negativo.");
    }
}

public class UpdateOperatingBaseRequestValidator : AbstractValidator<UpdateOperatingBaseRequest>
{
    public UpdateOperatingBaseRequestValidator()
    {
        RuleFor(x => x.Code).NotEmpty().WithMessage("El código de la base operativa es obligatorio.").MaximumLength(20);
        RuleFor(x => x.Name).NotEmpty().WithMessage("El nombre de la terminal/base es obligatorio.").MaximumLength(150);
        RuleFor(x => x.LocationCity).NotEmpty().WithMessage("La ciudad de ubicación es requerida.").MaximumLength(100);
        RuleFor(x => x.State).NotEmpty().WithMessage("El estado de ubicación es requerido.").MaximumLength(100);
        RuleFor(x => x.RadiusKm).GreaterThanOrEqualTo(0).WithMessage("El radio operativo en KM no puede ser negativo.");
    }
}

public class CreateCorporateDepartmentRequestValidator : AbstractValidator<CreateCorporateDepartmentRequest>
{
    public CreateCorporateDepartmentRequestValidator()
    {
        RuleFor(x => x.Code).NotEmpty().WithMessage("El código del departamento es obligatorio.").MaximumLength(20);
        RuleFor(x => x.Name).NotEmpty().WithMessage("El nombre del departamento es obligatorio.").MaximumLength(150);
        RuleFor(x => x.Order).GreaterThan(0).WithMessage("El orden jerárquico debe ser mayor a cero.");
    }
}

public class CreateCorporateJobPositionRequestValidator : AbstractValidator<CreateCorporateJobPositionRequest>
{
    public CreateCorporateJobPositionRequestValidator()
    {
        RuleFor(x => x.DepartmentId).GreaterThan(0).WithMessage("El departamento asignado es obligatorio.");
        RuleFor(x => x.Code).NotEmpty().WithMessage("El código del puesto es obligatorio.").MaximumLength(30);
        RuleFor(x => x.Title).NotEmpty().WithMessage("El título del puesto es obligatorio.").MaximumLength(150);
        RuleFor(x => x.WorkerCategory).NotEmpty().WithMessage("La categoría de trabajador es requerida.");
        RuleFor(x => x.MinSalaryMxn).GreaterThan(0).WithMessage("El salario mínimo debe ser mayor a cero.");
        RuleFor(x => x.MaxSalaryMxn).GreaterThanOrEqualTo(x => x.MinSalaryMxn).WithMessage("El salario máximo debe ser mayor o igual al salario mínimo.");
    }
}

public class CreatePersonnelRequisitionRequestValidator : AbstractValidator<CreatePersonnelRequisitionRequest>
{
    public CreatePersonnelRequisitionRequestValidator()
    {
        RuleFor(x => x.DepartmentId).GreaterThan(0).WithMessage("El departamento solicitante es obligatorio.");
        RuleFor(x => x.JobPositionId).GreaterThan(0).WithMessage("El puesto vacante es obligatorio.");
        RuleFor(x => x.BaseId).GreaterThan(0).WithMessage("La base de adscripción de la vacante es obligatoria.");
        RuleFor(x => x.PositionsRequestedCount).GreaterThan(0).WithMessage("El número de vacantes solicitadas debe ser mayor a cero.");
        RuleFor(x => x.ContractType).NotEmpty().WithMessage("El tipo de contratación es requerido.");
        RuleFor(x => x.RequisitionReason).NotEmpty().WithMessage("El motivo de requisición es obligatorio.");
        RuleFor(x => x.MinOfferedSalaryMxn).GreaterThan(0).WithMessage("El salario mínimo ofertado debe ser mayor a cero.");
        RuleFor(x => x.MaxOfferedSalaryMxn).GreaterThanOrEqualTo(x => x.MinOfferedSalaryMxn).WithMessage("El salario máximo debe ser mayor o igual al mínimo.");
        RuleFor(x => x.RequestedByName).NotEmpty().WithMessage("El nombre de quien solicita la vacante es obligatorio.").MaximumLength(150);
    }
}

public class CreatePersonnelChecklistSectionRequestValidator : AbstractValidator<CreatePersonnelChecklistSectionRequest>
{
    public CreatePersonnelChecklistSectionRequestValidator()
    {
        RuleFor(x => x.SectionCode).NotEmpty().WithMessage("El código de la sección es obligatorio.").MaximumLength(20);
        RuleFor(x => x.SectionName).NotEmpty().WithMessage("El nombre de la sección de checklist es obligatorio.").MaximumLength(150);
        RuleFor(x => x.Order).GreaterThan(0).WithMessage("El orden debe ser mayor a cero.");
    }
}

public class CreatePersonnelChecklistItemRequestValidator : AbstractValidator<CreatePersonnelChecklistItemRequest>
{
    public CreatePersonnelChecklistItemRequestValidator()
    {
        RuleFor(x => x.SectionId).GreaterThan(0).WithMessage("La sección de checklist es obligatoria.");
        RuleFor(x => x.ItemCode).NotEmpty().WithMessage("El código del requisito es obligatorio.").MaximumLength(30);
        RuleFor(x => x.ItemDescription).NotEmpty().WithMessage("La descripción del requisito documental es obligatoria.").MaximumLength(250);
        RuleFor(x => x.DocumentType).NotEmpty().WithMessage("El tipo de documento es requerido.");
    }
}

public class AttachRequisitionEvidenceRequestValidator : AbstractValidator<AttachRequisitionEvidenceRequest>
{
    public AttachRequisitionEvidenceRequestValidator()
    {
        RuleFor(x => x.ChecklistItemId).GreaterThan(0).WithMessage("El ítem documental del checklist es obligatorio.");
        RuleFor(x => x.CandidateName).NotEmpty().WithMessage("El nombre del candidato es obligatorio.").MaximumLength(150);
        RuleFor(x => x.FileName).NotEmpty().WithMessage("El nombre de archivo de evidencia es obligatorio.").MaximumLength(200);
        RuleFor(x => x.FileUrl).NotEmpty().WithMessage("La URL o ubicación de la evidencia es obligatoria.");
    }
}


public class SaveRequisitionDocumentationChecklistRequestValidator : AbstractValidator<SaveRequisitionDocumentationChecklistRequest>
{
    public SaveRequisitionDocumentationChecklistRequestValidator()
    {
        RuleFor(x => x.RequisitionId).GreaterThan(0).WithMessage("La requisición de personal es obligatoria.");
        RuleFor(x => x.Items).NotNull().WithMessage("La lista de ítems del checklist es obligatoria.");
    }
}
