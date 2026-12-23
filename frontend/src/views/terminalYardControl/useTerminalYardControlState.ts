import { useState } from 'react';
import {
  TerminalYardFacilityDto,
  TerminalYardParkingSpotDto,
  TerminalYardGateEventDto,
  TerminalYardSpottingMovementDto,
  TerminalYardOperationExpenseDto,
  TerminalYardSummaryKpisDto,
  CreateTerminalYardFacilityRequest,
  CreateTerminalYardParkingSpotRequest,
  RegisterTerminalGateAccessRequest,
  CreateTerminalSpottingMovementRequest,
  CompleteTerminalSpottingMovementRequest,
  RegisterTerminalOperationExpenseRequest,
} from '../../types/modular-engine';

export type TerminalYardTabType = 'facilities' | 'spots' | 'gate' | 'spotting' | 'expenses';

export const useTerminalYardControlState = (actorName: string) => {
  const [activeTab, setActiveTab] = useState<TerminalYardTabType>('facilities');
  const [loading, setLoading] = useState(false);
  const [refreshing, setRefreshing] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const [kpis, setKpis] = useState<TerminalYardSummaryKpisDto | null>(null);
  const [facilities, setFacilities] = useState<TerminalYardFacilityDto[]>([]);
  const [selectedFacilityId, setSelectedFacilityId] = useState<number | undefined>(undefined);

  const [parkingSpots, setParkingSpots] = useState<TerminalYardParkingSpotDto[]>([]);
  const [gateEvents, setGateEvents] = useState<TerminalYardGateEventDto[]>([]);
  const [spottingMovements, setSpottingMovements] = useState<TerminalYardSpottingMovementDto[]>([]);
  const [expenses, setExpenses] = useState<TerminalYardOperationExpenseDto[]>([]);

  const [searchTerm, setSearchTerm] = useState('');
  const [selectedSpotTypeFilter, setSelectedSpotTypeFilter] = useState<string>('ALL');
  const [selectedSpotOccupancyFilter, setSelectedSpotOccupancyFilter] = useState<string>('ALL');
  const [selectedGateTypeFilter, setSelectedGateTypeFilter] = useState<string>('ALL');
  const [selectedMovementStatusFilter, setSelectedMovementStatusFilter] = useState<string>('ALL');

  const [showFacilityModal, setShowFacilityModal] = useState(false);
  const [showSpotModal, setShowSpotModal] = useState(false);
  const [showGateModal, setShowGateModal] = useState(false);
  const [showSpottingModal, setShowSpottingModal] = useState(false);
  const [showCompleteModal, setShowCompleteModal] = useState(false);
  const [showExpenseModal, setShowExpenseModal] = useState(false);
  const [showChecklistDetailModal, setShowChecklistDetailModal] = useState(false);

  const [selectedGateEventForDetail, setSelectedGateEventForDetail] = useState<TerminalYardGateEventDto | null>(null);
  const [selectedMovementForCompletion, setSelectedMovementForCompletion] = useState<TerminalYardSpottingMovementDto | null>(null);

  const [facilityForm, setFacilityForm] = useState<CreateTerminalYardFacilityRequest>({
    code: '',
    name: '',
    locationAddress: '',
    latitude: 0,
    longitude: 0,
    totalSpotsCapacity: 0,
    isGroupingYard: false,
    showInDriverApp: true,
    operatingHours: '',
    managerContact: ''
  });

  const [spotForm, setSpotForm] = useState<CreateTerminalYardParkingSpotRequest>({
    yardFacilityId: 0,
    spotNumber: 1,
    spotName: '',
    blockZone: '',
    spotType: 'GeneralParking'
  });

  const [gateForm, setGateForm] = useState<RegisterTerminalGateAccessRequest>({
    yardFacilityId: 0,
    eventType: 'GateIn',
    tractorUnitNumber: '',
    tractorPlates: '',
    trailerNumber: '',
    containerNumber: '',
    sealNumber: '',
    secondarySealNumber: '',
    driverName: '',
    driverLicense: '',
    carrierName: '',
    dispatchOrderFolio: '',
    customerName: '',
    originOrDestination: '',
    assignedParkingSpotId: undefined,
    observations: '',
    checklistItems: [
      { sectionName: 'DOCUMENTACION', itemName: 'Licencia federal y tarjeta de circulación vigentes', isCompliant: false, severityLevel: 'CRITICAL', inspectorNotes: '', evidencePhotoUrl: null },
      { sectionName: 'FISICO_MECANICA', itemName: 'Presión y estado de neumáticos tractor/remolque', isCompliant: false, severityLevel: 'MAJOR', inspectorNotes: '', evidencePhotoUrl: null },
      { sectionName: 'FRENOS_LUCES', itemName: 'Frenos neumáticos y luces direccionales funcionales', isCompliant: false, severityLevel: 'CRITICAL', inspectorNotes: '', evidencePhotoUrl: null },
      { sectionName: 'SEGURIDAD_SELLOS', itemName: 'Sello de seguridad ISO 17712 intacto', isCompliant: false, severityLevel: 'CRITICAL', inspectorNotes: '', evidencePhotoUrl: null },
      { sectionName: 'CABINA_EQUIPO', itemName: 'Extintor vigente y botiquín reglamentario', isCompliant: false, severityLevel: 'MINOR', inspectorNotes: '', evidencePhotoUrl: null }
    ]
  });

  const [spottingForm, setSpottingForm] = useState<CreateTerminalSpottingMovementRequest>({
    yardFacilityId: 0,
    movementType: 'Repositioning',
    unitOrTrailerIdentifier: '',
    sourceSpotId: undefined,
    targetSpotId: undefined,
    hostlerOperatorId: 0,
    hostlerOperatorName: '',
    spotterTruckUnitNumber: '',
    spottingFeeAmount: 0,
    dispatchOrderFolio: '',
    observations: ''
  });

  const [completionForm, setCompletionForm] = useState<CompleteTerminalSpottingMovementRequest>({
    movementId: 0,
    finalOdometer: undefined,
    observations: ''
  });

  const [expenseForm, setExpenseForm] = useState<RegisterTerminalOperationExpenseRequest>({
    yardSpottingMovementId: 0,
    expenseType: 'COMBUSTIBLE_MULA',
    amount: 0,
    currency: 'MXN',
    authorizedBy: actorName || 'Supervisión de Patio',
    receiptOrTicketNumber: '',
    expenseDescription: ''
  });

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    refreshing,
    setRefreshing,
    error,
    setError,
    kpis,
    setKpis,
    facilities,
    setFacilities,
    selectedFacilityId,
    setSelectedFacilityId,
    parkingSpots,
    setParkingSpots,
    gateEvents,
    setGateEvents,
    spottingMovements,
    setSpottingMovements,
    expenses,
    setExpenses,
    searchTerm,
    setSearchTerm,
    selectedSpotTypeFilter,
    setSelectedSpotTypeFilter,
    selectedSpotOccupancyFilter,
    setSelectedSpotOccupancyFilter,
    selectedGateTypeFilter,
    setSelectedGateTypeFilter,
    selectedMovementStatusFilter,
    setSelectedMovementStatusFilter,
    showFacilityModal,
    setShowFacilityModal,
    showSpotModal,
    setShowSpotModal,
    showGateModal,
    setShowGateModal,
    showSpottingModal,
    setShowSpottingModal,
    showCompleteModal,
    setShowCompleteModal,
    showExpenseModal,
    setShowExpenseModal,
    showChecklistDetailModal,
    setShowChecklistDetailModal,
    selectedGateEventForDetail,
    setSelectedGateEventForDetail,
    selectedMovementForCompletion,
    setSelectedMovementForCompletion,
    facilityForm,
    setFacilityForm,
    spotForm,
    setSpotForm,
    gateForm,
    setGateForm,
    spottingForm,
    setSpottingForm,
    completionForm,
    setCompletionForm,
    expenseForm,
    setExpenseForm
  };
};
