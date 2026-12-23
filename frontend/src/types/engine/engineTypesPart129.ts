// Vortex ERP - Modular Engine Types Part 129
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface YardServiceExecutionDto {
  id: number;
  companyId: number;
  terminalId: number;
  serviceCatalogId: number;
  serviceCode: string;
  serviceName: string;
  targetVehicleEconomicNumber: string;
  quantity: number;
  unitPrice: number;
  totalCost: number;
  performedByOperatorName: string;
  executionDateUtc: string;
  status: string;
  notes: string;
}

export interface ExecuteYardServiceRequest {
  terminalId: number;
  serviceCatalogId: number;
  targetVehicleEconomicNumber: string;
  quantity: number;
  performedByOperatorName: string;
  notes?: string;
}

export interface YardInventoryCheckRecordDto {
  id: number;
  companyId: number;
  stayRecordId: number;
  checkFolio: string;
  inspectorName: string;
  cabinClean: boolean;
  tiresPressureOk: boolean;
  lightsFunctioning: boolean;
  cargoSealsIntact: boolean;
  tarpaulinsTiedOk: boolean;
  hazmatPlacardsValid: boolean;
  cipatPointsVerified: number;
  resultEvaluation: 'APPROVED' | 'CONDITIONED' | 'REJECTED';
  observations: string;
  inspectionDateUtc: string;
}

export interface CreateInventoryCheckRecordRequest {
  stayRecordId: number;
  inspectorName: string;
  cabinClean: boolean;
  tiresPressureOk: boolean;
  lightsFunctioning: boolean;
  cargoSealsIntact: boolean;
  tarpaulinsTiedOk: boolean;
  hazmatPlacardsValid: boolean;
  cipatPointsVerified: number;
  resultEvaluation: string;
  observations?: string;
}

export interface YardManeuverInvoiceReconciliationDto {
  id: number;
  companyId: number;
  maneuverVoucherId: number;
  voucherFolio: string;
  vendorTaxIdRfc: string;
  vendorLegalName: string;
  invoiceUuid: string;
  invoiceSeriesFolio: string;
  voucherAmount: number;
  invoicedAmount: number;
  varianceAmount: number;
  reconciliationStatus: 'CONCILIATED' | 'VARIANCE_HOLD' | 'REJECTED';
  reconciledByUserName: string;
  digitalToken?: string | null;
  reconciliationDateUtc: string;
}

export interface ReconcileManeuverInvoiceRequest {
  maneuverVoucherId: number;
  vendorTaxIdRfc: string;
  vendorLegalName: string;
  invoiceUuid: string;
  invoiceSeriesFolio: string;
  invoicedAmount: number;
  reconciledByUserName: string;
}

export interface YardDashboardKpisDto {
  totalTerminals: number;
  activeVehiclesInYard: number;
  occupiedBays: number;
  availableBays: number;
  occupancyRatePercentage: number;
  pendingMoveOrders: number;
  issuedVouchersTotalAmount: number;
  reconciledInvoicesCount: number;
}

export interface PreventiveMaintenanceKpiDto {
  totalActiveVehicles: number;
  upToDateVehicles: number;
  dueSoonVehicles: number;
  overdueVehicles: number;
  activeWorkshopAppointments: number;
  pendingFaultNotices: number;
  pendingBillableOrdersCount: number;
  pendingBillableOrdersTotalAmount: number;
}

export interface MechanicalSystemDto {
  id: number;
  companyId: number;
  systemCode: string;
  name: string;
  description: string;
  subsystemCategory: string;
  isActive: boolean;
  displayOrder: number;
}

export interface CreateMechanicalSystemDto {
  systemCode: string;
  name: string;
  description: string;
  subsystemCategory: string;
  displayOrder?: number;
}

export interface PreventiveClassificationDto {
  id: number;
  companyId: number;
  classificationCode: string;
  name: string;
  description: string;
  estimatedDurationHours: number;
  standardLaborCost: number;
  requiresDockPit: boolean;
  isActive: boolean;
}

export interface CreatePreventiveClassificationDto {
  classificationCode: string;
  name: string;
  description: string;
  estimatedDurationHours: number;
  standardLaborCost: number;
  requiresDockPit: boolean;
}

export interface PreventivePlanTaskDto {
  id: number;
  planId: number;
  systemId: number;
  systemName: string;
  taskCode: string;
  taskName: string;
  actionType: string;
  standardHours: number;
  isCriticalSafetyItem: boolean;
  displaySequence: number;
}

export interface PreventivePlanDto {
  id: number;
  companyId: number;
  classificationId: number;
  classificationName: string;
  planCode: string;
  planTitle: string;
  targetVehicleType: string;
  intervalKilometers: number;
  intervalDays: number;
  toleranceKilometers: number;
  toleranceDays: number;
  estimatedTotalCost: number;
  isActive: boolean;
  tasks: PreventivePlanTaskDto[];
}

export interface CreatePreventivePlanDto {
  classificationId: number;
  planCode: string;
  planTitle: string;
  targetVehicleType: string;
  intervalKilometers: number;
  intervalDays: number;
  toleranceKilometers: number;
  toleranceDays: number;
  estimatedTotalCost: number;
}

export interface CreatePlanTaskDto {
  planId: number;
  systemId: number;
  taskCode: string;
  taskName: string;
  actionType: string;
  standardHours: number;
  isCriticalSafetyItem: boolean;
  displaySequence?: number;
}

export interface VehiclePreventiveAssignmentDto {
  id: number;
  companyId: number;
  planId: number;
  planTitle: string;
  vehicleId: number;
  economicNumber: string;
  vehicleModel: string;
  startingOdometerKms: number;
  assignedDateUtc: string;
  isActive: boolean;
}

export interface CreateVehicleAssignmentDto {
  planId: number;
  vehicleId: number;
  economicNumber: string;
  vehicleModel: string;
  startingOdometerKms: number;
}

export interface PreventiveServiceForecastDto {
  id: number;
  companyId: number;
  vehicleId: number;
  economicNumber: string;
  planId: number;
  planTitle: string;
  lastServiceOdometerKms: number;
  lastServiceDateUtc: string;
  currentOdometerKms: number;
  currentOdometerDateUtc: string;
  nextServiceTargetKms: number;
  nextServiceTargetDateUtc: string;
  remainingKilometers: number;
  remainingDays: number;
  alertStatus: 'OK' | 'PROXIMO' | 'VENCIDO' | 'URGENTE';
  urgencyLevel: string;
  isServiceScheduled: boolean;
  scheduledAppointmentId?: number | null;
}
