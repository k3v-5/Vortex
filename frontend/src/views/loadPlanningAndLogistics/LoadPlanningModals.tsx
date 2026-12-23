import React from 'react';
import { LoadPlanningPrimaryModals } from './LoadPlanningPrimaryModals';
import { LoadPlanningSecondaryModals } from './LoadPlanningSecondaryModals';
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

interface LoadPlanningModalsProps {
  showPlanModal: boolean;
  setShowPlanModal: (show: boolean) => void;
  planForm: CreateLogisticsLoadPlanRequest;
  setPlanForm: (form: CreateLogisticsLoadPlanRequest) => void;
  handleCreatePlan: (e: React.FormEvent) => Promise<void>;

  showDispatchModal: boolean;
  setShowDispatchModal: (show: boolean) => void;
  selectedPlanForDispatch: LogisticsLoadPlanDto | null;
  dispatchForm: ValidateAndDispatchLoadPlanRequest;
  setDispatchForm: (form: ValidateAndDispatchLoadPlanRequest) => void;
  handleDispatchPlan: (e: React.FormEvent) => Promise<void>;

  showOrderModal: boolean;
  setShowOrderModal: (show: boolean) => void;
  orderForm: CreateTransportOrderRequest;
  setOrderForm: (form: CreateTransportOrderRequest) => void;
  handleCreateOrder: (e: React.FormEvent) => Promise<void>;

  showAssignModal: boolean;
  setShowAssignModal: (show: boolean) => void;
  selectedOrderForAssign: TransportOrderRequestDto | null;
  targetPlanId: number;
  setTargetPlanId: (id: number) => void;
  loadPlans: LogisticsLoadPlanDto[];
  handleAssignOrder: (e: React.FormEvent) => Promise<void>;

  showHaulerModal: boolean;
  setShowHaulerModal: (show: boolean) => void;
  haulerForm: CreateCarHaulerMadrinaYardItemRequest;
  setHaulerForm: (form: CreateCarHaulerMadrinaYardItemRequest) => void;
  handleCreateHauler: (e: React.FormEvent) => Promise<void>;

  showVinModal: boolean;
  setShowVinModal: (show: boolean) => void;
  vinForm: CreateVehicleVinTrackingItemRequest;
  setVinForm: (form: CreateVehicleVinTrackingItemRequest) => void;
  handleRegisterVin: (e: React.FormEvent) => Promise<void>;

  showRiggingModal: boolean;
  setShowRiggingModal: (show: boolean) => void;
  riggingForm: CreateCargoRiggingEquipmentAssignmentRequest;
  setRiggingForm: (form: CreateCargoRiggingEquipmentAssignmentRequest) => void;
  handleCreateRigging: (e: React.FormEvent) => Promise<void>;

  showCargoModal: boolean;
  setShowCargoModal: (show: boolean) => void;
  cargoForm: CreateCargoTypeClassificationRequest;
  setCargoForm: (form: CreateCargoTypeClassificationRequest) => void;
  handleCreateCargo: (e: React.FormEvent) => Promise<void>;
}

export const LoadPlanningModals: React.FC<LoadPlanningModalsProps> = (props) => {
  return (
    <>
      <LoadPlanningPrimaryModals
        showPlanModal={props.showPlanModal}
        setShowPlanModal={props.setShowPlanModal}
        planForm={props.planForm}
        setPlanForm={props.setPlanForm}
        handleCreatePlan={props.handleCreatePlan}
        showDispatchModal={props.showDispatchModal}
        setShowDispatchModal={props.setShowDispatchModal}
        selectedPlanForDispatch={props.selectedPlanForDispatch}
        dispatchForm={props.dispatchForm}
        setDispatchForm={props.setDispatchForm}
        handleDispatchPlan={props.handleDispatchPlan}
        showOrderModal={props.showOrderModal}
        setShowOrderModal={props.setShowOrderModal}
        orderForm={props.orderForm}
        setOrderForm={props.setOrderForm}
        handleCreateOrder={props.handleCreateOrder}
        showAssignModal={props.showAssignModal}
        setShowAssignModal={props.setShowAssignModal}
        selectedOrderForAssign={props.selectedOrderForAssign}
        targetPlanId={props.targetPlanId}
        setTargetPlanId={props.setTargetPlanId}
        loadPlans={props.loadPlans}
        handleAssignOrder={props.handleAssignOrder}
      />
      <LoadPlanningSecondaryModals
        showHaulerModal={props.showHaulerModal}
        setShowHaulerModal={props.setShowHaulerModal}
        haulerForm={props.haulerForm}
        setHaulerForm={props.setHaulerForm}
        handleCreateHauler={props.handleCreateHauler}
        showVinModal={props.showVinModal}
        setShowVinModal={props.setShowVinModal}
        vinForm={props.vinForm}
        setVinForm={props.setVinForm}
        handleRegisterVin={props.handleRegisterVin}
        showRiggingModal={props.showRiggingModal}
        setShowRiggingModal={props.setShowRiggingModal}
        riggingForm={props.riggingForm}
        setRiggingForm={props.setRiggingForm}
        handleCreateRigging={props.handleCreateRigging}
        showCargoModal={props.showCargoModal}
        setShowCargoModal={props.setShowCargoModal}
        cargoForm={props.cargoForm}
        setCargoForm={props.setCargoForm}
        handleCreateCargo={props.handleCreateCargo}
      />
    </>
  );
};
