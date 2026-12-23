using System;
using System.Collections.Generic;

namespace Vortex.Domain.Entities;

public class CustomerBankDepositRecord
{
    public int Id { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int CompanyId { get; set; }
    public int BeneficiarioId { get; set; }
    public string ClienteNombre { get; set; } = string.Empty;
    public string RfcCliente { get; set; } = string.Empty;
    public int BancoCuentaId { get; set; }
    public string BancoNombre { get; set; } = string.Empty;
    public string CuentaBancaria { get; set; } = string.Empty;
    public string ClabeInterbancaria { get; set; } = string.Empty;
    public DateTime FechaDeposito { get; set; }
    public string ReferenciaSpei { get; set; } = string.Empty;
    public string ClaveRastreo { get; set; } = string.Empty;
    public decimal ImporteTotal { get; set; }
    public decimal ImporteAplicado { get; set; }
    public decimal SaldoDisponible { get; set; }
    public decimal ComisionBancaria { get; set; }
    public decimal CompensacionReserva { get; set; }
    public decimal Factoraje { get; set; }
    public string Moneda { get; set; } = "MXN";
    public decimal TipoCambio { get; set; } = 1.0m;
    public string TipoDeposito { get; set; } = "Transferencia SPEI"; 
    public string Estatus { get; set; } = "Pendiente"; 
    public bool Conciliado { get; set; }
    public DateTime? FechaConciliacion { get; set; }
    public string? UsuarioConcilia { get; set; }
    public string? Notas { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<CustomerPaymentApplicationRecord> Aplicaciones { get; set; } = new List<CustomerPaymentApplicationRecord>();
    public virtual ICollection<DepositDocumentAttachment> Documentos { get; set; } = new List<DepositDocumentAttachment>();
}

public class CustomerPaymentApplicationRecord
{
    public int Id { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int CompanyId { get; set; }
    public int DepositoId { get; set; }
    public int BeneficiarioId { get; set; }
    public string ClienteNombre { get; set; } = string.Empty;
    public DateTime FechaAplicacion { get; set; } = DateTime.UtcNow;
    public decimal MontoTotalAplicado { get; set; }
    public decimal MontoComision { get; set; }
    public decimal MontoCompensacion { get; set; }
    public decimal SaldoRestanteDeposito { get; set; }
    public string TokenAplicacion { get; set; } = Guid.NewGuid().ToString("N");
    public int? PolizaContableId { get; set; }
    public string Estatus { get; set; } = "Aplicado"; 
    public string? Notas { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual CustomerBankDepositRecord? Deposito { get; set; }
    public virtual ICollection<CustomerPaymentApplicationItemRecord> Partidas { get; set; } = new List<CustomerPaymentApplicationItemRecord>();
    public virtual CfdiPaymentComplementRep? ComplementoPago { get; set; }
}

public class CustomerPaymentApplicationItemRecord
{
    public int Id { get; set; }
    public int AplicacionId { get; set; }
    public int FacturaId { get; set; }
    public string SerieDR { get; set; } = string.Empty;
    public string FolioDR { get; set; } = string.Empty;
    public string UuidFactura { get; set; } = string.Empty;
    public string MonedaDR { get; set; } = "MXN";
    public decimal EquivalenciaDR { get; set; } = 1.0m;
    public int NumParcialidad { get; set; } = 1;
    public decimal ImpSaldoAnt { get; set; }
    public decimal ImpPagado { get; set; }
    public decimal ImpSaldoInsoluto { get; set; }
    public string ObjetoImpDR { get; set; } = "02"; 
    public decimal BaseIva16 { get; set; }
    public decimal ImporteIva16 { get; set; }
    public decimal RetencionIva4 { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";

    public virtual CustomerPaymentApplicationRecord? Aplicacion { get; set; }
}

public class CfdiPaymentComplementRep
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int DepositoId { get; set; }
    public int AplicacionId { get; set; }
    public string Serie { get; set; } = "PAG";
    public string Folio { get; set; } = string.Empty;
    public DateTime FechaEmision { get; set; } = DateTime.UtcNow;
    public DateTime FechaPago { get; set; }
    public string FormaPagoSat { get; set; } = "03"; 
    public string MonedaPago { get; set; } = "MXN";
    public decimal TipoCambioPago { get; set; } = 1.0m;
    public decimal MontoTotal { get; set; }

    public string RfcEmisor { get; set; } = string.Empty;
    public string NombreEmisor { get; set; } = string.Empty;
    public string RegimenFiscalEmisor { get; set; } = "601";
    public string CodigoPostalEmisor { get; set; } = string.Empty;

    public int BeneficiarioId { get; set; }
    public string RfcReceptor { get; set; } = string.Empty;
    public string NombreReceptor { get; set; } = string.Empty;
    public string DomicilioFiscalReceptor { get; set; } = string.Empty;
    public string RegimenFiscalReceptor { get; set; } = "601";
    public string UsoCfdi { get; set; } = "CP01"; 

    public string? CtaOrdenanteRfc { get; set; }
    public string? CtaOrdenanteBanco { get; set; }
    public string? CtaOrdenanteCuenta { get; set; }
    public string? CtaBeneficiarioRfc { get; set; }
    public string? CtaBeneficiarioCuenta { get; set; }
    public string? ClaveRastreoSpei { get; set; }

    public string? UuidSat { get; set; }
    public DateTime? FechaTimbradoSat { get; set; }
    public string? SelloDigitalSat { get; set; }
    public string? NoCertificadoSat { get; set; }
    public string? CadenaOriginalSat { get; set; }
    public string EstatusTimbrado { get; set; } = "Generado"; 
    public string? AcuseCancelacion { get; set; }

    public decimal TotalTrasladosBaseIva16 { get; set; }
    public decimal TotalTrasladosIva16 { get; set; }
    public decimal TotalRetencionesIva { get; set; }
    public decimal TotalRetencionesIsr { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual CustomerPaymentApplicationRecord? Aplicacion { get; set; }
    public virtual ICollection<PaymentComplementDoctoRelacionado> DocumentosRelacionados { get; set; } = new List<PaymentComplementDoctoRelacionado>();
}

public class PaymentComplementDoctoRelacionado
{
    public int Id { get; set; }
    public int ComplementoId { get; set; }
    public string IdDocumentoDR { get; set; } = string.Empty; 
    public string SerieDR { get; set; } = string.Empty;
    public string FolioDR { get; set; } = string.Empty;
    public string MonedaDR { get; set; } = "MXN";
    public decimal EquivalenciaDR { get; set; } = 1.0m;
    public int NumParcialidad { get; set; } = 1;
    public decimal ImpSaldoAnt { get; set; }
    public decimal ImpPagado { get; set; }
    public decimal ImpSaldoInsoluto { get; set; }
    public string ObjetoImpDR { get; set; } = "02";
    public decimal BaseIva16DR { get; set; }
    public decimal ImporteIva16DR { get; set; }
    public decimal RetencionIvaDR { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";

    public virtual CfdiPaymentComplementRep? Complemento { get; set; }
}

public class DepositDocumentAttachment
{
    public int Id { get; set; }
    public int DepositoId { get; set; }
    public int CompanyId { get; set; }
    public string TipoDocumento { get; set; } = "ComprobanteSPEI"; 
    public string NombreArchivo { get; set; } = string.Empty;
    public string ContentType { get; set; } = "application/pdf";
    public long TamanoBytes { get; set; }
    public string StoragePath { get; set; } = string.Empty;
    public string HashSha256 { get; set; } = string.Empty;
    public string? Notas { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public bool IsDeleted { get; set; }

    public virtual CustomerBankDepositRecord? Deposito { get; set; }
}

public class CustomerPaymentAuditLog
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Entidad { get; set; } = string.Empty; 
    public int EntidadId { get; set; }
    public string Accion { get; set; } = string.Empty; 
    public string Usuario { get; set; } = "SYSTEM";
    public string IpAddress { get; set; } = "127.0.0.1";
    public string DetalleJson { get; set; } = "{}";
    public string DigestSha256 { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
