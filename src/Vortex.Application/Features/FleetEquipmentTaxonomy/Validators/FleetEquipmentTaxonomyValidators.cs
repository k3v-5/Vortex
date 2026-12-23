using Vortex.Application.Features.FleetEquipmentTaxonomy.DTOs;
using FluentValidation;

namespace Vortex.Application.Features.FleetEquipmentTaxonomy.Validators;

public class CreateManufacturerRequestValidator : AbstractValidator<CreateManufacturerRequest>
{
    public CreateManufacturerRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.Code).NotEmpty().MaximumLength(30).WithMessage("El código de fabricante OEM es obligatorio (máx 30 caracteres).");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150).WithMessage("El nombre comercial o razón social del fabricante es obligatorio.");
        RuleFor(x => x.CountryOfOrigin).NotEmpty().MaximumLength(10).WithMessage("El país de origen es obligatorio.");
        RuleFor(x => x.Category).NotEmpty().MaximumLength(40).WithMessage("La categoría del fabricante es obligatoria.");
        RuleFor(x => x.TaxId).NotEmpty().MaximumLength(30).WithMessage("El RFC o Tax ID del fabricante es obligatorio.");
    }
}

public class CreateBrandRequestValidator : AbstractValidator<CreateBrandRequest>
{
    public CreateBrandRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.ManufacturerId).GreaterThan(0).WithMessage("Debe asociarse a un fabricante válido.");
        RuleFor(x => x.Code).NotEmpty().MaximumLength(30).WithMessage("El código de la marca es obligatorio.");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100).WithMessage("El nombre de la marca es obligatorio.");
        RuleFor(x => x.Segment).NotEmpty().MaximumLength(40).WithMessage("El segmento de la marca es obligatorio.");
    }
}

public class CreateVehicleModelRequestValidator : AbstractValidator<CreateVehicleModelRequest>
{
    public CreateVehicleModelRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.BrandId).GreaterThan(0).WithMessage("Debe asociarse a una marca válida.");
        RuleFor(x => x.ModelCode).NotEmpty().MaximumLength(40).WithMessage("El código del modelo es obligatorio.");
        RuleFor(x => x.CommercialName).NotEmpty().MaximumLength(150).WithMessage("El nombre comercial del modelo es obligatorio.");
        RuleFor(x => x.VehicleCategory).NotEmpty().MaximumLength(50).WithMessage("La categoría de vehículo es obligatoria.");
        RuleFor(x => x.GrossVehicleWeightRatingKg).GreaterThan(0m).WithMessage("El peso bruto vehicular de diseño (PBV) debe ser mayor a 0.");
        RuleFor(x => x.ExpectedLifespanKm).GreaterThan(0).WithMessage("La vida útil proyectada debe ser mayor a 0 km.");
        RuleFor(x => x.DefaultPreventiveMaintenanceKm).GreaterThan(0).WithMessage("El intervalo de mantenimiento preventivo debe ser mayor a 0 km.");
    }
}

public class CreateProductFamilyRequestValidator : AbstractValidator<CreateProductFamilyRequest>
{
    public CreateProductFamilyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.Code).NotEmpty().MaximumLength(30).WithMessage("El código de la familia de producto es obligatorio.");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150).WithMessage("El nombre descriptivo de la familia es obligatorio.");
        RuleFor(x => x.ClassificationGroup).NotEmpty().MaximumLength(50).WithMessage("El grupo de clasificación técnica es obligatorio.");
        RuleFor(x => x.AccountingAccountCode).NotEmpty().MaximumLength(50).WithMessage("La cuenta contable de gastos/inventario es obligatoria.");
    }
}

public class CreateEquipmentSeriesRequestValidator : AbstractValidator<CreateEquipmentSeriesRequest>
{
    public CreateEquipmentSeriesRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.VehicleModelId).GreaterThan(0).WithMessage("Debe asociarse a un modelo vehicular válido.");
        RuleFor(x => x.SeriesCode).NotEmpty().MaximumLength(40).WithMessage("El código de serie de chasis es obligatorio.");
        RuleFor(x => x.ProductionYear).InclusiveBetween(1990, 2040).WithMessage("El año de producción debe estar en un rango válido (1990 - 2040).");
        RuleFor(x => x.ChassisPrefix).NotEmpty().MaximumLength(20).WithMessage("El prefijo WMI / chasis es obligatorio.");
        RuleFor(x => x.ListPriceMxn).GreaterThanOrEqualTo(0m).WithMessage("El precio de lista no puede ser negativo.");
        RuleFor(x => x.BaseWarrantyMonths).GreaterThan(0).WithMessage("Los meses de garantía base deben ser mayores a 0.");
    }
}

