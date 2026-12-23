using System;
using System.Collections.Generic;

namespace Vortex.PacEmulator.Models;

public record PacPagosData(
    string Version,
    PacPagosTotales Totales,
    IReadOnlyList<PacPagoItem> Pagos
);

public record PacPagosTotales(
    decimal MontoTotalPagos,
    decimal TotalRetencionesIVA = 0m,
    decimal TotalRetencionesISR = 0m,
    decimal TotalRetencionesIEPS = 0m,
    decimal TotalTrasladosBaseIVA16 = 0m,
    decimal TotalTrasladosImpuestoIVA16 = 0m,
    decimal TotalTrasladosBaseIVA8 = 0m,
    decimal TotalTrasladosImpuestoIVA8 = 0m,
    decimal TotalTrasladosBaseIVA0 = 0m,
    decimal TotalTrasladosImpuestoIVA0 = 0m,
    decimal TotalTrasladosBaseIVAExento = 0m
);

public record PacPagoItem(
    DateTime FechaPagoUtc,
    string FormaDePagoP,
    string MonedaP,
    decimal TipoCambioP,
    decimal Monto,
    IReadOnlyList<PacDoctoRelacionado> DoctosRelacionados,
    string? NumOperacion = null,
    string? RfcEmisorCtaOrd = null,
    string? NomBancoOrdExt = null,
    string? CtaOrdenante = null,
    string? RfcEmisorCtaBen = null,
    string? CtaBeneficiario = null,
    PacImpuestosP? Impuestos = null
);

public record PacDoctoRelacionado(
    string IdDocumento,
    string? Serie,
    string? Folio,
    string MonedaDR,
    decimal EquivalenciaDR,
    int NumParcialidad,
    decimal ImpSaldoAnt,
    decimal ImpPagado,
    decimal ImpSaldoInsoluto,
    string ObjetoImpDR = "02",
    PacImpuestosDR? Impuestos = null
);

public record PacImpuestosP(
    IReadOnlyList<PacTrasladoP>? Traslados = null,
    IReadOnlyList<PacRetencionP>? Retenciones = null
);

public record PacTrasladoP(
    decimal BaseP,
    string ImpuestoP,
    string TipoFactorP,
    decimal TasaOCuotaP,
    decimal ImporteP
);

public record PacRetencionP(
    string ImpuestoP,
    decimal ImporteP
);

public record PacImpuestosDR(
    IReadOnlyList<PacTrasladoDR>? Traslados = null,
    IReadOnlyList<PacRetencionDR>? Retenciones = null
);

public record PacTrasladoDR(
    decimal BaseDR,
    string ImpuestoDR,
    string TipoFactorDR,
    decimal TasaOCuotaDR,
    decimal ImporteDR
);

public record PacRetencionDR(
    decimal BaseDR,
    string ImpuestoDR,
    string TipoFactorDR,
    decimal TasaOCuotaDR,
    decimal ImporteDR
);

public sealed class PacCsdOptions
{
    public string? EmisorCerBase64 { get; set; }
    public string? EmisorKeyBase64 { get; set; }
    public string? EmisorKeyPassword { get; set; }
    public string? EmisorNoCertificado { get; set; }
    public string? PacSatCerBase64 { get; set; }
    public string? PacSatKeyBase64 { get; set; }
    public string? PacSatKeyPassword { get; set; }
    public string? PacSatNoCertificado { get; set; }
    public string? RfcProvCertif { get; set; }
}
