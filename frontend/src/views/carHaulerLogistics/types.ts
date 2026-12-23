import {
  CreateCarHaulerCarrierRequest,
  CreateVehicleVinMasterRequest
} from '../../types/modular-engine';

export type CarHaulerLogisticsTab = 'stowage' | 'vins' | 'damages' | 'manifests' | 'billing' | 'browsers';

export interface CarHaulerLogisticsViewProps {
  companyId?: number;
}

export type CarrierFormState = Partial<CreateCarHaulerCarrierRequest>;

export type VinFormState = Partial<CreateVehicleVinMasterRequest>;

export interface StowFormState {
  vinId: number;
  rampAngle: number;
  straps: number;
}

export interface DamageFormState {
  vinId: number;
  pe: string;
  td: string;
  sd: string;
  ld: string;
  inspectionType: string;
  origin: string;
  repairCost: number;
  inHouseFloorRepair: boolean;
  driverLiability: boolean;
  observations: string;
}

export interface ChangeDealerState {
  dealershipId: number;
  dealershipCode: string;
  dealershipName: string;
  dealershipAddress: string;
  dealershipCity: string;
  dealershipState: string;
  reason: string;
}
