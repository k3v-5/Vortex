using System.Text.RegularExpressions;
using Vortex.Application.Features.Workforce.Dtos;
using FluentValidation;

namespace Vortex.Application.Features.Workforce.Validators;

public class CreateEmployeeMasterRequestValidator : AbstractValidator<CreateEmployeeMasterRequest>
{
    private static readonly Regex RfcRegex = new(@"^[A-Z&Ñ]{3,4}\d{6}[A-V1-9][A-Z1-9][0-9A]$", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    private static readonly Regex CurpRegex = new(@"^[A-Z]{4}\d{6}[HM][A-Z]{5}[0-9A-Z]\d$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public CreateEmployeeMasterRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.EmployeeNumber).NotEmpty().MaximumLength(20).WithMessage("El número de empleado es obligatorio.");
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100).WithMessage("El nombre es obligatorio.");
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100).WithMessage("El apellido paterno es obligatorio.");
        RuleFor(x => x.DateOfBirth).NotEmpty().LessThan(System.DateTime.UtcNow.AddYears(-16)).WithMessage("El trabajador debe tener al menos 16 años.");
        RuleFor(x => x.Rfc).NotEmpty().Matches(RfcRegex).WithMessage("El RFC no tiene un formato fiscal válido.");
        RuleFor(x => x.Curp).NotEmpty().Matches(CurpRegex).WithMessage("El CURP no tiene un formato válido.");
        RuleFor(x => x.DepartmentId).GreaterThan(0).WithMessage("El departamento es obligatorio.");
        RuleFor(x => x.PositionId).GreaterThan(0).WithMessage("El puesto es obligatorio.");
        RuleFor(x => x.DailyWage).GreaterThan(0).WithMessage("El salario diario debe ser mayor a 0.");
        RuleFor(x => x.ContractType).NotEmpty().WithMessage("El tipo de contrato es obligatorio.");
    }
}

public class UpdateEmployeeAddressRequestValidator : AbstractValidator<UpdateEmployeeAddressRequest>
{
    public UpdateEmployeeAddressRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.EmployeeId).GreaterThan(0);
        RuleFor(x => x.Street).NotEmpty().MaximumLength(150);
        RuleFor(x => x.ExternalNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Neighborhood).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Municipality).NotEmpty().MaximumLength(100);
        RuleFor(x => x.State).NotEmpty().MaximumLength(100);
        RuleFor(x => x.PostalCode).NotEmpty().Length(5).WithMessage("El código postal debe constar de 5 dígitos.");
    }
}

public class UpdateEmployeeEmploymentRecordRequestValidator : AbstractValidator<UpdateEmployeeEmploymentRecordRequest>
{
    public UpdateEmployeeEmploymentRecordRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.EmployeeId).GreaterThan(0);
        RuleFor(x => x.DailyWage).GreaterThan(0).WithMessage("El salario diario debe ser positivo.");
        RuleFor(x => x.IntegratedDailyWage).GreaterThanOrEqualTo(x => x.DailyWage).WithMessage("El SDI debe ser mayor o igual al salario diario.");
        RuleFor(x => x.PaymentFrequency).NotEmpty();
        RuleFor(x => x.ContractType).NotEmpty();
    }
}

public class UpdateEmployeeSocialSecurityRequestValidator : AbstractValidator<UpdateEmployeeSocialSecurityRequest>
{
    private static readonly Regex NssRegex = new(@"^\d{11}$", RegexOptions.Compiled);

    public UpdateEmployeeSocialSecurityRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.EmployeeId).GreaterThan(0);
        RuleFor(x => x.SocialSecurityNumber).NotEmpty().Matches(NssRegex).WithMessage("El Número de Seguridad Social (NSS) debe ser de 11 dígitos numéricos.");
        RuleFor(x => x.BaseContributionSalarySbc).GreaterThan(0).WithMessage("El Salario Base de Cotización (SBC) debe ser positivo.");
    }
}

public class RegisterDriverLicenseRequestValidator : AbstractValidator<RegisterDriverLicenseRequest>
{
    public RegisterDriverLicenseRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.EmployeeId).GreaterThan(0);
        RuleFor(x => x.LicenseNumber).NotEmpty().MaximumLength(50).WithMessage("El número de licencia es obligatorio.");
        RuleFor(x => x.LicenseType).NotEmpty().WithMessage("El tipo de licencia es obligatorio.");
        RuleFor(x => x.ExpirationDate).GreaterThan(x => x.IssueDate).WithMessage("La fecha de vencimiento debe ser posterior a la fecha de emisión.");
    }
}

public class RegisterEmployeeBankAccountRequestValidator : AbstractValidator<RegisterEmployeeBankAccountRequest>
{
    private static readonly Regex ClabeRegex = new(@"^\d{18}$", RegexOptions.Compiled);

    public RegisterEmployeeBankAccountRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.EmployeeId).GreaterThan(0);
        RuleFor(x => x.BankName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.ClabeNumber).NotEmpty().Matches(ClabeRegex).WithMessage("La CLABE interbancaria debe tener exactamente 18 dígitos numéricos.");
    }
}

public class CreateStaffRequisitionRequestValidator : AbstractValidator<CreateStaffRequisitionRequest>
{
    public CreateStaffRequisitionRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DepartmentId).GreaterThan(0).WithMessage("El departamento es obligatorio.");
        RuleFor(x => x.PositionTitle).NotEmpty().MaximumLength(150).WithMessage("El título del puesto es obligatorio.");
        RuleFor(x => x.VacanciesRequested).GreaterThan(0).WithMessage("Debe solicitar al menos una vacante.");
        RuleFor(x => x.SalaryRangeMax).GreaterThanOrEqualTo(x => x.SalaryRangeMin).WithMessage("El rango salarial máximo debe ser mayor o igual al mínimo.");
        RuleFor(x => x.Justification).NotEmpty().MinimumLength(10).WithMessage("Debe justificar la requisición de personal.");
    }
}

public class ApproveStaffRequisitionRequestValidator : AbstractValidator<ApproveStaffRequisitionRequest>
{
    public ApproveStaffRequisitionRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.RequisitionId).GreaterThan(0);
        RuleFor(x => x.ApproverUser).NotEmpty().WithMessage("El usuario autorizador es obligatorio.");
        RuleFor(x => x.RejectionReason)
            .NotEmpty()
            .When(x => !x.IsApproved)
            .WithMessage("Si la requisición es rechazada, debe especificarse el motivo.");
    }
}

public class RegisterCandidateRequestValidator : AbstractValidator<RegisterCandidateRequest>
{
    public RegisterCandidateRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.StaffRequisitionId).GreaterThan(0);
        RuleFor(x => x.CandidateName).NotEmpty().MaximumLength(150).WithMessage("El nombre del candidato es obligatorio.");
        RuleFor(x => x.CandidatePhone).NotEmpty().MaximumLength(30).WithMessage("El teléfono del candidato es obligatorio.");
    }
}

public class HireCandidateRequestValidator : AbstractValidator<HireCandidateRequest>
{
    public HireCandidateRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.StaffRequisitionId).GreaterThan(0);
        RuleFor(x => x.CandidateId).GreaterThan(0);
        RuleFor(x => x.EmployeeNumber).NotEmpty().MaximumLength(20).WithMessage("El nuevo número de empleado es obligatorio.");
        RuleFor(x => x.DailyWage).GreaterThan(0).WithMessage("El salario diario de contratación debe ser mayor a 0.");
        RuleFor(x => x.HiredByUser).NotEmpty().WithMessage("El usuario contratante es obligatorio.");
    }
}
