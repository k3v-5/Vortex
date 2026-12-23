// Vortex ERP - Modular Engine Types Part 19
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface LoadingUnloadingManeuverVoucherDto {
  id: number;
  companyId: number;
  voucherFolio: string;
  tripAssignmentFolio: string;
  unitId: number;
  economicNumber: string;
  operatorId: number;
  operatorName: string;
  maneuverType: string;
  locationFacilityName: string;
  cityAndState: string;
  vendorId?: number;
  vendorName: string;
  vendorRfc: string;
  subtotalAmount: number;
  vatAmount: number;
  vatWithholdingAmount: number;
  totalAmount: number;
  billToCustomer: boolean;
  customerInvoiceFolio?: string;
  authorizedBy: string;
  status: string;
  evidencePhotoUrl?: string;
  intermodalContainerNumber?: string;
  createdAtUtc: string;
}

export interface CreateManeuverVoucherRequest {
  tripAssignmentFolio: string;
  unitId: number;
  economicNumber: string;
  operatorId: number;
  operatorName: string;
  maneuverType: string;
  locationFacilityName: string;
  cityAndState: string;
  vendorId?: number;
  vendorName: string;
  vendorRfc: string;
  subtotalAmount: number;
  vatAmount: number;
  vatWithholdingAmount: number;
  totalAmount: number;
  billToCustomer: boolean;
  customerInvoiceFolio?: string;
  authorizedBy: string;
  evidencePhotoUrl?: string;
  intermodalContainerNumber?: string;
}

export interface TollInvoiceReconciliationDto {
  id: number;
  companyId: number;
  reconciliationFolio: string;
  tagProvider: string;
  supplierInvoiceFolio: string;
  supplierInvoiceUuid: string;
  invoiceDateUtc: string;
  periodStartDateUtc: string;
  periodEndDateUtc: string;
  totalCrossingsCount: number;
  totalExpectedAmount: number;
  totalInvoiceAmount: number;
  discrepancyAmount: number;
  status: string;
  resolutionNotes?: string;
  createdAtUtc: string;
}

export interface RunTollInvoiceReconciliationRequest {
  tagProvider: string;
  supplierInvoiceFolio: string;
  supplierInvoiceUuid: string;
  invoiceDateUtc: string;
  periodStartDateUtc: string;
  periodEndDateUtc: string;
  totalInvoiceAmount: number;
  resolutionNotes?: string;
}

export interface TollAndManeuverSummaryDto {
  activeTollBoothsCount: number;
  activeTagsCount: number;
  monthlyCrossingsCount: number;
  monthlyTollExpenseAmount: number;
  monthlyManeuversCount: number;
  monthlyManeuverExpenseAmount: number;
  unauthorizedCrossingsCount: number;
  axleDiscrepancyAmount: number;
}

export interface MaintenanceWorkshopDto {
  id: number;
  companyId: number;
  workshopCode: string;
  workshopName: string;
  workshopType: string;
  yardLocation?: string;
  address?: string;
  contactPhone?: string;
  managerName?: string;
  capacityBays: number;
  hourlyLaborRate: number;
  isActive: boolean;
  status: string;
}

export interface CreateMaintenanceWorkshopRequest {
  workshopCode: string;
  workshopName: string;
  workshopType: string;
  yardLocation?: string;
  address?: string;
  contactPhone?: string;
  managerName?: string;
  capacityBays: number;
  hourlyLaborRate: number;
}

export interface DiagnosticTroubleCodeDto {
  id: number;
  companyId: number;
  spnCode: number;
  fmiCode: number;
  dtcFormattedCode: string;
  systemCategory: string;
  description: string;
  dashLamp: string;
  recommendedAction?: string;
  derateRisk: boolean;
  maxOperatingHoursBeforeLockout: number;
  status: string;
}

export interface CreateDiagnosticTroubleCodeRequest {
  spnCode: number;
  fmiCode: number;
  systemCategory: string;
  description: string;
  dashLamp: string;
  recommendedAction?: string;
  derateRisk: boolean;
  maxOperatingHoursBeforeLockout: number;
}

export interface EcmTelematicsIngestionDto {
  id: number;
  companyId: number;
  unitId: number;
  unitEconomicNumber: string;
  ingestionTimestampUtc: string;
  odometerKm: number;
  engineHours: number;
  fuelConsumedTotalLiters: number;
  instantFuelEconomyKmPerLiter: number;
  defLevelPercentage: number;
  defConsumedTotalLiters: number;
  engineCoolantTempCelsius: number;
  engineOilPressurePsi: number;
  activeDtcCount: number;
  telematicsProvider: string;
  latitude: number;
  longitude: number;
  isIgnitionOn: boolean;
  status: string;
}

export interface RecordEcmTelematicsRequest {
  unitId: number;
  unitEconomicNumber: string;
  odometerKm: number;
  engineHours: number;
  fuelConsumedTotalLiters: number;
  instantFuelEconomyKmPerLiter: number;
  defLevelPercentage: number;
  defConsumedTotalLiters: number;
  engineCoolantTempCelsius: number;
  engineOilPressurePsi: number;
  activeDtcCount: number;
  telematicsProvider: string;
  latitude: number;
  longitude: number;
  isIgnitionOn: boolean;
}

export interface WorkshopMaintenanceIncidentDto {
  id: number;
  companyId: number;
  incidentFolio: string;
  unitId: number;
  unitEconomicNumber: string;
  operatorId?: number;
  operatorName?: string;
  incidentDateUtc: string;
  dtcId?: number;
  spnFmiCode?: string;
  systemCategory: string;
  severityLevel: string;
  dashLamp: string;
  incidentDescription: string;
  latitude: number;
  longitude: number;
  blockDispatch: boolean;
  blockOrderCreation: boolean;
  workshopId?: number;
  workshopName?: string;
  assignedWorkOrderFolio?: string;
  estimatedLaborCost: number;
  estimatedPartsCost: number;
  estimatedTowingCost: number;
  estimatedTotalCost: number;
  isDriverChargeable: boolean;
  driverChargeAmount: number;
  status: string;
  resolutionNotes?: string;
  resolvedAtUtc?: string;
  resolvedBy?: string;
}

export interface ReportWorkshopIncidentRequest {
  unitId: number;
  unitEconomicNumber: string;
  operatorId?: number;
  operatorName?: string;
  dtcId?: number;
  spnFmiCode?: string;
  systemCategory: string;
  severityLevel: string;
  dashLamp: string;
  incidentDescription: string;
  latitude: number;
  longitude: number;
  workshopId?: number;
  estimatedLaborCost: number;
  estimatedPartsCost: number;
  estimatedTowingCost: number;
  isDriverChargeable: boolean;
  driverChargeAmount: number;
}
