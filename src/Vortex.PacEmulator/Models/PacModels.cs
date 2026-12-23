using System;
using System.Collections.Generic;

namespace Vortex.PacEmulator.Models;

public record PacTimbradoRequest(
    string Folio,
    string Serie,
    DateTime FechaEmisionUtc,
    string RfcEmisor,
    string NombreEmisor,
    string RegimenFiscalEmisor,
    string LugarExpedicion, 
    string RfcReceptor,
    string NombreReceptor,
    string DomicilioFiscalReceptor, 
    string RegimenFiscalReceptor,
    string UsoCFDI,
    string? FormaPago,
    string? MetodoPago,
    string Moneda,
    string TipoDeComprobante, 
    decimal SubTotal,
    decimal Total,
    decimal TotalImpuestosTrasladados,
    decimal TotalImpuestosRetenidos,
    IReadOnlyList<PacConcepto> Conceptos,
    PacCartaPorteData? CartaPorte = null,
    PacPagosData? Pagos = null
);

public record PacConcepto(
    string ClaveProdServ,
    string? NoIdentificacion,
    decimal Cantidad,
    string ClaveUnidad,
    string Unidad,
    string Descripcion,
    decimal ValorUnitario,
    decimal Importe,
    string ObjetoImp, 
    decimal TrasladoIvaImporte = 0,
    decimal RetencionIvaImporte = 0
);

public record PacCartaPorteData(
    string Version, 
    string IdCCP, 
    string TranspInternac, 
    decimal TotalDistRec,
    IReadOnlyList<PacUbicacion> Ubicaciones,
    IReadOnlyList<PacMercancia> Mercancias,
    PacAutotransporte Autotransporte,
    PacSeguros Seguros,
    IReadOnlyList<PacFiguraTransporte> FiguraTransporte
);

public record PacUbicacion(
    string TipoUbicacion, 
    string RfcRemitenteDestinatario,
    string NombreRemitenteDestinatario,
    DateTime FechaHoraSalidaLlegadaUtc,
    decimal DistanciaRecorrida,
    string CodigoPostal,
    string Estado,
    string Municipio,
    string Calle,
    string Pais = "MEX"
);

public record PacMercancia(
    string BienesTransp, 
    string Descripcion,
    decimal Cantidad,
    string ClaveUnidad,
    decimal PesoEnKg,
    decimal ValorMercancia = 0,
    string Moneda = "MXN"
);

public record PacAutotransporte(
    string PermSCT, 
    string NumPermisoSCT,
    string ConfigVehicular, 
    string PlacaVM,
    int AnioModeloVM,
    decimal PesoBrutoVehicular = 0m
);

public record PacSeguros(
    string AseguraRespCivil,
    string PolizaRespCivil
);

public record PacFiguraTransporte(
    string TipoFigura, 
    string RfcFigura,
    string NumLicencia,
    string NombreFigura
);

public record PacTimbradoResult(
    bool Success,
    string Uuid,
    DateTime FechaTimbradoUtc,
    string RfcProvCertif,
    string NoCertificadoSAT,
    string SelloCFD,
    string SelloSAT,
    string CadenaOriginalSAT,
    string QrCodeString,
    string XmlTimbrado,
    string CodigoRespuestaSat,
    string MensajeRespuestaSat
);

public record PacCancelacionRequest(
    string Uuid,
    string RfcEmisor,
    string RfcReceptor,
    decimal Total,
    string MotivoCancelacion, 
    string? FolioSustitucion = null
);

public record PacCancelacionResult(
    bool Success,
    string Uuid,
    string EstatusCancelacion, 
    string CodigoResultadoSat, 
    DateTime FechaCancelacionUtc,
    string AcuseCancelacionXml,
    string Mensaje
);

public record PacStatusResult(
    string Uuid,
    string EstadoSat, 
    string EsCancelable, 
    string EstatusCancelacion,
    DateTime FechaConsultaUtc
);
