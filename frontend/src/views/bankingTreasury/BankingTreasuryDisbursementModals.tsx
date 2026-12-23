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
  BankBeneficiaryAccount,
  RegisterBankBeneficiaryAccountRequest,
  GenerateDisbursementLayoutRequest,
} from '../../types/modular-engine';

interface RegisterBeneficiaryModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  beneficiaryForm: RegisterBankBeneficiaryAccountRequest;
  setBeneficiaryForm: React.Dispatch<React.SetStateAction<RegisterBankBeneficiaryAccountRequest>>;
  loading: boolean;
}

export const RegisterBeneficiaryModal: React.FC<RegisterBeneficiaryModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  beneficiaryForm,
  setBeneficiaryForm,
  loading,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title="Registrar Cuenta de Beneficiario"
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
            Nombre o Razón Social
          </label>
          <VortexInput
            type="text"
            value={beneficiaryForm.beneficiaryName}
            onChange={(val) => setBeneficiaryForm({ ...beneficiaryForm, beneficiaryName: val })}
            required
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
              RFC Oficial SAT
            </label>
            <VortexInput
              type="text"
              value={beneficiaryForm.beneficiaryRfc}
              onChange={(val) => setBeneficiaryForm({ ...beneficiaryForm, beneficiaryRfc: val.toUpperCase() })}
              className="font-mono"
              required
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
              Tipo de Beneficiario
            </label>
            <VortexSelect
              value={beneficiaryForm.beneficiaryType}
              onChange={(val) => setBeneficiaryForm({ ...beneficiaryForm, beneficiaryType: val })}
              options={[
                { value: 'PROVEEDOR', label: 'Proveedor' },
                { value: 'OPERADOR', label: 'Operador de Tráfico' },
                { value: 'EMPLEADO', label: 'Empleado Administrativo' },
                { value: 'ACREEDOR', label: 'Acreedor Diverso' },
              ]}
            />
          </div>
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
              Código Banco SAT
            </label>
            <VortexSelect
              value={beneficiaryForm.institutionCodeSat}
              onChange={(val) => {
                const names: Record<string, string> = {
                  '012': 'BBVA México',
                  '002': 'Citibanamex',
                  '014': 'Santander México',
                  '072': 'Banorte',
                  '021': 'HSBC México',
                };
                setBeneficiaryForm({
                  ...beneficiaryForm,
                  institutionCodeSat: val,
                  institutionName: names[val] || 'Institución Bancaria',
                });
              }}
              options={[
                { value: '012', label: '012 - BBVA México' },
                { value: '002', label: '002 - Citibanamex' },
                { value: '014', label: '014 - Santander México' },
                { value: '072', label: '072 - Banorte' },
                { value: '021', label: '021 - HSBC México' },
              ]}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
              CLABE 18 Dígitos
            </label>
            <VortexInput
              type="text"
              maxLength={18}
              value={beneficiaryForm.clabe18Digits}
              onChange={(val) => setBeneficiaryForm({ ...beneficiaryForm, clabe18Digits: val })}
              className="font-mono"
              required
            />
          </div>
        </div>

        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
            Alias de Cuenta
          </label>
          <VortexInput
            type="text"
            value={beneficiaryForm.accountAlias}
            onChange={(val) => setBeneficiaryForm({ ...beneficiaryForm, accountAlias: val })}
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
            Registrar Cuenta
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface GenerateLayoutModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  accounts: CompanyBankAccount[];
  beneficiaries: BankBeneficiaryAccount[];
  layoutForm: GenerateDisbursementLayoutRequest;
  setLayoutForm: React.Dispatch<React.SetStateAction<GenerateDisbursementLayoutRequest>>;
  toggleLayoutBeneficiary: (beneficiaryId: number) => void;
  updateLayoutAmount: (index: number, amount: number) => void;
  updateLayoutConcept: (index: number, concept: string) => void;
  loading: boolean;
}

