// Vortex ERP - Modular Engine Types Part 52
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { SalaryAdvanceStatus } from './engineTypesPart051';
import type { TransferCustomsCrossingCheckpointDto } from './engineTypesPart053';

export interface RecordInstallmentPaymentDto {
  installmentId: number;
  paymentAmount: number;
  payrollFolio?: string | null;
  notes?: string | null;
  recordedBy: string;
}

export interface EmployeeSalaryAdvanceDto {
  id: number;
  companyId: number;
  folio: string;
  employeeId: number;
  employeeFullName: string;
  employeePosition: string;
  advanceDateUtc: string;
  advanceAmount: number;
  advanceType: string;
  reason: string;
  scheduledDeductionPayrollDateUtc: string;
  status: SalaryAdvanceStatus;
  authorizedBy?: string | null;
  authorizedAtUtc?: string | null;
  payrollDeductionFolio?: string | null;
  digitalSignatureHash?: string | null;
  rejectionReason?: string | null;
}

export interface CreateSalaryAdvanceDto {
  companyId: number;
  employeeId: number;
  employeeFullName: string;
  employeePosition: string;
  employeeDailySalary: number;
  advanceAmount: number;
  advanceType: string;
  reason: string;
  scheduledDeductionPayrollDateUtc: string;
  createdBy: string;
}

export interface ApproveSalaryAdvanceDto {
  advanceId: number;
  approverUserId: string;
  approverRole: string;
}

export interface RejectSalaryAdvanceDto {
  advanceId: number;
  rejectorUserId: string;
  rejectionReason: string;
}

export interface PersonalLoanSettlementDto {
  id: number;
  companyId: number;
  folio: string;
  employeePersonalLoanId: number;
  employeeId: number;
  employeeFullName: string;
  settlementDateUtc: string;
  originalPrincipal: number;
  totalInterests: number;
  totalRepaidPrior: number;
  remainingBalanceAtSettlement: number;
  discountOrForgivenAmount: number;
  finalAmountPaid: number;
  paymentMethod: string;
  bankReference?: string | null;
  settlementNotes?: string | null;
  receiptSignedHash?: string | null;
}

export interface ExecuteLoanSettlementDto {
  loanId: number;
  discountOrForgivenAmount: number;
  paymentMethod: string;
  bankReference?: string | null;
  settlementNotes?: string | null;
  executedBy: string;
}

export type TransferCrossingType = 
  | 'ExportacionMexUsa'
  | 'ImportacionUsaMex'
  | 'RetornoVacioBobtail'
  | 'RetornoVacioRemolque'
  | 'IntercambioPatioFronterizo';

export type TransferCrossingStatus =
  | 'Programado'
  | 'EnTransitoPuente'
  | 'EnInspeccionAduanal'
  | 'CruzoCompletado'
  | 'CruceEnFalso'
  | 'Cancelado';

export type SatCustomsInspectionResult =
  | 'NoAplica'
  | 'PendienteModulacion'
  | 'VerdeDesaduanamientoLibre'
  | 'RojoReconocimientoAduanero';

export type CbpInspectionStatus =
  | 'NoAplica'
  | 'PendienteInspeccion'
  | 'ClearedDirect'
  | 'SecondaryNonIntrusiveScan'
  | 'SecondaryAgricultureUsda'
  | 'IntensiveExamStation';

export type ManeuverServiceType =
  | 'CruceTransferOrdinario'
  | 'CruceTransferPeligrosoHazMat'
  | 'CruceTransferReefer'
  | 'ManiobraRampaAduanal'
  | 'DesengancheEngancheDropHook'
  | 'MovimientoEnFalsoDryRun'
  | 'EsperaPuenteDemoraHora'
  | 'BasculeoPuente'
  | 'CrossDockTransbordoPatio';

export type ManeuverVoucherStatus =
  | 'EmitidoPendiente'
  | 'Autorizado'
  | 'ConciliadoFactura'
  | 'Cancelado';

