// Vortex ERP - Modular Engine Types Part 128
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface AttachEvidenceDocumentRequest {
  entityType: string;
  entityId: number;
  fileName: string;
  mimeType: string;
  fileSizeBytes: number;
  description?: string;
  uploadedByUserName: string;
  fileContentBase64: string;
}

export interface StockReorderSimulationRequest {
  currentStock: number;
  minimumStock: number;
  maximumStock: number;
  averageDailyConsumption: number;
  supplierLeadTimeDays: number;
}

export interface StockReorderSimulationResult {
  suggestedReorderQuantity: number;
  estimatedDaysUntilStockout: number;
  reorderRecommended: boolean;
  urgencyLevel: string;
  policyEvaluationDetails: string;
}

export interface YardTerminalDto {
  id: number;
  companyId: number;
  terminalCode: string;
  name: string;
  address: string;
  city: string;
  state: string;
  latitude: number;
  longitude: number;
  totalTractorCapacity: number;
  totalTrailerCapacity: number;
  totalReeferSlots: number;
  surfaceSquareMeters: number;
  hasGateSecurity: boolean;
  hasScaleWim: boolean;
  status: string;
  remarks: string;
  activeZonesCount: number;
  occupiedSlotsCount: number;
  totalCapacity: number;
}

export interface CreateYardTerminalRequest {
  terminalCode: string;
  name: string;
  address: string;
  city: string;
  state: string;
  latitude: number;
  longitude: number;
  totalTractorCapacity: number;
  totalTrailerCapacity: number;
  totalReeferSlots: number;
  surfaceSquareMeters: number;
  hasGateSecurity: boolean;
  hasScaleWim: boolean;
  remarks?: string;
}

export interface YardZoneBlockDto {
  id: number;
  companyId: number;
  terminalId: number;
  blockCode: string;
  name: string;
  zoneType: string;
  capacitySlots: number;
  status: string;
  occupiedCount: number;
  availableCount: number;
}

export interface CreateYardZoneBlockRequest {
  terminalId: number;
  blockCode: string;
  name: string;
  zoneType: string;
  capacitySlots: number;
}

export interface YardParkingBaySlotDto {
  id: number;
  companyId: number;
  zoneBlockId: number;
  slotNumber: string;
  allowedVehicleType: string;
  isReeferPowered: boolean;
  occupancyStatus: 'AVAILABLE' | 'OCCUPIED' | 'RESERVED' | 'OUT_OF_SERVICE';
  currentVehicleEconomicNumber?: string | null;
  currentVehicleVin?: string | null;
  occupiedSinceUtc?: string | null;
  zoneName: string;
  blockCode: string;
}

export interface AssignBaySlotRequest {
  slotId: number;
  economicNumber: string;
  vin?: string;
  vehicleType: string;
}

export interface YardVehicleStayRecordDto {
  id: number;
  companyId: number;
  terminalId: number;
  terminalName: string;
  stayFolio: string;
  vehicleType: string;
  economicNumber: string;
  licensePlates: string;
  vin?: string | null;
  operatorName: string;
  carrierName: string;
  entryReason: string;
  assignedSlotId?: number | null;
  assignedSlotNumber: string;
  entryTimeUtc: string;
  exitTimeUtc?: string | null;
  securitySealNumberIn: string;
  securitySealNumberOut?: string | null;
  fuelLevelPercentageIn: number;
  fuelLevelPercentageOut?: number | null;
  odometerReadingIn: number;
  odometerReadingOut?: number | null;
  hasCipatInspection: boolean;
  status: 'IN_YARD' | 'DEPARTED' | 'REUBICATION_PENDING' | 'HOLD';
  remarks: string;
  dwellHours: number;
  estimatedStayCost: number;
}

export interface RegisterVehicleEntryRequest {
  terminalId: number;
  vehicleType: string;
  economicNumber: string;
  licensePlates: string;
  vin?: string;
  operatorName: string;
  carrierName: string;
  entryReason: string;
  assignedSlotId?: number | null;
  securitySealNumberIn: string;
  fuelLevelPercentageIn: number;
  odometerReadingIn: number;
  remarks?: string;
}

export interface RegisterVehicleExitRequest {
  stayRecordId: number;
  securitySealNumberOut: string;
  fuelLevelPercentageOut: number;
  odometerReadingOut: number;
  remarks?: string;
}

export interface YardInternalMoveOrderDto {
  id: number;
  companyId: number;
  stayRecordId: number;
  moveFolio: string;
  vehicleEconomicNumber: string;
  sourceSlotNumber: string;
  targetSlotNumber: string;
  yardDriverEmployeeName: string;
  moveReason: string;
  priority: 'URGENT' | 'HIGH' | 'NORMAL' | 'LOW';
  moveStatus: 'PENDING' | 'IN_PROGRESS' | 'COMPLETED' | 'CANCELLED';
  requestedTimeUtc: string;
  completedTimeUtc?: string | null;
  remarks: string;
}

export interface CreateInternalMoveOrderRequest {
  stayRecordId: number;
  targetSlotNumber: string;
  yardDriverEmployeeName: string;
  moveReason: string;
  priority: string;
  remarks?: string;
}

export interface CompleteInternalMoveOrderRequest {
  moveOrderId: number;
  remarks?: string;
}

export interface YardManeuverVoucherDto {
  id: number;
  companyId: number;
  terminalId: number;
  voucherFolio: string;
  relatedOrderFolio?: string | null;
  maneuverProviderName: string;
  maneuverType: string;
  laborPersonnelCount: number;
  agreedAmount: number;
  vatAmount: number;
  totalAmount: number;
  currency: string;
  authorizedByUserName: string;
  approvalSignatureToken?: string | null;
  voucherStatus: 'ISSUED' | 'EXECUTED' | 'INVOICED' | 'CANCELLED';
  remarks: string;
  createdAtUtc: string;
}

export interface CreateYardManeuverVoucherRequest {
  terminalId: number;
  relatedOrderFolio?: string;
  maneuverProviderName: string;
  maneuverType: string;
  laborPersonnelCount: number;
  agreedAmount: number;
  currency?: string;
  authorizedByUserName: string;
  remarks?: string;
}

export interface YardServiceCatalogDto {
  id: number;
  companyId: number;
  serviceCode: string;
  name: string;
  description: string;
  unitOfMeasure: string;
  basePrice: number;
  isTaxable: boolean;
  status: string;
}

export interface CreateYardServiceCatalogRequest {
  serviceCode: string;
  name: string;
  description: string;
  unitOfMeasure: string;
  basePrice: number;
  isTaxable: boolean;
}
