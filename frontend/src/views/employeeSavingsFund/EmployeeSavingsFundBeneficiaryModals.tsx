import React, { useId } from 'react';
import { Plus } from 'lucide-react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  EmployeeSavingsAccountDto,
  SavingsBeneficiaryDto,
  CreateSavingsBeneficiaryDto,
  CreateSavingsContributionDto,
} from './employeeSavingsFundTypes';

interface BeneficiaryModalsProps {
  loading: boolean;
  accounts: EmployeeSavingsAccountDto[];
  beneficiaries: SavingsBeneficiaryDto[];
  selectedAccountForBeneficiaries: EmployeeSavingsAccountDto | null;
  showBeneficiariesModal: boolean;
  setShowBeneficiariesModal: (show: boolean) => void;
  showAddBeneficiaryModal: boolean;
  setShowAddBeneficiaryModal: (show: boolean) => void;
  beneficiaryForm: CreateSavingsBeneficiaryDto;
  setBeneficiaryForm: React.Dispatch<React.SetStateAction<CreateSavingsBeneficiaryDto>>;
  handleAddBeneficiary: (e: React.FormEvent) => Promise<void>;
  handleRemoveBeneficiary: (id: number) => Promise<void>;
  showAddContributionModal: boolean;
  setShowAddContributionModal: (show: boolean) => void;
  contributionForm: CreateSavingsContributionDto;
  setContributionForm: React.Dispatch<React.SetStateAction<CreateSavingsContributionDto>>;
  handleAddContribution: (e: React.FormEvent) => Promise<void>;
}

