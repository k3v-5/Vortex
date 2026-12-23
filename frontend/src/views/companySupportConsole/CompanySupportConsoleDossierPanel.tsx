import React from 'react';
import {
  useVortexTheme,
  VortexButton,
  VortexSelect,
  VortexTextarea,
  VortexFormField,
 useVortexI18n, } from '../../components/vortex';
import { SupportChatSessionDetail } from '../../types/support-copilot';
import { AlertTriangle, ShieldCheck, CheckCircle2, Star } from 'lucide-react';

interface CompanySupportConsoleDossierPanelProps {
  selectedSession: SupportChatSessionDetail | null;
  auditGrade: number;
  onAuditGradeChange: (grade: number) => void;
  auditTag: string;
  onAuditTagChange: (tag: string) => void;
  auditNotes: string;
  onAuditNotesChange: (notes: string) => void;
  correctedAnswer: string;
  onCorrectedAnswerChange: (answer: string) => void;
  auditSuccess: boolean;
  onSubmitAudit: () => void;
}

const auditTagOptions = [
  { value: 'ACCURATE', label: 'PRECISA (Respuesta perfecta)' },
  { value: 'MISSING_CONTEXT', label: 'FALTA_CONTEXTO (Requiere más reglas de pantalla)' },
  { value: 'RULE_MISINTERPRETED', label: 'REGLA_MALINTERPRETADA (Política malinterpretada)' },
  { value: 'HALLUCINATION', label: 'ALUCINACIÓN (Información inventada)' },
  { value: 'PROPERLY_ESCALATED', label: 'ESCALADO_CORRECTO (Escalado oportunamente)' },
];

