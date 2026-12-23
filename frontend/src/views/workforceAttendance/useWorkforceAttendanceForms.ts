import { useState } from 'react';
import {
  OvertimeFormState,
  HomeOfficeFormState,
  TimeOffFormState,
  PunchFormState,
  DeductionFormState,
  IncidentFormState
} from './types';

export const useWorkforceAttendanceForms = (reporterName: string) => {
  const [showOvertimeModal, setShowOvertimeModal] = useState<boolean>(false);
  const [showHomeOfficeModal, setShowHomeOfficeModal] = useState<boolean>(false);
  const [showTimeOffModal, setShowTimeOffModal] = useState<boolean>(false);
  const [showPunchModal, setShowPunchModal] = useState<boolean>(false);
  const [showDeductionModal, setShowDeductionModal] = useState<boolean>(false);
  const [showIncidentModal, setShowIncidentModal] = useState<boolean>(false);

  const [overtimeForm, setOvertimeForm] = useState<OvertimeFormState>({
    employeeId: 0,
    employeeNumber: '',
    employeeFullName: '',
    department: '',
    shiftDate: new Date().toISOString().split('T')[0],
    hoursRequested: 0,
    overtimeType: 'DOUBLE',
    hourlyRateMxn: 0,
    reason: ''
  });

  const [homeOfficeForm, setHomeOfficeForm] = useState<HomeOfficeFormState>({
    employeeId: 0,
    employeeNumber: '',
    employeeFullName: '',
    department: '',
    workDate: new Date().toISOString().split('T')[0],
    reason: '',
    ipAddress: '',
    hasSignedAgreement: false,
    deliverablesSummary: ''
  });

  const [timeOffForm, setTimeOffForm] = useState<TimeOffFormState>({
    employeeId: 0,
    employeeNumber: '',
    employeeFullName: '',
    leaveType: 'VACATION',
    startDate: new Date(Date.now() + 86400000 * 5).toISOString().split('T')[0],
    endDate: new Date(Date.now() + 86400000 * 8).toISOString().split('T')[0],
    totalDays: 0,
    isPaid: true,
    reason: ''
  });

  const [punchForm, setPunchForm] = useState<PunchFormState>({
    deviceId: '',
    deviceName: '',
    employeeId: 0,
    employeeNumber: '',
    employeeFullName: '',
    checkType: 'IN',
    verificationMethod: 'FINGERPRINT',
    isManualOverride: false,
    overrideJustification: ''
  });

  const [deductionForm, setDeductionForm] = useState<DeductionFormState>({
    code: '',
    conceptName: '',
    isFixed: false,
    isGlobal: true,
    isPercentage: true,
    defaultAmountMxn: 0,
    defaultPercentage: 5.0,
    appliesToOperatorsOnly: false,
    satDeductionCode: '004'
  });

  const [incidentForm, setIncidentForm] = useState<IncidentFormState>({
    incidentType: 'TRAFFIC_DELAY',
    severity: 'MEDIUM',
    reportedBy: reporterName,
    incidentDate: new Date().toISOString().split('T')[0],
    description: '',
    resolutionNotes: ''
  });

  return {
    showOvertimeModal,
    setShowOvertimeModal,
    showHomeOfficeModal,
    setShowHomeOfficeModal,
    showTimeOffModal,
    setShowTimeOffModal,
    showPunchModal,
    setShowPunchModal,
    showDeductionModal,
    setShowDeductionModal,
    showIncidentModal,
    setShowIncidentModal,
    overtimeForm,
    setOvertimeForm,
    homeOfficeForm,
    setHomeOfficeForm,
    timeOffForm,
    setTimeOffForm,
    punchForm,
    setPunchForm,
    deductionForm,
    setDeductionForm,
    incidentForm,
    setIncidentForm
  };
};
