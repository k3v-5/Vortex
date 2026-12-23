// Vortex ERP - Modular Engine Types Part 83
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface ShopBayAppointmentCalendarDto {
  id: number;
  appointmentFolio: string;
  unitTractorId: number;
  tractorEconomicNumber: string;
  tractorPlate: string;
  workshopId: number;
  workshopName: string;
  scheduledDateUtc: string;
  estimatedDurationHours: number;
  reasonCategory: string;
  operationalComments: string;
  isConfirmed: boolean;
  confirmedByUsername?: string;
  confirmedAtUtc?: string;
  isReceived: boolean;
  receivedAtUtc?: string;
  associatedWorkOrderId?: number;
  status: string;
}

export interface CreateShopBayAppointmentDto {
  unitTractorId: number;
  tractorEconomicNumber: string;
  tractorPlate: string;
  workshopId: number;
  workshopName: string;
  scheduledDateUtc: string;
  estimatedDurationHours: number;
  reasonCategory: string;
  operationalComments: string;
}

export interface ConfirmShopBayAppointmentDto {
  appointmentId: number;
  confirmedByUsername: string;
  confirmationNotes: string;
}

export interface ReceiveUnitAtShopBayDto {
  appointmentId: number;
  receivedByMechanicUsername: string;
  associatedWorkOrderId?: number;
}

export interface PreventativeMaintenanceScheduleDto {
  id: number;
  unitTractorId: number;
  tractorEconomicNumber: string;
  tractorPlate: string;
  maintenancePlanName: string;
  serviceIntervalKm: number;
  serviceIntervalDays: number;
  lastMaintenanceOdometerKm: number;
  lastMaintenanceDateUtc: string;
  nextMaintenanceOdometerKm: number;
  nextMaintenanceDueDateUtc: string;
  currentOdometerKm: number;
  remainingKm: number;
  warningKmThreshold: number;
  isOverdue: boolean;
  status: string;
}

export interface CreatePreventativeScheduleDto {
  unitTractorId: number;
  tractorEconomicNumber: string;
  tractorPlate: string;
  maintenancePlanName: string;
  serviceIntervalKm: number;
  serviceIntervalDays: number;
  lastMaintenanceOdometerKm: number;
  lastMaintenanceDateUtc: string;
  currentOdometerKm: number;
}

export interface UpdateOdometerPreventativeDto {
  scheduleId: number;
  currentOdometerKm: number;
}

export interface MaintenanceTaskStandardDto {
  id: number;
  taskCode: string;
  taskName: string;
  description: string;
  vehicleSystemCode: string;
  standardHours: number;
  standardMinutes: number;
  isPreventative: boolean;
  triggerIntervalKm: number;
  blocksUnitDispatch: boolean;
  isActive: boolean;
}

export interface CreateMaintenanceTaskStandardDto {
  taskCode: string;
  taskName: string;
  description: string;
  vehicleSystemCode: string;
  standardHours: number;
  standardMinutes: number;
  isPreventative: boolean;
  triggerIntervalKm: number;
  blocksUnitDispatch: boolean;
}

export interface MaintenanceTaskRequiredSupplyDto {
  id: number;
  taskId: number;
  partItemCode: string;
  partDescription: string;
  warehouseId: number;
  standardQuantity: number;
  unitOfMeasure: string;
  estimatedUnitCostMxn: number;
  isMandatoryReplacement: boolean;
  isActive: boolean;
}

export interface CreateTaskRequiredSupplyDto {
  taskId: number;
  partItemCode: string;
  partDescription: string;
  warehouseId: number;
  standardQuantity: number;
  unitOfMeasure: string;
  estimatedUnitCostMxn: number;
  isMandatoryReplacement: boolean;
}

export interface WorkshopExternalDashboardSummaryDto {
  totalExternalOrders: number;
  pendingApprovalOrders: number;
  activeInOutsideShop: number;
  scheduledAppointmentsCount: number;
  overduePreventativesCount: number;
  monthlyExternalMaintenanceCostMxn: number;
  criticalDispatchBlockedUnits: number;
}

export interface CustomerAgreementDashboardSummaryDto {
  totalAgreements: number;
  activeAgreementsCount: number;
  pendingApprovalCount: number;
  totalRouteTariffsCount: number;
  activePartnersB1Count: number;
  totalB1SettledMxn: number;
  averageMarginPercent: number;
}

export interface CustomerCommercialAgreementDto {
  id: number;
  companyId: number;
  agreementFolio: string;
  customerId: number;
  customerName: string;
  customerRfc: string;
  effectiveStartDate: string;
  expirationDate: string;
  currency: string;
  billingCycleDays: number;
  creditLimitMxn: number;
  status: string; 
  authorizedBy?: string;
  authorizedAtUtc?: string;
  approvalSealSha256?: string;
  hasHazmatCargo: boolean;
  requiresRefrigeration: boolean;
  isFullTruckload: boolean;
  notes: string;
  routeTariffsCount: number;
  createdAtUtc: string;
}

export interface CreateCustomerCommercialAgreementDto {
  customerId: number;
  customerName: string;
  customerRfc: string;
  effectiveStartDate: string;
  expirationDate: string;
  currency: string;
  billingCycleDays: number;
  creditLimitMxn: number;
  hasHazmatCargo: boolean;
  requiresRefrigeration: boolean;
  isFullTruckload: boolean;
  notes: string;
}

export interface AuthorizeCustomerCommercialAgreementDto {
  agreementId: number;
  authorizerUsername: string;
  approvalNotes: string;
}

export interface AgreementRouteTariffDto {
  id: number;
  companyId: number;
  agreementId: number;
  routeCode: string;
  originName: string;
  destinationName: string;
  distanceKm: number;
  baseFreightRate: number;
  fuelSurchargePercentage: number;
  emptyReturnPercentage: number;
  tollIncludedAmount: number;
  maniobrasAmount: number;
  directOperatingCostMxn: number;
  equipmentCategory: string;
  currency: string;
  status: string;
  calculatedProfitMxn: number;
  calculatedMarginPercent: number;
  createdAtUtc: string;
}

export interface CreateAgreementRouteTariffDto {
  agreementId: number;
  routeCode: string;
  originName: string;
  destinationName: string;
  distanceKm: number;
  baseFreightRate: number;
  fuelSurchargePercentage: number;
  emptyReturnPercentage: number;
  tollIncludedAmount: number;
  maniobrasAmount: number;
  directOperatingCostMxn: number;
  equipmentCategory: string;
  currency: string;
}
