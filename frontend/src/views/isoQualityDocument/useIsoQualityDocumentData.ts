import { useState, useEffect, useMemo, useCallback } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import type {
  IsoQualityDocumentDto,
  IsoRetentionPolicyDto,
  IsoUncontrolledCopyDto,
  PersonnelChecklistDto,
  PersonnelChecklistItemDto,
  DigitalAttachmentDto,
  TripDocumentDto,
  DispatchAuditEvaluationDto,
  IsoQualityKpisDto,
} from '../../types/modular-engine';
import type { IsoQualityDocumentTabId } from './types';

export function useIsoQualityDocumentData(initialCompanyId?: number) {
  const { user, availableCompanies } = useAuth();
  const actorName = user?.fullName || user?.username || '';
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    initialCompanyId || getActiveCompanyId() || 1
  );

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
      user?.roles?.some(
        (r: string) =>
          r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN'
      )
  );

  const companyOptions = useMemo(() => {
    if (!availableCompanies || availableCompanies.length === 0) {
      return [{ value: String(selectedCompanyId), label: `Empresa #${selectedCompanyId}` }];
    }
    return availableCompanies.map((c) => ({
      value: String(c.id),
      label: `${c.id} - ${c.name}`,
    }));
  }, [availableCompanies, selectedCompanyId]);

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

  const [activeTab, setActiveTab] = useState<IsoQualityDocumentTabId>('documentos');
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);

  const [kpis, setKpis] = useState<IsoQualityKpisDto | null>(null);
  const [documents, setDocuments] = useState<IsoQualityDocumentDto[]>([]);
  const [retentionPolicies, setRetentionPolicies] = useState<IsoRetentionPolicyDto[]>([]);
  const [uncontrolledCopies, setUncontrolledCopies] = useState<IsoUncontrolledCopyDto[]>([]);
  const [checklists, setChecklists] = useState<PersonnelChecklistDto[]>([]);
  const [checklistItems, setChecklistItems] = useState<PersonnelChecklistItemDto[]>([]);
  const [attachments, setAttachments] = useState<DigitalAttachmentDto[]>([]);
  const [tripDocuments, setTripDocuments] = useState<TripDocumentDto[]>([]);
  const [dispatchEvaluation, setDispatchEvaluation] = useState<DispatchAuditEvaluationDto | null>(null);

  const [searchTerm, setSearchTerm] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('');
  const [filterEntityType, setFilterEntityType] = useState<string>('UNIDAD');

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      const [
        kpiRes,
        docsRes,
        retRes,
        copiesRes,
        chkRes,
        itemsRes,
        attRes,
        tripRes,
      ] = await Promise.all([
        api.qualityDocuments.getKpis(selectedCompanyId),
        api.qualityDocuments.getDocuments(
          selectedCompanyId,
          statusFilter || undefined,
          searchTerm || undefined
        ),
        api.qualityDocuments.getRetentionPolicies(selectedCompanyId),
        api.qualityDocuments.getUncontrolledCopies(selectedCompanyId),
        api.qualityDocuments.getChecklists(selectedCompanyId),
        api.qualityDocuments.getChecklistItems(selectedCompanyId),
        api.qualityDocuments.getAttachments(
          filterEntityType || undefined,
          undefined,
          selectedCompanyId
        ),
        api.qualityDocuments.getTripDocuments(undefined, selectedCompanyId),
      ]);

      setKpis(kpiRes);
      setDocuments(docsRes);
      setRetentionPolicies(retRes);
      setUncontrolledCopies(copiesRes);
      setChecklists(chkRes);
      setChecklistItems(itemsRes);
      setAttachments(attRes);
      setTripDocuments(tripRes);
    } catch (err: any) {
      setError(err?.message || 'Error cargando datos de Gestión Documental ISO');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId, statusFilter, searchTerm, filterEntityType]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  return {
    actorName,
    selectedCompanyId,
    handleCompanyChange,
    isPlatformOwner,
    companyOptions,
    activeTab,
    setActiveTab,
    loading,
    error,
    setError,
    kpis,
    documents,
    retentionPolicies,
    uncontrolledCopies,
    checklists,
    checklistItems,
    attachments,
    tripDocuments,
    dispatchEvaluation,
    setDispatchEvaluation,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    filterEntityType,
    setFilterEntityType,
    loadData,
  };
}
