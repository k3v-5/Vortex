import React, { useState } from 'react';
import { ShieldCheck } from 'lucide-react';
import { VortexThemeTokens } from '../vortex-tokens';
import { useVortexTheme } from '../VortexThemeContext';
import { useVortexI18n } from '../VortexI18nContext';
import { VortexBusinessRulesModal } from './VortexBusinessRulesModal';

export interface VortexBusinessRulesButtonProps {
  screenKey?: string;
  moduleTitle?: string;
  domain?: string;
  variant?: 'primary' | 'secondary' | 'cryo' | 'ghost';
  size?: 'sm' | 'md';
  tokens?: VortexThemeTokens;
  className?: string;
}

export const VortexBusinessRulesButton: React.FC<VortexBusinessRulesButtonProps> = ({
  screenKey = 'general',
  moduleTitle,
  domain,
  variant = 'cryo',
  size = 'sm',
  tokens: propTokens,
  className = '',
}) => {
  const { tokens: ctxTokens } = useVortexTheme();
  const tokens = propTokens || ctxTokens;
  const { t } = useVortexI18n();
  const [isOpen, setIsOpen] = useState(false);

  return (
    <>
      <button
        type="button"
        onClick={() => setIsOpen(true)}
        data-vtx-tooltip={t('businessRules.button', 'Reglas Activas')}
        data-vtx-tooltip-sub={t(
          'businessRules.buttonTitle',
          'Ver reglas de negocio activas y políticas operativas para esta pantalla'
        )}
        className={`vortex-interactive inline-flex items-center gap-1.5 font-semibold rounded-[6px] border transition-all ${
          size === 'sm' ? 'px-2.5 py-1 text-xs' : 'px-3.5 py-1.5 text-sm'
        } ${className}`}
        style={{
          backgroundColor:
            variant === 'cryo'
              ? tokens.semanticCryoBg
              : variant === 'primary'
              ? tokens.accentPrimary
              : variant === 'secondary'
              ? tokens.bgElevated
              : 'transparent',
          color:
            variant === 'cryo'
              ? tokens.semanticCryoText
              : variant === 'primary'
              ? tokens.accentPrimaryFg
              : tokens.textPrimary,
          borderColor:
            variant === 'cryo'
              ? tokens.semanticCryoBorder
              : variant === 'primary'
              ? tokens.accentPrimary
              : tokens.borderDefault,
        }}
      >
        <ShieldCheck className={size === 'sm' ? 'w-3.5 h-3.5' : 'w-4 h-4'} />
        <span>{t('businessRules.button', 'Active Rules')}</span>
      </button>

      {isOpen && (
        <VortexBusinessRulesModal
          isOpen={isOpen}
          onClose={() => setIsOpen(false)}
          screenKey={screenKey}
          moduleTitle={moduleTitle}
          domain={domain}
          tokens={tokens}
        />
      )}
    </>
  );
};
