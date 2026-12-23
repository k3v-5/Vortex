import React, { useEffect, useState, useCallback } from 'react';
import { VortexModal } from './VortexModal';
import { VortexButton } from './VortexButton';
import { VortexSpinner } from './VortexSpinner';
import { triggerUiSpotlight } from './VortexUiSpotlightHost';
import { useVortexTheme } from '../VortexThemeContext';
import { api } from '../../../api/client';
import type { ScreenVisualGuideDto, ScreenVisualGuideStepDto } from '../../../types/screen-control';
import { Crosshair, ImageOff, Maximize2 } from 'lucide-react';
import { useVortexI18n } from '../VortexI18nContext';
import { useScreenDiagnostics } from '../diagnostics/ScreenDiagnosticContext';
import { VortexVisualGuideLightbox } from './VortexVisualGuideLightbox';

export interface OpenVisualGuidePayload {
  guideCode?: string;
  screenKey?: string;
  adminPreviewGuide?: ScreenVisualGuideDto;
}

type GuideModalListener = (payload: OpenVisualGuidePayload | null) => void;
const modalListeners = new Set<GuideModalListener>();

export function openVisualGuide(payload: OpenVisualGuidePayload) {
  modalListeners.forEach((fn) => fn(payload));
}

export interface VortexVisualGuideModalProps {
  onNavigate?: (screenKey: string) => void;
}

