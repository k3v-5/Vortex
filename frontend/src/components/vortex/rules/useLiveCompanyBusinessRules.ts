import { useEffect, useState } from 'react';
import { fetchWithAuth, getActiveCompanyId } from '../../../api/baseClient';
import type { BusinessRuleItem } from './types';

interface LiveCompanyBusinessRuleDto {
  id: number;
  companyId: number;
  ruleCode: string;
  ruleName: string;
  domainCategory: string;
  isActive: boolean;
  lastModifiedReason?: string | null;
}

export function useLiveCompanyBusinessRules(
  isOpen: boolean,
  language: 'es' | 'en'
): BusinessRuleItem[] {
  const [liveRules, setLiveRules] = useState<BusinessRuleItem[]>([]);

  useEffect(() => {
    if (!isOpen) return;
    let active = true;
    const companyId = getActiveCompanyId();
    const query = companyId > 0 ? `?companyId=${companyId}` : '';

    fetchWithAuth(`/corporate-governance/business-rules${query}`)
      .then((res) => (res.ok ? res.json() : []))
      .then((data: unknown) => {
        if (!active || !Array.isArray(data)) return;
        const mapped: BusinessRuleItem[] = (data as LiveCompanyBusinessRuleDto[])
          .filter((r) => r.isActive && r.ruleCode)
          .map((r) => ({
            id: r.ruleCode,
            title: r.ruleName,
            titleEs: r.ruleName,
            domain: r.domainCategory,
            domainEs: r.domainCategory,
            summary:
              r.lastModifiedReason ||
              (language === 'en'
                ? 'Active company operational rule.'
                : 'Regla operativa activa configurada para la empresa.'),
            summaryEs:
              r.lastModifiedReason || 'Regla operativa activa configurada para la empresa.',
            policyType: 'MANDATORY',
            operationalImpact:
              language === 'en'
                ? 'Enforced directly from company configuration.'
                : 'Aplicada directamente desde la configuración de la empresa.',
            operationalImpactEs: 'Aplicada directamente desde la configuración de la empresa.',
          }));
        setLiveRules(mapped);
      })
      .catch(() => {
        if (active) setLiveRules([]);
      });

    return () => {
      active = false;
    };
  }, [isOpen, language]);

  return liveRules;
}
