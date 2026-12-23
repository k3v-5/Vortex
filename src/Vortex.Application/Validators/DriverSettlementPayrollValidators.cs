using System;
using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateDriverPayrollSettlementDtoValidator : AbstractValidator<CreateDriverPayrollSettlementDto>
{
    public CreateDriverPayrollSettlementDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de la empresa debe ser mayor a 0.");
        RuleFor(x => x.PeriodNumber).InclusiveBetween(1, 53).WithMessage("El número de periodo debe estar entre 1 y 53.");
        RuleFor(x => x.DriverEmployeeId).GreaterThan(0).WithMessage("El ID del operador debe ser válido.");
        RuleFor(x => x.DriverFullName).NotEmpty().MaximumLength(200).WithMessage("El nombre del operador es obligatorio.");
        RuleFor(x => x.TractorUnitCode).NotEmpty().MaximumLength(50).WithMessage("El código del tractocamión es obligatorio.");
        RuleFor(x => x.TripsCount).GreaterThanOrEqualTo(0).WithMessage("El conteo de viajes no puede ser negativo.");
        RuleFor(x => x.TotalLoadedKm).GreaterThanOrEqualTo(0).WithMessage("El kilometraje cargado no puede ser negativo.");
        RuleFor(x => x.TotalEmptyKm).GreaterThanOrEqualTo(0).WithMessage("El kilometraje vacío no puede ser negativo.");
        RuleFor(x => x.FinalOdometer).GreaterThanOrEqualTo(x => x.InitialOdometer).WithMessage("El odómetro final debe ser mayor o igual al inicial.");
        RuleFor(x => x.ActualDieselLiters).GreaterThanOrEqualTo(0).WithMessage("Los litros reales de diésel no pueden ser negativos.");
        RuleFor(x => x.FreightTotalBilled).GreaterThanOrEqualTo(0).WithMessage("La base de flete facturado no puede ser negativa.");
        RuleFor(x => x.TripBaseSalary).GreaterThanOrEqualTo(0).WithMessage("El salario base no puede ser negativo.");
    }
}

public class AuthorizeDriverPayrollSettlementDtoValidator : AbstractValidator<AuthorizeDriverPayrollSettlementDto>
{
    public AuthorizeDriverPayrollSettlementDtoValidator()
    {
        RuleFor(x => x.SettlementId).GreaterThan(0).WithMessage("El ID de la liquidación debe ser mayor a 0.");
        RuleFor(x => x.AuthorizedByUser).NotEmpty().MaximumLength(100).WithMessage("El usuario autorizador es obligatorio.");
    }
}

public class RevokeDriverPayrollSettlementDtoValidator : AbstractValidator<RevokeDriverPayrollSettlementDto>
{
    public RevokeDriverPayrollSettlementDtoValidator()
    {
        RuleFor(x => x.SettlementId).GreaterThan(0).WithMessage("El ID de la liquidación debe ser mayor a 0.");
        RuleFor(x => x.RevokedByUser).NotEmpty().MaximumLength(100).WithMessage("El usuario que revoca es obligatorio.");
        RuleFor(x => x.RevocationReason).NotEmpty().MinimumLength(5).MaximumLength(500).WithMessage("El motivo de revocación debe tener al menos 5 caracteres.");
    }
}

public class CancelDriverPayrollSettlementDtoValidator : AbstractValidator<CancelDriverPayrollSettlementDto>
{
    public CancelDriverPayrollSettlementDtoValidator()
    {
        RuleFor(x => x.SettlementId).GreaterThan(0).WithMessage("El ID de la liquidación debe ser mayor a 0.");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100).WithMessage("El usuario que cancela es obligatorio.");
        RuleFor(x => x.CancellationReason).NotEmpty().MinimumLength(5).MaximumLength(500).WithMessage("El motivo de cancelación debe tener al menos 5 caracteres.");
    }
}

public class AddSettlementBonusDtoValidator : AbstractValidator<AddSettlementBonusDto>
{
    public AddSettlementBonusDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de la empresa debe ser mayor a 0.");
        RuleFor(x => x.DriverPayrollSettlementId).GreaterThan(0).WithMessage("El ID de la liquidación es obligatorio.");
        RuleFor(x => x.BonusDescription).NotEmpty().MaximumLength(200).WithMessage("La descripción del bono es obligatoria.");
        RuleFor(x => x.BonusAmount).GreaterThan(0).WithMessage("El importe del bono debe ser positivo.");
        RuleFor(x => x.ApprovedByUser).NotEmpty().MaximumLength(100).WithMessage("El usuario que aprueba el bono es obligatorio.");
    }
}

public class AddSettlementExpenseDtoValidator : AbstractValidator<AddSettlementExpenseDto>
{
    public AddSettlementExpenseDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de la empresa debe ser mayor a 0.");
        RuleFor(x => x.DriverPayrollSettlementId).GreaterThan(0).WithMessage("El ID de la liquidación es obligatorio.");
        RuleFor(x => x.TicketInvoiceNumber).NotEmpty().MaximumLength(100).WithMessage("El número de ticket o factura es obligatorio.");
        RuleFor(x => x.ExpenseAmount).GreaterThan(0).WithMessage("El monto del gasto debe ser positivo.");
        RuleFor(x => x.ApprovedByUser).NotEmpty().MaximumLength(100).WithMessage("El usuario que aprueba el gasto es obligatorio.");
    }
}

public class AuditSettlementDocumentDtoValidator : AbstractValidator<AuditSettlementDocumentDto>
{
    public AuditSettlementDocumentDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de la empresa debe ser mayor a 0.");
        RuleFor(x => x.DriverPayrollSettlementId).GreaterThan(0).WithMessage("El ID de la liquidación es obligatorio.");
        RuleFor(x => x.TripFolio).NotEmpty().MaximumLength(100).WithMessage("El folio de viaje es obligatorio.");
        RuleFor(x => x.DocumentType).NotEmpty().MaximumLength(100).WithMessage("El tipo de documento es obligatorio.");
        RuleFor(x => x.AuditedByUser).NotEmpty().MaximumLength(100).WithMessage("El usuario auditor es obligatorio.");
    }
}

public class GenerateBankBatchDtoValidator : AbstractValidator<GenerateBankBatchDto>
{
    public GenerateBankBatchDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de la empresa debe ser mayor a 0.");
        RuleFor(x => x.SourceAccount).NotEmpty().MaximumLength(50).WithMessage("La cuenta bancaria de origen es obligatoria.");
        RuleFor(x => x.SettlementIds).NotEmpty().WithMessage("Debe incluir al menos una liquidación en el lote bancario.");
        RuleFor(x => x.DispersedByUser).NotEmpty().MaximumLength(100).WithMessage("El usuario tesorero es obligatorio.");
    }
}
