// Vortex ERP - VortexErrorState Component
// Clean Code & SOLID modularity (< 400 lines)

import React, { useEffect, useRef, useState } from 'react';
import { createPortal } from 'react-dom';
import { AlertOctagon, AlertTriangle, RefreshCw, X } from 'lucide-react';
import { type VortexThemeTokens } from '../vortex-tokens';
import { useVortexTheme } from '../VortexThemeContext';
import { useVortexI18n } from '../VortexI18nContext';
import { VortexButton } from './VortexButton';
import {
  getOpenModalCount,
  useHasOpenModal,
  useIsInsideVortexModal,
} from './modalLayerRegistry';

export interface VortexErrorStateProps {
  code?: string;
  title: string;
  message: string;
  tone?: 'error' | 'warning';
  onRetry?: () => void;
  onDismiss?: () => void;
  tokens?: VortexThemeTokens;
}

export const VortexErrorState: React.FC<VortexErrorStateProps> = ({
  code = 'ERR-500',
  title,
  message,
  tone,
  onRetry,
  onDismiss,
  tokens: propTokens,
}) => {
  const { tokens: ctxTokens } = useVortexTheme();
  const { t, language } = useVortexI18n();
  const tokens = propTokens || ctxTokens;
  const isEn = language === 'en';
  const isWarning = tone === 'warning' || (tone === undefined && /^VAL-/i.test(code));
  const bgColor = isWarning ? tokens.semanticWarnBg : tokens.semanticCritBg;
  const borderColor = isWarning ? tokens.semanticWarnBorder : tokens.semanticCritBorder;
  const textColor = isWarning ? tokens.semanticWarnText : tokens.semanticCritText;
  const Icon = isWarning ? AlertTriangle : AlertOctagon;
  const isInsideModal = useIsInsideVortexModal();
  const hasOpenModal = useHasOpenModal();

  const signature = `${code}|${title}|${message}`;
  const prevSignatureRef = useRef<string>(signature);
  const [floatForSignature, setFloatForSignature] = useState<string | null>(() =>
    !isInsideModal && getOpenModalCount() > 0 ? signature : null
  );
  const [dismissedSignature, setDismissedSignature] = useState<string | null>(null);

  useEffect(() => {
    const signatureChanged = prevSignatureRef.current !== signature;
    prevSignatureRef.current = signature;

    if (isInsideModal || !hasOpenModal) {
      setFloatForSignature(null);
      if (!hasOpenModal) setDismissedSignature(null);
      return;
    }

    if (signatureChanged) {
      setDismissedSignature(null);
      setFloatForSignature(signature);
    }
  }, [signature, hasOpenModal, isInsideModal]);

  const handleDismissOverlay = () => {
    setDismissedSignature(signature);
    if (onDismiss) onDismiss();
  };

  const renderCard = (isOverlay: boolean) => (
    <div
      className={`p-4 rounded-[6px] border flex flex-wrap items-center justify-between gap-3 ${
        isOverlay ? 'shadow-2xl' : ''
      }`}
      style={{
        backgroundColor: bgColor,
        borderColor,
        color: textColor,
      }}
      role="alert"
      aria-live={isOverlay ? 'assertive' : undefined}
    >
      <div className="flex items-start gap-2.5 min-w-0 flex-1">
        <Icon className="w-4 h-4 shrink-0 mt-0.5" />
        <div className="min-w-0">
          <div className="text-xs font-bold font-mono flex items-center gap-1.5">
            <span>[{code}]</span>
            <span>{t(title)}</span>
          </div>
          <p className="text-[11px] mt-0.5 break-words">{t(message)}</p>
        </div>
      </div>
      <div className="flex items-center gap-2 shrink-0">
        {onRetry && (
          <VortexButton variant="secondary" size="sm" icon={RefreshCw} onClick={onRetry} tokens={tokens}>
            {t('Reintentar Ahora')}
          </VortexButton>
        )}
        {isOverlay && (
          <button
            type="button"
            onClick={handleDismissOverlay}
            aria-label={isEn ? 'Dismiss error' : 'Cerrar aviso de error'}
            className="vortex-interactive p-1 rounded border"
            style={{
              backgroundColor: tokens.bgSurface,
              borderColor,
              color: textColor,
            }}
          >
            <X className="w-3.5 h-3.5" />
          </button>
        )}
      </div>
    </div>
  );

  const showFloatingOverlay =
    !isInsideModal &&
    hasOpenModal &&
    floatForSignature === signature &&
    dismissedSignature !== signature &&
    typeof document !== 'undefined';

  return (
    <>
      {renderCard(false)}
      {showFloatingOverlay &&
        createPortal(
          <div
            className="fixed top-5 left-1/2 -translate-x-1/2 z-[9500] w-[calc(100%-2rem)] max-w-2xl rounded-[6px] pointer-events-auto"
            style={{ backgroundColor: tokens.bgSurface }}
          >
            {renderCard(true)}
          </div>,
          document.body
        )}
    </>
  );
};
