import React, { useState, useMemo } from 'react';
import {
  ShieldCheck,
  Info,
  CheckCircle2,
  Search,
  X,
  FileCheck,
} from 'lucide-react';
import { VortexThemeTokens } from '../vortex-tokens';
import { useVortexTheme } from '../VortexThemeContext';
import { useVortexI18n } from '../VortexI18nContext';
import { PolicySeverity } from './types';
import { getBusinessRulesForScreen } from './getBusinessRulesForScreen';
import { useLiveCompanyBusinessRules } from './useLiveCompanyBusinessRules';

export interface VortexBusinessRulesModalProps {
  isOpen: boolean;
  onClose: () => void;
  screenKey: string;
  moduleTitle?: string;
  domain?: string;
  tokens?: VortexThemeTokens;
}

export const VortexBusinessRulesModal: React.FC<VortexBusinessRulesModalProps> = ({
  isOpen,
  onClose,
  screenKey,
  moduleTitle,
  domain,
  tokens: propTokens,
}) => {
  const { tokens: ctxTokens } = useVortexTheme();
  const tokens = propTokens || ctxTokens;
  const { t, language } = useVortexI18n();

  const [searchQuery, setSearchQuery] = useState('');
  const [selectedFilter, setSelectedFilter] = useState<'ALL' | PolicySeverity>('ALL');
  const liveRules = useLiveCompanyBusinessRules(isOpen, language);

  const ruleSet = useMemo(() => {
    const base = getBusinessRulesForScreen(screenKey, domain, moduleTitle, language);
    if (liveRules.length === 0) return base;
    const existingIds = new Set(base.rules.map((r) => r.id.toUpperCase()));
    const extra = liveRules.filter((r) => !existingIds.has(r.id.toUpperCase()));
    return extra.length > 0 ? { ...base, rules: [...extra, ...base.rules] } : base;
  }, [screenKey, domain, moduleTitle, language, liveRules]);

  const filteredRules = useMemo(() => {
    return ruleSet.rules.filter((rule) => {
      const matchesFilter = selectedFilter === 'ALL' || rule.policyType === selectedFilter;
      if (!matchesFilter) return false;

      if (!searchQuery.trim()) return true;
      const q = searchQuery.toLowerCase();
      return (
        rule.id.toLowerCase().includes(q) ||
        rule.title.toLowerCase().includes(q) ||
        rule.summary.toLowerCase().includes(q) ||
        rule.operationalImpact.toLowerCase().includes(q) ||
        (rule.regulatoryReference && rule.regulatoryReference.toLowerCase().includes(q))
      );
    });
  }, [ruleSet, selectedFilter, searchQuery]);

  if (!isOpen) return null;

  const severityBadgeMap: Record<PolicySeverity, { label: string; bg: string; text: string; border: string }> = {
    MANDATORY: {
      label: t('businessRules.badgeMandatory', 'MANDATORY ENFORCEMENT'),
      bg: tokens.semanticCritBg,
      text: tokens.semanticCritText,
      border: tokens.semanticCritBorder,
    },
    STATUTORY_SAT: {
      label: t('businessRules.badgeStatutorySat', 'SAT STATUTORY REGULATION'),
      bg: tokens.semanticCryoBg,
      text: tokens.semanticCryoText,
      border: tokens.semanticCryoBorder,
    },
    CONDITIONAL: {
      label: t('businessRules.badgeConditional', 'CONDITIONAL THRESHOLD'),
      bg: tokens.semanticWarnBg,
      text: tokens.semanticWarnText,
      border: tokens.semanticWarnBorder,
    },
    AUDIT_POLICY: {
      label: t('businessRules.badgeAuditPolicy', 'AUDIT & COMPLIANCE'),
      bg: tokens.semanticOkBg,
      text: tokens.semanticOkText,
      border: tokens.semanticOkBorder,
    },
  };

  return (
    <div
      className="fixed inset-0 z-50 flex items-center justify-center p-3 sm:p-5 overflow-y-auto backdrop-blur-sm"
      style={{ backgroundColor: 'color-mix(in srgb, var(--vtx-bgCanvas) 75%, transparent)' }}
      role="dialog"
      aria-modal="true"
      aria-labelledby="vortex-business-rules-title"
    >
      <div
        className="w-full max-w-3xl rounded-[8px] border shadow-2xl overflow-hidden flex flex-col max-h-[90vh] vortex-view-enter"
        style={{
          backgroundColor: tokens.bgSurface,
          borderColor: tokens.borderStrong,
          color: tokens.textPrimary,
        }}
      >
        {/* Modal Header */}
        <div
          className="px-5 py-4 border-b flex items-center justify-between gap-3 shrink-0"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
        >
          <div className="flex items-center gap-3 min-w-0">
            <div
              className="w-9 h-9 rounded-[6px] flex items-center justify-center shrink-0 border"
              style={{
                backgroundColor: tokens.semanticCryoBg,
                borderColor: tokens.semanticCryoBorder,
                color: tokens.accentPrimary,
              }}
            >
              <ShieldCheck className="w-5 h-5" />
            </div>
            <div className="min-w-0">
              <div className="flex items-center gap-2">
                <h2
                  id="vortex-business-rules-title"
                  className="text-sm sm:text-base font-bold truncate"
                  style={{ color: tokens.textPrimary }}
                >
                  {t('businessRules.title', 'Active Business Rules & Operational Policies')}
                </h2>
                <span
                  className="px-2 py-0.5 rounded text-[10px] font-mono font-bold uppercase shrink-0"
                  style={{
                    backgroundColor: tokens.bgSurface,
                    borderColor: tokens.borderDefault,
                    color: tokens.accentPrimary,
                    border: `1px solid ${tokens.borderDefault}`,
                  }}
                >
                  {ruleSet.domain}
                </span>
              </div>
              <p className="text-xs truncate mt-0.5" style={{ color: tokens.textSecondary }}>
                {t('businessRules.governingFor', 'Governing policies enforced for:')} <strong>{ruleSet.moduleName}</strong>
              </p>
            </div>
          </div>

          <button
            type="button"
            onClick={onClose}
            aria-label={t('businessRules.closeModal', 'Close rules modal')}
            className="vortex-interactive p-1.5 rounded-[6px] border shrink-0"
            style={{
              backgroundColor: tokens.bgSurface,
              borderColor: tokens.borderDefault,
              color: tokens.textSecondary,
            }}
          >
            <X className="w-4 h-4" />
          </button>
        </div>

        {/* Modal Sub-Header Banner */}
        <div
          className="px-5 py-3 border-b text-xs leading-relaxed shrink-0 flex items-start gap-2.5"
          style={{
            backgroundColor: tokens.bgSubtle,
            borderColor: tokens.borderDefault,
            color: tokens.textSecondary,
          }}
        >
          <Info className="w-4 h-4 shrink-0 mt-0.5" style={{ color: tokens.accentPrimary }} />
          <div>
            <span>{ruleSet.governingPolicySummary}</span>
            <div className="mt-1 flex flex-wrap items-center gap-4 text-[11px] font-mono">
              <span>{t('businessRules.totalActive', 'Total Active Policies:')} <strong>{ruleSet.rules.length}</strong></span>
              <span>{t('businessRules.engine', 'Enforcement Engine:')} <strong>{t('businessRules.engineName', 'Vortex Enterprise Strategy')}</strong></span>
            </div>
          </div>
        </div>

        {/* Filter and Search Bar */}
        <div
          className="px-5 py-3 border-b flex flex-wrap items-center justify-between gap-3 shrink-0"
          style={{
            backgroundColor: tokens.bgSurface,
            borderColor: tokens.borderDefault,
          }}
        >
          <div className="relative flex-1 min-w-[200px]">
            <Search
              className="w-3.5 h-3.5 absolute left-3 top-1/2 -translate-y-1/2"
              style={{ color: tokens.textMuted }}
            />
            <input
              type="text"
              placeholder={t('businessRules.searchPlaceholder', 'Search active rules by keyword, ID, or regulatory standard...')}
              value={searchQuery}
              onChange={(e) => setSearchQuery(e.target.value)}
              className="w-full pl-9 pr-3 py-1.5 rounded-[6px] border text-xs focus:outline-none"
              style={{
                backgroundColor: tokens.bgElevated,
                borderColor: tokens.borderDefault,
                color: tokens.textPrimary,
              }}
            />
          </div>

          <div className="flex flex-wrap items-center gap-1.5 text-[11px]">
            {(
              [
                { id: 'ALL', label: t('businessRules.allRules', 'All Rules') },
                { id: 'MANDATORY', label: t('businessRules.mandatory', 'Mandatory') },
                { id: 'STATUTORY_SAT', label: t('businessRules.satRegulatory', 'SAT Regulatory') },
                { id: 'CONDITIONAL', label: t('businessRules.conditional', 'Conditional') },
                { id: 'AUDIT_POLICY', label: t('businessRules.auditPolicy', 'Audit Policy') },
              ] as const
            ).map((filter) => (
              <button
                key={filter.id}
                type="button"
                onClick={() => setSelectedFilter(filter.id)}
                className="vortex-interactive px-2.5 py-1 rounded-[4px] text-[10px] font-mono font-bold border transition-colors"
                style={{
                  backgroundColor:
                    selectedFilter === filter.id ? tokens.accentPrimary : tokens.bgElevated,
                  color:
                    selectedFilter === filter.id ? tokens.accentPrimaryFg : tokens.textSecondary,
                  borderColor:
                    selectedFilter === filter.id ? tokens.accentPrimary : tokens.borderDefault,
                }}
              >
                {filter.label}
              </button>
            ))}
          </div>
        </div>

        {/* Rules Content List */}
        <div className="flex-1 p-5 overflow-y-auto space-y-3.5">
          {filteredRules.length === 0 ? (
            <div
              className="p-8 text-center rounded-[6px] border border-dashed"
              style={{ borderColor: tokens.borderDefault }}
            >
              <Info className="w-6 h-6 mx-auto mb-2" style={{ color: tokens.textMuted }} />
              <p className="text-xs font-bold" style={{ color: tokens.textPrimary }}>
                {t('businessRules.noRulesFound', 'No business rules found matching filter criteria')}
              </p>
              <p className="text-[11px] mt-1" style={{ color: tokens.textSecondary }}>
                {t('businessRules.noRulesSubtext', 'Try clearing search or selecting "All Rules" to view full policy catalog.')}
              </p>
            </div>
          ) : (
            filteredRules.map((rule) => {
              const badge = severityBadgeMap[rule.policyType] || severityBadgeMap.MANDATORY;

              return (
                <div
                  key={rule.id}
                  className="p-4 rounded-[6px] border space-y-2.5 transition-all"
                  style={{
                    backgroundColor: tokens.bgElevated,
                    borderColor: tokens.borderDefault,
                  }}
                >
                  <div className="flex flex-wrap items-center justify-between gap-2">
                    <div className="flex items-center gap-2">
                      <span
                        className="px-2 py-0.5 rounded text-[10px] font-mono font-bold"
                        style={{
                          backgroundColor: tokens.bgSurface,
                          color: tokens.accentPrimary,
                          border: `1px solid ${tokens.borderDefault}`,
                        }}
                      >
                        {rule.id}
                      </span>
                      <h3 className="text-xs sm:text-sm font-bold" style={{ color: tokens.textPrimary }}>
                        {rule.title}
                      </h3>
                    </div>

                    <span
                      className="px-2 py-0.5 rounded text-[9px] font-mono font-bold tracking-wider"
                      style={{
                        backgroundColor: badge.bg,
                        color: badge.text,
                        border: `1px solid ${badge.border}`,
                      }}
                    >
                      {badge.label}
                    </span>
                  </div>

                  <p className="text-xs leading-relaxed" style={{ color: tokens.textSecondary }}>
                    {rule.summary}
                  </p>

                  <div
                    className="grid grid-cols-1 sm:grid-cols-2 gap-2.5 p-2.5 rounded-[4px] border text-[11px] font-mono"
                    style={{
                      backgroundColor: tokens.bgSurface,
                      borderColor: tokens.borderDefault,
                    }}
                  >
                    <div>
                      <span className="block text-[10px] uppercase font-bold" style={{ color: tokens.textMuted }}>
                        {t('businessRules.operationalImpact', 'Operational Enforcement Impact:')}
                      </span>
                      <span style={{ color: tokens.textPrimary }}>{rule.operationalImpact}</span>
                    </div>

                    {rule.threshold && (
                      <div>
                        <span className="block text-[10px] uppercase font-bold" style={{ color: tokens.textMuted }}>
                          {t('businessRules.threshold', 'Threshold / Criteria:')}
                        </span>
                        <span className="font-bold" style={{ color: tokens.accentPrimary }}>
                          {rule.threshold}
                        </span>
                      </div>
                    )}
                  </div>

                  {rule.regulatoryReference && (
                    <div className="flex items-center gap-1.5 text-[10px] font-mono" style={{ color: tokens.textMuted }}>
                      <FileCheck className="w-3.5 h-3.5 shrink-0" style={{ color: tokens.accentPrimary }} />
                      <span>{t('businessRules.regulatoryStandard', 'Regulatory Standard:')} <strong>{rule.regulatoryReference}</strong></span>
                    </div>
                  )}
                </div>
              );
            })
          )}
        </div>

        {/* Modal Footer */}
        <div
          className="px-5 py-3 border-t flex items-center justify-between gap-3 shrink-0"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
        >
          <div className="flex items-center gap-1.5 text-[11px] font-mono" style={{ color: tokens.textSecondary }}>
            <CheckCircle2 className="w-3.5 h-3.5" style={{ color: tokens.semanticOkText }} />
            <span>{t('businessRules.realtimeNotice', 'All displayed operational rules are enforced in real-time')}</span>
          </div>

          <button
            type="button"
            onClick={onClose}
            className="vortex-interactive px-4 py-1.5 rounded-[6px] text-xs font-bold border"
            style={{
              backgroundColor: tokens.accentPrimary,
              borderColor: tokens.accentPrimary,
              color: tokens.accentPrimaryFg,
            }}
          >
            {t('common.close', 'Close')}
          </button>
        </div>
      </div>
    </div>
  );
};
