import React from 'react';
import {
  ExternalRepairWorkOrderDto,
  ShopBayAppointmentCalendarDto,
  PreventativeMaintenanceScheduleDto,
  CreateExternalRepairWorkOrderDto,
  AuthorizeExternalWorkOrderDto,
  CompleteExternalWorkOrderDto,
  CreateShopBayAppointmentDto,
  ConfirmShopBayAppointmentDto,
  ReceiveUnitAtShopBayDto,
  CreatePreventativeScheduleDto,
  UpdateOdometerPreventativeDto,
  CreateMaintenanceTaskStandardDto,
  CreateTaskRequiredSupplyDto,
} from '../../types/modular-engine';
import { WorkshopExternalWorkOrderModals } from './WorkshopExternalWorkOrderModals';
import { WorkshopExternalAppointmentModals } from './WorkshopExternalAppointmentModals';
import { WorkshopExternalPreventativeAndTaskModals } from './WorkshopExternalPreventativeAndTaskModals';

interface ModalsProps {
  showCreateOrderModal: boolean;
  setShowCreateOrderModal: (val: boolean) => void;
  createOrderForm: CreateExternalRepairWorkOrderDto;
  setCreateOrderForm: (val: CreateExternalRepairWorkOrderDto) => void;
  handleCreateOrder: (e: React.FormEvent) => void;
  serviceCategoryOptions: { value: string; label: string }[];

  showAuthOrderModal: boolean;
  setShowAuthOrderModal: (val: boolean) => void;
  selectedOrderForAction: ExternalRepairWorkOrderDto | null;
  authOrderForm: AuthorizeExternalWorkOrderDto;
  setAuthOrderForm: (val: AuthorizeExternalWorkOrderDto) => void;
  handleAuthorizeOrder: (e: React.FormEvent) => void;

  showCompleteOrderModal: boolean;
  setShowCompleteOrderModal: (val: boolean) => void;
  completeOrderForm: CompleteExternalWorkOrderDto;
  setCompleteOrderForm: (val: CompleteExternalWorkOrderDto) => void;
  handleCompleteOrder: (e: React.FormEvent) => void;

  showCreateApptModal: boolean;
  setShowCreateApptModal: (val: boolean) => void;
  createApptForm: CreateShopBayAppointmentDto;
  setCreateApptForm: (val: CreateShopBayAppointmentDto) => void;
  handleCreateAppt: (e: React.FormEvent) => void;

  showConfirmApptModal: boolean;
  setShowConfirmApptModal: (val: boolean) => void;
  selectedApptForAction: ShopBayAppointmentCalendarDto | null;
  confirmApptForm: ConfirmShopBayAppointmentDto;
  setConfirmApptForm: (val: ConfirmShopBayAppointmentDto) => void;
  handleConfirmAppt: (e: React.FormEvent) => void;

  showReceiveUnitModal: boolean;
  setShowReceiveUnitModal: (val: boolean) => void;
  receiveUnitForm: ReceiveUnitAtShopBayDto;
  setReceiveUnitForm: (val: ReceiveUnitAtShopBayDto) => void;
  handleReceiveUnit: (e: React.FormEvent) => void;

  showCreateScheduleModal: boolean;
  setShowCreateScheduleModal: (val: boolean) => void;
  createScheduleForm: CreatePreventativeScheduleDto;
  setCreateScheduleForm: (val: CreatePreventativeScheduleDto) => void;
  handleCreateSchedule: (e: React.FormEvent) => void;

  showUpdateOdometerModal: boolean;
  setShowUpdateOdometerModal: (val: boolean) => void;
  selectedScheduleForOdometer: PreventativeMaintenanceScheduleDto | null;
  updateOdometerForm: UpdateOdometerPreventativeDto;
  setUpdateOdometerForm: (val: UpdateOdometerPreventativeDto) => void;
  handleUpdateOdometer: (e: React.FormEvent) => void;

  showCreateTaskModal: boolean;
  setShowCreateTaskModal: (val: boolean) => void;
  createTaskForm: CreateMaintenanceTaskStandardDto;
  setCreateTaskForm: (val: CreateMaintenanceTaskStandardDto) => void;
  handleCreateTask: (e: React.FormEvent) => void;
  systemCodeOptions: { value: string; label: string }[];

