import React from 'react';
import { ArrowUpRight, BookOpen, Crosshair, Send, Sparkles, UserCheck } from 'lucide-react';
import { VortexThemeTokens } from '../vortex-tokens';
import { VortexSpinner } from '../core/VortexSpinner';
import { triggerUiSpotlight } from '../core/VortexUiSpotlightHost';
import { openVisualGuide } from '../core/VortexVisualGuideModal';

export interface QuickPromptChip {
  labelEs: string;
  labelEn: string;
  promptEs: string;
  promptEn: string;
}

export const COPILOT_QUICK_PROMPTS: QuickPromptChip[] = [
  {
    labelEs: '¿Cómo funciona?',
    labelEn: 'How does it work?',
    promptEs: '¿Cómo funciona esta pantalla y qué pasos debo seguir?',
    promptEn: 'How does this screen work and what steps should I follow?',
  },
  {
    labelEs: 'Resumen de datos',
    labelEn: 'Live summary',
    promptEs: 'Dame un resumen operativo y totales actuales de este módulo.',
    promptEn: 'Give me an operational summary and live totals for this module.',
  },
  {
    labelEs: 'Mis permisos',
    labelEn: 'My permissions',
    promptEs: '¿Qué permisos activos tengo en el sistema?',
    promptEn: 'What active permissions do I have in the system?',
  },
  {
    labelEs: 'Políticas empresa',
    labelEn: 'Company policies',
    promptEs: '¿Qué políticas y reglas operativas aplican en mi empresa?',
    promptEn: 'What company policies and business rules apply?',
  },
  {
    labelEs: 'Ir a otro módulo',
    labelEn: 'Open another module',
    promptEs: 'Ir a otro módulo disponible',
    promptEn: 'Open another available module',
  },
];

export function formatCopilotTierLabel(tier: string | undefined, isEn: boolean): string {
  switch (tier) {
    case 'TIER1_VALIDATOR':
      return isEn ? 'FIELD VALIDATOR' : 'VALIDADOR';
    case 'TIER2_AI_COPILOT':
      return isEn ? 'OPERATIONAL ASSISTANT' : 'ASISTENTE OPERATIVO';
    case 'TIER3_HUMAN_EXECUTIVE':
      return isEn ? 'SUPPORT EXECUTIVE' : 'EJECUTIVO DE SOPORTE';
    default:
      return isEn ? 'ASSISTANT' : 'ASISTENTE';
  }
}

export function formatCopilotStatusLabel(status: string | undefined, isEn: boolean): string {
  switch (status) {
    case 'AI_ACTIVE':
      return isEn ? 'ACTIVE' : 'ACTIVO';
    case 'ESCALATED_PENDING':
      return isEn ? 'QUEUED FOR SUPPORT' : 'EN COLA SOPORTE';
    case 'EXECUTIVE_ACTIVE':
      return isEn ? 'EXECUTIVE ONLINE' : 'EJECUTIVO EN LÍNEA';
    case 'RESOLVED':
      return isEn ? 'RESOLVED' : 'RESUELTO';
    case 'CLOSED':
      return isEn ? 'CLOSED' : 'CERRADO';
    default:
      return isEn ? 'READY' : 'LISTO';
  }
}

export function formatCopilotSenderLabel(senderType: string, senderDisplayName: string, isEn: boolean): string {
  if (senderType === 'SYSTEM_HANDOFF' || senderDisplayName === 'System Dispatcher') {
    return isEn ? 'System Dispatcher' : 'Coordinador del Sistema';
  }
  if (senderType === 'AI_COPILOT') {
    if (
      senderDisplayName.includes('OPENAI_COMPATIBLE') ||
      senderDisplayName.includes('LOCAL_RULE_ENGINE') ||
      senderDisplayName.startsWith('AI Copilot') ||
      senderDisplayName.includes('Vortex')
    ) {
      return isEn ? 'Vortex Assistant' : 'Asistente Vortex';
    }
  }
  return senderDisplayName;
}

