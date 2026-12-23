// Vortex ERP - Modular Engine Types Part 35
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface UpdateTripOperationalIncidentStatusDto {
  incidentId: number;
  newStatus: string;
  notes: string;
}

export interface ResolveTripOperationalIncidentDto {
  incidentId: number;
  resolutionSummary: string;
  rootCauseCategory: string;
}

export interface CustomerIncidentNotificationDto {
  id: number;
  companyId: number;
  notificationFolio: string;
  incidentId: number;
  incidentFolio: string;
  customerId: number;
  customerName: string;
  customerContactName: string;
  customerContactEmail: string;
  notificationDateUtc: string;
  notificationMethod: string;
  originalDeliveryEtaUtc: string;
  rescheduledDeliveryEtaUtc: string;
  delayImpactMinutes: number;
  justificationReason: string;
  clientAcknowledgmentStatus: string;
  clientAcknowledgmentNotes?: string | null;
  acknowledgedDateUtc?: string | null;
  acknowledgedByContact?: string | null;
  createdAtUtc: string;
}

export interface CreateCustomerIncidentNotificationDto {
  incidentId: number;
  incidentFolio: string;
  customerId: number;
  customerName: string;
  customerContactName: string;
  customerContactEmail: string;
  notificationMethod: string;
  originalDeliveryEtaUtc: string;
  rescheduledDeliveryEtaUtc: string;
  delayImpactMinutes: number;
  justificationReason: string;
}

export interface AcknowledgeCustomerNotificationDto {
  notificationId: number;
  acknowledgmentStatus: string;
  acknowledgedByContact: string;
  notes?: string;
}

export interface CustomerSlaIncidentDto {
  id: number;
  companyId: number;
  agreementFolio: string;
  customerId: number;
  customerName: string;
  incidentTypeCode: string;
  allowedGracePeriodMinutes: number;
  penaltyPerHourExcessAmount: number;
  maxPenaltyCapAmount: number;
  requiresPoliceReportForForceMajeure: boolean;
  allowDeductionFromFreightInvoice: boolean;
  isActive: boolean;
  description: string;
  createdAtUtc: string;
}

export interface CreateCustomerSlaIncidentDto {
  customerId: number;
  customerName: string;
  incidentTypeCode: string;
  allowedGracePeriodMinutes: number;
  penaltyPerHourExcessAmount: number;
  maxPenaltyCapAmount: number;
  requiresPoliceReportForForceMajeure: boolean;
  allowDeductionFromFreightInvoice: boolean;
  description: string;
}

export interface TripIncidentTypeCatalogDto {
  id: number;
  companyId: number;
  typeCode: string;
  typeName: string;
  category: string;
  defaultSeverityLevel: string;
  requiresImmediateCustomerAlert: boolean;
  requiresSupervisorIntervention: boolean;
  description: string;
}

export interface CreateTripIncidentTypeCatalogDto {
  typeCode: string;
  typeName: string;
  category: string;
  defaultSeverityLevel: string;
  requiresImmediateCustomerAlert: boolean;
  requiresSupervisorIntervention: boolean;
  description: string;
}

export interface TripIncidentsDashboardSummaryDto {
  totalIncidents: number;
  activeOpenIncidents: number;
  criticalSeverityIncidents: number;
  highSeverityIncidents: number;
  averageDelayMinutes: number;
  customerNotificationsPendingAck: number;
  totalEstimatedEconomicCost: number;
  resolvedIncidentsCount: number;
}

export interface MobileTelephonyDeviceDto {
  id: number;
  companyId: number;
  brand: string;
  model: string;
  imei: string;
  serialNumber: string;
  internalStorage: string;
  hasSdSlot: boolean;
  processor: string;
  frontCamera: string;
  rearCamera: string;
  commercialValue: number;
  purchaseDateUtc: string;
  supplier: string;
  status: 'DISPONIBLE' | 'ASIGNADO' | 'EN_REPARACION' | 'EXTRAVIO_ROBO' | 'BAJA_SCRAP';
  deviceType: 'SMARTPHONE' | 'TABLET' | 'RUGGED_TERMINAL' | 'GPS_DONGLE';
  operatingSystem: string;
  batteryHealthPercentage: number;
  macAddressWifi: string;
  mdmEnrolled: boolean;
  notes?: string;
  createdAtUtc: string;
}

export interface CreateMobileTelephonyDeviceDto {
  brand: string;
  model: string;
  imei: string;
  serialNumber: string;
  internalStorage: string;
  hasSdSlot: boolean;
  processor?: string;
  frontCamera?: string;
  rearCamera?: string;
  commercialValue: number;
  purchaseDateUtc: string;
  supplier?: string;
  deviceType: string;
  operatingSystem?: string;
  batteryHealthPercentage: number;
  macAddressWifi?: string;
  mdmEnrolled: boolean;
  notes?: string;
}

export interface UpdateMobileTelephonyDeviceDto {
  brand: string;
  model: string;
  internalStorage: string;
  hasSdSlot: boolean;
  commercialValue: number;
  status: string;
  batteryHealthPercentage: number;
  mdmEnrolled: boolean;
  notes?: string;
}

export interface MobileTelephonySimChipDto {
  id: number;
  companyId: number;
  dataPlanId?: number;
  planName?: string;
  simCardIccid: string;
  phoneNumber: string;
  networkShortNumber: string;
  carrierCompany: string;
  billingCutoffDay: number;
  corporateAccountNumber: string;
  parentAccountNumber: string;
  purchaseDateUtc: string;
  contractAddendumDateUtc?: string;
  status: 'DISPONIBLE' | 'ASIGNADO' | 'SUSPENDIDO_TEMPORAL' | 'CANCELADO_BAJA';
  corporateAccountId?: number;
  parentAccountId?: number;
  apnConfiguration: string;
  roamingEnabled: boolean;
  notes?: string;
  createdAtUtc: string;
}

export interface CreateMobileTelephonySimChipDto {
  dataPlanId?: number;
  simCardIccid: string;
  phoneNumber: string;
  networkShortNumber?: string;
  carrierCompany: string;
  billingCutoffDay: number;
  corporateAccountNumber?: string;
  parentAccountNumber?: string;
  purchaseDateUtc: string;
  contractAddendumDateUtc?: string;
  corporateAccountId?: number;
  parentAccountId?: number;
  apnConfiguration?: string;
  roamingEnabled: boolean;
  notes?: string;
}

export interface UpdateMobileTelephonySimChipDto {
  dataPlanId?: number;
  networkShortNumber?: string;
  carrierCompany?: string;
  billingCutoffDay: number;
  corporateAccountNumber?: string;
  status: string;
  apnConfiguration?: string;
  roamingEnabled: boolean;
  notes?: string;
}

export interface MobileTelephonyDataPlanDto {
  id: number;
  companyId: number;
  planName: string;
  includedMinutesAllCarriers: string;
  includedMinutesVpn: string;
  includedSms: string;
  includedDataGigabytes: string;
  monthlyRentPrice: number;
  status: 'ACTIVO' | 'INACTIVO';
  isUnlimitedSocialMedia: boolean;
  speedThrottleAfterCapKbps: number;
  notes?: string;
  createdAtUtc: string;
}
