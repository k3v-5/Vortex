// Vortex ERP - VortexButton Component
// Clean Code & SOLID modularity (< 400 lines)

import React, { useEffect, useRef, useState } from 'react';
import { Lock } from 'lucide-react';
import { type VortexThemeTokens } from '../vortex-tokens';
import { useVortexTheme } from '../VortexThemeContext';
import { useVortexI18n } from '../VortexI18nContext';
import { usePermissions } from '../../../hooks/usePermissions';
import { VortexTooltip } from './VortexTooltip';
import { VortexSpinner } from './VortexSpinner';

export interface VortexButtonProps {
  variant?: 'primary' | 'cryo' | 'secondary' | 'danger' | 'ghost' | 'success';
  size?: 'xs' | 'sm' | 'md' | 'touch';
  icon?: React.ElementType;
  kbd?: string;
  loading?: boolean;
  processSteps?: string[] | null;
  disabled?: boolean;
  requires?: 'create' | 'update' | 'delete' | 'export' | 'execute';
  permissionScreenKey?: string;
  screenKey?: string;
  permissionMode?: 'disable' | 'hide';
  requiredPermission?: string | null;
  userPermissions?: string[] | null;
  permissionName?: string | null;
  tooltip?: string | null;
  tooltipSubtext?: string | null;
  onClick?: (e?: React.MouseEvent<HTMLButtonElement>) => unknown;
  title?: string;
  type?: 'button' | 'submit' | 'reset';
  className?: string;
  targetKey?: string;
  align?: 'center' | 'between' | 'start';
  ariaLabel?: string;
  'aria-label'?: string;
  'data-vtx-tooltip'?: string;
  'data-vtx-tooltip-sub'?: string;
  'data-vtx-tooltip-badge'?: string;
  tokens?: VortexThemeTokens;
  children?: React.ReactNode;
}

interface VortexButtonInnerProps extends VortexButtonProps {
  lacksOperationPermission: boolean;
}

