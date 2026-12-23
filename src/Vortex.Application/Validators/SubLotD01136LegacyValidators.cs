using System.Linq;
using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class RequestInvoiceCancellationV2LegacyRequestValidator : AbstractValidator<RequestInvoiceCancellationV2LegacyRequest>
{
    private static readonly string[] ValidReasons = ["01", "02", "03", "04"];

    public RequestInvoiceCancellationV2LegacyRequestValidator()
    {
        RuleFor(x => x.InvoiceId).GreaterThan(0).WithMessage("ID de factura inválido.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("ID de empresa requerido.");
        RuleFor(x => x.Folio).NotEmpty().WithMessage("El folio es obligatorio.");
        RuleFor(x => x.Series).NotEmpty().WithMessage("La serie es obligatoria.");
        RuleFor(x => x.FiscalUuid).NotEmpty().WithMessage("El UUID fiscal es obligatorio.");
        RuleFor(x => x.CancellationReasonCode)
            .Must(r => ValidReasons.Contains(r))
            .WithMessage("Motivo de cancelación SAT inválido (debe ser 01, 02, 03 o 04).");
        RuleFor(x => x.TotalAmount).GreaterThanOrEqualTo(0).WithMessage("El importe no puede ser negativo.");
        RuleFor(x => x.User).NotEmpty().WithMessage("El usuario es obligatorio.");

        When(x => x.CancellationReasonCode == "01", () =>
        {
            RuleFor(x => x.SubstituteUuid)
                .NotEmpty()
                .WithMessage("Para motivo de cancelación 01 es obligatorio indicar el UUID de la factura sustituta.");
        });
    }
}

public class LinkOrdersToSubstituteInvoiceLegacyRequestValidator : AbstractValidator<LinkOrdersToSubstituteInvoiceLegacyRequest>
{
    public LinkOrdersToSubstituteInvoiceLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("ID de empresa requerido.");
        RuleFor(x => x.OriginalInvoiceId).GreaterThan(0).WithMessage("ID de factura original requerido.");
        RuleFor(x => x.SubstituteInvoiceId).GreaterThan(0).WithMessage("ID de factura sustituta requerido.");
        RuleFor(x => x.SubstituteFolio).NotEmpty().WithMessage("El folio sustituto es obligatorio.");
        RuleFor(x => x.User).NotEmpty().WithMessage("El usuario es obligatorio.");
    }
}

public class RecalculateCancellationTripAmountsRequestValidator : AbstractValidator<RecalculateCancellationTripAmountsRequest>
{
    public RecalculateCancellationTripAmountsRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("ID de empresa requerido.");
        RuleFor(x => x.InvoiceId).GreaterThan(0).WithMessage("ID de factura requerido.");
        RuleFor(x => x.User).NotEmpty().WithMessage("El usuario es obligatorio.");
    }
}

public class UploadFileMetadataVaultLegacyRequestValidator : AbstractValidator<UploadFileMetadataVaultLegacyRequest>
{
    private static readonly string[] AllowedExtensions = [".txt", ".zip", ".xml", ".pdf"];

    public UploadFileMetadataVaultLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("ID de empresa requerido.");
        RuleFor(x => x.FileName).NotEmpty().WithMessage("El nombre de archivo es obligatorio.");
        RuleFor(x => x.OriginalFileName).NotEmpty().WithMessage("El nombre original es obligatorio.");
        RuleFor(x => x.FileExtension)
            .Must(ext => AllowedExtensions.Contains(ext.ToLowerInvariant()))
            .WithMessage("Formato de archivo no admitido (se permiten TXT, ZIP, XML y PDF).");
        RuleFor(x => x.FileSizeBytes).GreaterThan(0).WithMessage("El tamaño del archivo debe ser mayor a cero.");
        RuleFor(x => x.ChecksumSha256).NotEmpty().WithMessage("El checksum SHA-256 es obligatorio.");
        RuleFor(x => x.VaultStoragePath).NotEmpty().WithMessage("La ruta de bóveda es obligatoria.");
        RuleFor(x => x.User).NotEmpty().WithMessage("El usuario es obligatorio.");
    }
}

public class DeleteFileMetadataVaultLegacyRequestValidator : AbstractValidator<DeleteFileMetadataVaultLegacyRequest>
{
    public DeleteFileMetadataVaultLegacyRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("ID de archivo inválido.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("ID de empresa requerido.");
        RuleFor(x => x.Justification).NotEmpty().WithMessage("La justificación es obligatoria.");
        RuleFor(x => x.User).NotEmpty().WithMessage("El usuario es obligatorio.");
    }
}

public class SaveFuelDieselDispatchLegacyRequestValidator : AbstractValidator<SaveFuelDieselDispatchLegacyRequest>
{
    public SaveFuelDieselDispatchLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("ID de empresa requerido.");
        RuleFor(x => x.UnitCode).NotEmpty().WithMessage("El código de unidad es obligatorio.");
        RuleFor(x => x.DriverName).NotEmpty().WithMessage("El nombre del operador es obligatorio.");
        RuleFor(x => x.StationName).NotEmpty().WithMessage("La estación o almacén es obligatoria.");
        RuleFor(x => x.VolumeLiters).GreaterThan(0).WithMessage("El volumen en litros debe ser mayor a cero.");
        RuleFor(x => x.UnitPrice).GreaterThanOrEqualTo(0).WithMessage("El precio unitario no puede ser negativo.");
        RuleFor(x => x.OdometerReading).GreaterThanOrEqualTo(0).WithMessage("La lectura de odómetro no puede ser negativa.");
        RuleFor(x => x.FuelType).NotEmpty().WithMessage("El tipo de combustible es obligatorio.");
        RuleFor(x => x.User).NotEmpty().WithMessage("El usuario es obligatorio.");
    }
}

