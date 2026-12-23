import React, { useLayoutEffect, useState } from 'react';
import { createPortal } from 'react-dom';
import { X } from 'lucide-react';
import { VortexThemeTokens } from './vortex-tokens';
import { useVortexTheme } from './VortexThemeContext';
import { useVortexI18n } from './VortexI18nContext';
import { VortexErrorState } from './core/VortexErrorState';
import { allocateModalLayer, registerOpenModal, VortexModalContext } from './core/modalLayerRegistry';

export interface VortexModalProps {
  isOpen: boolean;
  onClose: () => void;
  title: React.ReactNode;
  subtitle?: React.ReactNode;
  badgeCode?: string;
  maxWidthClass?: string;
  footer?: React.ReactNode;
  errorMessage?: string | null;
  onClearError?: () => void;
  tokens?: VortexThemeTokens;
  children: React.ReactNode;
}

export const VortexModal: React.FC<VortexModalProps> = ({
  isOpen,
  onClose,
  title,
  subtitle,
  badgeCode,
  maxWidthClass = 'max-w-2xl',
  footer,
  errorMessage,
  onClearError,
  tokens: propTokens,
  children,
}) => {
  const { tokens: ctxTokens } = useVortexTheme();
  const { t } = useVortexI18n();
  const tokens = propTokens || ctxTokens;
  const [layer, setLayer] = useState<number>(1);

  useLayoutEffect(() => {
    if (!isOpen) return;
    setLayer(allocateModalLayer());
    return registerOpenModal();
  }, [isOpen]);

  if (!isOpen) return null;

  const zIndex = 50 + layer * 10;
  const modalContent = (
    <VortexModalContext.Provider value={true}>
      <div
        className="fixed inset-0 flex items-center justify-center p-4 backdrop-blur-sm"
        style={{
          zIndex,
          backgroundColor: 'color-mix(in srgb, var(--vtx-bgCanvas) 75%, transparent)',
        }}
      >
        <div
          role="dialog"
          aria-modal="true"
          className={`w-full ${maxWidthClass} border rounded-[6px] shadow-2xl flex flex-col overflow-hidden max-h-[90vh] vortex-view-enter`}
          style={{
            backgroundColor: tokens.bgSurface,
            borderColor: tokens.borderDefault,
          }}
        >
          <div
            className="flex items-center justify-between px-6 py-4 border-b"
            style={{ borderColor: tokens.borderDefault }}
          >
            <div className="flex items-center gap-2">
              {badgeCode && (
                <span
                  className="px-2 py-0.5 rounded text-[10px] font-mono font-bold tracking-wider"
                  style={{
                    backgroundColor: tokens.accentPrimary,
                    color: tokens.accentPrimaryFg,
                  }}
                >
                  {badgeCode}
                </span>
              )}
              <div>
                <h3 className="text-base font-semibold font-sans" style={{ color: tokens.textPrimary }}>
                  {title}
                </h3>
                {subtitle && (
                  <p className="text-xs font-mono" style={{ color: tokens.textMuted }}>
                    {subtitle}
                  </p>
                )}
              </div>
            </div>
            <button
              type="button"
              onClick={onClose}
              className="p-1 rounded-[6px] hover:opacity-75 transition-opacity"
              style={{ color: tokens.textMuted }}
              aria-label={t('common.close', 'Cerrar')}
            >
              <X className="w-5 h-5" />
            </button>
          </div>

          <div className="flex-1 overflow-y-auto p-6">
            {errorMessage && (
              <div className="mb-4 relative">
                <VortexErrorState
                  code="VAL-ERR"
                  title={t('common.error', 'Error')}
                  message={errorMessage}
                  onDismiss={onClearError}
                  tokens={tokens}
                />
                {onClearError && (
                  <button
                    type="button"
                    onClick={onClearError}
                    aria-label={t('common.close', 'Cerrar')}
                    className="absolute top-2.5 right-2.5 p-1 rounded hover:opacity-80"
                    style={{ color: tokens.semanticWarnText }}
                  >
                    <X className="w-3.5 h-3.5" />
                  </button>
                )}
              </div>
            )}
            {children}
          </div>

          {footer && (
            <div
              className="flex items-center justify-end gap-3 px-6 py-4 border-t"
              style={{
                backgroundColor: tokens.bgElevated,
                borderColor: tokens.borderDefault,
              }}
            >
              {footer}
            </div>
          )}
        </div>
      </div>
    </VortexModalContext.Provider>
  );

  if (typeof document !== 'undefined' && document.body) {
    return createPortal(modalContent, document.body);
  }
  return modalContent;
};

export default VortexModal;
