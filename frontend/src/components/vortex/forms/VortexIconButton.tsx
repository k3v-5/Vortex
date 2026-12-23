import React from 'react';
import { Lock } from 'lucide-react';
import { useVortexTheme } from '../VortexThemeContext';
import { useVortexI18n } from '../VortexI18nContext';
import { VortexThemeTokens } from '../vortex-tokens';
import { usePermissions } from '../../../hooks/usePermissions';
import { VortexTooltip } from '../core/VortexTooltip';

export interface VortexIconButtonProps {
  icon: React.ElementType;
  ariaLabel: string;
  title?: string;
  onClick?: (e: React.MouseEvent<HTMLButtonElement>) => void;
  variant?: 'primary' | 'secondary' | 'ghost' | 'danger' | 'cryo';
  size?: 'xs' | 'sm' | 'md';
  disabled?: boolean;
  loading?: boolean;
  requires?: 'create' | 'update' | 'delete' | 'export' | 'execute';
  screenKey?: string;
  className?: string;
  tokens?: VortexThemeTokens;
}

const VortexIconButtonInner: React.FC<VortexIconButtonProps & { lacksPermission: boolean }> = ({
  icon: Icon,
  ariaLabel,
  title,
  onClick,
  variant = 'secondary',
  size = 'sm',
  disabled = false,
  loading = false,
  requires,
  lacksPermission,
  className = '',
  tokens: propTokens,
}) => {
  const { tokens: ctxTokens } = useVortexTheme();
  const { t, isEnglish } = useVortexI18n();
  const tokens = propTokens || ctxTokens;

  const isBlocked = disabled || lacksPermission || loading;

  const sizeClasses = {
    xs: 'w-6 h-6 p-1 text-xs',
    sm: 'w-8 h-8 p-1.5 text-xs',
    md: 'w-9 h-9 p-2 text-sm',
  };

  const variantStyles = {
    primary: {
      bg: tokens.accentPrimary,
      fg: tokens.accentPrimaryFg,
      border: tokens.accentPrimary,
    },
    secondary: {
      bg: tokens.bgElevated,
      fg: tokens.textPrimary,
      border: tokens.borderDefault,
    },
    ghost: {
      bg: 'transparent',
      fg: tokens.textPrimary,
      border: 'transparent',
    },
    danger: {
      bg: tokens.semanticCritBg,
      fg: tokens.semanticCritText,
      border: tokens.semanticCritBorder,
    },
    cryo: {
      bg: tokens.accentSecondary,
      fg: tokens.accentPrimaryFg,
      border: tokens.accentSecondary,
    },
  };

  const style = variantStyles[variant];

  const buttonElement = (
    <button
      type="button"
      aria-label={ariaLabel}
      data-vtx-tooltip={title || ariaLabel}
      disabled={isBlocked}
      onClick={onClick}
      className={`rounded-[4px] border inline-flex items-center justify-center transition-colors ${sizeClasses[size]} ${
        isBlocked ? 'opacity-50 cursor-not-allowed' : 'hover:opacity-90 active:scale-95'
      } ${className}`}
      style={{
        backgroundColor: style.bg,
        color: style.fg,
        borderColor: style.border,
      }}
    >
      {loading ? (
        <span className="w-3.5 h-3.5 border-2 border-current border-t-transparent rounded-full animate-spin" />
      ) : lacksPermission ? (
        <Lock className="w-3.5 h-3.5" />
      ) : (
        <Icon className="w-3.5 h-3.5" />
      )}
    </button>
  );

  if (lacksPermission) {
    return (
      <VortexTooltip
        content={t('auth.requiresOperationPermission', "Esta acción requiere el permiso '{permission}'.", {
          permission: (requires || '').toUpperCase(),
        })}
        subtext={
          isEnglish
            ? 'Your role is not authorized for this operation.'
            : 'Tu rol no cuenta con autorización para esta operación.'
        }
        badge={t('auth.rbacLock', 'BLOQUEO RBAC')}
        tokens={tokens}
      >
        {buttonElement}
      </VortexTooltip>
    );
  }

  return buttonElement;
};

const VortexGuardedIconButton: React.FC<VortexIconButtonProps> = (props) => {
  const perms = usePermissions(props.screenKey);
  let lacksPermission = false;
  if (props.requires === 'create') lacksPermission = !perms.canCreate;
  else if (props.requires === 'update') lacksPermission = !perms.canUpdate;
  else if (props.requires === 'delete') lacksPermission = !perms.canDelete;
  else if (props.requires === 'export') lacksPermission = !perms.canExport;
  else if (props.requires === 'execute') lacksPermission = !perms.canExecute;

  return <VortexIconButtonInner {...props} lacksPermission={lacksPermission} />;
};

export const VortexIconButton: React.FC<VortexIconButtonProps> = (props) => {
  if (props.requires) {
    return <VortexGuardedIconButton {...props} />;
  }
  return <VortexIconButtonInner {...props} lacksPermission={false} />;
};
