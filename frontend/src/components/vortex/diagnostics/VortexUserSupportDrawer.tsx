import React, { useState, useEffect } from 'react';
import { useVortexTheme } from '../VortexThemeContext';
import { useVortexI18n } from '../VortexI18nContext';
import { api } from '../../../api/client';
import { SupportChatSessionDetail } from '../../../types/support-copilot';
import { AlertTriangle, BookOpen, Plus, Bot, X } from 'lucide-react';
import { openVisualGuide } from '../core/VortexVisualGuideModal';
import { useFeatureFlag } from '../../../hooks/useFeatureFlag';
import { useAuth } from '../../../contexts/AuthContext';
import { useScreenDiagnostics } from './ScreenDiagnosticContext';
import { SupportChatMessages } from './SupportChatMessages';
import {
  SupportDrawerFooter,
  formatCopilotStatusLabel,
  formatCopilotTierLabel,
} from './supportDrawerUtils';

export interface VortexUserSupportDrawerProps {
  companyId?: number;
  onNavigate?: (view: string) => void;
}

export const VortexUserSupportDrawer: React.FC<VortexUserSupportDrawerProps> = ({
  companyId: _companyId,
  onNavigate,
}) => {
  const { tokens } = useVortexTheme();
  const { t, language } = useVortexI18n();
  const isEn = language === 'en';
  const { user } = useAuth();
  const showTechnicalCodes = Boolean(
    user?.isSuperAdmin || user?.roles?.some((r) => /admin|support|soporte/i.test(r))
  );
  const { visualGuidesEnabled } = useFeatureFlag();
  const {
    screenKey,
    screenTitle,
    issues,
    liveSnapshot,
    isDrawerOpen,
    closeSupportDrawer,
    preloadedPrompt,
  } = useScreenDiagnostics();

  const [activeSession, setActiveSession] = useState<SupportChatSessionDetail | null>(null);
  const [inputText, setInputText] = useState('');
  const [isLoading, setIsLoading] = useState(false);
  const [isSubmittingCsat, setIsSubmittingCsat] = useState(false);
  const [isEscalating, setIsEscalating] = useState(false);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [csatRating, setCsatRating] = useState<number | null>(null);
  const [csatComment, setCsatComment] = useState('');
  const [csatSubmitted, setCsatSubmitted] = useState(false);

  // Initialize or fetch sessions when drawer opens
  useEffect(() => {
    if (!isDrawerOpen) return;

    if (preloadedPrompt) {
      setInputText(preloadedPrompt);
    }

    const loadRecentSession = async () => {
      try {
        setIsLoading(true);
        setErrorMessage(null);
        const sessions = await api.supportCopilot.getUserSessions();
        const active =
          sessions.find((s) => s.screenKey === screenKey && s.status !== 'RESOLVED' && s.status !== 'CLOSED') ||
          sessions.find((s) => s.status === 'ESCALATED_PENDING' || s.status === 'EXECUTIVE_ACTIVE');
        if (active) {
          const detail = await api.supportCopilot.getUserSessionById(active.id);
          setActiveSession(detail);
        } else {
          setActiveSession(null);
        }
      } catch (err: unknown) {
        setErrorMessage(err instanceof Error ? err.message : t('support.errorLoading', 'Error al cargar sesiones de soporte'));
      } finally {
        setIsLoading(false);
      }
    };

    loadRecentSession();
  }, [isDrawerOpen, preloadedPrompt, screenKey]);

  // Refresca en vivo la conversación cuando está escalada o atendida por un ejecutivo
  useEffect(() => {
    if (!isDrawerOpen || !activeSession) return;
    if (activeSession.status !== 'ESCALATED_PENDING' && activeSession.status !== 'EXECUTIVE_ACTIVE') return;

    const timer = window.setInterval(async () => {
      try {
        const refreshed = await api.supportCopilot.getUserSessionById(activeSession.id);
        setActiveSession(refreshed);
      } catch {
        // Silencioso en sondeo de fondo para no interrumpir la lectura
      }
    }, 5000);
    return () => window.clearInterval(timer);
  }, [isDrawerOpen, activeSession?.id, activeSession?.status]);

  const sendMessageText = async (rawText: string) => {
    const text = rawText.trim();
    if (!text) return;

    setInputText('');
    setIsLoading(true);
    setErrorMessage(null);

    try {
      if (!activeSession) {
        const newSession = await api.supportCopilot.createUserSession({
          screenKey,
          screenTitle,
          subject: text.slice(0, 100),
          initialMessage: text,
          activeScreenIssues: issues,
          language,
          liveSnapshot,
        });
        setActiveSession(newSession);
      } else {
        await api.supportCopilot.sendUserMessage(activeSession.id, {
          sessionId: activeSession.id,
          messageText: text,
          screenKey,
          activeScreenIssues: issues,
          language,
          liveSnapshot,
        });
        const refreshed = await api.supportCopilot.getUserSessionById(activeSession.id);
        setActiveSession(refreshed);
      }
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : t('support.errorSending', 'Error al enviar mensaje'));
    } finally {
      setIsLoading(false);
    }
  };

  const handleSendMessage = () => sendMessageText(inputText);

  const handleStartNewChat = () => {
    setActiveSession(null);
    setCsatRating(null);
    setCsatComment('');
    setCsatSubmitted(false);
    setErrorMessage(null);
  };

  const handleNavigateFromAssistant = (routeKey: string) => {
    if (onNavigate) {
      onNavigate(routeKey);
      closeSupportDrawer();
    }
  };

  const handleEscalateToExecutive = async () => {
    if (!activeSession) return;
    setIsEscalating(true);
    setErrorMessage(null);
    try {
      const updated = await api.supportCopilot.escalateUserSession(activeSession.id, {
        sessionId: activeSession.id,
        reason: isEn
          ? 'User requested direct assistance from a support executive.'
          : 'El usuario solicitó atención directa de un ejecutivo de soporte.',
        activeScreenIssues: issues,
        language,
      });
      setActiveSession(updated);
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : t('support.errorEscalating', 'Error al escalar sesión'));
    } finally {
      setIsEscalating(false);
    }
  };

  const handleRateMessage = async (messageId: number, isHelpful: boolean) => {
    if (!activeSession) return;
    setErrorMessage(null);
    try {
      await api.supportCopilot.submitUserFeedback({
        sessionId: activeSession.id,
        messageId,
        isHelpfulByUser: isHelpful,
        language,
      });
      const refreshed = await api.supportCopilot.getUserSessionById(activeSession.id);
      setActiveSession(refreshed);
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : t('support.errorFeedback', 'Error al calificar mensaje'));
    }
  };

  const handleSubmitCsat = async () => {
    if (!activeSession || !csatRating) return;
    setIsSubmittingCsat(true);
    setErrorMessage(null);
    try {
      await api.supportCopilot.submitUserFeedback({
        sessionId: activeSession.id,
        sessionCsatRating: csatRating,
        sessionFeedbackComment: csatComment,
        language,
      });
      setCsatSubmitted(true);
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : t('support.errorCsat', 'Error al enviar CSAT'));
    } finally {
      setIsSubmittingCsat(false);
    }
  };

  if (!isDrawerOpen) return null;

  return (
    <div
      className="fixed inset-0 z-50 overflow-hidden backdrop-blur-sm flex justify-end transition-opacity"
      style={{ backgroundColor: 'color-mix(in srgb, var(--vtx-bgCanvas) 45%, transparent)' }}
    >
      <div
        className="w-full max-w-lg h-full flex flex-col shadow-2xl border-l animate-in slide-in-from-right duration-200"
        style={{
          backgroundColor: tokens.bgCanvas,
          borderColor: tokens.borderDefault,
        }}
      >
        {/* Drawer Header */}
        <div
          className="p-4 border-b flex items-center justify-between"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
        >
          <div className="flex items-center gap-2.5">
            <div
              className="w-8 h-8 rounded-full flex items-center justify-center"
              style={{ backgroundColor: tokens.accentPrimary, color: tokens.accentPrimaryFg }}
            >
              <Bot className="w-5 h-5" />
            </div>
            <div>
              <h2 className="text-sm font-bold flex items-center gap-2" style={{ color: tokens.textPrimary }}>
                {t('support.drawerTitle', 'Asistente Operativo Vortex')}
                <span className="text-[10px] px-1.5 py-0.5 rounded font-mono font-bold" style={{ backgroundColor: tokens.bgSurface, color: tokens.accentPrimary }}>
                  {t('support.aiPlusSupport', 'IA + Soporte')}
                </span>
              </h2>
              <div className="text-[11px] font-mono truncate max-w-[260px]" style={{ color: tokens.textMuted }}>
                {screenTitle || screenKey}
              </div>
            </div>
          </div>
          <div className="flex items-center gap-1.5">
            {visualGuidesEnabled && (
              <button
                type="button"
                onClick={() => openVisualGuide({ screenKey })}
                className="px-2 py-1 rounded text-[11px] font-mono border flex items-center gap-1 hover:opacity-85 transition-opacity"
                style={{
                  backgroundColor: tokens.bgSurface,
                  borderColor: tokens.borderDefault,
                  color: tokens.accentPrimary,
                }}
                title={t('support.visualGuide', 'Ver guía visual de esta pantalla')}
              >
                <BookOpen className="w-3 h-3" />
                <span>{t('support.guideBtn', 'Guía Visual')}</span>
              </button>
            )}
            {activeSession && (
              <button
                type="button"
                onClick={handleStartNewChat}
                className="px-2 py-1 rounded text-[11px] font-mono border flex items-center gap-1 hover:opacity-85 transition-opacity"
                style={{
                  backgroundColor: tokens.bgSurface,
                  borderColor: tokens.borderDefault,
                  color: tokens.textSecondary,
                }}
              >
                <Plus className="w-3 h-3" />
                <span>{t('support.newChat', 'Nueva')}</span>
              </button>
            )}
            <button
              type="button"
              onClick={closeSupportDrawer}
              title={t('common.close', 'Cerrar')}
              aria-label={t('common.close', 'Cerrar')}
              className="p-1.5 rounded-full hover:bg-vtx-subtle transition-colors"
              style={{ color: tokens.textMuted }}
            >
              <X className="w-5 h-5" />
            </button>
          </div>
        </div>

        {/* Error Banner */}
        {errorMessage && (
          <div
            className="px-4 py-2 border-b text-xs font-mono flex items-center justify-between"
            style={{
              backgroundColor: tokens.semanticCritBg,
              borderColor: tokens.semanticCritBorder,
              color: tokens.semanticCritText,
            }}
          >
            <span>{errorMessage}</span>
            <button
              type="button"
              onClick={() => setErrorMessage(null)}
              className="text-[10px] underline ml-2 hover:opacity-80"
            >
              {t('common.dismiss', 'Descartar')}
            </button>
          </div>
        )}

        {/* Screen Context & Issues Banner */}
        {issues.length > 0 && (
          <div
            className="px-4 py-2 border-b text-xs font-mono flex items-center justify-between"
            style={{
              backgroundColor: tokens.semanticWarnBg,
              borderColor: tokens.semanticWarnBorder,
              color: tokens.semanticWarnText,
            }}
          >
            <div className="flex items-center gap-1.5">
              <AlertTriangle className="w-4 h-4 shrink-0" />
              <span>{issues.length} {t('support.linkedIssues', 'error(es) de validación de pantalla activos vinculados a este chat')}</span>
            </div>
          </div>
        )}

        {/* Status Indicator */}
        {activeSession && (
          <div className="px-4 py-2 border-b text-xs flex items-center justify-between font-mono" style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}>
            <div className="flex items-center gap-2">
              <span className="text-[10px]" style={{ color: tokens.textMuted }}>{t('copilot.tierLabel', 'NIVEL:')}</span>
              <span className="font-bold uppercase" style={{ color: tokens.accentPrimary }}>
                {formatCopilotTierLabel(activeSession.currentTier, isEn)}
              </span>
            </div>
            <div className="flex items-center gap-2">
              <span className="text-[10px]" style={{ color: tokens.textMuted }}>{t('copilot.statusLabel', 'ESTATUS:')}</span>
              <span className="px-2 py-0.5 rounded text-[10px] font-bold" style={{ backgroundColor: activeSession.status === 'AI_ACTIVE' ? tokens.semanticCryoBg : activeSession.status === 'EXECUTIVE_ACTIVE' ? tokens.semanticOkBg : tokens.bgSurface, color: activeSession.status === 'AI_ACTIVE' ? tokens.semanticCryoText : activeSession.status === 'EXECUTIVE_ACTIVE' ? tokens.semanticOkText : tokens.textMuted }}>
                {formatCopilotStatusLabel(activeSession.status, isEn)}
              </span>
            </div>
          </div>
        )}

        {/* Message Thread Component */}
        <SupportChatMessages
          activeSession={activeSession}
          issues={issues}
          screenTitle={screenTitle}
          isLoading={isLoading}
          isSubmittingCsat={isSubmittingCsat}
          csatRating={csatRating}
          csatComment={csatComment}
          csatSubmitted={csatSubmitted}
          showTechnicalCodes={showTechnicalCodes}
          onSetInputText={setInputText}
          onQuickSend={sendMessageText}
          onNavigate={handleNavigateFromAssistant}
          onBeforeFocus={closeSupportDrawer}
          onRateMessage={handleRateMessage}
          onSetCsatRating={setCsatRating}
          onSetCsatComment={setCsatComment}
          onSubmitCsat={handleSubmitCsat}
          tokens={tokens}
        />

        <SupportDrawerFooter
          tokens={tokens}
          isEn={isEn}
          isLoading={isLoading}
          isEscalating={isEscalating}
          isAiActive={activeSession?.status === 'AI_ACTIVE'}
          isResolvedLocked={activeSession?.status === 'RESOLVED' && csatSubmitted}
          inputText={inputText}
          onChangeInput={setInputText}
          onSend={handleSendMessage}
          onQuickSend={sendMessageText}
          onEscalate={handleEscalateToExecutive}
          t={t}
        />
      </div>
    </div>
  );
};
