import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import {
  CreateAccountingAnnualBudgetDto,
  CreateOrUpdatePeriodBalanceDto,
  CreateEmployerContributionMappingDto
} from '../../types/modular-engine';

interface AccountingBudgetRecordModalsProps {
  showBudgetModal: boolean;
  setShowBudgetModal: (show: boolean) => void;
  budgetForm: CreateAccountingAnnualBudgetDto;
  setBudgetForm: React.Dispatch<React.SetStateAction<CreateAccountingAnnualBudgetDto>>;
  handleCreateBudget: (e: React.FormEvent) => Promise<void>;

  showPeriodModal: boolean;
  setShowPeriodModal: (show: boolean) => void;
  periodForm: CreateOrUpdatePeriodBalanceDto;
  setPeriodForm: React.Dispatch<React.SetStateAction<CreateOrUpdatePeriodBalanceDto>>;
  handleUpsertPeriod: (e: React.FormEvent) => Promise<void>;

  showMappingModal: boolean;
  setShowMappingModal: (show: boolean) => void;
  mappingForm: CreateEmployerContributionMappingDto;
  setMappingForm: React.Dispatch<React.SetStateAction<CreateEmployerContributionMappingDto>>;
  handleCreateMapping: (e: React.FormEvent) => Promise<void>;
}

export const AccountingBudgetRecordModals: React.FC<AccountingBudgetRecordModalsProps> = ({
  showBudgetModal,
  setShowBudgetModal,
  budgetForm,
  setBudgetForm,
  handleCreateBudget,
  showPeriodModal,
  setShowPeriodModal,
  periodForm,
  setPeriodForm,
  handleUpsertPeriod,
  showMappingModal,
  setShowMappingModal,
  mappingForm,
  setMappingForm,
  handleCreateMapping,
}) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && periodForm.authorizedBySupervisor !== sessionAuthorizer) {
      setPeriodForm({ ...periodForm, authorizedBySupervisor: sessionAuthorizer });
    }
  }, [sessionAuthorizer, periodForm.authorizedBySupervisor]);

  return (
    <>
      {showBudgetModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowBudgetModal(false)}
          title={t('Asignar Presupuesto Anual')}
          maxWidthClass="max-w-md"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mb-4">Registro de partida presupuestal y cuota mensual</p>

          <form onSubmit={handleCreateBudget} className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-2">
              <VortexInput
                label="Ejercicio Fiscal*"
                type="number"
                required
                value={String(budgetForm.fiscalYear)}
                onChange={(val) => setBudgetForm({ ...budgetForm, fiscalYear: Number(val) || 2026 })}
              />
              <VortexInput
                label="Centro de Costos*"
                required
                value={budgetForm.costCenterCode}
                onChange={(val) => setBudgetForm({ ...budgetForm, costCenterCode: val.toUpperCase() })}
              />
            </div>

            <VortexInput
              label="Cuenta Contable (Código)*"
              required
              placeholder="501-01-001"
              value={budgetForm.accountCode}
              onChange={(val) => setBudgetForm({ ...budgetForm, accountCode: val })}
            />

            <VortexInput
              label="Nombre de la Cuenta*"
              required
              placeholder={t('Combustibles y Lubricantes')}
              value={budgetForm.accountName}
              onChange={(val) => setBudgetForm({ ...budgetForm, accountName: val })}
            />

            <div className="grid grid-cols-2 gap-2">
              <VortexInput
                label="Presupuesto Mensual ($)*"
                type="number"
                required
                value={String(budgetForm.monthlyBaseBudget)}
                onChange={(val) => setBudgetForm({ ...budgetForm, monthlyBaseBudget: Number(val) || 0 })}
              />
              <VortexInput
                label="Ejercido YTD ($)"
                type="number"
                value={String(budgetForm.executedAmountYtd)}
                onChange={(val) => setBudgetForm({ ...budgetForm, executedAmountYtd: Number(val) || 0 })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowBudgetModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Guardar Presupuesto
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showPeriodModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowPeriodModal(false)}
          title={t('Actualizar Saldo y Candado de Periodo')}
          maxWidthClass="max-w-md"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mb-4">Cierre contable preventivo o definitivo</p>

          <form onSubmit={handleUpsertPeriod} className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-2">
              <VortexInput
                label="Ejercicio*"
                type="number"
                required
                value={String(periodForm.fiscalYear)}
                onChange={(val) => setPeriodForm({ ...periodForm, fiscalYear: Number(val) || 2026 })}
              />
              <VortexInput
                label="Mes (1-12)*"
                type="number"
                required
                min={1}
                max={13}
                value={String(periodForm.fiscalMonth)}
                onChange={(val) => setPeriodForm({ ...periodForm, fiscalMonth: Number(val) || 1 })}
              />
            </div>

            <VortexInput
              label="Cuenta Contable*"
              required
              value={periodForm.accountCode}
              onChange={(val) => setPeriodForm({ ...periodForm, accountCode: val })}
            />

            <VortexSelect
              label="Estatus Candado*"
              value={periodForm.periodLockStatus}
              onChange={(val) => setPeriodForm({ ...periodForm, periodLockStatus: val })}
              options={[
                { value: 'ABIERTO', label: 'ABIERTO (Captura permitida)' },
                { value: 'CIERRE_PREVENTIVO', label: 'CIERRE PREVENTIVO (Solo ajustes contraloría)' },
                { value: 'CERRADO_DEFINITIVO', label: 'CERRADO DEFINITIVO (Candado total)' },
              ]}
            />

            {periodForm.periodLockStatus === 'CERRADO_DEFINITIVO' && (
              <VortexInput
                label="Supervisor Autorizador*"
                required
                readOnly
                disabled
                value={sessionAuthorizer}
              />
            )}

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowPeriodModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Guardar Periodo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showMappingModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowMappingModal(false)}
          title={t('Mapeo de Aportación Patronal')}
          maxWidthClass="max-w-md"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mb-4">Configurar cuentas contables para IMSS, INFONAVIT o ISN</p>

          <form onSubmit={handleCreateMapping} className="space-y-3 text-xs">
            <VortexInput
              label="Código Nómina*"
              required
              placeholder="APORT-IMSS-PAT"
              value={mappingForm.payrollConceptCode}
              onChange={(val) => setMappingForm({ ...mappingForm, payrollConceptCode: val.toUpperCase() })}
            />

            <VortexInput
              label="Nombre de la Aportación*"
              required
              placeholder={t('Cuota Patronal IMSS')}
              value={mappingForm.contributionName}
              onChange={(val) => setMappingForm({ ...mappingForm, contributionName: val })}
            />

            <div className="grid grid-cols-2 gap-2">
              <VortexInput
                label="Cuenta Cargo*"
                required
                placeholder="502-01-010"
                value={mappingForm.debitAccountCode}
                onChange={(val) => setMappingForm({ ...mappingForm, debitAccountCode: val })}
              />
              <VortexInput
                label="Cuenta Abono*"
                required
                placeholder="211-03-001"
                value={mappingForm.creditAccountCode}
                onChange={(val) => setMappingForm({ ...mappingForm, creditAccountCode: val })}
              />
            </div>

            <VortexInput
              label="Tasa Porcentual (%)*"
              type="number"
              step="0.01"
              required
              value={String(mappingForm.contributionRatePercentage)}
              onChange={(val) => setMappingForm({ ...mappingForm, contributionRatePercentage: Number(val) || 0 })}
            />

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowMappingModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Guardar Mapeo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
