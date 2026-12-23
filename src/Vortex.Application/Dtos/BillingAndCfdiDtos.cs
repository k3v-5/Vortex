using System;
using System.Collections.Generic;
using FluentValidation;

namespace Vortex.Application.Dtos
{
    public record CfdiBillingDocumentSummaryDto(
        long Id,
        long CompanyId,
        string Serie,
        string Folio,
        string TipoComprobante,
        string VersionCfdi,
        DateTime FechaEmision,
        DateTime? FechaTimbrado,
        string? UuidSat,
        string RfcEmisor,
        string RazonSocialEmisor,
        string RfcReceptor,
        string RazonSocialReceptor,
        string UsoCfdi,
        decimal Subtotal,
        decimal ImpuestosTrasladados,
        decimal ImpuestosRetenidos,
        decimal Total,
        string Moneda,
        string FormaPago,
        string MetodoPago,
        string EstadoTimbrado,
        bool HasCartaPorte
    );

    public record CfdiBillingDocumentDetailDto(
        long Id,
        long CompanyId,
        string Serie,
        string Folio,
        string TipoComprobante,
        string VersionCfdi,
        DateTime FechaEmision,
        DateTime? FechaTimbrado,
        string? UuidSat,
        string RfcEmisor,
        string RazonSocialEmisor,
        string RegimenFiscalEmisor,
        string RfcReceptor,
        string RazonSocialReceptor,
        string DomicilioFiscalReceptorCp,
        string RegimenFiscalReceptor,
        string UsoCfdi,
        decimal Subtotal,
        decimal Descuento,
        decimal ImpuestosTrasladados,
        decimal ImpuestosRetenidos,
        decimal Total,
        string Moneda,
        decimal TipoCambio,
        string FormaPago,
        string MetodoPago,
        string Exportacion,
        string? SelloDigitalCfd,
        string? SelloSat,
        string? NoCertificadoSat,
        string? CadenaOriginalSat,
        string? PacTimbrado,
        string EstadoTimbrado,
        string? MensajePac,
        CfdiCartaPorteSupplementDto? CartaPorteSupplement
    );

    public record CreateCfdiDocumentRequest(
        long CompanyId,
        string Serie,
        string Folio,
        string TipoComprobante,
        string RfcEmisor,
        string RazonSocialEmisor,
        string RegimenFiscalEmisor,
        string RfcReceptor,
        string RazonSocialReceptor,
        string DomicilioFiscalReceptorCp,
        string RegimenFiscalReceptor,
        string UsoCfdi,
        decimal Subtotal,
        decimal Descuento,
        decimal ImpuestosTrasladados,
        decimal ImpuestosRetenidos,
        string Moneda,
        decimal TipoCambio,
        string FormaPago,
        string MetodoPago,
        string Exportacion
    );

    public record CfdiCartaPorteSupplementDto(
        long Id,
        long CfdiBillingDocumentId,
        string IdCcp,
        string VersionCartaPorte,
        string TranspInternac,
        decimal TotalDistRecKm,
        string OrigenRfc,
        string OrigenNombre,
        decimal OrigenLatitud,
        decimal OrigenLongitud,
        string OrigenDireccion,
        DateTime OrigenFechaSalidaEstimada,
        string DestinoRfc,
        string DestinoNombre,
        decimal DestinoLatitud,
        decimal DestinoLongitud,
        string DestinoDireccion,
        DateTime DestinoFechaLlegadaEstimada,
        string PermisoSct,
        string NumPermisoSct,
        string ConfigVehicular,
        string PlacaTracto,
        int AnioModeloTracto,
        string? PlacaRemolque1,
        string? SubtipoRemolque1,
        string AseguradoraRespCivil,
        string PolizaRespCivil,
        string? AseguradoraMedAmbiente,
        string? PolizaMedAmbiente,
        string OperadorRfc,
        string OperadorNombre,
        string OperadorNumLicencia,
        int NumTotalMercancias,
        decimal PesoBrutoTotalKg,
        bool ContieneMaterialPeligroso
    );

