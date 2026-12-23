import { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import {
  SystemAdministrationKpisDto,
  SystemModuleItemDto,
  SecurityProfileRoleDto,
  ScreenPonderationWeightDto,
  SystemBroadcastNoticeDto,
  TechnicalDocumentationDto,
  PageVisitAuditLogDto,
  CompanyConfigurationParameterDto,
  WorkflowActiveValidationRuleDto,
  StatusColorPaletteSchemeDto,
} from './types';

export const useSystemAdminData = (selectedCompanyId: number) => {
  const [kpis, setKpis] = useState<SystemAdministrationKpisDto>({
    totalActiveModulesCount: 0,
    registeredSecurityProfilesCount: 0,
    activeSystemNoticesCount: 0,
    todayPageVisitsCount: 0,
    activeValidationRulesCount: 0,
  });

  const [modules, setModules] = useState<SystemModuleItemDto[]>([]);
  const [securityProfiles, setSecurityProfiles] = useState<SecurityProfileRoleDto[]>([]);
  const [screenPonderations, setScreenPonderations] = useState<ScreenPonderationWeightDto[]>([]);
  const [notices, setNotices] = useState<SystemBroadcastNoticeDto[]>([]);
  const [technicalDocs, setTechnicalDocs] = useState<TechnicalDocumentationDto[]>([]);
  const [pageVisits, setPageVisits] = useState<PageVisitAuditLogDto[]>([]);
  const [parameters, setParameters] = useState<CompanyConfigurationParameterDto[]>([]);
  const [validationRules, setValidationRules] = useState<WorkflowActiveValidationRuleDto[]>([]);
  const [statusColors, setStatusColors] = useState<StatusColorPaletteSchemeDto[]>([]);
  const [isLoading, setIsLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);

  const loadData = useCallback(async () => {
    setIsLoading(true);
    setError(null);
    try {
      const [
        kpiRes,
        modRes,
        profRes,
        pondRes,
        notRes,
        docRes,
        visRes,
        paramRes,
        valRes,
        colRes,
      ] = await Promise.allSettled([
        api.systemAdministration.getKpis(),
        api.systemAdministration.getModules(),
        api.systemAdministration.getSecurityProfiles(),
        api.systemAdministration.getScreenPonderations(),
        api.systemAdministration.getNotices(),
        api.systemAdministration.getTechnicalDocumentation(),
        api.systemAdministration.getPageVisits(25),
        api.systemAdministration.getParameters(),
        api.systemAdministration.getValidationRules(),
        api.systemAdministration.getStatusColors(),
      ]);

      if (kpiRes.status === 'fulfilled' && kpiRes.value) setKpis(kpiRes.value);
      if (modRes.status === 'fulfilled' && modRes.value) setModules(modRes.value);
      if (profRes.status === 'fulfilled' && profRes.value) setSecurityProfiles(profRes.value);
      if (pondRes.status === 'fulfilled' && pondRes.value) setScreenPonderations(pondRes.value);
      if (notRes.status === 'fulfilled' && notRes.value) setNotices(notRes.value);
      if (docRes.status === 'fulfilled' && docRes.value) setTechnicalDocs(docRes.value);
      if (visRes.status === 'fulfilled' && visRes.value) setPageVisits(visRes.value);
      if (paramRes.status === 'fulfilled' && paramRes.value) setParameters(paramRes.value);
      if (valRes.status === 'fulfilled' && valRes.value) setValidationRules(valRes.value);
      if (colRes.status === 'fulfilled' && colRes.value) setStatusColors(colRes.value);
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos de administración del sistema');
    } finally {
      setIsLoading(false);
    }
  }, []);

  useEffect(() => {
    loadData();
  }, [selectedCompanyId, loadData]);

  return {
    kpis,
    modules,
    securityProfiles,
    screenPonderations,
    notices,
    technicalDocs,
    pageVisits,
    parameters,
    validationRules,
    statusColors,
    isLoading,
    error,
    setError,
    loadData,
  };
};
