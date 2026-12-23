import React, { useEffect, useState } from 'react';
import { RotateCcw, X, ZoomIn, ZoomOut } from 'lucide-react';
import { type VortexThemeTokens } from '../vortex-tokens';
import type { ScreenVisualGuideStepDto } from '../../../types/screen-control';

export interface VortexVisualGuideLightboxProps {
  isOpen: boolean;
  onClose: () => void;
  imageUrl: string;
  title: string;
  steps: ScreenVisualGuideStepDto[];
  selectedIdx: number;
  onSelectStep: (idx: number) => void;
  isEn: boolean;
  tokens: VortexThemeTokens;
}

const MIN_ZOOM = 1;
const MAX_ZOOM = 2.5;
const ZOOM_STEP = 0.25;

export const VortexVisualGuideLightbox: React.FC<VortexVisualGuideLightboxProps> = ({
  isOpen,
  onClose,
  imageUrl,
  title,
  steps,
  selectedIdx,
  onSelectStep,
  isEn,
  tokens,
}) => {
  const [zoom, setZoom] = useState<number>(1);

  useEffect(() => {
    if (!isOpen) {
      setZoom(1);
      return;
    }
    const onKeyDown = (e: KeyboardEvent) => {
      if (e.key === 'Escape') onClose();
      else if (e.key === '+' || e.key === '=') setZoom((z) => Math.min(MAX_ZOOM, +(z + ZOOM_STEP).toFixed(2)));
      else if (e.key === '-') setZoom((z) => Math.max(MIN_ZOOM, +(z - ZOOM_STEP).toFixed(2)));
      else if (e.key === '0') setZoom(1);
    };
    window.addEventListener('keydown', onKeyDown);
    return () => window.removeEventListener('keydown', onKeyDown);
  }, [isOpen, onClose]);

  if (!isOpen) return null;

  const activeStep = steps[selectedIdx] || null;
  const activeStepTitle = activeStep ? (isEn ? activeStep.titleEn || activeStep.titleEs : activeStep.titleEs) : '';

  return (
    <div
      className="fixed inset-0 z-[90] flex flex-col backdrop-blur-sm"
      style={{ backgroundColor: 'color-mix(in srgb, var(--vtx-bgCanvas) 92%, transparent)' }}
      role="dialog"
      aria-modal="true"
      aria-label={title}
      onClick={onClose}
    >
      <div
        className="shrink-0 px-4 py-2.5 border-b flex items-center justify-between gap-3"
        style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}
        onClick={(e) => e.stopPropagation()}
      >
        <div className="min-w-0">
          <div className="text-xs font-bold truncate" style={{ color: tokens.textPrimary }}>
            {title}
          </div>
          {activeStep && (
            <div className="text-[11px] truncate" style={{ color: tokens.textSecondary }}>
              {isEn ? `Step ${activeStep.stepOrder}: ${activeStepTitle}` : `Paso ${activeStep.stepOrder}: ${activeStepTitle}`}
            </div>
          )}
        </div>

        <div className="flex items-center gap-1.5 shrink-0">
          <button
            type="button"
            onClick={() => setZoom((z) => Math.max(MIN_ZOOM, +(z - ZOOM_STEP).toFixed(2)))}
            disabled={zoom <= MIN_ZOOM}
            title={isEn ? 'Zoom out (-)' : 'Alejar (-)'}
            aria-label={isEn ? 'Zoom out' : 'Alejar'}
            className="p-1.5 rounded border disabled:opacity-40"
            style={{ backgroundColor: tokens.bgSurface, borderColor: tokens.borderDefault, color: tokens.textPrimary }}
          >
            <ZoomOut className="w-4 h-4" />
          </button>
          <span className="text-[11px] font-mono w-12 text-center select-none" style={{ color: tokens.textPrimary }}>
            {Math.round(zoom * 100)}%
          </span>
          <button
            type="button"
            onClick={() => setZoom((z) => Math.min(MAX_ZOOM, +(z + ZOOM_STEP).toFixed(2)))}
            disabled={zoom >= MAX_ZOOM}
            title={isEn ? 'Zoom in (+)' : 'Acercar (+)'}
            aria-label={isEn ? 'Zoom in' : 'Acercar'}
            className="p-1.5 rounded border disabled:opacity-40"
            style={{ backgroundColor: tokens.bgSurface, borderColor: tokens.borderDefault, color: tokens.textPrimary }}
          >
            <ZoomIn className="w-4 h-4" />
          </button>
          <button
            type="button"
            onClick={() => setZoom(1)}
            disabled={zoom === 1}
            title={isEn ? 'Reset zoom (0)' : 'Restablecer (0)'}
            aria-label={isEn ? 'Reset zoom' : 'Restablecer zoom'}
            className="p-1.5 rounded border disabled:opacity-40"
            style={{ backgroundColor: tokens.bgSurface, borderColor: tokens.borderDefault, color: tokens.textPrimary }}
          >
            <RotateCcw className="w-4 h-4" />
          </button>
          <button
            type="button"
            onClick={onClose}
            title={isEn ? 'Close (Esc)' : 'Cerrar (Esc)'}
            aria-label={isEn ? 'Close preview' : 'Cerrar vista ampliada'}
            className="ml-2 p-1.5 rounded border"
            style={{ backgroundColor: tokens.bgSurface, borderColor: tokens.borderDefault, color: tokens.textPrimary }}
          >
            <X className="w-4 h-4" />
          </button>
        </div>
      </div>

      <div
        className="flex-1 overflow-auto p-4 flex items-start justify-center"
        onClick={onClose}
      >
        <div
          className="relative inline-block shadow-2xl rounded-[6px] overflow-visible my-auto"
          style={{ width: `${Math.round(zoom * 100)}%`, maxWidth: zoom === 1 ? '1380px' : 'none', minWidth: 'min(92vw, 960px)' }}
          onClick={(e) => e.stopPropagation()}
        >
          <img
            src={imageUrl}
            alt={title}
            onClick={() => setZoom((z) => (z < 1.75 ? 2 : 1))}
            className={`w-full h-auto block select-none rounded-[6px] ${zoom < 1.75 ? 'cursor-zoom-in' : 'cursor-zoom-out'}`}
          />
          {steps.map((step, idx) => {
            const hasHotspot = Number(step.hotspotWidthPercent) > 0 && Number(step.hotspotHeightPercent) > 0;
            if (!hasHotspot) return null;
            const isActive = idx === selectedIdx;
            const stepLabel = isEn ? step.titleEn || step.titleEs : step.titleEs;
            return (
              <button
                key={step.id || step.stepOrder}
                type="button"
                onClick={() => onSelectStep(idx)}
                style={{
                  left: `${step.hotspotXPercent}%`,
                  top: `${step.hotspotYPercent}%`,
                  width: `${Math.max(4, step.hotspotWidthPercent)}%`,
                  height: `${Math.max(3, step.hotspotHeightPercent)}%`,
                  borderColor: isActive ? tokens.accentPrimary : tokens.borderStrong,
                  backgroundColor: isActive
                    ? 'color-mix(in srgb, var(--vtx-accentPrimary) 24%, transparent)'
                    : 'color-mix(in srgb, var(--vtx-bgCanvas) 18%, transparent)',
                }}
                className="absolute border-2 rounded-[4px] transition-all cursor-pointer"
                title={`${step.stepOrder}. ${stepLabel}`}
              >
                <span
                  className="absolute -top-2.5 -left-2.5 w-5 h-5 rounded-full text-[10px] font-mono font-bold flex items-center justify-center shadow"
                  style={{
                    backgroundColor: isActive ? tokens.accentPrimary : tokens.bgElevated,
                    color: isActive ? tokens.accentPrimaryFg : tokens.textPrimary,
                    border: isActive ? 'none' : `1px solid ${tokens.borderStrong}`,
                  }}
                >
                  {step.stepOrder}
                </span>
              </button>
            );
          })}
        </div>
      </div>
    </div>
  );
};
