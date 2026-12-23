using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateFuelVoucherValidator : AbstractValidator<CreateFuelVoucherDto>
{
    public CreateFuelVoucherValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.UnitId).GreaterThan(0).WithMessage("El identificador de la unidad es obligatorio.");
        RuleFor(x => x.UnitCode).NotEmpty().WithMessage("El código de la unidad es obligatorio.");
        RuleFor(x => x.DriverId).GreaterThan(0).WithMessage("El operador es obligatorio.");
        RuleFor(x => x.DriverFullName).NotEmpty().WithMessage("El nombre del operador es obligatorio.");
        RuleFor(x => x.StationId).GreaterThan(0).WithMessage("La estación de servicio es obligatoria.");
        RuleFor(x => x.StationName).NotEmpty().WithMessage("El nombre de la estación es obligatorio.");
        RuleFor(x => x.FuelType).NotEmpty().WithMessage("El tipo de combustible es obligatorio.");
        RuleFor(x => x.UnitPrice).GreaterThan(0).WithMessage("El precio unitario pactado debe ser mayor a 0.");
        RuleFor(x => x.Odometer).GreaterThan(0).WithMessage("El odómetro reportado debe ser mayor a 0.");
    }
}

public class AuthorizeFuelVoucherValidator : AbstractValidator<AuthorizeFuelVoucherDto>
{
    public AuthorizeFuelVoucherValidator()
    {
        RuleFor(x => x.VoucherId).GreaterThan(0).WithMessage("El identificador del vale es obligatorio.");
        RuleFor(x => x.AuthorizedBy).NotEmpty().WithMessage("El usuario autorizador es obligatorio.");
    }
}

public class CancelFuelVoucherValidator : AbstractValidator<CancelFuelVoucherDto>
{
    public CancelFuelVoucherValidator()
    {
        RuleFor(x => x.VoucherId).GreaterThan(0).WithMessage("El identificador del vale es obligatorio.");
        RuleFor(x => x.CancellationReason).NotEmpty().WithMessage("El motivo de cancelación es obligatorio.");
        RuleFor(x => x.User).NotEmpty().WithMessage("El usuario solicitante es obligatorio.");
    }
}

public class RegisterFuelChargeValidator : AbstractValidator<RegisterFuelChargeDto>
{
    public RegisterFuelChargeValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.UnitId).GreaterThan(0).WithMessage("La unidad es obligatoria.");
        RuleFor(x => x.UnitCode).NotEmpty().WithMessage("El código de la unidad es obligatorio.");
        RuleFor(x => x.DriverId).GreaterThan(0).WithMessage("El operador es obligatorio.");
        RuleFor(x => x.DriverFullName).NotEmpty().WithMessage("El nombre del operador es obligatorio.");
        RuleFor(x => x.StationId).GreaterThan(0).WithMessage("La estación de combustible es obligatoria.");
        RuleFor(x => x.TicketNumber).NotEmpty().WithMessage("El número de ticket o nota es obligatorio.");
        RuleFor(x => x.LitersCharged).GreaterThan(0).WithMessage("Los litros cargados deben ser mayores a 0.");
        RuleFor(x => x.UnitPrice).GreaterThan(0).WithMessage("El precio unitario debe ser mayor a 0.");
        RuleFor(x => x.Odometer).GreaterThan(0).WithMessage("El odómetro debe ser mayor a 0.");
    }
}

public class ImportFuelLayoutBatchValidator : AbstractValidator<ImportFuelLayoutBatchDto>
{
    public ImportFuelLayoutBatchValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.OriginalFileName).NotEmpty().WithMessage("El nombre del archivo layout es obligatorio.");
        RuleFor(x => x.Records).NotEmpty().WithMessage("El lote debe contener al menos un registro de carga.");
        RuleFor(x => x.ProcessedBy).NotEmpty().WithMessage("El usuario procesador es obligatorio.");
    }
}

public class ReconcileFuelChargeValidator : AbstractValidator<ReconcileFuelChargeDto>
{
    public ReconcileFuelChargeValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.FuelVoucherId).GreaterThan(0).WithMessage("El vale de combustible es obligatorio.");
        RuleFor(x => x.FuelChargeId).GreaterThan(0).WithMessage("La carga de combustible es obligatoria.");
        RuleFor(x => x.EvaluatedBy).NotEmpty().WithMessage("El evaluador es obligatorio.");
    }
}

public class DisperseFuelToSettlementValidator : AbstractValidator<DisperseFuelToSettlementDto>
{
    public DisperseFuelToSettlementValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.FuelChargeIds).NotEmpty().WithMessage("Debe seleccionar al menos una carga para dispersar.");
        RuleFor(x => x.SettlementFolio).NotEmpty().WithMessage("El folio de liquidación es obligatorio.");
        RuleFor(x => x.DispersedBy).NotEmpty().WithMessage("El usuario que dispersa es obligatorio.");
    }
}

public class CreateFuelStationValidator : AbstractValidator<CreateFuelStationDto>
{
    public CreateFuelStationValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.StationCode).NotEmpty().WithMessage("El código de estación es obligatorio.");
        RuleFor(x => x.Name).NotEmpty().WithMessage("El nombre de la estación es obligatorio.");
        RuleFor(x => x.CorporateName).NotEmpty().WithMessage("La razón social es obligatoria.");
        RuleFor(x => x.TaxIdRfc).NotEmpty().WithMessage("El RFC de la estación es obligatorio.");
        RuleFor(x => x.AgreedDieselPrice).GreaterThan(0).WithMessage("El precio de diésel pactado debe ser mayor a 0.");
    }
}
