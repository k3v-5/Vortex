import React from 'react';
import { VortexModal, VortexInput, VortexSelect, VortexButton, useVortexI18n } from '../../components/vortex';
import {
  BankingInstitutionDto,
  CorporateBankAccountDto,
  UpsertCorporateBankAccountDto,
  UpsertBankingInstitutionDto,
  RegisterTreasuryMovementDto,
  ExecuteInterbankTransferDto,
} from '../../types/modular-engine';
import { formatCurrency } from './bankingColumns';

interface BankingAccountAndMovementModalsProps {
  showAccountModal: boolean;
  setShowAccountModal: (v: boolean) => void;
  showBankModal: boolean;
  setShowBankModal: (v: boolean) => void;
  showMovementModal: boolean;
  setShowMovementModal: (v: boolean) => void;
  showTransferModal: boolean;
  setShowTransferModal: (v: boolean) => void;
  accountForm: UpsertCorporateBankAccountDto;
  setAccountForm: React.Dispatch<React.SetStateAction<UpsertCorporateBankAccountDto>>;
  bankForm: UpsertBankingInstitutionDto;
  setBankForm: React.Dispatch<React.SetStateAction<UpsertBankingInstitutionDto>>;
  movementForm: RegisterTreasuryMovementDto;
  setMovementForm: React.Dispatch<React.SetStateAction<RegisterTreasuryMovementDto>>;
  transferForm: ExecuteInterbankTransferDto;
  setTransferForm: React.Dispatch<React.SetStateAction<ExecuteInterbankTransferDto>>;
  institutions: BankingInstitutionDto[];
  accounts: CorporateBankAccountDto[];
  onSaveAccount: (e: React.FormEvent) => Promise<void>;
  onSaveBank: (e: React.FormEvent) => Promise<void>;
  onSaveMovement: (e: React.FormEvent) => Promise<void>;
  onSaveTransfer: (e: React.FormEvent) => Promise<void>;
}

