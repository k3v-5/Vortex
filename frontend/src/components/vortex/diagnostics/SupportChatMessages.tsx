import React from 'react';
import {
  Bot,
  User,
  UserCheck,
  ShieldAlert,
  ThumbsUp,
  ThumbsDown,
  CheckCircle2,
  Star,
} from 'lucide-react';
import { VortexThemeTokens } from '../vortex-tokens';
import { useVortexI18n } from '../VortexI18nContext';
import { VortexSpinner } from '../core/VortexSpinner';
import {
  ScreenFieldIssue,
  SupportChatSessionDetail,
} from '../../../types/support-copilot';
import {
  COPILOT_QUICK_PROMPTS,
  formatCopilotSenderLabel,
  FormattedCopilotMessage,
} from './supportDrawerUtils';

export interface SupportChatMessagesProps {
  activeSession: SupportChatSessionDetail | null;
  issues: ScreenFieldIssue[];
  screenTitle: string;
  isLoading?: boolean;
  isSubmittingCsat?: boolean;
  csatRating: number | null;
  csatComment: string;
  csatSubmitted: boolean;
  showTechnicalCodes?: boolean;
  onSetInputText: (text: string) => void;
  onQuickSend?: (prompt: string) => void;
  onNavigate?: (routeKey: string) => void;
  onBeforeFocus?: () => void;
  onRateMessage: (messageId: number, isHelpful: boolean) => void;
  onSetCsatRating: (rating: number) => void;
  onSetCsatComment: (comment: string) => void;
  onSubmitCsat: () => void;
  tokens: VortexThemeTokens;
}

