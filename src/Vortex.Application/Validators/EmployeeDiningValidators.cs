using System;
using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateIndustrialDiningFacilityDtoValidator : AbstractValidator<CreateIndustrialDiningFacilityDto>
{
    public CreateIndustrialDiningFacilityDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
        RuleFor(x => x.FacilityCode).NotEmpty().MaximumLength(50).WithMessage("El código del comedor industrial es obligatorio.");
        RuleFor(x => x.FacilityName).NotEmpty().MaximumLength(150).WithMessage("El nombre de la instalación es obligatorio.");
        RuleFor(x => x.OperatingYardLocation).NotEmpty().MaximumLength(200).WithMessage("La ubicación del patio o terminal es obligatoria.");
        RuleFor(x => x.SeatingCapacity).GreaterThan(0).WithMessage("La capacidad de comensales debe ser mayor a cero.");
        RuleFor(x => x.CateringVendorId).GreaterThan(0).WithMessage("El proveedor concesionario de catering es obligatorio.");
        RuleFor(x => x.CateringVendorName).NotEmpty().MaximumLength(200).WithMessage("La razón social del concesionario de catering es obligatoria.");
        RuleFor(x => x.CateringVendorRfc).NotEmpty().Length(12, 13).WithMessage("El RFC del proveedor de alimentos debe tener 12 o 13 caracteres.");
    }
}

public class CreateMealServiceShiftDtoValidator : AbstractValidator<CreateMealServiceShiftDto>
{
    public CreateMealServiceShiftDtoValidator()
    {
        RuleFor(x => x.DiningFacilityId).GreaterThan(0).WithMessage("El identificador del comedor es obligatorio.");
        RuleFor(x => x.ShiftName).NotEmpty().MaximumLength(100).WithMessage("El nombre del turno es obligatorio.");
        RuleFor(x => x.ServiceType).InclusiveBetween(1, 5).WithMessage("El tipo de servicio de alimentos debe estar entre 1 (Desayuno) y 5 (Colación).");
        RuleFor(x => x.FullMealPriceToCompany).GreaterThan(0).WithMessage("El costo convenido del platillo debe ser mayor a cero.");
    }
}

public class IssueMealVoucherDtoValidator : AbstractValidator<IssueMealVoucherDto>
{
    public IssueMealVoucherDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El identificador del colaborador es obligatorio.");
        RuleFor(x => x.EmployeeNumber).NotEmpty().MaximumLength(50).WithMessage("El número de empleado es obligatorio.");
        RuleFor(x => x.EmployeeFullName).NotEmpty().MaximumLength(200).WithMessage("El nombre del colaborador es obligatorio.");
        RuleFor(x => x.JobPosition).NotEmpty().MaximumLength(100).WithMessage("El puesto de trabajo es obligatorio.");
        RuleFor(x => x.DiningFacilityId).GreaterThan(0).WithMessage("El comedor asignado es obligatorio.");
        RuleFor(x => x.ServiceType).InclusiveBetween(1, 5).WithMessage("El tipo de servicio de alimentos es obligatorio.");
        RuleFor(x => x.ValidDateUtc).NotEmpty().WithMessage("La fecha de validez del cupón es obligatoria.");
        RuleFor(x => x.MealPrice).GreaterThan(0).WithMessage("El precio de la comida debe ser mayor a cero.");
    }
}

public class RedeemMealVoucherDtoValidator : AbstractValidator<RedeemMealVoucherDto>
{
    public RedeemMealVoucherDtoValidator()
    {
        RuleFor(x => x.QrSecurityToken).NotEmpty().MaximumLength(200).WithMessage("El token QR de seguridad del vale es obligatorio.");
        RuleFor(x => x.DiningFacilityId).GreaterThan(0).WithMessage("El comedor donde se canjea el cupón es obligatorio.");
    }
}

public class RegisterMealConsumptionDtoValidator : AbstractValidator<RegisterMealConsumptionDto>
{
    public RegisterMealConsumptionDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
        RuleFor(x => x.DiningFacilityId).GreaterThan(0).WithMessage("El identificador del comedor es obligatorio.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El identificador del colaborador es obligatorio.");
        RuleFor(x => x.EmployeeNumber).NotEmpty().MaximumLength(50).WithMessage("El número de empleado es obligatorio.");
        RuleFor(x => x.EmployeeFullName).NotEmpty().MaximumLength(200).WithMessage("El nombre del empleado es obligatorio.");
        RuleFor(x => x.Department).NotEmpty().MaximumLength(100).WithMessage("El departamento es obligatorio.");
        RuleFor(x => x.ServiceType).InclusiveBetween(1, 5).WithMessage("El tipo de servicio de alimentos es obligatorio.");
        RuleFor(x => x.MenuDescription).NotEmpty().MaximumLength(250).WithMessage("La descripción del menú o platillo servido es obligatoria.");
        RuleFor(x => x.TotalMealCost).GreaterThan(0).WithMessage("El costo del platillo debe ser mayor a cero.");
    }
}

public class GenerateCateringSettlementDtoValidator : AbstractValidator<GenerateCateringSettlementDto>
{
    public GenerateCateringSettlementDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
        RuleFor(x => x.DiningFacilityId).GreaterThan(0).WithMessage("El identificador del comedor es obligatorio.");
        RuleFor(x => x.CateringVendorId).GreaterThan(0).WithMessage("El identificador del concesionario de catering es obligatorio.");
        RuleFor(x => x.CateringVendorName).NotEmpty().MaximumLength(200).WithMessage("La razón social del concesionario es obligatoria.");
        RuleFor(x => x.FiscalYear).InclusiveBetween(2020, 2035).WithMessage("El año fiscal no es válido.");
        RuleFor(x => x.FiscalMonth).InclusiveBetween(1, 12).WithMessage("El mes fiscal debe estar entre 1 y 12.");
        RuleFor(x => x.TotalMealsInvoicedByVendor).GreaterThanOrEqualTo(0).WithMessage("El total de comidas facturadas no puede ser negativo.");
        RuleFor(x => x.VendorInvoicedAmount).GreaterThanOrEqualTo(0).WithMessage("El monto facturado por el proveedor no puede ser negativo.");
    }
}

public class ApproveCateringSettlementDtoValidator : AbstractValidator<ApproveCateringSettlementDto>
{
    public ApproveCateringSettlementDtoValidator()
    {
        RuleFor(x => x.SettlementId).GreaterThan(0).WithMessage("El identificador de liquidación/conciliación es obligatorio.");
        RuleFor(x => x.ApproverUser).NotEmpty().MaximumLength(100).WithMessage("El usuario autorizador es obligatorio.");
    }
}
