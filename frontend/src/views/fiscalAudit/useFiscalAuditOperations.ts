import { useState, useEffect, useCallback } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  SatDownloadRequestDto,
  FiscalReconciliationDto,
  SatBlacklistRecordDto,
  FiscalRiskAssessmentDto,
  FiscalReconciliationItemDto,
} from '../../types/modular-engine';
import { FiscalAuditTabId } from './types';

export function useFiscalAuditOperations(initialCompanyId?: number) {
  const { user, activeCompanyId, availableCompanies, switchCompany } = useAuth();
  const actorName = user?.fullName || user?.username || '';
  const [activeTab, setActiveTab] = useState<FiscalAuditTabId>('reconciliation');
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    initialCompanyId || activeCompanyId || getActiveCompanyId()
  );

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
      user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  useEffect(() => {
    if (initialCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const [isLoading, setIsLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);

  const [reconciliations, setReconciliations] = useState<FiscalReconciliationDto[]>([]);
  const [activeReconciliation, setActiveReconciliation] = useState<FiscalReconciliationDto | null>(null);
  const [selectedItemDetail, setSelectedItemDetail] = useState<FiscalReconciliationItemDto | null>(null);

  const [downloadRequests, setDownloadRequests] = useState<SatDownloadRequestDto[]>([]);
  const [isDownloadModalOpen, setIsDownloadModalOpen] = useState<boolean>(false);
  const [newRequestType, setNewRequestType] = useState<string>('METADATA');
  const [newDirection, setNewDirection] = useState<string>('RECIBIDOS');

  const [blacklistRecords, setBlacklistRecords] = useState<SatBlacklistRecordDto[]>([]);
  const [isBlacklistModalOpen, setIsBlacklistModalOpen] = useState<boolean>(false);
  const [newBlacklistRfc, setNewBlacklistRfc] = useState<string>('');
  const [newBlacklistLegalName, setNewBlacklistLegalName] = useState<string>('');
  const [newBlacklistType, setNewBlacklistType] = useState<string>('ART_69B_EFOS');
  const [newBlacklistSituation, setNewBlacklistSituation] = useState<string>('PRESUNTO');

  const [auditRfc, setAuditRfc] = useState<string>('');
  const [auditVendorName, setAuditVendorName] = useState<string>('');
  const [auditVendorResult, setAuditVendorResult] = useState<FiscalRiskAssessmentDto | null>(null);

  const loadData = useCallback(async () => {
    setIsLoading(true);
    setError(null);
    try {
      if (activeTab === 'reconciliation') {
        const data = await api.getFiscalReconciliations(selectedCompanyId);
        setReconciliations(data);
        if (data.length > 0 && !activeReconciliation) {
          const detailed = await api.getFiscalReconciliationById(data[0].id);
          setActiveReconciliation(detailed);
        }
      } else if (activeTab === 'downloads') {
        const data = await api.getSatDownloadRequests(selectedCompanyId);
        setDownloadRequests(data);
      } else if (activeTab === 'blacklist') {
        const data = await api.getSatBlacklist();
        setBlacklistRecords(data);
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error cargando datos de auditoría fiscal.');
    } finally {
      setIsLoading(false);
    }
  }, [activeTab, selectedCompanyId, activeReconciliation]);

  useEffect(() => {
    loadData();
  }, [selectedCompanyId, activeTab, loadData]);

  const handleCompanyChange = (val: string | number) => {
    const id = Number(val);
    setSelectedCompanyId(id);
    setActiveCompanyId(id);
    switchCompany(id);
  };

  const handleRunReconciliation = async () => {
    setIsLoading(true);
    setError(null);
    try {
      const now = new Date();
      const rec = await api.runFiscalReconciliation({
        companyId: selectedCompanyId,
        fiscalYear: now.getFullYear(),
        fiscalMonth: now.getMonth() + 1,
        direction: 'RECIBIDOS',
        executedBy: actorName,
      });
      setReconciliations([rec, ...reconciliations]);
      setActiveReconciliation(rec);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al ejecutar conciliación.');
    } finally {
      setIsLoading(false);
    }
  };

  const handleEvaluatePolicy = async () => {
    if (!activeReconciliation) return;
    setIsLoading(true);
    setError(null);
    try {
      const updated = await api.evaluateFiscalReconciliation(activeReconciliation.id);
      setActiveReconciliation(updated);
      setReconciliations(reconciliations.map((r) => (r.id === updated.id ? updated : r)));
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al evaluar conciliación.');
    } finally {
      setIsLoading(false);
    }
  };

  const handleAuditVendor = async () => {
    if (!auditRfc) return;
    setIsLoading(true);
    setError(null);
    try {
      const res = await api.auditVendorRisk({
        companyId: selectedCompanyId,
        rfc: auditRfc.trim().toUpperCase(),
        businessName: auditVendorName.trim(),
        auditorUser: actorName,
      });
      setAuditVendorResult(res);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al auditar proveedor.');
    } finally {
      setIsLoading(false);
    }
  };

  const handleCreateDownloadRequest = async () => {
    setIsLoading(true);
    setError(null);
    try {
      const now = new Date();
      const start = new Date(now.getFullYear(), now.getMonth(), 1).toISOString();
      const end = now.toISOString();

      await api.createSatDownloadRequest({
        companyId: selectedCompanyId,
        requestType: newRequestType,
        direction: newDirection,
        startDateUtc: start,
        endDateUtc: end,
        createdBy: actorName,
      });
      setIsDownloadModalOpen(false);
      await loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al crear solicitud de descarga.');
    } finally {
      setIsLoading(false);
    }
  };

  const handleRegisterBlacklist = async () => {
    if (!newBlacklistRfc || !newBlacklistLegalName) return;
    setIsLoading(true);
    setError(null);
    try {
      await api.registerSatBlacklist({
        rfc: newBlacklistRfc.trim().toUpperCase(),
        legalName: newBlacklistLegalName.trim(),
        listType: newBlacklistType,
        taxpayerSituation: newBlacklistSituation,
        dofPublicationDateUtc: new Date().toISOString(),
        satPortalPublicationDateUtc: new Date().toISOString(),
        createdBy: actorName,
      });
      setIsBlacklistModalOpen(false);
      setNewBlacklistRfc('');
      setNewBlacklistLegalName('');
      await loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al registrar lista negra.');
    } finally {
      setIsLoading(false);
    }
  };

  return {
    activeTab,
    setActiveTab,
    selectedCompanyId,
    availableCompanies,
    isPlatformOwner,
    handleCompanyChange,
    isLoading,
    error,
    setError,
    loadData,
    reconciliations,
    activeReconciliation,
    setActiveReconciliation,
    selectedItemDetail,
    setSelectedItemDetail,
    downloadRequests,
    isDownloadModalOpen,
    setIsDownloadModalOpen,
    newRequestType,
    setNewRequestType,
    newDirection,
    setNewDirection,
    blacklistRecords,
    isBlacklistModalOpen,
    setIsBlacklistModalOpen,
    newBlacklistRfc,
    setNewBlacklistRfc,
    newBlacklistLegalName,
    setNewBlacklistLegalName,
    newBlacklistType,
    setNewBlacklistType,
    newBlacklistSituation,
    setNewBlacklistSituation,
    auditRfc,
    setAuditRfc,
    auditVendorName,
    setAuditVendorName,
    auditVendorResult,
    handleRunReconciliation,
    handleEvaluatePolicy,
    handleAuditVendor,
    handleCreateDownloadRequest,
    handleRegisterBlacklist,
  };
}
