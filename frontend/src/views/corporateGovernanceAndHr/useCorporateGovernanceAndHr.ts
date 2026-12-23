import { useState, useEffect, useMemo, useCallback } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  CorporateGovernanceKpisDto,
  CorporateShareholderDto,
  CorporateCompanyGroupDto,
  CompanyParameterSettingDto,
  OperatingBaseParameterDto,
  OperatingBaseDto,
  CorporateDepartmentDto,
  CorporateJobPositionDto,
  PersonnelRequisitionDto,
  PersonnelChecklistSectionDto,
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
  initialBaseParam,
  initialOperatingBase,
  initialDepartment,
  initialJobPosition,
  initialPersonnelRequisition,
  initialRequisitionEvidence,
  initialChecklistSection,
  initialChecklistItem,
} from './corporateGovernanceAndHrTypes';
import { useCorporateGovernanceOperations } from './useCorporateGovernanceOperations';

export function useCorporateGovernanceAndHr(initialCompanyId?: number) {
  const { user, availableCompanies } = useAuth();
  const actorName = user?.fullName || user?.username || '';
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    initialCompanyId || user?.activeCompanyId || getActiveCompanyId() || 1
  );

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const [activeTab, setActiveTab] = useState<string>('accionistas_consorcios');
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [kpis, setKpis] = useState<CorporateGovernanceKpisDto | null>(null);

  const [shareholders, setShareholders] = useState<CorporateShareholderDto[]>([]);
  const [companyGroups, setCompanyGroups] = useState<CorporateCompanyGroupDto[]>([]);
  const [companyParameters, setCompanyParameters] = useState<CompanyParameterSettingDto[]>([]);
  const [baseParameters, setBaseParameters] = useState<OperatingBaseParameterDto[]>([]);
  const [operatingBases, setOperatingBases] = useState<OperatingBaseDto[]>([]);
  const [departments, setDepartments] = useState<CorporateDepartmentDto[]>([]);
  const [jobPositions, setJobPositions] = useState<CorporateJobPositionDto[]>([]);
  const [requisitions, setRequisitions] = useState<PersonnelRequisitionDto[]>([]);
  const [checklists, setChecklists] = useState<PersonnelChecklistSectionDto[]>([]);

  const [isShareholderModalOpen, setIsShareholderModalOpen] = useState(false);
  const [isGroupModalOpen, setIsGroupModalOpen] = useState(false);
  const [isParamModalOpen, setIsParamModalOpen] = useState(false);
  const [isBaseModalOpen, setIsBaseModalOpen] = useState(false);
  const [isDeptModalOpen, setIsDeptModalOpen] = useState(false);
  const [isPositionModalOpen, setIsPositionModalOpen] = useState(false);
  const [isRequisitionModalOpen, setIsRequisitionModalOpen] = useState(false);
  const [isEvidenceModalOpen, setIsEvidenceModalOpen] = useState(false);
  const [selectedReqId, setSelectedReqId] = useState<number | null>(null);
  const [isSectionModalOpen, setIsSectionModalOpen] = useState(false);
  const [isItemModalOpen, setIsItemModalOpen] = useState(false);

  const [newShareholder, setNewShareholder] = useState<CreateCorporateShareholderRequest>(initialShareholder);
  const [newGroup, setNewGroup] = useState<CreateCorporateCompanyGroupRequest>(initialCompanyGroup);
  const [newParam, setNewParam] = useState<SaveCompanyParameterSettingRequest>(initialCompanyParam);
  const [newBaseParam, setNewBaseParam] = useState<SaveOperatingBaseParameterRequest>(initialBaseParam);
  const [newBase, setNewBase] = useState<CreateOperatingBaseRequest>(initialOperatingBase);
  const [newDept, setNewDept] = useState<CreateCorporateDepartmentRequest>(initialDepartment);
  const [newPosition, setNewPosition] = useState<CreateCorporateJobPositionRequest>(initialJobPosition);
  const [newRequisition, setNewRequisition] = useState<CreatePersonnelRequisitionRequest>(initialPersonnelRequisition);
  const [newEvidence, setNewEvidence] = useState<AttachRequisitionEvidenceRequest>(initialRequisitionEvidence);
  const [newSection, setNewSection] = useState<CreatePersonnelChecklistSectionRequest>(initialChecklistSection);
  const [newItem, setNewItem] = useState<CreatePersonnelChecklistItemRequest>(initialChecklistItem);

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [kpiRes, shRes, grpRes, paramRes, baseParamRes, basesRes, deptsRes, posRes, reqsRes, chkRes] = await Promise.all([
        api.corporateGovernance.getKpis(),
        api.corporateGovernance.getShareholders(),
        api.corporateGovernance.getCompanyGroups(),
        api.corporateGovernance.getCompanyParameters(),
        api.corporateGovernance.getBaseParameters(),
        api.corporateGovernance.getOperatingBases(),
        api.corporateGovernance.getDepartments(),
        api.corporateGovernance.getJobPositions(),
        api.corporateGovernance.getRequisitions(),
        api.corporateGovernance.getChecklists(),
      ]);

      setKpis(kpiRes);
      setShareholders(shRes);
      setCompanyGroups(grpRes);
      setCompanyParameters(paramRes);
      setBaseParameters(baseParamRes);
      setOperatingBases(basesRes);
      setDepartments(deptsRes);
      setJobPositions(posRes);
      setRequisitions(reqsRes);
      setChecklists(chkRes);

      if (basesRes.length > 0) {
        setNewBaseParam((prev) => ({ ...prev, baseId: basesRes[0].id }));
        setNewRequisition((prev) => ({ ...prev, baseId: basesRes[0].id }));
      }
      if (deptsRes.length > 0) {
        setNewPosition((prev) => ({ ...prev, departmentId: deptsRes[0].id }));
        setNewRequisition((prev) => ({ ...prev, departmentId: deptsRes[0].id }));
      }
      if (posRes.length > 0) {
        setNewRequisition((prev) => ({ ...prev, jobPositionId: posRes[0].id }));
      }
      if (chkRes.length > 0) {
        setNewItem((prev) => ({ ...prev, sectionId: chkRes[0].id }));
        if (chkRes[0].items.length > 0) {
          setNewEvidence((prev) => ({ ...prev, checklistItemId: chkRes[0].items[0].id }));
        }
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error cargando gobernanza corporativa');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    loadData();
  }, [loadData, selectedCompanyId]);

  const operations = useCorporateGovernanceOperations({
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
  });

  const companyOptions = useMemo(() => {
    if (availableCompanies && availableCompanies.length > 0) {
      return availableCompanies.map((c) => ({
        value: String(c.id),
        label: `${c.id} - ${c.name || `Empresa ${c.id}`}`,
      }));
    }
    return [{ value: String(selectedCompanyId), label: `Empresa ${selectedCompanyId}` }];
  }, [availableCompanies, selectedCompanyId]);

  const currentCompanyName = useMemo(() => {
    const found = companyOptions.find((c) => c.value === String(selectedCompanyId));
    return found?.label || `Empresa ${selectedCompanyId}`;
  }, [companyOptions, selectedCompanyId]);

  return {
    isPlatformOwner,
    selectedCompanyId,
    handleCompanyChange,
    companyOptions,
    currentCompanyName,
    activeTab,
    setActiveTab,
    loading,
    error,
    setError,
    loadData,
    kpis,
    shareholders,
    companyGroups,
    companyParameters,
    baseParameters,
    operatingBases,
    departments,
    jobPositions,
    requisitions,
    checklists,
    isShareholderModalOpen,
    setIsShareholderModalOpen,
    isGroupModalOpen,
    setIsGroupModalOpen,
    isParamModalOpen,
    setIsParamModalOpen,
    isBaseModalOpen,
    setIsBaseModalOpen,
    isDeptModalOpen,
    setIsDeptModalOpen,
    isPositionModalOpen,
    setIsPositionModalOpen,
    isRequisitionModalOpen,
    setIsRequisitionModalOpen,
    isEvidenceModalOpen,
    setIsEvidenceModalOpen,
    selectedReqId,
    setSelectedReqId,
    isSectionModalOpen,
    setIsSectionModalOpen,
    isItemModalOpen,
    setIsItemModalOpen,
    newShareholder,
    setNewShareholder,
    newGroup,
    setNewGroup,
    newParam,
    setNewParam,
    newBaseParam,
    setNewBaseParam,
    newBase,
    setNewBase,
    newDept,
    setNewDept,
    newPosition,
    setNewPosition,
    newRequisition,
    setNewRequisition,
    newEvidence,
    setNewEvidence,
    newSection,
    setNewSection,
    newItem,
    setNewItem,
    ...operations,
  };
}
