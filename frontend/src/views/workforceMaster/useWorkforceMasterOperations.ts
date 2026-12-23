import { useState, useCallback, useEffect } from 'react';
import { api } from '../../api/client';
import type {
  WorkforceDashboardKpis,
  EmployeeMasterDto,
  StaffRequisitionDto,
  ImssConfrontaReportItemDto,
  EmployeeKardexMovementDto,
  CreateEmployeeMasterPayload,
  TerminateEmployeePayload,
  CreateStaffRequisitionPayload,
  RegisterCandidatePayload,
  HireCandidatePayload,
  RegisterDriverLicensePayload,
  RegisterEmployeeBankAccountPayload,
} from './types';

interface UseWorkforceMasterOperationsProps {
  selectedCompanyId: number;
  userName?: string;
  newEmployeeForm: CreateEmployeeMasterPayload;
  setIsNewEmployeeModalOpen: (open: boolean) => void;
  terminateForm: TerminateEmployeePayload;
  setIsTerminateModalOpen: (open: boolean) => void;
  newRequisitionForm: CreateStaffRequisitionPayload;
  setIsNewRequisitionModalOpen: (open: boolean) => void;
  candidateForm: RegisterCandidatePayload;
  setIsCandidateModalOpen: (open: boolean) => void;
  hireForm: HireCandidatePayload;
  setIsHireModalOpen: (open: boolean) => void;
  licenseForm: RegisterDriverLicensePayload;
  setIsLicenseModalOpen: (open: boolean) => void;
  bankForm: RegisterEmployeeBankAccountPayload;
  setIsBankModalOpen: (open: boolean) => void;
  setIsDetailModalOpen: (open: boolean) => void;
}

