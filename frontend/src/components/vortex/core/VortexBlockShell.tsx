// Vortex ERP - VortexBlockShell Component
// Clean Code & SOLID modularity (< 400 lines)

import React from 'react';
import { Maximize2, Minimize2 } from 'lucide-react';
import { type VortexThemeTokens, type VortexChildReport } from '../vortex-tokens';
import { useVortexTheme } from '../VortexThemeContext';
import { useVortexI18n } from '../VortexI18nContext';
import { VortexBusinessRulesButton } from '../VortexBusinessRules';
import { usePermissions } from '../../../hooks/usePermissions';
import { VortexTooltip } from './VortexTooltip';

export interface VortexBlockShellProps {
  blockId?: string;
  title: string;
  code?: string;
  subtitle?: string;
  isMinimized?: boolean;
  onToggleMinimize?: (blockId: string) => void;
  parentProps?: { injectedLabel?: string; [key: string]: unknown };
  childReport?: VortexChildReport | null;
  headerExtra?: React.ReactNode;
  showBusinessRules?: boolean;
  businessRulesKey?: string;
  isMobile?: boolean;
  tokens?: VortexThemeTokens;
  children?: React.ReactNode | ((parentProps: Record<string, unknown>) => React.ReactNode);
}

export const VortexBlockShell: React.FC<VortexBlockShellProps> = ({
  blockId = 'blk-default',
  title,
  code,
  subtitle,
  isMinimized = false,
  onToggleMinimize,
  parentProps = {},
  childReport = null,
  headerExtra = null,
  showBusinessRules = true,
  businessRulesKey,
  isMobile = false,
  tokens: propTokens,
  children,
}) => {
  const { tokens: ctxTokens } = useVortexTheme();
  const { t } = useVortexI18n();
  const perms = usePermissions(businessRulesKey || blockId);
  const isPrivileged = perms.isSuperAdmin;
  const tokens = propTokens || ctxTokens;

  const toneMap: Record<
    string,
    { border: string; bg: string; fg: string; label: string }
  > = {
    crit: {
      border: tokens.semanticCritBorder,
      bg: tokens.semanticCritBg,
      fg: tokens.semanticCritText,
      label: t('CRITICAL ALERT'),
    },
    warn: {
      border: tokens.semanticWarnBorder,
      bg: tokens.semanticWarnBg,
      fg: tokens.semanticWarnText,
      label: t('OPERATIONAL VARIANCE'),
    },
    cryo: {
      border: tokens.semanticCryoBorder,
      bg: tokens.semanticCryoBg,
      fg: tokens.semanticCryoText,
      label: t('CRYO ACTIVE'),
    },
    ok: {
      border: tokens.semanticOkBorder,
      bg: tokens.semanticOkBg,
      fg: tokens.semanticOkText,
      label: t('NOMINAL'),
    },
  };

  const activeTone = childReport?.tone ? toneMap[childReport.tone] : null;

  return (
    <section
      className="border rounded-[6px] min-w-0 transition-all vortex-smooth-card"
      style={{
        backgroundColor: tokens.bgSurface,
        borderColor: activeTone ? activeTone.border : tokens.borderDefault,
        boxShadow: activeTone ? `0 0 0 1px ${activeTone.border}` : 'none',
      }}
    >
      <div
        className={`${
          isMobile ? 'px-2.5 py-2' : 'px-3.5 py-2.5'
        } flex flex-wrap items-center justify-between gap-2 ${!isMinimized ? 'border-b' : ''}`}
        style={{
          backgroundColor: tokens.bgElevated,
          borderColor: tokens.borderDefault,
          borderRadius: isMinimized ? '6px' : '6px 6px 0 0',
        }}
      >
        <div className="flex flex-wrap items-center gap-2 min-w-0">
          {code && (
            <span
              data-vtx-tooltip={t(title)}
              data-vtx-tooltip-sub={subtitle ? t(subtitle) : undefined}
              data-vtx-tooltip-badge={code}
              className="text-[10px] font-mono font-bold px-1.5 py-0.5 rounded shrink-0 cursor-help"
              style={{
                backgroundColor: tokens.bgSurface,
                color: tokens.accentPrimary,
                border: `1px solid ${tokens.borderDefault}`,
              }}
            >
              {code}
            </span>
          )}
          <div className="min-w-0">
            <div className="flex flex-wrap items-center gap-2">
              <h3
                data-vtx-tooltip={subtitle ? t(title) : undefined}
                data-vtx-tooltip-sub={subtitle ? t(subtitle) : undefined}
                className="text-xs font-bold truncate"
                style={{ color: tokens.textPrimary }}
              >
                {t(title)}
              </h3>

              {childReport?.summaryBadge && (
                <VortexTooltip
                  content={t("Child Component Operational Status")}
                  subtext={
                    childReport.tooltip
                      ? t(childReport.tooltip)
                      : t('Internal component actively updates container state and border indicators.')
                  }
                  badge="Child ↑ Parent"
                  tokens={tokens}
                >
                  <span
                    className="px-2 py-0.5 rounded text-[10px] font-mono font-bold tabular-nums cursor-help"
                    style={{
                      backgroundColor: activeTone ? activeTone.bg : tokens.bgSurface,
                      color: activeTone ? activeTone.fg : tokens.textSecondary,
                      border: `1px solid ${activeTone ? activeTone.border : tokens.borderDefault}`,
                    }}
                  >
                    {childReport.summaryBadge}
                  </span>
                </VortexTooltip>
              )}

              {parentProps?.injectedLabel && (
                <VortexTooltip
                  content={t("Container Injected Property")}
                  subtext={t("Parent container manages density, column width, and security permissions.")}
                  badge="Parent ↓ Child"
                  tokens={tokens}
                >
                  <span
                    className="px-1.5 py-0.5 rounded text-[10px] font-mono hidden sm:inline-block cursor-help"
                    style={{ backgroundColor: tokens.bgSubtle, color: tokens.textSecondary }}
                  >
                    ↓ {parentProps.injectedLabel}
                  </span>
                </VortexTooltip>
              )}
            </div>
            {subtitle && !isMinimized && (
              <p className="text-[11px] truncate mt-0.5" style={{ color: tokens.textSecondary }}>
                {t(subtitle.replace(/\s*•\s*Governed under multi-tenant enterprise business rules\.?/i, ''))}
              </p>
            )}
          </div>
        </div>

        <div className="flex flex-wrap items-center gap-1.5">
          {childReport?.quickActionLabel && childReport?.onQuickAction && (
            <VortexTooltip
              content={t("Acción interna del hijo expuesta en el borde del padre")}
              subtext={t("Disponible incluso cuando el bloque está minimizado.")}
              badge="Feature ↑"
              tokens={tokens}
            >
              <button
                type="button"
                onClick={childReport.onQuickAction}
                className="vortex-interactive px-2 py-1 rounded text-[10px] font-mono font-bold border"
                style={{
                  backgroundColor: tokens.bgSurface,
                  color: tokens.accentPrimary,
                  borderColor: tokens.accentPrimary,
                }}
              >
                ⚡ {childReport.quickActionLabel}
              </button>
            </VortexTooltip>
          )}

          {headerExtra}

          {isPrivileged && (showBusinessRules || businessRulesKey) && (
            <VortexBusinessRulesButton
              screenKey={businessRulesKey || blockId}
              moduleTitle={t(title)}
              size="sm"
              tokens={tokens}
            />
          )}

          {onToggleMinimize && (
            <VortexTooltip
              content={isMinimized ? t('Expand block') : t('Minimize block')}
              subtext={
                isMinimized
                  ? t('Restores full component content.')
                  : t('Collapses body while preserving live summary in header.')
              }
              position="left"
              tokens={tokens}
            >
              <button
                type="button"
                onClick={() => onToggleMinimize(blockId)}
                className="vortex-interactive px-2 py-1 rounded border text-[10px] font-mono font-semibold inline-flex items-center gap-1"
                style={{
                  backgroundColor: isMinimized ? tokens.accentPrimary : tokens.bgSurface,
                  color: isMinimized ? tokens.accentPrimaryFg : tokens.textSecondary,
                  borderColor: tokens.borderDefault,
                }}
                aria-expanded={!isMinimized}
              >
                {isMinimized ? (
                  <Maximize2 className="w-3 h-3" />
                ) : (
                  <Minimize2 className="w-3 h-3" />
                )}
                <span>{isMinimized ? t('Expand') : t('Minimize')}</span>
              </button>
            </VortexTooltip>
          )}
        </div>
      </div>

      {!isMinimized && (
        <div className={isMobile ? 'p-1.5' : 'p-3.5 sm:p-4'}>
          {typeof children === 'function' ? children(parentProps) : children}
        </div>
      )}
    </section>
  );
};

