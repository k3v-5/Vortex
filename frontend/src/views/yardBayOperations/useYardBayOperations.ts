import { useCallback, useEffect } from 'react';
import { api } from '../../api/client';
import { vortexConfirm } from '../../components/vortex';
import type { useYardBayState } from './useYardBayState';
import type { YardBaySlotDto } from '../../types/modular-engine';

export function useYardBayOperations(
  companyId: number,
  state: ReturnType<typeof useYardBayState>
) {
  const {
    setLoading, setError, setSuccessMessage,
    setTerminals,
    selectedTerminalId, setSelectedTerminalId,
    setSummary,
    setSlots,
    slotTypeFilter, slotOccupancyFilter,
    movementStatusFilter, setMovements,
    gateTypeFilter, setGateAccesses,
    setRates,
    assigningSlot, setAssigningSlot,
    assignForm, setAssignForm, setShowAssignModal,
    slotForm, setSlotForm, setShowCreateSlotModal,
    movementForm, setMovementForm, setShowCreateMovementModal,
    startMovementId, setStartMovementId, startForm,
    completeMovementId, setCompleteMovementId, completeForm,
    gateForm, setShowCreateGateModal,
    terminalForm, setShowCreateTerminalModal,
    rateForm, setShowCreateRateModal,
  } = state;

  const notifySuccess = useCallback((msg: string) => {
    setSuccessMessage(msg);
    setTimeout(() => setSuccessMessage(null), 4000);
  }, [setSuccessMessage]);

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const terms = await api.getYardBayTerminals({ companyId });
      setTerminals(terms);

      const defaultTerminalId = terms.length > 0 ? (selectedTerminalId ?? terms[0].id) : null;
      if (!selectedTerminalId && defaultTerminalId) {
        setSelectedTerminalId(defaultTerminalId);
      }

      const sum = await api.getYardOperationsDashboardSummary(defaultTerminalId ?? undefined, companyId);
      setSummary(sum);

      if (defaultTerminalId) {
        const slotData = await api.getYardBaySlots({
          yardLocationId: defaultTerminalId,
          companyId,
          slotType: slotTypeFilter || undefined,
          occupancyStatus: slotOccupancyFilter || undefined,
        });
        setSlots(slotData);
      }

      const moveData = await api.getYardMovementOrders({
        yardLocationId: defaultTerminalId ?? undefined,
        companyId,
        status: movementStatusFilter || undefined,
      });
      setMovements(moveData);

      const gateData = await api.getYardGateAccesses({
        yardLocationId: defaultTerminalId ?? undefined,
        companyId,
        accessType: gateTypeFilter || undefined,
      });
      setGateAccesses(gateData);

      const rateData = await api.getYardManeuverRates({ companyId });
      setRates(rateData);
    } catch (err: any) {
      setError(err?.message || 'Error al conectar con los servicios de Operaciones de Patio.');
    } finally {
      setLoading(false);
    }
  }, [companyId, selectedTerminalId, slotTypeFilter, slotOccupancyFilter, movementStatusFilter, gateTypeFilter, setLoading, setError, setTerminals, setSelectedTerminalId, setSummary, setSlots, setMovements, setGateAccesses, setRates]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const handleOpenAssign = useCallback((slot: YardBaySlotDto) => {
    setAssigningSlot(slot);
    setAssignForm({
      currentUnitEconomicNumber: slot.currentUnitEconomicNumber || '',
      currentTrailerEconomicNumber: slot.currentTrailerEconomicNumber || '',
      currentVinOrContainer: slot.currentVinOrContainer || '',
      notes: slot.notes || '',
    });
    setShowAssignModal(true);
  }, [setAssigningSlot, setAssignForm, setShowAssignModal]);

  const handleConfirmAssign = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    if (!assigningSlot) return;
    try {
      await api.assignSlotOccupant(assigningSlot.id, assignForm, companyId);
      notifySuccess(`Bahía / Cajón ${assigningSlot.slotNumber} asignado exitosamente.`);
      setShowAssignModal(false);
      setAssigningSlot(null);
      loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al asignar ocupante a la bahía.');
    }
  }, [assigningSlot, assignForm, companyId, notifySuccess, setShowAssignModal, setAssigningSlot, loadData, setError]);

  const handleReleaseSlot = useCallback(async (slotId: number, slotNumber: string) => {
    if (!(await vortexConfirm(`¿Desea liberar la bahía / cajón ${slotNumber}?`))) return;
    try {
      await api.releaseYardBaySlot(slotId, companyId);
      notifySuccess(`Bahía ${slotNumber} liberada a estatus DISPONIBLE.`);
      loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al liberar la bahía.');
    }
  }, [companyId, notifySuccess, loadData, setError]);

  const handleCreateSlot = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedTerminalId) {
      setError('Seleccione un patio logístico activo.');
      return;
    }
    try {
      await api.createYardBaySlot({ ...slotForm, yardLocationId: selectedTerminalId }, companyId);
      notifySuccess('Bahía / Cajón creado exitosamente.');
      setShowCreateSlotModal(false);
      setSlotForm({
        yardLocationId: selectedTerminalId,
        slotNumber: '',
        blockZone: 'ZONA_A',
        slotType: 'RAMPA_CARGA',
        notes: '',
      });
      loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al crear la bahía/cajón.');
    }
  }, [selectedTerminalId, slotForm, companyId, notifySuccess, setShowCreateSlotModal, setSlotForm, loadData, setError]);

  const handleCreateMovement = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedTerminalId) {
      setError('Seleccione un patio logístico activo.');
      return;
    }
    try {
      await api.createYardMovementOrder({ ...movementForm, yardLocationId: selectedTerminalId }, companyId);
      notifySuccess('Orden de maniobra programada exitosamente.');
      setShowCreateMovementModal(false);
      setMovementForm({
        yardLocationId: selectedTerminalId,
        unitOrTrailerIdentifier: '',
        containerOrBooking: '',
        originSlotId: undefined,
        originSlotCode: 'PATIO_GENERAL',
        destinationSlotId: undefined,
        destinationSlotCode: 'RAMPA-01',
        movementReason: 'POSICIONAR_RAMPA',
        yardMuleEconomicNumber: 'MULA-01',
        yardOperatorFullName: '',
        notes: '',
      });
      loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al programar maniobra.');
    }
  }, [selectedTerminalId, movementForm, companyId, notifySuccess, setShowCreateMovementModal, setMovementForm, loadData, setError]);

  const handleStartMovement = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    if (!startMovementId) return;
    try {
      await api.startYardMovementOrder(startMovementId, startForm, companyId);
      notifySuccess('Maniobra iniciada. Tracto mula en tránsito.');
      setStartMovementId(null);
      loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al iniciar la maniobra.');
    }
  }, [startMovementId, startForm, companyId, notifySuccess, setStartMovementId, loadData, setError]);

  const handleCompleteMovement = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    if (!completeMovementId) return;
    try {
      await api.completeYardMovementOrder(completeMovementId, completeForm, companyId);
      notifySuccess('Maniobra completada. Bahías actualizadas automáticamente.');
      setCompleteMovementId(null);
      loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al finalizar la maniobra.');
    }
  }, [completeMovementId, completeForm, companyId, notifySuccess, setCompleteMovementId, loadData, setError]);

  const handleCancelMovement = useCallback(async (id: number, folio: string) => {
    const reason = prompt(`Ingrese motivo de cancelación para maniobra ${folio}:`);
    if (reason === null) return;
    try {
      await api.cancelYardMovementOrder(id, reason || 'Cancelada por supervisor de patio', companyId);
      notifySuccess(`Maniobra ${folio} cancelada.`);
      loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al cancelar la maniobra.');
    }
  }, [companyId, notifySuccess, loadData, setError]);

  const handleCreateGateAccess = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedTerminalId) {
      setError('Seleccione un patio logístico activo.');
      return;
    }
    try {
      await api.createYardGateAccess({ ...gateForm, yardLocationId: selectedTerminalId }, companyId);
      notifySuccess('Registro de acceso de caseta generado con folio oficial.');
      setShowCreateGateModal(false);
      loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar acceso de caseta.');
    }
  }, [selectedTerminalId, gateForm, companyId, notifySuccess, setShowCreateGateModal, loadData, setError]);

  const handleCreateTerminal = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const created = await api.createYardBayTerminal(terminalForm, companyId);
      notifySuccess(`Patio logístico ${created.yardName} registrado exitosamente.`);
      setShowCreateTerminalModal(false);
      setSelectedTerminalId(created.id);
      loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al crear patio logístico.');
    }
  }, [terminalForm, companyId, notifySuccess, setShowCreateTerminalModal, setSelectedTerminalId, loadData, setError]);

  const handleCreateRate = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createYardManeuverRate(rateForm, companyId);
      notifySuccess('Tarifa de maniobra registrada.');
      setShowCreateRateModal(false);
      loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al crear tarifa.');
    }
  }, [rateForm, companyId, notifySuccess, setShowCreateRateModal, loadData, setError]);

  return {
    loadData,
    notifySuccess,
    handleOpenAssign,
    handleConfirmAssign,
    handleReleaseSlot,
    handleCreateSlot,
    handleCreateMovement,
    handleStartMovement,
    handleCompleteMovement,
    handleCancelMovement,
    handleCreateGateAccess,
    handleCreateTerminal,
    handleCreateRate,
  };
}
