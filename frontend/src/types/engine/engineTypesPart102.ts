// Vortex ERP - Modular Engine Types Part 102
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { MovementItemInputDto } from './engineTypesPart101';

export interface CreateInterWarehouseTransferRequest {
  companyId: number;
  sourceWarehouseId: number;
  sourceWarehouseCode: string;
  targetWarehouseId: number;
  targetWarehouseCode: string;
  dispatcherEmployeeId: number;
  dispatcherEmployeeName: string;
  notes?: string;
  items: MovementItemInputDto[];
}

export interface ConfirmTransferReceiptRequest {
  movementDocumentId: number;
  receiverEmployeeId: number;
  receiverEmployeeName: string;
  receptionNotes?: string;
}

export interface ScheduleCyclicAuditRequest {
  companyId: number;
  warehouseId: number;
  warehouseCode: string;
  abcClassificationFilter: number;
  scheduledDateUtc: string;
  auditorEmployeeId: number;
  auditorEmployeeName: string;
}

export interface CyclicAuditLineInputDto {
  productId: number;
  productCode: string;
  productName: string;
  countedPhysicalStock: number;
  discrepancyReason?: string;
  storageBinLocation?: string;
}

export interface RecordCyclicAuditCountsRequest {
  cyclicAuditId: number;
  auditorEmployeeId: number;
  auditorEmployeeName: string;
  countedLines: CyclicAuditLineInputDto[];
}

export interface CloseCyclicAuditRequest {
  cyclicAuditId: number;
  supervisorEmployeeId: number;
  supervisorEmployeeName: string;
  supervisorNotes?: string;
}

export interface CfdiBillingDocumentSummaryDto {
  id: number;
  companyId: number;
  serie: string;
  folio: string;
  tipoComprobante: string;
  versionCfdi: string;
  fechaEmision: string;
  fechaTimbrado?: string;
  uuidSat?: string;
  rfcEmisor: string;
  razonSocialEmisor: string;
  rfcReceptor: string;
  razonSocialReceptor: string;
  usoCfdi: string;
  subtotal: number;
  impuestosTrasladados: number;
  impuestosRetenidos: number;
  total: number;
  moneda: string;
  formaPago: string;
  metodoPago: string;
  estadoTimbrado: string;
  hasCartaPorte: boolean;
}

export interface CfdiBillingDocumentDetailDto {
  id: number;
  companyId: number;
  serie: string;
  folio: string;
  tipoComprobante: string;
  versionCfdi: string;
  fechaEmision: string;
  fechaTimbrado?: string;
  uuidSat?: string;
  rfcEmisor: string;
  razonSocialEmisor: string;
  regimenFiscalEmisor: string;
  rfcReceptor: string;
  razonSocialReceptor: string;
  domicilioFiscalReceptorCp: string;
  regimenFiscalReceptor: string;
  usoCfdi: string;
  subtotal: number;
  descuento: number;
  impuestosTrasladados: number;
  impuestosRetenidos: number;
  total: number;
  moneda: string;
  tipoCambio: number;
  formaPago: string;
  metodoPago: string;
  exportacion: string;
  selloDigitalCfd?: string;
  selloSat?: string;
  noCertificadoSat?: string;
  cadenaOriginalSat?: string;
  pacTimbrado?: string;
  estadoTimbrado: string;
  mensajePac?: string;
  cartaPorteSupplement?: CfdiCartaPorteSupplementDto;
}

export interface CreateCfdiDocumentRequest {
  companyId: number;
  serie: string;
  folio: string;
  tipoComprobante: string;
  rfcEmisor: string;
  razonSocialEmisor: string;
  regimenFiscalEmisor: string;
  rfcReceptor: string;
  razonSocialReceptor: string;
  domicilioFiscalReceptorCp: string;
  regimenFiscalReceptor: string;
  usoCfdi: string;
  subtotal: number;
  descuento: number;
  impuestosTrasladados: number;
  impuestosRetenidos: number;
  moneda: string;
  tipoCambio: number;
  formaPago: string;
  metodoPago: string;
  exportacion: string;
}

export interface CfdiCartaPorteSupplementDto {
  id: number;
  cfdiBillingDocumentId: number;
  idCcp: string;
  versionCartaPorte: string;
  transpInternac: string;
  totalDistRecKm: number;
  origenRfc: string;
  origenNombre: string;
  origenLatitud: number;
  origenLongitud: number;
  origenDireccion: string;
  origenFechaSalidaEstimada: string;
  destinoRfc: string;
  destinoNombre: string;
  destinoLatitud: number;
  destinoLongitud: number;
  destinoDireccion: string;
  destinoFechaLlegadaEstimada: string;
  permisoSct: string;
  numPermisoSct: string;
  configVehicular: string;
  placaTracto: string;
  anioModeloTracto: number;
  placaRemolque1?: string;
  subtipoRemolque1?: string;
  aseguradoraRespCivil: string;
  polizaRespCivil: string;
  aseguradoraMedAmbiente?: string;
  polizaMedAmbiente?: string;
  operadorRfc: string;
  operadorNombre: string;
  operadorNumLicencia: string;
  numTotalMercancias: number;
  pesoBrutoTotalKg: number;
  contieneMaterialPeligroso: boolean;
}

export interface CreateCartaPorteRequest {
  companyId: number;
  cfdiBillingDocumentId: number;
  transpInternac: string;
  totalDistRecKm: number;
  origenRfc: string;
  origenNombre: string;
  origenLatitud: number;
  origenLongitud: number;
  origenDireccion: string;
  origenFechaSalidaEstimada: string;
  destinoRfc: string;
  destinoNombre: string;
  destinoLatitud: number;
  destinoLongitud: number;
  destinoDireccion: string;
  destinoFechaLlegadaEstimada: string;
  permisoSct: string;
  numPermisoSct: string;
  configVehicular: string;
  placaTracto: string;
  anioModeloTracto: number;
  placaRemolque1?: string;
  subtipoRemolque1?: string;
  aseguradoraRespCivil: string;
  polizaRespCivil: string;
  aseguradoraMedAmbiente?: string;
  polizaMedAmbiente?: string;
  operadorRfc: string;
  operadorCurp: string;
  operadorNombre: string;
  operadorNumLicencia: string;
  numTotalMercancias: number;
  pesoBrutoTotalKg: number;
  contieneMaterialPeligroso: boolean;
  mercanciasPayloadJson?: string;
}

export interface CfdiRetentionPaymentSummaryDto {
  id: number;
  companyId: number;
  folioInt: string;
  uuidSat?: string;
  fechaExpedicion: string;
  cveRetenc: string;
  descRetenc: string;
  mesIni: number;
  mesFin: number;
  ejercicio: number;
  rfcReceptor: string;
  nombreReceptor: string;
  montoTotOperacion: number;
  montoTotGrav: number;
  montoTotExent: number;
  montoTotRet: number;
  estadoTimbrado: string;
}
