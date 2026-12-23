using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class SaveBusinessSubLineLegacyRequestValidator : AbstractValidator<SaveBusinessSubLineLegacyRequest>
{
    public SaveBusinessSubLineLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.OwnerId).GreaterThan(0).WithMessage("Llena el formulario completo!");
        RuleFor(x => x.TelecomBusinessLineId).GreaterThan(0).WithMessage("Llena el formulario completo!");
        RuleFor(x => x.SubLineName)
            .NotEmpty().WithMessage("Llena el formulario completo!")
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("Llena el formulario completo!")
            .MaximumLength(50).WithMessage("El nombre de la sub-línea no puede exceder 50 caracteres.");
    }
}

public sealed class SaveBeneficiaryBranchLegacyRequestValidator : AbstractValidator<SaveBeneficiaryBranchLegacyRequest>
{
    public SaveBeneficiaryBranchLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.BeneficiaryId).GreaterThan(0).WithMessage("El beneficiario es obligatorio.");
        RuleFor(x => x.BranchName)
            .NotEmpty().WithMessage("El nombre de la sucursal es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre de la sucursal no puede exceder 150 caracteres.");
    }
}

public sealed class SaveBeneficiaryBranchAccountingAccountLegacyRequestValidator : AbstractValidator<SaveBeneficiaryBranchAccountingAccountLegacyRequest>
{
    public SaveBeneficiaryBranchAccountingAccountLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.BeneficiaryBranchId).GreaterThan(0).WithMessage("La sucursal de beneficiario es obligatoria.");
        RuleFor(x => x.AccountingAccountId).GreaterThan(0).WithMessage("La cuenta contable es obligatoria.");
        RuleFor(x => x.AccountTypeId).GreaterThan(0).WithMessage("El tipo de cuenta es obligatorio.");
        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("La moneda es obligatoria.")
            .Must(c => !string.IsNullOrWhiteSpace(c) && c.Trim() != "-1")
            .WithMessage("Favor de seleccionar una Moneda.");
    }
}

public sealed class DispatchRequisitionItemRequestValidator : AbstractValidator<DispatchRequisitionItemRequest>
{
    public DispatchRequisitionItemRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.RequisitionId).GreaterThan(0).WithMessage("El identificador de requisición es obligatorio.");
        RuleFor(x => x.RequisitionItemId).GreaterThan(0).WithMessage("La partida de requisición es obligatoria.");
        RuleFor(x => x.WarehouseId).GreaterThan(0).WithMessage("El almacén de salida es obligatorio.");
        RuleFor(x => x.QuantityToDispatch).GreaterThan(0m).WithMessage("La cantidad a surtir debe ser mayor a cero.");
    }
}

public sealed class SaveSuspensionCalibrationLegacyRequestValidator : AbstractValidator<SaveSuspensionCalibrationLegacyRequest>
{
    public SaveSuspensionCalibrationLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa es obligatorio.");
        RuleFor(x => x.TrailerNumber).NotEmpty().MaximumLength(50).WithMessage("El número de remolque es obligatorio.");
        RuleFor(x => x.RideHeightTargetMm).GreaterThan(0m).WithMessage("La altura objetivo de suspensión debe ser mayor a cero.");
        RuleFor(x => x.RideHeightActualMm).GreaterThan(0m).WithMessage("La altura real de suspensión debe ser mayor a cero.");
        RuleFor(x => x.CalibratedBy).NotEmpty().WithMessage("El técnico calibrador es obligatorio.");
    }
}

public sealed class SaveOperatorWageScaleLegacyRequestValidator : AbstractValidator<SaveOperatorWageScaleLegacyRequest>
{
    public SaveOperatorWageScaleLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del tabulador es obligatorio.")
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("No puede quedar vacío ni contener únicamente espacios.")
            .MaximumLength(150).WithMessage("El nombre del tabulador no puede exceder 150 caracteres.");
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("La descripción del tabulador es obligatoria.")
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("No puede quedar vacío ni contener únicamente espacios.")
            .MaximumLength(300).WithMessage("La descripción del tabulador no puede exceder 300 caracteres.");
    }
}

public sealed class SaveTireRoadsideRepairLegacyRequestValidator : AbstractValidator<SaveTireRoadsideRepairLegacyRequest>
{
    public SaveTireRoadsideRepairLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.PositionNumber).GreaterThan(0).WithMessage("La posición de llanta debe ser mayor a cero.");
        RuleFor(x => x.RouteLocation).NotEmpty().MaximumLength(200).WithMessage("La ubicación de carretera es obligatoria.");
        RuleFor(x => x.Cost).GreaterThan(0m).WithMessage("El costo de la talacha debe ser mayor a cero.");
        RuleFor(x => x)
            .Must(r => (r.RepairTypeCatalogId ?? 0) > 0 || !string.IsNullOrWhiteSpace(r.RepairTypeName))
            .WithMessage("El tipo de reparación de talacha es obligatorio.");
        RuleFor(x => x)
            .Must(r => !(r.OperatorReimbursement && r.SupplierPayment))
            .WithMessage("No se puede marcar simultáneamente reembolso a operador y pago a proveedor.");
    }
}
