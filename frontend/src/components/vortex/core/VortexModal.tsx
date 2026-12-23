// Vortex ERP - VortexModal Component
// Clean Code & SOLID modularity (< 400 lines)

import React, { useLayoutEffect, useState } from 'react';
import { createPortal } from 'react-dom';
import { X } from 'lucide-react';
import { type VortexThemeTokens } from '../vortex-tokens';
import { useVortexTheme } from '../VortexThemeContext';
import { useVortexI18n } from '../VortexI18nContext';
import { VortexErrorState } from './VortexErrorState';
import { allocateModalLayer, registerOpenModal, VortexModalContext } from './modalLayerRegistry';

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
  hideCloseButton?: boolean;
  onKeyDown?: (e: React.KeyboardEvent<HTMLDivElement>) => void;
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
  hideCloseButton = false,
  onKeyDown,
  tokens: propTokens,
  children,
}) => {
  const { tokens: ctxTokens } = useVortexTheme();
  const { t, language } = useVortexI18n();
  const isEn = language === 'en';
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
          onKeyDown={onKeyDown}
          className={`w-full ${maxWidthClass} border rounded-[6px] shadow-2xl flex flex-col overflow-hidden max-h-[90vh] vortex-view-enter`}
          style={{
            backgroundColor: tokens.bgSurface,
            borderColor: tokens.borderStrong,
            color: tokens.textPrimary,
          }}
        >
          <div
            className="flex items-center justify-between gap-3 px-5 py-3.5 border-b"
            style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}
          >
            <div className="min-w-0">
              <div className="flex items-center gap-2">
                {badgeCode && (
                  <span
                    className="text-[10px] font-mono font-bold px-1.5 py-0.5 rounded"
                    style={{
                      backgroundColor: tokens.semanticCryoBg,
                      color: tokens.semanticCryoText,
                      border: `1px solid ${tokens.semanticCryoBorder}`,
                    }}
                  >
                    {badgeCode}
                  </span>
                )}
                <h3 className="text-sm font-bold truncate" style={{ color: tokens.textPrimary }}>
                  {title}
                </h3>
              </div>
              {subtitle && (
                <div className="text-[11px] font-mono mt-0.5 line-clamp-2 leading-snug" style={{ color: tokens.textSecondary }}>
                  {subtitle}
                </div>
              )}
            </div>
            {!hideCloseButton && (
              <button
                type="button"
                onClick={onClose}
                aria-label={isEn ? 'Close' : 'Cerrar'}
                data-vtx-tooltip={isEn ? 'Close window' : 'Cerrar ventana'}
                className="vortex-interactive shrink-0 p-1.5 rounded border"
                style={{
                  backgroundColor: tokens.bgSurface,
                  borderColor: tokens.borderDefault,
                  color: tokens.textSecondary,
                }}
              >
                <X className="w-4 h-4" />
              </button>
            )}
          </div>

          <div className="flex-1 overflow-y-auto p-5">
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
                    aria-label={isEn ? 'Dismiss error' : 'Cerrar error'}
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
              className="px-5 py-3 border-t flex items-center justify-end gap-2"
              style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}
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

