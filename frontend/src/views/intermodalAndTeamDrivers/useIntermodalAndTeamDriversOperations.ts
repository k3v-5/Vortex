import { useState } from 'react';
import { api } from '../../api/client';
import {
  CreateOrUpdateContainerPayload,
  CreateOrUpdateForeignUnitPayload,
  RegisterForeignBoxMovementPayload,
  CreateOrUpdateTeamCrewPayload,
  CreateOrUpdateDollyLinkPayload
} from './types';

export function useIntermodalAndTeamDriversOperations(
  loadData: () => Promise<void>
) {
  const [showContainerModal, setShowContainerModal] = useState<boolean>(false);
  const [showForeignUnitModal, setShowForeignUnitModal] = useState<boolean>(false);
  const [showMovementModal, setShowMovementModal] = useState<boolean>(false);
  const [showTeamCrewModal, setShowTeamCrewModal] = useState<boolean>(false);
  const [showDollyModal, setShowDollyModal] = useState<boolean>(false);
  const [actionError, setActionError] = useState<string | null>(null);
  const [actionSuccess, setActionSuccess] = useState<string | null>(null);

  const [containerForm, setContainerForm] = useState<CreateOrUpdateContainerPayload>({
    containerNumber: '',
    sizeType: 'DRY_40HC',
    shippingLine: 'MAERSK',
    ownerOrLessor: '',
    tareWeightKg: 0,
    maxPayloadKg: 0,
    sealNumber: '',
    customsDeclarationNumber: '',
    currentLocationOrHub: '',
    status: 'IN_YARD',
    isDamaged: false,
    damageNotes: '',
  });

  const [foreignUnitForm, setForeignUnitForm] = useState<CreateOrUpdateForeignUnitPayload>({
    unitEconomicNumber: '',
    foreignCarrierLine: 'SWIFT TRANSPORTATION',
    foreignPlateNumber: '',
    plateState: '',
    unitType: 'DRY_VAN_53',
    vinNumber: '',
    interchangeStatus: 'AUTHORIZED',
    dotInspectionDateUtc: new Date().toISOString().substring(0, 10),
    sctAuthorizationDateUtc: new Date().toISOString().substring(0, 10),
    hasGpsTracking: true,
    notes: '',
  });

  const [movementForm, setMovementForm] = useState<RegisterForeignBoxMovementPayload>({
    foreignUnitId: 0,
    boxEconomicNumber: '',
    foreignCarrierLine: 'SWIFT TRANSPORTATION',
    movementType: 'COLOCACION',
    movementDateUtc: new Date().toISOString(),
    tripAssignmentId: undefined,
    tripFolio: '',
    customerId: 0,
    customerName: '',
    subCustomer: '',
    destinationWarehouse: '',
    transferCarrierName: '',
    borderCrossingDateUtc: new Date().toISOString(),
    pendingCustomsClearance: false,
    pendingDataSubmission: false,
    movementCostMxn: 0,
    movementCostUsd: 0,
    comments: '',
  });

  const [teamCrewForm, setTeamCrewForm] = useState<CreateOrUpdateTeamCrewPayload>({
    teamCode: '',
    teamName: '',
    primaryDriverEmployeeId: 0,
    primaryDriverName: '',
    secondaryDriverEmployeeId: 0,
    secondaryDriverName: '',
    assignedTractorEconomicNumber: '',
    splitType: 'EQUAL_50_50',
    primaryDriverSplitPercentage: 50,
    secondaryDriverSplitPercentage: 50,
    bonusPerMileRate: 0,
    isCertifiedHazmat: false,
    isCertifiedFastC_TPAT: true,
    remarks: '',
  });

  const [dollyLinkForm, setDollyLinkForm] = useState<CreateOrUpdateDollyLinkPayload>({
    configurationCode: '',
    dollyEconomicNumber: '',
    leadTrailerEconomicNumber: '',
    rearTrailerEconomicNumber: '',
    sctFullPermitFolio: '',
    sctPermitValidityDateUtc: new Date(Date.now() + 365 * 24 * 3600 * 1000).toISOString(),
    totalCombinationWeightTons: 0,
    totalCombinationLengthMeters: 0,
    hasAutomaticBrakingAbs: true,
    hasElectronicStabilityControl: true,
    notes: '',
  });

  const handleContainerSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.intermodal.createContainer(containerForm);
      setActionSuccess('Contenedor guardado exitosamente.');
      setShowContainerModal(false);
      await loadData();
    } catch (err: any) {
      setActionError(err?.message || 'Error al guardar contenedor');
    }
  };

  const handleForeignUnitSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.intermodal.createForeignUnit(foreignUnitForm);
      setActionSuccess('Unidad extranjera registrada exitosamente.');
      setShowForeignUnitModal(false);
      await loadData();
    } catch (err: any) {
      setActionError(err?.message || 'Error al registrar unidad extranjera');
    }
  };

  const handleMovementSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.intermodal.registerMovement(movementForm);
      setActionSuccess('Movimiento intermodal registrado exitosamente.');
      setShowMovementModal(false);
      await loadData();
    } catch (err: any) {
      setActionError(err?.message || 'Error al registrar movimiento');
    }
  };

  const handleTeamCrewSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.intermodal.createTeamCrew(teamCrewForm);
      setActionSuccess('Cuadrilla Team registrada exitosamente.');
      setShowTeamCrewModal(false);
      await loadData();
    } catch (err: any) {
      setActionError(err?.message || 'Error al crear cuadrilla Team');
    }
  };

  const handleDollyLinkSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.intermodal.createDollyLink(dollyLinkForm);
      setActionSuccess('Enlace Full/Dolly configurado exitosamente.');
      setShowDollyModal(false);
      await loadData();
    } catch (err: any) {
      setActionError(err?.message || 'Error al configurar enlace Full/Dolly');
    }
  };

  return {
    showContainerModal,
    setShowContainerModal,
    showForeignUnitModal,
    setShowForeignUnitModal,
    showMovementModal,
    setShowMovementModal,
    showTeamCrewModal,
    setShowTeamCrewModal,
    showDollyModal,
    setShowDollyModal,
    containerForm,
    setContainerForm,
    foreignUnitForm,
    setForeignUnitForm,
    movementForm,
    setMovementForm,
    teamCrewForm,
    setTeamCrewForm,
    dollyLinkForm,
    setDollyLinkForm,
    actionError,
    setActionError,
    actionSuccess,
    setActionSuccess,
    handleContainerSubmit,
    handleForeignUnitSubmit,
    handleMovementSubmit,
    handleTeamCrewSubmit,
    handleDollyLinkSubmit,
  };
}