public class CancelFuelDieselDispatchLegacyRequestValidator : AbstractValidator<CancelFuelDieselDispatchLegacyRequest>
{
    public CancelFuelDieselDispatchLegacyRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("ID de despacho inválido.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("ID de empresa requerido.");
        RuleFor(x => x.CancellationReason).NotEmpty().WithMessage("El motivo de cancelación es obligatorio.");
        RuleFor(x => x.User).NotEmpty().WithMessage("El usuario es obligatorio.");
    }
}

public class ExecuteFuelDieselSettlementBatchLegacyRequestValidator : AbstractValidator<ExecuteFuelDieselSettlementBatchLegacyRequest>
{
    public ExecuteFuelDieselSettlementBatchLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("ID de empresa requerido.");
        RuleFor(x => x.FuelChargeIds).NotEmpty().WithMessage("Debe seleccionar al menos una carga de diesel.");
        RuleFor(x => x.ActionCode).Must(a => a == 1 || a == 2).WithMessage("Código de acción inválido (1: Liquidar, 2: Desligar).");
        RuleFor(x => x.User).NotEmpty().WithMessage("El usuario es obligatorio.");
    }
}

public class SaveFuelDieselMasterLegacyRequestValidator : AbstractValidator<SaveFuelDieselMasterLegacyRequest>
{
    public SaveFuelDieselMasterLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("ID de empresa requerido.");
        RuleFor(x => x.UnitCode).NotEmpty().WithMessage("El código de unidad es obligatorio.");
        RuleFor(x => x.DriverName).NotEmpty().WithMessage("El nombre del operador es obligatorio.");
        RuleFor(x => x.LitersPump).GreaterThanOrEqualTo(0).WithMessage("Los litros bomba no pueden ser negativos.");
        RuleFor(x => x.LitersEcm).GreaterThanOrEqualTo(0).WithMessage("Los litros ECM no pueden ser negativos.");
        RuleFor(x => x.TotalAmount).GreaterThanOrEqualTo(0).WithMessage("El importe total no puede ser negativo.");
        RuleFor(x => x.OdometerStart).GreaterThanOrEqualTo(0).WithMessage("El odómetro inicial no puede ser negativo.");
        RuleFor(x => x.OdometerEnd).GreaterThanOrEqualTo(x => x.OdometerStart).WithMessage("El odómetro final no puede ser menor al inicial.");
        RuleFor(x => x.User).NotEmpty().WithMessage("El usuario es obligatorio.");
    }
}

public class DeleteFuelDieselMasterLegacyRequestValidator : AbstractValidator<DeleteFuelDieselMasterLegacyRequest>
{
    public DeleteFuelDieselMasterLegacyRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("ID de carga maestro inválido.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("ID de empresa requerido.");
        RuleFor(x => x.Justification).NotEmpty().WithMessage("La justificación de eliminación es obligatoria.");
        RuleFor(x => x.User).NotEmpty().WithMessage("El usuario es obligatorio.");
    }
}

public class RequestCartaPorteCancellationLegacyRequestValidator : AbstractValidator<RequestCartaPorteCancellationLegacyRequest>
{
    private static readonly string[] ValidReasons = ["01", "02", "03", "04"];

    public RequestCartaPorteCancellationLegacyRequestValidator()
    {
        RuleFor(x => x.CartaPorteId).GreaterThan(0).WithMessage("ID de Carta Porte inválido.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("ID de empresa requerido.");
        RuleFor(x => x.UnitCode).NotEmpty().WithMessage("El código de unidad es obligatorio.");
        RuleFor(x => x.DriverName).NotEmpty().WithMessage("El nombre del operador es obligatorio.");
        RuleFor(x => x.InvoiceFolio).NotEmpty().WithMessage("El folio de factura es obligatorio.");
        RuleFor(x => x.FiscalUuid).NotEmpty().WithMessage("El UUID fiscal es obligatorio.");
        RuleFor(x => x.CancellationReasonSat)
            .Must(r => ValidReasons.Contains(r))
            .WithMessage("Motivo de cancelación SAT inválido (debe ser 01, 02, 03 o 04).");
        RuleFor(x => x.User).NotEmpty().WithMessage("El usuario es obligatorio.");

        When(x => x.CancellationReasonSat == "01", () =>
        {
            RuleFor(x => x.SubstituteUuid)
                .NotEmpty()
                .WithMessage("Para motivo 01 es obligatorio indicar el UUID de la Carta Porte sustituta.");
        });
    }
}

public class RegenerateCartaPorteBatchLegacyRequestValidator : AbstractValidator<RegenerateCartaPorteBatchLegacyRequest>
{
    public RegenerateCartaPorteBatchLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("ID de empresa requerido.");
        RuleFor(x => x.CartaPorteIds).NotEmpty().WithMessage("Debe seleccionar al menos un registro de Carta Porte para regenerar.");
        RuleFor(x => x.User).NotEmpty().WithMessage("El usuario es obligatorio.");
    }
}
