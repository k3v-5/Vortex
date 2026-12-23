// Vortex ERP - VortexTabs Component
// Clean Code & SOLID modularity (< 400 lines)

import React from 'react';
import { type VortexThemeTokens } from '../vortex-tokens';
import { useVortexTheme } from '../VortexThemeContext';
import { useVortexI18n } from '../VortexI18nContext';

export interface VortexTabsProps {
  tabs: { id: string; code?: string; label: string; tooltip?: string; targetKey?: string; icon?: React.ElementType; badge?: string | number }[];
  activeTab: string;
  onChangeTab?: (tabId: any) => void;
  onChange?: (tabId: any) => void;
  tokens?: VortexThemeTokens;
}

export const VortexTabs: React.FC<VortexTabsProps> = ({
  tabs,
  activeTab,
  onChangeTab,
  onChange,
  tokens: propTokens,
}) => {
  const { tokens: ctxTokens } = useVortexTheme();
  const { t, isEnglish } = useVortexI18n();
  const tokens = propTokens || ctxTokens;
  const handleSelect = onChangeTab || onChange;

  return (
    <div
      className="p-1.5 rounded-[6px] border flex flex-wrap items-center gap-1.5"
      style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}
    >
      {tabs.map((tab) => {
        const isCurrent = tab.id === activeTab;
        const IconComp = tab.icon;
        return (
          <button
            key={tab.id}
            type="button"
            data-vtx-target={tab.targetKey || `tab.${tab.id}`}
            onClick={() => handleSelect?.(tab.id)}
            data-vtx-tooltip={tab.tooltip || t(tab.label)}
            data-vtx-tooltip-sub={
              tab.badge !== undefined
                ? isEnglish
                  ? `${tab.badge} records in this section`
                  : `${tab.badge} registros en esta sección`
                : isEnglish
                ? 'Switch to this section'
                : 'Cambiar a esta sección'
            }
            data-vtx-tooltip-badge={tab.code || undefined}
            className="vortex-interactive px-3 py-1.5 rounded-[6px] text-xs font-mono font-semibold inline-flex items-center gap-1.5 border"
            style={{
              backgroundColor: isCurrent ? tokens.accentPrimary : tokens.bgSurface,
              color: isCurrent ? tokens.accentPrimaryFg : tokens.textSecondary,
              borderColor: isCurrent ? tokens.accentPrimary : tokens.borderDefault,
            }}
          >
            {IconComp && <IconComp className="w-3.5 h-3.5 shrink-0" />}
            {tab.code && <span className="opacity-80">{tab.code} ·</span>}
            <span>{t(tab.label)}</span>
            {tab.badge !== undefined && (
              <span
                className="px-1.5 py-0.2 rounded text-[10px] font-bold"
                style={{
                  backgroundColor: isCurrent
                    ? 'color-mix(in srgb, var(--vtx-accentPrimaryFg) 20%, transparent)'
                    : tokens.bgElevated,
                  color: isCurrent ? tokens.accentPrimaryFg : tokens.textMuted,
                }}
              >
                {tab.badge}
              </span>
            )}
          </button>
        );
      })}
    </div>
  );
};

