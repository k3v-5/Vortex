using Vortex.Application.Features.GeographicTerritory.DTOs;
using FluentValidation;

namespace Vortex.Application.Features.GeographicTerritory.Validators;

public class CreateCountryRequestValidator : AbstractValidator<CreateCountryRequest>
{
    public CreateCountryRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("El código ISO del país es obligatorio.")
            .Length(3).WithMessage("El código ISO debe tener exactamente 3 caracteres (ISO 3166-1 alfa-3).");

        RuleFor(x => x.Iso2Code)
            .NotEmpty().WithMessage("El código ISO alfa-2 es obligatorio.")
            .Length(2).WithMessage("El código ISO alfa-2 debe tener exactamente 2 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del país es obligatorio.")
            .MaximumLength(80).WithMessage("El nombre no debe exceder 80 caracteres.");
    }
}

public class CreateStateProvinceRequestValidator : AbstractValidator<CreateStateProvinceRequest>
{
    public CreateStateProvinceRequestValidator()
    {
        RuleFor(x => x.SatStateCode)
            .NotEmpty().WithMessage("La clave SAT del estado es obligatoria.")
            .Length(2, 5).WithMessage("La clave SAT del estado debe tener entre 2 y 5 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del estado es obligatorio.")
            .MaximumLength(80).WithMessage("El nombre no debe exceder 80 caracteres.");
    }
}

public class CreateMunicipalityRequestValidator : AbstractValidator<CreateMunicipalityRequest>
{
    public CreateMunicipalityRequestValidator()
    {
        RuleFor(x => x.SatMunicipalityCode)
            .NotEmpty().WithMessage("La clave SAT del municipio es obligatoria.")
            .Matches(@"^\d{3}$").WithMessage("La clave SAT del municipio debe constar de 3 dígitos numéricos.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del municipio es obligatorio.")
            .MaximumLength(80).WithMessage("El nombre no debe exceder 80 caracteres.");
    }
}

public class CreatePostalCodeSettlementRequestValidator : AbstractValidator<CreatePostalCodeSettlementRequest>
{
    public CreatePostalCodeSettlementRequestValidator()
    {
        RuleFor(x => x.PostalCode)
            .NotEmpty().WithMessage("El código postal es obligatorio.")
            .Matches(@"^\d{5}$").WithMessage("El código postal debe constar de exactamente 5 dígitos numéricos.");

        RuleFor(x => x.SettlementName)
            .NotEmpty().WithMessage("El nombre de la colonia o asentamiento es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre del asentamiento no debe exceder 150 caracteres.");
    }
}

public class RegisterCoordinatesRequestValidator : AbstractValidator<RegisterCoordinatesRequest>
{
    public RegisterCoordinatesRequestValidator()
    {
        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90m, 90m).WithMessage("La latitud debe estar comprendida entre -90.0 y 90.0 grados.");

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180m, 180m).WithMessage("La longitud debe estar comprendida entre -180.0 y 180.0 grados.");

        RuleFor(x => x.EntityType)
            .NotEmpty().WithMessage("El tipo de entidad georreferenciada es obligatorio.");
    }
}

public class CreateLogisticsCorridorRequestValidator : AbstractValidator<CreateLogisticsCorridorRequest>
{
    public CreateLogisticsCorridorRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("El código del corredor logístico es obligatorio.")
            .MaximumLength(30).WithMessage("El código no debe exceder 30 caracteres.");

        RuleFor(x => x.DistanceKm)
            .GreaterThan(0).WithMessage("La distancia del corredor debe ser mayor a 0 km.");

        RuleFor(x => x.MaxSpeedKmh)
            .InclusiveBetween(30, 110).WithMessage("La velocidad máxima reglamentaria debe estar entre 30 y 110 km/h.");
    }
}

public class CreateSoilTerrainTypeRequestValidator : AbstractValidator<CreateSoilTerrainTypeRequest>
{
    public CreateSoilTerrainTypeRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("El código del tipo de suelo es obligatorio.")
            .MaximumLength(30).WithMessage("El código no debe exceder 30 caracteres.");

        RuleFor(x => x.RollingResistanceFactor)
            .GreaterThan(0).WithMessage("El factor de resistencia de rodadura debe ser mayor a 0.");

        RuleFor(x => x.TireWearImpactFactor)
            .GreaterThan(0).WithMessage("El factor de impacto en desgaste de llantas debe ser mayor a 0.");
    }
}

public class CreateGeographicAddressRequestValidator : AbstractValidator<CreateGeographicAddressRequest>
{
    public CreateGeographicAddressRequestValidator()
    {
        RuleFor(x => x.Street)
            .NotEmpty().WithMessage("La calle o vía de acceso es obligatoria.")
            .MaximumLength(200).WithMessage("La calle no debe exceder 200 caracteres.");

        RuleFor(x => x.PostalCode)
            .NotEmpty().WithMessage("El código postal es obligatorio.")
            .Matches(@"^\d{5}$").WithMessage("El código postal debe constar de 5 dígitos numéricos.");

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90m, 90m).WithMessage("La latitud debe estar entre -90.0 y 90.0 grados.");

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180m, 180m).WithMessage("La longitud debe estar entre -180.0 y 180.0 grados.");
    }
}
