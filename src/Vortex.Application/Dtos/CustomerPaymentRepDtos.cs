using System;
using System.Collections.Generic;
using FluentValidation;

namespace Vortex.Application.Dtos;

public record CustomerBankDepositDto(
    int Id,
    string Folio,
    int CompanyId,
    int BeneficiarioId,
    string ClienteNombre,
    string RfcCliente,
    int BancoCuentaId,
    string BancoNombre,
    string CuentaBancaria,
    string ClabeInterbancaria,
    DateTime FechaDeposito,
    string ReferenciaSpei,
    string ClaveRastreo,
    decimal ImporteTotal,
    decimal ImporteAplicado,
    decimal SaldoDisponible,
    decimal ComisionBancaria,
    decimal CompensacionReserva,
    decimal Factoraje,
    string Moneda,
    decimal TipoCambio,
    string TipoDeposito,
    string Estatus,
    bool Conciliado,
    DateTime? FechaConciliacion,
    string? UsuarioConcilia,
    string? Notas,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record CustomerPaymentApplicationDto(
    int Id,
    string Folio,
    int CompanyId,
    int DepositoId,
    int BeneficiarioId,
    string ClienteNombre,
    DateTime FechaAplicacion,
    decimal MontoTotalAplicado,
    decimal MontoComision,
    decimal MontoCompensacion,
    decimal SaldoRestanteDeposito,
    string TokenAplicacion,
    int? PolizaContableId,
    string Estatus,
    string? Notas,
    DateTime CreatedAtUtc,
    string CreatedBy,
    IReadOnlyList<CustomerPaymentApplicationItemDto> Partidas
);

public record CustomerPaymentApplicationItemDto(
    int Id,
    int AplicacionId,
    int FacturaId,
    string SerieDR,
    string FolioDR,
    string UuidFactura,
    string MonedaDR,
    decimal EquivalenciaDR,
    int NumParcialidad,
    decimal ImpSaldoAnt,
    decimal ImpPagado,
    decimal ImpSaldoInsoluto,
    string ObjetoImpDR,
    decimal BaseIva16,
    decimal ImporteIva16,
    decimal RetencionIva4
);

public record CfdiPaymentComplementRepDto(
    int Id,
    int CompanyId,
    int DepositoId,
    int AplicacionId,
    string Serie,
    string Folio,
    DateTime FechaEmision,
    DateTime FechaPago,
    string FormaPagoSat,
    string MonedaPago,
    decimal TipoCambioPago,
    decimal MontoTotal,
    string RfcEmisor,
    string NombreEmisor,
    string RegimenFiscalEmisor,
    string CodigoPostalEmisor,
    int BeneficiarioId,
    string RfcReceptor,
    string NombreReceptor,
    string DomicilioFiscalReceptor,
    string RegimenFiscalReceptor,
    string UsoCfdi,
    string? CtaOrdenanteRfc,
    string? CtaOrdenanteBanco,
    string? CtaOrdenanteCuenta,
    string? CtaBeneficiarioRfc,
    string? CtaBeneficiarioCuenta,
    string? ClaveRastreoSpei,
    string? UuidSat,
    DateTime? FechaTimbradoSat,
    string? SelloDigitalSat,
    string? NoCertificadoSat,
    string? CadenaOriginalSat,
    string EstatusTimbrado,
    string? AcuseCancelacion,
    decimal TotalTrasladosBaseIva16,
    decimal TotalTrasladosIva16,
    decimal TotalRetencionesIva,
    decimal TotalRetencionesIsr,
    DateTime CreatedAtUtc,
    string CreatedBy,
    IReadOnlyList<PaymentComplementDoctoRelacionadoDto> DocumentosRelacionados
);

public record PaymentComplementDoctoRelacionadoDto(
    int Id,
    int ComplementoId,
    string IdDocumentoDR,
    string SerieDR,
    string FolioDR,
    string MonedaDR,
    decimal EquivalenciaDR,
    int NumParcialidad,
    decimal ImpSaldoAnt,
    decimal ImpPagado,
    decimal ImpSaldoInsoluto,
    string ObjetoImpDR,
    decimal BaseIva16DR,
    decimal ImporteIva16DR,
    decimal RetencionIvaDR
);

public record DepositDocumentAttachmentDto(
    int Id,
    int DepositoId,
    int CompanyId,
    string TipoDocumento,
    string NombreArchivo,
    string ContentType,
    long TamanoBytes,
    string StoragePath,
    string HashSha256,
    string? Notas,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record PendingInvoiceForPaymentDto(
    int FacturaId,
    string Serie,
    string Folio,
    string Uuid,
    DateTime FechaEmision,
    decimal TotalFactura,
    decimal SaldoInsoluto,
    int ProximaParcialidad,
    string Moneda
);

public record CustomerPaymentKpisDto(
    int TotalDepositosMes,
    decimal MontoTotalDepositos,
    decimal SaldoPendientePorAplicar,
    int TotalAplicaciones,
    decimal MontoTotalAplicado,
    int ComplementosRepTimbrados,
    int ComplementosRepPendientes,
    decimal IndiceEficaciaCobranza
);

public record RegisterCustomerBankDepositRequest(
    int BeneficiarioId,
    string ClienteNombre,
    string RfcCliente,
    int BancoCuentaId,
    string BancoNombre,
    string CuentaBancaria,
    string ClabeInterbancaria,
    DateTime FechaDeposito,
    string ReferenciaSpei,
    string ClaveRastreo,
    decimal ImporteTotal,
    decimal ComisionBancaria,
    decimal CompensacionReserva,
    decimal Factoraje,
    string Moneda,
    decimal TipoCambio,
    string TipoDeposito,
    string? Notas
);

public record ReconcileDepositSpeiRequest(
    int DepositoId,
    string ClaveRastreoSpei,
    string BancoEmisorRfc,
    DateTime FechaOperacionBanco,
    string Observaciones
);

public record CreateCustomerPaymentApplicationRequest(
    int DepositoId,
    int BeneficiarioId,
    string ClienteNombre,
    decimal MontoComision,
    decimal MontoCompensacion,
    string? Notas,
    IReadOnlyList<CreatePaymentApplicationItemRequest> Partidas
);

public record CreatePaymentApplicationItemRequest(
    int FacturaId,
    string SerieDR,
    string FolioDR,
    string UuidFactura,
    string MonedaDR,
    decimal EquivalenciaDR,
    int NumParcialidad,
    decimal ImpSaldoAnt,
    decimal ImpPagado
);

public record CancelPaymentApplicationRequest(
    int AplicacionId,
    string MotivoCancelacion
);

public record GeneratePaymentComplementRepRequest(
    int DepositoId,
    int AplicacionId,
    string Serie,
    string FormaPagoSat,
    string MonedaPago,
    decimal TipoCambioPago,
    string? CtaOrdenanteRfc,
    string? CtaOrdenanteBanco,
    string? CtaOrdenanteCuenta,
    string? CtaBeneficiarioRfc,
    string? CtaBeneficiarioCuenta,
    string? ClaveRastreoSpei
);

public record CancelPaymentComplementRepRequest(
    int ComplementoId,
    string MotivoCancelacionSat, 
    string? FolioSustitucionUuid
);

public record AttachDepositAttachmentRequest(
    int DepositoId,
    string TipoDocumento,
    string NombreArchivo,
    string ContentType,
    long TamanoBytes,
    string StoragePath,
    string? Notas
);

public class RegisterCustomerBankDepositValidator : AbstractValidator<RegisterCustomerBankDepositRequest>
{
    public RegisterCustomerBankDepositValidator()
    {
        RuleFor(x => x.BeneficiarioId).GreaterThan(0).WithMessage("El cliente/beneficiario es obligatorio.");
        RuleFor(x => x.ClienteNombre).NotEmpty().MaximumLength(200).WithMessage("El nombre del cliente es obligatorio.");
        RuleFor(x => x.BancoCuentaId).GreaterThan(0).WithMessage("La cuenta bancaria receptora es obligatoria.");
        RuleFor(x => x.ImporteTotal).GreaterThan(0).WithMessage("El importe total del depósito debe ser mayor a cero.");
        RuleFor(x => x.Moneda).NotEmpty().Length(3).WithMessage("La moneda debe ser código ISO (MXN, USD).");
        RuleFor(x => x.TipoCambio).GreaterThan(0).WithMessage("El tipo de cambio debe ser mayor a 0.");
    }
}

public class ReconcileDepositSpeiValidator : AbstractValidator<ReconcileDepositSpeiRequest>
{
    public ReconcileDepositSpeiValidator()
    {
        RuleFor(x => x.DepositoId).GreaterThan(0).WithMessage("El id de depósito es inválido.");
        RuleFor(x => x.ClaveRastreoSpei).NotEmpty().MinimumLength(8).MaximumLength(40).WithMessage("La clave de rastreo SPEI debe tener entre 8 y 40 caracteres.");
    }
}

public class CreateCustomerPaymentApplicationValidator : AbstractValidator<CreateCustomerPaymentApplicationRequest>
{
    public CreateCustomerPaymentApplicationValidator()
    {
        RuleFor(x => x.DepositoId).GreaterThan(0).WithMessage("El depósito es obligatorio.");
        RuleFor(x => x.BeneficiarioId).GreaterThan(0).WithMessage("El cliente es obligatorio.");
        RuleFor(x => x.Partidas).NotEmpty().WithMessage("Debe incluir al menos una factura para aplicar el pago.");
        RuleForEach(x => x.Partidas).ChildRules(p =>
        {
            p.RuleFor(i => i.FacturaId).GreaterThan(0).WithMessage("El ID de factura es obligatorio.");
            p.RuleFor(i => i.ImpPagado).GreaterThan(0).WithMessage("El importe a pagar por factura debe ser mayor a 0.");
            p.RuleFor(i => i.ImpSaldoAnt).GreaterThan(0).WithMessage("El saldo anterior debe ser mayor a 0.");
        });
    }
}

public class GeneratePaymentComplementRepValidator : AbstractValidator<GeneratePaymentComplementRepRequest>
{
    public GeneratePaymentComplementRepValidator()
    {
        RuleFor(x => x.DepositoId).GreaterThan(0).WithMessage("El id de depósito es requerido.");
        RuleFor(x => x.AplicacionId).GreaterThan(0).WithMessage("El id de aplicación es requerido.");
        RuleFor(x => x.FormaPagoSat).NotEmpty().Length(2).WithMessage("La forma de pago SAT debe tener 2 dígitos (ej. 01, 02, 03).");
        RuleFor(x => x.Serie).NotEmpty().MaximumLength(10).WithMessage("La serie del complemento no puede exceder 10 caracteres.");
    }
}

public record PaymentComplementInvoiceTaxRateInput(
    string TaxType,
    decimal Rate,
    bool IsRetention
);

public record PaymentComplementInvoiceLineInput(
    int FacturaId,
    string Uuid,
    string Serie,
    string Folio,
    string MonedaFactura,
    decimal TipoCambioFactura,
    decimal SaldoAnterior,
    decimal MontoPagado,
    decimal SubtotalFactura,
    decimal TotalFactura,
    decimal BaseIva16Declarada,
    decimal ImporteIva16Declarado,
    decimal RetencionIvaDeclarada,
    List<PaymentComplementInvoiceTaxRateInput>? Impuestos
);

public record SavePaymentComplementLegacyRequest(
    int Id,
    int DepositoId,
    int BancoCuentaId,
    int BeneficiarioId,
    string ClienteNombre,
    string? CuentaCliente,
    string? ClabePropia,
    string? ClabeTercero,
    string? FormaPagoSat,
    string MonedaPago,
    decimal TipoCambioPago,
    decimal ImportePago,
    DateTime? FechaPago,
    string? Referencia,
    bool EnviarFacturacionIdentificacion,
    bool AcuerdoServicio,
    string Serie,
    List<PaymentComplementInvoiceLineInput>? Partidas,
    string? User
);

public record PaymentComplementDoctoCalculatedDto(
    string Uuid,
    string MonedaDR,
    decimal EquivalenciaDR,
    decimal ImpSaldoAnt,
    decimal ImpPagado,
    decimal ImpSaldoInsoluto,
    decimal BaseIva16,
    decimal ImporteIva16,
    decimal RetencionIva
);

public record PaymentComplementLegacyResultDto(
    int Id,
    int CompanyId,
    string Folio,
    decimal TotalTrasladosBaseIva16,
    decimal TotalTrasladosIva16,
    decimal TotalRetencionesIva,
    decimal TotalTrasladosBaseIva0,
    decimal MontoTotalPagosMxn,
    string Message,
    IReadOnlyList<PaymentComplementDoctoCalculatedDto> Doctos
);