export const CompanySupportConsoleDossierPanel: React.FC<CompanySupportConsoleDossierPanelProps> = ({
  selectedSession,
  auditGrade,
  onAuditGradeChange,
  auditTag,
  onAuditTagChange,
  auditNotes,
  onAuditNotesChange,
  correctedAnswer,
  onCorrectedAnswerChange,
  auditSuccess,
  onSubmitAudit,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <div
      className="lg:col-span-4 rounded-[8px] border flex flex-col overflow-hidden"
      style={{
        backgroundColor: tokens.bgElevated,
        borderColor: tokens.borderDefault,
      }}
    >
      {selectedSession ? (
        <div className="flex-1 overflow-y-auto p-4 space-y-6">
          {/* Section 1: Active Screen Error Dossier */}
          <div>
            <h3 className="text-xs font-bold font-mono uppercase mb-2 flex items-center gap-1.5" style={{ color: tokens.textPrimary }}>
              <AlertTriangle className="w-3.5 h-3.5" style={{ color: tokens.semanticWarnText }} />
              <span>Expediente de Validaciones en Pantalla</span>
            </h3>

            {selectedSession.activeScreenErrors.length === 0 ? (
              <div className="p-3 rounded border text-xs font-mono text-center" style={{ backgroundColor: tokens.bgSurface, borderColor: tokens.borderDefault, color: tokens.textMuted }}>
                No hay capturas de errores de validación activas.
              </div>
            ) : (
              <div className="space-y-2">
                {selectedSession.activeScreenErrors.map((issue, idx) => (
                  <div
                    key={idx}
                    className="p-2.5 rounded border text-xs font-mono"
                    style={{
                      backgroundColor: tokens.bgSurface,
                      borderColor: tokens.borderDefault,
                    }}
                  >
                    <div className="flex items-center justify-between">
                      <span className="font-bold" style={{ color: tokens.textPrimary }}>
                        {issue.fieldLabel || issue.fieldName}
                      </span>
                      <span
                        className="text-[10px] px-1 py-0.5 rounded font-bold uppercase"
                        style={{ backgroundColor: tokens.semanticCritBg, color: tokens.semanticCritText }}
                      >
                        {issue.ruleType}
                      </span>
                    </div>
                    <div className="text-[11px] mt-1" style={{ color: tokens.semanticCritText }}>{issue.errorMessage}</div>
                    {issue.currentRawValue && (
                      <div className="text-[10px] mt-1" style={{ color: tokens.textMuted }}>Valor Ingresado: <code>{issue.currentRawValue}</code></div>
                    )}
                  </div>
                ))}
              </div>
            )}
          </div>

          {/* Section 2: LLM Quality Audit & Corrective Learning */}
          <div className="pt-4 border-t space-y-3" style={{ borderColor: tokens.borderDefault }}>
            <h3 className="text-xs font-bold font-mono uppercase flex items-center gap-1.5" style={{ color: tokens.textPrimary }}>
              <ShieldCheck className="w-3.5 h-3.5" style={{ color: tokens.accentPrimary }} />
              <span>{t('Auditoría de Calidad y Aprendizaje de IA')}</span>
            </h3>

            {auditSuccess && (
              <div
                className="p-2 rounded border text-xs font-mono flex items-center gap-1.5"
                style={{
                  backgroundColor: tokens.semanticOkBg,
                  borderColor: tokens.semanticOkBorder,
                  color: tokens.semanticOkText,
                }}
              >
                <CheckCircle2 className="w-4 h-4" />
                <span>{t('¡Auditoría y respuesta oficial guardadas! Base de conocimiento actualizada.')}</span>
              </div>
            )}

            <div>
              <label className="text-[11px] font-mono block mb-1" style={{ color: tokens.textSecondary }}>
                Calificación de Precisión Técnica (1–5)
              </label>
              <div className="flex items-center gap-1">
                {[1, 2, 3, 4, 5].map((star) => (
                  <VortexButton
                    key={star}
                    variant="ghost"
                    size="xs"
                    onClick={() => onAuditGradeChange(star)}
                    className="!p-1"
                  >
                    <Star
                      className="w-5 h-5"
                      style={{
                        color: auditGrade >= star ? tokens.semanticWarnText : tokens.textMuted,
                        fill: auditGrade >= star ? tokens.semanticWarnText : 'transparent',
                      }}
                    />
                  </VortexButton>
                ))}
                <span className="ml-2 text-xs font-mono font-bold" style={{ color: tokens.textPrimary }}>
                  {auditGrade} / 5
                </span>
              </div>
            </div>

            <VortexFormField label="Etiqueta de Evaluación Diagnóstica">
              <VortexSelect
                value={auditTag}
                onChange={onAuditTagChange}
                options={auditTagOptions}
              />
            </VortexFormField>

            <VortexFormField label="Notas de Auditoría Ejecutiva">
              <VortexTextarea
                value={auditNotes}
                onChange={onAuditNotesChange}
                rows={2}
                placeholder={t('Comentarios técnicos sobre la respuesta del asistente...')}
              />
            </VortexFormField>

            <VortexFormField
              label="Respuesta Oficial Corregida (Entrena el Copilot)"
              hint="Las futuras consultas de IA priorizarán esta respuesta con máxima confianza."
            >
              <VortexTextarea
                value={correctedAnswer}
                onChange={onCorrectedAnswerChange}
                rows={3}
                placeholder={t('Ingrese la respuesta oficial verificada para esta pantalla. Las futuras respuestas de IA utilizarán este contenido como verdad de referencia.')}
              />
            </VortexFormField>

            <div className="pt-2">
              <VortexButton variant="primary" size="sm" onClick={onSubmitAudit}>
                Guardar Evaluación y Actualizar Conocimiento
              </VortexButton>
            </div>
          </div>
        </div>
      ) : (
        <div className="flex-1 flex flex-col items-center justify-center p-6 text-center text-xs font-mono" style={{ color: tokens.textMuted }}>
          El expediente diagnóstico y los controles de auditoría aparecerán al seleccionar una sesión.
        </div>
      )}
    </div>
  );
};
