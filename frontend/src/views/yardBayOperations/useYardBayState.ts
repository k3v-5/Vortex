import { useState, useMemo } from 'react';
import { Layers, ArrowRightLeft, ShieldCheck, Warehouse, DollarSign } from 'lucide-react';
import type {
  YardBayTerminalDto,
  CreateYardBayTerminalDto,
  YardBaySlotDto,
  CreateYardBaySlotDto,
  AssignSlotOccupantDto,
  YardGateAccessDto,
  CreateYardGateAccessDto,
  YardMovementOrderDto,
  CreateYardMovementOrderDto,
  StartYardMovementOrderDto,
  CompleteYardMovementOrderDto,
  YardManeuverRateDto,
  CreateYardManeuverRateDto,
  YardOperationsDashboardSummaryDto,
} from '../../types/modular-engine';

export function useYardBayState() {
  const [activeTab, setActiveTab] = useState<string>('slots');
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  const [terminals, setTerminals] = useState<YardBayTerminalDto[]>([]);
  const [selectedTerminalId, setSelectedTerminalId] = useState<number | null>(null);
  const [summary, setSummary] = useState<YardOperationsDashboardSummaryDto | null>(null);

  // Slots State
  const [slots, setSlots] = useState<YardBaySlotDto[]>([]);
  const [slotTypeFilter, setSlotTypeFilter] = useState<string>('');
  const [slotOccupancyFilter, setSlotOccupancyFilter] = useState<string>('');
  const [slotSearch, setSlotSearch] = useState<string>('');
  const [showCreateSlotModal, setShowCreateSlotModal] = useState<boolean>(false);
  const [slotForm, setSlotForm] = useState<CreateYardBaySlotDto>({
    yardLocationId: 0,
    slotNumber: '',
    blockZone: 'ZONA_A',
    slotType: 'RAMPA_CARGA',
    notes: '',
  });

  const [showAssignModal, setShowAssignModal] = useState<boolean>(false);
  const [assigningSlot, setAssigningSlot] = useState<YardBaySlotDto | null>(null);
  const [assignForm, setAssignForm] = useState<AssignSlotOccupantDto>({
    currentUnitEconomicNumber: '',
    currentTrailerEconomicNumber: '',
    currentVinOrContainer: '',
    notes: '',
  });

  // Movements State
  const [movements, setMovements] = useState<YardMovementOrderDto[]>([]);
  const [movementStatusFilter, setMovementStatusFilter] = useState<string>('');
  const [movementSearch, setMovementSearch] = useState<string>('');
  const [showCreateMovementModal, setShowCreateMovementModal] = useState<boolean>(false);
  const [movementForm, setMovementForm] = useState<CreateYardMovementOrderDto>({
    yardLocationId: 0,
    unitOrTrailerIdentifier: '',
    containerOrBooking: '',
    originSlotId: undefined,
    originSlotCode: '',
    destinationSlotId: undefined,
    destinationSlotCode: '',
    movementReason: '',
    yardMuleEconomicNumber: '',
    yardOperatorFullName: '',
    notes: '',
  });
  const [startMovementId, setStartMovementId] = useState<number | null>(null);
  const [startForm, setStartForm] = useState<StartYardMovementOrderDto>({
    yardMuleEconomicNumber: '',
    yardOperatorFullName: '',
    notes: '',
  });
  const [completeMovementId, setCompleteMovementId] = useState<number | null>(null);
  const [completeForm, setCompleteForm] = useState<CompleteYardMovementOrderDto>({
    cycleDurationMinutes: 15,
    notes: '',
  });

  // Gate State
  const [gateAccesses, setGateAccesses] = useState<YardGateAccessDto[]>([]);
  const [gateTypeFilter, setGateTypeFilter] = useState<string>('');
  const [gateSearch, setGateSearch] = useState<string>('');
  const [showCreateGateModal, setShowCreateGateModal] = useState<boolean>(false);
  const [gateForm, setGateForm] = useState<CreateYardGateAccessDto>({
    yardLocationId: 0,
    accessType: 'ENTRADA',
    unitEconomicNumber: '',
    trailer1EconomicNumber: '',
    trailer2EconomicNumber: '',
    dollyEconomicNumber: '',
    driverFullName: '',
    driverLicenseNumber: '',
    odometerKm: 0,
    fuelLevelPercentage: 0,
    securitySealNumber: '',
    inspection17PointsPassed: true,
    inspectionObservations: '',
    visitReason: '',
    notes: '',
  });

  // Terminals State
  const [showCreateTerminalModal, setShowCreateTerminalModal] = useState<boolean>(false);
  const [terminalForm, setTerminalForm] = useState<CreateYardBayTerminalDto>({
    yardCode: '',
    yardName: '',
    address: '',
    city: '',
    state: '',
    totalSlotsCapacity: 0,
    totalRampBaysCapacity: 0,
    yardType: 'CROSSDOCK',
    managerContactName: '',
    contactPhone: '',
    notes: '',
  });

  // Rates State
  const [rates, setRates] = useState<YardManeuverRateDto[]>([]);
  const [showCreateRateModal, setShowCreateRateModal] = useState<boolean>(false);
  const [rateForm, setRateForm] = useState<CreateYardManeuverRateDto>({
    rateCode: '',
    serviceDescription: '',
    baseAmount: 0,
    taxVatPercentage: 0,
    currency: 'MXN',
    isCustomerBillable: false,
    notes: '',
  });

  // Options
  const terminalOptions = useMemo(() => terminals.map((t) => ({
    value: String(t.id),
    label: `${t.yardName} (${t.yardCode})`,
  })), [terminals]);

  const slotTypeOptions = useMemo(() => [
    { value: '', label: 'Todos los tipos' },
    { value: 'RAMPA_CARGA', label: 'Rampa de Carga' },
    { value: 'RAMPA_DESCARGA', label: 'Rampa de Descarga' },
    { value: 'CAJON_ESPERA', label: 'Cajón de Espera' },
    { value: 'BAHIA_TALLER', label: 'Bahía de Taller' },
    { value: 'BAHIA_LAVADO', label: 'Bahía de Lavado' },
  ], []);

  const slotOccupancyOptions = useMemo(() => [
    { value: '', label: 'Todos los estatus' },
    { value: 'DISPONIBLE', label: 'Disponible' },
    { value: 'OCUPADO', label: 'Ocupado' },
    { value: 'RESERVADO', label: 'Reservado' },
    { value: 'EN_MANTENIMIENTO', label: 'En Mantenimiento' },
  ], []);

  const movementStatusOptions = useMemo(() => [
    { value: '', label: 'Todos los estatus' },
    { value: 'PROGRAMADO', label: 'Programado' },
    { value: 'EN_CURSO', label: 'En Curso' },
    { value: 'COMPLETADO', label: 'Completado' },
    { value: 'CANCELADO', label: 'Cancelado' },
  ], []);

  const gateTypeOptions = useMemo(() => [
    { value: '', label: 'Entradas y Salidas' },
    { value: 'ENTRADA', label: 'Solo Entradas (Check-in)' },
    { value: 'SALIDA', label: 'Solo Salidas (Check-out)' },
  ], []);

  const movementReasonOptions = useMemo(() => [
    { value: 'POSICIONAR_RAMPA', label: 'Posicionar en Rampa' },
    { value: 'RETIRO_RAMPA', label: 'Retiro de Rampa' },
    { value: 'ENVIO_TALLER', label: 'Envío a Taller' },
    { value: 'ENVIO_LAVADO', label: 'Envío a Lavado' },
    { value: 'REORDENAMIENTO', label: 'Reordenamiento Interno' },
  ], []);

  const visitReasonOptions = useMemo(() => [
    { value: 'CARGA_GENERAL', label: 'Carga General' },
    { value: 'DESCARGA_CRUCEDOCK', label: 'Descarga Crossdock' },
    { value: 'MANTENIMIENTO', label: 'Mantenimiento / Taller' },
    { value: 'RESGUARDO_ESPERA', label: 'Resguardo / Espera' },
  ], []);

  const yardTypeOptions = useMemo(() => [
    { value: 'CROSSDOCK', label: 'Crossdock' },
    { value: 'TERMINAL_FRONTERIZA', label: 'Terminal Fronteriza Seguridad' },
    { value: 'DEPOSITO_CONTENEDORES', label: 'Depósito Contenedores' },
    { value: 'PENSION', label: 'Pensión y Resguardo' },
  ], []);

  const tabItems = useMemo(() => [
    { id: 'slots', label: `Bahías & Rampas de Andén (${slots.length})`, icon: Layers },
    { id: 'movements', label: `Despacho de Maniobras (${movements.length})`, icon: ArrowRightLeft },
    { id: 'gate', label: `Caseta & Control de Accesos (${gateAccesses.length})`, icon: ShieldCheck },
    { id: 'terminals', label: `Patios & Terminales (${terminals.length})`, icon: Warehouse },
    { id: 'rates', label: `Tarifario de Maniobras (${rates.length})`, icon: DollarSign },
  ], [slots.length, movements.length, gateAccesses.length, terminals.length, rates.length]);

  return {
    activeTab, setActiveTab,
    loading, setLoading,
    error, setError,
    successMessage, setSuccessMessage,
    terminals, setTerminals,
    selectedTerminalId, setSelectedTerminalId,
    summary, setSummary,
    slots, setSlots,
    slotTypeFilter, setSlotTypeFilter,
    slotOccupancyFilter, setSlotOccupancyFilter,
    slotSearch, setSlotSearch,
    showCreateSlotModal, setShowCreateSlotModal,
    slotForm, setSlotForm,
    showAssignModal, setShowAssignModal,
    assigningSlot, setAssigningSlot,
    assignForm, setAssignForm,
    movements, setMovements,
    movementStatusFilter, setMovementStatusFilter,
    movementSearch, setMovementSearch,
    showCreateMovementModal, setShowCreateMovementModal,
    movementForm, setMovementForm,
    startMovementId, setStartMovementId,
    startForm, setStartForm,
    completeMovementId, setCompleteMovementId,
    completeForm, setCompleteForm,
    gateAccesses, setGateAccesses,
    gateTypeFilter, setGateTypeFilter,
    gateSearch, setGateSearch,
    showCreateGateModal, setShowCreateGateModal,
    gateForm, setGateForm,
    showCreateTerminalModal, setShowCreateTerminalModal,
    terminalForm, setTerminalForm,
    rates, setRates,
    showCreateRateModal, setShowCreateRateModal,
    rateForm, setRateForm,
    terminalOptions,
    slotTypeOptions,
    slotOccupancyOptions,
    movementStatusOptions,
    gateTypeOptions,
    movementReasonOptions,
    visitReasonOptions,
    yardTypeOptions,
    tabItems,
  };
}
