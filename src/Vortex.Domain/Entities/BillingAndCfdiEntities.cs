using System;
using System.Collections.Generic;

namespace Vortex.Domain.Entities
{
        public class CfdiBillingDocument
    {
        public long Id { get; set; }
        public long CompanyId { get; set; }
        public string Serie { get; set; } = string.Empty;
        public string Folio { get; set; } = string.Empty;
        public string TipoComprobante { get; set; } = "I"; 
        public string VersionCfdi { get; set; } = "4.0";
        public DateTime FechaEmision { get; set; } = DateTime.UtcNow;
        public DateTime? FechaTimbrado { get; set; }
        public string? UuidSat { get; set; }

        public string RfcEmisor { get; set; } = string.Empty;
        public string RazonSocialEmisor { get; set; } = string.Empty;
        public string RegimenFiscalEmisor { get; set; } = "601";
        public string RfcReceptor { get; set; } = string.Empty;
        public string RazonSocialReceptor { get; set; } = string.Empty;
        public string DomicilioFiscalReceptorCp { get; set; } = string.Empty;
        public string RegimenFiscalReceptor { get; set; } = "601";
        public string UsoCfdi { get; set; } = "G03"; 

        public decimal Subtotal { get; set; }
        public decimal Descuento { get; set; }
        public decimal ImpuestosTrasladados { get; set; }
        public decimal ImpuestosRetenidos { get; set; }
        public decimal Total { get; set; }
        public string Moneda { get; set; } = "MXN";
        public decimal TipoCambio { get; set; } = 1.0m;

        public string FormaPago { get; set; } = "99"; 
        public string MetodoPago { get; set; } = "PPD"; 
        public string Exportacion { get; set; } = "01"; 

        public string? SelloDigitalCfd { get; set; }
        public string? SelloSat { get; set; }
        public string? NoCertificadoSat { get; set; }
        public string? CadenaOriginalSat { get; set; }
        public string? PacTimbrado { get; set; }
        public string EstadoTimbrado { get; set; } = "Borrador"; 
        public string? MensajePac { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }

        public virtual CfdiCartaPorteSupplement? CartaPorteSupplement { get; set; }
        public virtual ICollection<CfdiCancellationRequest> CancellationRequests { get; set; } = new List<CfdiCancellationRequest>();
    }

        public class CfdiCartaPorteSupplement
    {
        public long Id { get; set; }
        public long CompanyId { get; set; }
        public long CfdiBillingDocumentId { get; set; }
        public virtual CfdiBillingDocument? BillingDocument { get; set; }

        public string IdCcp { get; set; } = string.Empty;
        public string VersionCartaPorte { get; set; } = "3.1";
        public string TranspInternac { get; set; } = "No"; 
        public string? EntradaSalidaMerc { get; set; }
        public string? PaisOrigenDestino { get; set; }
        public string? ViaEntradaSalida { get; set; }
        public decimal TotalDistRecKm { get; set; }

        public string OrigenRfc { get; set; } = string.Empty;
        public string OrigenNombre { get; set; } = string.Empty;
        public decimal OrigenLatitud { get; set; }
        public decimal OrigenLongitud { get; set; }
        public string OrigenDireccion { get; set; } = string.Empty;
        public DateTime OrigenFechaSalidaEstimada { get; set; }

        public string DestinoRfc { get; set; } = string.Empty;
        public string DestinoNombre { get; set; } = string.Empty;
        public decimal DestinoLatitud { get; set; }
        public decimal DestinoLongitud { get; set; }
        public string DestinoDireccion { get; set; } = string.Empty;
        public DateTime DestinoFechaLlegadaEstimada { get; set; }

        public string PermisoSct { get; set; } = "TPAF01";
        public string NumPermisoSct { get; set; } = string.Empty;
        public string ConfigVehicular { get; set; } = "T3S2";
        public string PlacaTracto { get; set; } = string.Empty;
        public int AnioModeloTracto { get; set; }
        public string? PlacaRemolque1 { get; set; }
        public string? SubtipoRemolque1 { get; set; }
        public string? PlacaRemolque2 { get; set; }
        public string? SubtipoRemolque2 { get; set; }

