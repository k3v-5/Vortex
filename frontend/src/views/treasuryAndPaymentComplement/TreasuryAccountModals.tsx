import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import { CreateBankAccountPayload, BankAccountDetails } from './types';

interface CreateBankAccountModalProps {
  isOpen: boolean;
  onClose: () => void;
  newAccount: CreateBankAccountPayload;
  setNewAccount: React.Dispatch<React.SetStateAction<CreateBankAccountPayload>>;
  onSubmit: (e?: React.FormEvent | React.MouseEvent) => void;
  loading: boolean;
}

export const CreateBankAccountModal: React.FC<CreateBankAccountModalProps> = ({
  isOpen,
  onClose,
  newAccount,
  setNewAccount,
  onSubmit,
  loading,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title="Registrar Cuenta Bancaria Corporativa"
      subtitle={t('Configuración de tesorería y enlace contable para conciliación')}
      maxWidthClass="max-w-md"
      footer={
        <div className="flex justify-end gap-2">
          <VortexButton variant="secondary" size="sm" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            size="sm"
            onClick={onSubmit}
            loading={loading} disabled={loading}
          >
            Guardar Cuenta Bancaria
          </VortexButton>
        </div>
      }
    >
      <form onSubmit={onSubmit} className="space-y-4 text-xs">
        <div className="grid grid-cols-2 gap-3">
          <VortexSelect
            label="Institución Bancaria"
            value={newAccount.bankName}
            onChange={(val) => setNewAccount({ ...newAccount, bankName: val })}
            required
            options={[
              { label: 'BBVA México', value: 'BBVA México' },
              { label: 'Banorte', value: 'Banorte' },
              { label: 'Santander', value: 'Santander' },
              { label: 'Citibanamex', value: 'Citibanamex' },
              { label: 'HSBC', value: 'HSBC' },
            ]}
          />
          <VortexSelect
            label="Tipo de Cuenta"
            value={newAccount.accountType}
            onChange={(val) => setNewAccount({ ...newAccount, accountType: val })}
            options={[
              { label: 'Cheques / Operativa', value: 'CHEQUES' },
              { label: 'Concentradora / Cobranza', value: 'CONCENTRADORA' },
              { label: 'Dispersión de Nómina', value: 'DISPERSION_NOMINA' },
              { label: 'Gastos de Viaje y Viáticos', value: 'GASTOS_VIAJE' },
            ]}
          />
        </div>

        <VortexInput
          label="Alias Descriptivo"
          type="text"
          placeholder={t('Ej. Cuenta Operativa Principal - Base Monterrey')}
          value={newAccount.alias}
          onChange={(val) => setNewAccount({ ...newAccount, alias: val })}
          required
        />

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label={t('Número de Cuenta')}
            type="text"
            placeholder="0123456789"
            value={newAccount.accountNumber}
            onChange={(val) => setNewAccount({ ...newAccount, accountNumber: val })}
            className="font-mono"
            required
          />
          <VortexInput
            label="CLABE (18 dígitos)"
            type="text"
            maxLength={18}
            placeholder="012180001234567890"
            value={newAccount.clabe}
            onChange={(val) => setNewAccount({ ...newAccount, clabe: val })}
            className="font-mono"
            required
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Saldo Inicial"
            type="number"
            step="0.01"
            value={(newAccount.initialBalance ?? 0).toString()}
            onChange={(val) => setNewAccount({ ...newAccount, initialBalance: parseFloat(val) || 0 })}
            className="font-mono"
          />
          <VortexInput
            label={t('Cuenta Contable')}
            type="text"
            placeholder="1120-001-0001"
            value={newAccount.accountingAccountCode}
            onChange={(val) => setNewAccount({ ...newAccount, accountingAccountCode: val })}
            className="font-mono"
          />
        </div>
      </form>
    </VortexModal>
  );
};

interface BankAccountDetailModalProps {
  isOpen: boolean;
  onClose: () => void;
  account: BankAccountDetails | null;
  tokens: any;
}

export const BankAccountDetailModal: React.FC<BankAccountDetailModalProps> = ({
  isOpen,
  onClose,
  account,
  tokens,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen || !account) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={`Detalle de Cuenta: ${account.bankName}`}
      subtitle={account.alias}
      maxWidthClass="max-w-sm"
      footer={
        <div className="flex justify-end">
          <VortexButton variant="secondary" size="sm" onClick={onClose}>
            
            {t('Cerrar')}
          </VortexButton>
        </div>
      }
    >
      <div className="space-y-2 text-xs">
        <div
          className="flex justify-between p-2 rounded-[4px]"
          style={{ backgroundColor: tokens.bgElevated }}
        >
          <span style={{ color: tokens.textSecondary }}>Alias:</span>
          <span className="font-semibold" style={{ color: tokens.textPrimary }}>{account.alias}</span>
        </div>
        <div
          className="flex justify-between p-2 rounded-[4px]"
          style={{ backgroundColor: tokens.bgElevated }}
        >
          <span style={{ color: tokens.textSecondary }}>Número de Cuenta:</span>
          <span className="font-mono font-bold" style={{ color: tokens.textPrimary }}>{account.accountNumber}</span>
        </div>
        <div
          className="flex justify-between p-2 rounded-[4px]"
          style={{ backgroundColor: tokens.bgElevated }}
        >
          <span style={{ color: tokens.textSecondary }}>CLABE:</span>
          <span className="font-mono font-bold" style={{ color: tokens.textPrimary }}>{account.clabe}</span>
        </div>
        <div
          className="flex justify-between p-2 rounded-[4px]"
          style={{ backgroundColor: tokens.bgElevated }}
        >
          <span style={{ color: tokens.textSecondary }}>{t('Saldo Disponible:')}</span>
          <span className="font-mono font-bold text-sm" style={{ color: tokens.accentPrimary }}>
            ${account.currentBalance.toLocaleString('en-US', { minimumFractionDigits: 2 })} {account.currency}
          </span>
        </div>
        <div
          className="flex justify-between p-2 rounded-[4px]"
          style={{ backgroundColor: tokens.bgElevated }}
        >
          <span style={{ color: tokens.textSecondary }}>Cuenta Contable:</span>
          <span className="font-mono" style={{ color: tokens.textPrimary }}>{account.accountingAccountCode || '1120-001-0001'}</span>
        </div>
        <div
          className="flex justify-between p-2 rounded-[4px]"
          style={{ backgroundColor: tokens.bgElevated }}
        >
          <span style={{ color: tokens.textSecondary }}>Formato de Cheque:</span>
          <span className="font-mono" style={{ color: tokens.textPrimary }}>{account.formatCheckNumber}</span>
        </div>
        <div
          className="flex justify-between p-2 rounded-[4px]"
          style={{ backgroundColor: tokens.bgElevated }}
        >
          <span style={{ color: tokens.textSecondary }}>Pagos Directos Habilitados:</span>
          <span style={{ color: tokens.textPrimary }}>{account.allowDirectPayments ? 'Sí' : 'No'}</span>
        </div>
      </div>
    </VortexModal>
  );
};
