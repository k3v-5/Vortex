import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import {
  CorporateBankAccountDto,
  CreateCorporateBankAccountPayload,
  TransferBetweenAccountsPayload,
  RegisterBankMovementPayload,
} from '../../types/modular-engine';
import { formatCurrency } from './treasuryAndDisabilitiesColumns';

interface Props {
  accounts: CorporateBankAccountDto[];
  showCreateAccountModal: boolean;
  onCloseCreateAccountModal: () => void;
  createAccountForm: CreateCorporateBankAccountPayload;
  setCreateAccountForm: React.Dispatch<React.SetStateAction<CreateCorporateBankAccountPayload>>;
  handleCreateAccount: (e: React.FormEvent) => void;

  showTransferModal: boolean;
  onCloseTransferModal: () => void;
  transferForm: TransferBetweenAccountsPayload;
  setTransferForm: React.Dispatch<React.SetStateAction<TransferBetweenAccountsPayload>>;
  handleTransfer: (e: React.FormEvent) => void;

  showNewMovementModal: boolean;
  onCloseNewMovementModal: () => void;
  movementForm: RegisterBankMovementPayload;
  setMovementForm: React.Dispatch<React.SetStateAction<RegisterBankMovementPayload>>;
  handleNewMovement: (e: React.FormEvent) => void;
}

