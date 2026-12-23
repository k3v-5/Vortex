import React, { useEffect, useState, useCallback } from 'react';
import { createPortal } from 'react-dom';
import { Crosshair, ChevronLeft, ChevronRight, X } from 'lucide-react';
import { useVortexTheme } from '../VortexThemeContext';
import { useVortexI18n } from '../VortexI18nContext';
import {
  cleanSpotlightTitle,
  findPrimaryCreateButton,
  findSpotlightTarget,
  isFormFieldTarget,
  tryAutoOpenFormOrTab,
} from './spotlightLocator';

export interface UiSpotlightPayload {
  targetKey: string;
  title?: string;
  altTitle?: string;
  instruction?: string;
  stepLabel?: string;
  hasPrev?: boolean;
  hasNext?: boolean;
  onPrev?: () => void;
  onNext?: () => void;
}

type SpotlightListener = (payload: UiSpotlightPayload | null) => void;
const listeners = new Set<SpotlightListener>();

export function triggerUiSpotlight(payload: UiSpotlightPayload) {
  listeners.forEach((fn) => fn(payload));
}

export function clearUiSpotlight() {
  listeners.forEach((fn) => fn(null));
}

export const VortexUiSpotlightHost: React.FC = () => {
  const { tokens } = useVortexTheme();
  const { language } = useVortexI18n();
  const isEn = language === 'en';
  const [active, setActive] = useState<UiSpotlightPayload | null>(null);
  const [rect, setRect] = useState<{ top: number; left: number; width: number; height: number } | null>(null);
  const [notFoundTarget, setNotFoundTarget] = useState(false);

  useEffect(() => {
    const listener: SpotlightListener = (payload) => {
      setNotFoundTarget(false);
      setActive(payload);
    };
    listeners.add(listener);
    return () => {
      listeners.delete(listener);
    };
  }, []);

  const measure = useCallback(
    (shouldScroll = false) => {
      if (!active) {
        setRect(null);
        return false;
      }
      const el = findSpotlightTarget(active.targetKey, active.title, active.altTitle);
      if (!el) return false;
      if (shouldScroll) {
        el.scrollIntoView({ behavior: 'smooth', block: 'center', inline: 'center' });
        if (el instanceof HTMLInputElement || el instanceof HTMLSelectElement || el instanceof HTMLTextAreaElement) {
          el.focus({ preventScroll: true });
        }
      }
      const box = el.getBoundingClientRect();
      if (box.width === 0 && box.height === 0) return false;
      setRect({ top: box.top - 4, left: box.left - 4, width: box.width + 8, height: box.height + 8 });
      setNotFoundTarget(false);
      return true;
    },
    [active]
  );

  useEffect(() => {
    if (!active) {
      setRect(null);
      return;
    }

    let attempts = 0;
    let triedAutoOpen = false;
    const foundNow = measure(true);
    let retryTimer: number | undefined;

    if (!foundNow) {
      triedAutoOpen = tryAutoOpenFormOrTab(active.targetKey, active.title, active.altTitle);
      retryTimer = window.setInterval(() => {
        attempts += 1;
        if (measure(true)) {
          if (retryTimer) window.clearInterval(retryTimer);
        } else if (attempts >= 12) {
          if (!triedAutoOpen) {
            triedAutoOpen = tryAutoOpenFormOrTab(active.targetKey, active.title, active.altTitle);
          }
          const fallbackEl = findPrimaryCreateButton();
          if (fallbackEl) {
            const box = fallbackEl.getBoundingClientRect();
            setRect({ top: box.top - 4, left: box.left - 4, width: box.width + 8, height: box.height + 8 });
          }
          setNotFoundTarget(true);
          if (retryTimer) window.clearInterval(retryTimer);
        }
      }, 180);
    }

    const handleReposition = () => {
      measure(false);
    };
    const handleEsc = (e: KeyboardEvent) => {
      if (e.key === 'Escape') clearUiSpotlight();
    };

    window.addEventListener('scroll', handleReposition, true);
    window.addEventListener('resize', handleReposition);
    window.addEventListener('keydown', handleEsc);
    return () => {
      if (retryTimer) window.clearInterval(retryTimer);
      window.removeEventListener('scroll', handleReposition, true);
      window.removeEventListener('resize', handleReposition);
      window.removeEventListener('keydown', handleEsc);
    };
  }, [active, measure]);

  if (!active || typeof document === 'undefined') return null;

  const vw = window.innerWidth;
  const vh = window.innerHeight;
  const calloutWidth = Math.min(340, vw - 24);
  const calloutLeft = rect
    ? Math.max(12, Math.min(vw - calloutWidth - 12, rect.left))
    : Math.max(12, (vw - calloutWidth) / 2);
  const showBelow = rect ? rect.top + rect.height + 170 < vh : true;
  const calloutTop = rect
    ? showBelow
      ? rect.top + rect.height + 12
      : Math.max(12, rect.top - 156)
    : Math.max(12, vh - 190);

  const resolvedTitle =
    cleanSpotlightTitle(active.title) || (isEn ? 'Screen element' : 'Elemento en pantalla');

  return createPortal(
    <div className="fixed inset-0 pointer-events-none" style={{ zIndex: 9998 }}>
      {rect && (
        <>
          {/* Non-blurring dimmed cutout keeps the target element 100% razor-sharp */}
          <div
            className="fixed rounded-[8px] transition-all duration-200 pointer-events-none"
            style={{
              top: rect.top,
              left: rect.left,
              width: rect.width,
              height: rect.height,
              border: `2px solid ${tokens.accentPrimary}`,
              boxShadow: `0 0 0 9999px color-mix(in srgb, var(--vtx-bgCanvas) 55%, transparent), 0 0 0 3px color-mix(in srgb, var(--vtx-accentPrimary) 35%, transparent), 0 0 20px ${tokens.accentPrimary}`,
            }}
          />
        </>
      )}

      <div
        className="fixed pointer-events-auto rounded-[8px] border shadow-2xl p-3.5 space-y-2"
        style={{
          top: calloutTop,
          left: calloutLeft,
          width: calloutWidth,
          backgroundColor: tokens.bgElevated,
          borderColor: tokens.accentPrimary,
          color: tokens.textPrimary,
        }}
      >
        <div className="flex items-start justify-between gap-2">
          <div className="flex items-center gap-2 min-w-0">
            <Crosshair className="w-4 h-4 shrink-0" style={{ color: tokens.accentPrimary }} />
            <div className="min-w-0">
              {active.stepLabel && (
                <div className="text-[10px] font-mono font-bold uppercase" style={{ color: tokens.accentPrimary }}>
                  {active.stepLabel}
                </div>
              )}
              <div className="text-xs font-bold truncate">{resolvedTitle}</div>
            </div>
          </div>
          <button
            type="button"
            onClick={clearUiSpotlight}
            aria-label={isEn ? 'Close spotlight' : 'Cerrar enfoque'}
            className="p-1 rounded hover:bg-vtx-subtle"
            style={{ color: tokens.textMuted }}
          >
            <X className="w-4 h-4" />
          </button>
        </div>

        <p className="text-xs leading-relaxed" style={{ color: tokens.textSecondary }}>
          {notFoundTarget
            ? isFormFieldTarget(active.targetKey)
              ? isEn
                ? `Click the highlighted main button to open the form and fill in "${resolvedTitle}".`
                : `Haz clic en el botón principal resaltado para abrir el formulario y capturar «${resolvedTitle}».`
              : isEn
              ? `Open the matching tab or section to view "${resolvedTitle}".`
              : `Navega a la sección correspondiente para visualizar «${resolvedTitle}».`
            : active.instruction ||
              (isEn
                ? `Control "${resolvedTitle}" is highlighted on screen.`
                : `Campo «${resolvedTitle}» resaltado para su captura.`)}
        </p>

        <div className="flex items-center justify-between pt-1 border-t" style={{ borderColor: tokens.borderDefault }}>
          <span className="text-[10px] font-mono truncate max-w-[160px]" style={{ color: tokens.textMuted }}>
            {isEn ? 'Interactive guide' : 'Guía interactiva'}
          </span>
          <div className="flex items-center gap-1.5">
            {active.hasPrev && active.onPrev && (
              <button
                type="button"
                onClick={active.onPrev}
                className="px-2 py-1 rounded border text-[11px] font-mono flex items-center gap-1"
                style={{ borderColor: tokens.borderDefault, color: tokens.textSecondary }}
              >
                <ChevronLeft className="w-3 h-3" />
                {isEn ? 'Prev' : 'Ant.'}
              </button>
            )}
            {active.hasNext && active.onNext && (
              <button
                type="button"
                onClick={active.onNext}
                className="px-2.5 py-1 rounded text-[11px] font-mono font-bold flex items-center gap-1"
                style={{ backgroundColor: tokens.accentPrimary, color: tokens.accentPrimaryFg }}
              >
                {isEn ? 'Next' : 'Sig.'}
                <ChevronRight className="w-3 h-3" />
              </button>
            )}
          </div>
        </div>
      </div>
    </div>,
    document.body
  );
};
