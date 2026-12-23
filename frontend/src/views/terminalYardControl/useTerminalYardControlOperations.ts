import { useEffect } from 'react';
import { api } from '../../api/client';
import {
  TerminalYardParkingSpotDto,
  TerminalSpotOccupancyStatus,
  TerminalYardSpottingMovementDto,
  UpdateTerminalParkingSpotStatusRequest,
  TerminalYardOperationExpenseDto,
} from '../../types/modular-engine';
import { useTerminalYardControlState } from './useTerminalYardControlState';

export const useTerminalYardControlOperations = (
  state: ReturnType<typeof useTerminalYardControlState>,
  actorName: string
) => {
  const {
    activeTab,
    selectedFacilityId,
    setSelectedFacilityId,
    facilities,
    setFacilities,
    setParkingSpots,
    setGateEvents,
    setSpottingMovements,
    setExpenses,
    setKpis,
    setLoading,
    setRefreshing,
    setError,
    facilityForm,
    setFacilityForm,
    setShowFacilityModal,
    spotForm,
    setSpotForm,
    setShowSpotModal,
    parkingSpots,
    gateForm,
    setGateForm,
    setShowGateModal,
    spottingForm,
    setSpottingForm,
    setShowSpottingModal,
    completionForm,
    setShowCompleteModal,
    setSelectedMovementForCompletion,
    expenseForm,
    setExpenseForm,
    setShowExpenseModal,
    selectedMovementForCompletion
  } = state;

  const loadInitialData = async () => {
    try {
      setError(null);
      setLoading(true);
      const [kpisRes, facRes] = await Promise.all([
        api.terminalYard.getKpis(selectedFacilityId),
        api.terminalYard.getFacilities()
      ]);
      setKpis(kpisRes);
      setFacilities(facRes);
      if (facRes.length > 0 && selectedFacilityId === undefined) {
        setSelectedFacilityId(facRes[0].id);
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos de patios y terminales');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadInitialData();
  }, []);

  const loadTabData = async () => {
    if (!selectedFacilityId && facilities.length > 0) return;
    const facId = selectedFacilityId ?? (facilities[0]?.id || 1);

    try {
      setError(null);
      setRefreshing(true);
      if (activeTab === 'facilities') {
        const facRes = await api.terminalYard.getFacilities();
        setFacilities(facRes);
      } else if (activeTab === 'spots') {
        const spotsRes = await api.terminalYard.getSpots(facId);
        setParkingSpots(spotsRes);
      } else if (activeTab === 'gate') {
        const gateRes = await api.terminalYard.getGateEvents(facId);
        setGateEvents(gateRes);
      } else if (activeTab === 'spotting') {
        const movesRes = await api.terminalYard.getSpottingMovements(facId);
        setSpottingMovements(movesRes);
      } else if (activeTab === 'expenses') {
        const movesRes = await api.terminalYard.getSpottingMovements(facId);
        setSpottingMovements(movesRes);
        const allExp: TerminalYardOperationExpenseDto[] = [];
        movesRes.forEach(m => {
          if (m.operationExpenses && m.operationExpenses.length > 0) {
            allExp.push(...m.operationExpenses);
          }
        });
        setExpenses(allExp);
      }
      const kpiRes = await api.terminalYard.getKpis(selectedFacilityId);
      setKpis(kpiRes);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al sincronizar datos de la pestaña');
    } finally {
      setRefreshing(false);
    }
  };

  useEffect(() => {
    loadTabData();
  }, [activeTab, selectedFacilityId]);

  const handleCreateFacility = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      setLoading(true);
      const res = await api.terminalYard.createFacility(facilityForm);
      setShowFacilityModal(false);
      setFacilityForm({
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
      await loadInitialData();
      setSelectedFacilityId(res.id);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al crear patio/terminal');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateSpot = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      setLoading(true);
      const facId = selectedFacilityId ?? (facilities[0]?.id || 1);
      await api.terminalYard.createSpot({ ...spotForm, yardFacilityId: facId });
      setShowSpotModal(false);
      setSpotForm({
        yardFacilityId: facId,
        spotNumber: parkingSpots.length + 1,
        spotName: `C-${(parkingSpots.length + 1).toString().padStart(2, '0')}`,
        blockZone: 'ZONA-A',
        spotType: 'GeneralParking'
      });
      await loadTabData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al crear cajón de estacionamiento');
    } finally {
      setLoading(false);
    }
  };

  const handleSpotStatusToggle = async (spot: TerminalYardParkingSpotDto, nextStatus: TerminalSpotOccupancyStatus) => {
    try {
      setError(null);
      setLoading(true);
      const req: UpdateTerminalParkingSpotStatusRequest = {
        spotId: spot.id,
        status: nextStatus,
        occupyingUnitNumber: nextStatus === 'Available' ? null : spot.occupyingUnitNumber,
        occupyingVinOrSerial: nextStatus === 'Available' ? null : spot.occupyingVinOrSerial,
        occupyingTrailerNumber: nextStatus === 'Available' ? null : spot.occupyingTrailerNumber,
        movementFolio: nextStatus === 'Available' ? null : spot.lastMovementFolio
      };
      await api.terminalYard.updateSpotStatus(req);
      await loadTabData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al actualizar estatus de cajón');
    } finally {
      setLoading(false);
    }
  };

  const handleRegisterGateAccess = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      setLoading(true);
      const facId = selectedFacilityId ?? (facilities[0]?.id || 1);
      await api.terminalYard.registerGateAccess({ ...gateForm, yardFacilityId: facId });
      setShowGateModal(false);
      setGateForm({
        yardFacilityId: facId,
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
      await loadTabData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al registrar acceso de caseta');
    } finally {
      setLoading(false);
    }
  };

  const handleChecklistToggle = (index: number) => {
    setGateForm(prev => {
      const updated = [...(prev.checklistItems || [])];
      updated[index] = {
        ...updated[index],
        isCompliant: !updated[index].isCompliant
      };
      return { ...prev, checklistItems: updated };
    });
  };

  const handleCreateSpotting = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      setLoading(true);
      const facId = selectedFacilityId ?? (facilities[0]?.id || 1);
      await api.terminalYard.createSpottingMovement({ ...spottingForm, yardFacilityId: facId });
      setShowSpottingModal(false);
      setSpottingForm({
        yardFacilityId: facId,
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
      await loadTabData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al crear maniobra de spotting');
    } finally {
      setLoading(false);
    }
  };

  const handleStartSpotting = async (move: TerminalYardSpottingMovementDto) => {
    try {
      setError(null);
      setLoading(true);
      await api.terminalYard.startSpottingMovement(move.id, 0);
      await loadTabData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al iniciar maniobra');
    } finally {
      setLoading(false);
    }
  };

  const handleCompleteSpotting = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedMovementForCompletion) return;
    try {
      setError(null);
      setLoading(true);
      await api.terminalYard.completeSpottingMovement(completionForm);
      setShowCompleteModal(false);
      setSelectedMovementForCompletion(null);
      await loadTabData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al concluir maniobra');
    } finally {
      setLoading(false);
    }
  };

  const handleRegisterExpense = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      setLoading(true);
      await api.terminalYard.registerExpense(expenseForm);
      setShowExpenseModal(false);
      setExpenseForm({
        yardSpottingMovementId: 0,
        expenseType: 'COMBUSTIBLE_MULA',
        amount: 0,
        currency: 'MXN',
        authorizedBy: actorName || 'Supervisión de Patio',
        receiptOrTicketNumber: '',
        expenseDescription: ''
      });
      await loadTabData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al registrar gasto operativo');
    } finally {
      setLoading(false);
    }
  };

  return {
    loadInitialData,
    loadTabData,
    handleCreateFacility,
    handleCreateSpot,
    handleSpotStatusToggle,
    handleRegisterGateAccess,
    handleChecklistToggle,
    handleCreateSpotting,
    handleStartSpotting,
    handleCompleteSpotting,
    handleRegisterExpense
  };
};
