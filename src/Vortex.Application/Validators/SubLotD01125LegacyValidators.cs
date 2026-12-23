using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class SaveCargoLashingAssignmentRequestValidator : AbstractValidator<SaveCargoLashingAssignmentRequest>
{
    public SaveCargoLashingAssignmentRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId es requerido.");
        RuleFor(x => x.AssignmentOrderId).GreaterThan(0).WithMessage("AssignmentOrderId es requerido.");
        RuleFor(x => x.WorkerId).GreaterThan(0).WithMessage("WorkerId es requerido.");
        RuleFor(x => x.Tipo).NotEmpty().MaximumLength(40).WithMessage("Tipo de amarre es requerido.");
        RuleFor(x => x.Diurno).GreaterThanOrEqualTo(0m).WithMessage("Factor diurno no puede ser negativo.");
        RuleFor(x => x.Nocturno).GreaterThanOrEqualTo(0m).WithMessage("Factor nocturno no puede ser negativo.");
        RuleFor(x => x.FechaAmarre).NotEmpty().WithMessage("Fecha de amarre es requerida.");
    }
}

public class SaveTripTollBoothRequestValidator : AbstractValidator<SaveTripTollBoothRequest>
{
    public SaveTripTollBoothRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId es requerido.");
        RuleFor(x => x.AssignmentOrderId).GreaterThan(0).WithMessage("AssignmentOrderId es requerido.");
        RuleFor(x => x.TollBoothId).GreaterThan(0).WithMessage("TollBoothId es requerido.");
        RuleFor(x => x.TollBoothName).NotEmpty().MaximumLength(150).WithMessage("Nombre de caseta es requerido.");
        RuleFor(x => x.Amount).GreaterThanOrEqualTo(0m).WithMessage("Importe de caseta no puede ser negativo.");
    }
}

public class UpdateReeferThermoHoursRequestValidator : AbstractValidator<UpdateReeferThermoHoursRequest>
{
    public UpdateReeferThermoHoursRequestValidator()
    {
        RuleFor(x => x.AssignmentOrderId).GreaterThan(0).WithMessage("AssignmentOrderId es requerido.");
        RuleFor(x => x.TrailerId).GreaterThan(0).WithMessage("TrailerId es requerido.");
        RuleFor(x => x.InitialHours).GreaterThanOrEqualTo(0).WithMessage("Horas iniciales no pueden ser negativas.");
        RuleFor(x => x.FinalHours).GreaterThanOrEqualTo(0).WithMessage("Horas finales no pueden ser negativas.");
        RuleFor(x => x.LastSettlementHours).GreaterThanOrEqualTo(0).WithMessage("Horas última liquidación no pueden ser negativas.");
    }
}

public class SaveFreightOrderExternalDataRequestValidator : AbstractValidator<SaveFreightOrderExternalDataRequest>
{
    public SaveFreightOrderExternalDataRequestValidator()
    {
        RuleFor(x => x.OrderId).GreaterThan(0).WithMessage("OrderId es requerido.");
        RuleFor(x => x.InternalScaleFolio).MaximumLength(60).When(x => x.InternalScaleFolio != null);
        RuleFor(x => x.InternalCustomerFolio).MaximumLength(60).When(x => x.InternalCustomerFolio != null);
        RuleFor(x => x.WaybillRemision).MaximumLength(60).When(x => x.WaybillRemision != null);
    }
}

public class UpdateTripRouteTollsRequestValidator : AbstractValidator<UpdateTripRouteTollsRequest>
{
    public UpdateTripRouteTollsRequestValidator()
    {
        RuleFor(x => x.AssignmentOrderId).GreaterThan(0).WithMessage("AssignmentOrderId es requerido.");
        RuleFor(x => x.RelationLegId).GreaterThan(0).WithMessage("RelationLegId es requerido.");
        RuleFor(x => x.RouteLegId).GreaterThan(0).WithMessage("RouteLegId es requerido.");
    }
}

