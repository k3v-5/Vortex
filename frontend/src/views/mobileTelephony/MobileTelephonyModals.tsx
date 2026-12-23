import React from 'react';
import { MobileTelephonyDeviceAndChipModals } from './MobileTelephonyDeviceAndChipModals';
import { MobileTelephonyAssignmentModals } from './MobileTelephonyAssignmentModals';
import { MobileTelephonySecondaryModals } from './MobileTelephonySecondaryModals';
import type {
  MobileTelephonyDeviceDto,
  CreateMobileTelephonyDeviceDto,
  MobileTelephonySimChipDto,
  CreateMobileTelephonySimChipDto,
  MobileTelephonyAssignmentDto,
  CreateMobileTelephonyAssignmentDto,
  ProcessAssignmentReturnDto,
  ReportLossOrDamageDto,
  CreateMobileTelephonyDataPlanDto,
  CreateMobileTelephonyCorporateAccountDto,
  CreateMobileTelephonyAccessoryDto,
} from '../../types/modular-engine';

interface MobileTelephonyModalsProps {
  showCreateDeviceModal: boolean;
  setShowCreateDeviceModal: (show: boolean) => void;
  deviceForm: CreateMobileTelephonyDeviceDto;
  setDeviceForm: React.Dispatch<React.SetStateAction<CreateMobileTelephonyDeviceDto>>;
  handleCreateDevice: (e: React.FormEvent) => Promise<void>;

  showCreateChipModal: boolean;
  setShowCreateChipModal: (show: boolean) => void;
  chipForm: CreateMobileTelephonySimChipDto;
  setChipForm: React.Dispatch<React.SetStateAction<CreateMobileTelephonySimChipDto>>;
  handleCreateChip: (e: React.FormEvent) => Promise<void>;

  showCreateAssignmentModal: boolean;
  setShowCreateAssignmentModal: (show: boolean) => void;
  assignmentForm: CreateMobileTelephonyAssignmentDto;
  setAssignmentForm: React.Dispatch<React.SetStateAction<CreateMobileTelephonyAssignmentDto>>;
  handleCreateAssignment: (e: React.FormEvent) => Promise<void>;
  devices: MobileTelephonyDeviceDto[];
  chips: MobileTelephonySimChipDto[];

  showReturnModal: boolean;
  setShowReturnModal: (show: boolean) => void;
  returnForm: ProcessAssignmentReturnDto;
  setReturnForm: React.Dispatch<React.SetStateAction<ProcessAssignmentReturnDto>>;
  handleProcessReturn: (e: React.FormEvent) => Promise<void>;
  selectedAssignment: MobileTelephonyAssignmentDto | null;

  showLossDamageModal: boolean;
  setShowLossDamageModal: (show: boolean) => void;
  lossDamageForm: ReportLossOrDamageDto;
  setLossDamageForm: React.Dispatch<React.SetStateAction<ReportLossOrDamageDto>>;
  handleReportLossDamage: (e: React.FormEvent) => Promise<void>;
  simulatedDeduction: () => number;

  showCreatePlanModal: boolean;
  setShowCreatePlanModal: (show: boolean) => void;
  planForm: CreateMobileTelephonyDataPlanDto;
  setPlanForm: React.Dispatch<React.SetStateAction<CreateMobileTelephonyDataPlanDto>>;
  handleCreatePlan: (e: React.FormEvent) => Promise<void>;

  showCreateAccountModal: boolean;
  setShowCreateAccountModal: (show: boolean) => void;
  accountForm: CreateMobileTelephonyCorporateAccountDto;
  setAccountForm: React.Dispatch<React.SetStateAction<CreateMobileTelephonyCorporateAccountDto>>;
  handleCreateAccount: (e: React.FormEvent) => Promise<void>;

  showCreateAccessoryModal: boolean;
  setShowCreateAccessoryModal: (show: boolean) => void;
  accessoryForm: CreateMobileTelephonyAccessoryDto;
  setAccessoryForm: React.Dispatch<React.SetStateAction<CreateMobileTelephonyAccessoryDto>>;
  handleCreateAccessory: (e: React.FormEvent) => Promise<void>;
}

export const MobileTelephonyModals: React.FC<MobileTelephonyModalsProps> = (props) => {
  return (
    <>
      <MobileTelephonyDeviceAndChipModals
        showCreateDeviceModal={props.showCreateDeviceModal}
        setShowCreateDeviceModal={props.setShowCreateDeviceModal}
        deviceForm={props.deviceForm}
        setDeviceForm={props.setDeviceForm}
        handleCreateDevice={props.handleCreateDevice}
        showCreateChipModal={props.showCreateChipModal}
        setShowCreateChipModal={props.setShowCreateChipModal}
        chipForm={props.chipForm}
        setChipForm={props.setChipForm}
        handleCreateChip={props.handleCreateChip}
      />
      <MobileTelephonyAssignmentModals
        showCreateAssignmentModal={props.showCreateAssignmentModal}
        setShowCreateAssignmentModal={props.setShowCreateAssignmentModal}
        assignmentForm={props.assignmentForm}
        setAssignmentForm={props.setAssignmentForm}
        handleCreateAssignment={props.handleCreateAssignment}
        devices={props.devices}
        chips={props.chips}
        showReturnModal={props.showReturnModal}
        setShowReturnModal={props.setShowReturnModal}
        returnForm={props.returnForm}
        setReturnForm={props.setReturnForm}
        handleProcessReturn={props.handleProcessReturn}
        selectedAssignment={props.selectedAssignment}
      />
      <MobileTelephonySecondaryModals
        showLossDamageModal={props.showLossDamageModal}
        setShowLossDamageModal={props.setShowLossDamageModal}
        lossDamageForm={props.lossDamageForm}
        setLossDamageForm={props.setLossDamageForm}
        handleReportLossDamage={props.handleReportLossDamage}
        selectedAssignment={props.selectedAssignment}
        simulatedDeduction={props.simulatedDeduction}
        showCreatePlanModal={props.showCreatePlanModal}
        setShowCreatePlanModal={props.setShowCreatePlanModal}
        planForm={props.planForm}
        setPlanForm={props.setPlanForm}
        handleCreatePlan={props.handleCreatePlan}
        showCreateAccountModal={props.showCreateAccountModal}
        setShowCreateAccountModal={props.setShowCreateAccountModal}
        accountForm={props.accountForm}
        setAccountForm={props.setAccountForm}
        handleCreateAccount={props.handleCreateAccount}
        showCreateAccessoryModal={props.showCreateAccessoryModal}
        setShowCreateAccessoryModal={props.setShowCreateAccessoryModal}
        accessoryForm={props.accessoryForm}
        setAccessoryForm={props.setAccessoryForm}
        handleCreateAccessory={props.handleCreateAccessory}
      />
    </>
  );
};