    public record CreateCartaPorteRequest(
        long CompanyId,
        long CfdiBillingDocumentId,
        string TranspInternac,
        decimal TotalDistRecKm,
        string OrigenRfc,
        string OrigenNombre,
        decimal OrigenLatitud,
        decimal OrigenLongitud,
        string OrigenDireccion,
        DateTime OrigenFechaSalidaEstimada,
        string DestinoRfc,
        string DestinoNombre,
        decimal DestinoLatitud,
        decimal DestinoLongitud,
        string DestinoDireccion,
        DateTime DestinoFechaLlegadaEstimada,
        string PermisoSct,
        string NumPermisoSct,
        string ConfigVehicular,
        string PlacaTracto,
        int AnioModeloTracto,
        string? PlacaRemolque1,
        string? SubtipoRemolque1,
        string AseguradoraRespCivil,
        string PolizaRespCivil,
        string? AseguradoraMedAmbiente,
        string? PolizaMedAmbiente,
        string OperadorRfc,
        string OperadorCurp,
        string OperadorNombre,
        string OperadorNumLicencia,
        int NumTotalMercancias,
        decimal PesoBrutoTotalKg,
        bool ContieneMaterialPeligroso,
        string? MercanciasPayloadJson
    );

    public record CfdiRetentionPaymentSummaryDto(
        long Id,
        long CompanyId,
        string FolioInt,
        string? UuidSat,
        DateTime FechaExpedicion,
        string CveRetenc,
        string DescRetenc,
        int MesIni,
        int MesFin,
        int Ejercicio,
        string RfcReceptor,
        string NombreReceptor,
        decimal MontoTotOperacion,
        decimal MontoTotGrav,
        decimal MontoTotExent,
        decimal MontoTotRet,
        string EstadoTimbrado
    );

    public record CreateRetentionPaymentRequest(
        long CompanyId,
        string FolioInt,
        string CveRetenc,
        string DescRetenc,
        int MesIni,
        int MesFin,
        int Ejercicio,
        string RfcReceptor,
        string NombreReceptor,
        string DomicilioFiscalReceptorCp,
        decimal MontoTotOperacion,
        decimal MontoTotGrav,
        decimal MontoTotExent,
        decimal MontoTotRet,
        decimal BaseRetencionIva,
        decimal PorcentajeRetencionIva
    );

    public record CfdiCancellationRequestDto(
        long Id,
        long CompanyId,
        long CfdiBillingDocumentId,
        string UuidOriginal,
        string MotivoCancelacion,
        string? FolioSustitucionUuid,
        string JustificacionCancelacion,
        DateTime FechaSolicitud,
        DateTime? FechaRespuestaSat,
        string EstatusCancelacion,
        string SolicitadoPor,
        string? AutorizadoPor
    );

    public record CreateCancellationRequest(
        long CompanyId,
        long CfdiBillingDocumentId,
        string MotivoCancelacion, 
        string? FolioSustitucionUuid,
        string JustificacionCancelacion,
        string SolicitadoPor
    );

    public record CfdiCatalogUsoDto(
        long Id,
        string Clave,
        string Descripcion,
        bool AplicaPersonaFisica,
        bool AplicaPersonaMoral,
        string RegimenesFiscalesPermitidosCsv,
        bool IsActive
    );

    public record BillingKpisSummaryDto(
        int TotalCfdisCurrentMonth,
        decimal TotalInvoicedCurrentMonthMxn,
        int TimbradasCartaPorteCount,
        int ActiveCancellationRequestsCount,
        int RetencionesTimbradasCount,
        decimal TotalRetainedTaxCurrentMonthMxn
    );

