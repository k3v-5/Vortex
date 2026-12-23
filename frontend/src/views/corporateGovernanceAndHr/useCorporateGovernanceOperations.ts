import React from 'react';
import { api } from '../../api/client';
import {
  CreateCorporateShareholderRequest,
  CreateCorporateCompanyGroupRequest,
  SaveCompanyParameterSettingRequest,
  SaveOperatingBaseParameterRequest,
  CreateOperatingBaseRequest,
  CreateCorporateDepartmentRequest,
  CreateCorporateJobPositionRequest,
  CreatePersonnelRequisitionRequest,
  AttachRequisitionEvidenceRequest,
  CreatePersonnelChecklistSectionRequest,
  CreatePersonnelChecklistItemRequest,
} from '../../types/modular-engine';
import {
  initialShareholder,
  initialCompanyGroup,
  initialCompanyParam,
  initialOperatingBase,
  initialDepartment,
  initialJobPosition,
  initialPersonnelRequisition,
  initialRequisitionEvidence,
  initialChecklistSection,
  initialChecklistItem,
} from './corporateGovernanceAndHrTypes';

export interface CorporateGovernanceOperationsProps {
  loadData: () => Promise<void>;
  actorName: string;
  newShareholder: CreateCorporateShareholderRequest;
  setNewShareholder: React.Dispatch<React.SetStateAction<CreateCorporateShareholderRequest>>;
  setIsShareholderModalOpen: (v: boolean) => void;
  newGroup: CreateCorporateCompanyGroupRequest;
  setNewGroup: React.Dispatch<React.SetStateAction<CreateCorporateCompanyGroupRequest>>;
  setIsGroupModalOpen: (v: boolean) => void;
  newParam: SaveCompanyParameterSettingRequest;
  setNewParam: React.Dispatch<React.SetStateAction<SaveCompanyParameterSettingRequest>>;
  setIsParamModalOpen: (v: boolean) => void;
  newBaseParam: SaveOperatingBaseParameterRequest;
  newBase: CreateOperatingBaseRequest;
  setNewBase: React.Dispatch<React.SetStateAction<CreateOperatingBaseRequest>>;
  setIsBaseModalOpen: (v: boolean) => void;
  newDept: CreateCorporateDepartmentRequest;
  setNewDept: React.Dispatch<React.SetStateAction<CreateCorporateDepartmentRequest>>;
  setIsDeptModalOpen: (v: boolean) => void;
  newPosition: CreateCorporateJobPositionRequest;
  setNewPosition: React.Dispatch<React.SetStateAction<CreateCorporateJobPositionRequest>>;
  setIsPositionModalOpen: (v: boolean) => void;
  newRequisition: CreatePersonnelRequisitionRequest;
  setNewRequisition: React.Dispatch<React.SetStateAction<CreatePersonnelRequisitionRequest>>;
  setIsRequisitionModalOpen: (v: boolean) => void;
  selectedReqId: number | null;
  newEvidence: AttachRequisitionEvidenceRequest;
  setNewEvidence: React.Dispatch<React.SetStateAction<AttachRequisitionEvidenceRequest>>;
  setIsEvidenceModalOpen: (v: boolean) => void;
  newSection: CreatePersonnelChecklistSectionRequest;
  setNewSection: React.Dispatch<React.SetStateAction<CreatePersonnelChecklistSectionRequest>>;
  setIsSectionModalOpen: (v: boolean) => void;
  newItem: CreatePersonnelChecklistItemRequest;
  setNewItem: React.Dispatch<React.SetStateAction<CreatePersonnelChecklistItemRequest>>;
  setIsItemModalOpen: (v: boolean) => void;
}

