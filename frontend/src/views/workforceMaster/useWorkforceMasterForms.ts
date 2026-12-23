import { useState } from 'react';
import type {
  CreateEmployeeMasterPayload,
  TerminateEmployeePayload,
  CreateStaffRequisitionPayload,
  RegisterCandidatePayload,
  HireCandidatePayload,
  RegisterDriverLicensePayload,
  RegisterEmployeeBankAccountPayload,
} from './types';

export const useWorkforceMasterForms = (selectedCompanyId: number) => {
  const [isNewEmployeeModalOpen, setIsNewEmployeeModalOpen] = useState<boolean>(false);
  const [isDetailModalOpen, setIsDetailModalOpen] = useState<boolean>(false);
  const [isTerminateModalOpen, setIsTerminateModalOpen] = useState<boolean>(false);
  const [isNewRequisitionModalOpen, setIsNewRequisitionModalOpen] = useState<boolean>(false);
  const [isCandidateModalOpen, setIsCandidateModalOpen] = useState<boolean>(false);
  const [isHireModalOpen, setIsHireModalOpen] = useState<boolean>(false);
  const [isLicenseModalOpen, setIsLicenseModalOpen] = useState<boolean>(false);
  const [isBankModalOpen, setIsBankModalOpen] = useState<boolean>(false);
  const [activeBrowserKey, setActiveBrowserKey] = useState<string | null>(null);

  const [newEmployeeForm, setNewEmployeeForm] = useState<CreateEmployeeMasterPayload>({
    companyId: selectedCompanyId,
    employeeNumber: '',
    firstName: '',
    middleName: '',
    lastName: '',
    secondLastName: '',
    nickname: '',
    dateOfBirth: '',
    rfc: '',
    curp: '',
    gender: 'M',
    bloodType: 'O+',
    maritalStatus: 'SINGLE',
    departmentId: 0,
    departmentName: '',
    positionId: 0,
    positionTitle: '',
    workerType: '',
    isExternalContractor: false,
    isExecutive: false,
    isUnionMember: false,
    dailyWage: 0,
    paymentFrequency: 'WEEKLY',
    contractType: 'PERMANENT',
    hireDate: new Date().toISOString().split('T')[0],
    socialSecurityNumber: '',
    baseContributionSalarySbc: 0,
    street: '',
    externalNumber: '',
    postalCode: '',
    municipality: '',
    state: '',
    mobilePhone: '',
  });

  const [terminateForm, setTerminateForm] = useState<TerminateEmployeePayload>({
    companyId: selectedCompanyId,
    employeeId: 0,
    reason: '',
    terminationDate: new Date().toISOString().split('T')[0],
    authorizedBy: '',
  });

  const [newRequisitionForm, setNewRequisitionForm] = useState<CreateStaffRequisitionPayload>({
    companyId: selectedCompanyId,
    departmentId: 0,
    departmentName: '',
    positionTitle: '',
    vacanciesRequested: 0,
    salaryRangeMin: 0,
    salaryRangeMax: 0,
    justification: '',
    requiredWorkerType: '',
    urgencyLevel: 'HIGH',
    requestedBy: '',
  });

  const [candidateForm, setCandidateForm] = useState<RegisterCandidatePayload>({
    companyId: selectedCompanyId,
    staffRequisitionId: 0,
    candidateName: '',
    candidateRfc: '',
    candidatePhone: '',
    candidateEmail: '',
    yearsOfExperience: 3,
    evaluationNotes: '',
  });

  const [hireForm, setHireForm] = useState<HireCandidatePayload>({
    companyId: selectedCompanyId,
    staffRequisitionId: 0,
    candidateId: 0,
    employeeNumber: '',
    hireDate: new Date().toISOString().split('T')[0],
    dailyWage: 0,
    hiredByUser: '',
  });

  const [licenseForm, setLicenseForm] = useState<RegisterDriverLicensePayload>({
    companyId: selectedCompanyId,
    employeeId: 0,
    licenseNumber: '',
    licenseType: 'FEDERAL_B',
    issueDate: '',
    expirationDate: '',
    issuingAuthority: 'SICT_MEXICO',
    endorsementHazMat: false,
    endorsementDoubleArticulated: false,
    medicalCertificateNumber: '',
    medicalCertificateExpirationDate: '',
  });

  const [bankForm, setBankForm] = useState<RegisterEmployeeBankAccountPayload>({
    companyId: selectedCompanyId,
    employeeId: 0,
    bankId: 0,
    bankName: '',
    accountNumber: '',
    clabeNumber: '',
    debitCardNumber: '',
    accountingAccountCode: '',
    isPrimaryPayrollAccount: true,
  });

  return {
    isNewEmployeeModalOpen,
    setIsNewEmployeeModalOpen,
    isDetailModalOpen,
    setIsDetailModalOpen,
    isTerminateModalOpen,
    setIsTerminateModalOpen,
    isNewRequisitionModalOpen,
    setIsNewRequisitionModalOpen,
    isCandidateModalOpen,
    setIsCandidateModalOpen,
    isHireModalOpen,
    setIsHireModalOpen,
    isLicenseModalOpen,
    setIsLicenseModalOpen,
    isBankModalOpen,
    setIsBankModalOpen,
    activeBrowserKey,
    setActiveBrowserKey,
    newEmployeeForm,
    setNewEmployeeForm,
    terminateForm,
    setTerminateForm,
    newRequisitionForm,
    setNewRequisitionForm,
    candidateForm,
    setCandidateForm,
    hireForm,
    setHireForm,
    licenseForm,
    setLicenseForm,
    bankForm,
    setBankForm,
  };
};