export const SupportChatMessages: React.FC<SupportChatMessagesProps> = ({
  activeSession,
  issues,
  screenTitle,
  isLoading = false,
  isSubmittingCsat = false,
  csatRating,
  csatComment,
  csatSubmitted,
  showTechnicalCodes = false,
  onSetInputText,
  onQuickSend,
  onNavigate,
  onBeforeFocus,
  onRateMessage,
  onSetCsatRating,
  onSetCsatComment,
  onSubmitCsat,
  tokens,
}) => {
  const { t, language } = useVortexI18n();
  const isEn = language === 'en';

  return (
    <div className="flex-1 overflow-y-auto p-4 space-y-3">
      {isLoading && (!activeSession || activeSession.messages.length === 0) ? (
        <div className="h-full flex flex-col items-center justify-center p-6">
          <VortexSpinner
            variant="ring"
            size="lg"
            label={isEn ? 'Loading assistant...' : 'Cargando asistente...'}
            tokens={tokens}
          />
        </div>
      ) : !activeSession || activeSession.messages.length === 0 ? (
        <div className="h-full flex flex-col items-center justify-center text-center p-6 space-y-3">
          <Bot className="w-12 h-12" style={{ color: tokens.accentPrimary }} />
          <div className="font-bold text-sm" style={{ color: tokens.textPrimary }}>
            {t('copilot.assistScreen', '¿Cómo puedo ayudarte en {screenTitle}?', { screenTitle })}
          </div>
          <p className="text-xs font-mono max-w-sm" style={{ color: tokens.textMuted }}>
            {t('copilot.capabilities', 'Conozco el flujo de esta pantalla, totales operativos en vivo de tu empresa, tus permisos y las políticas vigentes.')}
          </p>
          <div className="flex flex-wrap items-center justify-center gap-1.5 pt-1 max-w-sm">
            {COPILOT_QUICK_PROMPTS.map((chip) => {
              const prompt = isEn ? chip.promptEn : chip.promptEs;
              return (
                <button
                  key={chip.labelEs}
                  type="button"
                  onClick={() => (onQuickSend ? onQuickSend(prompt) : onSetInputText(prompt))}
                  className="px-2.5 py-1.5 rounded-[6px] text-[11px] font-medium border transition-opacity hover:opacity-90"
                  style={{
                    backgroundColor: tokens.bgElevated,
                    borderColor: tokens.borderDefault,
                    color: tokens.accentPrimary,
                  }}
                >
                  {isEn ? chip.labelEn : chip.labelEs}
                </button>
              );
            })}
          </div>
          {issues.length > 0 && (
            <button
              type="button"
              onClick={() => {
                const prompt = isEn
                  ? `Help me fix the ${issues.length} active validation error(s) on this screen.`
                  : `Ayúdame a corregir los ${issues.length} errores de validación activos en esta pantalla.`;
                if (onQuickSend) onQuickSend(prompt);
                else onSetInputText(prompt);
              }}
              className="px-3 py-1.5 rounded text-xs font-mono border"
              style={{
                backgroundColor: tokens.bgElevated,
                borderColor: tokens.borderDefault,
                color: tokens.accentPrimary,
              }}
            >
              {t('copilot.analyzeIssues', 'Analizar incidencias activas')} ({issues.length})
            </button>
          )}
        </div>
      ) : (
        activeSession.messages.map((msg) => {
          const isUser = msg.senderType === 'USER';
          const isHandoff = msg.senderType === 'SYSTEM_HANDOFF';
          const isExec = msg.senderType === 'HUMAN_EXECUTIVE';

          if (isHandoff) {
            return (
              <div
                key={msg.id}
                className="p-2.5 rounded-[6px] text-center text-xs font-mono my-2 border"
                style={{
                  backgroundColor: tokens.semanticCryoBg,
                  borderColor: tokens.semanticCryoBorder,
                  color: tokens.semanticCryoText,
                }}
              >
                <div className="font-bold flex items-center justify-center gap-1.5">
                  <ShieldAlert className="w-3.5 h-3.5" />
                  {formatCopilotSenderLabel(msg.senderType, msg.senderDisplayName, isEn)}: {msg.messageText}
                </div>
              </div>
            );
          }

          return (
            <div
              key={msg.id}
              className={`flex flex-col ${isUser ? 'items-end' : 'items-start'}`}
            >
              <div className="flex items-center gap-1.5 text-[10px] font-mono mb-1" style={{ color: tokens.textMuted }}>
                {isUser ? (
                  <User className="w-3 h-3" />
                ) : isExec ? (
                  <UserCheck className="w-3 h-3" style={{ color: tokens.semanticOkText }} />
                ) : (
                  <Bot className="w-3 h-3" style={{ color: tokens.accentPrimary }} />
                )}
                <span>{formatCopilotSenderLabel(msg.senderType, msg.senderDisplayName, isEn)}</span>
                <span>• {new Date(msg.sentAtUtc).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })}</span>
              </div>

              <div
                className="p-3 rounded-[8px] max-w-[88%] text-xs leading-relaxed"
                style={{
                  backgroundColor: isUser ? tokens.accentPrimary : tokens.bgElevated,
                  color: isUser ? tokens.accentPrimaryFg : tokens.textPrimary,
                  border: isUser ? 'none' : `1px solid ${tokens.borderDefault}`,
                }}
              >
                {isUser ? (
                  <div className="whitespace-pre-wrap">{msg.messageText}</div>
                ) : (
                  <FormattedCopilotMessage
                    text={msg.messageText}
                    accentColor={tokens.accentPrimary}
                    borderColor={tokens.borderDefault}
                    showTechnicalCodes={showTechnicalCodes}
                    isEn={isEn}
                    onNavigate={onNavigate}
                    onBeforeFocus={onBeforeFocus}
                  />
                )}

                {/* Botones de valoración del asistente */}
                {msg.senderType === 'AI_COPILOT' && (
                  <div className="mt-2 pt-2 border-t flex items-center justify-between text-[10px] font-mono opacity-80" style={{ borderColor: tokens.borderDefault }}>
                    <span>{t('copilot.wasHelpful', '¿Fue útil esta respuesta?')}</span>
                    <div className="flex items-center gap-2">
                      <button
                        type="button"
                        onClick={() => onRateMessage(msg.id, true)}
                        className="p-1 rounded hover:bg-vtx-subtle"
                        style={msg.isHelpfulByUser === true ? { color: tokens.semanticOkText, fontWeight: 700 } : undefined}
                        title={t('copilot.helpful', 'Útil')}
                      >
                        <ThumbsUp className="w-3.5 h-3.5" />
                      </button>
                      <button
                        type="button"
                        onClick={() => onRateMessage(msg.id, false)}
                        className="p-1 rounded hover:bg-vtx-subtle"
                        style={msg.isHelpfulByUser === false ? { color: tokens.semanticCritText, fontWeight: 700 } : undefined}
                        title={t('copilot.notHelpful', 'No fue útil')}
                      >
                        <ThumbsDown className="w-3.5 h-3.5" />
                      </button>
                    </div>
                  </div>
                )}
              </div>
            </div>
          );
        })
      )}

      {isLoading && activeSession && activeSession.messages.length > 0 && (
        <div className="flex flex-col items-start">
          <div className="flex items-center gap-1.5 text-[10px] font-mono mb-1" style={{ color: tokens.textMuted }}>
            <Bot className="w-3 h-3" style={{ color: tokens.accentPrimary }} />
            <span>{isEn ? 'Vortex Assistant' : 'Asistente Vortex'}</span>
          </div>
          <div
            className="px-3 py-2.5 rounded-[8px] border text-xs inline-flex items-center gap-2"
            style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault, color: tokens.textSecondary }}
          >
            <VortexSpinner variant="ring" size="sm" tokens={tokens} />
            <span>{isEn ? 'Preparing response...' : 'Preparando respuesta...'}</span>
          </div>
        </div>
      )}

      {/* CSAT Rating Card if session resolved */}
      {activeSession && (activeSession.status === 'RESOLVED' || activeSession.status === 'CLOSED') && (
        <div
          className="p-3 rounded-[8px] border text-xs font-mono my-3"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
        >
          <div className="font-bold mb-1" style={{ color: tokens.textPrimary }}>
            {t('copilot.csatPrompt', '¿Cómo calificaría esta experiencia de soporte?')}
          </div>
          {csatSubmitted || activeSession.userCsatRating ? (
            <div className="font-semibold flex items-center gap-1.5 mt-2" style={{ color: tokens.semanticOkText }}>
              <CheckCircle2 className="w-4 h-4" />
              <span>{t('copilot.csatThanks', '¡Gracias! Su retroalimentación ha sido registrada.')}</span>
            </div>
          ) : (
            <div className="space-y-2 mt-2">
              <div className="flex items-center gap-1">
                {[1, 2, 3, 4, 5].map((star) => (
                  <button
                    key={star}
                    type="button"
                    onClick={() => onSetCsatRating(star)}
                    className="p-1"
                  >
                    <Star
                      className="w-5 h-5"
                      style={{
                        color: csatRating && csatRating >= star ? tokens.semanticWarnText : tokens.textMuted,
                        fill: csatRating && csatRating >= star ? tokens.semanticWarnText : 'transparent',
                      }}
                    />
                  </button>
                ))}
              </div>
              <input
                type="text"
                value={csatComment}
                onChange={(e) => onSetCsatComment(e.target.value)}
                placeholder={t('copilot.csatCommentPlaceholder', 'Comentarios opcionales...')}
                className="w-full px-2.5 py-1.5 text-xs rounded border bg-transparent font-mono"
                style={{ borderColor: tokens.borderDefault, color: tokens.textPrimary }}
              />
              <div className="flex justify-end">
                <button
                  type="button"
                  disabled={!csatRating || isSubmittingCsat}
                  onClick={onSubmitCsat}
                  className="px-3 py-1 rounded text-xs font-bold disabled:opacity-50 inline-flex items-center gap-1.5"
                  style={{ backgroundColor: tokens.accentPrimary, color: tokens.accentPrimaryFg }}
                >
                  {isSubmittingCsat && <VortexSpinner variant="ring" size="sm" color={tokens.accentPrimaryFg} tokens={tokens} />}
                  <span>{t('copilot.submitRating', 'Enviar Calificación')}</span>
                </button>
              </div>
            </div>
          )}
        </div>
      )}
    </div>
  );
};
