export type PolicySeverity = 'MANDATORY' | 'CONDITIONAL' | 'STATUTORY_SAT' | 'AUDIT_POLICY';

export interface BusinessRuleItem {
  id: string;
  title: string;
  domain: string;
  summary: string;
  policyType: PolicySeverity;
  threshold?: string;
  operationalImpact: string;
  regulatoryReference?: string;
  titleEs?: string;
  domainEs?: string;
  summaryEs?: string;
  thresholdEs?: string;
  operationalImpactEs?: string;
  regulatoryReferenceEs?: string;
}

export function getLocalizedRule(rule: BusinessRuleItem, language: 'es' | 'en'): BusinessRuleItem {
  if (language === 'es') {
    return {
      ...rule,
      title: rule.titleEs || rule.title,
      domain: rule.domainEs || rule.domain,
      summary: rule.summaryEs || rule.summary,
      threshold: rule.thresholdEs || rule.threshold,
      operationalImpact: rule.operationalImpactEs || rule.operationalImpact,
      regulatoryReference: rule.regulatoryReferenceEs || rule.regulatoryReference,
    };
  }
  return {
    ...rule,
    title: rule.title,
    domain: rule.domain,
    summary: rule.summary,
    threshold: rule.threshold,
    operationalImpact: rule.operationalImpact,
    regulatoryReference: rule.regulatoryReference,
  };
}

export interface ScreenBusinessRules {
  screenKey: string;
  moduleName: string;
  domain: string;
  governingPolicySummary: string;
  rules: BusinessRuleItem[];
}
