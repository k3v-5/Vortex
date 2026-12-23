// Vortex ERP - Modular Engine Types Part 53
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { CbpInspectionStatus, ManeuverServiceType, ManeuverVoucherStatus, SatCustomsInspectionResult, VoucherReconciliationStatus } from './engineTypesPart052';

export interface TransferCustomsCrossingCheckpointDto {
  id: number;
  companyId: number;
  transferCrossingId: number;
  checkpointStage: string;
  timestampUtc: string;
  locationName?: string | null;
  latitude?: number | null;
  longitude?: number | null;
  bridgeWaitTimeMinutes: number;
  satResult: SatCustomsInspectionResult;
  satResultName: string;
  cbpResult: CbpInspectionStatus;
  cbpResultName: string;
  observations?: string | null;
  reportedByUser: string;
  createdAtUtc: string;
}

export interface AddTransferCheckpointDto {
  transferCrossingId: number;
  checkpointStage: string;
  locationName?: string | null;
  latitude?: number | null;
  longitude?: number | null;
  bridgeWaitTimeMinutes: number;
  satResult: SatCustomsInspectionResult;
  cbpResult: CbpInspectionStatus;
  observations?: string | null;
  reportedByUser: string;
}

export interface BridgeCrossingTariffDto {
  id: number;
  companyId: number;
  thirdPartyCarrierId?: number | null;
  thirdPartyCarrierName?: string | null;
  customsBridgeName: string;
  serviceType: ManeuverServiceType;
  serviceTypeName: string;
  baseAmount: number;
  vatPercentage: number;
  vatAmount: number;
  vatRetentionPercentage: number;
  vatRetentionAmount: number;
  totalAmount: number;
  currency: string;
  billableToCustomer: boolean;
  isActive: boolean;
  notes?: string | null;
}

export interface CreateBridgeCrossingTariffDto {
  companyId: number;
  thirdPartyCarrierId?: number | null;
  thirdPartyCarrierName?: string | null;
  customsBridgeName: string;
  serviceType: ManeuverServiceType;
  baseAmount: number;
  vatPercentage: number;
  vatRetentionPercentage: number;
  currency: string;
  billableToCustomer: boolean;
  notes?: string | null;
}

export interface CustomsManeuverVoucherDto {
  id: number;
  companyId: number;
  folio: string;
  providerId?: number | null;
  providerName?: string | null;
  assignmentOrderId?: number | null;
  transferCrossingId?: number | null;
  tractorUnitId?: number | null;
  tractorUnitCode?: string | null;
  operatorId?: number | null;
  operatorFullName?: string | null;
  serviceType: ManeuverServiceType;
  serviceTypeName: string;
  issueDateUtc: string;
  subtotal: number;
  vatPercentage: number;
  vatAmount: number;
  vatRetentionPercentage: number;
  vatRetentionAmount: number;
  totalAmount: number;
  currency: string;
  status: ManeuverVoucherStatus;
  statusName: string;
  authorizedBy?: string | null;
  authorizedAtUtc?: string | null;
  cancellationReason?: string | null;
  cancelledBy?: string | null;
  cancelledAtUtc?: string | null;
  qrCodePayload: string;
  digitalSignatureHash?: string | null;
  notes?: string | null;
  createdAtUtc: string;
}

export interface CreateCustomsManeuverVoucherDto {
  companyId: number;
  providerId?: number | null;
  providerName?: string | null;
  assignmentOrderId?: number | null;
  transferCrossingId?: number | null;
  tractorUnitId?: number | null;
  tractorUnitCode?: string | null;
  operatorId?: number | null;
  operatorFullName?: string | null;
  serviceType: ManeuverServiceType;
  issueDateUtc: string;
  subtotal: number;
  vatPercentage: number;
  vatRetentionPercentage: number;
  currency: string;
  notes?: string | null;
  issuedByUser: string;
}

export interface AuthorizeManeuverVoucherDto {
  voucherId: number;
  authorizedBy: string;
}

export interface CancelManeuverVoucherDto {
  voucherId: number;
  reason: string;
  cancelledBy: string;
}

export interface ManeuverVoucherReconciliationDto {
  id: number;
  companyId: number;
  folio: string;
  providerId: number;
  providerName: string;
  providerRfc?: string | null;
  invoiceUuid: string;
  invoiceFolio?: string | null;
  invoiceDateUtc: string;
  invoiceTotalAmount: number;
  maneuverVoucherId: number;
  maneuverVoucherFolio: string;
  voucherTotalAmount: number;
  discrepancyAmount: number;
  status: VoucherReconciliationStatus;
  statusName: string;
  reconciliationDateUtc: string;
  reconciledBy: string;
  cxpPaymentReference?: string | null;
  notes?: string | null;
  digitalSignatureHash?: string | null;
  createdAtUtc: string;
}

export interface CreateManeuverVoucherReconciliationDto {
  companyId: number;
  providerId: number;
  providerName: string;
  providerRfc?: string | null;
  invoiceUuid: string;
  invoiceFolio?: string | null;
  invoiceDateUtc: string;
  invoiceTotalAmount: number;
  maneuverVoucherId: number;
  reconciledBy: string;
  cxpPaymentReference?: string | null;
  notes?: string | null;
}

export type FreightOrderStatus =
  | 'Borrador'
  | 'ConfirmadoPendienteAsignar'
  | 'AsignadoEnDespacho'
  | 'EnTransito'
  | 'EntregadoPendienteFacturar'
  | 'Facturado'
  | 'Cancelado';

export type FreightCargoType =
  | 'GeneralSeca'
  | 'RefrigeradaPerecedera'
  | 'PeligrosaHazMat'
  | 'ContenedorMaritimo'
  | 'GranelAgricolaOIndustrial'
  | 'AutomotrizPartes';

export type FreightOrderPackagingType =
  | 'TarimaPallet'
  | 'CajaCarton'
  | 'TamboBarril'
  | 'SacoBolsa'
  | 'ContenedorIbc'
  | 'AtadoFardo'
  | 'GranelSinEmbalaje';
