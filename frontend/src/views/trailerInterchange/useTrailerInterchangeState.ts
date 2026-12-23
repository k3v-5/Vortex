import { useState, useEffect } from 'react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import {
  TrailerInterchangeSummaryDto,
  TrailerInterchangeRecordDto,
  CreateTrailerInterchangeDto,
  CloseTrailerInterchangeDto,
  TrailerDamageRecordDto,
  AddTrailerDamageDto,
  TrailerLineOwnerDto,
  CreateTrailerLineOwnerDto,
  ForeignTrailerYardMovementDto,
  RegisterYardMovementDto,
  TrailerDemurrageResultDto,
  InterchangeAuthorizedTractorDto,
  RegisterAuthorizedTractorDto,
  TrailerAvailabilityDto
} from '../../types/modular-engine';

export type TrailerInterchangeTab = 'interchanges' | 'damages' | 'yard' | 'lines' | 'tractors';

export interface TrailerInterchangeState {
  activeTab: TrailerInterchangeTab;
  setActiveTab: (tab: TrailerInterchangeTab) => void;
  selectedCompanyId: number;
  setSelectedCompanyId: (id: number) => void;
  loading: boolean;
  setLoading: (l: boolean) => void;
  searchTerm: string;
  setSearchTerm: (s: string) => void;
  typeFilter: string;
  setTypeFilter: (t: string) => void;
  error: string | null;
  setError: (e: string | null) => void;
  successMsg: string | null;
  setSuccessMsg: (s: string | null) => void;

  summary: TrailerInterchangeSummaryDto | null;
  setSummary: (s: TrailerInterchangeSummaryDto | null) => void;
  interchanges: TrailerInterchangeRecordDto[];
  setInterchanges: React.Dispatch<React.SetStateAction<TrailerInterchangeRecordDto[]>>;
  damages: TrailerDamageRecordDto[];
  setDamages: React.Dispatch<React.SetStateAction<TrailerDamageRecordDto[]>>;
  yardMovements: ForeignTrailerYardMovementDto[];
  setYardMovements: React.Dispatch<React.SetStateAction<ForeignTrailerYardMovementDto[]>>;
  trailerLines: TrailerLineOwnerDto[];
  setTrailerLines: React.Dispatch<React.SetStateAction<TrailerLineOwnerDto[]>>;
  tractors: InterchangeAuthorizedTractorDto[];
  setTractors: React.Dispatch<React.SetStateAction<InterchangeAuthorizedTractorDto[]>>;
  availability: TrailerAvailabilityDto[];
  setAvailability: React.Dispatch<React.SetStateAction<TrailerAvailabilityDto[]>>;

  showInterchangeModal: boolean;
  setShowInterchangeModal: (b: boolean) => void;
  showDamageModal: boolean;
  setShowDamageModal: (b: boolean) => void;
  showCloseModal: boolean;
  setShowCloseModal: (b: boolean) => void;
  showMovementModal: boolean;
  setShowMovementModal: (b: boolean) => void;
  showDemurrageModal: boolean;
  setShowDemurrageModal: (b: boolean) => void;
  showLineModal: boolean;
  setShowLineModal: (b: boolean) => void;
  showTractorModal: boolean;
  setShowTractorModal: (b: boolean) => void;
  selectedInterchangeDetail: TrailerInterchangeRecordDto | null;
  setSelectedInterchangeDetail: (d: TrailerInterchangeRecordDto | null) => void;

  selectedMovementForDemurrage: ForeignTrailerYardMovementDto | null;
  setSelectedMovementForDemurrage: (m: ForeignTrailerYardMovementDto | null) => void;
  demurrageResult: TrailerDemurrageResultDto | null;
  setDemurrageResult: (r: TrailerDemurrageResultDto | null) => void;

