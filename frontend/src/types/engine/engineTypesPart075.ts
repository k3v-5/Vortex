// Vortex ERP - Modular Engine Types Part 75
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { PartnerSettlementStatus, PerformanceBonusType, SettlementExpenseCategory, TripSettlementBonusItemDto, TripSettlementExpenseDetailDto, TripSettlementStatus } from './engineTypesPart074';

export interface TripSettlementMasterDto {
  id: number;
  companyId: number;
  folio: string;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  vehiclePlate: string;
  vehicleEconomicNumber: string;
  assignmentOrderId: number;
  assignmentOrderFolio: string;
  settlementDateUtc: string;
  tripStartDateUtc: string;
  tripEndDateUtc: string;
  loadedDistanceKm: number;
  emptyDistanceKm: number;
  totalDistanceKm: number;
  grossFreightBilledAmount: number;
  commissionPercentage: number;
  commissionAmount: number;
  emptyKmEarningsAmount: number;
  totalBonusesAmount: number;
  totalPerceptionsAmount: number;
  totalAdvancesDeductedAmount: number;
  totalExpensesDeductedAmount: number;
  fuelExcessDeductionAmount: number;
  totalDeductionsAmount: number;
  netPayableAmount: number;
  status: TripSettlementStatus;
  requiresDualAuthorization: boolean;
  firstAuthorizerName: string;
  secondAuthorizerName: string;
  authorizedAtUtc?: string;
  digitalSealSha256: string;
  observations: string;
  expenses: TripSettlementExpenseDetailDto[];
  bonuses: TripSettlementBonusItemDto[];
}

export interface PartnerSettlementExpenseDetailDto {
  id: number;
  conceptCode: string;
  description: string;
  amount: number;
  referenceInvoiceFolio: string;
}

export interface PartnerSettlementTripDetailDto {
  id: number;
  assignmentOrderId: number;
  assignmentOrderFolio: string;
  routeOrigin: string;
  routeDestination: string;
  distanceKm: number;
  freightBilledAmount: number;
  managementFeeAmount: number;
  netTripCredit: number;
}

export interface PartnerSettlementMasterDto {
  id: number;
  companyId: number;
  folio: string;
  partnerVendorId: number;
  partnerRfc: string;
  partnerTradeName: string;
  assignedTractorPlate: string;
  settlementDateUtc: string;
  periodStartDateUtc: string;
  periodEndDateUtc: string;
  grossFreightAmount: number;
  managementFeePercentage: number;
  managementFeeAmount: number;
  taxRetainedIvaAmount: number;
  taxRetainedIsrAmount: number;
  subtotalPartnerEarnings: number;
  totalFuelDeductionsAmount: number;
  totalTollsDeductionsAmount: number;
  totalInsuranceAndMaintenanceDeductions: number;
  totalPartnerDeductionsAmount: number;
  netPayableToPartner: number;
  status: PartnerSettlementStatus;
  firstAuthorizerName: string;
  secondAuthorizerName: string;
  authorizedAtUtc?: string;
  digitalSealSha256: string;
  observations: string;
  tripItems: PartnerSettlementTripDetailDto[];
  partnerExpenses: PartnerSettlementExpenseDetailDto[];
}

export interface TripSettlementDashboardSummaryDto {
  totalSettlementsCount: number;
  totalAuthorizedCount: number;
  totalPendingAuthorizationCount: number;
  totalInReviewCount: number;
  totalGrossFreightBilled: number;
  totalCommissionsPaid: number;
  totalEmptyKmPaid: number;
  totalBonusesPaid: number;
  totalPerceptionsPaid: number;
  totalDeductionsApplied: number;
  totalNetDisbursedToDrivers: number;
  totalPartnersCount: number;
  totalPartnerNetPayable: number;
  totalPartnerRetainedIva: number;
  activePolicyName: string;
  defaultCommissionRate: number;
  emptyKilometerRate: number;
  dieselBonusTargetKmPerLiter: number;
  dieselBonusAmount: number;
  dualAuthorizationThreshold: number;
  strictReopeningControlRequired: boolean;
}

export interface CreateTripSettlementExpenseRequest {
  category: SettlementExpenseCategory;
  description: string;
  amount: number;
  referenceDocument: string;
  isDeductibleFromPayroll: boolean;
  justification: string;
}

export interface CreateTripSettlementBonusRequest {
  bonusType: PerformanceBonusType;
  description: string;
  calculatedKpiValue: number;
  targetKpiValue: number;
  bonusAmount: number;
}

export interface CreateTripSettlementMasterRequest {
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  vehiclePlate: string;
  vehicleEconomicNumber: string;
  assignmentOrderId: number;
  assignmentOrderFolio: string;
  tripStartDateUtc: string;
  tripEndDateUtc: string;
  loadedDistanceKm: number;
  emptyDistanceKm: number;
  grossFreightBilledAmount: number;
  commissionPercentage: number;
  fuelEfficiencyKmPerLiter: number;
  observations: string;
  expenses: CreateTripSettlementExpenseRequest[];
  bonuses: CreateTripSettlementBonusRequest[];
}

export interface AuthorizeTripSettlementRequest {
  firstAuthorizerName: string;
  secondAuthorizerName: string;
  observations: string;
}

export interface RequestSettlementReopeningRequest {
  reasonForChange: string;
  proposedNewNetPayable: number;
  requestedByUsername: string;
  directorApprovalSignature: string;
}

export interface CreatePartnerSettlementTripRequest {
  assignmentOrderId: number;
  assignmentOrderFolio: string;
  routeOrigin: string;
  routeDestination: string;
  distanceKm: number;
  freightBilledAmount: number;
}

export interface CreatePartnerSettlementExpenseRequest {
  conceptCode: string;
  description: string;
  amount: number;
  referenceInvoiceFolio: string;
}

export interface CreatePartnerSettlementRequest {
  partnerVendorId: number;
  partnerRfc: string;
  partnerTradeName: string;
  assignedTractorPlate: string;
  periodStartDateUtc: string;
  periodEndDateUtc: string;
  managementFeePercentage: number;
  observations: string;
  trips: CreatePartnerSettlementTripRequest[];
  expenses: CreatePartnerSettlementExpenseRequest[];
}

export interface AuthorizePartnerSettlementRequest {
  firstAuthorizerName: string;
  secondAuthorizerName: string;
  observations: string;
}

export type TripTrackingStatus =
  | 'Programado'
  | 'EnTransito'
  | 'EnPausaPernocta'
  | 'EnDestinoDescarga'
  | 'Concluido'
  | 'AlertaCritica'
  | 'Cancelado';

export type CheckpointStatus =
  | 'Pendiente'
  | 'Arribado'
  | 'EnOperacion'
  | 'Completado'
  | 'Omitido';

export type TrackingIncidentSeverity =
  | 'Informativa'
  | 'Baja'
  | 'Media'
  | 'Alta'
  | 'Critica';

export type TrackingIncidentType =
  | 'RetrasoCargaDescarga'
  | 'FallaMecanicaTracto'
  | 'PonchaduraNeumatico'
  | 'RetenCarreteroPolicial'
  | 'ClimaAdversoOBloqueo'
  | 'DesvioRutaNoAutorizado'
  | 'PernoctaEnParadero'
  | 'BotonPanicoActivado'
  | 'AperturaPuertasNoAutorizada'
  | 'AccidenteSiniestroVial';