const VortexButtonInner: React.FC<VortexButtonInnerProps> = ({
  variant = 'primary',
  size = 'md',
  icon: Icon,
  kbd,
  loading = false,
  processSteps = null,
  disabled = false,
  requires,
  permissionMode = 'disable',
  requiredPermission = null,
  userPermissions: propPermissions = null,
  permissionName = null,
  tooltip = null,
  tooltipSubtext = null,
  onClick,
  title,
  type = 'button',
  className = '',
  targetKey,
  align = 'center',
  ariaLabel,
  'aria-label': ariaLabelAttr,
  'data-vtx-tooltip': dataVtxTooltip,
  'data-vtx-tooltip-sub': dataVtxTooltipSub,
  'data-vtx-tooltip-badge': dataVtxTooltipBadge,
  tokens: propTokens,
  lacksOperationPermission,
  children,
}) => {
  const { tokens: ctxTokens, userPermissions: ctxPermissions } = useVortexTheme();
  const { t } = useVortexI18n();
  const tokens = propTokens || ctxTokens;
  const userPermissions = propPermissions || ctxPermissions;

  const [stepIdx, setStepIdx] = useState(0);
  const [internalBusy, setInternalBusy] = useState(false);
  const isMountedRef = useRef(true);

  useEffect(() => {
    isMountedRef.current = true;
    return () => {
      isMountedRef.current = false;
    };
  }, []);

  // Legacy requiredPermission check
  const lacksLegacyPermission =
    Boolean(requiredPermission) &&
    Array.isArray(userPermissions) &&
    !userPermissions.includes(requiredPermission!);

  const lacksPermission = lacksOperationPermission || lacksLegacyPermission;

  if (lacksPermission && permissionMode === 'hide') {
    return null;
  }

  const handlePress = (e: React.MouseEvent<HTMLButtonElement>) => {
    if (loading || internalBusy || disabled || lacksPermission) return;
    if (processSteps && processSteps.length > 0) {
      setInternalBusy(true);
      setStepIdx(0);
      processSteps.forEach((_, idx) => {
        if (idx > 0) {
          setTimeout(() => setStepIdx(idx), idx * 550);
        }
      });
      setTimeout(() => {
        setInternalBusy(false);
        setStepIdx(0);
        if (onClick) onClick(e);
      }, processSteps.length * 550);
    } else if (onClick) {
      const result = onClick(e);
      if (result && typeof (result as PromiseLike<unknown>).then === 'function') {
        setInternalBusy(true);
        const release = () => {
          if (isMountedRef.current) setInternalBusy(false);
        };
        (result as PromiseLike<unknown>).then(release, release);
      }
    }
  };

  const styles: Record<string, { bg: string; fg: string; border: string }> = {
    primary: {
      bg: tokens.accentPrimary,
      fg: tokens.accentPrimaryFg,
      border: tokens.accentPrimary,
    },
    cryo: {
      bg: tokens.semanticCryoBg,
      fg: tokens.semanticCryoText,
      border: tokens.semanticCryoBorder,
    },
    secondary: {
      bg: tokens.bgElevated,
      fg: tokens.textPrimary,
      border: tokens.borderDefault,
    },
    danger: {
      bg: tokens.semanticCritBg,
      fg: tokens.semanticCritText,
      border: tokens.semanticCritBorder,
    },
    ghost: {
      bg: 'transparent',
      fg: tokens.textSecondary,
      border: tokens.borderDefault,
    },
    success: {
      bg: tokens.semanticOkBg,
      fg: tokens.semanticOkText,
      border: tokens.semanticOkBorder,
    },
  };

  const st = styles[variant] || styles.primary;
  const sizeClass =
    size === 'touch'
      ? 'min-h-[44px] px-4 py-2.5 text-xs'
      : size === 'xs'
      ? 'min-h-[26px] px-2 py-0.5 text-[11px]'
      : size === 'sm'
      ? 'min-h-[32px] px-2.5 py-1 text-[11px]'
      : 'min-h-[38px] px-3.5 py-2 text-xs';

  const isBusy = loading || internalBusy;
  const activeLabel = internalBusy && processSteps ? processSteps[stepIdx] : children;

  const resolvedTooltipTitle = lacksPermission
    ? t('auth.accessDenied', 'Acceso Denegado')
    : tooltip || title;

  const resolvedTooltipSub = lacksPermission
    ? (requires
        ? t('auth.requiresOperationPermission', "Esta acción requiere el permiso '{permission}'.", {
            permission: requires.toUpperCase(),
          })
        : t('auth.requiresNamedPermission', 'Esta acción requiere el permiso: {permission}.', {
            permission: String(permissionName || requiredPermission || ''),
          }))
    : tooltipSubtext;

  const alignClass =
    align === 'between'
      ? 'justify-between'
      : align === 'start'
      ? 'justify-start'
      : 'justify-center';

  const btnElement = (
    <button
      type={type}
      aria-label={ariaLabelAttr || ariaLabel}
      data-vtx-target={targetKey || undefined}
      data-vtx-tooltip={dataVtxTooltip}
      data-vtx-tooltip-sub={dataVtxTooltipSub}
      data-vtx-tooltip-badge={dataVtxTooltipBadge}
      disabled={disabled || isBusy || lacksPermission}
      onClick={type === 'submit' && !processSteps ? onClick : handlePress}
      className={`vortex-interactive max-w-full inline-flex items-center ${alignClass} gap-1.5 font-medium rounded-[6px] disabled:opacity-55 disabled:cursor-not-allowed ${sizeClass} ${className}`}
      style={{
        backgroundColor: lacksPermission ? tokens.bgSubtle : st.bg,
        color: lacksPermission ? tokens.accentPrimary : st.fg,
        border: `1px solid ${lacksPermission ? tokens.borderDefault : st.border}`,
      }}
    >
      {isBusy ? (
        <VortexSpinner variant="ring" size="sm" color={lacksPermission ? tokens.accentPrimary : st.fg} tokens={tokens} />
      ) : lacksPermission ? (
        <Lock className="w-3.5 h-3.5 shrink-0" aria-hidden="true" />
      ) : (
        Icon && <Icon className="w-3.5 h-3.5 shrink-0" aria-hidden="true" />
      )}
      {activeLabel && <span className="truncate">{activeLabel}</span>}
      {kbd && !isBusy && !lacksPermission && (
        <kbd
          className="px-1.5 py-0.5 text-[10px] font-mono rounded opacity-85 hidden sm:inline-block shrink-0"
          style={{ backgroundColor: 'color-mix(in srgb, var(--vtx-textPrimary) 16%, transparent)' }}
        >
          {kbd}
        </kbd>
      )}
    </button>
  );

  if (resolvedTooltipTitle) {
    return (
      <VortexTooltip
        content={resolvedTooltipTitle}
        subtext={resolvedTooltipSub}
        badge={lacksPermission ? t('auth.rbacLock', 'BLOQUEO RBAC') : kbd || null}
        tokens={tokens}
      >
        {btnElement}
      </VortexTooltip>
    );
  }

  return btnElement;
};

const VortexGuardedButton: React.FC<VortexButtonProps> = (props) => {
  const perms = usePermissions(props.permissionScreenKey || props.screenKey);
  let lacksOperationPermission = false;
  if (props.requires === 'create') lacksOperationPermission = !perms.canCreate;
  else if (props.requires === 'update') lacksOperationPermission = !perms.canUpdate;
  else if (props.requires === 'delete') lacksOperationPermission = !perms.canDelete;
  else if (props.requires === 'export') lacksOperationPermission = !perms.canExport;
  else if (props.requires === 'execute') lacksOperationPermission = !perms.canExecute;

  return <VortexButtonInner {...props} lacksOperationPermission={lacksOperationPermission} />;
};

export const VortexButton: React.FC<VortexButtonProps> = (props) => {
  if (props.requires) {
    return <VortexGuardedButton {...props} />;
  }
  return <VortexButtonInner {...props} lacksOperationPermission={false} />;
};

