import React from 'react';
import type { VortexDataTableColumn } from '../../components/vortex';
import type {
  TelecomTabKey,
  TelecomAssignmentDto,
  TelecomMobileDeviceDto,
  TelecomSimCardDto,
  TelecomDataPlanDto,
  TelecomAccountDto,
  TelecomAccessoryDto,
  TelecomMobileAppAccessDto,
  TelecomBusinessLineDto,
  CreateOrUpdateTelecomAccountPayload,
  CreateOrUpdateTelecomDataPlanPayload,
  ConfigureTelecomMobileAppAccessPayload,
} from './types';
import { TelecomHardwareTabs } from './TelecomHardwareTabs';
import { TelecomEnterpriseTabs } from './TelecomEnterpriseTabs';

interface TelecomTabsContentProps {
  activeTab: TelecomTabKey;
  filteredAssignments: TelecomAssignmentDto[];
  assignmentColumns: VortexDataTableColumn<TelecomAssignmentDto>[];
  assignmentSearch: string;
  setAssignmentSearch: (val: string) => void;
  assignmentStatusFilter: string;
  setAssignmentStatusFilter: (val: string) => void;

  filteredDevices: TelecomMobileDeviceDto[];
  deviceSearch: string;
  setDeviceSearch: (val: string) => void;
  deviceStatusFilter: string;
  setDeviceStatusFilter: (val: string) => void;

  filteredSims: TelecomSimCardDto[];
  simColumns: VortexDataTableColumn<TelecomSimCardDto>[];
  simSearch: string;
  setSimSearch: (val: string) => void;

  plans: TelecomDataPlanDto[];
  accounts: TelecomAccountDto[];
  setAccountForm: React.Dispatch<React.SetStateAction<CreateOrUpdateTelecomAccountPayload>>;
  setShowAccountModal: (show: boolean) => void;
  setPlanForm: React.Dispatch<React.SetStateAction<CreateOrUpdateTelecomDataPlanPayload>>;
  setShowPlanModal: (show: boolean) => void;

  accessories: TelecomAccessoryDto[];
  accessoryColumns: VortexDataTableColumn<TelecomAccessoryDto>[];

  appAccesses: TelecomMobileAppAccessDto[];
  appAccessColumns: VortexDataTableColumn<TelecomMobileAppAccessDto>[];
  setAppAccessForm: React.Dispatch<React.SetStateAction<ConfigureTelecomMobileAppAccessPayload>>;
  setShowAppAccessModal: (show: boolean) => void;

  businessLines: TelecomBusinessLineDto[];
  businessLineColumns: VortexDataTableColumn<TelecomBusinessLineDto>[];

  browserSelection: string;
  setBrowserSelection: (val: string) => void;
}

export const TelecomTabsContent: React.FC<TelecomTabsContentProps> = (props) => {
  const isHardwareTab = ['assignments', 'devices', 'sims', 'accessories'].includes(props.activeTab);

  if (isHardwareTab) {
    return (
      <TelecomHardwareTabs
        activeTab={props.activeTab}
        filteredAssignments={props.filteredAssignments}
        assignmentColumns={props.assignmentColumns}
        assignmentSearch={props.assignmentSearch}
        setAssignmentSearch={props.setAssignmentSearch}
        assignmentStatusFilter={props.assignmentStatusFilter}
        setAssignmentStatusFilter={props.setAssignmentStatusFilter}
        filteredDevices={props.filteredDevices}
        deviceSearch={props.deviceSearch}
        setDeviceSearch={props.setDeviceSearch}
        deviceStatusFilter={props.deviceStatusFilter}
        setDeviceStatusFilter={props.setDeviceStatusFilter}
        filteredSims={props.filteredSims}
        simColumns={props.simColumns}
        simSearch={props.simSearch}
        setSimSearch={props.setSimSearch}
        accessories={props.accessories}
        accessoryColumns={props.accessoryColumns}
      />
    );
  }

  return (
    <TelecomEnterpriseTabs
      activeTab={props.activeTab}
      plans={props.plans}
      accounts={props.accounts}
      setAccountForm={props.setAccountForm}
      setShowAccountModal={props.setShowAccountModal}
      setPlanForm={props.setPlanForm}
      setShowPlanModal={props.setShowPlanModal}
      appAccesses={props.appAccesses}
      appAccessColumns={props.appAccessColumns}
      setAppAccessForm={props.setAppAccessForm}
      setShowAppAccessModal={props.setShowAppAccessModal}
      businessLines={props.businessLines}
      businessLineColumns={props.businessLineColumns}
      browserSelection={props.browserSelection}
      setBrowserSelection={props.setBrowserSelection}
    />
  );
};