        public string AseguradoraRespCivil { get; set; } = string.Empty;
        public string PolizaRespCivil { get; set; } = string.Empty;
        public string? AseguradoraMedAmbiente { get; set; }
        public string? PolizaMedAmbiente { get; set; }

        public string OperadorRfc { get; set; } = string.Empty;
        public string OperadorCurp { get; set; } = string.Empty;
        public string OperadorNombre { get; set; } = string.Empty;
        public string OperadorNumLicencia { get; set; } = string.Empty;

        public int NumTotalMercancias { get; set; }
        public decimal PesoBrutoTotalKg { get; set; }
        public string UnidadPeso { get; set; } = "KGM";
        public string MercanciasPayloadJson { get; set; } = "[]";
        public bool ContieneMaterialPeligroso { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class CfdiRetentionPayment
    {
        public long Id { get; set; }
        public long CompanyId { get; set; }
        public string FolioInt { get; set; } = string.Empty;
        public string? UuidSat { get; set; }
        public DateTime FechaExpedicion { get; set; } = DateTime.UtcNow;
        public string CveRetenc { get; set; } = "18"; 
        public string DescRetenc { get; set; } = "Servicios de autotransporte terrestre de bienes";

        public int MesIni { get; set; }
        public int MesFin { get; set; }
        public int Ejercicio { get; set; }

        public string RfcReceptor { get; set; } = string.Empty;
        public string NombreReceptor { get; set; } = string.Empty;
        public string NacionalidadReceptor { get; set; } = "Nacional"; 
        public string DomicilioFiscalReceptorCp { get; set; } = string.Empty;

        public decimal MontoTotOperacion { get; set; }
        public decimal MontoTotGrav { get; set; }
        public decimal MontoTotExent { get; set; }
        public decimal MontoTotRet { get; set; }
        public decimal BaseRetencionIva { get; set; }
        public decimal PorcentajeRetencionIva { get; set; } = 4.0m; 

        public string EstadoTimbrado { get; set; } = "Borrador"; 
        public string? SelloSat { get; set; }
        public string? NoCertificadoSat { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class CfdiCancellationRequest
    {
        public long Id { get; set; }
        public long CompanyId { get; set; }
        public long CfdiBillingDocumentId { get; set; }
        public virtual CfdiBillingDocument? BillingDocument { get; set; }

        public string UuidOriginal { get; set; } = string.Empty;
        public string MotivoCancelacion { get; set; } = "02"; 
        public string? FolioSustitucionUuid { get; set; } 
        public string JustificacionCancelacion { get; set; } = string.Empty;
        public DateTime FechaSolicitud { get; set; } = DateTime.UtcNow;
        public DateTime? FechaRespuestaSat { get; set; }
        public string EstatusCancelacion { get; set; } = "EnProceso"; 
        public string? AcuseCancelacionXml { get; set; }
        public string SolicitadoPor { get; set; } = string.Empty;
        public string? AutorizadoPor { get; set; }
        public string HashSeguridad { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class CfdiCatalogUso
    {
        public long Id { get; set; }
        public string Clave { get; set; } = string.Empty; 
        public string Descripcion { get; set; } = string.Empty;
        public bool AplicaPersonaFisica { get; set; }
        public bool AplicaPersonaMoral { get; set; }
        public string RegimenesFiscalesPermitidosCsv { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class CfdiAuditLog
    {
        public long Id { get; set; }
        public long CompanyId { get; set; }
        public string DocumentType { get; set; } = string.Empty; 
        public string DocumentFolioOrUuid { get; set; } = string.Empty;
        public string ActionTaken { get; set; } = string.Empty;
        public string PerformedBy { get; set; } = string.Empty;
        public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
        public string CryptographicHash { get; set; } = string.Empty;
    }
}
