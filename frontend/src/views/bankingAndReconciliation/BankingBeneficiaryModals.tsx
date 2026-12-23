import React from 'react';
import { VortexModal, VortexInput, VortexSelect, VortexButton, useVortexI18n } from '../../components/vortex';
import { BankingInstitutionDto, UpsertBeneficiaryBankAccountDto } from '../../types/modular-engine';

interface BankingBeneficiaryModalsProps {
  showBeneficiaryModal: boolean;
  setShowBeneficiaryModal: (v: boolean) => void;
  beneficiaryForm: UpsertBeneficiaryBankAccountDto;
  setBeneficiaryForm: React.Dispatch<React.SetStateAction<UpsertBeneficiaryBankAccountDto>>;
  institutions: BankingInstitutionDto[];
  onSaveBeneficiary: (e: React.FormEvent) => Promise<void>;
}

export const BankingBeneficiaryModals: React.FC<BankingBeneficiaryModalsProps> = ({
  showBeneficiaryModal,
  setShowBeneficiaryModal,
  beneficiaryForm,
  setBeneficiaryForm,
  institutions,
  onSaveBeneficiary,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={showBeneficiaryModal}
      onClose={() => setShowBeneficiaryModal(false)}
      title={t('Alta de Cuenta Bancaria de Beneficiario')}
    >
      <form onSubmit={onSaveBeneficiary} className="space-y-4 text-xs">
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-[var(--vtx-textMuted)] mb-1">Tipo de Beneficiario</label>
            <VortexSelect
              options={[
                { value: 'PROVEEDOR', label: 'Proveedor de Refacciones / Insumos' },
                { value: 'OPERADOR', label: 'Operador (Dispersión Nómina / Liquidación)' },
                { value: 'SOCIO_PERMISIONARIO', label: 'Socio Permisionario / Tercero' },
              ]}
              value={beneficiaryForm.beneficiaryType}
              onChange={(val) => setBeneficiaryForm({ ...beneficiaryForm, beneficiaryType: val })}
            />
          </div>
          <div>
            <label className="block text-[var(--vtx-textMuted)] mb-1">Nombre o Razón Social</label>
            <VortexInput
              required
              placeholder="Nombre del titular de la cuenta"
              value={beneficiaryForm.beneficiaryName}
              onChange={(val) => setBeneficiaryForm({ ...beneficiaryForm, beneficiaryName: val })}
            />
          </div>
        </div>
        <div>
          <label className="block text-[var(--vtx-textMuted)] mb-1">Banco Receptor (SAT)</label>
          <VortexSelect
            options={institutions.map((i) => ({ value: i.id.toString(), label: `${i.bankCode} - ${i.name}` }))}
            value={beneficiaryForm.bankId.toString()}
            onChange={(val) => setBeneficiaryForm({ ...beneficiaryForm, bankId: parseInt(val, 10) || 0 })}
          />
        </div>
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-[var(--vtx-textMuted)] mb-1">No. Cuenta (Opcional)</label>
            <VortexInput
              placeholder={t('10 dígitos')}
              value={beneficiaryForm.accountNumber || ''}
              onChange={(val) => setBeneficiaryForm({ ...beneficiaryForm, accountNumber: val })}
            />
          </div>
          <div>
            <label className="block text-[var(--vtx-textMuted)] mb-1">CLABE Interbancaria</label>
            <VortexInput
              required
              placeholder={t('18 dígitos')}
              value={beneficiaryForm.clabe}
              onChange={(val) => setBeneficiaryForm({ ...beneficiaryForm, clabe: val })}
            />
          </div>
        </div>
        <div>
          <label className="block text-[var(--vtx-textMuted)] mb-1">{t('Moneda')}</label>
          <VortexSelect
            options={[
              { value: 'MXN', label: 'MXN' },
              { value: 'USD', label: 'USD' },
            ]}
            value={beneficiaryForm.currency}
            onChange={(val) => setBeneficiaryForm({ ...beneficiaryForm, currency: val })}
          />
        </div>
        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderStrong)]">
          <VortexButton type="button" variant="secondary" onClick={() => setShowBeneficiaryModal(false)}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" variant="primary">
            Guardar Beneficiario
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
