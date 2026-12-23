// Vortex ERP - Modular Engine Types Part 90
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface VehicleVinMasterDto {
  id: number;
  companyId: number;
  vin: string;
  oemManufacturer: string;
  vehicleModel: string;
  modelYear: number;
  colorCode: string;
  colorDescription: string;
  bodyType: string;
  weightKg: number;
  heightMeters: number;
  lengthMeters: number;
  widthMeters: number;
  currentStatus: string;
  originYardId?: number;
  originYardName: string;
  destinationDealershipId?: number;
  destinationDealershipCode: string;
  destinationDealershipName: string;
  destinationAddress: string;
  destinationCity: string;
  destinationState: string;
  customerId?: number;
  customerName: string;
  commercialInvoiceFolio: string;
  unitTariffMxn: number;
  totalBillingAmountMxn: number;
  isBilled: boolean;
  billingDateUtc?: string;
  hasActiveDamageClaims: boolean;
  totalDamageClaimsCount: number;
  isHoldForDamage: boolean;
  damageHoldReason: string;
  currentCarrierAssignmentId?: number;
  currentPreManifestId?: number;
  createdAtUtc: string;
}

export interface CarHaulerStowagePositionDto {
  id: number;
  companyId: number;
  loadingAssignmentId: number;
  positionNumber: number;
  deckLevel: 'Upper' | 'Lower' | string;
  positionDescription: string;
  vehicleVinMasterId: number;
  vin: string;
  rampAngleDegrees: number;
  tieDownStrapsCount: number;
  wheelChocksCount: number;
  loadingSequenceOrder: number;
  unloadingSequenceOrder: number;
  isUnstowed: boolean;
  stowedAtUtc: string;
  unstowedAtUtc?: string;
  unstowReason?: string;
}

export interface CarHaulerLoadingAssignmentDto {
  id: number;
  companyId: number;
  assignmentFolio: string;
  carrierId: number;
  carrierEconomicNumber: string;
  tractorUnitId?: number;
  tractorEconomicNumber: string;
  trailer1Id?: number;
  trailer1Plate: string;
  dollyId?: number;
  trailer2Id?: number;
  trailer2Plate: string;
  primaryDriverId: number;
  primaryDriverName: string;
  secondaryDriverId?: number;
  secondaryDriverName?: string;
  preManifestFolio: string;
  tripFolio: string;
  totalAssignedUnits: number;
  upperDeckUnitsCount: number;
  lowerDeckUnitsCount: number;
  maxMeasuredOverallHeightMeters: number;
  totalPayloadWeightTons: number;
  isHeightCompliant: boolean;
  isWeightCompliant: boolean;
  hasCtpatSecurityChecklistPassed: boolean;
  status: string;
  assignmentDateUtc: string;
  verifiedDepartureDateUtc?: string;
  completionDateUtc?: string;
  comments: string;
  positions: CarHaulerStowagePositionDto[];
}

export interface AiagDamageEvidenceAttachmentDto {
  id: number;
  companyId: number;
  damageClaimId: number;
  photoUrl: string;
  photoAngle: string;
  uploadedDevice: string;
  uploadedAtUtc: string;
  uploadedBy: string;
  notes: string;
}

export interface AutomotiveAiagDamageClaimDto {
  id: number;
  companyId: number;
  claimFolio: string;
  vehicleVinMasterId: number;
  vin: string;
  carrierAssignmentId?: number;
  preManifestId?: number;
  tripFolio: string;
  inspectionType: string;
  aiagPartCode: string;
  aiagPartDescription: string;
  aiagDamageTypeCode: string;
  aiagDamageTypeDescription: string;
  aiagSeverityCode: string;
  aiagSeverityDescription: string;
  aiagLocationSideCode: string;
  aiagLocationSideDescription: string;
  fullAiagCode: string;
  damageOrigin: string;
  damageZone: string;
  stowagePositionNumber?: number;
  damageHeadingDirection: string;
  receivedWithDamageAtOrigin: boolean;
  repairCostMxn: number;
  inHouseFloorRepair: boolean;
  driverLiability: boolean;
  driverLiabilityAmountMxn: number;
  agreedSettlement: boolean;
  qualityApproved: boolean;
  qualityApprovedBy?: string;
  qualityApprovalDateUtc?: string;
  driverLiabilityApproved: boolean;
  driverLiabilityApprovedBy?: string;
  driverLiabilityApprovalDateUtc?: string;
  observations: string;
  status: string;
  createdAtUtc: string;
  evidenceAttachments: AiagDamageEvidenceAttachmentDto[];
}

export interface VinDeliveryPreManifestDto {
  id: number;
  companyId: number;
  preManifestFolio: string;
  carrierAssignmentId: number;
  carrierEconomicNumber: string;
  driverId: number;
  driverName: string;
  customerId: number;
  customerName: string;
  dealershipId: number;
  dealershipName: string;
  routeId?: number;
  routeName: string;
  originBaseCode: string;
  destinationBaseCode: string;
  scheduledDepartureUtc: string;
  scheduledArrivalUtc: string;
  actualArrivalUtc?: string;
  totalDistanceKm: number;
  routeCostMxn: number;
  dieselLitersAssigned: number;
  status: string;
  totalVinsDelivered: number;
  totalVinsWithDamage: number;
  receivedByContactName: string;
  receivedBySignatureHash: string;
  deliveryNotes: string;
  createdAtUtc: string;
}

export interface FinishedVehicleKpisDto {
  activeCarHaulersCount: number;
  vinsInTransitCount: number;
  vinsPendingInvoiceCount: number;
  openAiagDamageClaimsCount: number;
  damageFreeDeliveryIndexPercentage: number;
  averageCarrierCapacityUtilizationPercentage: number;
  totalPendingBillingAmountMxn: number;
  averageStowageHeightMeters: number;
}

export interface CreateCarHaulerCarrierRequest {
  companyId: number;
  economicNumber: string;
  plateNumber: string;
  serialNumber?: string;
  carrierModel?: string;
  make?: string;
  modelYear: number;
  maxCapacityUnits: number;
  lowerDeckCapacity: number;
  upperDeckCapacity: number;
  maxOverallHeightMeters: number;
  maxTotalPayloadWeightTons: number;
  numberOfHydraulicRamps: number;
  hasOverCabDeck: boolean;
  hasNegativeDropBelly: boolean;
  currentYardLocation?: string;
}

export interface CreateVehicleVinMasterRequest {
  companyId: number;
  vin: string;
  oemManufacturer: string;
  vehicleModel: string;
  modelYear: number;
  colorCode?: string;
  colorDescription?: string;
  bodyType: string;
  weightKg: number;
  heightMeters: number;
  lengthMeters: number;
  widthMeters: number;
  originYardId?: number;
  originYardName?: string;
  destinationDealershipId?: number;
  destinationDealershipCode?: string;
  destinationDealershipName?: string;
  destinationAddress?: string;
  destinationCity?: string;
  destinationState?: string;
  customerId?: number;
  customerName?: string;
  unitTariffMxn: number;
}