  interchangeForm: CreateTrailerInterchangeDto;
  setInterchangeForm: React.Dispatch<React.SetStateAction<CreateTrailerInterchangeDto>>;
  damageForm: AddTrailerDamageDto;
  setDamageForm: React.Dispatch<React.SetStateAction<AddTrailerDamageDto>>;
  closeForm: CloseTrailerInterchangeDto;
  setCloseForm: React.Dispatch<React.SetStateAction<CloseTrailerInterchangeDto>>;
  movementForm: RegisterYardMovementDto;
  setMovementForm: React.Dispatch<React.SetStateAction<RegisterYardMovementDto>>;
  lineForm: CreateTrailerLineOwnerDto;
  setLineForm: React.Dispatch<React.SetStateAction<CreateTrailerLineOwnerDto>>;
  tractorForm: RegisterAuthorizedTractorDto;
  setTractorForm: React.Dispatch<React.SetStateAction<RegisterAuthorizedTractorDto>>;
}

export function useTrailerInterchangeState(initialCompanyId: number = getActiveCompanyId()): TrailerInterchangeState {
  const [activeTab, setActiveTab] = useState<TrailerInterchangeTab>('interchanges');
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(initialCompanyId);
  const [loading, setLoading] = useState<boolean>(true);
  const [searchTerm, setSearchTerm] = useState<string>('');
  const [typeFilter, setTypeFilter] = useState<string>('');
  const [error, setError] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);

  const [summary, setSummary] = useState<TrailerInterchangeSummaryDto | null>(null);
  const [interchanges, setInterchanges] = useState<TrailerInterchangeRecordDto[]>([]);
  const [damages, setDamages] = useState<TrailerDamageRecordDto[]>([]);
  const [yardMovements, setYardMovements] = useState<ForeignTrailerYardMovementDto[]>([]);
  const [trailerLines, setTrailerLines] = useState<TrailerLineOwnerDto[]>([]);
  const [tractors, setTractors] = useState<InterchangeAuthorizedTractorDto[]>([]);
  const [availability, setAvailability] = useState<TrailerAvailabilityDto[]>([]);

  const [showInterchangeModal, setShowInterchangeModal] = useState<boolean>(false);
  const [showDamageModal, setShowDamageModal] = useState<boolean>(false);
  const [showCloseModal, setShowCloseModal] = useState<boolean>(false);
  const [showMovementModal, setShowMovementModal] = useState<boolean>(false);
  const [showDemurrageModal, setShowDemurrageModal] = useState<boolean>(false);
  const [showLineModal, setShowLineModal] = useState<boolean>(false);
  const [showTractorModal, setShowTractorModal] = useState<boolean>(false);
  const [selectedInterchangeDetail, setSelectedInterchangeDetail] = useState<TrailerInterchangeRecordDto | null>(null);

  const [selectedMovementForDemurrage, setSelectedMovementForDemurrage] = useState<ForeignTrailerYardMovementDto | null>(null);
  const [demurrageResult, setDemurrageResult] = useState<TrailerDemurrageResultDto | null>(null);

  const [interchangeForm, setInterchangeForm] = useState<CreateTrailerInterchangeDto>({
    companyId: selectedCompanyId,
    interchangeType: 'ENTRADA_PATIO',
    trailerNumber: '',
    trailerLineOwnerId: 0,
    plateNumber: '',
    plateState: '',
    trailerType: 'CAJA_SECA_53',
    tractorId: undefined,
    tractorEconomicNumber: '',
    driverId: undefined,
    driverFullName: '',
    transferCarrierName: '',
    yardLocationCode: '',
    inspectionBay: '',
    sealNumber1: '',
    sealNumber2: '',
    sealStatus: 'INTACTO',
    inspectorName: '',
    driverSignatureToken: '',
    inspectorSignatureToken: '',
    notes: ''
  });

  const [damageForm, setDamageForm] = useState<AddTrailerDamageDto>({
    companyId: selectedCompanyId,
    trailerInterchangeRecordId: 0,
    damageClassificationId: undefined,
    damageSeverity: 'MODERADO',
    damageLocation: 'COSTADO_DER',
    specificComponent: '',
    responsibleParty: 'LINEA_TRANSFER',
    estimatedRepairCostUsd: 0,
    requiresImmediateRepair: false,
    hasPhotographicEvidence: false,
    photographicEvidenceUrl: '',
    inspectorComments: ''
  });

  const [closeForm, setCloseForm] = useState<CloseTrailerInterchangeDto>({
    companyId: selectedCompanyId,
    interchangeId: 0,
    closedBy: '',
    finalNotes: ''
  });

  const [movementForm, setMovementForm] = useState<RegisterYardMovementDto>({
    companyId: selectedCompanyId,
    trailerNumber: '',
    trailerLineOwnerId: 0,
    movementType: 'CAMBIO_BAHIA',
    sourceYardLocation: 'PATIO_GRAL',
    destinationYardLocation: 'ANDEN_CARGA',
    sourceBayNumber: '',
    destinationBayNumber: '',
    tractorEconomicNumber: '',
    driverFullName: '',
    relatedOrderId: undefined,
    relatedOrderFolio: '',
    observations: ''
  });

  const [lineForm, setLineForm] = useState<CreateTrailerLineOwnerDto>({
    companyId: selectedCompanyId,
    lineCode: '',
    lineName: '',
    scacCode: '',
    country: 'US',
    contactEmail: '',
    contactPhone: '',
    freeDaysAllowed: 5,
    defaultDailyPerDiemUsd: 50
  });

  const [tractorForm, setTractorForm] = useState<RegisterAuthorizedTractorDto>({
    companyId: selectedCompanyId,
    unitEconomicNumber: '',
    vinNumber: '',
    plateNumber: '',
    dotNumber: '',
    mcNumber: '',
    hasCtpatCertification: true,
    hasFastApprovedPermit: true,
    axleCount: 3,
    notes: ''
  });

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
    setInterchangeForm(prev => ({ ...prev, companyId: selectedCompanyId }));
    setDamageForm(prev => ({ ...prev, companyId: selectedCompanyId }));
    setCloseForm(prev => ({ ...prev, companyId: selectedCompanyId }));
    setMovementForm(prev => ({ ...prev, companyId: selectedCompanyId }));
    setLineForm(prev => ({ ...prev, companyId: selectedCompanyId }));
    setTractorForm(prev => ({ ...prev, companyId: selectedCompanyId }));
  }, [selectedCompanyId]);

  return {
    activeTab,
    setActiveTab,
    selectedCompanyId,
    setSelectedCompanyId,
    loading,
    setLoading,
    searchTerm,
    setSearchTerm,
    typeFilter,
    setTypeFilter,
    error,
    setError,
    successMsg,
    setSuccessMsg,
    summary,
    setSummary,
    interchanges,
    setInterchanges,
    damages,
    setDamages,
    yardMovements,
    setYardMovements,
    trailerLines,
    setTrailerLines,
    tractors,
    setTractors,
    availability,
    setAvailability,
    showInterchangeModal,
    setShowInterchangeModal,
    showDamageModal,
    setShowDamageModal,
    showCloseModal,
    setShowCloseModal,
    showMovementModal,
    setShowMovementModal,
    showDemurrageModal,
    setShowDemurrageModal,
    showLineModal,
    setShowLineModal,
    showTractorModal,
    setShowTractorModal,
    selectedInterchangeDetail,
    setSelectedInterchangeDetail,
    selectedMovementForDemurrage,
    setSelectedMovementForDemurrage,
    demurrageResult,
    setDemurrageResult,
    interchangeForm,
    setInterchangeForm,
    damageForm,
    setDamageForm,
    closeForm,
    setCloseForm,
    movementForm,
    setMovementForm,
    lineForm,
    setLineForm,
    tractorForm,
    setTractorForm
  };
}