export const EmployeeSavingsFundBeneficiaryModals: React.FC<BeneficiaryModalsProps> = ({
  loading,
  accounts,
  beneficiaries,
  selectedAccountForBeneficiaries,
  showBeneficiariesModal,
  setShowBeneficiariesModal,
  showAddBeneficiaryModal,
  setShowAddBeneficiaryModal,
  beneficiaryForm,
  setBeneficiaryForm,
  handleAddBeneficiary,
  handleRemoveBeneficiary,
  showAddContributionModal,
  setShowAddContributionModal,
  contributionForm,
  setContributionForm,
  handleAddContribution,
}) => {
  const { t } = useVortexI18n();
  const modalBeneficiaryNameId = useId();
  const modalBeneficiaryRelationId = useId();
  const modalBeneficiaryAgeId = useId();
  const modalBeneficiaryPercentId = useId();
  const modalBeneficiaryPhoneId = useId();

  const modalContribAccountId = useId();
  const modalContribTypeId = useId();
  const modalContribAmountId = useId();
  const modalContribModuleId = useId();
  const modalContribPayrollFolioId = useId();

  return (
    <>
      {showBeneficiariesModal && selectedAccountForBeneficiaries && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowBeneficiariesModal(false)}
          title="Padrón de Beneficiarios Legales"
          subtitle={`${selectedAccountForBeneficiaries.accountNumber} - ${selectedAccountForBeneficiaries.employeeFullName}`}
          maxWidthClass="max-w-xl"
        >
          <div className="space-y-4">
            <div className="flex justify-end">
              <VortexButton
                size="sm"
                variant="primary"
                icon={Plus}
                onClick={() => setShowAddBeneficiaryModal(true)}
              >
                Agregar Beneficiario
              </VortexButton>
            </div>
            <div className="divide-y divide-[var(--vtx-borderDefault)] border border-[var(--vtx-borderStrong)] rounded-xl overflow-hidden bg-[var(--vtx-bgSurface)]">
              {beneficiaries.map((b) => (
                <div key={b.id} className="p-3.5 flex items-center justify-between">
                  <div>
                    <div className="font-semibold text-[var(--vtx-textPrimary)] text-sm">{b.fullName}</div>
                    <div className="text-xs text-[var(--vtx-textMuted)]">
                      Parentesco: <strong className="text-[var(--vtx-textSecondary)]">{b.relationship}</strong> | Edad: {b.age} años | Tel: {b.contactPhone || 'N/A'}
                    </div>
                  </div>
                  <div className="flex items-center gap-3">
                    <span className="text-sm font-bold text-[var(--vtx-semanticOkText)] px-2 py-0.5 rounded bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)]">
                      {b.allocationPercentage}%
                    </span>
                    <VortexButton
                      size="sm"
                      variant="danger"
                      onClick={() => handleRemoveBeneficiary(b.id)}
                    >
                      Revocar
                    </VortexButton>
                  </div>
                </div>
              ))}
              {beneficiaries.length === 0 && (
                <div className="p-6 text-center text-[var(--vtx-textMuted)] text-xs">
                  No hay beneficiarios registrados para esta cuenta.
                </div>
              )}
            </div>
            <div className="flex justify-end pt-2">
              <VortexButton
                variant="secondary"
                onClick={() => setShowBeneficiariesModal(false)}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {showAddBeneficiaryModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAddBeneficiaryModal(false)}
          title={t('Designar Beneficiario')}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleAddBeneficiary} className="space-y-3">
            <VortexInput
              id={modalBeneficiaryNameId}
              label={t('Nombre Completo')}
              type="text"
              required
              value={beneficiaryForm.fullName}
              onChange={(val) => setBeneficiaryForm({ ...beneficiaryForm, fullName: val })}
            />
            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                id={modalBeneficiaryRelationId}
                label="Parentesco"
                value={beneficiaryForm.relationship}
                onChange={(val) => setBeneficiaryForm({ ...beneficiaryForm, relationship: val })}
                options={[
                  { value: 'CONYUGE', label: 'CONYUGE' },
                  { value: 'HIJO', label: 'HIJO' },
                  { value: 'PADRE', label: 'PADRE' },
                  { value: 'MADRE', label: 'MADRE' },
                  { value: 'HERMANO', label: 'HERMANO' },
                ]}
              />
              <VortexInput
                id={modalBeneficiaryAgeId}
                label="Edad"
                type="number"
                min={1}
                max={100}
                required
                value={beneficiaryForm.age}
                onChange={(val) => setBeneficiaryForm({ ...beneficiaryForm, age: Number(val) })}
              />
            </div>
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                id={modalBeneficiaryPercentId}
                label="% Asignación (1-100)"
                type="number"
                min={1}
                max={100}
                required
                value={beneficiaryForm.allocationPercentage}
                onChange={(val) => setBeneficiaryForm({ ...beneficiaryForm, allocationPercentage: Number(val) })}
              />
              <VortexInput
                id={modalBeneficiaryPhoneId}
                label="Teléfono Contacto"
                type="text"
                value={beneficiaryForm.contactPhone || ''}
                onChange={(val) => setBeneficiaryForm({ ...beneficiaryForm, contactPhone: val })}
              />
            </div>
            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowAddBeneficiaryModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={loading} disabled={loading}
              >
                Registrar
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showAddContributionModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAddContributionModal(false)}
          title="Registrar Aportación a Caja de Ahorro"
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleAddContribution} className="space-y-3">
            <VortexSelect
              id={modalContribAccountId}
              label="Cuenta de Ahorro"
              value={contributionForm.savingsAccountId}
              onChange={(val) => {
                const accId = Number(val);
                const acc = accounts.find((a) => a.id === accId);
                if (acc) {
                  setContributionForm({
                    ...contributionForm,
                    savingsAccountId: acc.id,
                    employeeId: acc.employeeId,
                  });
                }
              }}
              options={accounts.map((a) => ({
                value: a.id,
                label: `${a.accountNumber} - ${a.employeeFullName}`,
              }))}
            />
            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                id={modalContribTypeId}
                label="Tipo Aportación"
                value={contributionForm.contributionType}
                onChange={(val) => setContributionForm({ ...contributionForm, contributionType: val })}
                options={[
                  { value: 'ORDINARIA_NOMINA', label: 'Ordinaria Nómina' },
                  { value: 'VOLUNTARIA_EXTRAORDINARIA', label: 'Voluntaria Extraordinaria' },
                ]}
              />
              <VortexInput
                id={modalContribAmountId}
                label="Importe ($)"
                type="number"
                step="100"
                required
                value={contributionForm.contributionAmount}
                onChange={(val) => setContributionForm({ ...contributionForm, contributionAmount: Number(val) })}
              />
            </div>
            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                id={modalContribModuleId}
                label="Módulo de Retención"
                value={contributionForm.paymentModule}
                onChange={(val) => setContributionForm({ ...contributionForm, paymentModule: val })}
                options={[
                  { value: 'NOMINA', label: 'Nómina' },
                  { value: 'SPEI_BANCARIO', label: 'SPEI Bancario' },
                  { value: 'LIQUIDACION_VIAJE', label: 'Liquidación de Viaje' },
                ]}
              />
              <VortexInput
                id={modalContribPayrollFolioId}
                label="Periodo Nómina / Ref"
                type="text"
                placeholder="ej. NOM-2026-20"
                value={contributionForm.payrollReceiptFolio || ''}
                onChange={(val) => setContributionForm({ ...contributionForm, payrollReceiptFolio: val })}
              />
            </div>
            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowAddContributionModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={loading} disabled={loading}
              >
                Guardar Aportación
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
