// Vortex ERP - Modular Engine Types Part 106
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CreatePaymentApplicationItemRequest {
  facturaId: number;
  serieDR: string;
  folioDR: string;
  uuidFactura: string;
  monedaDR: string;
  equivalenciaDR: number;
  numParcialidad: number;
  impSaldoAnt: number;
  impPagado: number;
}

export interface CreateCustomerPaymentApplicationRequest {
  depositoId: number;
  beneficiarioId: number;
  clienteNombre: string;
  montoComision: number;
  montoCompensacion: number;
  notas?: string;
  partidas: CreatePaymentApplicationItemRequest[];
}

export interface GeneratePaymentComplementRepRequest {
  depositoId: number;
  aplicacionId: number;
  serie: string;
  formaPagoSat: string;
  monedaPago: string;
  tipoCambioPago: number;
  ctaOrdenanteRfc?: string;
  ctaOrdenanteBanco?: string;
  ctaOrdenanteCuenta?: string;
  ctaBeneficiarioRfc?: string;
  ctaBeneficiarioCuenta?: string;
  claveRastreoSpei?: string;
}

export interface CancelPaymentComplementRepRequest {
  complementoId: number;
  motivoCancelacionSat: string;
  folioSustitucionUuid?: string;
}

export interface TrailerInterchangeSummaryDto {
  totalTrailersInYard: number;
  interchangesTodayCount: number;
  pendingDamagesCount: number;
  trailersInDemurrageCount: number;
  totalAccumulatedDemurrageUsd: number;
  activeTrailerLinesCount: number;
}

export interface TrailerLineOwnerDto {
  id: number;
  companyId: number;
  lineCode: string;
  lineName: string;
  scacCode: string;
  country: string;
  contactEmail?: string;
  contactPhone?: string;
  freeDaysAllowed: number;
  defaultDailyPerDiemUsd: number;
  isActive: boolean;
  createdAtUtc: string;
}

export interface CreateTrailerLineOwnerDto {
  companyId: number;
  lineCode: string;
  lineName: string;
  scacCode: string;
  country: string;
  contactEmail?: string;
  contactPhone?: string;
  freeDaysAllowed: number;
  defaultDailyPerDiemUsd: number;
}

export interface TrailerDamageRecordDto {
  id: number;
  companyId: number;
  trailerInterchangeRecordId: number;
  damageClassificationId?: number;
  classificationName?: string;
  damageSeverity: string;
  damageLocation: string;
  specificComponent: string;
  responsibleParty: string;
  estimatedRepairCostUsd: number;
  requiresImmediateRepair: boolean;
  hasPhotographicEvidence: boolean;
  photographicEvidenceUrl?: string;
  inspectorComments?: string;
  createdAtUtc: string;
}

export interface AddTrailerDamageDto {
  companyId: number;
  trailerInterchangeRecordId: number;
  damageClassificationId?: number;
  damageSeverity: string;
  damageLocation: string;
  specificComponent: string;
  responsibleParty: string;
  estimatedRepairCostUsd: number;
  requiresImmediateRepair: boolean;
  hasPhotographicEvidence: boolean;
  photographicEvidenceUrl?: string;
  inspectorComments?: string;
}

export interface TrailerInterchangeRecordDto {
  id: number;
  companyId: number;
  interchangeFolio: string;
  interchangeType: string;
  interchangeDateUtc: string;
  trailerNumber: string;
  trailerLineOwnerId: number;
  lineName: string;
  scacCode: string;
  plateNumber: string;
  plateState: string;
  trailerType: string;
  tractorId?: number;
  tractorEconomicNumber: string;
  driverId?: number;
  driverFullName: string;
  transferCarrierName: string;
  yardLocationCode: string;
  inspectionBay: string;
  sealNumber1: string;
  sealNumber2?: string;
  sealStatus: string;
  hasPreExistingDamage: boolean;
  totalDamagesCount: number;
  totalEstimatedRepairCostUsd: number;
  driverSignatureToken: string;
  inspectorName: string;
  inspectorSignatureToken: string;
  eirDigitalSignatureSha256: string;
  status: string;
  notes?: string;
  createdAtUtc: string;
  damages: TrailerDamageRecordDto[];
}

export interface CreateTrailerInterchangeDto {
  companyId: number;
  interchangeType: string;
  trailerNumber: string;
  trailerLineOwnerId: number;
  plateNumber: string;
  plateState: string;
  trailerType: string;
  tractorId?: number;
  tractorEconomicNumber: string;
  driverId?: number;
  driverFullName: string;
  transferCarrierName: string;
  yardLocationCode: string;
  inspectionBay: string;
  sealNumber1: string;
  sealNumber2?: string;
  sealStatus: string;
  inspectorName: string;
  driverSignatureToken: string;
  inspectorSignatureToken: string;
  notes?: string;
  initialDamages?: AddTrailerDamageDto[];
}

export interface CloseTrailerInterchangeDto {
  companyId: number;
  interchangeId: number;
  closedBy: string;
  finalNotes?: string;
}

export interface TrailerDamageClassificationDto {
  id: number;
  companyId: number;
  classificationCode: string;
  classificationName: string;
  defaultSeverity: string;
  estimatedStandardCostUsd: number;
  isActive: boolean;
}

export interface ForeignTrailerYardMovementDto {
  id: number;
  companyId: number;
  movementFolio: string;
  trailerNumber: string;
  trailerLineOwnerId: number;
  lineName: string;
  movementType: string;
  movementDateUtc: string;
  sourceYardLocation: string;
  destinationYardLocation: string;
  sourceBayNumber?: string;
  destinationBayNumber?: string;
  tractorEconomicNumber: string;
  driverFullName: string;
  relatedOrderId?: number;
  relatedOrderFolio?: string;
  entryDateUtc: string;
  exitDateUtc?: string;
  daysInYard: number;
  freeDaysGranted: number;
  demurrageDays: number;
  perDiemRateUsd: number;
  totalDemurrageAmountUsd: number;
  demurrageStatus: string;
  observations?: string;
}

export interface RegisterYardMovementDto {
  companyId: number;
  trailerNumber: string;
  trailerLineOwnerId: number;
  movementType: string;
  sourceYardLocation: string;
  destinationYardLocation: string;
  sourceBayNumber?: string;
  destinationBayNumber?: string;
  tractorEconomicNumber: string;
  driverFullName: string;
  relatedOrderId?: number;
  relatedOrderFolio?: string;
  observations?: string;
}

export interface CalculateTrailerDemurrageDto {
  movementId: number;
  companyId: number;
  calculationAsOfDateUtc: string;
}
