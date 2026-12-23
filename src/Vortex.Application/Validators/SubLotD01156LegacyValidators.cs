using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class UpsertOwnerPayDispatchOrderLegacyRequestValidator : AbstractValidator<UpsertOwnerPayDispatchOrderLegacyRequest>
{
    public UpsertOwnerPayDispatchOrderLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.OrderId).GreaterThan(0);
        RuleFor(x => x.UnitNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class ExecuteOwnerPayTripDispatchLegacyRequestValidator : AbstractValidator<ExecuteOwnerPayTripDispatchLegacyRequest>
{
    public ExecuteOwnerPayTripDispatchLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.OrderId).GreaterThan(0);
        RuleFor(x => x.TripEndDateUtc).GreaterThanOrEqualTo(x => x.TripStartDateUtc);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class ClearOwnerDispatchComponentLegacyRequestValidator : AbstractValidator<ClearOwnerDispatchComponentLegacyRequest>
{
    public ClearOwnerDispatchComponentLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.OrderId).GreaterThan(0);
        RuleFor(x => x.Component)
            .Must(c => c?.Trim().ToUpperInvariant() is "TEAM" or "REMOLQUE" or "OPERADOR")
            .WithMessage("Component debe ser TEAM, REMOLQUE u OPERADOR.");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class UpsertTripAttachmentDossierLegacyRequestValidator : AbstractValidator<UpsertTripAttachmentDossierLegacyRequest>
{
    public UpsertTripAttachmentDossierLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DossierFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.TripFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.ClientName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.DriverName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.TractorNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.AttachmentTypeCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.AttachmentTypeName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.ValidatedDocumentsCount).LessThanOrEqualTo(x => x.UploadedDocumentsCount);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class UpsertTripDispatchDocumentPacketLegacyRequestValidator : AbstractValidator<UpsertTripDispatchDocumentPacketLegacyRequest>
{
    public UpsertTripDispatchDocumentPacketLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DispatchFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.OrderId).GreaterThan(0);
        RuleFor(x => x.DocumentCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.DocumentName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.DocumentType).NotEmpty().MaximumLength(40);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class ApproveDispatchDocumentPacketLegacyRequestValidator : AbstractValidator<ApproveDispatchDocumentPacketLegacyRequest>
{
    public ApproveDispatchDocumentPacketLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DispatchFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.DocumentCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class UpsertOperatorUniformEndowmentLegacyRequestValidator : AbstractValidator<UpsertOperatorUniformEndowmentLegacyRequest>
{
    public UpsertOperatorUniformEndowmentLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.EndowmentFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.OperatorEmployeeNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.OperatorName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.ItemCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.ItemDescription).NotEmpty().MaximumLength(160);
        RuleFor(x => x.SizeCode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.QuantityDelivered).GreaterThan(0);
        RuleFor(x => x.UnitCostAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.EndowmentStatus)
            .Must(s => s?.Trim().ToUpperInvariant() is "ENTREGADO" or "DEVUELTO" or "COBRADO")
            .WithMessage("EndowmentStatus debe ser ENTREGADO, DEVUELTO o COBRADO.");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class RecordEcmHistoryPositionLegacyRequestValidator : AbstractValidator<RecordEcmHistoryPositionLegacyRequest>
{
    public RecordEcmHistoryPositionLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.HistoryVersion)
            .Must(v => v?.Trim().ToUpperInvariant() is "V1" or "V2")
            .WithMessage("HistoryVersion debe ser V1 o V2.");
        RuleFor(x => x.UnitCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.OdometerKm).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.CumulativeDieselLiters).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}
