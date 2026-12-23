import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import {
  CompanyBankAccount,
  CreateBankInternalTransferRequest,
  ImportBankStatementRequest,
} from '../../types/modular-engine';

interface TransferModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  accounts: CompanyBankAccount[];
  transferForm: CreateBankInternalTransferRequest;
  setTransferForm: React.Dispatch<React.SetStateAction<CreateBankInternalTransferRequest>>;
  loading: boolean;
}

export const TransferModal: React.FC<TransferModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  accounts,
  transferForm,
  setTransferForm,
  loading,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title="Registrar Traspaso Cuenta a Cuenta"
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
            Cuenta Bancaria Origen (Cargo)
          </label>
          <VortexSelect
            value={transferForm.sourceBankAccountId}
            onChange={(val) => setTransferForm({ ...transferForm, sourceBankAccountId: Number(val) })}
            options={accounts.map((a) => ({
              value: a.id,
              label: `${a.bankName} - ${a.alias} ($${a.currentBalance.toLocaleString('es-MX')} ${a.currency})`,
            }))}
          />
        </div>

        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
            Cuenta Bancaria Destino (Abono)
          </label>
          <VortexSelect
            value={transferForm.destinationBankAccountId}
            onChange={(val) => setTransferForm({ ...transferForm, destinationBankAccountId: Number(val) })}
            options={accounts.map((a) => ({
              value: a.id,
              label: `${a.bankName} - ${a.alias} ($${a.currentBalance.toLocaleString('es-MX')} ${a.currency})`,
            }))}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
              Importe a Transferir
            </label>
            <VortexInput
              type="number"
              step="0.01"
              min="1"
              value={transferForm.transferAmount}
              onChange={(val) => setTransferForm({ ...transferForm, transferAmount: Number(val) })}
              required
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
              Categoría de Propósito
            </label>
            <VortexSelect
              value={transferForm.purposeCategory}
              onChange={(val) => setTransferForm({ ...transferForm, purposeCategory: val })}
              options={[
                { value: 'FONDEO_CUENTAS', label: 'Fondeo de Cuentas' },
                { value: 'CONCENTRACION', label: 'Concentración de Saldos' },
                { value: 'DISPERSION_NOMINA', label: 'Dispersión de Nómina' },
                { value: 'PAGO_PROVEEDORES', label: 'Pago a Proveedores' },
                { value: 'INVERSION', label: 'Inversión / Rendimientos' },
              ]}
            />
          </div>
        </div>

        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
            Concepto del Traspaso
          </label>
          <VortexInput
            type="text"
            value={transferForm.concept}
            onChange={(val) => setTransferForm({ ...transferForm, concept: val })}
            required
          />
        </div>

        <div className="p-3 bg-[var(--vtx-semanticWarnBg)] rounded-lg border border-[var(--vtx-semanticWarnBorder)]">
          <VortexCheckbox
            id="dualApproval"
            checked={transferForm.dualApprovalGranted}
            onChange={(checked) => setTransferForm({ ...transferForm, dualApprovalGranted: checked })}
            label="Autorización Mancomunada (Doble Firma): Marcar si el importe supera el umbral de política corporativa aplicable."
          />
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
            variant="primary"
            loading={loading} disabled={loading}
          >
            Aplicar Traspaso
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface ImportStatementModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  accounts: CompanyBankAccount[];
  importForm: ImportBankStatementRequest;
  setImportForm: React.Dispatch<React.SetStateAction<ImportBankStatementRequest>>;
  loading: boolean;
}

export const ImportStatementModal: React.FC<ImportStatementModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  accounts,
  importForm,
  setImportForm,
  loading,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={t('Importar Extracto Bancario Electrónico')}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
            
            {t('Cuenta Bancaria')}
          </label>
          <VortexSelect
            value={importForm.bankAccountId}
            onChange={(val) => setImportForm({ ...importForm, bankAccountId: Number(val) })}
            options={accounts.map((a) => ({
              value: a.id,
              label: `${a.bankName} - ${a.alias} (${a.accountNumber})`,
            }))}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
              Año de Periodo
            </label>
            <VortexInput
              type="number"
              value={importForm.periodYear}
              onChange={(val) => setImportForm({ ...importForm, periodYear: Number(val) })}
              required
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
              Mes de Periodo
            </label>
            <VortexInput
              type="number"
              min={1}
              max={12}
              value={importForm.periodMonth}
              onChange={(val) => setImportForm({ ...importForm, periodMonth: Number(val) })}
              required
            />
          </div>
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
              Saldo Inicial Extracto
            </label>
            <VortexInput
              type="number"
              step="0.01"
              value={importForm.statementOpeningBalance}
              onChange={(val) => setImportForm({ ...importForm, statementOpeningBalance: Number(val) })}
              required
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
              Saldo Final Extracto
            </label>
            <VortexInput
              type="number"
              step="0.01"
              value={importForm.statementClosingBalance}
              onChange={(val) => setImportForm({ ...importForm, statementClosingBalance: Number(val) })}
              required
            />
          </div>
        </div>

        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
            Formato de Archivo
          </label>
          <VortexSelect
            value={importForm.fileFormat}
            onChange={(val) => setImportForm({ ...importForm, fileFormat: val })}
            options={[
              { value: 'TXT_BBVA', label: 'TXT Multicash BBVA' },
              { value: 'CSV_BANAMEX', label: 'CSV Citibanamex Banca Empresarial' },
              { value: 'TXT_SANTANDER', label: 'TXT Santander Enlace Fiscal' },
              { value: 'XML_CAMT053', label: 'XML ISO 20022 CAMT.053' },
            ]}
          />
        </div>

        <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg text-xs text-[var(--vtx-textMuted)]">
          Se importarán 2 partidas preconfiguradas para verificación inmediata del motor de conciliación.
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
            variant="primary"
            loading={loading} disabled={loading}
          >
            Procesar Importación
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