export const BankingAccountAndMovementModals: React.FC<BankingAccountAndMovementModalsProps> = ({
  showAccountModal,
  setShowAccountModal,
  showBankModal,
  setShowBankModal,
  showMovementModal,
  setShowMovementModal,
  showTransferModal,
  setShowTransferModal,
  accountForm,
  setAccountForm,
  bankForm,
  setBankForm,
  movementForm,
  setMovementForm,
  transferForm,
  setTransferForm,
  institutions,
  accounts,
  onSaveAccount,
  onSaveBank,
  onSaveMovement,
  onSaveTransfer,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showAccountModal}
        onClose={() => setShowAccountModal(false)}
        title={t('Alta / Edición de Cuenta Bancaria Corporativa')}
      >
        <form onSubmit={onSaveAccount} className="space-y-4 text-xs">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-[var(--vtx-textMuted)] mb-1">Institución Bancaria SAT</label>
              <VortexSelect
                options={institutions.map((i) => ({ value: i.id.toString(), label: `${i.bankCode} - ${i.name}` }))}
                value={accountForm.bankId.toString()}
                onChange={(val) => setAccountForm({ ...accountForm, bankId: parseInt(val, 10) || 0 })}
              />
            </div>
            <div>
              <label className="block text-[var(--vtx-textMuted)] mb-1">Alias / Identificador de Cuenta</label>
              <VortexInput
                required
                placeholder={t('Ej. BBVA Concentradora MXN')}
                value={accountForm.alias}
                onChange={(val) => setAccountForm({ ...accountForm, alias: val })}
              />
            </div>
            <div>
              <label className="block text-[var(--vtx-textMuted)] mb-1">{t('Número de Cuenta')}</label>
              <VortexInput
                required
                placeholder={t('10 a 12 dígitos')}
                value={accountForm.accountNumber}
                onChange={(val) => setAccountForm({ ...accountForm, accountNumber: val })}
              />
            </div>
            <div>
              <label className="block text-[var(--vtx-textMuted)] mb-1">{t('CLABE Interbancaria (18 dígitos)')}</label>
              <VortexInput
                required
                placeholder={t('18 dígitos estándar Banxico')}
                value={accountForm.clabe}
                onChange={(val) => setAccountForm({ ...accountForm, clabe: val })}
              />
            </div>
            <div>
              <label className="block text-[var(--vtx-textMuted)] mb-1">{t('Moneda')}</label>
              <VortexSelect
                options={[
                  { value: 'MXN', label: 'MXN - Peso Mexicano' },
                  { value: 'USD', label: 'USD - Dólar Americano' },
                ]}
                value={accountForm.currency}
                onChange={(val) => setAccountForm({ ...accountForm, currency: val })}
              />
            </div>
            <div>
              <label className="block text-[var(--vtx-textMuted)] mb-1">Tipo de Cuenta</label>
              <VortexSelect
                options={[
                  { value: 'CHEQUES', label: 'Cheques / Productiva' },
                  { value: 'CONCENTRADORA', label: 'Concentradora' },
                  { value: 'DISPERSORA', label: 'Dispersora' },
                  { value: 'INVERSION', label: 'Inversión / Pagaré' },
                ]}
                value={accountForm.accountType || 'CHEQUES'}
                onChange={(val) => setAccountForm({ ...accountForm, accountType: val })}
              />
            </div>
            <div>
              <label className="block text-[var(--vtx-textMuted)] mb-1">Cuenta Contable (Catálogo SAT)</label>
              <VortexInput
                required
                placeholder="102-01-001"
                value={accountForm.accountingAccount}
                onChange={(val) => setAccountForm({ ...accountForm, accountingAccount: val })}
              />
            </div>
            <div>
              <label className="block text-[var(--vtx-textMuted)] mb-1">Saldo Inicial Apertura</label>
              <VortexInput
                type="number"
                step="0.01"
                value={accountForm.initialBalance.toString()}
                onChange={(val) => setAccountForm({ ...accountForm, initialBalance: parseFloat(val) || 0 })}
              />
            </div>
          </div>
          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton type="button" variant="secondary" onClick={() => setShowAccountModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton type="submit" variant="primary">
              
              {t('Guardar Cuenta')}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showBankModal}
        onClose={() => setShowBankModal(false)}
        title="Registrar Institución Bancaria (Catálogo SAT)"
      >
        <form onSubmit={onSaveBank} className="space-y-4 text-xs">
          <div>
            <label className="block text-[var(--vtx-textMuted)] mb-1">Clave SAT (3 dígitos)</label>
            <VortexInput
              required
              placeholder="012, 002, 014..."
              value={bankForm.bankCode}
              onChange={(val) => setBankForm({ ...bankForm, bankCode: val })}
            />
          </div>
          <div>
            <label className="block text-[var(--vtx-textMuted)] mb-1">Nombre Comercial Corto</label>
            <VortexInput
              required
              placeholder="BBVA, Santander, Banorte..."
              value={bankForm.name}
              onChange={(val) => setBankForm({ ...bankForm, name: val })}
            />
          </div>
          <div>
            <label className="block text-[var(--vtx-textMuted)] mb-1">Razón Social Completa</label>
            <VortexInput
              required
              placeholder="BBVA México, S.A., Institución de Banca Múltiple..."
              value={bankForm.businessName}
              onChange={(val) => setBankForm({ ...bankForm, businessName: val })}
            />
          </div>
          <div>
            <label className="block text-[var(--vtx-textMuted)] mb-1">RFC Institución</label>
            <VortexInput
              required
              placeholder="BBA830831LJ2"
              value={bankForm.rfc}
              onChange={(val) => setBankForm({ ...bankForm, rfc: val })}
            />
          </div>
          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton type="button" variant="secondary" onClick={() => setShowBankModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton type="submit" variant="primary">
              Registrar Banco
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showMovementModal}
        onClose={() => setShowMovementModal(false)}
        title="Registrar Movimiento de Tesorería"
      >
        <form onSubmit={onSaveMovement} className="space-y-4 text-xs">
          <div>
            <label className="block text-[var(--vtx-textMuted)] mb-1">{t('Cuenta Bancaria')}</label>
            <VortexSelect
              options={accounts.map((a) => ({ value: a.id.toString(), label: `${a.alias} (${a.currency}) - ${a.accountNumber}` }))}
              value={movementForm.bankAccountId.toString()}
              onChange={(val) => setMovementForm({ ...movementForm, bankAccountId: parseInt(val, 10) || 0 })}
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-[var(--vtx-textMuted)] mb-1">{t('Tipo de Movimiento')}</label>
              <VortexSelect
                options={[
                  { value: 'INGRESO', label: 'Ingreso / Depósito' },
                  { value: 'EGRESO', label: 'Egreso / Retiro' },
                  { value: 'COMISION', label: 'Comisión Bancaria' },
                  { value: 'INTERES', label: 'Interés a Favor' },
                ]}
                value={movementForm.movementType}
                onChange={(val) => setMovementForm({ ...movementForm, movementType: val })}
              />
            </div>
            <div>
              <label className="block text-[var(--vtx-textMuted)] mb-1">Fecha Operación</label>
              <VortexInput
                type="date"
                required
                value={movementForm.operationDate}
                onChange={(val) => setMovementForm({ ...movementForm, operationDate: val })}
              />
            </div>
          </div>
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-[var(--vtx-textMuted)] mb-1">{t('Importe')}</label>
              <VortexInput
                type="number"
                step="0.01"
                required
                value={movementForm.amount.toString()}
                onChange={(val) => setMovementForm({ ...movementForm, amount: parseFloat(val) || 0 })}
              />
            </div>
            <div>
              <label className="block text-[var(--vtx-textMuted)] mb-1">{t('Moneda')}</label>
              <VortexSelect
                options={[
                  { value: 'MXN', label: 'MXN' },
                  { value: 'USD', label: 'USD' },
                ]}
                value={movementForm.currency}
                onChange={(val) => setMovementForm({ ...movementForm, currency: val })}
              />
            </div>
          </div>
          <div>
            <label className="block text-[var(--vtx-textMuted)] mb-1">Concepto / Referencia</label>
            <VortexInput
              required
              placeholder={t('Descripción del movimiento...')}
              value={movementForm.concept}
              onChange={(val) => setMovementForm({ ...movementForm, concept: val })}
            />
          </div>
          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton type="button" variant="secondary" onClick={() => setShowMovementModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton type="submit" variant="primary">
              
              {t('Guardar Movimiento')}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showTransferModal}
        onClose={() => setShowTransferModal(false)}
        title={t('Ejecutar Traspaso Interbancario SPEI')}
      >
        <form onSubmit={onSaveTransfer} className="space-y-4 text-xs">
          <div>
            <label className="block text-[var(--vtx-textMuted)] mb-1">Cuenta Origen</label>
            <VortexSelect
              options={accounts.map((a) => ({ value: a.id.toString(), label: `${a.alias} (${formatCurrency(a.currentBalance, a.currency)})` }))}
              value={transferForm.sourceBankAccountId.toString()}
              onChange={(val) => setTransferForm({ ...transferForm, sourceBankAccountId: parseInt(val, 10) || 0 })}
            />
          </div>
          <div>
            <label className="block text-[var(--vtx-textMuted)] mb-1">Cuenta Destino</label>
            <VortexSelect
              options={accounts.map((a) => ({ value: a.id.toString(), label: `${a.alias} (${a.currency}) - ${a.accountNumber}` }))}
              value={transferForm.targetBankAccountId.toString()}
              onChange={(val) => setTransferForm({ ...transferForm, targetBankAccountId: parseInt(val, 10) || 0 })}
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-[var(--vtx-textMuted)] mb-1">Importe a Transferir</label>
              <VortexInput
                type="number"
                step="0.01"
                required
                value={transferForm.amount.toString()}
                onChange={(val) => setTransferForm({ ...transferForm, amount: parseFloat(val) || 0 })}
              />
            </div>
            <div>
              <label className="block text-[var(--vtx-textMuted)] mb-1">Comisión Bancaria SPEI</label>
              <VortexInput
                type="number"
                step="0.01"
                value={transferForm.bankFee.toString()}
                onChange={(val) => setTransferForm({ ...transferForm, bankFee: parseFloat(val) || 0 })}
              />
            </div>
          </div>
          <div>
            <label className="block text-[var(--vtx-textMuted)] mb-1">Concepto de Traspaso</label>
            <VortexInput
              required
              placeholder={t('Motivo del traspaso interbancario...')}
              value={transferForm.concept}
              onChange={(val) => setTransferForm({ ...transferForm, concept: val })}
            />
          </div>
          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton type="button" variant="secondary" onClick={() => setShowTransferModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton type="submit" variant="primary">
              Ejecutar Traspaso
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
