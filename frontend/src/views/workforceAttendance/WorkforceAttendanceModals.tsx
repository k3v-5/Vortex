import React from 'react';
import { OvertimeAndHomeOfficeModals } from './OvertimeAndHomeOfficeModals';
import { TimeOffAndPunchModals } from './TimeOffAndPunchModals';
import { DeductionAndIncidentModals } from './DeductionAndIncidentModals';
import {
  OvertimeFormState,
  HomeOfficeFormState,
  TimeOffFormState,
  PunchFormState,
  DeductionFormState,
  IncidentFormState
} from './types';

interface WorkforceAttendanceModalsProps {
  showOvertimeModal: boolean;
  onCloseOvertime: () => void;
  overtimeForm: OvertimeFormState;
  setOvertimeForm: React.Dispatch<React.SetStateAction<OvertimeFormState>>;
  onSubmitOvertime: (e: React.FormEvent) => Promise<void>;

  showHomeOfficeModal: boolean;
  onCloseHomeOffice: () => void;
  homeOfficeForm: HomeOfficeFormState;
  setHomeOfficeForm: React.Dispatch<React.SetStateAction<HomeOfficeFormState>>;
  onSubmitHomeOffice: (e: React.FormEvent) => Promise<void>;

  showTimeOffModal: boolean;
  onCloseTimeOff: () => void;
  timeOffForm: TimeOffFormState;
  setTimeOffForm: React.Dispatch<React.SetStateAction<TimeOffFormState>>;
  onSubmitTimeOff: (e: React.FormEvent) => Promise<void>;

  showPunchModal: boolean;
  onClosePunch: () => void;
  punchForm: PunchFormState;
  setPunchForm: React.Dispatch<React.SetStateAction<PunchFormState>>;
  onSubmitPunch: (e: React.FormEvent) => Promise<void>;

  showDeductionModal: boolean;
  onCloseDeduction: () => void;
  deductionForm: DeductionFormState;
  setDeductionForm: React.Dispatch<React.SetStateAction<DeductionFormState>>;
  onSubmitDeduction: (e: React.FormEvent) => Promise<void>;

  showIncidentModal: boolean;
  onCloseIncident: () => void;
  incidentForm: IncidentFormState;
  setIncidentForm: React.Dispatch<React.SetStateAction<IncidentFormState>>;
  onSubmitIncident: (e: React.FormEvent) => Promise<void>;
}

export const WorkforceAttendanceModals: React.FC<WorkforceAttendanceModalsProps> = (props) => (
  <>
    <OvertimeAndHomeOfficeModals
      showOvertimeModal={props.showOvertimeModal}
      onCloseOvertime={props.onCloseOvertime}
      overtimeForm={props.overtimeForm}
      setOvertimeForm={props.setOvertimeForm}
      onSubmitOvertime={props.onSubmitOvertime}
      showHomeOfficeModal={props.showHomeOfficeModal}
      onCloseHomeOffice={props.onCloseHomeOffice}
      homeOfficeForm={props.homeOfficeForm}
      setHomeOfficeForm={props.setHomeOfficeForm}
      onSubmitHomeOffice={props.onSubmitHomeOffice}
    />
    <TimeOffAndPunchModals
      showTimeOffModal={props.showTimeOffModal}
      onCloseTimeOff={props.onCloseTimeOff}
      timeOffForm={props.timeOffForm}
      setTimeOffForm={props.setTimeOffForm}
      onSubmitTimeOff={props.onSubmitTimeOff}
      showPunchModal={props.showPunchModal}
      onClosePunch={props.onClosePunch}
      punchForm={props.punchForm}
      setPunchForm={props.setPunchForm}
      onSubmitPunch={props.onSubmitPunch}
    />
    <DeductionAndIncidentModals
      showDeductionModal={props.showDeductionModal}
      onCloseDeduction={props.onCloseDeduction}
      deductionForm={props.deductionForm}
      setDeductionForm={props.setDeductionForm}
      onSubmitDeduction={props.onSubmitDeduction}
      showIncidentModal={props.showIncidentModal}
      onCloseIncident={props.onCloseIncident}
      incidentForm={props.incidentForm}
      setIncidentForm={props.setIncidentForm}
      onSubmitIncident={props.onSubmitIncident}
    />
  </>
);
