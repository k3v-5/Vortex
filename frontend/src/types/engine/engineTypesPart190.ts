// Vortex ERP - Modular Engine Types Part 190
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface RecordTireLifecycleInspectionRequest {
  tireId: number;
  unitId?: number;
  unitEconomicNumber?: string;
  positionCode?: string;
  pressurePsi: number;
  depthInternalMm: number;
  depthCenterMm: number;
  depthExternalMm: number;
  hasDamage: boolean;
  damageTypeId?: number | null;
  damageNotes?: string;
  inspectorName?: string;
}

export interface CreateRetreadOrderRequest {
  tireId: number;
  cascoQualityRating: string;
  retreadProviderId: number;
  retreadProviderName: string;
  retreadTreadPattern: string;
  estimatedCost: number;
  warrantyMonths: number;
  notes?: string;
}

export interface ReceiveRetreadOrderRequest {
  orderId: number;
  actualCost: number;
  appliedDepthMm: number;
  notes?: string;
}

export interface ScrapTireRequest {
  tireId: number;
  finalKilometers: number;
  finalDepthMm: number;
  disposalReason: string;
  damageTypeId?: number | null;
  damageDescription?: string;
  authorizedBy: string;
  scrapValueRecovered: number;
  environmentalCertificateFolio?: string;
}

export interface TireLifecycleMetricsDto {
  totalTires: number;
  mountedTires: number;
  inWarehouseTires: number;
  inRetreadTires: number;
  criticalTires: number;
  warningTires: number;
  optimalTires: number;
  scrappedTires: number;
  averageDepthMm: number;
  averageLifeKilometers: number;
}

export interface DualPairingCheckRequest {
  tire1Id: number;
  tire2Id: number;
}

export interface DualPairingCheckResult {
  isValid: boolean;
  tire1DepthMm: number;
  tire2DepthMm: number;
  varianceMm: number;
  maxAllowedVarianceMm: number;
  message: string;
}

export interface TireBrandDto {
  id: number;
  brandCode: string;
  name: string;
  countryOfOrigin: string;
  isActive: boolean;
}

export interface TireSizeDto {
  id: number;
  sizeCode: string;
  rimDiameterInches: number;
  widthMm: number;
  isActive: boolean;
}

export interface TireModelDto {
  id: number;
  modelCode: string;
  name: string;
  brandId: number;
  recommendedApplication: string;
  standardTreadDepthMm: number;
  standardLifeKilometers: number;
  isActive: boolean;
}

export interface TirePositionSchemeDto {
  id: number;
  positionCode: string;
  axleNumber: number;
  side: string;
  location: string;
  description: string;
  isActive: boolean;
}

export interface TireDamageTypeDto {
  id: number;
  damageCode: string;
  name: string;
  severity: string;
  requiresImmediateUnmount: boolean;
  isActive: boolean;
}

export interface TireProcessRetreadOrderDto {
  id: number;
  folio: string;
  tireId: number;
  tireEconomicNumber: string;
  cascoQualityRating: string;
  retreadProviderId: number;
  retreadProviderName: string;
  retreadTreadPattern: string;
  sentDateUtc: string;
  returnDateUtc?: string | null;
  estimatedCost: number;
  actualCost: number;
  status: string;
  appliedDepthMm: number;
  warrantyMonths: number;
  notes: string;
}

export interface TireAssignmentMountDto {
  id: number;
  tireId: number;
  tireEconomicNumber: string;
  unitId: number;
  unitEconomicNumber: string;
  positionCode: string;
  axleNumber: number;
  isDualPosition: boolean;
  dualMateTireId?: number | null;
  dualMateEconomicNumber: string;
  mountDateUtc: string;
  mountOdometerKm: number;
  mountTreadDepthMm: number;
  unmountDateUtc?: string | null;
  unmountOdometerKm?: number | null;
  unmountTreadDepthMm?: number | null;
  unmountReason: string;
  isCurrentlyMounted: boolean;
}

export interface TireLifecycleInspectionDto {
  id: number;
  tireId: number;
  tireEconomicNumber: string;
  unitId: number;
  unitEconomicNumber: string;
  positionCode: string;
  inspectionDateUtc: string;
  pressurePsi: number;
  depthInternalMm: number;
  depthCenterMm: number;
  depthExternalMm: number;
  averageDepthMm: number;
  wearStatus: string;
  hasDamage: boolean;
  damageTypeId?: number | null;
  damageNotes: string;
  inspectorName: string;
}

export interface TireScrapDisposalDto {
  id: number;
  folio: string;
  tireId: number;
  tireEconomicNumber: string;
  finalKilometers: number;
  finalDepthMm: number;
  disposalReason: string;
  damageTypeId?: number | null;
  damageDescription: string;
  authorizedBy: string;
  disposalDateUtc: string;
  scrapValueRecovered: number;
  environmentalCertificateFolio: string;
}

export interface AutomatedReportRecipientDto {
  id: number;
  scheduleId: number;
  recipientName: string;
  emailAddress: string;
  recipientType: 'TO' | 'CC' | 'CCO' | string;
  clientOrDepartmentReference?: string | null;
  isActive: boolean;
}

export interface AutomatedReportFilterParameterDto {
  id: number;
  scheduleId: number;
  parameterKey: string;
  parameterValue: string;
  dataType: string;
  description?: string | null;
}

export interface AutomatedReportScheduleDto {
  id: number;
  companyId: number;
  scheduleCode: string;
  reportName: string;
  reportType: 'OPERATIVO' | 'FINANCIERO' | 'TALLER' | 'COMBUSTIBLE' | 'FISCAL' | string;
  exportFormat: 'PDF' | 'EXCEL' | 'CSV' | 'JSON' | string;
  frequency: 'DIARIO' | 'SEMANAL' | 'MENSUAL' | 'QUINCENAL' | 'HORARIO' | string;
  executionTime: string;
  dayOfWeek?: number | null;
  dayOfMonth?: number | null;
  isActive: boolean;
  lastExecutionUtc?: string | null;
  nextExecutionUtc?: string | null;
  status: 'ACTIVO' | 'PAUSADO' | 'ERROR' | 'ELIMINADO' | string;
  lastExecutionMessage?: string | null;
  description?: string | null;
  createdAtUtc: string;
  recipients: AutomatedReportRecipientDto[];
  filterParameters: AutomatedReportFilterParameterDto[];
}

export interface CreateReportRecipientRequest {
  recipientName: string;
  emailAddress: string;
  recipientType: string;
  clientOrDepartmentReference?: string | null;
}

export interface CreateReportFilterParameterRequest {
  parameterKey: string;
  parameterValue: string;
  dataType: string;
  description?: string | null;
}
