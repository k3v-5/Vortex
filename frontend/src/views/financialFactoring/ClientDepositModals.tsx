import React from 'react';
import { DollarSign, Upload } from 'lucide-react';
import {
  BankAccountSummary,
  ClientBankDepositDto,
} from '../../types/modular-engine';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import { NewDepositFormState } from './types';

interface CreateDepositModalProps {
  isOpen: boolean;
  onClose: () => void;
  newDeposit: NewDepositFormState;
  setNewDeposit: React.Dispatch<React.SetStateAction<NewDepositFormState>>;
  bankAccounts: BankAccountSummary[];
  onSubmit: (e: React.FormEvent) => void;
  loading: boolean;
}

export const CreateDepositModal: React.FC<CreateDepositModalProps> = ({
  isOpen,
  onClose,
  newDeposit,
  setNewDeposit,
  bankAccounts,
  onSubmit,
  loading,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={
        <>
          <DollarSign className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
          Registrar Depósito Bancario
        </>
      }
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="mt-4 space-y-4">
        <VortexInput
          label="Referencia / Rastreo SPEI:"
          value={newDeposit.reference}
          onChange={(val) => setNewDeposit({ ...newDeposit, reference: val })}
          required
        />

        <VortexSelect
          label="Cuenta Bancaria Receptora:"
          value={String(newDeposit.bankAccountId || '')}
          onChange={(val) => {
            const account = bankAccounts.find((item) => item.id === Number(val));
            setNewDeposit({
              ...newDeposit,
              bankAccountId: Number(val),
              bankName: account?.bankName || '',
              accountNumber: account?.accountNumber || '',
            });
          }}
          required
          options={[
            { value: '', label: '-- Seleccionar Cuenta --' },
            ...bankAccounts.map((account) => ({
              value: String(account.id),
              label: `${account.bankName} · ${account.alias} · ${account.accountNumber}`,
            })),
          ]}
        />

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Banco Receptor:"
            value={newDeposit.bankName}
            disabled
            required
          />
          <VortexInput
            label="Número de Cuenta:"
            value={newDeposit.accountNumber}
            disabled
            required
          />
        </div>

        <div className="grid grid-cols-3 gap-3">
          <VortexInput
            label="ID Cliente:"
            type="number"
            value={String(newDeposit.customerId)}
            onChange={(val) => setNewDeposit({ ...newDeposit, customerId: Number(val) || 0 })}
            required
          />
          <VortexInput
            label="Razón Social Cliente:"
            value={newDeposit.customerName}
            onChange={(val) => setNewDeposit({ ...newDeposit, customerName: val })}
            required
          />
          <VortexInput
            label="RFC Cliente:"
            value={newDeposit.customerRfc}
            onChange={(val) => setNewDeposit({ ...newDeposit, customerRfc: val })}
            required
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Importe Recibido ($):"
            type="number"
            step="0.01"
            value={String(newDeposit.totalAmount)}
            onChange={(val) => setNewDeposit({ ...newDeposit, totalAmount: Number(val) || 0 })}
            required
          />
          <VortexSelect
            label="Tipo de Depósito:"
            value={newDeposit.depositType}
            onChange={(val) => setNewDeposit({ ...newDeposit, depositType: val })}
            options={[
              { value: 'SPEI', label: 'SPEI' },
              { value: 'TRANSFERENCIA', label: 'Transferencia' },
              { value: 'CHEQUE', label: 'Cheque' },
              { value: 'VENTANILLA', label: 'Ventanilla' },
              { value: 'FACTORAJE_LIQUIDACION', label: 'Liquidación Factoraje' },
            ]}
          />
        </div>

        <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" loading={loading} variant="success">
            Guardar Depósito
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface AttachDocumentModalProps {
  deposit: ClientBankDepositDto | null;
  onClose: () => void;
  docFileName: string;
  onDocFileNameChange: (name: string) => void;
  docType: string;
  onDocTypeChange: (type: string) => void;
  onSubmit: (e: React.FormEvent) => void;
  loading: boolean;
}

export const AttachDocumentModal: React.FC<AttachDocumentModalProps> = ({
  deposit,
  onClose,
  docFileName,
  onDocFileNameChange,
  docType,
  onDocTypeChange,
  onSubmit,
  loading,
}) => {
  const { t } = useVortexI18n();
  if (!deposit) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={
        <>
          <Upload className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
          Adjuntar Comprobante
        </>
      }
      maxWidthClass="max-w-md"
    >
      <p className="text-xs text-[var(--vtx-textSecondary)] mt-1">
        Asociar comprobante o ficha de depósito a {deposit.depositFolio}.
      </p>

      <form onSubmit={onSubmit} className="mt-4 space-y-4">
        <VortexInput
          label="Nombre de Archivo:"
          value={docFileName}
          onChange={onDocFileNameChange}
          required
        />

        <VortexSelect
          label="Tipo de Documento:"
          value={docType}
          onChange={onDocTypeChange}
          options={[
            { value: 'COMPROBANTE_SPEI', label: 'Comprobante SPEI (PDF/XML)' },
            { value: 'FICHA_DEPOSITO', label: 'Ficha de Depósito en Ventanilla' },
            { value: 'ESTADO_CUENTA', label: 'Estado de Cuenta Bancario' },
            { value: 'CONVENIO', label: 'Convenio de Liquidación' },
          ]}
        />

        <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" loading={loading} variant="primary">
            Adjuntar Documento
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
