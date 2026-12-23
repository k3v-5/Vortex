import React, { useEffect, useState } from 'react';
import { createPortal } from 'react-dom';
import { AlertTriangle, HelpCircle, X } from 'lucide-react';
import { useVortexTheme } from '../VortexThemeContext';
import { useVortexI18n } from '../VortexI18nContext';
import { VortexButton } from './VortexButton';

export interface VortexConfirmOptions {
  title?: string;
  confirmText?: string;
  cancelText?: string;
  tone?: 'primary' | 'warn' | 'danger';
}

interface PendingConfirmRequest {
  message: string;
  title: string;
  confirmText: string;
  cancelText: string;
  tone: 'primary' | 'warn' | 'danger';
  resolve: (confirmed: boolean) => void;
}

type ConfirmListener = (req: PendingConfirmRequest | null) => void;

const listeners = new Set<ConfirmListener>();
const queue: PendingConfirmRequest[] = [];
let activeRequest: PendingConfirmRequest | null = null;

function dispatchNextConfirm() {
  if (!activeRequest && queue.length > 0) {
    activeRequest = queue.shift() || null;
    listeners.forEach((fn) => fn(activeRequest));
  }
}

export function vortexConfirm(
  message: string,
  options?: VortexConfirmOptions
): Promise<boolean> {
  if (typeof document === 'undefined') {
    return Promise.resolve(false);
  }

  return new Promise<boolean>((resolve) => {
    queue.push({
      message,
      title: options?.title || 'Confirmar Operación',
      confirmText: options?.confirmText || 'Confirmar',
      cancelText: options?.cancelText || 'Cancelar',
      tone: options?.tone || 'warn',
      resolve,
    });
    dispatchNextConfirm();
  });
}

export const VortexConfirmDialogHost: React.FC = () => {
  const { tokens } = useVortexTheme();
  const { t, isEnglish } = useVortexI18n();
  const [current, setCurrent] = useState<PendingConfirmRequest | null>(activeRequest);

  useEffect(() => {
    const listener: ConfirmListener = (req) => setCurrent(req);
    listeners.add(listener);
    if (activeRequest) setCurrent(activeRequest);
    return () => {
      listeners.delete(listener);
    };
  }, []);

  const settle = (confirmed: boolean) => {
    const req = activeRequest;
    activeRequest = null;
    setCurrent(null);
    if (req) req.resolve(confirmed);
    dispatchNextConfirm();
  };

  useEffect(() => {
    if (!current) return;
    const onKey = (e: KeyboardEvent) => {
      if (e.key === 'Escape') settle(false);
    };
    window.addEventListener('keydown', onKey);
    return () => window.removeEventListener('keydown', onKey);
  }, [current]);

  if (!current || typeof document === 'undefined') return null;

  const isDanger = current.tone === 'danger';
  const isWarn = current.tone === 'warn';
  const iconBg = isDanger
    ? tokens.semanticCritBg
    : isWarn
    ? tokens.semanticWarnBg
    : tokens.semanticCryoBg;
  const iconBorder = isDanger
    ? tokens.semanticCritBorder
    : isWarn
    ? tokens.semanticWarnBorder
    : tokens.semanticCryoBorder;
  const iconColor = isDanger
    ? tokens.semanticCritText
    : isWarn
    ? tokens.semanticWarnText
    : tokens.accentPrimary;

  return createPortal(
    <div
      className="fixed inset-0 z-[10000] flex items-center justify-center p-4 backdrop-blur-sm vortex-view-enter"
      style={{ backgroundColor: 'color-mix(in srgb, var(--vtx-bgCanvas) 75%, transparent)' }}
      onMouseDown={(e) => {
        if (e.target === e.currentTarget) settle(false);
      }}
    >
      <div
        role="alertdialog"
        aria-modal="true"
        aria-labelledby="vtx-confirm-title"
        aria-describedby="vtx-confirm-message"
        className="w-full max-w-md border rounded-[6px] shadow-2xl overflow-hidden"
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
          <div className="flex items-center gap-2.5 min-w-0">
            <span
              className="p-1.5 rounded border shrink-0"
              style={{ backgroundColor: iconBg, borderColor: iconBorder, color: iconColor }}
            >
              {isDanger || isWarn ? (
                <AlertTriangle className="w-4 h-4" />
              ) : (
                <HelpCircle className="w-4 h-4" />
              )}
            </span>
            <h3 id="vtx-confirm-title" className="text-sm font-bold truncate">
              {current.title === 'Confirmar Operación' && isEnglish ? 'Confirm Operation' : current.title}
            </h3>
          </div>
          <button
            type="button"
            onClick={() => settle(false)}
            aria-label={t('common.close', 'Cerrar')}
            className="vortex-interactive p-1 rounded border"
            style={{
              backgroundColor: tokens.bgSurface,
              borderColor: tokens.borderDefault,
              color: tokens.textSecondary,
            }}
          >
            <X className="w-4 h-4" />
          </button>
        </div>

        <div id="vtx-confirm-message" className="px-5 py-4 text-xs leading-relaxed">
          {current.message}
        </div>

        <div
          className="px-5 py-3 border-t flex items-center justify-end gap-2"
          style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}
        >
          <VortexButton variant="secondary" size="sm" onClick={() => settle(false)}>
            {current.cancelText === 'Cancelar' ? t('common.cancel', 'Cancelar') : current.cancelText}
          </VortexButton>
          <VortexButton
            variant={isDanger ? 'danger' : 'primary'}
            size="sm"
            onClick={() => settle(true)}
          >
            {current.confirmText === 'Confirmar' ? t('common.confirm', 'Confirmar') : current.confirmText}
          </VortexButton>
        </div>
      </div>
    </div>,
    document.body
  );
};
