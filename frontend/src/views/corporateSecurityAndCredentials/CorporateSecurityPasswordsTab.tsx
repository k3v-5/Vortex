import React from 'react';
import {
  VortexBlockShell,
  VortexStatusBadge,
  VortexButton,
  VortexInput,
  VortexCopyChip,
 useVortexI18n, } from '../../components/vortex';
import { Lock, ShieldCheck, KeyRound, Unlock } from 'lucide-react';

export interface CorporateSecurityPasswordsTabProps {
  setShowResetModal: (show: boolean) => void;
  generatedToken: string;
  tokenInput: string;
  setTokenInput: (val: string) => void;
  tokenValidationMessage: string;
  handleGenerateToken: () => Promise<void>;
  handleValidateToken: () => Promise<void>;
  handleUnlockUser: (userId: number) => Promise<void>;
}

export const CorporateSecurityPasswordsTab: React.FC<CorporateSecurityPasswordsTabProps> = ({
  setShowResetModal,
  generatedToken,
  tokenInput,
  setTokenInput,
  tokenValidationMessage,
  handleGenerateToken,
  handleValidateToken,
  handleUnlockUser,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-6">
      <div className="grid grid-cols-1 gap-6 lg:grid-cols-3">
        <VortexBlockShell
          businessRulesKey="master"
          title="Políticas de Contraseñas y Acceso"
          subtitle="Rotación bimestral obligatoria, hash PBKDF2 y bloqueo por fuerza bruta."
        >
          <div className="space-y-4 text-sm text-[var(--vtx-textSecondary)]">
            <div className="flex items-center justify-between rounded-lg border border-[var(--vtx-borderDefault)] p-3">
              <div className="flex items-center gap-3">
                <Lock className="h-5 w-5 text-[var(--vtx-semanticCryoText)]" />
                <div>
                  <p className="font-semibold text-[var(--vtx-textPrimary)]">Complejidad de Contraseña</p>
                  <p className="text-xs text-[var(--vtx-textMuted)]">Mínimo 8 caracteres, alfanumérica y caracteres especiales.</p>
                </div>
              </div>
              <VortexStatusBadge status="completed" labelOverride="Activa" />
            </div>

            <div className="flex items-center justify-between rounded-lg border border-[var(--vtx-borderDefault)] p-3">
              <div className="flex items-center gap-3">
                <ShieldCheck className="h-5 w-5 text-[var(--vtx-semanticOkText)]" />
                <div>
                  <p className="font-semibold text-[var(--vtx-textPrimary)]">Protección contra Fuerza Bruta</p>
                  <p className="text-xs text-[var(--vtx-textMuted)]">Bloqueo automático tras 5 intentos fallidos consecutivos.</p>
                </div>
              </div>
              <VortexStatusBadge status="completed" labelOverride="Protegido" />
            </div>

            <div className="pt-2">
              <VortexButton
                variant="cryo"
                icon={KeyRound}
                className="w-full justify-center"
                onClick={() => setShowResetModal(true)}
              >
                Restablecer Contraseña (Admin)
              </VortexButton>
            </div>
          </div>
        </VortexBlockShell>

        <VortexBlockShell
          title={t('Generador de Tokens de Un Solo Uso')}
          subtitle="Tokens temporales con firma criptográfica para confirmación y restablecimiento."
        >
          <div className="space-y-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textMuted)] uppercase block mb-1">Token Generado</label>
              <div className="flex items-center gap-2">
                <div className="flex-1">
                  <VortexInput
                    readOnly
                    value={generatedToken || 'Presione el botón para generar token'}
                  />
                </div>
                {generatedToken && <VortexCopyChip value={generatedToken} />}
              </div>
            </div>

            <VortexButton
              variant="secondary"
              icon={KeyRound}
              className="w-full justify-center"
              onClick={handleGenerateToken}
            >
              Generar Token Seguro
            </VortexButton>

            <div className="border-t border-[var(--vtx-borderDefault)] pt-3">
              <label className="text-xs font-semibold text-[var(--vtx-textMuted)] uppercase block mb-1">Validar Token Recibido</label>
              <div className="flex items-center gap-2">
                <div className="flex-1">
                  <VortexInput
                    placeholder="Pegue aquí el token recibido"
                    value={tokenInput}
                    onChange={(val) => setTokenInput(val)}
                  />
                </div>
                <VortexButton
                  variant="primary"
                  onClick={handleValidateToken}
                >
                  Validar
                </VortexButton>
              </div>
              {tokenValidationMessage && (
                <p className="mt-2 text-xs font-semibold text-[var(--vtx-semanticOkText)]">
                  {tokenValidationMessage}
                </p>
              )}
            </div>
          </div>
        </VortexBlockShell>

        <VortexBlockShell
          title={t('Cuentas Críticas y Bloqueos')}
          subtitle="Supervisión de usuarios con intentos fallidos o credenciales expiradas."
        >
          <div className="space-y-3">
            <div className="rounded-lg border border-[var(--vtx-semanticCritBorder)] bg-[var(--vtx-semanticCritBg)] p-3">
              <div className="flex items-center justify-between">
                <div>
                  <p className="font-semibold text-[var(--vtx-semanticCritText)]">auditor.seguridad (ID: 3)</p>
                  <p className="text-xs text-[var(--vtx-semanticCritText)]">Bloqueado por 3 intentos fallidos.</p>
                </div>
                <VortexButton
                  variant="danger"
                  icon={Unlock}
                  onClick={() => handleUnlockUser(3)}
                >
                  Desbloquear
                </VortexButton>
              </div>
            </div>

            <div className="rounded-lg border border-[var(--vtx-semanticWarnBorder)] bg-[var(--vtx-semanticWarnBg)] p-3">
              <div className="flex items-center justify-between">
                <div>
                  <p className="font-semibold text-[var(--vtx-semanticWarnText)]">operador.trafico (ID: 2)</p>
                  <p className="text-xs text-[var(--vtx-semanticWarnText)]">Contraseña próxima a expirar en 5 días.</p>
                </div>
                <VortexStatusBadge status="warning" labelOverride="Expira Pronto" />
              </div>
            </div>
          </div>
        </VortexBlockShell>
      </div>
    </div>
  );
};
