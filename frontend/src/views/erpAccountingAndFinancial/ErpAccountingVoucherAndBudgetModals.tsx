import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { ErpAccountingModalsState } from './erpAccountingTypes';
import { useErpAccountingForms } from './useErpAccountingForms';

interface ErpAccountingVoucherAndBudgetModalsProps {
  modals: ErpAccountingModalsState;
  forms: ReturnType<typeof useErpAccountingForms>;
  onCreateVoucher: (e: React.FormEvent) => Promise<void>;
  onPostVoucher: (e: React.FormEvent) => Promise<void>;
  onCreateBudget: (e: React.FormEvent) => Promise<void>;
}

export const ErpAccountingVoucherAndBudgetModals: React.FC<ErpAccountingVoucherAndBudgetModalsProps> = ({
  modals,
  forms,
  onCreateVoucher,
  onPostVoucher,
  onCreateBudget,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={modals.isVoucherModalOpen}
        onClose={() => modals.setIsVoucherModalOpen(false)}
        title={t('Alta de Póliza Contable en Proceso')}
      >
        <form onSubmit={onCreateVoucher} className="space-y-4">
          <div className="grid grid-cols-3 gap-4">
            <VortexInput
              label={t('Folio Póliza')}
              value={forms.voucherFolio}
              onChange={forms.setVoucherFolio}
              required
            />
            <VortexSelect
              label="Tipo Póliza"
              value={forms.voucherType}
              onChange={forms.setVoucherType}
              options={[
                { value: 'DIARIO', label: 'DIARIO' },
                { value: 'INGRESO', label: 'INGRESO' },
                { value: 'EGRESO', label: 'EGRESO' },
              ]}
            />
            <VortexInput
              label="ID Período"
              type="number"
              value={forms.voucherPeriodId}
              onChange={(val) => forms.setVoucherPeriodId(Number(val))}
              required
            />
          </div>
          <VortexInput
            label="Concepto General"
            value={forms.voucherConcept}
            onChange={forms.setVoucherConcept}
            required
          />
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Total Cargos (MXN)"
              type="number"
              value={forms.voucherDebit}
              onChange={(val) => forms.setVoucherDebit(Number(val))}
              step="0.01"
              required
            />
            <VortexInput
              label="Total Abonos (MXN)"
              type="number"
              value={forms.voucherCredit}
              onChange={(val) => forms.setVoucherCredit(Number(val))}
              step="0.01"
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Fecha Póliza"
              type="date"
              value={forms.voucherDate}
              onChange={forms.setVoucherDate}
              required
            />
            <VortexInput
              label="Creado Por"
              value={forms.voucherCreator}
              onChange={forms.setVoucherCreator}
              required
            />
          </div>
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="ghost" size="md" onClick={() => modals.setIsVoucherModalOpen(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" size="md" type="submit">{t('Guardar Póliza')}</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={modals.isPostVoucherModalOpen}
        onClose={() => modals.setIsPostVoucherModalOpen(false)}
        title={t('Afectación Contable Definitiva de Póliza')}
      >
        <form onSubmit={onPostVoucher} className="space-y-4">
          <p className="text-sm text-[var(--vtx-textSecondary)]">
            Está por contabilizar la póliza <strong className="text-[var(--vtx-textPrimary)]">{modals.selectedVoucher?.voucherFolio}</strong> por un importe de <strong className="text-[var(--vtx-semanticOkText)]">${modals.selectedVoucher?.totalDebitMxn.toLocaleString()} MXN</strong>.
            Esta acción afectará los saldos de mayor y no podrá revertirse sin una póliza de ajuste.
          </p>
          <VortexInput
            label="Usuario que Autoriza Afectación"
            value={forms.postVoucherApprover}
            onChange={forms.setPostVoucherApprover}
            required
          />
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="ghost" size="md" onClick={() => modals.setIsPostVoucherModalOpen(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="cryo" size="md" type="submit">Contabilizar Póliza</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={modals.isBudgetModalOpen}
        onClose={() => modals.setIsBudgetModalOpen(false)}
        title="Registro de Presupuesto Contable"
      >
        <form onSubmit={onCreateBudget} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label={t('Ejercicio Fiscal')}
              type="number"
              value={forms.budgetYear}
              onChange={(val) => forms.setBudgetYear(Number(val))}
              required
            />
            <VortexInput
              label={t('Cuenta Contable')}
              value={forms.budgetAccountCode}
              onChange={forms.setBudgetAccountCode}
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Centro de Costo"
              value={forms.budgetCostCenter}
              onChange={forms.setBudgetCostCenter}
              required
            />
            <VortexInput
              label="Presupuesto Asignado (MXN)"
              type="number"
              value={forms.budgetAllocated}
              onChange={(val) => forms.setBudgetAllocated(Number(val))}
              required
            />
          </div>
          <VortexTextarea
            label={t('Notas / Justificación')}
            value={forms.budgetNotes}
            onChange={forms.setBudgetNotes}
            rows={2}
          />
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="ghost" size="md" onClick={() => modals.setIsBudgetModalOpen(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" size="md" type="submit">Guardar Presupuesto</VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
