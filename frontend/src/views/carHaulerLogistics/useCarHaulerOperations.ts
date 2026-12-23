import React, { useState, useMemo } from 'react';
import { api } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  VehicleVinMasterDto,
  CarHaulerLoadingAssignmentDto,
  VinDeliveryPreManifestDto,
  CreateCarHaulerCarrierRequest,
  CreateVehicleVinMasterRequest
} from '../../types/modular-engine';
import {
  CarrierFormState,
  VinFormState,
  StowFormState,
  DamageFormState,
  ChangeDealerState
} from './types';

interface UseCarHaulerOperationsParams {
  companyId: number;
  selectedAssignment: CarHaulerLoadingAssignmentDto | null;
  loadData: () => Promise<void>;
  setSelectedAssignment: (assignment: CarHaulerLoadingAssignmentDto | null) => void;
}

export const useCarHaulerOperations = ({
  companyId,
  selectedAssignment,
  loadData,
  setSelectedAssignment
}: UseCarHaulerOperationsParams) => {
  const { user } = useAuth();
  const [feedbackMsg, setFeedbackMsg] = useState<{ type: 'success' | 'error'; text: string } | null>(null);

  const [showCarrierModal, setShowCarrierModal] = useState<boolean>(false);
  const [showVinModal, setShowVinModal] = useState<boolean>(false);
  const [showStowModal, setShowStowModal] = useState<boolean>(false);
  const [showDamageModal, setShowDamageModal] = useState<boolean>(false);
  const [showChangeDealerModal, setShowChangeDealerModal] = useState<boolean>(false);
  const [showCompleteDeliveryModal, setShowCompleteDeliveryModal] = useState<boolean>(false);

  const [selectedVinForAction, setSelectedVinForAction] = useState<VehicleVinMasterDto | null>(null);
  const [selectedManifestForAction, setSelectedManifestForAction] = useState<VinDeliveryPreManifestDto | null>(null);
  const [targetStowPosition, setTargetStowPosition] = useState<number>(1);
  const [targetStowDeck, setTargetStowDeck] = useState<'Upper' | 'Lower'>('Upper');

  const [carrierForm, setCarrierForm] = useState<CarrierFormState>({
    economicNumber: '',
    plateNumber: '',
    carrierModel: '',
    make: '',
    modelYear: 0,
    maxCapacityUnits: 0,
    lowerDeckCapacity: 0,
    upperDeckCapacity: 0,
    maxOverallHeightMeters: 0,
    maxTotalPayloadWeightTons: 0,
    numberOfHydraulicRamps: 0,
    hasOverCabDeck: false,
    hasNegativeDropBelly: false,
    currentYardLocation: ''
  });

  const [vinForm, setVinForm] = useState<VinFormState>({
    vin: '',
    oemManufacturer: '',
    vehicleModel: '',
    modelYear: 0,
    colorCode: '',
    colorDescription: '',
    bodyType: '',
    weightKg: 0,
    heightMeters: 0,
    lengthMeters: 0,
    widthMeters: 0,
    originYardName: '',
    destinationDealershipId: 0,
    destinationDealershipCode: '',
    destinationDealershipName: '',
    destinationAddress: '',
    destinationCity: '',
    destinationState: '',
    customerId: 0,
    customerName: '',
    unitTariffMxn: 0
  });

  const [stowForm, setStowForm] = useState<StowFormState>({
    vinId: 0,
    rampAngle: 0.0,
    straps: 4
  });

  const [damageForm, setDamageForm] = useState<DamageFormState>({
    vinId: 0,
    pe: '02',
    td: '04',
    sd: '01',
    ld: '01',
    inspectionType: 'PreEstibaMadrina',
    origin: 'ManiobraEstibaMadrina',
    repairCost: 0,
    inHouseFloorRepair: false,
    driverLiability: false,
    observations: ''
  });

  const [changeDealerState, setChangeDealerState] = useState<ChangeDealerState>({
    dealershipId: 0,
    dealershipCode: '',
    dealershipName: '',
    dealershipAddress: '',
    dealershipCity: '',
    dealershipState: '',
    reason: ''
  });

  const [podContact, setPodContact] = useState<string>('');

  const fullAiagCodePreview = useMemo(() => {
    return `${damageForm.pe}${damageForm.td}${damageForm.sd}${damageForm.ld}`;
  }, [damageForm.pe, damageForm.td, damageForm.sd, damageForm.ld]);

  const showNotification = (type: 'success' | 'error', text: string) => {
    setFeedbackMsg({ type, text });
    setTimeout(() => setFeedbackMsg(null), 5000);
  };

  const handleCreateCarrier = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    try {
      await api.carHauler.createCarrier({
        ...carrierForm,
        companyId
      } as CreateCarHaulerCarrierRequest);
      showNotification('success', `Madrina ${carrierForm.economicNumber} dada de alta exitosamente.`);
      setShowCarrierModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar madrina.';
      showNotification('error', msg);
    }
  };

  const handleCreateVin = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    try {
      await api.carHauler.createVin({
        ...vinForm,
        companyId
      } as CreateVehicleVinMasterRequest);
      showNotification('success', `Unidad VIN ${vinForm.vin} registrada en patio de origen.`);
      setShowVinModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar VIN.';
      showNotification('error', msg);
    }
  };

  const handleStowVin = async () => {
    if (!selectedAssignment || stowForm.vinId <= 0) return;
    try {
      await api.carHauler.stowVin({
        loadingAssignmentId: selectedAssignment.id,
        positionNumber: targetStowPosition,
        deckLevel: targetStowDeck,
        vehicleVinMasterId: stowForm.vinId,
        rampAngleDegrees: stowForm.rampAngle,
        tieDownStrapsCount: stowForm.straps,
        wheelChocksCount: 2,
        loadingSequenceOrder: targetStowPosition,
        unloadingSequenceOrder: 11 - targetStowPosition
      });
      showNotification('success', `Vehículo estibado exitosamente en Posición ${targetStowPosition} (${targetStowDeck}).`);
      setShowStowModal(false);
      const updated = await api.carHauler.getLoadingAssignmentById(selectedAssignment.id);
      setSelectedAssignment(updated);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al estibar unidad en madrina.';
      showNotification('error', msg);
    }
  };

  const handleUnstowVin = async (stowPositionId: number) => {
    try {
      await api.carHauler.unstowVin({
        stowagePositionId: stowPositionId,
        reason: 'EntregaConforme'
      });
      showNotification('success', 'Vehículo desestibado y entregado conforme.');
      if (selectedAssignment) {
        const updated = await api.carHauler.getLoadingAssignmentById(selectedAssignment.id);
        setSelectedAssignment(updated);
      }
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al desestibar unidad.';
      showNotification('error', msg);
    }
  };

  const handleCreateDamage = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    try {
      await api.carHauler.createDamageClaim({
        companyId,
        vehicleVinMasterId: damageForm.vinId,
        fullAiagCode: fullAiagCodePreview,
        inspectionType: damageForm.inspectionType,
        damageOrigin: damageForm.origin,
        damageZone: 'Zona Externa Carrocería',
        stowagePositionNumber: 1,
        damageHeadingDirection: 'Frente',
        receivedWithDamageAtOrigin: false,
        repairCostMxn: damageForm.repairCost,
        inHouseFloorRepair: damageForm.inHouseFloorRepair,
        driverLiability: damageForm.driverLiability,
        driverLiabilityAmountMxn: damageForm.driverLiability ? damageForm.repairCost : 0.0,
        agreedSettlement: false,
        observations: damageForm.observations,
        initialPhotoUrls: []
      });
      showNotification('success', `Reclamación AIAG ${fullAiagCodePreview} registrada y notificada a Calidad.`);
      setShowDamageModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar daño AIAG.';
      showNotification('error', msg);
    }
  };

  const handleApproveQuality = async (claimId: number, approved: boolean) => {
    try {
      await api.carHauler.approveQuality({
        claimId,
        qualityAuditorName: user?.fullName || user?.username || 'Auditor Calidad',
        approved,
        auditorComments: ''
      });
      showNotification('success', `Dictamen de calidad asentado (${approved ? 'APROBADO' : 'RECHAZADO'}).`);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al dictaminar calidad.';
      showNotification('error', msg);
    }
  };

  const handleUpdateDealer = async () => {
    if (!selectedVinForAction) return;
    try {
      await api.carHauler.updateVinDealership({
        vinMasterId: selectedVinForAction.id,
        destinationDealershipId: changeDealerState.dealershipId,
        destinationDealershipCode: changeDealerState.dealershipCode,
        destinationDealershipName: changeDealerState.dealershipName,
        destinationAddress: changeDealerState.dealershipAddress,
        destinationCity: changeDealerState.dealershipCity,
        destinationState: changeDealerState.dealershipState,
        reason: changeDealerState.reason
      });
      showNotification('success', `Distribuidor de entrega reasignado a '${changeDealerState.dealershipName}'.`);
      setShowChangeDealerModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al reasignar distribuidor.';
      showNotification('error', msg);
    }
  };

  const handleCompleteDelivery = async () => {
    if (!selectedManifestForAction) return;
    try {
      await api.carHauler.completeDelivery({
        preManifestId: selectedManifestForAction.id,
        receivedByContactName: podContact,
        deliveryNotes: 'Entrega conforme sin observaciones.',
        vinsWithReportedDamage: []
      });
      showNotification('success', 'Entrega en concesionario confirmada con sello digital POD.');
      setShowCompleteDeliveryModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al completar entrega.';
      showNotification('error', msg);
    }
  };

  return {
    feedbackMsg,
    setFeedbackMsg,
    showNotification,
    showCarrierModal,
    setShowCarrierModal,
    showVinModal,
    setShowVinModal,
    showStowModal,
    setShowStowModal,
    showDamageModal,
    setShowDamageModal,
    showChangeDealerModal,
    setShowChangeDealerModal,
    showCompleteDeliveryModal,
    setShowCompleteDeliveryModal,
    selectedVinForAction,
    setSelectedVinForAction,
    selectedManifestForAction,
    setSelectedManifestForAction,
    targetStowPosition,
    setTargetStowPosition,
    targetStowDeck,
    setTargetStowDeck,
    carrierForm,
    setCarrierForm,
    vinForm,
    setVinForm,
    stowForm,
    setStowForm,
    damageForm,
    setDamageForm,
    changeDealerState,
    setChangeDealerState,
    podContact,
    setPodContact,
    fullAiagCodePreview,
    handleCreateCarrier,
    handleCreateVin,
    handleStowVin,
    handleUnstowVin,
    handleCreateDamage,
    handleApproveQuality,
    handleUpdateDealer,
    handleCompleteDelivery
  };
};
