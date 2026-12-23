import React from 'react';
import { VortexModal, VortexInput, VortexSelect, VortexTextarea, VortexButton, useVortexI18n } from '../../components/vortex';
import {
  CorporateBankAccountDto,
  OpenBankReconciliationPeriodDto,
  CloseBankReconciliationPeriodDto,
} from '../../types/modular-engine';

interface BankingReconciliationModalsProps {
  showOpenPeriodModal: boolean;
  setShowOpenPeriodModal: (v: boolean) => void;
  showClosePeriodModal: boolean;
  setShowClosePeriodModal: (v: boolean) => void;
  showImportModal: boolean;
  setShowImportModal: (v: boolean) => void;
  accounts: CorporateBankAccountDto[];
  openPeriodForm: OpenBankReconciliationPeriodDto;
  setOpenPeriodForm: React.Dispatch<React.SetStateAction<OpenBankReconciliationPeriodDto>>;
  closePeriodForm: CloseBankReconciliationPeriodDto;
  setClosePeriodForm: React.Dispatch<React.SetStateAction<CloseBankReconciliationPeriodDto>>;
  importRowsText: string;
  setImportRowsText: (v: string) => void;
  onOpenPeriod: (e: React.FormEvent) => Promise<void>;
  onClosePeriod: (e: React.FormEvent) => Promise<void>;
  onImportStatement: (e: React.FormEvent) => Promise<void>;
}

export const BankingReconciliationModals: React.FC<BankingReconciliationModalsProps> = ({
  showOpenPeriodModal,
  setShowOpenPeriodModal,
  showClosePeriodModal,
  setShowClosePeriodModal,
  showImportModal,
  setShowImportModal,
  accounts,
  openPeriodForm,
  setOpenPeriodForm,
  closePeriodForm,
  setClosePeriodForm,
  importRowsText,
  setImportRowsText,
  onOpenPeriod,
  onClosePeriod,
  onImportStatement,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showOpenPeriodModal}
        onClose={() => setShowOpenPeriodModal(false)}
        title={t('Abrir Periodo de Conciliación Bancaria')}
      >
        <form onSubmit={onOpenPeriod} className="space-y-4 text-xs">
          <div>
            <label className="block text-[var(--vtx-textMuted)] mb-1">Cuenta Bancaria Corporativa</label>
            <VortexSelect
              options={accounts.map((a) => ({ value: a.id.toString(), label: `${a.alias} - ${a.accountNumber}` }))}
              value={openPeriodForm.bankAccountId.toString()}
              onChange={(val) => setOpenPeriodForm({ ...openPeriodForm, bankAccountId: parseInt(val, 10) || 0 })}
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-[var(--vtx-textMuted)] mb-1">{t('Año Fiscal')}</label>
              <VortexInput
                type="number"
                required
                value={openPeriodForm.year.toString()}
                onChange={(val) => setOpenPeriodForm({ ...openPeriodForm, year: parseInt(val, 10) || 2026 })}
              />
            </div>
            <div>
              <label className="block text-[var(--vtx-textMuted)] mb-1">Mes Fiscal (1-12)</label>
              <VortexInput
                type="number"
                min="1"
                max="12"
                required
                value={openPeriodForm.month.toString()}
                onChange={(val) => setOpenPeriodForm({ ...openPeriodForm, month: parseInt(val, 10) || 1 })}
              />
            </div>
          </div>
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-[var(--vtx-textMuted)] mb-1">Saldo Apertura Extracto Banco</label>
              <VortexInput
                type="number"
                step="0.01"
                value={openPeriodForm.statementOpeningBalance.toString()}
                onChange={(val) => setOpenPeriodForm({ ...openPeriodForm, statementOpeningBalance: parseFloat(val) || 0 })}
              />
            </div>
            <div>
              <label className="block text-[var(--vtx-textMuted)] mb-1">Saldo Cierre Extracto Banco</label>
              <VortexInput
                type="number"
                step="0.01"
                value={openPeriodForm.statementClosingBalance.toString()}
                onChange={(val) => setOpenPeriodForm({ ...openPeriodForm, statementClosingBalance: parseFloat(val) || 0 })}
              />
            </div>
          </div>
          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton type="button" variant="secondary" onClick={() => setShowOpenPeriodModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton type="submit" variant="primary">
              Abrir Periodo
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showClosePeriodModal}
        onClose={() => setShowClosePeriodModal(false)}
        title={t('Cierre Definitivo de Periodo de Conciliación')}
      >
        <form onSubmit={onClosePeriod} className="space-y-4 text-xs">
          <div className="p-3 bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] rounded-lg text-[var(--vtx-semanticCritText)]">
            <p className="font-semibold mb-1">Aviso de Bloqueo Contable</p>
            <p className="opacity-90">
              Al cerrar definitivamente el periodo, se congelarán los saldos y no se podrán modificar partidas ni movimientos vinculados a esta cuenta bancaria.
            </p>
          </div>

          <div>
            <label className="block text-[var(--vtx-textMuted)] mb-1">
              Token de Autorización / Folio Criptográfico de Cierre
            </label>
            <VortexInput
              placeholder={t('Firma de Autorización emitida por Supervisor / Contraloría')}
              value={closePeriodForm.supervisorToken || ''}
              onChange={(val) => setClosePeriodForm({ ...closePeriodForm, supervisorToken: val })}
              className="font-mono text-xs"
            />
          </div>

          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton type="button" variant="secondary" onClick={() => setShowClosePeriodModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton type="submit" variant="cryo">
              Confirmar Cierre Definitivo
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showImportModal}
        onClose={() => setShowImportModal(false)}
        title={t('Importar Extracto Bancario (CSV / TXT / Formato SAT)')}
      >
        <form onSubmit={onImportStatement} className="space-y-4 text-xs">
          <div className="bg-[var(--vtx-bgElevated)] p-3 rounded-lg border border-[var(--vtx-borderStrong)] text-[var(--vtx-textSecondary)]">
            <p className="font-semibold mb-1">Formato de Columnas (Separado por comas):</p>
            <code className="text-[var(--vtx-semanticCryoText)] font-mono text-xs">
              Fecha (AAAA-MM-DD), Referencia, CódigoTransacción, Concepto, Débito, Crédito, Saldo
            </code>
          </div>

          <div>
            <label className="block text-[var(--vtx-textMuted)] mb-1">Pegar Extracto Bancario</label>
            <VortexTextarea
              rows={6}
              value={importRowsText}
              onChange={(val) => setImportRowsText(val)}
              className="font-mono text-xs"
            />
          </div>

          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton type="button" variant="secondary" onClick={() => setShowImportModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton type="submit" variant="primary">
              Procesar e Importar Partidas
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