    public class CreateCfdiDocumentRequestValidator : AbstractValidator<CreateCfdiDocumentRequest>
    {
        public CreateCfdiDocumentRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
            RuleFor(x => x.Folio).NotEmpty().WithMessage("El folio es obligatorio.");
            RuleFor(x => x.RfcEmisor).NotEmpty().Length(12, 13).WithMessage("El RFC del emisor debe tener 12 o 13 caracteres.");
            RuleFor(x => x.RfcReceptor).NotEmpty().Length(12, 13).WithMessage("El RFC del receptor debe tener 12 o 13 caracteres.");
            RuleFor(x => x.DomicilioFiscalReceptorCp).NotEmpty().Length(5).WithMessage("El Código Postal del receptor debe tener 5 dígitos.");
            RuleFor(x => x.Subtotal).GreaterThanOrEqualTo(0).WithMessage("El subtotal no puede ser negativo.");
            RuleFor(x => x.Descuento).GreaterThanOrEqualTo(0).WithMessage("El descuento no puede ser negativo.");
        }
    }

    public class CreateCartaPorteRequestValidator : AbstractValidator<CreateCartaPorteRequest>
    {
        public CreateCartaPorteRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
            RuleFor(x => x.CfdiBillingDocumentId).GreaterThan(0).WithMessage("El identificador de documento CFDI es obligatorio.");
            RuleFor(x => x.OrigenRfc).NotEmpty().WithMessage("El RFC de origen es obligatorio.");
            RuleFor(x => x.DestinoRfc).NotEmpty().WithMessage("El RFC de destino es obligatorio.");
            RuleFor(x => x.TotalDistRecKm).GreaterThan(0).WithMessage("La distancia total recorrida debe ser mayor a cero.");
            RuleFor(x => x.PlacaTracto).NotEmpty().WithMessage("La placa del tractocamión es obligatoria.");
            RuleFor(x => x.OperadorNumLicencia).NotEmpty().WithMessage("El número de licencia del operador es obligatorio.");
            RuleFor(x => x.PesoBrutoTotalKg).GreaterThan(0).WithMessage("El peso bruto total de mercancías debe ser mayor a cero.");
        }
    }

    public class CreateRetentionPaymentRequestValidator : AbstractValidator<CreateRetentionPaymentRequest>
    {
        public CreateRetentionPaymentRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
            RuleFor(x => x.FolioInt).NotEmpty().WithMessage("El folio interno es obligatorio.");
            RuleFor(x => x.CveRetenc).NotEmpty().WithMessage("La clave de retención SAT es obligatoria.");
            RuleFor(x => x.RfcReceptor).NotEmpty().Length(12, 13).WithMessage("El RFC del receptor debe tener 12 o 13 caracteres.");
            RuleFor(x => x.Ejercicio).InclusiveBetween(2020, 2030).WithMessage("El ejercicio fiscal debe ser válido.");
            RuleFor(x => x.MontoTotOperacion).GreaterThanOrEqualTo(0).WithMessage("El monto total de operación no puede ser negativo.");
            RuleFor(x => x.MontoTotRet).GreaterThanOrEqualTo(0).WithMessage("El monto total retenido no puede ser negativo.");
        }
    }

    public class CreateCancellationRequestValidator : AbstractValidator<CreateCancellationRequest>
    {
        public CreateCancellationRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
            RuleFor(x => x.CfdiBillingDocumentId).GreaterThan(0).WithMessage("El documento CFDI es obligatorio.");
            RuleFor(x => x.MotivoCancelacion).NotEmpty().Must(m => m == "01" || m == "02" || m == "03" || m == "04")
                .WithMessage("El motivo de cancelación debe ser 01, 02, 03 o 04 según el catálogo del SAT.");
            RuleFor(x => x.JustificacionCancelacion).NotEmpty().MinimumLength(5)
                .WithMessage("Debe ingresar una justificación detallada para la cancelación fiscal.");
            RuleFor(x => x.SolicitadoPor).NotEmpty().WithMessage("El usuario solicitante es obligatorio.");

            When(x => x.MotivoCancelacion == "01", () =>
            {
                RuleFor(x => x.FolioSustitucionUuid).NotEmpty()
                    .WithMessage("Para el motivo 01 (Comprobante emitido con errores con relación), el UUID sustituto es obligatorio.");
            });
        }
    }
}
