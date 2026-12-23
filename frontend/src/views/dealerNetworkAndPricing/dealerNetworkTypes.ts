import {
  DealerNetworkKpisDto,
  AutomotiveDealerDto,
  DealerClientRelationshipDto,
  DealerTransitUnitDto,
  FreightOrderPricingDto,
  CommercialAgreementPricingDto,
  DirectPaymentAgreementDto,
  LogisticsProjectDto,
  DistributionPlacementOrderDto,
  FreightOrderPricingHistoryDto,
} from '../../types/modular-engine';

export type DealerNetworkActiveTab =
  | 'distribuidores'
  | 'relaciones'
  | 'transito'
  | 'precios'
  | 'convenios'
  | 'pagos_proyectos';

export interface DealerNetworkDataState {
  loading: boolean;
  kpis: DealerNetworkKpisDto | null;
  dealers: AutomotiveDealerDto[];
  relationships: DealerClientRelationshipDto[];
  transitUnits: DealerTransitUnitDto[];
  orderPricings: FreightOrderPricingDto[];
  commercialAgreements: CommercialAgreementPricingDto[];
  directPaymentAgreements: DirectPaymentAgreementDto[];
  projects: LogisticsProjectDto[];
  placements: DistributionPlacementOrderDto[];
  pricingHistories: FreightOrderPricingHistoryDto[];
  loadData: () => Promise<void>;
  setPricingHistories: (histories: FreightOrderPricingHistoryDto[]) => void;
}
