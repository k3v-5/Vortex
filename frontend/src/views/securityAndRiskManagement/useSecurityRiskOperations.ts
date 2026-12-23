import { useState } from 'react';
import { api } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  AccidentClaimRecordItem,
  SecurityEscortMissionItem,
  RemoteEngineCutProtocolItem,
  CreateAccidentClaimPayload,
  UpdateAccidentClaimStatusPayload,
  CreateSecurityEscortPayload,
  RequestEngineCutPayload,
} from '../../types/modular-engine';

interface UseSecurityRiskOperationsProps {
  selectedCompanyId: number;
  setLoading: (loading: boolean) => void;
  setStatusMessage: (msg: { text: string; type: 'success' | 'error' } | null) => void;
  loadData: () => Promise<void>;
}

export function useSecurityRiskOperations({
  selectedCompanyId,
  setLoading,
  setStatusMessage,
  loadData,
}: UseSecurityRiskOperationsProps) {
  const { user } = useAuth();

  const [showClaimModal, setShowClaimModal] = useState(false);
  const [showStatusModal, setShowStatusModal] = useState(false);
  const [selectedClaimForStatus, setSelectedClaimForStatus] = useState<AccidentClaimRecordItem | null>(null);
  const [claimStatusForm, setClaimStatusForm] = useState<UpdateAccidentClaimStatusPayload>({
    status: 'EN_TRAMITE',
    statusTractorEquipment: '',
    statusTrailerEquipment: '',
    notes: '',
  });

  const [showEscortModal, setShowEscortModal] = useState(false);
  const [showEngineCutModal, setShowEngineCutModal] = useState(false);
  const [showRestoreModal, setShowRestoreModal] = useState(false);
  const [selectedEngineCutForRestore, setSelectedEngineCutForRestore] = useState<RemoteEngineCutProtocolItem | null>(null);
  const [restoreReason, setRestoreReason] = useState('Protocolo de seguridad concluido y validado por C5/Monitoreo');

  const [newClaim, setNewClaim] = useState<CreateAccidentClaimPayload>({
    insuranceClaimNumber: '',
    insuranceCompany: '',
    orderFolio: '',
    unitId: 0,
    tractorEconomicNumber: '',
    trailer1EconomicNumber: '',
    operatorId: 0,
    operatorName: '',
    incidentDateUtc: new Date().toISOString(),
    locationDescription: '',
    latitude: 19.9056,
    longitude: -99.3411,
    incidentType: 'COLISION_ALCANCE',
    severity: 'MEDIO',
    hasInjuries: false,
    hasFatalities: false,
    isCompanyAtFault: true,
    towingCostMxn: 0,
    trafficFinesCostMxn: 0,
    maintenanceRepairCostMxn: 0,
    insuranceDeductibleCostMxn: 0,
    adjusterName: '',
    adjusterPhone: '',
    notes: '',
  });

  const [newEscort, setNewEscort] = useState<CreateSecurityEscortPayload>({
    orderFolio: '',
    customerName: '',
    cargoValueMxn: 0,
    isNightTravel: true,
    tractorEconomicNumber: '',
    trailerEconomicNumber: '',
    operatorName: '',
    escortType: 'PATRULLA_ARMADA',
    securityVendorName: '',
    escortVehiclePlates: '',
    leadOfficerName: '',
    leadOfficerPhone: '',
    routeOrigin: '',
    routeDestination: '',
    highRiskCorridorName: '',
    scheduledStartUtc: new Date().toISOString(),
  });

  const [newEngineCut, setNewEngineCut] = useState<RequestEngineCutPayload>({
    unitId: 0,
    tractorEconomicNumber: '',
    triggerReason: '',
    requestedBy: '',
    authorizedBy: '',
    executionType: 'INMEDIATO_PANICO',
    currentSpeedKmH: 0,
    latitude: 20.5888,
    longitude: -100.3899,
    locationDescription: '',
  });

  const handleCreateClaim = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await api.createAccidentClaim(newClaim, selectedCompanyId);
      setStatusMessage({ text: 'Siniestro vial registrado exitosamente en el sistema.', type: 'success' });
      setShowClaimModal(false);
      await loadData();
    } catch (err: unknown) {
      setStatusMessage({
        text: err instanceof Error ? err.message : 'Error al registrar siniestro vial.',
        type: 'error',
      });
    } finally {
      setLoading(false);
    }
  };

  const handleUpdateClaimStatus = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedClaimForStatus) return;
    try {
      setLoading(true);
      await api.updateAccidentClaimStatus(selectedClaimForStatus.id, claimStatusForm, selectedCompanyId);
      setStatusMessage({ text: `Estatus del siniestro ${selectedClaimForStatus.folio} actualizado con éxito.`, type: 'success' });
      setShowStatusModal(false);
      setSelectedClaimForStatus(null);
      await loadData();
    } catch (err: unknown) {
      setStatusMessage({
        text: err instanceof Error ? err.message : 'Error al actualizar estatus del siniestro.',
        type: 'error',
      });
    } finally {
      setLoading(false);
    }
  };

  const handleCreateEscort = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await api.createSecurityEscort(newEscort, selectedCompanyId);
      setStatusMessage({ text: 'Misión de custodia patrimonial programada con éxito.', type: 'success' });
      setShowEscortModal(false);
      await loadData();
    } catch (err: unknown) {
      setStatusMessage({
        text: err instanceof Error ? err.message : 'Error al programar custodia patrimonial.',
        type: 'error',
      });
    } finally {
      setLoading(false);
    }
  };

  const handleIncrementCheckpoint = async (escort: SecurityEscortMissionItem) => {
    try {
      setLoading(true);
      await api.updateSecurityEscortStatus(escort.id, {
        status: escort.status,
        checkpointsIncrement: 1,
        notes: `Punto de control de custodia reportado sin novedad en ruta ${escort.highRiskCorridorName}.`,
      }, selectedCompanyId);
      setStatusMessage({ text: `Punto de control registrado para custodia ${escort.folio}.`, type: 'success' });
      await loadData();
    } catch (err: unknown) {
      setStatusMessage({
        text: err instanceof Error ? err.message : 'Error al actualizar punto de control de custodia.',
        type: 'error',
      });
    } finally {
      setLoading(false);
    }
  };

  const handleRequestEngineCut = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await api.requestEngineCut(newEngineCut, selectedCompanyId);
      setStatusMessage({ text: `Protocolo de paro de motor ejecutado para unidad ${newEngineCut.tractorEconomicNumber}.`, type: 'success' });
      setShowEngineCutModal(false);
      await loadData();
    } catch (err: unknown) {
      setStatusMessage({
        text: err instanceof Error ? err.message : 'Error al ejecutar paro de motor remoto.',
        type: 'error',
      });
    } finally {
      setLoading(false);
    }
  };

  const handleRestoreEngineCut = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedEngineCutForRestore) return;
    try {
      setLoading(true);
      await api.restoreEngineCut(selectedEngineCutForRestore.id, {
        restoredBy: user?.fullName || user?.username || '',
        reason: restoreReason,
      }, selectedCompanyId);
      setStatusMessage({ text: `Paro de motor desactivado. Unidad ${selectedEngineCutForRestore.tractorEconomicNumber} habilitada para ignición.`, type: 'success' });
      setShowRestoreModal(false);
      setSelectedEngineCutForRestore(null);
      await loadData();
    } catch (err: unknown) {
      setStatusMessage({
        text: err instanceof Error ? err.message : 'Error al restablecer motor de la unidad.',
        type: 'error',
      });
    } finally {
      setLoading(false);
    }
  };

  const handleOpenStatusModal = (claim: AccidentClaimRecordItem) => {
    setSelectedClaimForStatus(claim);
    setClaimStatusForm({
      status: claim.status,
      statusTractorEquipment: claim.statusTractorEquipment,
      statusTrailerEquipment: claim.statusTrailerEquipment,
      notes: claim.notes,
    });
    setShowStatusModal(true);
  };

  const handleOpenRestoreModal = (cut: RemoteEngineCutProtocolItem) => {
    setSelectedEngineCutForRestore(cut);
    setShowRestoreModal(true);
  };

  return {
    showClaimModal,
    setShowClaimModal,
    showStatusModal,
    setShowStatusModal,
    selectedClaimForStatus,
    claimStatusForm,
    setClaimStatusForm,
    showEscortModal,
    setShowEscortModal,
    showEngineCutModal,
    setShowEngineCutModal,
    showRestoreModal,
    setShowRestoreModal,
    selectedEngineCutForRestore,
    restoreReason,
    setRestoreReason,
    newClaim,
    setNewClaim,
    newEscort,
    setNewEscort,
    newEngineCut,
    setNewEngineCut,
    handleCreateClaim,
    handleUpdateClaimStatus,
    handleCreateEscort,
    handleIncrementCheckpoint,
    handleRequestEngineCut,
    handleRestoreEngineCut,
    handleOpenStatusModal,
    handleOpenRestoreModal,
  };
}
