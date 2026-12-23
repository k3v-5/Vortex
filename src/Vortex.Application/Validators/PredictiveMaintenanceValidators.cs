using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators
{
    public class CreateMaintenanceWorkshopValidator : AbstractValidator<CreateMaintenanceWorkshopRequest>
    {
        public CreateMaintenanceWorkshopValidator()
        {
            RuleFor(x => x.WorkshopCode)
                .NotEmpty().WithMessage("El código del taller es obligatorio.")
                .MaximumLength(30).WithMessage("El código de taller no debe exceder 30 caracteres.");

            RuleFor(x => x.WorkshopName)
                .NotEmpty().WithMessage("El nombre del taller es obligatorio.")
                .MaximumLength(150).WithMessage("El nombre del taller no debe exceder 150 caracteres.");

            RuleFor(x => x.CapacityBays)
                .GreaterThan(0).WithMessage("La capacidad de bahías de servicio debe ser mayor a 0.");

            RuleFor(x => x.HourlyLaborRate)
                .GreaterThanOrEqualTo(0).WithMessage("La tarifa por hora de mano de obra no puede ser negativa.");
        }
    }

    public class CreateDiagnosticTroubleCodeValidator : AbstractValidator<CreateDiagnosticTroubleCodeRequest>
    {
        public CreateDiagnosticTroubleCodeValidator()
        {
            RuleFor(x => x.SpnCode)
                .GreaterThan(0).WithMessage("El código SPN (Suspect Parameter Number) debe ser mayor a 0.");

            RuleFor(x => x.FmiCode)
                .GreaterThanOrEqualTo(0).WithMessage("El código FMI (Failure Mode Identifier) debe ser mayor o igual a 0.");

            RuleFor(x => x.SystemCategory)
                .NotEmpty().WithMessage("La categoría de sistema vehicular es obligatoria.")
                .MaximumLength(50).WithMessage("La categoría no debe exceder 50 caracteres.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("La descripción de la falla es obligatoria.")
                .MaximumLength(300).WithMessage("La descripción no debe exceder 300 caracteres.");

            RuleFor(x => x.DashLamp)
                .NotEmpty().WithMessage("El indicador de lámpara de tablero es obligatorio.");
        }
    }

    public class RecordEcmTelematicsValidator : AbstractValidator<RecordEcmTelematicsRequest>
    {
        public RecordEcmTelematicsValidator()
        {
            RuleFor(x => x.UnitId)
                .GreaterThan(0).WithMessage("El identificador de la unidad tractocamión es obligatorio.");

            RuleFor(x => x.UnitEconomicNumber)
                .NotEmpty().WithMessage("El número económico de la unidad es obligatorio.");

            RuleFor(x => x.OdometerKm)
                .GreaterThanOrEqualTo(0).WithMessage("El odómetro no puede ser negativo.");

            RuleFor(x => x.DefLevelPercentage)
                .InclusiveBetween(0, 100).WithMessage("El nivel de urea (DEF) debe encontrarse entre 0% y 100%.");

            RuleFor(x => x.EngineCoolantTempCelsius)
                .InclusiveBetween(-40, 150).WithMessage("La temperatura de refrigerante se encuentra fuera de rango admisible (-40°C a 150°C).");
        }
    }

    public class ReportWorkshopIncidentValidator : AbstractValidator<ReportWorkshopIncidentRequest>
    {
        public ReportWorkshopIncidentValidator()
        {
            RuleFor(x => x.UnitId)
                .GreaterThan(0).WithMessage("El identificador de la unidad es obligatorio.");

            RuleFor(x => x.UnitEconomicNumber)
                .NotEmpty().WithMessage("El número económico de la unidad es obligatorio.");

            RuleFor(x => x.IncidentDescription)
                .NotEmpty().WithMessage("La descripción de la incidencia o falla reportada es obligatoria.")
                .MaximumLength(500).WithMessage("La descripción de incidencia no debe exceder 500 caracteres.");

            RuleFor(x => x.EstimatedLaborCost)
                .GreaterThanOrEqualTo(0).WithMessage("El costo estimado de mano de obra no puede ser negativo.");

            RuleFor(x => x.EstimatedPartsCost)
                .GreaterThanOrEqualTo(0).WithMessage("El costo estimado de refacciones no puede ser negativo.");

            RuleFor(x => x.EstimatedTowingCost)
                .GreaterThanOrEqualTo(0).WithMessage("El costo estimado de grúa no puede ser negativo.");
        }
    }

    public class CreatePredictiveMaintenancePlanValidator : AbstractValidator<CreatePredictiveMaintenancePlanRequest>
    {
        public CreatePredictiveMaintenancePlanValidator()
        {
            RuleFor(x => x.PlanCode)
                .NotEmpty().WithMessage("El código del plan preventivo es obligatorio.")
                .MaximumLength(50).WithMessage("El código del plan no debe exceder 50 caracteres.");

            RuleFor(x => x.PlanName)
                .NotEmpty().WithMessage("El nombre del plan preventivo es obligatorio.")
                .MaximumLength(150).WithMessage("El nombre del plan no debe exceder 150 caracteres.");

            RuleFor(x => x.IntervalKm)
                .GreaterThan(0).WithMessage("El intervalo en kilómetros debe ser mayor a 0.");

            RuleFor(x => x.ServiceType)
                .NotEmpty().WithMessage("El tipo de servicio (SERVICIO_A, SERVICIO_B, SERVICIO_C) es obligatorio.");
        }
    }
}
