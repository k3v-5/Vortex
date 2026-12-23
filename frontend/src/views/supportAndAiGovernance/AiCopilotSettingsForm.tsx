import React from 'react';
import { CheckCircle2, Sliders } from 'lucide-react';
import {
  VortexButton,
  VortexSelect,
  VortexInput,
  VortexTextarea,
  VortexCheckbox,
  VortexFormField,
  useVortexTheme,
} from '../../components/vortex';
import { TenantCopilotSettings } from '../../types/support-copilot';

interface AiCopilotSettingsFormProps {
  settings: TenantCopilotSettings;
  setSettings: React.Dispatch<React.SetStateAction<TenantCopilotSettings | null>>;
  onSaveSettings: () => void;
  isSaving: boolean;
  saveSuccess: boolean;
}

export const AiCopilotSettingsForm: React.FC<AiCopilotSettingsFormProps> = ({
  settings,
  setSettings,
  onSaveSettings,
  isSaving,
  saveSuccess,
}) => {
  const { tokens } = useVortexTheme();

  return (
    <div
      className="p-6 rounded-2xl border space-y-6 max-w-3xl"
      style={{
        backgroundColor: tokens.bgElevated,
        borderColor: tokens.borderDefault,
      }}
    >
      <div
        className="flex items-center justify-between border-b pb-4"
        style={{ borderColor: tokens.borderDefault }}
      >
        <div>
          <h3 className="text-sm font-bold font-mono uppercase" style={{ color: tokens.textPrimary }}>
            Configuración de Asistente IA y Motor de Escalamiento
          </h3>
          <p className="text-xs font-mono mt-0.5" style={{ color: tokens.textMuted }}>
            Ajuste de umbrales para transferencia automática a ejecutivos de soporte técnico
          </p>
        </div>
        <Sliders className="w-5 h-5" style={{ color: tokens.accentPrimary }} />
      </div>

      {saveSuccess && (
        <div
          className="p-3 rounded-xl border text-xs font-mono flex items-center gap-2"
          style={{
            backgroundColor: tokens.semanticOkBg,
            borderColor: tokens.semanticOkBorder,
            color: tokens.semanticOkText,
          }}
        >
          <CheckCircle2 className="w-4 h-4 shrink-0" />
          <span>¡Configuración del Asistente IA actualizada exitosamente!</span>
        </div>
      )}

      <div className="space-y-4 text-xs font-mono">
        <VortexFormField label="Proveedor de Motor IA Activo">
          <VortexSelect
            value={settings.activeProvider}
            onChange={(val) => setSettings({ ...settings, activeProvider: val })}
            options={[
              {
                value: 'OPENAI_COMPATIBLE',
                label: 'OPENAI_COMPATIBLE (Ollama / OpenAI HTTP Compatible)',
              },
              {
                value: 'OLLAMA_LOCAL',
                label: 'OLLAMA_LOCAL (Servidor Ollama Local Privado)',
              },
              {
                value: 'AZURE_OPENAI',
                label: 'AZURE_OPENAI (Azure OpenAI Service)',
              },
              {
                value: 'LOCAL_RULE_ENGINE',
                label: 'LOCAL_RULE_ENGINE (Motor Determinista Local sin LLM)',
              },
            ]}
          />
        </VortexFormField>

        <VortexFormField label="Identificador del Modelo">
          <VortexInput
            value={settings.modelName}
            onChange={(val) => setSettings({ ...settings, modelName: val })}
            placeholder="qwen2.5:3b"
          />
        </VortexFormField>

        <VortexFormField label="URL de Endpoint Personalizado (Opcional)">
          <VortexInput
            value={settings.endpointUrl || ''}
            onChange={(val) => setSettings({ ...settings, endpointUrl: val })}
            placeholder="http://127.0.0.1:11434/v1/chat/completions"
          />
        </VortexFormField>

        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
          <VortexFormField
            label={`Umbral de Confianza Mínimo (${settings.confidenceThreshold})`}
            hint="Escalar si la confianza cae por debajo de este valor"
          >
            <VortexInput
              type="range"
              min="0.10"
              max="1.00"
              step="0.05"
              value={settings.confidenceThreshold}
              onChange={(val) =>
                setSettings({ ...settings, confidenceThreshold: parseFloat(val) || 0.5 })
              }
            />
          </VortexFormField>

          <VortexFormField
            label={`Turnos Máximos de Asistente antes de Escalar (${settings.maxAiTurnsBeforeEscalation})`}
          >
            <VortexInput
              type="number"
              min={1}
              max={20}
              value={settings.maxAiTurnsBeforeEscalation}
              onChange={(val) =>
                setSettings({
                  ...settings,
                  maxAiTurnsBeforeEscalation: parseInt(val, 10) || 4,
                })
              }
            />
          </VortexFormField>
        </div>

        <div className="pt-2 space-y-2">
          <VortexCheckbox
            label="Escalar automáticamente cuando el usuario indique 'No fue útil' (👎)"
            checked={settings.autoEscalateOnNegativeFeedback}
            onChange={(checked) =>
              setSettings({ ...settings, autoEscalateOnNegativeFeedback: checked })
            }
          />

          <VortexCheckbox
            label="Escalar a cola de soporte humano si el proveedor LLM externo no está disponible"
            checked={settings.autoEscalateOnProviderOffline}
            onChange={(checked) =>
              setSettings({ ...settings, autoEscalateOnProviderOffline: checked })
            }
          />
        </div>

        <VortexFormField label="Plantilla de Prompt de Sistema del Asistente">
          <VortexTextarea
            value={settings.systemPromptTemplate}
            onChange={(val) => setSettings({ ...settings, systemPromptTemplate: val })}
            rows={3}
          />
        </VortexFormField>

        <div
          className="pt-4 border-t flex justify-end"
          style={{ borderColor: tokens.borderDefault }}
        >
          <VortexButton
            variant="primary"
            onClick={onSaveSettings}
            loading={isSaving} disabled={isSaving}
          >
            {isSaving ? 'Guardando...' : 'Guardar Políticas de IA'}
          </VortexButton>
        </div>
      </div>
    </div>
  );
};