public class RegisterSerialNumberRequestValidator : AbstractValidator<RegisterSerialNumberRequest>
{
    public RegisterSerialNumberRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.SeriesId).GreaterThan(0).WithMessage("Debe asociarse a una serie de producción válida.");
        RuleFor(x => x.SerialNumber).NotEmpty().MaximumLength(50).WithMessage("El número de serie es obligatorio.");
        RuleFor(x => x.ComponentType).NotEmpty().MaximumLength(40).WithMessage("El tipo de componente o chasis es obligatorio.");
        RuleFor(x => x.Status).NotEmpty().MaximumLength(40).WithMessage("El estatus del número de serie es obligatorio.");
    }
}

public class CreateCargoTypeRequestValidator : AbstractValidator<CreateCargoTypeRequest>
{
    public CreateCargoTypeRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.Code).NotEmpty().MaximumLength(40).WithMessage("El código de tipo de carga es obligatorio.");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150).WithMessage("El nombre de la clasificación de carga es obligatorio.");
        RuleFor(x => x.SatClaveProdServDefault).NotEmpty().MaximumLength(20).WithMessage("La clave SAT ProdServ por defecto es obligatoria.");
        RuleFor(x => x.InsuranceRiskFactor).GreaterThanOrEqualTo(0.1m).WithMessage("El factor de riesgo de seguro debe ser mayor o igual a 0.1.");
    }
}

public class CreateVehicleConfigRequestValidator : AbstractValidator<CreateVehicleConfigRequest>
{
    public CreateVehicleConfigRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.Code).NotEmpty().MaximumLength(30).WithMessage("El código de configuración físico-mecánica es obligatorio.");
        RuleFor(x => x.Description).NotEmpty().MaximumLength(150).WithMessage("La descripción de la configuración es obligatoria.");
        RuleFor(x => x.SctNom012Classification).NotEmpty().MaximumLength(150).WithMessage("La clasificación conforme a NOM-012-SCT es obligatoria.");
        RuleFor(x => x.MaxGrossWeightTon).GreaterThan(0m).WithMessage("El peso bruto máximo permitido (ton) debe ser mayor a 0.");
        RuleFor(x => x.TotalAxles).GreaterThan(0).WithMessage("El número total de ejes debe ser mayor a 0.");
        RuleFor(x => x.TotalTires).GreaterThan(0).WithMessage("El número total de llantas debe ser mayor a 0.");
    }
}

public class CreateModelYearFuelTargetRequestValidator : AbstractValidator<CreateModelYearFuelTargetRequest>
{
    public CreateModelYearFuelTargetRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.VehicleModelId).GreaterThan(0).WithMessage("Debe asociarse a un modelo vehicular válido.");
        RuleFor(x => x.ModelYear).InclusiveBetween(1990, 2040).WithMessage("El año modelo debe estar en un rango válido.");
        RuleFor(x => x.EngineFamily).NotEmpty().MaximumLength(100).WithMessage("La familia o especificación de motor es obligatoria.");
        RuleFor(x => x.LoadedKmLiterTarget).GreaterThan(0m).WithMessage("El objetivo cargado (km/L) debe ser mayor a 0.");
        RuleFor(x => x.EmptyKmLiterTarget).GreaterThan(0m).WithMessage("El objetivo vacío (km/L) debe ser mayor a 0.");
        RuleFor(x => x.CombinedBaselineKmLiter).GreaterThan(0m).WithMessage("La línea base combinada debe ser mayor a 0.");
    }
}


public class SaveFuelPerformanceCategoryRequestValidator : AbstractValidator<SaveFuelPerformanceCategoryRequest>
{
    public SaveFuelPerformanceCategoryRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.Name).NotEmpty().WithMessage("Favor de capturar el nombre de la categoría.").MaximumLength(150);
    }
}
