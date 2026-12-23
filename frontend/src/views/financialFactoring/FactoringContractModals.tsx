import React from 'react';
import { Landmark, CheckCircle2 } from 'lucide-react';
import { FinancialFactoringContractDto } from '../../types/modular-engine';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import { NewContractFormState, formatCurrency } from './types';

interface CreateContractModalProps {
  isOpen: boolean;
  onClose: () => void;
  newContract: NewContractFormState;
  setNewContract: React.Dispatch<React.SetStateAction<NewContractFormState>>;
  onSubmit: (e: React.FormEvent) => void;
  loading: boolean;
}

export const CreateContractModal: React.FC<CreateContractModalProps> = ({
  isOpen,
  onClose,
  newContract,
  setNewContract,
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
          <Landmark className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
          Nuevo Contrato de Factoraje Financiero
        </>
      }
      maxWidthClass="max-w-2xl"
    >
      <form onSubmit={onSubmit} className="mt-4 space-y-4">
        <div className="grid grid-cols-3 gap-4">
          <VortexInput
            label="ID Institución Financiera:"
            type="number"
            value={String(newContract.institutionId)}
            onChange={(val) => setNewContract({ ...newContract, institutionId: Number(val) || 0 })}
            required
          />
          <VortexInput
            label="Institución Financiera / Factor:"
            value={newContract.institutionName}
            onChange={(val) => setNewContract({ ...newContract, institutionName: val })}
            required
          />
          <VortexInput
            label="RFC Institución:"
            value={newContract.institutionRfc}
            onChange={(val) => setNewContract({ ...newContract, institutionRfc: val })}
            required
          />
        </div>

        <div className="grid grid-cols-3 gap-3">
          <VortexSelect
            label="Tipo de Factoraje:"
            value={newContract.factoringType}
            onChange={(val) => setNewContract({ ...newContract, factoringType: val })}
            options={[
              { value: 'SIN_RECURSO', label: 'SIN_RECURSO (Deslinde total)' },
              { value: 'CON_RECURSO', label: 'CON_RECURSO (Riesgo compartido)' },
            ]}
          />
          <VortexInput
            label="Tasa Descuento (%):"
            type="number"
            step="0.01"
            value={String(newContract.discountRate)}
            onChange={(val) => setNewContract({ ...newContract, discountRate: Number(val) || 0 })}
            required
          />
          <VortexInput
            label="Reserva Aforo (%):"
            type="number"
            step="0.01"
            value={String(newContract.retentionReserve)}
            onChange={(val) => setNewContract({ ...newContract, retentionReserve: Number(val) || 0 })}
            required
          />
        </div>

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Comisión Bancaria (%):"
            type="number"
            step="0.01"
            value={String(newContract.bankCommission)}
            onChange={(val) => setNewContract({ ...newContract, bankCommission: Number(val) || 0 })}
            required
          />
          <VortexInput
            label="No. Contrato Bancario:"
            value={newContract.contractNumber}
            onChange={(val) => setNewContract({ ...newContract, contractNumber: val })}
            required
          />
        </div>

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="ID Cuenta Receptora Propia:"
            type="number"
            value={String(newContract.ownAccountId)}
            onChange={(val) => setNewContract({ ...newContract, ownAccountId: Number(val) || 0 })}
            required
          />
          <VortexInput
            label="Cuenta Receptora Propia:"
            value={newContract.ownAccount}
            onChange={(val) => setNewContract({ ...newContract, ownAccount: val })}
            required
          />
        </div>

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="ID Cuenta Factorista:"
            type="number"
            value={String(newContract.factoringAccountId)}
            onChange={(val) => setNewContract({ ...newContract, factoringAccountId: Number(val) || 0 })}
            required
          />
          <VortexInput
            label="Cuenta Factorista:"
            value={newContract.factoringAccount}
            onChange={(val) => setNewContract({ ...newContract, factoringAccount: val })}
            required
          />
        </div>

        <div className="p-3 bg-[var(--vtx-bgSubtle)] border border-[var(--vtx-borderDefault)] rounded-lg space-y-3">
          <span className="text-xs font-bold text-[var(--vtx-textPrimary)] block">Factura Fiscal a Ceder:</span>
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="ID Factura:"
              type="number"
              value={String(newContract.invoiceId)}
              onChange={(val) => setNewContract({ ...newContract, invoiceId: Number(val) || 0 })}
              required
            />
            <VortexInput
              label="ID Cliente:"
              type="number"
              value={String(newContract.customerId)}
              onChange={(val) => setNewContract({ ...newContract, customerId: Number(val) || 0 })}
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label={t('Cliente:')}
              value={newContract.customerName}
              onChange={(val) => setNewContract({ ...newContract, customerName: val })}
              required
            />
            <VortexInput
              label="RFC Cliente:"
              value={newContract.customerRfc}
              onChange={(val) => setNewContract({ ...newContract, customerRfc: val })}
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label={t('Serie:')}
              value={newContract.invoiceSeries}
              onChange={(val) => setNewContract({ ...newContract, invoiceSeries: val })}
              required
            />
            <VortexInput
              label={t('Folio:')}
              value={newContract.invoiceFolio}
              onChange={(val) => setNewContract({ ...newContract, invoiceFolio: val })}
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="UUID Fiscal Factura:"
              value={newContract.invoiceUuid}
              onChange={(val) => setNewContract({ ...newContract, invoiceUuid: val })}
              required
            />
            <VortexInput
              label="Total Factura ($):"
              type="number"
              step="0.01"
              value={String(newContract.invoiceTotal)}
              onChange={(val) => setNewContract({ ...newContract, invoiceTotal: Number(val) || 0 })}
              required
            />
          </div>
        </div>

        <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" loading={loading} variant="primary">
            Registrar Contrato
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface AuthorizeContractModalProps {
  contract: FinancialFactoringContractDto | null;
  onClose: () => void;
  onConfirm: () => void;
  loading: boolean;
}

export const AuthorizeContractModal: React.FC<AuthorizeContractModalProps> = ({
  contract,
  onClose,
  onConfirm,
  loading,
}) => {
  const { t } = useVortexI18n();
  if (!contract) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={
        <>
          <CheckCircle2 className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
          Autorizar Contrato {contract.folio}
        </>
      }
      maxWidthClass="max-w-md"
    >
      <p className="text-xs text-[var(--vtx-textSecondary)] mt-1">
        ¿Confirma la autorización del contrato de factoraje por un importe financiado de{' '}
        <strong className="text-[var(--vtx-textPrimary)]">
          {formatCurrency(contract.totalFinancedAmount)}
        </strong>
        ?
      </p>

      <div className="flex justify-end gap-3 mt-6">
        <VortexButton variant="secondary" onClick={onClose}>
          
          {t('Cancelar')}
        </VortexButton>
        <VortexButton onClick={onConfirm} loading={loading} variant="success">
          
          {t('Confirmar Autorización')}
        </VortexButton>
      </div>
    </VortexModal>
  );
};