public class SaveLowesCardAssignmentRequestValidator : AbstractValidator<SaveLowesCardAssignmentRequest>
{
    public SaveLowesCardAssignmentRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId es requerido.");
        RuleFor(x => x.CardId).GreaterThan(0).WithMessage("CardId es requerido.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("EmployeeId es requerido.");
        RuleFor(x => x.AssignmentStartUtc).NotEmpty().WithMessage("Fecha inicio de asignación es requerida.");
    }
}

public class LowesCardBajaRequestValidator : AbstractValidator<LowesCardBajaRequest>
{
    public LowesCardBajaRequestValidator()
    {
        RuleFor(x => x.CardId).GreaterThan(0).WithMessage("CardId es requerido.");
        RuleFor(x => x.MotivoBaja).NotEmpty().MaximumLength(200).WithMessage("Motivo de baja es requerido.");
    }
}

public class UpdateLowesCardAssignmentEndDateRequestValidator : AbstractValidator<UpdateLowesCardAssignmentEndDateRequest>
{
    public UpdateLowesCardAssignmentEndDateRequestValidator()
    {
        RuleFor(x => x.AssignmentId).GreaterThan(0).WithMessage("AssignmentId es requerido.");
        RuleFor(x => x.AssignmentEndUtc).NotEmpty().WithMessage("Fecha fin de asignación es requerida.");
    }
}

public class BatchSaveLowesCardAssignmentRequestValidator : AbstractValidator<BatchSaveLowesCardAssignmentRequest>
{
    public BatchSaveLowesCardAssignmentRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId es requerido.");
        RuleFor(x => x.Items).NotNull().NotEmpty().WithMessage("Lista de asignaciones no puede estar vacía.");
    }
}

public class AssignUnitToGroupRequestValidator : AbstractValidator<AssignUnitToGroupRequest>
{
    public AssignUnitToGroupRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId es requerido.");
        RuleFor(x => x.GroupId).GreaterThan(0).WithMessage("GroupId es requerido.");
        RuleFor(x => x.UnitId).GreaterThan(0).WithMessage("UnitId es requerido.");
    }
}

public class BatchAssignUnitsToGroupRequestValidator : AbstractValidator<BatchAssignUnitsToGroupRequest>
{
    public BatchAssignUnitsToGroupRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId es requerido.");
        RuleFor(x => x.GroupId).GreaterThan(0).WithMessage("GroupId es requerido.");
        RuleFor(x => x.UnitIds).NotNull().NotEmpty().WithMessage("Lista de unidades no puede estar vacía.");
    }
}

public class RegisterFuelTripAuditRequestValidator : AbstractValidator<RegisterFuelTripAuditRequest>
{
    public RegisterFuelTripAuditRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId es requerido.");
        RuleFor(x => x.SettlementId).GreaterThan(0).WithMessage("SettlementId es requerido.");
        RuleFor(x => x.SettlementFolio).NotEmpty().MaximumLength(60).WithMessage("Folio de liquidación es requerido.");
        RuleFor(x => x.UnitId).GreaterThan(0).WithMessage("UnitId es requerido.");
        RuleFor(x => x.UnitEconomicNumber).NotEmpty().MaximumLength(60).WithMessage("Número económico de unidad es requerido.");
        RuleFor(x => x.OperatorId).GreaterThan(0).WithMessage("OperatorId es requerido.");
        RuleFor(x => x.OperatorName).NotEmpty().MaximumLength(200).WithMessage("Nombre de operador es requerido.");
        RuleFor(x => x.TotalKmTraveled).GreaterThanOrEqualTo(0m).WithMessage("Km recorridos no pueden ser negativos.");
        RuleFor(x => x.TotalLitersLoaded).GreaterThanOrEqualTo(0m).WithMessage("Litros cargados no pueden ser negativos.");
        RuleFor(x => x.TargetEfficiencyKmPerLiter).GreaterThan(0m).WithMessage("Rendimiento meta debe ser mayor a 0.");
    }
}
