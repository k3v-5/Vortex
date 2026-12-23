import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import {
  CompanyBankAccount,
  AutoReconcileResult,
  CloseBankConciliationRequest,
} from '../../types/modular-engine';

interface AutoReconcileResultModalProps {
  isOpen: boolean;
  onClose: () => void;
  result: AutoReconcileResult | null;
}

export const AutoReconcileResultModal: React.FC<AutoReconcileResultModalProps> = ({
  isOpen,
  onClose,
  result,
}) => {
  if (!isOpen || !result) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title="Resultado de Auto-Conciliación IA"
      maxWidthClass="max-w-md"
    >
      <div className="space-y-3">
        <div className="p-4 bg-[var(--vtx-semanticCryoBg)] rounded-lg border border-[var(--vtx-semanticCryoBorder)]">
          <div className="text-2xl font-bold text-[var(--vtx-semanticCryoText)]">
            {result.successfullyMatchedCount} partidas
          </div>
          <div className="text-xs text-[var(--vtx-semanticCryoText)]">Conciliadas de forma 100% automatizada</div>
          <div className="text-sm font-semibold text-[var(--vtx-semanticCryoText)] mt-2">
            Total conciliado: ${result.reconciledTotalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN
          </div>
        </div>

        <div>
          <p className="text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Referencias Reconciliadas:</p>
          <div className="flex flex-wrap gap-1">
            {result.reconciledReferences.map((ref, idx) => (
              <span key={idx} className="px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] text-xs font-mono text-[var(--vtx-textPrimary)]">
                {ref}
              </span>
            ))}
          </div>
        </div>
      </div>

      <div className="flex justify-end pt-4">
        <VortexButton
          variant="primary"
          onClick={onClose}
        >
          Aceptar
        </VortexButton>
      </div>
    </VortexModal>
  );
};

interface CloseConciliationModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  accounts: CompanyBankAccount[];
  closeConciliationForm: CloseBankConciliationRequest;
  setCloseConciliationForm: React.Dispatch<React.SetStateAction<CloseBankConciliationRequest>>;
  loading: boolean;
}

export const CloseConciliationModal: React.FC<CloseConciliationModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  accounts,
  closeConciliationForm,
  setCloseConciliationForm,
  loading,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={t('Cierre de Conciliación Bancaria Mensual')}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
            Cuenta Bancaria a Cerrar
          </label>
          <VortexSelect
            value={closeConciliationForm.bankAccountId}
            onChange={(val) => setCloseConciliationForm({ ...closeConciliationForm, bankAccountId: Number(val) })}
            options={accounts.map((a) => ({
              value: a.id,
              label: `${a.bankName} - ${a.alias}`,
            }))}
          />
        </div>

        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
            Código de Periodo (YYYY-MM)
          </label>
          <VortexInput
            type="text"
            value={closeConciliationForm.periodCode}
            onChange={(val) => setCloseConciliationForm({ ...closeConciliationForm, periodCode: val })}
            required
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
              Saldo en Libros
            </label>
            <VortexInput
              type="number"
              step="0.01"
              value={closeConciliationForm.bookClosingBalance}
              onChange={(val) => setCloseConciliationForm({ ...closeConciliationForm, bookClosingBalance: Number(val) })}
              required
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
              Saldo Extracto Bancario
            </label>
            <VortexInput
              type="number"
              step="0.01"
              value={closeConciliationForm.statementClosingBalance}
              onChange={(val) => setCloseConciliationForm({ ...closeConciliationForm, statementClosingBalance: Number(val) })}
              required
            />
          </div>
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
              Depósitos en Tránsito (+)
            </label>
            <VortexInput
              type="number"
              step="0.01"
              value={closeConciliationForm.depositsInTransit}
              onChange={(val) => setCloseConciliationForm({ ...closeConciliationForm, depositsInTransit: Number(val) })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
              Cheques en Tránsito (-)
            </label>
            <VortexInput
              type="number"
              step="0.01"
              value={closeConciliationForm.outstandingChecksInTransit}
              onChange={(val) => setCloseConciliationForm({ ...closeConciliationForm, outstandingChecksInTransit: Number(val) })}
            />
          </div>
        </div>

        <div className="p-3 bg-[var(--vtx-semanticCryoBg)] rounded-lg border border-[var(--vtx-semanticCryoBorder)] text-xs text-[var(--vtx-semanticCryoText)]">
          Al confirmar el cierre, se generará un <span className="font-bold">Folio de Control</span> inmutable y se congelará el periodo para evitar manipulaciones posteriores.
        </div>

        <div className="flex justify-end gap-2 pt-2">
          <VortexButton
            type="button"
            variant="secondary"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            type="submit"
            variant="cryo"
            disabled={loading}
          >
            Firmar y Cerrar Conciliación
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
