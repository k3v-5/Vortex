import React from 'react';
import { useVortexTheme, VortexButton, VortexTextarea, useVortexI18n } from '../../components/vortex';
import { SupportChatSessionDetail } from '../../types/support-copilot';
import { Bot, User, UserCheck, Send } from 'lucide-react';

interface CompanySupportConsoleChatPanelProps {
  selectedSession: SupportChatSessionDetail | null;
  onClaim: () => void;
  replyText: string;
  onReplyTextChange: (text: string) => void;
  onSendReply: (markResolved: boolean) => void;
  isSubmittingReply: boolean;
}

export const CompanySupportConsoleChatPanel: React.FC<CompanySupportConsoleChatPanelProps> = ({
  selectedSession,
  onClaim,
  replyText,
  onReplyTextChange,
  onSendReply,
  isSubmittingReply,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <div
      className="lg:col-span-5 rounded-[8px] border flex flex-col overflow-hidden"
      style={{
        backgroundColor: tokens.bgElevated,
        borderColor: tokens.borderDefault,
      }}
    >
      {selectedSession ? (
        <>
          {/* Conversation Header */}
          <div className="p-3 border-b flex items-center justify-between" style={{ borderColor: tokens.borderDefault }}>
            <div>
              <div className="text-xs font-bold font-mono" style={{ color: tokens.textPrimary }}>
                {selectedSession.subject}
              </div>
              <div className="text-[11px] font-mono mt-0.5" style={{ color: tokens.textMuted }}>
                Usuario: <strong>{selectedSession.userFullName}</strong> · Pantalla: <code>{selectedSession.screenKey}</code>
              </div>
            </div>

            {selectedSession.status === 'ESCALATED_PENDING' && (
              <VortexButton variant="primary" size="sm" onClick={onClaim}>
                Tomar Sesión
              </VortexButton>
            )}
          </div>

          {/* Messages Thread */}
          <div className="flex-1 overflow-y-auto p-4 space-y-3">
            {selectedSession.messages.map((msg) => {
              const isUser = msg.senderType === 'USER';
              const isHandoff = msg.senderType === 'SYSTEM_HANDOFF';
              const isExec = msg.senderType === 'HUMAN_EXECUTIVE';

              if (isHandoff) {
                return (
                  <div
                    key={msg.id}
                    className="p-2 rounded text-center text-xs font-mono my-2 border"
                    style={{
                      backgroundColor: tokens.semanticCryoBg,
                      borderColor: tokens.semanticCryoBorder,
                      color: tokens.semanticCryoText,
                    }}
                  >
                    🛡️ {msg.messageText}
                  </div>
                );
              }

              return (
                <div
                  key={msg.id}
                  className={`flex flex-col ${isExec ? 'items-end' : 'items-start'}`}
                >
                  <div className="flex items-center gap-1.5 text-[10px] font-mono mb-1" style={{ color: tokens.textMuted }}>
                    {isUser ? (
                      <User className="w-3 h-3" style={{ color: tokens.semanticWarnText }} />
                    ) : isExec ? (
                      <UserCheck className="w-3 h-3" style={{ color: tokens.semanticOkText }} />
                    ) : (
                      <Bot className="w-3 h-3" style={{ color: tokens.semanticCryoText }} />
                    )}
                    <span>{msg.senderDisplayName}</span>
                    <span>• {new Date(msg.sentAtUtc).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })}</span>
                  </div>

                  <div
                    className="p-3 rounded-[8px] max-w-[90%] text-xs leading-relaxed whitespace-pre-wrap"
                    style={{
                      backgroundColor: isExec ? tokens.accentPrimary : isUser ? tokens.bgSurface : tokens.bgElevated,
                      color: isExec ? tokens.accentPrimaryFg : tokens.textPrimary,
                      border: isExec ? 'none' : `1px solid ${tokens.borderDefault}`,
                    }}
                  >
                    {msg.messageText}
                  </div>
                </div>
              );
            })}
          </div>

          {/* Reply Input Box */}
          <div className="p-3 border-t space-y-2" style={{ borderColor: tokens.borderDefault }}>
            <VortexTextarea
              value={replyText}
              onChange={onReplyTextChange}
              placeholder={t('Escriba la respuesta oficial para el usuario...')}
              rows={3}
            />
            <div className="flex items-center justify-between">
              <span className="text-[10px] font-mono" style={{ color: tokens.textMuted }}>
                Las respuestas se reflejan de inmediato en el panel del usuario.
              </span>
              <div className="flex items-center gap-2">
                <VortexButton
                  variant="success"
                  size="sm"
                  loading={isSubmittingReply} disabled={isSubmittingReply || !replyText.trim()}
                  onClick={() => onSendReply(true)}
                >
                  Enviar y Resolver
                </VortexButton>
                <VortexButton
                  variant="primary"
                  size="sm"
                  disabled={isSubmittingReply || !replyText.trim()}
                  onClick={() => onSendReply(false)}
                  icon={Send}
                  loading={isSubmittingReply}
                >
                  Enviar Respuesta
                </VortexButton>
              </div>
            </div>
          </div>
        </>
      ) : (
        <div className="flex-1 flex flex-col items-center justify-center p-6 text-center text-xs font-mono" style={{ color: tokens.textMuted }}>
          Seleccione un ticket de la cola izquierda para visualizar la conversación en vivo.
        </div>
      )}
    </div>
  );
};
