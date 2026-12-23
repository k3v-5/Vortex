import type {
  CreateEmployeeMasterPayload,
  TerminateEmployeePayload,
  CreateStaffRequisitionPayload,
  RegisterCandidatePayload,
  HireCandidatePayload,
  RegisterDriverLicensePayload,
  RegisterEmployeeBankAccountPayload,
  EmployeeMasterDto,
  EmployeeKardexMovementDto,
} from './types';
import { EmployeeCreateModal } from './EmployeeCreateModal';
import { EmployeeDetailModal } from './EmployeeDetailModal';
import {
  TerminateEmployeeModal,
  DriverLicenseModal,
  BankAccountModal,
} from './EmployeeActionModals';
import {
  NewRequisitionModal,
  CandidateEvaluationModal,
  HireCandidateModal,
} from './StaffRequisitionAndHireModals';

interface WorkforceMasterModalsProps {
  isNewEmployeeModalOpen: boolean;
  setIsNewEmployeeModalOpen: (open: boolean) => void;
  newEmployeeForm: CreateEmployeeMasterPayload;
  setNewEmployeeForm: (form: CreateEmployeeMasterPayload) => void;
  handleCreateEmployee: () => void;

  isDetailModalOpen: boolean;
  setIsDetailModalOpen: (open: boolean) => void;
  selectedEmployee: EmployeeMasterDto | null;
  kardexMovements: EmployeeKardexMovementDto[];
  onOpenLicenseModal: () => void;
  onOpenBankModal: () => void;

  isTerminateModalOpen: boolean;
  setIsTerminateModalOpen: (open: boolean) => void;
  terminateForm: TerminateEmployeePayload;
  setTerminateForm: (form: TerminateEmployeePayload) => void;
  handleTerminateEmployee: () => void;

  isNewRequisitionModalOpen: boolean;
  setIsNewRequisitionModalOpen: (open: boolean) => void;
  newRequisitionForm: CreateStaffRequisitionPayload;
  setNewRequisitionForm: (form: CreateStaffRequisitionPayload) => void;
  handleCreateRequisition: () => void;

  isCandidateModalOpen: boolean;
  setIsCandidateModalOpen: (open: boolean) => void;
  candidateForm: RegisterCandidatePayload;
  setCandidateForm: (form: RegisterCandidatePayload) => void;
  handleRegisterCandidate: () => void;

  isHireModalOpen: boolean;
  setIsHireModalOpen: (open: boolean) => void;
  hireForm: HireCandidatePayload;
  setHireForm: (form: HireCandidatePayload) => void;
  handleHireCandidate: () => void;

  isLicenseModalOpen: boolean;
  setIsLicenseModalOpen: (open: boolean) => void;
  licenseForm: RegisterDriverLicensePayload;
  setLicenseForm: (form: RegisterDriverLicensePayload) => void;
  handleRegisterLicense: () => void;

  isBankModalOpen: boolean;
  setIsBankModalOpen: (open: boolean) => void;
  bankForm: RegisterEmployeeBankAccountPayload;
  setBankForm: (form: RegisterEmployeeBankAccountPayload) => void;
  handleRegisterBankAccount: () => void;

  isSubmitting: boolean;
}

export const WorkforceMasterModals = ({
  isNewEmployeeModalOpen,
  setIsNewEmployeeModalOpen,
  newEmployeeForm,
  setNewEmployeeForm,
  handleCreateEmployee,
  isDetailModalOpen,
  setIsDetailModalOpen,
  selectedEmployee,
  kardexMovements,
  onOpenLicenseModal,
  onOpenBankModal,
  isTerminateModalOpen,
  setIsTerminateModalOpen,
  terminateForm,
  setTerminateForm,
  handleTerminateEmployee,
  isNewRequisitionModalOpen,
  setIsNewRequisitionModalOpen,
  newRequisitionForm,
  setNewRequisitionForm,
  handleCreateRequisition,
  isCandidateModalOpen,
  setIsCandidateModalOpen,
  candidateForm,
  setCandidateForm,
  handleRegisterCandidate,
  isHireModalOpen,
  setIsHireModalOpen,
  hireForm,
  setHireForm,
  handleHireCandidate,
  isLicenseModalOpen,
  setIsLicenseModalOpen,
  licenseForm,
  setLicenseForm,
  handleRegisterLicense,
  isBankModalOpen,
  setIsBankModalOpen,
  bankForm,
  setBankForm,
  handleRegisterBankAccount,
  isSubmitting,
}: WorkforceMasterModalsProps) => {
  return (
    <>
      <EmployeeCreateModal
        isOpen={isNewEmployeeModalOpen}
        onClose={() => setIsNewEmployeeModalOpen(false)}
        newEmployeeForm={newEmployeeForm}
        setNewEmployeeForm={setNewEmployeeForm}
        handleCreateEmployee={handleCreateEmployee}
        isSubmitting={isSubmitting}
      />

      <EmployeeDetailModal
        isOpen={isDetailModalOpen}
        onClose={() => setIsDetailModalOpen(false)}
        selectedEmployee={selectedEmployee}
        kardexMovements={kardexMovements}
        onOpenLicenseModal={onOpenLicenseModal}
        onOpenBankModal={onOpenBankModal}
      />

      <TerminateEmployeeModal
        isOpen={isTerminateModalOpen}
        onClose={() => setIsTerminateModalOpen(false)}
        form={terminateForm}
        setForm={setTerminateForm}
        onSubmit={handleTerminateEmployee}
        isSubmitting={isSubmitting}
      />

      <NewRequisitionModal
        isOpen={isNewRequisitionModalOpen}
        onClose={() => setIsNewRequisitionModalOpen(false)}
        form={newRequisitionForm}
        setForm={setNewRequisitionForm}
        onSubmit={handleCreateRequisition}
        isSubmitting={isSubmitting}
      />

      <CandidateEvaluationModal
        isOpen={isCandidateModalOpen}
        onClose={() => setIsCandidateModalOpen(false)}
        form={candidateForm}
        setForm={setCandidateForm}
        onSubmit={handleRegisterCandidate}
        isSubmitting={isSubmitting}
      />

      <HireCandidateModal
        isOpen={isHireModalOpen}
        onClose={() => setIsHireModalOpen(false)}
        form={hireForm}
        setForm={setHireForm}
        onSubmit={handleHireCandidate}
        isSubmitting={isSubmitting}
      />

      <DriverLicenseModal
        isOpen={isLicenseModalOpen}
        onClose={() => setIsLicenseModalOpen(false)}
        form={licenseForm}
        setForm={setLicenseForm}
        onSubmit={handleRegisterLicense}
        isSubmitting={isSubmitting}
      />

      <BankAccountModal
        isOpen={isBankModalOpen}
        onClose={() => setIsBankModalOpen(false)}
        form={bankForm}
        setForm={setBankForm}
        onSubmit={handleRegisterBankAccount}
        isSubmitting={isSubmitting}
      />
    </>
  );
};
