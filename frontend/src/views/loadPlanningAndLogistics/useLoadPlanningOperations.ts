import { useState } from 'react';
import { api, getActiveCompanyId } from '../../api/client';
import {
  LogisticsLoadPlanDto,
  CreateLogisticsLoadPlanRequest,
  ValidateAndDispatchLoadPlanRequest,
  TransportOrderRequestDto,
  CreateTransportOrderRequest,
  CreateCarHaulerMadrinaYardItemRequest,
  CreateVehicleVinTrackingItemRequest,
  CreateCargoRiggingEquipmentAssignmentRequest,
  CreateCargoTypeClassificationRequest,
} from '../../types/modular-engine';

export function useLoadPlanningOperations(
  companyId: number,
  loadPlans: LogisticsLoadPlanDto[],
  loadData: () => Promise<void>,
  setError?: (err: string | null) => void
) {
  // Plan Modal
  const [showPlanModal, setShowPlanModal] = useState<boolean>(false);
  const [planForm, setPlanForm] = useState<CreateLogisticsLoadPlanRequest>({
    companyId: companyId || getActiveCompanyId(),
    planFolio: '',
    description: '',
    originTerminal: '',
    destinationTerminal: '',
    scheduledDepartureDateUtc: new Date().toISOString().substring(0, 16),
    assignedTractorNumber: '',
    assignedCarHaulerMadrinaNumber: '',
    assignedOperatorName: '',
    maxVehicleCapacity: 0,
    totalWeightKg: 0,
  });

  const handleCreatePlan = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError?.(null);
      const res = await api.loadPlanning.createLoadPlan({ ...planForm, companyId }, companyId);
      if (res) {
        setShowPlanModal(false);
        setPlanForm({
          companyId,
          planFolio: '',
          description: '',
          originTerminal: '',
          destinationTerminal: '',
          scheduledDepartureDateUtc: new Date().toISOString().substring(0, 16),
          assignedTractorNumber: '',
          assignedCarHaulerMadrinaNumber: '',
          assignedOperatorName: '',
          maxVehicleCapacity: 0,
          totalWeightKg: 0,
        });
        await loadData();
      }
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error al crear plan de carga');
    }
  };

  // Dispatch Modal
  const [showDispatchModal, setShowDispatchModal] = useState<boolean>(false);
  const [selectedPlanForDispatch, setSelectedPlanForDispatch] = useState<LogisticsLoadPlanDto | null>(null);
  const [dispatchForm, setDispatchForm] = useState<ValidateAndDispatchLoadPlanRequest>({
    loadPlanId: 0,
    supervisorName: '',
    dispatchNotes: '',
  });

  const handleOpenDispatchModal = (plan: LogisticsLoadPlanDto) => {
    setSelectedPlanForDispatch(plan);
    setDispatchForm({
      loadPlanId: plan.id,
      supervisorName: '',
      dispatchNotes: '',
    });
    setShowDispatchModal(true);
  };

  const handleDispatchPlan = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedPlanForDispatch) return;
    try {
      setError?.(null);
      const res = await api.loadPlanning.dispatchLoadPlan(selectedPlanForDispatch.id, dispatchForm, companyId);
      if (res) {
        setShowDispatchModal(false);
        setSelectedPlanForDispatch(null);
        await loadData();
      }
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error al despachar plan de carga');
    }
  };

  // Order Modal
  const [showOrderModal, setShowOrderModal] = useState<boolean>(false);
  const [orderForm, setOrderForm] = useState<CreateTransportOrderRequest>({
    companyId: companyId || getActiveCompanyId(),
    orderFolio: '',
    clientId: 0,
    clientName: '',
    pickupAddress: '',
    deliveryAddress: '',
    requestedDeliveryDateUtc: new Date(Date.now() + 86400000 * 3).toISOString().substring(0, 10),
    requestedVehicleCount: 1,
    agreedFreightRate: 0,
    currencyCode: 'MXN',
    specialInstructions: '',
  });

  const handleCreateOrder = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError?.(null);
      const res = await api.loadPlanning.createTransportOrder({ ...orderForm, companyId }, companyId);
      if (res) {
        setShowOrderModal(false);
        setOrderForm({
          companyId,
          orderFolio: '',
          clientId: 0,
          clientName: '',
          pickupAddress: '',
          deliveryAddress: '',
          requestedDeliveryDateUtc: new Date(Date.now() + 86400000 * 3).toISOString().substring(0, 10),
          requestedVehicleCount: 0,
          agreedFreightRate: 0,
          currencyCode: 'MXN',
          specialInstructions: '',
        });
        await loadData();
      }
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error al registrar orden de pedido');
    }
  };

  // Assign Order Modal
  const [showAssignModal, setShowAssignModal] = useState<boolean>(false);
  const [selectedOrderForAssign, setSelectedOrderForAssign] = useState<TransportOrderRequestDto | null>(null);
  const [targetPlanId, setTargetPlanId] = useState<number>(0);

  const handleOpenAssignModal = (order: TransportOrderRequestDto) => {
    setSelectedOrderForAssign(order);
    if (loadPlans.length > 0) {
      setTargetPlanId(loadPlans[0].id);
    }
    setShowAssignModal(true);
  };

  const handleAssignOrder = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedOrderForAssign || targetPlanId <= 0) return;
    try {
      setError?.(null);
      const res = await api.loadPlanning.assignOrderToPlan(selectedOrderForAssign.id, targetPlanId, companyId);
      if (res) {
        setShowAssignModal(false);
        setSelectedOrderForAssign(null);
        await loadData();
      }
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error al asociar pedido a plan');
    }
  };

  // Hauler Modal
  const [showHaulerModal, setShowHaulerModal] = useState<boolean>(false);
  const [haulerForm, setHaulerForm] = useState<CreateCarHaulerMadrinaYardItemRequest>({
    companyId: companyId || getActiveCompanyId(),
    madrinaNumber: '',
    licensePlate: '',
    serialOrDollyNumber: '',
    vehicleCapacity: 0,
    currentYardLocation: '',
    inspectionExpirationDateUtc: null,
    hasFrontLicensePlate: true,
    physicalConditionNotes: '',
  });

  const handleCreateHauler = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError?.(null);
      const res = await api.loadPlanning.createCarHauler({ ...haulerForm, companyId }, companyId);
      if (res) {
        setShowHaulerModal(false);
        setHaulerForm({
          companyId,
          madrinaNumber: '',
          licensePlate: '',
          serialOrDollyNumber: '',
          vehicleCapacity: 0,
          currentYardLocation: '',
          inspectionExpirationDateUtc: null,
          hasFrontLicensePlate: true,
          physicalConditionNotes: '',
        });
        await loadData();
      }
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error al dar de alta madrina');
    }
  };

  // VIN Modal
  const [showVinModal, setShowVinModal] = useState<boolean>(false);
  const [vinForm, setVinForm] = useState<CreateVehicleVinTrackingItemRequest>({
    companyId: companyId || getActiveCompanyId(),
    vinNumber: '',
    brand: '',
    model: '',
    modelYear: new Date().getFullYear(),
    color: '',
    associatedTransportOrderId: null,
    associatedLoadPlanId: null,
    assignedCarHaulerNumber: '',
    positionDeckIndex: 0,
    status: 'Recibido',
  });

  const handleRegisterVin = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError?.(null);
      const res = await api.loadPlanning.registerTrackedVin({ ...vinForm, companyId }, companyId);
      if (res) {
        setShowVinModal(false);
        setVinForm({
          companyId,
          vinNumber: '',
          brand: '',
          model: '',
          modelYear: new Date().getFullYear(),
          color: '',
          associatedTransportOrderId: null,
          associatedLoadPlanId: null,
          assignedCarHaulerNumber: '',
          positionDeckIndex: 0,
          status: 'Recibido',
        });
        await loadData();
      }
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error al registrar VIN');
    }
  };

  // Rigging Modal
  const [showRiggingModal, setShowRiggingModal] = useState<boolean>(false);
  const [riggingForm, setRiggingForm] = useState<CreateCargoRiggingEquipmentAssignmentRequest>({
    companyId: companyId || getActiveCompanyId(),
    assignmentFolio: '',
    equipmentType: 'BandaTensora',
    serialOrCode: '',
    quantity: 0,
    assignedTractorOrTrailerNumber: '',
    assignedOperatorName: '',
    inspectionConditionNotes: '',
  });

  const handleCreateRigging = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError?.(null);
      const res = await api.loadPlanning.createRiggingEquipment({ ...riggingForm, companyId }, companyId);
      if (res) {
        setShowRiggingModal(false);
        setRiggingForm({
          companyId,
          assignmentFolio: '',
          equipmentType: 'BandaTensora',
          serialOrCode: '',
          quantity: 0,
          assignedTractorOrTrailerNumber: '',
          assignedOperatorName: '',
          inspectionConditionNotes: '',
        });
        await loadData();
      }
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error al registrar equipo de amarre');
    }
  };

  // Cargo Modal
  const [showCargoModal, setShowCargoModal] = useState<boolean>(false);
  const [cargoForm, setCargoForm] = useState<CreateCargoTypeClassificationRequest>({
    companyId: companyId || getActiveCompanyId(),
    cargoCode: '',
    name: '',
    category: 'Automotriz',
    maxAllowableWeightKg: 0,
    requiresSpecialRiggingPermit: false,
    description: '',
  });

  const handleCreateCargo = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError?.(null);
      const res = await api.loadPlanning.createCargoClassification({ ...cargoForm, companyId }, companyId);
      if (res) {
        setShowCargoModal(false);
        setCargoForm({
          companyId,
          cargoCode: '',
          name: '',
          category: 'Automotriz',
          maxAllowableWeightKg: 0,
          requiresSpecialRiggingPermit: false,
          description: '',
        });
        await loadData();
      }
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error al registrar tipo de carga');
    }
  };

  return {
    showPlanModal,
    setShowPlanModal,
    planForm,
    setPlanForm,
    handleCreatePlan,
    showDispatchModal,
    setShowDispatchModal,
    selectedPlanForDispatch,
    dispatchForm,
    setDispatchForm,
    handleOpenDispatchModal,
    handleDispatchPlan,
    showOrderModal,
    setShowOrderModal,
    orderForm,
    setOrderForm,
    handleCreateOrder,
    showAssignModal,
    setShowAssignModal,
    selectedOrderForAssign,
    targetPlanId,
    setTargetPlanId,
    handleOpenAssignModal,
    handleAssignOrder,
    showHaulerModal,
    setShowHaulerModal,
    haulerForm,
    setHaulerForm,
    handleCreateHauler,
    showVinModal,
    setShowVinModal,
    vinForm,
    setVinForm,
    handleRegisterVin,
    showRiggingModal,
    setShowRiggingModal,
    riggingForm,
    setRiggingForm,
    handleCreateRigging,
    showCargoModal,
    setShowCargoModal,
    cargoForm,
    setCargoForm,
    handleCreateCargo,
  };
}
