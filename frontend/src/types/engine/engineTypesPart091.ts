// Vortex ERP - Modular Engine Types Part 91
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface UpdateVinDealershipDestinationRequest {
  vinMasterId: number;
  destinationDealershipId: number;
  destinationDealershipCode: string;
  destinationDealershipName: string;
  destinationAddress: string;
  destinationCity: string;
  destinationState: string;
  reason: string;
}

export interface BatchUpdateVinDealershipRequest {
  vinMasterIds: number[];
  destinationDealershipId: number;
  destinationDealershipCode: string;
  destinationDealershipName: string;
  destinationAddress: string;
  destinationCity: string;
  destinationState: string;
  reason: string;
}

export interface CreateCarHaulerLoadingAssignmentRequest {
  companyId: number;
  carrierId: number;
  tractorUnitId?: number;
  tractorEconomicNumber?: string;
  trailer1Id?: number;
  trailer1Plate?: string;
  dollyId?: number;
  trailer2Id?: number;
  trailer2Plate?: string;
  primaryDriverId: number;
  primaryDriverName: string;
  secondaryDriverId?: number;
  secondaryDriverName?: string;
  preManifestFolio?: string;
  tripFolio?: string;
  comments?: string;
}

export interface StowVinInCarrierRequest {
  loadingAssignmentId: number;
  positionNumber: number;
  deckLevel: 'Upper' | 'Lower';
  vehicleVinMasterId: number;
  rampAngleDegrees: number;
  tieDownStrapsCount: number;
  wheelChocksCount: number;
  loadingSequenceOrder: number;
  unloadingSequenceOrder: number;
}

export interface UnstowVinFromCarrierRequest {
  stowagePositionId: number;
  reason: string;
  newDestinationDealershipId?: number;
}

export interface CreateAiagDamageClaimRequest {
  companyId: number;
  vehicleVinMasterId: number;
  fullAiagCode: string;
  inspectionType: string;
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
  observations: string;
  initialPhotoUrls?: string[];
}

export interface ApproveDamageClaimQualityRequest {
  claimId: number;
  qualityAuditorName: string;
  approved: boolean;
  auditorComments: string;
}

export interface AssessDriverDamageLiabilityRequest {
  claimId: number;
  driverLiabilityApproved: boolean;
  finalLiabilityAmountMxn: number;
  supervisorName: string;
  justification: string;
}

export interface AddDamageEvidencePhotoRequest {
  claimId: number;
  photoUrl: string;
  photoAngle: string;
  uploadedDevice?: string;
  notes?: string;
}

export interface CreateVinDeliveryPreManifestRequest {
  companyId: number;
  carrierAssignmentId: number;
  customerId: number;
  customerName: string;
  dealershipId: number;
  dealershipName: string;
  routeId?: number;
  routeName?: string;
  originBaseCode: string;
  destinationBaseCode: string;
  scheduledDepartureUtc: string;
  scheduledArrivalUtc: string;
  totalDistanceKm: number;
  routeCostMxn: number;
  dieselLitersAssigned: number;
}

export interface CompleteVinDeliveryRequest {
  preManifestId: number;
  receivedByContactName: string;
  deliveryNotes: string;
  vinsWithReportedDamage?: number[];
}

export interface CommercialLitigationCase {
  id: number;
  companyId: number;
  caseFolio: string;
  customerId: number;
  customerName: string;
  customerRfc: string;
  lawFirmOrAttorneyName: string;
  courtJurisdiction: string;
  docketNumber: string;
  totalDebtClaimedMxn: number;
  interestRateMoratoriaMonthlyPercentage: number;
  accumulatedMoratoriumInterestMxn: number;
  litigationStage: string;
  filingDateUtc: string;
  lastActionDateUtc?: string;
  closedDateUtc?: string;
  legalStrategyNotes: string;
  digitalSignatureSha256: string;
  status: string;
  invoicesCount: number;
  embargoesCount: number;
  agreementsCount: number;
}

export interface LitigationInvoiceAttachment {
  id: number;
  litigationCaseId: number;
  invoiceId: number;
  invoiceSeries: string;
  invoiceFolio: string;
  fiscalUuid: string;
  emissionDateUtc: string;
  dueDateUtc: string;
  invoicedAmountMxn: number;
  outstandingBalanceMxn: number;
  overdueDaysCount: number;
  isIncludedInLawsuit: boolean;
  notes: string;
}

export interface PrecautionaryEmbargoAsset {
  id: number;
  litigationCaseId: number;
  embargoFolio: string;
  assetType: string;
  assetDescription: string;
  estimatedAssetValueMxn: number;
  embargoDateUtc: string;
  officialActuatorName: string;
  depositaryTrusteeName: string;
  courtOrderFolio: string;
  isSecured: boolean;
  releasedDateUtc?: string;
  releaseCourtOrderFolio?: string;
  digitalSealSha256: string;
  status: string;
}

export interface RestructuredDebtAgreement {
  id: number;
  companyId: number;
  agreementFolio: string;
  litigationCaseId?: number;
  customerId: number;
  customerName: string;
  agreementType: string;
  originalTotalDebtMxn: number;
  agreedDiscountQuitaMxn: number;
  netRestructuredDebtMxn: number;
  installmentsCount: number;
  paymentFrequency: string;
  firstDueDateUtc: string;
  isPromissoryNoteBacked: boolean;
  promissoryNoteCount: number;
  isApprovedByCourt: boolean;
  courtApprovalDateUtc?: string;
  courtAgreementFolio: string;
  isSuspendedDueToDefault: boolean;
  suspendedDateUtc?: string;
  suspensionReason?: string;
  digitalSignatureSha256: string;
  status: string;
  totalPaidMxn: number;
  remainingBalanceMxn: number;
}

export interface PromissoryNoteInstallment {
  id: number;
  agreementId: number;
  installmentNumber: number;
  promissoryNoteFolio: string;
  dueDateUtc: string;
  principalAmountMxn: number;
  interestAmountMxn: number;
  totalInstallmentAmountMxn: number;
  paidAmountMxn: number;
  remainingBalanceMxn: number;
  paymentDateUtc?: string;
  bankDepositReference?: string;
  status: string;
}
