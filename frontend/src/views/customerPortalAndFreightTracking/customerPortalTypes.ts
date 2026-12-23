import {
  CustomerPortalKpisDto,
  FreightShipmentTrackingDto,
  DeliveryProofEvidenceDto,
  SuatSecurityAlertDto,
  CustomerPortalAccountDto,
  GpsAssetPositionDto,
} from '../../types/modular-engine';

export interface CustomerPortalDataState {
  selectedCompanyId: number;
  handleCompanyChange: (id: number) => void;
  activeTab: string;
  setActiveTab: (tab: string) => void;
  kpis: CustomerPortalKpisDto;
  shipments: FreightShipmentTrackingDto[];
  recentPositions: GpsAssetPositionDto[];
  evidences: DeliveryProofEvidenceDto[];
  alerts: SuatSecurityAlertDto[];
  portalAccounts: CustomerPortalAccountDto[];
  error: string | null;
  setError: (error: string | null) => void;
  fetchKpis: () => Promise<void>;
  loadData: () => Promise<void>;
}

export interface CustomerPortalOperations {
  selectedCompanyId: number;
  isSubmitting: boolean;
  modalError: string | null;
  clearModalError: () => void;
  isShipmentModalOpen: boolean;
  setIsShipmentModalOpen: (open: boolean) => void;
  isGpsModalOpen: boolean;
  setIsGpsModalOpen: (open: boolean) => void;
  isCheckpointModalOpen: boolean;
  setIsCheckpointModalOpen: (open: boolean) => void;
  isEvidenceModalOpen: boolean;
  setIsEvidenceModalOpen: (open: boolean) => void;
  isAccountModalOpen: boolean;
  setIsAccountModalOpen: (open: boolean) => void;
  isResolveAlertModalOpen: boolean;
  setIsResolveAlertModalOpen: (open: boolean) => void;
  selectedAlert: SuatSecurityAlertDto | null;
  setSelectedAlert: (alert: SuatSecurityAlertDto | null) => void;
  shipmentForm: any;
  setShipmentForm: React.Dispatch<React.SetStateAction<any>>;
  gpsForm: any;
  setGpsForm: React.Dispatch<React.SetStateAction<any>>;
  checkpointForm: any;
  setCheckpointForm: React.Dispatch<React.SetStateAction<any>>;
  evidenceForm: any;
  setEvidenceForm: React.Dispatch<React.SetStateAction<any>>;
  evidenceFile: File | null;
  setEvidenceFile: (file: File | null) => void;
  handleEvidenceFileChange: (file: File | null) => Promise<void>;
  accountForm: any;
  setAccountForm: React.Dispatch<React.SetStateAction<any>>;
  resolveForm: any;
  setResolveForm: React.Dispatch<React.SetStateAction<any>>;
  handleCreateShipment: (e: React.FormEvent) => Promise<void>;
  handleRecordGps: (e: React.FormEvent) => Promise<void>;
  handleRecordCheckpoint: (e: React.FormEvent) => Promise<void>;
  handleRegisterEvidence: (e: React.FormEvent) => Promise<void>;
  handleCreateAccount: (e: React.FormEvent) => Promise<void>;
  handleResolveAlert: (e: React.FormEvent) => Promise<void>;
}
