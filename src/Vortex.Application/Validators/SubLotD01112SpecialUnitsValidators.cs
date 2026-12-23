using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class SaveUnitMasterProfileLegacyRequestValidator : AbstractValidator<SaveUnitMasterProfileLegacyRequest>
{
    private static readonly string[] AllowedCoverages = ["AMPLIA", "LIMITADA", "MASTER"];

    public SaveUnitMasterProfileLegacyRequestValidator()
    {
        RuleFor(x => x.UnitId).GreaterThan(0).WithMessage("El identificador de unidad es obligatorio.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.ReserveDieselLiters).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.TenenciaAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.InvoiceAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.DeductibleRcAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.DeductibleTruckAmount).GreaterThanOrEqualTo(0m);
        When(x => x.TenenciaYear.HasValue, () =>
            RuleFor(x => x.TenenciaYear!.Value).InclusiveBetween(1950, 2100).WithMessage("El año de tenencia debe estar entre 1950 y 2100."));
        When(x => !string.IsNullOrWhiteSpace(x.InsuranceCoverage), () =>
            RuleFor(x => x.InsuranceCoverage!)
                .Must(c => System.Array.Exists(AllowedCoverages, v => v.Equals(c.Trim(), System.StringComparison.OrdinalIgnoreCase)))
                .WithMessage("La cobertura de seguro debe ser AMPLIA, LIMITADA o MASTER."));
    }
}

public class SaveUnitLandfillLegacyRequestValidator : AbstractValidator<SaveUnitLandfillLegacyRequest>
{
    public SaveUnitLandfillLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.EconomicNumber).NotEmpty().WithMessage("Número Económico Requerido.").MaximumLength(50);
        RuleFor(x => x.AssetType).NotEmpty().WithMessage("Seleccionar Tipo de Activo.").MaximumLength(50);
        RuleFor(x => x.UnitClass).NotEmpty().WithMessage("Seleccionar Tipo/Clase.").MaximumLength(50);
        RuleFor(x => x.Model).NotEmpty().WithMessage("Seleccionar Modelo.").MaximumLength(60);
        RuleFor(x => x.ModelYear).InclusiveBetween(1960, 2100).When(x => x.ModelYear > 0);
    }
}

public class SaveUnitCfdiStampingLegacyRequestValidator : AbstractValidator<SaveUnitCfdiStampingLegacyRequest>
{
    public SaveUnitCfdiStampingLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.EconomicNumber).NotEmpty().WithMessage("Número Económico Requerido.").MaximumLength(50);
        RuleFor(x => x.Vin).NotEmpty().WithMessage("El número de serie (VIN) es requerido.").MaximumLength(50);
        RuleFor(x => x.FrontPlate).NotEmpty().WithMessage("Placa Delantera es requerida.").MaximumLength(20);
        RuleFor(x => x.AssetType).NotEmpty().WithMessage("Seleccionar Tipo de Activos.").MaximumLength(50);
        RuleFor(x => x.SctPermitType).NotEmpty().WithMessage("Tipo Permiso SCT es Requerido.").MaximumLength(50);
        RuleFor(x => x.SctPermitNumber).NotEmpty().WithMessage("Permiso de ruta es requerido.").MaximumLength(50);
        RuleFor(x => x.GrossVehicleWeight).GreaterThan(0m).WithMessage("Peso Bruto Vehicular debe ser mayor a cero.");
        RuleFor(x => x.CivilInsuranceCompany).NotEmpty().WithMessage("Compañía de seguro es requerida.").MaximumLength(100);
        RuleFor(x => x.CivilPolicyNumber).NotEmpty().WithMessage("Agregar Póliza.").MaximumLength(50);
        RuleFor(x => x.OwnerName).NotEmpty().WithMessage("Propietario es Requerido.").MaximumLength(150);
    }
}

public class SaveUnitGeneralFuelEfficiencyRequestValidator : AbstractValidator<SaveUnitGeneralFuelEfficiencyRequest>
{
    public SaveUnitGeneralFuelEfficiencyRequestValidator()
    {
        RuleFor(x => x.UnitId).GreaterThan(0).WithMessage("El identificador de unidad es obligatorio.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.LoadedFuelEfficiencyKmL).GreaterThanOrEqualTo(0m).WithMessage("El rendimiento cargado no puede ser negativo.");
        RuleFor(x => x.EmptyFuelEfficiencyKmL).GreaterThanOrEqualTo(0m).WithMessage("El rendimiento vacío no puede ser negativo.");
        When(x => x.TrailerAxleCount.HasValue, () =>
            RuleFor(x => x.TrailerAxleCount!.Value).GreaterThanOrEqualTo(0));
    }
}

public class SaveTrailerExchangeUnitCatalogRequestValidator : AbstractValidator<SaveTrailerExchangeUnitCatalogRequest>
{
    public SaveTrailerExchangeUnitCatalogRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.UnitTypeName).NotEmpty().WithMessage("El tipo de unidad es requerido.").MaximumLength(100);
        RuleFor(x => x.AxleCount).InclusiveBetween(1, 20).WithMessage("El número de ejes debe estar entre 1 y 20.");
        RuleFor(x => x.ExchangeCategory)
            .Must(v => !string.IsNullOrWhiteSpace(v) && (v.Trim().Equals("TRACTO", System.StringComparison.OrdinalIgnoreCase) || v.Trim().Equals("CAJA", System.StringComparison.OrdinalIgnoreCase)))
            .WithMessage("El tipo de intercambio debe ser TRACTO o CAJA.");
    }
}

public class SaveUniformSizeConfigurationRequestValidator : AbstractValidator<SaveUniformSizeConfigurationRequest>
{
    private static readonly string[] AllowedCategories = ["CAMISA", "PANTALON", "CALZADO", "CHALECO", "CHAMARRA"];

    public SaveUniformSizeConfigurationRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.GarmentCategory)
            .Must(c => !string.IsNullOrWhiteSpace(c) && System.Array.Exists(AllowedCategories, v => v.Equals(c.Trim(), System.StringComparison.OrdinalIgnoreCase)))
            .WithMessage("La categoría de prenda debe ser CAMISA, PANTALON, CALZADO, CHALECO o CHAMARRA.");
        RuleFor(x => x.SizeCode).NotEmpty().WithMessage("La clave de talla es requerida.").MaximumLength(20);
        RuleFor(x => x.SizeLabel).NotEmpty().WithMessage("La descripción de talla es requerida.").MaximumLength(60);
        RuleFor(x => x.SortOrder).GreaterThanOrEqualTo(0);
    }
}
