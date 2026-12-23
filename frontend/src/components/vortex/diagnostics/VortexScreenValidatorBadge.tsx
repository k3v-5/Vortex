import React, { useState } from 'react';
import { AlertTriangle, CheckCircle2, MessageSquare, Bot } from 'lucide-react';
import { useVortexTheme } from '../VortexThemeContext';
import { useVortexI18n } from '../VortexI18nContext';
import { VortexModal } from '../core/VortexModal';
import { ScreenFieldIssue } from '../../../types/support-copilot';
import { useScreenDiagnostics } from './ScreenDiagnosticContext';

export interface VortexScreenValidatorBadgeProps {
  screenKey?: string;
  screenTitle?: string;
  className?: string;
}

export const VortexScreenValidatorBadge: React.FC<VortexScreenValidatorBadgeProps> = ({
  screenKey: propScreenKey,
  screenTitle: propScreenTitle,
  className = '',
}) => {
  const { tokens } = useVortexTheme();
  const { t, language } = useVortexI18n();
  const {
    screenKey: ctxScreenKey,
    screenTitle: ctxScreenTitle,
    issues,
    openSupportDrawer,
  } = useScreenDiagnostics();

  const [isModalOpen, setIsModalOpen] = useState(false);
  const activeKey = propScreenKey || ctxScreenKey;
  const activeTitle = propScreenTitle || ctxScreenTitle;

  const handleFocusField = (fieldName: string) => {
    setIsModalOpen(false);
    setTimeout(() => {
      const el = document.querySelector(`[name="${fieldName}"], #${fieldName}, [data-field="${fieldName}"]`) as HTMLElement;
      if (el) {
        el.scrollIntoView({ behavior: 'smooth', block: 'center' });
        el.focus();
      }
    }, 150);
  };

  const handleAskAiAboutIssue = (issue: ScreenFieldIssue) => {
    setIsModalOpen(false);
    const label = issue.fieldLabel || issue.fieldName;
    const prompt = language === 'en'
      ? `I am having trouble with the field "${label}". The system reports: ${issue.errorMessage}. How do I resolve this properly?`
      : `Tengo un problema con el campo "${label}". El sistema reporta: ${issue.errorMessage}. ¿Cómo puedo corregirlo correctamente?`;
    openSupportDrawer(prompt);
  };

  const hasIssues = issues.length > 0;

  return (
    <>
      <button
        type="button"
        onClick={() => setIsModalOpen(true)}
        className={`inline-flex items-center gap-1.5 px-2.5 py-1 rounded-[6px] text-[11px] font-mono font-medium transition-all shadow-sm ${className}`}
        style={{
          backgroundColor: hasIssues ? tokens.semanticWarnBg : tokens.semanticOkBg,
          color: hasIssues ? tokens.semanticWarnText : tokens.semanticOkText,
          border: `1px solid ${hasIssues ? tokens.semanticWarnBorder : tokens.semanticOkBorder}`,
        }}
        title={t('validator.badgeTitle', 'Validador de Pantalla y Detector de Errores')}
      >
        {hasIssues ? (
          <>
            <AlertTriangle className="w-3.5 h-3.5 shrink-0" />
            <span>{issues.length} {issues.length > 1 ? t('validator.fieldIssues', 'Incidencias de Campo') : t('validator.fieldIssue', 'Incidencia de Campo')}</span>
          </>
        ) : (
          <>
            <CheckCircle2 className="w-3.5 h-3.5 shrink-0" />
            <span>{t('validator.badgeReady', '0 Incidencias · Pantalla Lista')}</span>
          </>
        )}
      </button>

      <VortexModal
        isOpen={isModalOpen}
        onClose={() => setIsModalOpen(false)}
        title={`${t('validator.diagnosticsTitle', 'Diagnóstico de Pantalla')} · ${activeTitle}`}
      >
        <div className="space-y-4">
          <div
            className="p-3 rounded-[6px] text-xs font-mono"
            style={{
              backgroundColor: hasIssues ? tokens.semanticWarnBg : tokens.semanticOkBg,
              color: hasIssues ? tokens.semanticWarnText : tokens.semanticOkText,
              border: `1px solid ${hasIssues ? tokens.semanticWarnBorder : tokens.semanticOkBorder}`,
            }}
          >
            <div className="font-bold flex items-center gap-1.5">
              {hasIssues ? <AlertTriangle className="w-4 h-4 shrink-0" /> : <CheckCircle2 className="w-4 h-4 shrink-0" />}
              <span>
                {hasIssues
                  ? `${issues.length} ${t('validator.issuesDetected', 'incidencia(s) de campo detectada(s). Corríjalas abajo o escale al Asistente.')}`
                  : t('validator.allCompliant', 'Todos los campos cumplen con las especificaciones de formato. La pantalla está lista para procesarse.')}
              </span>
            </div>
            <div className="mt-1 text-[11px] opacity-80">{t('validator.screenKey', 'Clave de Pantalla:')} <code>{activeKey}</code></div>
          </div>

          {hasIssues ? (
            <div className="space-y-3 max-h-[380px] overflow-y-auto pr-1">
              {issues.map((issue, idx) => (
                <div
                  key={`${issue.fieldName}-${idx}`}
                  className="p-3 rounded-[6px] border text-xs"
                  style={{
                    backgroundColor: tokens.bgElevated,
                    borderColor: tokens.borderDefault,
                  }}
                >
                  <div className="flex items-start justify-between gap-2">
                    <div>
                      <div className="font-semibold text-sm font-mono" style={{ color: tokens.textPrimary }}>
                        {issue.fieldLabel || issue.fieldName}
                        <span className="ml-2 text-[10px] px-1.5 py-0.5 rounded uppercase font-bold" style={{ backgroundColor: tokens.bgSurface, color: tokens.semanticCritText }}>
                          {issue.ruleType}
                        </span>
                      </div>
                      <div className="text-xs mt-1" style={{ color: tokens.semanticCritText }}>
                        {t(issue.errorMessage)}
                      </div>
                      {issue.remediationHint && (
                        <div className="text-[11px] mt-1.5 font-mono" style={{ color: tokens.textSecondary }}>
                          💡 <strong>{t('validator.remediation', 'Corrección:')}</strong> {t(issue.remediationHint)}
                        </div>
                      )}
                    </div>
                  </div>

                  <div className="mt-3 flex items-center justify-end gap-2">
                    <button
                      type="button"
                      onClick={() => handleFocusField(issue.fieldName)}
                      className="px-2.5 py-1 rounded text-xs font-medium border font-mono transition-colors"
                      style={{
                        backgroundColor: tokens.bgSurface,
                        borderColor: tokens.borderDefault,
                        color: tokens.textPrimary,
                      }}
                    >
                      {t('validator.focusField', 'Enfocar Campo')}
                    </button>
                    <button
                      type="button"
                      onClick={() => handleAskAiAboutIssue(issue)}
                      className="px-2.5 py-1 rounded text-xs font-medium font-mono transition-opacity hover:opacity-90 flex items-center gap-1"
                      style={{ backgroundColor: tokens.accentPrimary, color: tokens.accentPrimaryFg }}
                    >
                      <Bot className="w-3.5 h-3.5" />
                      {t('validator.askCopilot', 'Consultar Copiloto IA')}
                    </button>
                  </div>
                </div>
              ))}
            </div>
          ) : (
            <div className="py-8 text-center text-xs font-mono" style={{ color: tokens.textMuted }}>
              <CheckCircle2 className="w-10 h-10 mx-auto mb-2" style={{ color: tokens.semanticOkText }} />
              <div>{t('validator.noErrors', 'Sin errores de validación ni campos obligatorios faltantes.')}</div>
              <div className="mt-1">{t('validator.safeToProceed', 'Puede guardar o proceder con esta transacción de forma segura.')}</div>
            </div>
          )}

          <div className="pt-2 border-t flex items-center justify-between" style={{ borderColor: tokens.borderDefault }}>
            <button
              type="button"
              onClick={() => {
                setIsModalOpen(false);
                openSupportDrawer();
              }}
              className="text-xs font-mono flex items-center gap-1.5 hover:underline"
              style={{ color: tokens.accentPrimary }}
            >
              <MessageSquare className="w-3.5 h-3.5" />
              {t('validator.openDrawer', 'Abrir Panel del Asistente')}
            </button>
            <button
              type="button"
              onClick={() => setIsModalOpen(false)}
              className="min-h-[36px] px-3.5 py-1.5 text-xs rounded-[6px] font-medium border font-mono transition-colors"
              style={{
                backgroundColor: tokens.bgElevated,
                borderColor: tokens.borderDefault,
                color: tokens.textPrimary,
              }}
            >
              {t('common.close', 'Cerrar')}
            </button>
          </div>
        </div>
      </VortexModal>
    </>
  );
};
