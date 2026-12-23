// Vortex ERP - Modular Engine Types Part 103
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CreateRetentionPaymentRequest {
  companyId: number;
  folioInt: string;
  cveRetenc: string;
  descRetenc: string;
  mesIni: number;
  mesFin: number;
  ejercicio: number;
  rfcReceptor: string;
  nombreReceptor: string;
  domicilioFiscalReceptorCp: string;
  montoTotOperacion: number;
  montoTotGrav: number;
  montoTotExent: number;
  montoTotRet: number;
  baseRetencionIva: number;
  porcentajeRetencionIva: number;
}

export interface CfdiCancellationRequestDto {
  id: number;
  companyId: number;
  cfdiBillingDocumentId: number;
  uuidOriginal: string;
  motivoCancelacion: string;
  folioSustitucionUuid?: string;
  justificacionCancelacion: string;
  fechaSolicitud: string;
  fechaRespuestaSat?: string;
  estatusCancelacion: string;
  solicitadoPor: string;
  autorizadoPor?: string;
}

export interface CreateCancellationRequest {
  companyId: number;
  cfdiBillingDocumentId: number;
  motivoCancelacion: string;
  folioSustitucionUuid?: string;
  justificacionCancelacion: string;
  solicitadoPor: string;
}

export interface CfdiCatalogUsoDto {
  id: number;
  clave: string;
  descripcion: string;
  aplicaPersonaFisica: boolean;
  aplicaPersonaMoral: boolean;
  regimenesFiscalesPermitidosCsv: string;
  isActive: boolean;
}

export interface BillingKpisSummaryDto {
  totalCfdisCurrentMonth: number;
  totalInvoicedCurrentMonthMxn: number;
  timbradasCartaPorteCount: number;
  activeCancellationRequestsCount: number;
  retencionesTimbradasCount: number;
  totalRetainedTaxCurrentMonthMxn: number;
}

export interface TrailerBrakeOrderDto {
  id: number;
  companyId: number;
  folio: string;
  trailerNumber: string;
  trailerType: string;
  subtype: string;
  maintenanceType: string;
  priority: string;
  workshopName: string;
  mechanicName: string;
  odometerKm: number;
  status: string;
  totalCost: number;
  scheduledDate: string;
  completedDate?: string;
  observations?: string;
}

export interface AirBrakeInspectionDto {
  id: number;
  companyId: number;
  folio: string;
  trailerBrakeOrderId?: number;
  trailerNumber: string;
  inspectionDate: string;
  inspectorName: string;
  brakeChamberType: string;
  strokeMeasurementMmAxle1: number;
  strokeMeasurementMmAxle2: number;
  strokeMeasurementMmAxle3?: number;
  liningThicknessMmAxle1: number;
  liningThicknessMmAxle2: number;
  drumDiameterMmAxle1: number;
  drumDiameterMmAxle2: number;
  airPressureLeakPsiPerMin: number;
  nom068Compliant: boolean;
  verdict: string;
  recommendations?: string;
}

export interface PneumaticValveConfigDto {
  id: number;
  companyId: number;
  valveCode: string;
  valveType: string;
  manufacturer: string;
  partNumber: string;
  operatingPressurePsi: number;
  relayCrackPressurePsi: number;
  absBlinkCode?: string;
  status: string;
  lastServiceDate?: string;
  notes?: string;
}

export interface SuspensionCalibrationDto {
  id: number;
  companyId: number;
  folio: string;
  trailerBrakeOrderId?: number;
  trailerNumber: string;
  suspensionType: string;
  rideHeightTargetMm: number;
  rideHeightActualMm: number;
  airBagCondition: string;
  shockAbsorberStatus: string;
  axleAlignmentDeviationDegrees: number;
  calibratedBy: string;
  calibrationDate: string;
  status: string;
}

export interface TrailerNom068CertificationDto {
  id: number;
  companyId: number;
  certificateFolio: string;
  trailerNumber: string;
  trailerVin: string;
  plates: string;
  inspectionDate: string;
  expirationDate: string;
  authorizedInspectionUnit: string;
  technicianLicense: string;
  stickerNumber: string;
  brakesScore: number;
  suspensionScore: number;
  tiresScore: number;
  lightsAndElectricalScore: number;
  isApproved: boolean;
  certificatePdfPath?: string;
  observations?: string;
}

export interface TrailerBrakeAuditLogDto {
  id: number;
  companyId: number;
  entityName: string;
  entityId: number;
  action: string;
  trailerNumber: string;
  performedBy: string;
  timestampUtc: string;
  details: string;
  integrityDigest: string;
}

export interface TrailerAirBrakeKpisSummaryDto {
  totalActiveTrailers: number;
  ordersInProgress: number;
  brakeInspectionsMonth: number;
  nom068CompliantPercentage: number;
  criticalAirLeaksDetected: number;
  suspensionsRequiringCalibration: number;
}

export interface CreateTrailerBrakeOrderRequest {
  companyId: number;
  trailerNumber: string;
  trailerType: string;
  subtype: string;
  maintenanceType: string;
  priority: string;
  workshopName: string;
  mechanicName: string;
  odometerKm: number;
  scheduledDate: string;
  observations?: string;
}

export interface CreateAirBrakeInspectionRequest {
  companyId: number;
  trailerBrakeOrderId?: number;
  trailerNumber: string;
  inspectorName: string;
  brakeChamberType: string;
  strokeMeasurementMmAxle1: number;
  strokeMeasurementMmAxle2: number;
  strokeMeasurementMmAxle3?: number;
  liningThicknessMmAxle1: number;
  liningThicknessMmAxle2: number;
  drumDiameterMmAxle1: number;
  drumDiameterMmAxle2: number;
  airPressureLeakPsiPerMin: number;
  recommendations?: string;
}

export interface CreateSuspensionCalibrationRequest {
  companyId: number;
  trailerBrakeOrderId?: number;
  trailerNumber: string;
  suspensionType: string;
  rideHeightTargetMm: number;
  rideHeightActualMm: number;
  airBagCondition: string;
  shockAbsorberStatus: string;
  axleAlignmentDeviationDegrees: number;
  calibratedBy: string;
}

export interface CreatePneumaticValveConfigRequest {
  companyId: number;
  valveCode: string;
  valveType: string;
  manufacturer: string;
  partNumber: string;
  operatingPressurePsi: number;
  relayCrackPressurePsi: number;
  absBlinkCode?: string;
  notes?: string;
}