  showCreateSupplyModal: boolean;
  setShowCreateSupplyModal: (val: boolean) => void;
  createSupplyForm: CreateTaskRequiredSupplyDto;
  setCreateSupplyForm: (val: CreateTaskRequiredSupplyDto) => void;
  handleCreateSupply: (e: React.FormEvent) => void;
}

export const WorkshopExternalModals: React.FC<ModalsProps> = (props) => {
  return (
    <>
      <WorkshopExternalWorkOrderModals
        showCreateOrderModal={props.showCreateOrderModal}
        setShowCreateOrderModal={props.setShowCreateOrderModal}
        createOrderForm={props.createOrderForm}
        setCreateOrderForm={props.setCreateOrderForm}
        handleCreateOrder={props.handleCreateOrder}
        serviceCategoryOptions={props.serviceCategoryOptions}
        showAuthOrderModal={props.showAuthOrderModal}
        setShowAuthOrderModal={props.setShowAuthOrderModal}
        selectedOrderForAction={props.selectedOrderForAction}
        authOrderForm={props.authOrderForm}
        setAuthOrderForm={props.setAuthOrderForm}
        handleAuthorizeOrder={props.handleAuthorizeOrder}
        showCompleteOrderModal={props.showCompleteOrderModal}
        setShowCompleteOrderModal={props.setShowCompleteOrderModal}
        completeOrderForm={props.completeOrderForm}
        setCompleteOrderForm={props.setCompleteOrderForm}
        handleCompleteOrder={props.handleCompleteOrder}
      />

      <WorkshopExternalAppointmentModals
        showCreateApptModal={props.showCreateApptModal}
        setShowCreateApptModal={props.setShowCreateApptModal}
        createApptForm={props.createApptForm}
        setCreateApptForm={props.setCreateApptForm}
        handleCreateAppt={props.handleCreateAppt}
        showConfirmApptModal={props.showConfirmApptModal}
        setShowConfirmApptModal={props.setShowConfirmApptModal}
        selectedApptForAction={props.selectedApptForAction}
        confirmApptForm={props.confirmApptForm}
        setConfirmApptForm={props.setConfirmApptForm}
        handleConfirmAppt={props.handleConfirmAppt}
        showReceiveUnitModal={props.showReceiveUnitModal}
        setShowReceiveUnitModal={props.setShowReceiveUnitModal}
        receiveUnitForm={props.receiveUnitForm}
        setReceiveUnitForm={props.setReceiveUnitForm}
        handleReceiveUnit={props.handleReceiveUnit}
      />

      <WorkshopExternalPreventativeAndTaskModals
        showCreateScheduleModal={props.showCreateScheduleModal}
        setShowCreateScheduleModal={props.setShowCreateScheduleModal}
        createScheduleForm={props.createScheduleForm}
        setCreateScheduleForm={props.setCreateScheduleForm}
        handleCreateSchedule={props.handleCreateSchedule}
        showUpdateOdometerModal={props.showUpdateOdometerModal}
        setShowUpdateOdometerModal={props.setShowUpdateOdometerModal}
        selectedScheduleForOdometer={props.selectedScheduleForOdometer}
        updateOdometerForm={props.updateOdometerForm}
        setUpdateOdometerForm={props.setUpdateOdometerForm}
        handleUpdateOdometer={props.handleUpdateOdometer}
        showCreateTaskModal={props.showCreateTaskModal}
        setShowCreateTaskModal={props.setShowCreateTaskModal}
        createTaskForm={props.createTaskForm}
        setCreateTaskForm={props.setCreateTaskForm}
        handleCreateTask={props.handleCreateTask}
        systemCodeOptions={props.systemCodeOptions}
        showCreateSupplyModal={props.showCreateSupplyModal}
        setShowCreateSupplyModal={props.setShowCreateSupplyModal}
        createSupplyForm={props.createSupplyForm}
        setCreateSupplyForm={props.setCreateSupplyForm}
        handleCreateSupply={props.handleCreateSupply}
      />
    </>
  );
};
