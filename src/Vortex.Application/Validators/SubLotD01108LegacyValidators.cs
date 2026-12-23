using System;
using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class SaveTaxContributorOperationTypeLegacyRequestValidator : AbstractValidator<SaveTaxContributorOperationTypeLegacyRequest>
{
    public SaveTaxContributorOperationTypeLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Clave)
            .NotEmpty().WithMessage("Favor de Seleccionar un Tipo de Régimen")
            .MaximumLength(30).WithMessage("La clave no puede superar 30 caracteres.");
        RuleFor(x => x.Descripcion)
            .NotEmpty().WithMessage("Favor de capturar la Descripción.")
            .MaximumLength(200).WithMessage("La descripción no puede superar 200 caracteres.");
    }
}

public class SaveLoanAgreementTypeLegacyRequestValidator : AbstractValidator<SaveLoanAgreementTypeLegacyRequest>
{
    public SaveLoanAgreementTypeLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Concept)
            .NotEmpty().WithMessage("El campo Concepto es requerido.")
            .MaximumLength(150).WithMessage("El Concepto no puede superar 150 caracteres.");
        RuleFor(x => x.IdPersonaAutoriza)
            .GreaterThan(0).WithMessage("Favor de capturar la persona que autoriza.");
        RuleFor(x => x.IdTipoCuenta)
            .GreaterThan(0)
            .When(x => x.CuentaContableOperador)
            .WithMessage("Favor de capturar el tipo de concepto.");
        RuleFor(x => x.AccountingExpenseAccountId)
            .Must(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "0")
            .When(x => x.GeneraPoliza)
            .WithMessage("Debe capturar una cuenta contable antes de guardar.");
        RuleFor(x => x.ClaveReporteCfdi)
            .NotEmpty()
            .When(x => x.ParaTimbrado)
            .WithMessage("Debe capturar la clave CFDI para timbrado.")
            .MaximumLength(50)
            .When(x => !string.IsNullOrWhiteSpace(x.ClaveReporteCfdi));
    }
}

public class SaveSupplierTypeCatalogLegacyRequestValidator : AbstractValidator<SaveSupplierTypeCatalogLegacyRequest>
{
    public SaveSupplierTypeCatalogLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre del tipo de proveedor es requerido.")
            .MaximumLength(120).WithMessage("El nombre no puede superar 120 caracteres.");
        RuleFor(x => x.Comentario)
            .MaximumLength(300)
            .When(x => !string.IsNullOrWhiteSpace(x.Comentario));
    }
}

public class SaveSatRelationTypeLegacyRequestValidator : AbstractValidator<SaveSatRelationTypeLegacyRequest>
{
    public SaveSatRelationTypeLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.CodigoSat)
            .NotEmpty().WithMessage("La clave SAT es requerida.")
            .MaximumLength(20).WithMessage("La clave SAT no puede superar 20 caracteres.");
        RuleFor(x => x.DescripcionSat)
            .NotEmpty().WithMessage("La descripción SAT es requerida.")
            .MaximumLength(200).WithMessage("La descripción SAT no puede superar 200 caracteres.");
        RuleFor(x => x)
            .Must(x => !x.FechaInicioVigencia.HasValue || !x.FechaFinVigencia.HasValue || x.FechaFinVigencia.Value >= x.FechaInicioVigencia.Value)
            .WithMessage("La fecha fin de vigencia no puede ser menor que la fecha inicio de vigencia.");
    }
}

public class SaveDocumentAttachmentTypeLegacyRequestValidator : AbstractValidator<SaveDocumentAttachmentTypeLegacyRequest>
{
    public SaveDocumentAttachmentTypeLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.NombreCorto)
            .NotEmpty().WithMessage("El nombre corto del tipo de adjunto es requerido.")
            .MaximumLength(60).WithMessage("El nombre corto no puede superar 60 caracteres.");
        RuleFor(x => x.Catalogo).GreaterThanOrEqualTo(0);
        RuleFor(x => x.LimiteDias).GreaterThanOrEqualTo(0);
        RuleFor(x => x.OrdenAparicion).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Comments)
            .MaximumLength(300)
            .When(x => !string.IsNullOrWhiteSpace(x.Comments));
    }
}

public class SaveDocumentAttachmentRuleStatusLegacyRequestValidator : AbstractValidator<SaveDocumentAttachmentRuleStatusLegacyRequest>
{
    public SaveDocumentAttachmentRuleStatusLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.DocumentAttachmentTypeId).GreaterThan(0);
        RuleFor(x => x.ValidationRuleId).GreaterThan(0);
        RuleFor(x => x.RuleKind)
            .NotEmpty()
            .Must(k => k.Equals("VALIDATION", StringComparison.OrdinalIgnoreCase) || k.Equals("WARNING", StringComparison.OrdinalIgnoreCase))
            .WithMessage("RuleKind debe ser VALIDATION o WARNING.");
    }
}

public class UpdateDocumentAttachmentRuleParameterLegacyRequestValidator : AbstractValidator<UpdateDocumentAttachmentRuleParameterLegacyRequest>
{
    public UpdateDocumentAttachmentRuleParameterLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.DocumentAttachmentTypeId).GreaterThan(0);
        RuleFor(x => x.ValidationRuleId).GreaterThan(0);
        RuleFor(x => x.RuleKind)
            .NotEmpty()
            .Must(k => k.Equals("VALIDATION", StringComparison.OrdinalIgnoreCase) || k.Equals("WARNING", StringComparison.OrdinalIgnoreCase))
            .WithMessage("RuleKind debe ser VALIDATION o WARNING.");
        RuleFor(x => x.ValorParametroEmpresa).NotNull().MaximumLength(100);
    }
}

public class SavePettyCashMovementTypeLegacyRequestValidator : AbstractValidator<SavePettyCashMovementTypeLegacyRequest>
{
    public SavePettyCashMovementTypeLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es requerido.")
            .MaximumLength(100).WithMessage("El nombre no puede superar 100 caracteres.");
        RuleFor(x => x.ImportePorDefault).GreaterThanOrEqualTo(0m).WithMessage("El importe por default debe ser mayor o igual a cero.");
        RuleFor(x => x.MonedaPorDefault)
            .NotEmpty().WithMessage("Ingrese Tipo Moneda.")
            .Must(m => m.Trim().Equals("PESOS", StringComparison.OrdinalIgnoreCase) || m.Trim().Equals("DOLARES", StringComparison.OrdinalIgnoreCase))
            .WithMessage("MonedaPorDefault debe ser PESOS o DOLARES.");
    }
}