export const VortexVisualGuideModal: React.FC<VortexVisualGuideModalProps> = ({ onNavigate }) => {
  const { tokens } = useVortexTheme();
  const { language } = useVortexI18n();
  const { closeSupportDrawer } = useScreenDiagnostics();
  const isEn = language === 'en';
  const [payload, setPayload] = useState<OpenVisualGuidePayload | null>(null);
  const [guide, setGuide] = useState<ScreenVisualGuideDto | null>(null);
  const [assetUrl, setAssetUrl] = useState<string | null>(null);
  const [selectedIdx, setSelectedIdx] = useState<number>(0);
  const [isLightboxOpen, setIsLightboxOpen] = useState<boolean>(false);
  const [loading, setLoading] = useState<boolean>(false);
  const [errorKey, setErrorKey] = useState<'not_found' | 'load_failed' | null>(null);
  const [errorDetail, setErrorDetail] = useState<string | null>(null);

  useEffect(() => {
    const listener: GuideModalListener = (next) => {
      setPayload(next);
      setSelectedIdx(0);
      setIsLightboxOpen(false);
      setErrorKey(null);
      setErrorDetail(null);
    };
    modalListeners.add(listener);
    return () => {
      modalListeners.delete(listener);
    };
  }, []);

  useEffect(() => {
    let activeBlobUrl: string | null = null;
    let cancelled = false;

    const load = async () => {
      if (!payload) {
        setGuide(null);
        setAssetUrl(null);
        return;
      }
      setLoading(true);
      setErrorKey(null);
      setErrorDetail(null);
      try {
        let resolved: ScreenVisualGuideDto | null = payload.adminPreviewGuide || null;
        if (!resolved && payload.guideCode) {
          resolved = await api.screenControl.getGuideByCode(payload.guideCode);
        } else if (!resolved && payload.screenKey) {
          const list = await api.screenControl.getScreenGuides(payload.screenKey);
          resolved = list[0] || null;
        }
        if (cancelled) return;
        setGuide(resolved);
        if (resolved) {
          const blobUrl = await api.screenControl.fetchGuideAssetBlobUrl(resolved.id);
          if (cancelled) {
            if (blobUrl) URL.revokeObjectURL(blobUrl);
            return;
          }
          activeBlobUrl = blobUrl;
          setAssetUrl(blobUrl);
        } else {
          setErrorKey('not_found');
        }
      } catch (err) {
        if (!cancelled) {
          setErrorKey('load_failed');
          setErrorDetail(err instanceof Error ? err.message : null);
        }
      } finally {
        if (!cancelled) setLoading(false);
      }
    };

    void load();
    return () => {
      cancelled = true;
      if (activeBlobUrl) URL.revokeObjectURL(activeBlobUrl);
    };
  }, [payload]);

  const handleClose = useCallback(() => {
    setIsLightboxOpen(false);
    setPayload(null);
  }, []);

  const focusStepInDom = (steps: ScreenVisualGuideStepDto[], idx: number, screenKey: string) => {
    const step = steps[idx];
    if (!step) return;
    if (onNavigate && screenKey) onNavigate(screenKey);
    handleClose();
    // Always close the Support Copilot drawer backdrop so the focused element is never blurred behind it
    closeSupportDrawer();

    const triggerAt = (targetIdx: number) => {
      const s = steps[targetIdx];
      if (!s) return;
      triggerUiSpotlight({
        targetKey: s.domTargetId,
        title: isEn ? s.titleEn || s.titleEs : s.titleEs || s.titleEn,
        altTitle: isEn ? s.titleEs : s.titleEn,
        instruction: isEn ? s.instructionEn || s.instructionEs : s.instructionEs || s.instructionEn,
        stepLabel: isEn ? `Step ${targetIdx + 1} of ${steps.length}` : `Paso ${targetIdx + 1} de ${steps.length}`,
        hasPrev: targetIdx > 0,
        hasNext: targetIdx < steps.length - 1,
        onPrev: () => triggerAt(targetIdx - 1),
        onNext: () => triggerAt(targetIdx + 1),
      });
    };

    window.setTimeout(() => triggerAt(idx), 160);
  };

  if (!payload) return null;

  const selectedStep = guide?.steps[selectedIdx] || null;
  const guideTitle = guide ? (isEn ? guide.titleEn || guide.titleEs : guide.titleEs || guide.titleEn) : (isEn ? 'Interactive Visual Guide' : 'Guía Visual Interactiva');
  const guideSummary = guide ? (isEn ? guide.summaryEn || guide.summaryEs : guide.summaryEs || guide.summaryEn) : (payload.screenKey || payload.guideCode);
  const error = errorKey === 'not_found'
    ? (isEn ? 'No approved visual guide was found for this screen.' : 'No se encontró una guía visual aprobada para esta pantalla.')
    : errorKey === 'load_failed'
    ? (errorDetail || (isEn ? 'Could not load the visual guide.' : 'No se pudo cargar la guía visual.'))
    : null;

  return (
    <>
    <VortexModal
      isOpen={Boolean(payload)}
      onClose={handleClose}
      badgeCode="VISUAL"
      title={guideTitle}
      subtitle={guideSummary}
      maxWidthClass="max-w-5xl"
      footer={
        <div className="flex items-center justify-between w-full">
          <span className="text-[11px]" style={{ color: tokens.textMuted }}>
            {guide
              ? isEn
                ? `Step ${selectedIdx + 1} of ${guide.steps.length} · Click a step to highlight it on screen`
                : `Paso ${selectedIdx + 1} de ${guide.steps.length} · Haz clic en un paso para señalarlo en pantalla`
              : ''}
          </span>
          <div className="flex items-center gap-2">
            {guide && selectedStep && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={Crosshair}
                onClick={() => focusStepInDom(guide.steps, selectedIdx, guide.screenKey)}
              >
                {isEn ? 'Focus step on screen' : 'Enfocar paso en pantalla'}
              </VortexButton>
            )}
            <VortexButton variant="secondary" size="sm" onClick={handleClose}>
              {isEn ? 'Close' : 'Cerrar'}
            </VortexButton>
          </div>
        </div>
      }
    >
      {loading ? (
        <div className="flex items-center justify-center py-14">
          <VortexSpinner size="lg" label={isEn ? 'Loading visual guide...' : 'Cargando guía visual...'} />
        </div>
      ) : error ? (
        <div className="p-6 text-center text-xs font-mono" style={{ color: tokens.semanticCritText }}>
          {error}
        </div>
      ) : guide ? (
        <div className="grid grid-cols-1 lg:grid-cols-12 gap-4">
          <div
            className="lg:col-span-7 rounded-[6px] border overflow-hidden relative flex items-center justify-center min-h-[260px]"
            style={{ backgroundColor: tokens.bgCanvas, borderColor: tokens.borderDefault }}
          >
            {assetUrl ? (
              <div className="relative w-full group">
                <button
                  type="button"
                  onClick={() => setIsLightboxOpen(true)}
                  className="absolute top-2 right-2 z-10 inline-flex items-center gap-1 px-2 py-1 rounded text-[11px] font-medium border shadow-sm opacity-90 hover:opacity-100"
                  style={{
                    backgroundColor: tokens.bgElevated,
                    borderColor: tokens.borderDefault,
                    color: tokens.textPrimary,
                  }}
                  title={isEn ? 'Expand image' : 'Ampliar imagen'}
                >
                  <Maximize2 className="w-3.5 h-3.5" />
                  <span>{isEn ? 'Expand' : 'Ampliar'}</span>
                </button>
                <img
                  src={assetUrl}
                  alt={guideTitle}
                  onClick={() => setIsLightboxOpen(true)}
                  className="w-full h-auto block select-none cursor-zoom-in"
                />
                {guide.steps.map((step, idx) => {
                  const hasHotspot = Number(step.hotspotWidthPercent) > 0 && Number(step.hotspotHeightPercent) > 0;
                  if (!hasHotspot) return null;
                  const isActive = idx === selectedIdx;
                  const stepTitle = isEn ? step.titleEn || step.titleEs : step.titleEs;
                  return (
                    <button
                      key={step.id || step.stepOrder}
                      type="button"
                      onClick={() => setSelectedIdx(idx)}
                      style={{
                        left: `${step.hotspotXPercent}%`,
                        top: `${step.hotspotYPercent}%`,
                        width: `${Math.max(4, step.hotspotWidthPercent)}%`,
                        height: `${Math.max(3, step.hotspotHeightPercent)}%`,
                        borderColor: isActive ? tokens.accentPrimary : tokens.borderStrong,
                        backgroundColor: isActive
                          ? 'color-mix(in srgb, var(--vtx-accentPrimary) 22%, transparent)'
                          : 'color-mix(in srgb, var(--vtx-bgCanvas) 16%, transparent)',
                      }}
                      className="absolute border-2 rounded-[4px] transition-all cursor-pointer"
                      title={`${step.stepOrder}. ${stepTitle}`}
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
            ) : (
              <div className="p-8 text-center space-y-2" style={{ color: tokens.textMuted }}>
                <ImageOff className="w-8 h-8 mx-auto opacity-60" />
                <div className="text-xs">
                  {isEn
                    ? 'Preview unavailable. Click "Focus" on any step to jump directly to the control on screen.'
                    : 'Vista previa en preparación. Usa el botón «Enfocar» en cualquier paso para ir directo al control en pantalla.'}
                </div>
              </div>
            )}
          </div>

          <div className="lg:col-span-5 space-y-2 max-h-[430px] overflow-y-auto pr-1">
            {guide.steps.map((step, idx) => {
              const isActive = idx === selectedIdx;
              const hasHotspot = Number(step.hotspotWidthPercent) > 0 && Number(step.hotspotHeightPercent) > 0;
              const stepTitle = isEn ? step.titleEn || step.titleEs : step.titleEs;
              const stepInstruction = isEn ? step.instructionEn || step.instructionEs : step.instructionEs;
              return (
                <div
                  key={step.id || step.stepOrder}
                  onClick={() => setSelectedIdx(idx)}
                  className="p-3 rounded-[6px] border cursor-pointer transition-colors space-y-1.5"
                  style={{
                    backgroundColor: isActive ? tokens.bgElevated : tokens.bgSurface,
                    borderColor: isActive ? tokens.accentPrimary : tokens.borderDefault,
                  }}
                >
                  <div className="flex items-center justify-between gap-2">
                    <span className="text-xs font-bold" style={{ color: tokens.textPrimary }}>
                      {step.stepOrder}. {stepTitle}
                    </span>
                  </div>
                  <p className="text-xs leading-relaxed" style={{ color: tokens.textSecondary }}>
                    {stepInstruction}
                  </p>
                  <div className="flex items-center justify-between pt-1">
                    <span className="text-[10px]" style={{ color: tokens.textMuted }}>
                      {hasHotspot
                        ? (isEn ? 'Highlighted on capture' : 'Señalado en captura')
                        : (isEn ? 'Inside form' : 'Dentro del formulario')}
                    </span>
                    <button
                      type="button"
                      onClick={(e) => {
                        e.stopPropagation();
                        focusStepInDom(guide.steps, idx, guide.screenKey);
                      }}
                      className="text-[11px] font-semibold flex items-center gap-1 hover:underline"
                      style={{ color: tokens.accentPrimary }}
                    >
                      <Crosshair className="w-3 h-3" />
                      {isEn ? 'Focus on screen' : 'Enfocar en pantalla'}
                    </button>
                  </div>
                </div>
              );
            })}
          </div>
        </div>
      ) : null}
    </VortexModal>
    {guide && assetUrl && (
      <VortexVisualGuideLightbox
        isOpen={isLightboxOpen}
        onClose={() => setIsLightboxOpen(false)}
        imageUrl={assetUrl}
        title={guideTitle}
        steps={guide.steps}
        selectedIdx={selectedIdx}
        onSelectStep={setSelectedIdx}
        isEn={isEn}
        tokens={tokens}
      />
    )}
    </>
  );
};
