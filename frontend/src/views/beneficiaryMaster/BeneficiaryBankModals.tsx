import React from 'react';
import { Check, X } from 'lucide-react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexTextarea,
  VortexButton,
  VortexSpinner, useVortexI18n,
} from '../../components/vortex';
import type {
  BeneficiaryDisbursementAccountDto,
  CreateBeneficiaryBankAccountRequest,
} from '../../types/modular-engine';

interface BeneficiaryAddBankModalProps {
  tokens: any;
  isOpen: boolean;
  onClose: () => void;
  newBankAccount: CreateBeneficiaryBankAccountRequest;
  setNewBankAccount: React.Dispatch<React.SetStateAction<CreateBeneficiaryBankAccountRequest>>;
  onSubmit: (e: React.FormEvent) => Promise<void>;
  actionLoading: boolean;
}

export const BeneficiaryAddBankModal: React.FC<BeneficiaryAddBankModalProps> = ({
  tokens,
  isOpen,
  onClose,
  newBankAccount,
  setNewBankAccount,
  onSubmit,
  actionLoading,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      tokens={tokens}
      isOpen={isOpen}
      onClose={onClose}
      title="Registrar Cuenta Bancaria / CLABE"
      subtitle={t('Asignación de cuenta bancaria receptora para pagos y dispersión de cuentas por pagar.')}
      maxWidthClass="max-w-xl"
    >
      <form onSubmit={onSubmit} className="space-y-3">
        <div>
          <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Institución Bancaria *</label>
          <VortexInput
            required
            value={newBankAccount.bankName}
            onChange={(v) => setNewBankAccount({ ...newBankAccount, bankName: v })}
          />
        </div>
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Clave SAT Banco *</label>
            <VortexInput
              required
              maxLength={10}
              className="font-mono"
              value={newBankAccount.bankCodeSat}
              onChange={(v) => setNewBankAccount({ ...newBankAccount, bankCodeSat: v })}
            />
          </div>
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Moneda')}</label>
            <VortexSelect
              value={newBankAccount.currency}
              onChange={(v) => setNewBankAccount({ ...newBankAccount, currency: v })}
              options={[
                { value: 'MXN', label: 'Pesos Mexicanos (MXN)' },
                { value: 'USD', label: 'Dólares Americanos (USD)' },
              ]}
            />
          </div>
        </div>
        <div>
          <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Cuenta CLABE (18 dígitos) *</label>
          <VortexInput
            required
            maxLength={18}
            placeholder="012180001234567890"
            className="font-mono"
            value={newBankAccount.clabeNumber}
            onChange={(v) => setNewBankAccount({ ...newBankAccount, clabeNumber: v })}
          />
        </div>
        <div>
          <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Titular de la Cuenta *</label>
          <VortexInput
            required
            value={newBankAccount.accountHolderName}
            onChange={(v) => setNewBankAccount({ ...newBankAccount, accountHolderName: v })}
          />
        </div>
        <div className="pt-1">
          <VortexCheckbox
            id="isDefaultAccount"
            checked={newBankAccount.isDefault}
            onChange={(c) => setNewBankAccount({ ...newBankAccount, isDefault: c })}
            label="Establecer como cuenta principal de dispersión"
          />
        </div>
        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="ghost" size="sm" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" size="sm" type="submit" disabled={actionLoading}>
            {actionLoading ? <VortexSpinner /> : 'Guardar Cuenta'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface BeneficiaryVerifyBankModalProps {
  tokens: any;
  isOpen: boolean;
  onClose: () => void;
  selectedAccount: BeneficiaryDisbursementAccountDto | null;
  verifyDecision: 'VERIFICADA' | 'RECHAZADA';
  setVerifyDecision: (decision: 'VERIFICADA' | 'RECHAZADA') => void;
  verifyReason: string;
  setVerifyReason: (reason: string) => void;
  onConfirm: () => Promise<void>;
  actionLoading: boolean;
}

export const BeneficiaryVerifyBankModal: React.FC<BeneficiaryVerifyBankModalProps> = ({
  tokens,
  isOpen,
  onClose,
  selectedAccount,
  verifyDecision,
  setVerifyDecision,
  verifyReason,
  setVerifyReason,
  onConfirm,
  actionLoading,
}) => {
  const { t } = useVortexI18n();
  if (!selectedAccount) return null;

  return (
    <VortexModal
      tokens={tokens}
      isOpen={isOpen}
      onClose={onClose}
      title={t('Dictamen de Cuenta Bancaria CLABE')}
      subtitle={`Banco: ${selectedAccount.bankName} | CLABE: ${selectedAccount.clabeNumber}`}
      maxWidthClass="max-w-xl"
    >
      <div className="space-y-4">
        <div className="p-3 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded text-xs space-y-1">
          <div>
            <span className="text-[var(--vtx-textMuted)]">{t('Beneficiario:')}</span> {(selectedAccount as any).beneficiaryName}
          </div>
          <div>
            <span className="text-[var(--vtx-textMuted)]">Titular Registrado:</span> {selectedAccount.accountHolderName}
          </div>
          <div>
            <span className="text-[var(--vtx-textMuted)]">Estatus Actual:</span> {selectedAccount.verificationStatus}
          </div>
        </div>

        <div className="space-y-2">
          <label className="block text-xs font-medium text-[var(--vtx-textSecondary)]">Resolución del Dictamen</label>
          <div className="grid grid-cols-2 gap-3">
            <VortexButton
              variant={verifyDecision === 'VERIFICADA' ? 'primary' : 'secondary'}
              size="md"
              className={`p-3 rounded border text-xs font-bold flex items-center justify-center gap-2 ${
                verifyDecision === 'VERIFICADA'
                  ? '!bg-[var(--vtx-semanticOkBg)] !border-[var(--vtx-semanticOkBorder)] !text-[var(--vtx-semanticOkText)]'
                  : '!bg-[var(--vtx-bgSurface)] !border-[var(--vtx-borderDefault)] !text-[var(--vtx-textMuted)]'
              }`}
              onClick={() => setVerifyDecision('VERIFICADA')}
            >
              <Check className="w-4 h-4 text-[var(--vtx-semanticOkText)]" />
              APROBAR PARA DISPERSIÓN
            </VortexButton>
            <VortexButton
              variant={verifyDecision === 'RECHAZADA' ? 'danger' : 'secondary'}
              size="md"
              className={`p-3 rounded border text-xs font-bold flex items-center justify-center gap-2 ${
                verifyDecision === 'RECHAZADA'
                  ? '!bg-[var(--vtx-semanticCritBg)] !border-[var(--vtx-semanticCritBorder)] !text-[var(--vtx-semanticCritText)]'
                  : '!bg-[var(--vtx-bgSurface)] !border-[var(--vtx-borderDefault)] !text-[var(--vtx-textMuted)]'
              }`}
              onClick={() => setVerifyDecision('RECHAZADA')}
            >
              <X className="w-4 h-4 text-[var(--vtx-semanticCritText)]" />
              RECHAZAR CUENTA
            </VortexButton>
          </div>
        </div>

        {verifyDecision === 'RECHAZADA' && (
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Motivo del Rechazo *</label>
            <VortexTextarea
              rows={2}
              placeholder={t('Especifique la causa del rechazo (ej. Titular no coincide con RFC)...')}
              value={verifyReason}
              onChange={setVerifyReason}
            />
          </div>
        )}

        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="ghost" size="sm" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" size="sm" onClick={onConfirm} disabled={actionLoading}>
            {actionLoading ? <VortexSpinner /> : 'Confirmar Dictamen'}
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
};