export const GenerateLayoutModal: React.FC<GenerateLayoutModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  accounts,
  beneficiaries,
  layoutForm,
  setLayoutForm,
  toggleLayoutBeneficiary,
  updateLayoutAmount,
  updateLayoutConcept,
  loading,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={t('Generar Layout Bancario de Dispersión')}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
            Cuenta Bancaria Emisora
          </label>
          <VortexSelect
            value={layoutForm.sourceBankAccountId}
            onChange={(val) => setLayoutForm({ ...layoutForm, sourceBankAccountId: Number(val) })}
            options={accounts.map((a) => ({
              value: a.id,
              label: `${a.bankName} - ${a.alias} (${a.accountNumber})`,
            }))}
          />
        </div>

        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
            Formato Bancario
          </label>
          <VortexSelect
            value={layoutForm.bankFormatCode}
            onChange={(val) => setLayoutForm({ ...layoutForm, bankFormatCode: val })}
            options={[
              { value: 'BBVA_LAYOUT_PAGOS', label: 'BBVA Cash Management Pagos a Terceros' },
              { value: 'BANAMEX_TEF', label: 'Citibanamex TEF / SPEI BancaNet Directo' },
              { value: 'SANTANDER_ENLACE', label: 'Santander Enlace Global Empresarial' },
              { value: 'BANORTE_BXI', label: 'Banorte PayWorks BXI Masivo' },
            ]}
          />
        </div>

        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
            Propósito de Dispersión
          </label>
          <VortexSelect
            value={layoutForm.targetPurpose}
            onChange={(val) => setLayoutForm({ ...layoutForm, targetPurpose: val })}
            options={[
              { value: 'PAGO_PROVEEDORES', label: 'Pago a Proveedores y Fletistas' },
              { value: 'DISPERSION_VIATICOS', label: 'Dispersión de Viáticos y Anticipos' },
              { value: 'PAGO_NOMINA', label: 'Nómina y Comisiones a Operadores' },
            ]}
          />
        </div>

        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
            Beneficiarios de la Dispersión
          </label>
          <div className="max-h-64 overflow-y-auto border border-[var(--vtx-borderDefault)] rounded-lg divide-y divide-[var(--vtx-borderDefault)]">
            {beneficiaries.filter((beneficiary) => beneficiary.isActive).map((beneficiary) => {
              const index = layoutForm.beneficiaryAccountIds.indexOf(beneficiary.id);
              return (
                <div key={beneficiary.id} className="p-3 space-y-2">
                  <VortexCheckbox
                    id={`layout-beneficiary-${beneficiary.id}`}
                    checked={index >= 0}
                    onChange={() => toggleLayoutBeneficiary(beneficiary.id)}
                    label={`${beneficiary.beneficiaryName} · ${beneficiary.clabe18Digits || beneficiary.accountNumber}`}
                  />
                  {index >= 0 && (
                    <div className="grid grid-cols-2 gap-2 pl-6">
                      <VortexInput
                        type="number"
                        step="0.01"
                        value={String(layoutForm.operationAmounts[index] ?? 0)}
                        onChange={(val) => updateLayoutAmount(index, Number(val) || 0)}
                        placeholder={t('Importe')}
                        required
                      />
                      <VortexInput
                        value={layoutForm.conceptReferences[index] ?? ''}
                        onChange={(val) => updateLayoutConcept(index, val)}
                        placeholder={t('Concepto / referencia')}
                        required
                      />
                    </div>
                  )}
                </div>
              );
            })}
            {beneficiaries.filter((beneficiary) => beneficiary.isActive).length === 0 && (
              <p className="p-3 text-xs text-[var(--vtx-textMuted)]">No hay cuentas de beneficiarios activas registradas.</p>
            )}
          </div>
        </div>

        <div className="p-3 bg-[var(--vtx-semanticCritBg)] rounded-lg text-xs text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]">
          Se generará el archivo estructurado para transmisión directa al portal bancario con clave de acuse ACK.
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
            Generar y Descargar Layout
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
