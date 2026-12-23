import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { ElectronicAccountDto, VoucherFormState } from './types';

interface VoucherModalProps {
  isOpen: boolean;
  onClose: () => void;
  voucherForm: VoucherFormState;
  setVoucherForm: React.Dispatch<React.SetStateAction<VoucherFormState>>;
  accounts: ElectronicAccountDto[];
  onSubmit: (e: React.FormEvent) => Promise<void>;
}

export const ElectronicAccountingVoucherModal: React.FC<VoucherModalProps> = ({
  isOpen,
  onClose,
  voucherForm,
  setVoucherForm,
  accounts,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  const debits = voucherForm.items
    .filter((i) => i.movementType === 'CARGO')
    .reduce((acc, i) => acc + Number(i.amount || 0), 0);
  const credits = voucherForm.items
    .filter((i) => i.movementType === 'ABONO')
    .reduce((acc, i) => acc + Number(i.amount || 0), 0);
  const diff = Math.abs(debits - credits);
  const isBalanced = diff <= 0.01;

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={t('Emisión de Póliza Contable con Asientos Cuadrados')}
      maxWidthClass="max-w-4xl"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Tipo de Póliza
            </label>
            <VortexSelect
              value={voucherForm.voucherType}
              onChange={(val) => setVoucherForm({ ...voucherForm, voucherType: val })}
              size="sm"
              options={[
                { value: 'DIARIO', label: 'DIARIO' },
                { value: 'INGRESOS', label: 'INGRESOS' },
                { value: 'EGRESOS', label: 'EGRESOS' },
                { value: 'ORDEN', label: 'ORDEN' },
              ]}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Folio Consecutivo
            </label>
            <VortexInput
              type="number"
              value={String(voucherForm.folio)}
              onChange={(val) => setVoucherForm({ ...voucherForm, folio: Number(val) || 0 })}
              size="sm"
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Beneficiario / Tercero
            </label>
            <VortexInput
              placeholder="Razón social o nombre"
              value={voucherForm.beneficiary}
              onChange={(val) => setVoucherForm({ ...voucherForm, beneficiary: val })}
              size="sm"
            />
          </div>
        </div>

        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
            Concepto General de la Póliza
          </label>
          <VortexInput
            placeholder={t('Descripción clara de la operación económica...')}
            value={voucherForm.concept}
            onChange={(val) => setVoucherForm({ ...voucherForm, concept: val })}
            size="sm"
          />
        </div>

        <div className="border border-[var(--vtx-borderDefault)] rounded-lg p-3 space-y-3 bg-[var(--vtx-bgSurface)]/50">
          <div className="flex justify-between items-center">
            <span className="text-xs font-bold text-[var(--vtx-textPrimary)]">
              Asientos de la Póliza (Debe / Haber)
            </span>
            <VortexButton
              variant="ghost"
              onClick={() => {
                setVoucherForm({
                  ...voucherForm,
                  items: [
                    ...voucherForm.items,
                    {
                      lineNumber: voucherForm.items.length + 1,
                      accountId: 0,
                      accountNumber: '',
                      accountName: '',
                      movementType: 'CARGO',
                      amount: 0,
                      concept: '',
                      reference: '',
                      fiscalUuid: '',
                    },
                  ],
                });
              }}
            >
              <Plus className="h-3 w-3 mr-1" />
              Agregar Renglón
            </VortexButton>
          </div>

          {voucherForm.items.map((it, idx) => (
            <div key={idx} className="grid grid-cols-12 gap-2 items-center text-xs">
              <div className="col-span-3">
                <VortexSelect
                  value={String(it.accountId)}
                  onChange={(val) => {
                    const accId = Number(val);
                    const acc = accounts.find((a) => a.id === accId);
                    const newItems = [...voucherForm.items];
                    newItems[idx] = {
                      ...newItems[idx],
                      accountId: accId,
                      accountNumber: acc?.accountNumber || '',
                      accountName: acc?.accountName || '',
                    };
                    setVoucherForm({ ...voucherForm, items: newItems });
                  }}
                  size="xs"
                  options={[
                    { value: '0', label: 'Seleccione Cuenta...' },
                    ...accounts
                      .filter((a) => a.isAffectable)
                      .map((a) => ({
                        value: String(a.id),
                        label: `${a.accountNumber} - ${a.accountName}`,
                      })),
                  ]}
                />
              </div>
              <div className="col-span-2">
                <VortexSelect
                  value={it.movementType}
                  onChange={(val) => {
                    const newItems = [...voucherForm.items];
                    newItems[idx] = { ...newItems[idx], movementType: val as any };
                    setVoucherForm({ ...voucherForm, items: newItems });
                  }}
                  size="xs"
                  options={[
                    { value: 'CARGO', label: 'CARGO (Debe)' },
                    { value: 'ABONO', label: 'ABONO (Haber)' },
                  ]}
                />
              </div>
              <div className="col-span-2">
                <VortexInput
                  type="number"
                  placeholder={t('Monto')}
                  value={it.amount ? String(it.amount) : ''}
                  onChange={(val) => {
                    const newItems = [...voucherForm.items];
                    newItems[idx] = { ...newItems[idx], amount: Number(val) || 0 };
                    setVoucherForm({ ...voucherForm, items: newItems });
                  }}
                  size="xs"
                />
              </div>
              <div className="col-span-3">
                <VortexInput
                  placeholder="UUID CFDI SAT (36 chars)"
                  value={it.fiscalUuid || ''}
                  onChange={(val) => {
                    const newItems = [...voucherForm.items];
                    newItems[idx] = { ...newItems[idx], fiscalUuid: val };
                    setVoucherForm({ ...voucherForm, items: newItems });
                  }}
                  size="xs"
                />
              </div>
              <div className="col-span-2">
                <VortexInput
                  placeholder="Ref. Banco/Doc"
                  value={it.reference || ''}
                  onChange={(val) => {
                    const newItems = [...voucherForm.items];
                    newItems[idx] = { ...newItems[idx], reference: val };
                    setVoucherForm({ ...voucherForm, items: newItems });
                  }}
                  size="xs"
                />
              </div>
            </div>
          ))}

          <div className="pt-2 border-t border-[var(--vtx-borderDefault)] flex justify-between items-center text-xs">
            <div className="flex items-center gap-2">
              <span
                className={`px-2 py-0.5 rounded font-bold ${isBalanced ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]' : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'}`}
              >
                {isBalanced ? 'PÓLIZA CUADRADA' : `DESCUADRE: $${diff.toFixed(2)}`}
              </span>
            </div>
            <div className="font-mono space-x-4">
              <span>
                Total Cargos: <strong className="text-[var(--vtx-semanticOkText)]">${debits.toFixed(2)}</strong>
              </span>
              <span>
                Total Abonos: <strong className="text-[var(--vtx-semanticWarnText)]">${credits.toFixed(2)}</strong>
              </span>
            </div>
          </div>
        </div>

        <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="cryo" type="submit">
            Emitir y Aplicar Póliza
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
