// Vortex ERP - Modular Engine Types Part 105
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CreateTripDocumentRequest {
  tripId: number;
  tripFolio: string;
  documentCode: string;
  documentName: string;
  documentFolio: string;
  isRequiredForDispatch: boolean;
}

export interface ValidateTripDocumentRequest {
  tripDocumentId: number;
  isValidated: boolean;
  validatedBy: string;
  notes: string;
}

export interface DispatchAuditEvaluationDto {
  tripId: number;
  tripFolio: string;
  isAllowed: boolean;
  reason: string;
  missingMandatoryDocuments: string[];
  totalDocuments: number;
  validatedDocuments: number;
  evaluatedPolicy: string;
}

export interface IsoQualityKpisDto {
  totalActiveDocuments: number;
  pendingReviewsCount: number;
  obsoleteDocumentsCount: number;
  uncontrolledCopiesIssued: number;
  validatedTripDocumentsToday: number;
  blockedDispatchCount: number;
  documentComplianceRatePercentage: number;
}

export interface CustomerBankDepositDto {
  id: number;
  folio: string;
  companyId: number;
  beneficiarioId: number;
  clienteNombre: string;
  rfcCliente: string;
  bancoCuentaId: number;
  bancoNombre: string;
  cuentaBancaria: string;
  clabeInterbancaria: string;
  fechaDeposito: string;
  referenciaSpei: string;
  claveRastreo: string;
  importeTotal: number;
  importeAplicado: number;
  saldoDisponible: number;
  comisionBancaria: number;
  compensacionReserva: number;
  factoraje: number;
  moneda: string;
  tipoCambio: number;
  tipoDeposito: string;
  estatus: string;
  conciliado: boolean;
  fechaConciliacion?: string;
  usuarioConcilia?: string;
  notas?: string;
  createdAtUtc: string;
  createdBy: string;
}

export interface CustomerPaymentApplicationItemDto {
  id: number;
  aplicacionId: number;
  facturaId: number;
  serieDR: string;
  folioDR: string;
  uuidFactura: string;
  monedaDR: string;
  equivalenciaDR: number;
  numParcialidad: number;
  impSaldoAnt: number;
  impPagado: number;
  impSaldoInsoluto: number;
  objetoImpDR: string;
  baseIva16: number;
  importeIva16: number;
  retencionIva4: number;
}

export interface CustomerPaymentApplicationDto {
  id: number;
  folio: string;
  companyId: number;
  depositoId: number;
  beneficiarioId: number;
  clienteNombre: string;
  fechaAplicacion: string;
  montoTotalAplicado: number;
  montoComision: number;
  montoCompensacion: number;
  saldoRestanteDeposito: number;
  tokenAplicacion: string;
  polizaContableId?: number;
  estatus: string;
  notas?: string;
  createdAtUtc: string;
  createdBy: string;
  partidas: CustomerPaymentApplicationItemDto[];
}

export interface PaymentComplementDoctoRelacionadoDto {
  id: number;
  complementoId: number;
  idDocumentoDR: string;
  serieDR: string;
  folioDR: string;
  monedaDR: string;
  equivalenciaDR: number;
  numParcialidad: number;
  impSaldoAnt: number;
  impPagado: number;
  impSaldoInsoluto: number;
  objetoImpDR: string;
  baseIva16DR: number;
  importeIva16DR: number;
  retencionIvaDR: number;
}

export interface CfdiPaymentComplementRepDto {
  id: number;
  companyId: number;
  depositoId: number;
  aplicacionId: number;
  serie: string;
  folio: string;
  fechaEmision: string;
  fechaPago: string;
  formaPagoSat: string;
  monedaPago: string;
  tipoCambioPago: number;
  montoTotal: number;
  rfcEmisor: string;
  nombreEmisor: string;
  regimenFiscalEmisor: string;
  codigoPostalEmisor: string;
  beneficiarioId: number;
  rfcReceptor: string;
  nombreReceptor: string;
  domicilioFiscalReceptor: string;
  regimenFiscalReceptor: string;
  usoCfdi: string;
  ctaOrdenanteRfc?: string;
  ctaOrdenanteBanco?: string;
  ctaOrdenanteCuenta?: string;
  ctaBeneficiarioRfc?: string;
  ctaBeneficiarioCuenta?: string;
  claveRastreoSpei?: string;
  uuidSat?: string;
  fechaTimbradoSat?: string;
  selloDigitalSat?: string;
  noCertificadoSat?: string;
  cadenaOriginalSat?: string;
  estatusTimbrado: string;
  acuseCancelacion?: string;
  totalTrasladosBaseIva16: number;
  totalTrasladosIva16: number;
  totalRetencionesIva: number;
  totalRetencionesIsr: number;
  createdAtUtc: string;
  createdBy: string;
  documentosRelacionados: PaymentComplementDoctoRelacionadoDto[];
}

export interface DepositDocumentAttachmentDto {
  id: number;
  depositoId: number;
  companyId: number;
  tipoDocumento: string;
  nombreArchivo: string;
  contentType: string;
  tamanoBytes: number;
  storagePath: string;
  hashSha256: string;
  notas?: string;
  createdAtUtc: string;
  createdBy: string;
}

export interface PendingInvoiceForPaymentDto {
  facturaId: number;
  serie: string;
  folio: string;
  uuid: string;
  fechaEmision: string;
  totalFactura: number;
  saldoInsoluto: number;
  proximaParcialidad: number;
  moneda: string;
}

export interface CustomerPaymentKpisDto {
  totalDepositosMes: number;
  montoTotalDepositos: number;
  saldoPendientePorAplicar: number;
  totalAplicaciones: number;
  montoTotalAplicado: number;
  complementosRepTimbrados: number;
  complementosRepPendientes: number;
  indiceEficaciaCobranza: number;
}

export interface RegisterCustomerBankDepositRequest {
  beneficiarioId: number;
  clienteNombre: string;
  rfcCliente: string;
  bancoCuentaId: number;
  bancoNombre: string;
  cuentaBancaria: string;
  clabeInterbancaria: string;
  fechaDeposito: string;
  referenciaSpei: string;
  claveRastreo: string;
  importeTotal: number;
  comisionBancaria: number;
  compensacionReserva: number;
  factoraje: number;
  moneda: string;
  tipoCambio: number;
  tipoDeposito: string;
  notas?: string;
}

export interface ReconcileDepositSpeiRequest {
  depositoId: number;
  claveRastreoSpei: string;
  bancoEmisorRfc: string;
  fechaOperacionBanco: string;
  observaciones: string;
}
