// Vortex ERP - Modular Engine Types Part 8
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface AccidentClaimRecordItem {
  id: number;
  companyId: number;
  folio: string;
  insuranceClaimNumber: string;
  internalReportFolio: string;
  insuranceCompany: string;
  assignmentOrderId?: number;
  orderFolio: string;
  unitId: number;
  tractorEconomicNumber: string;
  trailer1EconomicNumber: string;
  trailer2EconomicNumber: string;
  dollyEconomicNumber: string;
  operatorId: number;
  operatorName: string;
  incidentDateUtc: string;
  locationDescription: string;
  latitude: number;
  longitude: number;
  incidentType: string;
  severity: string;
  hasInjuries: boolean;
  hasFatalities: boolean;
  isCompanyAtFault: boolean;
  towingCostMxn: number;
  trafficFinesCostMxn: number;
  maintenanceRepairCostMxn: number;
  insuranceDeductibleCostMxn: number;
  withOperatorCharge: boolean;
  operatorChargeAmountMxn: number;
  totalIncidentCostMxn: number;
  status: string;
  statusTractorEquipment: string;
  statusTrailerEquipment: string;
  adjusterName: string;
  adjusterPhone: string;
  notes: string;
}

export interface SecurityEscortMissionItem {
  id: number;
  companyId: number;
  folio: string;
  assignmentOrderId?: number;
  orderFolio: string;
  customerName: string;
  tractorEconomicNumber: string;
  trailerEconomicNumber: string;
  operatorName: string;
  escortType: string;
  securityVendorName: string;
  escortVehiclePlates: string;
  leadOfficerName: string;
  leadOfficerPhone: string;
  routeOrigin: string;
  routeDestination: string;
  highRiskCorridorName: string;
  status: string;
  scheduledStartUtc: string;
  actualStartUtc?: string;
  completedAtUtc?: string;
  checkpointsReportedCount: number;
  notes: string;
}

export interface RemoteEngineCutProtocolItem {
  id: number;
  companyId: number;
  folio: string;
  unitId: number;
  tractorEconomicNumber: string;
  triggerReason: string;
  requestedBy: string;
  authorizedBy: string;
  executionType: string;
  currentSpeedKmHAtExecution: number;
  latitudeAtExecution: number;
  longitudeAtExecution: number;
  locationDescriptionAtExecution: string;
  status: string;
  executedAtUtc?: string;
  restoredAtUtc?: string;
  restoredBy?: string;
  notes: string;
}

export interface CreateAccidentClaimPayload {
  insuranceClaimNumber: string;
  insuranceCompany: string;
  assignmentOrderId?: number;
  orderFolio?: string;
  unitId: number;
  tractorEconomicNumber: string;
  trailer1EconomicNumber?: string;
  operatorId: number;
  operatorName: string;
  incidentDateUtc: string;
  locationDescription: string;
  latitude: number;
  longitude: number;
  incidentType: string;
  severity: string;
  hasInjuries: boolean;
  hasFatalities: boolean;
  isCompanyAtFault: boolean;
  towingCostMxn: number;
  trafficFinesCostMxn: number;
  maintenanceRepairCostMxn: number;
  insuranceDeductibleCostMxn: number;
  adjusterName?: string;
  adjusterPhone?: string;
  notes?: string;
}

export interface UpdateAccidentClaimStatusPayload {
  status: string;
  statusTractorEquipment: string;
  statusTrailerEquipment: string;
  notes?: string;
}

export interface CreateSecurityEscortPayload {
  assignmentOrderId?: number;
  orderFolio?: string;
  customerName?: string;
  cargoValueMxn: number;
  isNightTravel: boolean;
  tractorEconomicNumber: string;
  trailerEconomicNumber?: string;
  operatorName?: string;
  escortType: string;
  securityVendorName?: string;
  escortVehiclePlates?: string;
  leadOfficerName?: string;
  leadOfficerPhone?: string;
  routeOrigin?: string;
  routeDestination?: string;
  highRiskCorridorName: string;
  scheduledStartUtc: string;
}

export interface UpdateSecurityEscortStatusPayload {
  status: string;
  checkpointsIncrement: number;
  notes?: string;
}

export interface RequestEngineCutPayload {
  unitId: number;
  tractorEconomicNumber: string;
  triggerReason: string;
  requestedBy: string;
  authorizedBy?: string;
  executionType: string;
  currentSpeedKmH: number;
  latitude: number;
  longitude: number;
  locationDescription: string;
}

export interface RestoreEngineCutPayload {
  restoredBy: string;
  reason: string;
}

export interface SecurityRiskDashboardSummary {
  activeAccidentClaimsCount: number;
  totalSiniestrosYearToDate: number;
  totalClaimsCostMxnYearToDate: number;
  activeEscortMissionsCount: number;
  totalEscortsCompletedMonthToDate: number;
  activeEngineCutBlocksCount: number;
  recentClaims: AccidentClaimRecordItem[];
  activeEscorts: SecurityEscortMissionItem[];
  recentEngineCuts: RemoteEngineCutProtocolItem[];
}

export interface VendorInvoiceItem {
  id: number;
  companyId: number;
  vendorId: number;
  vendorRfc: string;
  vendorLegalName: string;
  vendorTradeName: string;
  series: string;
  folio: string;
  invoiceNumber: string;
  uuid: string;
  issueDateUtc: string;
  stampedAtUtc?: string | null;
  pacProvider: string;
  currency: string;
  exchangeRate: number;
  subtotal: number;
  discountAmount: number;
  vatAmount: number;
  vatRetentionAmount: number;
  incomeTaxRetentionAmount: number;
  totalAmount: number;
  currentBalance: number;
  paymentMethod: string;
  paymentForm: string;
  cfdiUsage: string;
  expenseCategory: string;
  status: string;
  creditDays: number;
  dueDateUtc: string;
  purchaseOrderId?: number | null;
  purchaseOrderFolio?: string;
  workOrderId?: number | null;
  workOrderFolio?: string;
  contraReciboId?: number | null;
  contraReciboFolio?: string;
  isThreeWayMatched: boolean;
  matchingNotes: string;
  isSatCompliant: boolean;
  satValidationMessage: string;
  notes: string;
  createdAtUtc: string;
}

export interface VendorContraReciboItemDto {
  id: number;
  vendorContraReciboId: number;
  vendorInvoiceId: number;
  invoiceSeries: string;
  invoiceFolio: string;
  invoiceUuid: string;
  originalInvoiceAmount: number;
  amountToPay: number;
  remainingBalance: number;
  invoiceIssueDateUtc: string;
  invoiceDueDateUtc: string;
}