function renderInlineFormatting(text: string): React.ReactNode[] {
  const parts = text.split(/(\*\*[^*]+\*\*|`[^`]+`)/g);
  return parts.map((part, idx) => {
    if (part.startsWith('**') && part.endsWith('**') && part.length > 4) {
      return (
        <strong key={idx} className="font-bold">
          {part.slice(2, -2)}
        </strong>
      );
    }
    if (part.startsWith('`') && part.endsWith('`') && part.length > 2) {
      return (
        <code key={idx} className="px-1 py-0.5 rounded bg-vtx-subtle font-mono text-[11px]">
          {part.slice(1, -1)}
        </code>
      );
    }
    return <React.Fragment key={idx}>{part}</React.Fragment>;
  });
}

function sanitizeCopilotLine(line: string, showTechnicalCodes: boolean, isEn: boolean): string {
  let clean = line
    .replace(/\*\*Fuentes verificadas \(RAG\):\*\*/gi, isEn ? '**Operational guidance & policies:**' : '**Guía y políticas aplicables:**')
    .replace(/\*\*Grounded Sources \(RAG\):\*\*/gi, isEn ? '**Operational guidance & policies:**' : '**Guía y políticas aplicables:**')
    .replace(/\*\*Guía y políticas aplicables:\*\*/gi, isEn ? '**Relevant operational guidance:**' : '**Guía y políticas relevantes:**')
    .replace(/\*\*Operational guidance & policies:\*\*/gi, isEn ? '**Relevant operational guidance:**' : '**Guía y políticas relevantes:**')
    .replace(/\*\*Guía y políticas relevantes:\*\*/gi, isEn ? '**Relevant operational guidance:**' : '**Guía y políticas relevantes:**')
    .replace(/\*\*Relevant operational guidance:\*\*/gi, isEn ? '**Relevant operational guidance:**' : '**Guía y políticas relevantes:**')
    .replace(/\(enum\)\.\.\s*Tipo:\s*enum\.\s*Requerimiento:/gi, isEn ? 'List selection ·' : 'Selección de lista ·')
    .replace(/\(\w+\)\.\.\s*Tipo:\s*\w+\.\s*/gi, '');

  if (!showTechnicalCodes) {
    clean = clean
      .replace(/^\[(Regla\s+[^|\]]+|Rule\s+[^|\]]+|Campo|Field|Manifiesto|Manifest|Base Auditada|Audited Knowledge)[^\]]*\]\s*/i, '')
      .replace(/\*\*([^*]+)\*\*\s*\([A-Z0-9_]{3,}\):/g, '**$1:**');
  }
  return clean;
}

interface FormattedMessageProps {
  text: string;
  accentColor: string;
  borderColor: string;
  showTechnicalCodes?: boolean;
  isEn?: boolean;
  onNavigate?: (routeKey: string) => void;
  onBeforeFocus?: () => void;
}

export const FormattedCopilotMessage: React.FC<FormattedMessageProps> = ({
  text,
  accentColor,
  borderColor,
  showTechnicalCodes = false,
  isEn = false,
  onNavigate,
  onBeforeFocus,
}) => {
  const lines = text.split(/\r?\n/);

  return (
    <div className="space-y-1.5 text-xs leading-relaxed">
      {lines.map((line, index) => {
        const cleanedLine = sanitizeCopilotLine(line, showTechnicalCodes, isEn);
        const trimmed = cleanedLine.trim();
        if (!trimmed) {
          return <div key={index} className="h-1" />;
        }

        const navMatch = trimmed.match(/^\[\[(?:UI_NAV|NAV):([^|\]]+)\|([^\]]+)\]\]$/);
        if (navMatch) {
          const [, routeKey, label] = navMatch;
          return (
            <button
              key={index}
              type="button"
              onClick={() => onNavigate?.(routeKey.trim())}
              className="mt-1 mr-1.5 inline-flex items-center gap-1.5 px-2.5 py-1.5 rounded-[6px] border text-[11px] font-semibold transition-opacity hover:opacity-90"
              style={{
                borderColor: accentColor,
                color: accentColor,
                backgroundColor: 'color-mix(in srgb, var(--vtx-accentPrimary) 10%, transparent)',
              }}
            >
              <span>{label}</span>
              <ArrowUpRight className="w-3.5 h-3.5" />
            </button>
          );
        }

        const focusMatch = trimmed.match(/^\[\[UI_FOCUS:([^|\]]+)\|([^\]]+)\]\]$/);
        if (focusMatch) {
          const [, rawTarget, label] = focusMatch;
          const parts = rawTarget.split('::');
          const navScreen = parts.length > 1 ? parts[0].trim() : '';
          const domTarget = (parts.length > 1 ? parts[1] : parts[0]).trim();
          return (
            <button
              key={index}
              type="button"
              onClick={() => {
                if (navScreen && onNavigate) onNavigate(navScreen);
                onBeforeFocus?.();
                const humanTitle = label.replace(/^(Enfocar|Focus)\s+/i, '').trim();
                window.setTimeout(
                  () => triggerUiSpotlight({ targetKey: domTarget, title: humanTitle }),
                  navScreen ? 180 : 120
                );
              }}
              className="mt-1 mr-1.5 inline-flex items-center gap-1.5 px-2.5 py-1.5 rounded-[6px] border text-[11px] font-semibold transition-opacity hover:opacity-90"
              style={{
                borderColor: accentColor,
                color: accentColor,
                backgroundColor: 'color-mix(in srgb, var(--vtx-accentPrimary) 12%, transparent)',
              }}
            >
              <Crosshair className="w-3.5 h-3.5" />
              <span>{label}</span>
            </button>
          );
        }

        const guideMatch = trimmed.match(/^\[\[UI_GUIDE:([^|\]]+)\|([^\]]+)\]\]$/);
        if (guideMatch) {
          const [, guideCode, label] = guideMatch;
          return (
            <button
              key={index}
              type="button"
              onClick={() => openVisualGuide({ guideCode: guideCode.trim() })}
              className="mt-1 mr-1.5 inline-flex items-center gap-1.5 px-2.5 py-1.5 rounded-[6px] border text-[11px] font-semibold transition-opacity hover:opacity-90"
              style={{
                borderColor: accentColor,
                color: accentColor,
                backgroundColor: 'color-mix(in srgb, var(--vtx-accentPrimary) 12%, transparent)',
              }}
            >
              <BookOpen className="w-3.5 h-3.5" />
              <span>{label}</span>
            </button>
          );
        }

        if (trimmed.startsWith('### ')) {
          return (
            <div key={index} className="font-bold text-[13px] pt-0.5 flex items-center gap-1.5">
              <Sparkles className="w-3.5 h-3.5 shrink-0" style={{ color: accentColor }} />
              <span>{renderInlineFormatting(trimmed.slice(4))}</span>
            </div>
          );
        }

        if (trimmed.startsWith('- ')) {
          return (
            <div key={index} className="pl-2 border-l-2 ml-0.5" style={{ borderColor }}>
              {renderInlineFormatting(trimmed.slice(2))}
            </div>
          );
        }

        return <div key={index}>{renderInlineFormatting(cleanedLine)}</div>;
      })}
    </div>
  );
};

interface SupportDrawerFooterProps {
  tokens: VortexThemeTokens;
  isEn: boolean;
  isLoading: boolean;
  isEscalating?: boolean;
  isAiActive: boolean;
  isResolvedLocked: boolean;
  inputText: string;
  onChangeInput: (val: string) => void;
  onSend: () => void;
  onQuickSend: (prompt: string) => void;
  onEscalate: () => void;
  t: (key: string, fallback?: string) => string;
}

export const SupportDrawerFooter: React.FC<SupportDrawerFooterProps> = ({
  tokens,
  isEn,
  isLoading,
  isEscalating = false,
  isAiActive,
  isResolvedLocked,
  inputText,
  onChangeInput,
  onSend,
  onQuickSend,
  onEscalate,
  t,
}) => (
  <div
    className="p-3 border-t space-y-2"
    style={{
      backgroundColor: tokens.bgElevated,
      borderColor: tokens.borderDefault,
    }}
  >
    {isAiActive && (
      <>
        <div className="flex flex-wrap gap-1">
          {COPILOT_QUICK_PROMPTS.slice(0, 4).map((chip) => (
            <button
              key={chip.labelEs}
              type="button"
              disabled={isLoading}
              onClick={() => onQuickSend(isEn ? chip.promptEn : chip.promptEs)}
              className="px-2 py-1 rounded text-[10px] border hover:opacity-85 disabled:opacity-50"
              style={{
                backgroundColor: tokens.bgSurface,
                borderColor: tokens.borderDefault,
                color: tokens.textSecondary,
              }}
            >
              {isEn ? chip.labelEn : chip.labelEs}
            </button>
          ))}
        </div>
        <div className="flex items-center justify-between text-[11px] font-mono">
          <span style={{ color: tokens.textMuted }}>
            {t('copilot.needHuman', '¿Requiere atención de un asesor?')}
          </span>
          <button
            type="button"
            disabled={isLoading || isEscalating}
            onClick={onEscalate}
            className="hover:underline font-bold inline-flex items-center gap-1 disabled:opacity-55"
            style={{ color: tokens.semanticWarnText }}
          >
            {isEscalating ? (
              <VortexSpinner variant="ring" size="sm" color={tokens.semanticWarnText} tokens={tokens} />
            ) : (
              <UserCheck className="w-3.5 h-3.5" />
            )}
            <span>{t('copilot.escalate', 'Transferir a Soporte Ejecutivo')}</span>
          </button>
        </div>
      </>
    )}

    <div className="flex items-center gap-2">
      <input
        type="text"
        value={inputText}
        onChange={(e) => onChangeInput(e.target.value)}
        onKeyDown={(e) => e.key === 'Enter' && !e.shiftKey && onSend()}
        disabled={isLoading || isResolvedLocked}
        placeholder={t('copilot.inputPlaceholder', 'Pregunta qué hace esta pantalla, totales, permisos o errores...')}
        className="flex-1 min-h-[40px] px-3 py-2 rounded-[6px] text-xs font-mono border focus:outline-none"
        style={{
          backgroundColor: tokens.bgSurface,
          borderColor: tokens.borderDefault,
          color: tokens.textPrimary,
        }}
      />
      <button
        type="button"
        onClick={onSend}
        disabled={isLoading || isEscalating || !inputText.trim()}
        className="px-4 py-2 min-h-[40px] rounded-[6px] text-xs font-bold font-mono flex items-center gap-1.5 transition-opacity disabled:opacity-55"
        style={{ backgroundColor: tokens.accentPrimary, color: tokens.accentPrimaryFg }}
      >
        {isLoading ? (
          <VortexSpinner variant="ring" size="sm" color={tokens.accentPrimaryFg} tokens={tokens} />
        ) : (
          <Send className="w-3.5 h-3.5" />
        )}
        <span>{t('copilot.send', 'Enviar')}</span>
      </button>
    </div>
  </div>
);
