import React from 'react';
import { CreditCard } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { CreateAccountingVoucherPayload } from '../../types/modular-engine';

interface AccountingVoucherModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  voucherPayload: CreateAccountingVoucherPayload;
  setVoucherPayload: React.Dispatch<React.SetStateAction<CreateAccountingVoucherPayload>>;
  supportType: string;
  setSupportType: (val: string) => void;
  supportUuid: string;
  setSupportUuid: (val: string) => void;
  supportRfc: string;
  setSupportRfc: (val: string) => void;
  supportAmount: number;
  setSupportAmount: (val: number) => void;
  sourceBank: string;
  setSourceBank: (val: string) => void;
  sourceAccount: string;
  setSourceAccount: (val: string) => void;
  targetBank: string;
  setTargetBank: (val: string) => void;
  targetAccount: string;
  setTargetAccount: (val: string) => void;
  beneficiaryName: string;
  setBeneficiaryName: (val: string) => void;
}

export const AccountingVoucherModal: React.FC<AccountingVoucherModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  voucherPayload,
  setVoucherPayload,
  supportType,
  setSupportType,
  supportUuid,
  setSupportUuid,
  supportRfc,
  setSupportRfc,
  supportAmount,
  setSupportAmount,
  sourceBank,
  setSourceBank,
  sourceAccount,
  setSourceAccount,
  targetBank,
  setTargetBank,
  targetAccount,
  setTargetAccount,
  beneficiaryName,
  setBeneficiaryName,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title="Nueva Póliza Contable Electrónica (Anexo 24)"
      maxWidthClass="max-w-2xl"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-sm">
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Tipo de Póliza</label>
            <VortexSelect
              value={voucherPayload.voucherType}
              onChange={(val) => setVoucherPayload({ ...voucherPayload, voucherType: val })}
              options={[
                { value: 'INGRESO', label: 'INGRESO' },
                { value: 'EGRESO', label: 'EGRESO' },
                { value: 'DIARIO', label: 'DIARIO' },
              ]}
            />
          </div>

          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Fecha Contable</label>
            <VortexInput
              type="date"
              value={voucherPayload.accountingDateUtc}
              onChange={(val) => setVoucherPayload({ ...voucherPayload, accountingDateUtc: val })}
              required
            />
          </div>
        </div>

        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Concepto General</label>
          <VortexInput
            type="text"
            value={voucherPayload.concept}
            onChange={(val) => setVoucherPayload({ ...voucherPayload, concept: val })}
            required
          />
        </div>

        <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] space-y-2">
          <span className="text-xs font-bold text-[var(--vtx-textPrimary)] block">Movimiento 1 (Cargo / Debe)</span>
          <div className="grid grid-cols-3 gap-2">
            <VortexInput
              size="sm"
              type="text"
              placeholder="No. Cuenta"
              value={voucherPayload.entries[0].accountNumber}
              onChange={(val) => {
                const newEntries = [...voucherPayload.entries];
                newEntries[0].accountNumber = val;
                setVoucherPayload({ ...voucherPayload, entries: newEntries });
              }}
              className="font-mono"
              required
            />
            <VortexInput
              size="sm"
              type="text"
              placeholder="Nombre Cuenta"
              value={voucherPayload.entries[0].accountName}
              onChange={(val) => {
                const newEntries = [...voucherPayload.entries];
                newEntries[0].accountName = val;
                setVoucherPayload({ ...voucherPayload, entries: newEntries });
              }}
              required
            />
            <VortexInput
              size="sm"
              type="number"
              step="0.01"
              placeholder={t('Importe Debe')}
              value={voucherPayload.entries[0].debit}
              onChange={(val) => {
                const num = Number(val);
                const newEntries = [...voucherPayload.entries];
                newEntries[0].debit = num;
                setVoucherPayload({ ...voucherPayload, entries: newEntries });
              }}
              className="text-right font-mono"
              required
            />
          </div>
        </div>

        <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] space-y-2">
          <span className="text-xs font-bold text-[var(--vtx-textPrimary)] block">Movimiento 2 (Abono / Haber)</span>
          <div className="grid grid-cols-3 gap-2">
            <VortexInput
              size="sm"
              type="text"
              placeholder="No. Cuenta"
              value={voucherPayload.entries[1].accountNumber}
              onChange={(val) => {
                const newEntries = [...voucherPayload.entries];
                newEntries[1].accountNumber = val;
                setVoucherPayload({ ...voucherPayload, entries: newEntries });
              }}
              className="font-mono"
              required
            />
            <VortexInput
              size="sm"
              type="text"
              placeholder="Nombre Cuenta"
              value={voucherPayload.entries[1].accountName}
              onChange={(val) => {
                const newEntries = [...voucherPayload.entries];
                newEntries[1].accountName = val;
                setVoucherPayload({ ...voucherPayload, entries: newEntries });
              }}
              required
            />
            <VortexInput
              size="sm"
              type="number"
              step="0.01"
              placeholder={t('Importe Haber')}
              value={voucherPayload.entries[1].credit}
              onChange={(val) => {
                const num = Number(val);
                const newEntries = [...voucherPayload.entries];
                newEntries[1].credit = num;
                setVoucherPayload({ ...voucherPayload, entries: newEntries });
              }}
              className="text-right font-mono"
              required
            />
          </div>
        </div>

        <div className="p-3 bg-[var(--vtx-semanticCryoBg)] rounded-xl border border-[var(--vtx-semanticCryoBorder)] space-y-3">
          <div className="flex items-center gap-2">
            <CreditCard className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
            <span className="text-xs font-bold text-[var(--vtx-semanticCryoText)]">Soporte Fiscal Requerido (CFDI UUID 36 chars / SPEI)</span>
          </div>

          <div className="grid grid-cols-3 gap-2 text-xs">
            <div>
              <label className="block text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)] mb-0.5">Tipo Soporte</label>
              <VortexSelect
                size="sm"
                value={supportType}
                onChange={(val) => setSupportType(val)}
                options={[
                  { value: 'CFDI_NACIONAL', label: 'CFDI Nacional con UUID' },
                  { value: 'TRANSFERENCIA_SPEI', label: 'Transferencia SPEI' },
                ]}
              />
            </div>

            <div>
              <label className="block text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)] mb-0.5">RFC Emisor / Destino</label>
              <VortexInput
                size="sm"
                type="text"
                value={supportRfc}
                onChange={(val) => setSupportRfc(val)}
              />
            </div>

            <div>
              <label className="block text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)] mb-0.5">Monto Soporte ($)</label>
              <VortexInput
                size="sm"
                type="number"
                step="0.01"
                value={supportAmount}
                onChange={(val) => setSupportAmount(Number(val))}
                className="text-right font-mono"
              />
            </div>
          </div>

          {supportType === 'CFDI_NACIONAL' ? (
            <div>
              <label className="block text-xs text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)] mb-0.5">Folio Fiscal UUID SAT (36 caracteres)</label>
              <VortexInput
                size="sm"
                type="text"
                value={supportUuid}
                onChange={(val) => setSupportUuid(val)}
                className="font-mono text-xs"
                maxLength={36}
              />
            </div>
          ) : (
            <div className="space-y-2">
              <div className="grid grid-cols-2 gap-2 text-xs">
                <div>
                  <label className="block text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)] mb-0.5">Banco Origen</label>
                  <VortexInput
                    size="sm"
                    type="text"
                    value={sourceBank}
                    onChange={(val) => setSourceBank(val)}
                  />
                </div>
                <div>
                  <label className="block text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)] mb-0.5">Cuenta Origen</label>
                  <VortexInput
                    size="sm"
                    type="text"
                    value={sourceAccount}
                    onChange={(val) => setSourceAccount(val)}
                    className="font-mono"
                  />
                </div>
              </div>

              <div className="grid grid-cols-3 gap-2 text-xs">
                <div>
                  <label className="block text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)] mb-0.5">Banco Destino</label>
                  <VortexInput
                    size="sm"
                    type="text"
                    value={targetBank}
                    onChange={(val) => setTargetBank(val)}
                  />
                </div>
                <div>
                  <label className="block text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)] mb-0.5">Cuenta Destino</label>
                  <VortexInput
                    size="sm"
                    type="text"
                    value={targetAccount}
                    onChange={(val) => setTargetAccount(val)}
                    className="font-mono"
                  />
                </div>
                <div>
                  <label className="block text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)] mb-0.5">Beneficiario</label>
                  <VortexInput
                    size="sm"
                    type="text"
                    value={beneficiaryName}
                    onChange={(val) => setBeneficiaryName(val)}
                  />
                </div>
              </div>
            </div>
          )}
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
          >
            Guardar y Cuadrar Póliza
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