export function useCorporateGovernanceOperations(props: CorporateGovernanceOperationsProps) {
  const {
    loadData,
    actorName,
    newShareholder,
    setNewShareholder,
    setIsShareholderModalOpen,
    newGroup,
    setNewGroup,
    setIsGroupModalOpen,
    newParam,
    setNewParam,
    setIsParamModalOpen,
    newBaseParam,
    newBase,
    setNewBase,
    setIsBaseModalOpen,
    newDept,
    setNewDept,
    setIsDeptModalOpen,
    newPosition,
    setNewPosition,
    setIsPositionModalOpen,
    newRequisition,
    setNewRequisition,
    setIsRequisitionModalOpen,
    selectedReqId,
    newEvidence,
    setNewEvidence,
    setIsEvidenceModalOpen,
    newSection,
    setNewSection,
    setIsSectionModalOpen,
    newItem,
    setNewItem,
    setIsItemModalOpen,
  } = props;

  const [actionError, setActionError] = React.useState<string | null>(null);

  const handleCreateShareholder = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.corporateGovernance.createShareholder(newShareholder);
      setIsShareholderModalOpen(false);
      setNewShareholder(initialShareholder);
      loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error creando accionista');
    }
  };

  const handleCreateGroup = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.corporateGovernance.createCompanyGroup(newGroup);
      setIsGroupModalOpen(false);
      setNewGroup(initialCompanyGroup);
      loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error creando grupo corporativo');
    }
  };

  const handleSaveParam = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.corporateGovernance.saveCompanyParameter(newParam);
      setIsParamModalOpen(false);
      setNewParam(initialCompanyParam);
      loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error guardando parámetro de empresa');
    }
  };

  const handleSaveBaseParam = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.corporateGovernance.saveBaseParameter(newBaseParam);
      loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error guardando parámetro de base');
    }
  };

  const handleCreateBase = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.corporateGovernance.createOperatingBase(newBase);
      setIsBaseModalOpen(false);
      setNewBase(initialOperatingBase);
      loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error creando base operativa');
    }
  };

  const handleCreateDept = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.corporateGovernance.createDepartment(newDept);
      setIsDeptModalOpen(false);
      setNewDept(initialDepartment);
      loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error creando departamento');
    }
  };

  const handleCreatePosition = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.corporateGovernance.createJobPosition(newPosition);
      setIsPositionModalOpen(false);
      setNewPosition(initialJobPosition);
      loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error creando puesto de trabajo');
    }
  };

  const handleCreateRequisition = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.corporateGovernance.createRequisition(newRequisition);
      setIsRequisitionModalOpen(false);
      setNewRequisition(initialPersonnelRequisition);
      loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error creando requisición');
    }
  };

  const handleApproveHr = async (reqId: number) => {
    setActionError(null);
    try {
      await api.corporateGovernance.approveByHr(reqId, {
        approverName: actorName || 'Coordinador RH',
      });
      loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error aprobando requisición');
    }
  };

  const handleApproveDirector = async (reqId: number) => {
    setActionError(null);
    try {
      await api.corporateGovernance.approveByDirector(reqId, {
        approverName: actorName || 'Director General',
      });
      loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error aprobando requisición');
    }
  };

  const handleRejectRequisition = async (reqId: number) => {
    const rejectionReason = prompt('Motivo del rechazo de la requisición:');
    if (!rejectionReason) return;
    setActionError(null);
    try {
      await api.corporateGovernance.rejectRequisition(reqId, {
        approverName: actorName || 'Auditor RH',
        rejectionReason,
      });
      loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error rechazando requisición');
    }
  };

  const handleAttachEvidence = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedReqId) return;
    setActionError(null);
    try {
      await api.corporateGovernance.attachEvidence(selectedReqId, newEvidence);
      setIsEvidenceModalOpen(false);
      setNewEvidence(initialRequisitionEvidence);
      loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error adjuntando evidencia');
    }
  };

  const handleCreateSection = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.corporateGovernance.createChecklistSection(newSection);
      setIsSectionModalOpen(false);
      setNewSection(initialChecklistSection);
      loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error creando sección de checklist');
    }
  };

  const handleCreateItem = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.corporateGovernance.createChecklistItem(newItem);
      setIsItemModalOpen(false);
      setNewItem(initialChecklistItem);
      loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error creando requisito de checklist');
    }
  };

  return {
    actionError,
    setActionError,
    handleCreateShareholder,
    handleCreateGroup,
    handleSaveParam,
    handleSaveBaseParam,
    handleCreateBase,
    handleCreateDept,
    handleCreatePosition,
    handleCreateRequisition,
    handleApproveHr,
    handleApproveDirector,
    handleRejectRequisition,
    handleAttachEvidence,
    handleCreateSection,
    handleCreateItem,
  };
}
