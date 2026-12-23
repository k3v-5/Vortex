import React, { useId } from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  SavingsFundCycleDto,
  CreateSavingsFundCycleDto,
  EnrollEmployeeSavingsAccountDto,
} from './employeeSavingsFundTypes';

interface CycleModalsProps {
  loading: boolean;
  cycles: SavingsFundCycleDto[];
  showCreateCycleModal: boolean;
  setShowCreateCycleModal: (show: boolean) => void;
  cycleForm: CreateSavingsFundCycleDto;
  setCycleForm: React.Dispatch<React.SetStateAction<CreateSavingsFundCycleDto>>;
  handleCreateCycle: (e: React.FormEvent) => Promise<void>;
  showEnrollAccountModal: boolean;
  setShowEnrollAccountModal: (show: boolean) => void;
  accountForm: EnrollEmployeeSavingsAccountDto;
  setAccountForm: React.Dispatch<React.SetStateAction<EnrollEmployeeSavingsAccountDto>>;
  handleEnrollAccount: (e: React.FormEvent) => Promise<void>;
}

export const EmployeeSavingsFundCycleModals: React.FC<CycleModalsProps> = ({
  loading,
  cycles,
  showCreateCycleModal,
  setShowCreateCycleModal,
  cycleForm,
  setCycleForm,
  handleCreateCycle,
  showEnrollAccountModal,
  setShowEnrollAccountModal,
  accountForm,
  setAccountForm,
  handleEnrollAccount,
}) => {
  const { t } = useVortexI18n();
  const modalCycleCodeId = useId();
  const modalCycleNameId = useId();
  const modalStartDateId = useId();
  const modalEndDateId = useId();
  const modalSettlementDateId = useId();
  const modalMaxSavingsId = useId();
  const modalInterestRateId = useId();

  const modalAccountEmployeeId = useId();
  const modalAccountEmployeeNameId = useId();
  const modalAccountRfcId = useId();
  const modalAccountPositionId = useId();
  const modalAccountCycleId = useId();
  const modalAccountDeductionTypeId = useId();
  const modalAccountScheduledAmountId = useId();

  return (
    <>
      {showCreateCycleModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateCycleModal(false)}
          title={t('Aperturar Ciclo Anual de Caja de Ahorro')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateCycle} className="space-y-3">
            <VortexInput
              id={modalCycleCodeId}
              label="Código del Ciclo"
              type="text"
              required
              placeholder="ej. CYC-2027-NTE"
              value={cycleForm.cycleCode}
              onChange={(val) => setCycleForm({ ...cycleForm, cycleCode: val })}
            />
            <VortexInput
              id={modalCycleNameId}
              label={t('Nombre Descriptivo')}
              type="text"
              required
              placeholder="ej. Fondo y Caja de Ahorro 2027"
              value={cycleForm.cycleName}
              onChange={(val) => setCycleForm({ ...cycleForm, cycleName: val })}
            />
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                id={modalStartDateId}
                label={t('Fecha Inicio')}
                type="date"
                required
                value={cycleForm.startDateUtc}
                onChange={(val) => setCycleForm({ ...cycleForm, startDateUtc: val })}
              />
              <VortexInput
                id={modalEndDateId}
                label="Fecha Término"
                type="date"
                required
                value={cycleForm.endDateUtc}
                onChange={(val) => setCycleForm({ ...cycleForm, endDateUtc: val })}
              />
            </div>
            <VortexInput
              id={modalSettlementDateId}
              label="Fecha Liquidación / Finiquito"
              type="date"
              required
              value={cycleForm.settlementDateUtc}
              onChange={(val) => setCycleForm({ ...cycleForm, settlementDateUtc: val })}
            />
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                id={modalMaxSavingsId}
                label="Límite Mensual Ahorro ($)"
                type="number"
                step="500"
                required
                value={cycleForm.maxMonthlySavingsAmount}
                onChange={(val) => setCycleForm({ ...cycleForm, maxMonthlySavingsAmount: Number(val) })}
              />
              <VortexInput
                id={modalInterestRateId}
                label="Tasa Interés Préstamos (% Anual)"
                type="number"
                step="0.5"
                required
                value={cycleForm.annualLoanInterestRatePercentage}
                onChange={(val) => setCycleForm({ ...cycleForm, annualLoanInterestRatePercentage: Number(val) })}
              />
            </div>
            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreateCycleModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={loading} disabled={loading}
              >
                Guardar Ciclo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showEnrollAccountModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowEnrollAccountModal(false)}
          title={t('Inscribir Trabajador en Caja de Ahorro')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleEnrollAccount} className="space-y-3">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                id={modalAccountEmployeeId}
                label={t('ID Trabajador')}
                type="number"
                required
                value={accountForm.employeeId}
                onChange={(val) => setAccountForm({ ...accountForm, employeeId: Number(val) })}
              />
              <VortexSelect
                id={modalAccountCycleId}
                label="Ciclo de Ahorro"
                value={accountForm.savingsCycleId}
                onChange={(val) => setAccountForm({ ...accountForm, savingsCycleId: Number(val) })}
                options={cycles.map((c) => ({
                  value: c.id,
                  label: `${c.cycleCode} - ${c.cycleName}`,
                }))}
              />
            </div>
            <VortexInput
              id={modalAccountEmployeeNameId}
              label="Nombre Completo del Trabajador"
              type="text"
              required
              placeholder="ej. Juan Carlos Pérez Morales"
              value={accountForm.employeeFullName}
              onChange={(val) => setAccountForm({ ...accountForm, employeeFullName: val })}
            />
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                id={modalAccountRfcId}
                label={t('RFC')}
                type="text"
                required
                placeholder="PEMJ800101XYZ"
                value={accountForm.employeeRfc}
                onChange={(val) => setAccountForm({ ...accountForm, employeeRfc: val.toUpperCase() })}
              />
              <VortexSelect
                id={modalAccountPositionId}
                label={t('Puesto')}
                value={accountForm.employeePosition}
                onChange={(val) => setAccountForm({ ...accountForm, employeePosition: val })}
                options={[
                  { value: 'OPERADOR', label: 'OPERADOR' },
                  { value: 'MECANICO', label: 'MECANICO' },
                  { value: 'ADMINISTRATIVO', label: 'ADMINISTRATIVO' },
                  { value: 'SUPERVISOR', label: 'SUPERVISOR' },
                ]}
              />
            </div>
            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                id={modalAccountDeductionTypeId}
                label="Tipo de Retención"
                value={accountForm.savingsDeductionType}
                onChange={(val) => setAccountForm({ ...accountForm, savingsDeductionType: val })}
                options={[
                  { value: 'MONTO_FIJO', label: 'Monto Fijo Quincenal' },
                  { value: 'PORCENTAJE_SUELDO', label: '% del Sueldo' },
                ]}
              />
              <VortexInput
                id={modalAccountScheduledAmountId}
                label={accountForm.savingsDeductionType === 'MONTO_FIJO' ? 'Monto Cuota ($)' : 'Porcentaje (%)'}
                type="number"
                step="100"
                required
                value={accountForm.scheduledDeductionAmount}
                onChange={(val) => setAccountForm({ ...accountForm, scheduledDeductionAmount: Number(val) })}
              />
            </div>
            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowEnrollAccountModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={loading} disabled={loading}
              >
                Aperturar Cuenta
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
