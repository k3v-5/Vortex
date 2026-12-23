import { useState } from 'react';
import { api } from '../../api/client';
import {
  EmployeeMedicalDisabilityDto,
  CreateImssAffiliationMovementRequest,
  CreateMedicalDisabilityRequest,
  CreateOperatorSalaryCategoryRequest,
  CreateAlimonyPensionOrderRequest,
} from '../../types/modular-engine';

export function useImssLaborAffiliationOperations(
  loadData: () => void,
  setError?: (err: string | null) => void
) {
  const [selectedMovementIds, setSelectedMovementIds] = useState<number[]>([]);

  const [isMovementModalOpen, setIsMovementModalOpen] = useState<boolean>(false);
  const [isDisabilityModalOpen, setIsDisabilityModalOpen] = useState<boolean>(false);
  const [isAuditModalOpen, setIsAuditModalOpen] = useState<boolean>(false);
  const [selectedDisability, setSelectedDisability] = useState<EmployeeMedicalDisabilityDto | null>(null);
  const [isCategoryModalOpen, setIsCategoryModalOpen] = useState<boolean>(false);
  const [isAlimonyModalOpen, setIsAlimonyModalOpen] = useState<boolean>(false);

  const [movementForm, setMovementForm] = useState<CreateImssAffiliationMovementRequest>({
    employeeId: 0,
    employeeCode: '',
    employeeFullName: '',
    nss: '',
    curp: '',
    rfc: '',
    movementType: 'ALTA',
    dailyIntegratedSalary: 0,
    baseSalary: 0,
    employerRegistration: '',
    notes: '',
  });

  const [disabilityForm, setDisabilityForm] = useState<CreateMedicalDisabilityRequest>({
    employeeId: 0,
    employeeCode: '',
    employeeFullName: '',
    certificateFolio: '',
    disabilityBranch: '',
    disabilityType: 'INICIAL',
    disabilityPercentage: 0,
    startDate: new Date().toISOString().split('T')[0],
    endDate: new Date(Date.now() + 7 * 86400000).toISOString().split('T')[0],
    daysSubsidized: 0,
    isSt7Approved: false,
    medicalUnit: '',
    doctorLicense: '',
    observations: '',
  });

  const [categoryForm, setCategoryForm] = useState<CreateOperatorSalaryCategoryRequest>({
    categoryCode: '',
    categoryName: '',
    tripType: 'FULL_DOBLE',
    baseDailySalary: 0,
    performanceBonusPercentage: 0,
    minimumExperienceYears: 3,
    observations: '',
  });

  const [alimonyForm, setAlimonyForm] = useState<CreateAlimonyPensionOrderRequest>({
    employeeId: 0,
    employeeCode: '',
    employeeFullName: '',
    courtFileNumber: '',
    judicialAuthority: '',
    beneficiaryName: '',
    beneficiaryRfc: '',
    beneficiaryBank: '',
    beneficiaryClabe: '',
    pensionCalculationType: '',
    percentageOrAmount: 0,
    appliesToBonuses: true,
    orderStartDate: new Date().toISOString().split('T')[0],
    observations: '',
  });

  const handleCreateMovement = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.imssAffiliation.createMovement(movementForm);
      setIsMovementModalOpen(false);
      loadData();
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al registrar movimiento afiliatorio.');
    }
  };

  const handleGenerateIdseBatch = async () => {
    if (selectedMovementIds.length === 0) {
      setError?.('Seleccione al menos un movimiento para emitir el lote IDSE.');
      return;
    }
    try {
      await api.imssAffiliation.generateIdseBatch(selectedMovementIds);
      setSelectedMovementIds([]);
      loadData();
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al generar lote IDSE.');
    }
  };

  const handleCreateDisability = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.imssAffiliation.createDisability(disabilityForm);
      setIsDisabilityModalOpen(false);
      loadData();
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al registrar certificado de incapacidad médica.');
    }
  };

  const handleAuditDisability = async (isApproved: boolean, hasSt7: boolean) => {
    if (!selectedDisability) return;
    try {
      await api.imssAffiliation.auditDisability(selectedDisability.id, {
        isApproved,
        hasSt7,
        observations: isApproved ? 'Dictaminado y auditado para nómina' : 'Certificado rechazado por auditoría médica',
      });
      setIsAuditModalOpen(false);
      setSelectedDisability(null);
      loadData();
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al auditar incapacidad médica.');
    }
  };

  const handleCreateCategory = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.imssAffiliation.createSalaryCategory(categoryForm);
      setIsCategoryModalOpen(false);
      loadData();
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al registrar categoría salarial.');
    }
  };

  const handleCreateAlimony = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.imssAffiliation.createAlimonyOrder(alimonyForm);
      setIsAlimonyModalOpen(false);
      loadData();
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al registrar mandato judicial de pensión alimenticia.');
    }
  };

  return {
    selectedMovementIds,
    setSelectedMovementIds,
    isMovementModalOpen,
    setIsMovementModalOpen,
    isDisabilityModalOpen,
    setIsDisabilityModalOpen,
    isAuditModalOpen,
    setIsAuditModalOpen,
    selectedDisability,
    setSelectedDisability,
    isCategoryModalOpen,
    setIsCategoryModalOpen,
    isAlimonyModalOpen,
    setIsAlimonyModalOpen,
    movementForm,
    setMovementForm,
    disabilityForm,
    setDisabilityForm,
    categoryForm,
    setCategoryForm,
    alimonyForm,
    setAlimonyForm,
    handleCreateMovement,
    handleGenerateIdseBatch,
    handleCreateDisability,
    handleAuditDisability,
    handleCreateCategory,
    handleCreateAlimony,
  };
}