export const TreasuryAndDisabilitiesAccountAndMovementModals: React.FC<Props> = ({
  accounts,
  showCreateAccountModal,
  onCloseCreateAccountModal,
  createAccountForm,
  setCreateAccountForm,
  handleCreateAccount,
  showTransferModal,
  onCloseTransferModal,
  transferForm,
  setTransferForm,
  handleTransfer,
  showNewMovementModal,
  onCloseNewMovementModal,
  movementForm,
  setMovementForm,
  handleNewMovement,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showCreateAccountModal}
        onClose={onCloseCreateAccountModal}
        title="Registrar Cuenta Bancaria Corporativa"
      >
        <form onSubmit={handleCreateAccount} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Banco</label>
              <VortexInput
                required
                value={createAccountForm.bankName}
                onChange={(val) => setCreateAccountForm({ ...createAccountForm, bankName: val })}
              />
            </div>
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Clave de Banco</label>
              <VortexInput
                required
                value={createAccountForm.bankKey}
                onChange={(val) => setCreateAccountForm({ ...createAccountForm, bankKey: val })}
              />
            </div>
          </div>
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">{t('Número de Cuenta')}</label>
              <VortexInput
                required
                value={createAccountForm.accountNumber}
                onChange={(val) => setCreateAccountForm({ ...createAccountForm, accountNumber: val })}
              />
            </div>
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">{t('CLABE Interbancaria (18 dígitos)')}</label>
              <VortexInput
                required
                maxLength={18}
                value={createAccountForm.clabeNumber}
                onChange={(val) => setCreateAccountForm({ ...createAccountForm, clabeNumber: val })}
              />
            </div>
          </div>
          <div className="grid grid-cols-3 gap-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Divisa</label>
              <VortexSelect
                value={createAccountForm.currency}
                onChange={(val) => setCreateAccountForm({ ...createAccountForm, currency: val })}
                options={[
                  { value: 'MXN', label: 'MXN - Pesos Mexicanos' },
                  { value: 'USD', label: 'USD - Dólares Americanos' },
                ]}
              />
            </div>
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Tipo de Cuenta</label>
              <VortexSelect
                value={String(createAccountForm.accountType)}
                onChange={(val) => setCreateAccountForm({ ...createAccountForm, accountType: Number(val) })}
                options={[
                  { value: '1', label: 'Operativa Concentradora' },
                  { value: '2', label: 'Dispersión Nómina' },
                  { value: '3', label: 'Caja Chica / Fondo Fijo' },
                  { value: '4', label: 'Transfer USD' },
                  { value: '5', label: 'Inversión Rendimiento' },
                ]}
              />
            </div>
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Saldo Inicial ($)</label>
              <VortexInput
                type="number"
                step="0.01"
                value={String(createAccountForm.initialBalance)}
                onChange={(val) => setCreateAccountForm({ ...createAccountForm, initialBalance: parseFloat(val) || 0 })}
              />
            </div>
          </div>
          <div className="pt-2">
            <VortexCheckbox
              checked={createAccountForm.requiresDualAuthorization}
              onChange={(chk) => setCreateAccountForm({ ...createAccountForm, requiresDualAuthorization: chk })}
              label="Exigir doble autorización para traspasos mayores al umbral corporativo"
            />
          </div>
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" size="sm" onClick={onCloseCreateAccountModal}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              
              {t('Guardar Cuenta')}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showTransferModal}
        onClose={onCloseTransferModal}
        title="Traspaso Entre Cuentas Bancarias"
      >
        <form onSubmit={handleTransfer} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Cuenta Origen</label>
              <VortexSelect
                value={String(transferForm.sourceAccountId)}
                onChange={(val) => setTransferForm({ ...transferForm, sourceAccountId: Number(val) })}
                options={accounts.map((a) => ({
                  value: String(a.id),
                  label: `${a.bankName} - ${a.accountNumber} (${formatCurrency(a.currentBalance)})`,
                }))}
              />
            </div>
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Cuenta Destino</label>
              <VortexSelect
                value={String(transferForm.destinationAccountId)}
                onChange={(val) => setTransferForm({ ...transferForm, destinationAccountId: Number(val) })}
                options={accounts.map((a) => ({
                  value: String(a.id),
                  label: `${a.bankName} - ${a.accountNumber}`,
                }))}
              />
            </div>
          </div>
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Monto a Traspasar ($)</label>
              <VortexInput
                type="number"
                step="0.01"
                required
                value={String(transferForm.amount)}
                onChange={(val) => setTransferForm({ ...transferForm, amount: parseFloat(val) || 0 })}
              />
            </div>
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Referencia de Traspaso</label>
              <VortexInput
                required
                value={transferForm.referenceNumber}
                onChange={(val) => setTransferForm({ ...transferForm, referenceNumber: val })}
              />
            </div>
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Concepto del Traspaso</label>
            <VortexInput
              required
              value={transferForm.concept}
              onChange={(val) => setTransferForm({ ...transferForm, concept: val })}
            />
          </div>
          <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderDefault)] space-y-2">
            <span className="text-[11px] font-semibold text-[var(--vtx-semanticWarnText)] block">Doble Autorización Gerencial (Requerida si supera umbral de política):</span>
            <div className="grid grid-cols-2 gap-2">
              <VortexInput
                type="password"
                placeholder="Token Gerente de Finanzas"
                value={transferForm.authorizerSignature1 || ''}
                onChange={(val) => setTransferForm({ ...transferForm, authorizerSignature1: val })}
              />
              <VortexInput
                type="password"
                placeholder="Token Contraloría Corporativa"
                value={transferForm.authorizerSignature2 || ''}
                onChange={(val) => setTransferForm({ ...transferForm, authorizerSignature2: val })}
              />
            </div>
          </div>
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" size="sm" onClick={onCloseTransferModal}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Confirmar Traspaso
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showNewMovementModal}
        onClose={onCloseNewMovementModal}
        title="Registrar Movimiento Bancario Manual"
      >
        <form onSubmit={handleNewMovement} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">{t('Tipo de Movimiento')}</label>
              <VortexSelect
                value={String(movementForm.movementType)}
                onChange={(val) => setMovementForm({ ...movementForm, movementType: Number(val) })}
                options={[
                  { value: '1', label: 'Depósito de Cliente (+)' },
                  { value: '2', label: 'Transferencia SPEI Egreso (-)' },
                  { value: '3', label: 'Traspaso Entre Cuentas' },
                  { value: '4', label: 'Cheque Cobrado (-)' },
                  { value: '5', label: 'Comisión Bancaria (-)' },
                  { value: '6', label: 'Interés Ganado (+)' },
                  { value: '7', label: 'Devolución SPEI' },
                ]}
              />
            </div>
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Importe ($)</label>
              <VortexInput
                type="number"
                step="0.01"
                required
                value={String(movementForm.amount)}
                onChange={(val) => setMovementForm({ ...movementForm, amount: parseFloat(val) || 0 })}
              />
            </div>
          </div>
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Fecha Valor</label>
              <VortexInput
                type="date"
                required
                value={movementForm.valueDate}
                onChange={(val) => setMovementForm({ ...movementForm, valueDate: val })}
              />
            </div>
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">{t('Referencia Bancaria')}</label>
              <VortexInput
                required
                value={movementForm.referenceNumber}
                onChange={(val) => setMovementForm({ ...movementForm, referenceNumber: val })}
              />
            </div>
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Beneficiario / Ordenante</label>
            <VortexInput
              value={movementForm.beneficiaryOrPayerName}
              onChange={(val) => setMovementForm({ ...movementForm, beneficiaryOrPayerName: val })}
            />
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Descripción / Concepto</label>
            <VortexInput
              value={movementForm.description}
              onChange={(val) => setMovementForm({ ...movementForm, description: val })}
            />
          </div>
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" size="sm" onClick={onCloseNewMovementModal}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              
              {t('Guardar Movimiento')}
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
