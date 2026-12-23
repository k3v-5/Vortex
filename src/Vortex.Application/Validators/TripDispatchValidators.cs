using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateTripDispatchAuthorizationValidator : AbstractValidator<CreateTripDispatchAuthorizationDto>
{
    public CreateTripDispatchAuthorizationValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.FreightOrderId).GreaterThan(0).WithMessage("El pedido de carga es obligatorio.");
        RuleFor(x => x.FreightOrderFolio).NotEmpty().WithMessage("El folio del pedido es obligatorio.");
        RuleFor(x => x.AssignmentOrderId).GreaterThan(0).WithMessage("La orden de asignación es obligatoria.");
        RuleFor(x => x.AssignmentOrderFolio).NotEmpty().WithMessage("El folio de asignación es obligatorio.");
        RuleFor(x => x.DriverEmployeeId).GreaterThan(0).WithMessage("El operador es obligatorio.");
        RuleFor(x => x.DriverFullName).NotEmpty().WithMessage("El nombre del operador es obligatorio.");
        RuleFor(x => x.TractorUnitCode).NotEmpty().WithMessage("La unidad tractora es obligatoria.");
        RuleFor(x => x.Trailer1Code).NotEmpty().WithMessage("El primer remolque es obligatorio.");
        RuleFor(x => x.RouteOrigin).NotEmpty().WithMessage("El origen de la ruta es obligatorio.");
        RuleFor(x => x.RouteDestination).NotEmpty().WithMessage("El destino de la ruta es obligatorio.");
    }
}

public class AuthorizeTripDispatchValidator : AbstractValidator<AuthorizeTripDispatchDto>
{
    public AuthorizeTripDispatchValidator()
    {
        RuleFor(x => x.DispatchId).GreaterThan(0).WithMessage("El identificador del despacho es obligatorio.");
        RuleFor(x => x.AuthorizerUser).NotEmpty().WithMessage("El usuario autorizador es obligatorio.");
    }
}

public class ReleaseTripDispatchValidator : AbstractValidator<ReleaseTripDispatchDto>
{
    public ReleaseTripDispatchValidator()
    {
        RuleFor(x => x.DispatchId).GreaterThan(0).WithMessage("El identificador del despacho es obligatorio.");
        RuleFor(x => x.GateOfficerUser).NotEmpty().WithMessage("El oficial de caseta es obligatorio.");
        RuleFor(x => x.DepartureOdometerKm).GreaterThan(0).WithMessage("El odómetro de salida debe ser mayor a 0.");
    }
}

public class SaveDispatchDocumentRequirementValidator : AbstractValidator<SaveDispatchDocumentRequirementDto>
{
    public SaveDispatchDocumentRequirementValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.DocumentName).NotEmpty().WithMessage("El nombre del documento es obligatorio.");
        RuleFor(x => x.Description).NotEmpty().WithMessage("La descripción es obligatoria.");
    }
}

public class AddTripRouteStretchValidator : AbstractValidator<AddTripRouteStretchDto>
{
    public AddTripRouteStretchValidator()
    {
        RuleFor(x => x.DispatchAuthorizationId).GreaterThan(0).WithMessage("El despacho es obligatorio.");
        RuleFor(x => x.StretchOrder).GreaterThan(0).WithMessage("El orden del tramo debe ser mayor a 0.");
        RuleFor(x => x.OriginLocationName).NotEmpty().WithMessage("El origen del tramo es obligatorio.");
        RuleFor(x => x.DestinationLocationName).NotEmpty().WithMessage("El destino del tramo es obligatorio.");
        RuleFor(x => x.DistanceKm).GreaterThan(0).WithMessage("La distancia en kilómetros debe ser mayor a 0.");
    }
}

public class ReportDispatchExceptionValidator : AbstractValidator<ReportDispatchExceptionDto>
{
    public ReportDispatchExceptionValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.DispatchAuthorizationId).GreaterThan(0).WithMessage("El despacho es obligatorio.");
        RuleFor(x => x.ExceptionReasonCode).NotEmpty().WithMessage("El código de excepción es obligatorio.");
        RuleFor(x => x.Description).NotEmpty().WithMessage("La descripción de la excepción es obligatoria.");
        RuleFor(x => x.ReportedByUser).NotEmpty().WithMessage("El usuario que reporta es obligatorio.");
    }
}

public class RegisterYardExpressDepartureValidator : AbstractValidator<RegisterYardExpressDepartureDto>
{
    public RegisterYardExpressDepartureValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.DispatchAuthorizationId).GreaterThan(0).WithMessage("El despacho es obligatorio.");
        RuleFor(x => x.TractorUnitCode).NotEmpty().WithMessage("La unidad tractora es obligatoria.");
        RuleFor(x => x.DriverFullName).NotEmpty().WithMessage("El nombre del operador es obligatorio.");
        RuleFor(x => x.DepartureOdometerKm).GreaterThan(0).WithMessage("El odómetro de salida debe ser mayor a 0.");
        RuleFor(x => x.GateOfficerUser).NotEmpty().WithMessage("El oficial de caseta es obligatorio.");
    }
}
