import React from 'react';
import { EmployeeVacationRequestModals } from './EmployeeVacationRequestModals';
import { EmployeeVacationSettlementAndIncidentModals } from './EmployeeVacationSettlementAndIncidentModals';
import { EmployeeVacationHolidayAndBalanceModals } from './EmployeeVacationHolidayAndBalanceModals';
import {
  VacationLeaveRequestDto,
  CreateVacationLeaveRequestDto,
  CreateVacationNonTakenSettlementRequest,
  CreateEmployeeWorkIncidentRequest,
  CreateOfficialHolidayRequest,
  CreateOrUpdateVacationLeaveBalanceRequest,
  WorkIncidentTypeDto,
} from './types';

interface EmployeeVacationModalsProps {
  showRequestModal: boolean;
  setShowRequestModal: (show: boolean) => void;
  requestForm: CreateVacationLeaveRequestDto;
  setRequestForm: React.Dispatch<React.SetStateAction<CreateVacationLeaveRequestDto>>;
  handleCreateRequest: (e: React.FormEvent) => Promise<void>;
  showApproveModal: boolean;
  setShowApproveModal: (show: boolean) => void;
  selectedRequest: VacationLeaveRequestDto | null;
  approveRole: 'JEFE' | 'RH';
  setApproveRole: (role: 'JEFE' | 'RH') => void;
  handleApprove: () => Promise<void>;
  showRejectModal: boolean;
  setShowRejectModal: (show: boolean) => void;
  rejectReason: string;
  setRejectReason: (reason: string) => void;
  handleReject: () => Promise<void>;
  showSettlementModal: boolean;
  setShowSettlementModal: (show: boolean) => void;
  settlementForm: CreateVacationNonTakenSettlementRequest;
  setSettlementForm: React.Dispatch<React.SetStateAction<CreateVacationNonTakenSettlementRequest>>;
  handleCreateSettlement: (e: React.FormEvent) => Promise<void>;
  showIncidentModal: boolean;
  setShowIncidentModal: (show: boolean) => void;
  incidentForm: CreateEmployeeWorkIncidentRequest;
  setIncidentForm: React.Dispatch<React.SetStateAction<CreateEmployeeWorkIncidentRequest>>;
  incidentTypes: WorkIncidentTypeDto[];
  handleCreateIncident: (e: React.FormEvent) => Promise<void>;
  showHolidayModal: boolean;
  setShowHolidayModal: (show: boolean) => void;
  holidayForm: CreateOfficialHolidayRequest;
  setHolidayForm: React.Dispatch<React.SetStateAction<CreateOfficialHolidayRequest>>;
  handleCreateHoliday: (e: React.FormEvent) => Promise<void>;
  showBalanceModal: boolean;
  setShowBalanceModal: (show: boolean) => void;
  balanceForm: CreateOrUpdateVacationLeaveBalanceRequest;
  setBalanceForm: React.Dispatch<React.SetStateAction<CreateOrUpdateVacationLeaveBalanceRequest>>;
  handleCalculateBalance: (e: React.FormEvent) => Promise<void>;
  loading: boolean;
}

export const EmployeeVacationModals: React.FC<EmployeeVacationModalsProps> = (props) => {
  return (
    <>
      <EmployeeVacationRequestModals
        showRequestModal={props.showRequestModal}
        setShowRequestModal={props.setShowRequestModal}
        requestForm={props.requestForm}
        setRequestForm={props.setRequestForm}
        handleCreateRequest={props.handleCreateRequest}
        showApproveModal={props.showApproveModal}
        setShowApproveModal={props.setShowApproveModal}
        selectedRequest={props.selectedRequest}
        approveRole={props.approveRole}
        setApproveRole={props.setApproveRole}
        handleApprove={props.handleApprove}
        showRejectModal={props.showRejectModal}
        setShowRejectModal={props.setShowRejectModal}
        rejectReason={props.rejectReason}
        setRejectReason={props.setRejectReason}
        handleReject={props.handleReject}
        loading={props.loading}
      />
      <EmployeeVacationSettlementAndIncidentModals
        showSettlementModal={props.showSettlementModal}
        setShowSettlementModal={props.setShowSettlementModal}
        settlementForm={props.settlementForm}
        setSettlementForm={props.setSettlementForm}
        handleCreateSettlement={props.handleCreateSettlement}
        showIncidentModal={props.showIncidentModal}
        setShowIncidentModal={props.setShowIncidentModal}
        incidentForm={props.incidentForm}
        setIncidentForm={props.setIncidentForm}
        incidentTypes={props.incidentTypes}
        handleCreateIncident={props.handleCreateIncident}
        loading={props.loading}
      />
      <EmployeeVacationHolidayAndBalanceModals
        showHolidayModal={props.showHolidayModal}
        setShowHolidayModal={props.setShowHolidayModal}
        holidayForm={props.holidayForm}
        setHolidayForm={props.setHolidayForm}
        handleCreateHoliday={props.handleCreateHoliday}
        showBalanceModal={props.showBalanceModal}
        setShowBalanceModal={props.setShowBalanceModal}
        balanceForm={props.balanceForm}
        setBalanceForm={props.setBalanceForm}
        handleCalculateBalance={props.handleCalculateBalance}
        loading={props.loading}
      />
    </>
  );
};
