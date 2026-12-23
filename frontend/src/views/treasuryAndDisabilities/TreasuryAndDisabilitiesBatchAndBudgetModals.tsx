import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import {
  CorporateBankAccountDto,
  CreateReconciliationBatchPayload,
  ApproveReconciliationBatchPayload,
  UpsertCashFlowBudgetPayload,
} from '../../types/modular-engine';

interface Props {
  accounts: CorporateBankAccountDto[];

  showCreateBatchModal: boolean;
  onCloseCreateBatchModal: () => void;
  batchForm: CreateReconciliationBatchPayload;
  setBatchForm: React.Dispatch<React.SetStateAction<CreateReconciliationBatchPayload>>;
  handleCreateBatch: (e: React.FormEvent) => void;

  showApproveBatchModal: boolean;
  onCloseApproveBatchModal: () => void;
  approveBatchForm: ApproveReconciliationBatchPayload;
  setApproveBatchForm: React.Dispatch<React.SetStateAction<ApproveReconciliationBatchPayload>>;
  handleApproveBatch: (e: React.FormEvent) => void;

  showCashFlowModal: boolean;
  onCloseCashFlowModal: () => void;
  cashFlowForm: UpsertCashFlowBudgetPayload;
  setCashFlowForm: React.Dispatch<React.SetStateAction<UpsertCashFlowBudgetPayload>>;
  handleUpsertCashFlow: (e: React.FormEvent) => void;
}

export const TreasuryAndDisabilitiesBatchAndBudgetModals: React.FC<Props> = ({
  accounts,
  showCreateBatchModal,
  onCloseCreateBatchModal,
  batchForm,
  setBatchForm,
  handleCreateBatch,
  showApproveBatchModal,
  onCloseApproveBatchModal,
  approveBatchForm,
  setApproveBatchForm,
  handleApproveBatch,
  showCashFlowModal,
  onCloseCashFlowModal,
  cashFlowForm,
  setCashFlowForm,
  handleUpsertCashFlow,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showCreateBatchModal}
        onClose={onCloseCreateBatchModal}
        title={t('Generar Lote de Conciliación Bancaria Manual')}
      >
        <form onSubmit={handleCreateBatch} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">{t('Cuenta Bancaria')}</label>
              <VortexSelect
                value={String(batchForm.corporateBankAccountId)}
                onChange={(val) => setBatchForm({ ...batchForm, corporateBankAccountId: Number(val) })}
                options={accounts.map((a) => ({
                  value: String(a.id),
                  label: `${a.bankName} - ${a.accountNumber}`,
                }))}
              />
            </div>
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Fecha de Corte</label>
              <VortexInput
                type="date"
                required
                value={batchForm.cutoffDate}
                onChange={(val) => setBatchForm({ ...batchForm, cutoffDate: val })}
              />
            </div>
          </div>
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Saldo de Cierre Extracto Bancario ($)</label>
              <VortexInput
                type="number"
                step="0.01"
                required
                value={String(batchForm.bankStatementClosingBalance)}
                onChange={(val) => setBatchForm({ ...batchForm, bankStatementClosingBalance: parseFloat(val) || 0 })}
              />
            </div>
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Saldo de Cierre Libros Contables ($)</label>
              <VortexInput
                type="number"
                step="0.01"
                required
                value={String(batchForm.bookLedgerClosingBalance)}
                onChange={(val) => setBatchForm({ ...batchForm, bookLedgerClosingBalance: parseFloat(val) || 0 })}
              />
            </div>
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Observaciones de Conciliación</label>
            <VortexInput
              value={batchForm.reconciliationNotes}
              onChange={(val) => setBatchForm({ ...batchForm, reconciliationNotes: val })}
            />
          </div>
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" size="sm" onClick={onCloseCreateBatchModal}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Calcular & Generar Lote
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showApproveBatchModal}
        onClose={onCloseApproveBatchModal}
        title={t('Dictamen y Aprobación de Conciliación Bancaria')}
      >
        <form onSubmit={handleApproveBatch} className="space-y-4">
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Usuario Aprobador</label>
            <VortexInput
              required
              value={approveBatchForm.approvedBy}
              onChange={(val) => setApproveBatchForm({ ...approveBatchForm, approvedBy: val })}
            />
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Notas del Dictamen</label>
            <VortexTextarea
              rows={3}
              value={approveBatchForm.approverNotes || ''}
              onChange={(val) => setApproveBatchForm({ ...approveBatchForm, approverNotes: val })}
            />
          </div>
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" size="sm" onClick={onCloseApproveBatchModal}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Confirmar Aprobación
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showCashFlowModal}
        onClose={onCloseCashFlowModal}
        title="Registrar / Modificar Rubro de Flujo de Efectivo"
      >
        <form onSubmit={handleUpsertCashFlow} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Código Concepto</label>
              <VortexInput
                required
                value={cashFlowForm.conceptCode}
                onChange={(val) => setCashFlowForm({ ...cashFlowForm, conceptCode: val })}
              />
            </div>
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Nombre del Rubro</label>
              <VortexInput
                required
                value={cashFlowForm.conceptName}
                onChange={(val) => setCashFlowForm({ ...cashFlowForm, conceptName: val })}
              />
            </div>
          </div>
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">{t('Naturaleza')}</label>
              <VortexSelect
                value={cashFlowForm.isIncome ? 'true' : 'false'}
                onChange={(val) => setCashFlowForm({ ...cashFlowForm, isIncome: val === 'true' })}
                options={[
                  { value: 'true', label: 'Ingreso (+)' },
                  { value: 'false', label: 'Egreso (-)' },
                ]}
              />
            </div>
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">{t('Clasificación')}</label>
              <VortexSelect
                value={String(cashFlowForm.classification)}
                onChange={(val) => setCashFlowForm({ ...cashFlowForm, classification: Number(val) })}
                options={[
                  { value: '1', label: 'Operación' },
                  { value: '2', label: 'Inversión' },
                  { value: '3', label: 'Financiamiento' },
                ]}
              />
            </div>
          </div>
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Presupuesto Proyectado ($)</label>
              <VortexInput
                type="number"
                step="0.01"
                required
                value={String(cashFlowForm.projectedMonthlyBudget)}
                onChange={(val) => setCashFlowForm({ ...cashFlowForm, projectedMonthlyBudget: parseFloat(val) || 0 })}
              />
            </div>
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Real Devengado ($)</label>
              <VortexInput
                type="number"
                step="0.01"
                required
                value={String(cashFlowForm.realAccruedAmount)}
                onChange={(val) => setCashFlowForm({ ...cashFlowForm, realAccruedAmount: parseFloat(val) || 0 })}
              />
            </div>
          </div>
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" size="sm" onClick={onCloseCashFlowModal}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Guardar Rubro
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