export const useWorkforceMasterOperations = ({
  selectedCompanyId,
  userName = '',
  newEmployeeForm,
  setIsNewEmployeeModalOpen,
  terminateForm,
  setIsTerminateModalOpen,
  newRequisitionForm,
  setIsNewRequisitionModalOpen,
  candidateForm,
  setIsCandidateModalOpen,
  hireForm,
  setIsHireModalOpen,
  licenseForm,
  setIsLicenseModalOpen,
  bankForm,
  setIsBankModalOpen,
  setIsDetailModalOpen,
}: UseWorkforceMasterOperationsProps) => {
  const [searchTerm, setSearchTerm] = useState<string>('');
  const [workerTypeFilter, setWorkerTypeFilter] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('');

  const [kpis, setKpis] = useState<WorkforceDashboardKpis | null>(null);
  const [employees, setEmployees] = useState<EmployeeMasterDto[]>([]);
  const [requisitions, setRequisitions] = useState<StaffRequisitionDto[]>([]);
  const [confrontaItems, setConfrontaItems] = useState<ImssConfrontaReportItemDto[]>([]);
  const [selectedEmployee, setSelectedEmployee] = useState<EmployeeMasterDto | null>(null);
  const [kardexMovements, setKardexMovements] = useState<EmployeeKardexMovementDto[]>([]);

  const [isLoadingKpis, setIsLoadingKpis] = useState<boolean>(false);
  const [isLoadingEmployees, setIsLoadingEmployees] = useState<boolean>(false);
  const [isLoadingRequisitions, setIsLoadingRequisitions] = useState<boolean>(false);
  const [isLoadingConfronta, setIsLoadingConfronta] = useState<boolean>(false);
  const [isSubmitting, setIsSubmitting] = useState<boolean>(false);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);

  const fetchKpis = useCallback(async () => {
    setIsLoadingKpis(true);
    setErrorMessage(null);
    try {
      const data = await api.workforce.getKpis(selectedCompanyId);
      setKpis(data);
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error inesperado al cargar KPIs.');
    } finally {
      setIsLoadingKpis(false);
    }
  }, [selectedCompanyId]);

  const fetchEmployees = useCallback(async () => {
    setIsLoadingEmployees(true);
    try {
      const data = await api.workforce.getEmployees({
        companyId: selectedCompanyId,
        workerType: workerTypeFilter || undefined,
        status: statusFilter || undefined,
        searchTerm: searchTerm || undefined,
      });
      setEmployees(data);
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al cargar colaboradores');
    } finally {
      setIsLoadingEmployees(false);
    }
  }, [selectedCompanyId, workerTypeFilter, statusFilter, searchTerm]);

  const fetchRequisitions = useCallback(async () => {
    setIsLoadingRequisitions(true);
    try {
      const data = await api.workforce.getRequisitions({ companyId: selectedCompanyId });
      setRequisitions(data);
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al cargar requisiciones');
    } finally {
      setIsLoadingRequisitions(false);
    }
  }, [selectedCompanyId]);

  const fetchConfronta = useCallback(async () => {
    setIsLoadingConfronta(true);
    try {
      const data = await api.workforce.getImssConfronta(selectedCompanyId);
      setConfrontaItems(data);
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al cargar confronta IMSS');
    } finally {
      setIsLoadingConfronta(false);
    }
  }, [selectedCompanyId]);

  useEffect(() => {
    fetchKpis();
    fetchEmployees();
    fetchRequisitions();
    fetchConfronta();
  }, [fetchKpis, fetchEmployees, fetchRequisitions, fetchConfronta]);

  const handleOpenEmployeeDetail = async (emp: EmployeeMasterDto) => {
    setSelectedEmployee(emp);
    setIsDetailModalOpen(true);
    try {
      const movements = await api.workforce.getKardex(emp.id, selectedCompanyId);
      setKardexMovements(movements || []);
    } catch {
      setKardexMovements([]);
    }
  };

  const handleCreateEmployee = async () => {
    setIsSubmitting(true);
    try {
      await api.workforce.createEmployee({
        ...newEmployeeForm,
        companyId: selectedCompanyId,
      });
      setIsNewEmployeeModalOpen(false);
      fetchKpis();
      fetchEmployees();
    } catch (err: unknown) {
      setErrorMessage(`Error al registrar colaborador: ${err instanceof Error ? err.message : 'Error desconocido'}`);
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleTerminateEmployee = async () => {
    if (!terminateForm.reason.trim()) {
      setErrorMessage('Debe ingresar un motivo formal de baja conforme a la LFT.');
      return;
    }
    setIsSubmitting(true);
    try {
      await api.workforce.terminateEmployee(terminateForm.employeeId, {
        ...terminateForm,
        companyId: selectedCompanyId,
      });
      setIsTerminateModalOpen(false);
      fetchKpis();
      fetchEmployees();
    } catch (err: unknown) {
      setErrorMessage(`Error al dar de baja: ${err instanceof Error ? err.message : 'Error desconocido'}`);
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleCreateRequisition = async () => {
    setIsSubmitting(true);
    try {
      await api.workforce.createRequisition({
        ...newRequisitionForm,
        companyId: selectedCompanyId,
      });
      setIsNewRequisitionModalOpen(false);
      fetchKpis();
      fetchRequisitions();
    } catch (err: unknown) {
      setErrorMessage(`Error al crear requisición: ${err instanceof Error ? err.message : 'Error desconocido'}`);
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleApproveRequisition = async (req: StaffRequisitionDto, approved: boolean) => {
    const rejectionReason = approved ? undefined : (prompt('Motivo del rechazo de la requisición:') || undefined);
    if (!approved && !rejectionReason) return;
    try {
      await api.workforce.approveRequisition({
        companyId: selectedCompanyId,
        requisitionId: req.id,
        isApproved: approved,
        approverUser: userName,
        rejectionReason,
      });
      fetchKpis();
      fetchRequisitions();
    } catch (err: unknown) {
      setErrorMessage(`Error al procesar requisición: ${err instanceof Error ? err.message : 'Error desconocido'}`);
    }
  };

  const handleRegisterCandidate = async () => {
    if (!candidateForm.candidateName.trim() || !candidateForm.candidateRfc.trim()) {
      setErrorMessage('Nombre y RFC del candidato son obligatorios.');
      return;
    }
    setIsSubmitting(true);
    try {
      await api.workforce.registerCandidate({
        ...candidateForm,
        companyId: selectedCompanyId,
      });
      setIsCandidateModalOpen(false);
      fetchRequisitions();
    } catch (err: unknown) {
      setErrorMessage(`Error al registrar candidato: ${err instanceof Error ? err.message : 'Error desconocido'}`);
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleHireCandidate = async () => {
    if (!hireForm.employeeNumber.trim()) {
      setErrorMessage('Debe asignar un número de nómina único.');
      return;
    }
    setIsSubmitting(true);
    try {
      await api.workforce.hireCandidate({
        ...hireForm,
        companyId: selectedCompanyId,
      });
      setIsHireModalOpen(false);
      fetchKpis();
      fetchEmployees();
      fetchRequisitions();
    } catch (err: unknown) {
      setErrorMessage(`Error al formalizar contratación: ${err instanceof Error ? err.message : 'Error desconocido'}`);
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleRegisterLicense = async () => {
    if (!licenseForm.licenseNumber) return;
    setIsSubmitting(true);
    try {
      await api.workforce.registerDriverLicense(licenseForm);
      setIsLicenseModalOpen(false);
      if (selectedEmployee) {
        const updatedEmp = await api.workforce.getEmployeeById(selectedEmployee.id, selectedCompanyId);
        if (updatedEmp) setSelectedEmployee(updatedEmp);
      }
      fetchEmployees();
    } catch (err: unknown) {
      setErrorMessage(`Error al registrar licencia: ${err instanceof Error ? err.message : 'Error desconocido'}`);
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleRegisterBankAccount = async () => {
    if (!bankForm.clabeNumber) return;
    setIsSubmitting(true);
    try {
      await api.workforce.registerBankAccount(bankForm);
      setIsBankModalOpen(false);
      if (selectedEmployee) {
        const updatedEmp = await api.workforce.getEmployeeById(selectedEmployee.id, selectedCompanyId);
        if (updatedEmp) setSelectedEmployee(updatedEmp);
      }
      fetchEmployees();
    } catch (err: unknown) {
      setErrorMessage(`Error al registrar cuenta: ${err instanceof Error ? err.message : 'Error desconocido'}`);
    } finally {
      setIsSubmitting(false);
    }
  };

  return {
    searchTerm,
    setSearchTerm,
    workerTypeFilter,
    setWorkerTypeFilter,
    statusFilter,
    setStatusFilter,
    kpis,
    employees,
    requisitions,
    confrontaItems,
    selectedEmployee,
    setSelectedEmployee,
    kardexMovements,
    isLoadingKpis,
    isLoadingEmployees,
    isLoadingRequisitions,
    isLoadingConfronta,
    isSubmitting,
    errorMessage,
    fetchKpis,
    fetchEmployees,
    fetchRequisitions,
    fetchConfronta,
    handleOpenEmployeeDetail,
    handleCreateEmployee,
    handleTerminateEmployee,
    handleCreateRequisition,
    handleApproveRequisition,
    handleRegisterCandidate,
    handleHireCandidate,
    handleRegisterLicense,
    handleRegisterBankAccount,
  };
};