export type VoucherReconciliationStatus =
  | 'ConciliadoConforme'
  | 'DiferenciaRetenida'
  | 'EnviadoCxPParaPago'
  | 'Rechazado';

export interface InternationalDispatchSummaryDto {
  totalActiveCrossings: number;
  pendingCustomsInspectionCount: number;
  completedTodayCount: number;
  dryRunsCount: number;
  pendingVouchersCount: number;
  totalVouchersAmountMonth: number;
  pendingReconciliationsCount: number;
}

export interface TransferCustomsCrossingDto {
  id: number;
  companyId: number;
  folio: string;
  assignmentOrderId?: number | null;
  customerId?: number | null;
  customerName?: string | null;
  isCompanyOwnedVehicle: boolean;
  tractorUnitId?: number | null;
  tractorUnitCode?: string | null;
  trailer1Id?: number | null;
  trailer1Code?: string | null;
  trailer2Id?: number | null;
  trailer2Code?: string | null;
  transferDriverId?: number | null;
  transferDriverFullName?: string | null;
  driverGafeteUnico?: string | null;
  driverFastCardId?: string | null;
  thirdPartyCarrierId?: number | null;
  thirdPartyCarrierName?: string | null;
  crossingType: TransferCrossingType;
  crossingTypeName: string;
  customsBridgeName: string;
  customsPortCode?: string | null;
  originLocation?: string | null;
  destinationLocation?: string | null;
  dodaQrBarcode?: string | null;
  mexicanCustomsPedimentoNumber?: string | null;
  usCustomsEntryNumber?: string | null;
  securitySealNumber?: string | null;
  crossingCost: number;
  currency: string;
  scheduledCrossingDateUtc: string;
  actualDepartureUtc?: string | null;
  actualBridgeCrossingUtc?: string | null;
  actualDeliveryUtc?: string | null;
  status: TransferCrossingStatus;
  statusName: string;
  isDryRunMovement: boolean;
  dryRunReason?: string | null;
  satInspectionResult: SatCustomsInspectionResult;
  satInspectionResultName: string;
  cbpInspectionStatus: CbpInspectionStatus;
  cbpInspectionStatusName: string;
  notes?: string | null;
  digitalSignatureHash?: string | null;
  createdAtUtc: string;
  checkpoints: TransferCustomsCrossingCheckpointDto[];
}

export interface CreateTransferCrossingDto {
  companyId: number;
  assignmentOrderId?: number | null;
  customerId?: number | null;
  customerName?: string | null;
  isCompanyOwnedVehicle: boolean;
  tractorUnitId?: number | null;
  tractorUnitCode?: string | null;
  trailer1Id?: number | null;
  trailer1Code?: string | null;
  trailer2Id?: number | null;
  trailer2Code?: string | null;
  transferDriverId?: number | null;
  transferDriverFullName?: string | null;
  driverGafeteUnico?: string | null;
  driverFastCardId?: string | null;
  thirdPartyCarrierId?: number | null;
  thirdPartyCarrierName?: string | null;
  crossingType: TransferCrossingType;
  customsBridgeName: string;
  customsPortCode?: string | null;
  originLocation?: string | null;
  destinationLocation?: string | null;
  dodaQrBarcode?: string | null;
  mexicanCustomsPedimentoNumber?: string | null;
  usCustomsEntryNumber?: string | null;
  securitySealNumber?: string | null;
  crossingCost: number;
  currency: string;
  scheduledCrossingDateUtc: string;
  notes?: string | null;
}

export interface UpdateTransferCrossingStatusDto {
  id: number;
  newStatus: TransferCrossingStatus;
  satResult: SatCustomsInspectionResult;
  cbpStatus: CbpInspectionStatus;
  isDryRun: boolean;
  dryRunReason?: string | null;
  checkpointStage?: string | null;
  locationName?: string | null;
  bridgeWaitTimeMinutes: number;
  observations?: string | null;
  reportedByUser: string;
}
