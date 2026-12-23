import React from 'react';
import {
  useVortexTheme,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
  VortexSpinner,
 useVortexI18n, } from '../../components/vortex';
import {
  CONTRIBUTION_TYPE_OPTIONS,
  type CreateOrUpdateSavingsPeriodRequest,
  type EnrollWorkerSavingsRequest,
  type RegisterSavingsContributionRequest,
  type SavingsPeriodDto,
} from './savingsAndLoansTypes';

interface SavingsAndLoansAccountModalsProps {
  periods: SavingsPeriodDto[];
  actionLoading: boolean;
  // Period modal
  isPeriodModalOpen: boolean;
  setIsPeriodModalOpen: (open: boolean) => void;
  periodForm: CreateOrUpdateSavingsPeriodRequest;
  setPeriodForm: React.Dispatch<React.SetStateAction<CreateOrUpdateSavingsPeriodRequest>>;
  onSavePeriod: (e: React.FormEvent) => void;
  // Enroll modal
  isEnrollModalOpen: boolean;
  setIsEnrollModalOpen: (open: boolean) => void;
  enrollForm: EnrollWorkerSavingsRequest;
  setEnrollForm: React.Dispatch<React.SetStateAction<EnrollWorkerSavingsRequest>>;
  onEnrollWorker: (e: React.FormEvent) => void;
  // Contribution modal
  isContributionModalOpen: boolean;
  setIsContributionModalOpen: (open: boolean) => void;
  contributionForm: RegisterSavingsContributionRequest;
  setContributionForm: React.Dispatch<React.SetStateAction<RegisterSavingsContributionRequest>>;
  onRegisterContribution: (e: React.FormEvent) => void;
}

export const SavingsAndLoansAccountModals: React.FC<SavingsAndLoansAccountModalsProps> = ({
  periods,
  actionLoading,
  isPeriodModalOpen,
  setIsPeriodModalOpen,
  periodForm,
  setPeriodForm,
  onSavePeriod,
  isEnrollModalOpen,
  setIsEnrollModalOpen,
  enrollForm,
  setEnrollForm,
  onEnrollWorker,
  isContributionModalOpen,
  setIsContributionModalOpen,
  contributionForm,
  setContributionForm,
  onRegisterContribution,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <>
      {/* Modal Crear Periodo */}
      <VortexModal
        isOpen={isPeriodModalOpen}
        onClose={() => setIsPeriodModalOpen(false)}
        title={t('Crear Periodo del Fondo y Caja de Ahorro')}
      >
        <form onSubmit={onSavePeriod} className="space-y-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Código de Periodo
            </label>
            <VortexInput
              required
              value={periodForm.periodCode}
              onChange={val => setPeriodForm(prev => ({ ...prev, periodCode: String(val) }))}
            />
          </div>

          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Descripción Operativa
            </label>
            <VortexInput
              required
              value={periodForm.description}
              onChange={val => setPeriodForm(prev => ({ ...prev, description: String(val) }))}
            />
          </div>

          <div className="grid grid-cols-3 gap-3">
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                
                {t('Fecha Inicio')}
              </label>
              <VortexInput
                type="date"
                required
                value={periodForm.startDate}
                onChange={val => setPeriodForm(prev => ({ ...prev, startDate: String(val) }))}
              />
            </div>
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Fecha Cierre
              </label>
              <VortexInput
                type="date"
                required
                value={periodForm.endDate}
                onChange={val => setPeriodForm(prev => ({ ...prev, endDate: String(val) }))}
              />
            </div>
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Fecha Liquidación
              </label>
              <VortexInput
                type="date"
                required
                value={periodForm.settlementDate}
                onChange={val => setPeriodForm(prev => ({ ...prev, settlementDate: String(val) }))}
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Tope Mensual Ahorro (MXN)
              </label>
              <VortexInput
                type="number"
                required
                value={periodForm.maxMonthlySavingsAmount}
                onChange={val => setPeriodForm(prev => ({ ...prev, maxMonthlySavingsAmount: Number(val) }))}
              />
            </div>
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Tasa Anual Rendimiento (%)
              </label>
              <VortexInput
                type="number"
                step="0.01"
                required
                value={periodForm.annualInterestRate}
                onChange={val => setPeriodForm(prev => ({ ...prev, annualInterestRate: Number(val) }))}
              />
            </div>
          </div>

          <div className="flex justify-end gap-2 pt-4 border-t" style={{ borderColor: tokens.borderDefault }}>
            <VortexButton variant="secondary" onClick={() => setIsPeriodModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" disabled={actionLoading}>
              {actionLoading ? <VortexSpinner size="sm" /> : 'Guardar Periodo'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* Modal Inscribir Trabajador */}
      <VortexModal
        isOpen={isEnrollModalOpen}
        onClose={() => setIsEnrollModalOpen(false)}
        title={t('Inscripción de Trabajador a Caja de Ahorro')}
      >
        <form onSubmit={onEnrollWorker} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Número de Nómina / Expediente
              </label>
              <VortexInput
                required
                value={enrollForm.workerNumber}
                onChange={val => setEnrollForm(prev => ({ ...prev, workerNumber: String(val) }))}
              />
            </div>
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                
                {t('ID Trabajador')}
              </label>
              <VortexInput
                type="number"
                required
                value={enrollForm.workerId}
                onChange={val => setEnrollForm(prev => ({ ...prev, workerId: Number(val) }))}
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Nombre Completo del Trabajador
            </label>
            <VortexInput
              required
              value={enrollForm.workerFullName}
              onChange={val => setEnrollForm(prev => ({ ...prev, workerFullName: String(val) }))}
            />
          </div>

          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Periodo del Fondo
            </label>
            <VortexSelect
              value={String(enrollForm.savingsPeriodId)}
              options={periods.map(p => ({ value: String(p.id), label: `${p.periodCode} - ${p.description}` }))}
              onChange={val => setEnrollForm(prev => ({ ...prev, savingsPeriodId: Number(val) }))}
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Aportación Quincenal (MXN)
              </label>
              <VortexInput
                type="number"
                required
                value={enrollForm.biweeklyContributionAmount}
                onChange={val => setEnrollForm(prev => ({ ...prev, biweeklyContributionAmount: Number(val) }))}
              />
            </div>
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Salario Base Mensual (MXN)
              </label>
              <VortexInput
                type="number"
                required
                value={enrollForm.workerSalary}
                onChange={val => setEnrollForm(prev => ({ ...prev, workerSalary: Number(val) }))}
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Beneficiario Designado
              </label>
              <VortexInput
                required
                value={enrollForm.beneficiaryName || ''}
                onChange={val => setEnrollForm(prev => ({ ...prev, beneficiaryName: String(val) }))}
              />
            </div>
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Parentesco
              </label>
              <VortexInput
                required
                value={enrollForm.beneficiaryRelationship || ''}
                onChange={val => setEnrollForm(prev => ({ ...prev, beneficiaryRelationship: String(val) }))}
              />
            </div>
          </div>

          <div className="flex justify-end gap-2 pt-4 border-t" style={{ borderColor: tokens.borderDefault }}>
            <VortexButton variant="secondary" onClick={() => setIsEnrollModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" disabled={actionLoading}>
              {actionLoading ? <VortexSpinner size="sm" /> : 'Inscribir Trabajador'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* Modal Registrar Aportación */}
      <VortexModal
        isOpen={isContributionModalOpen}
        onClose={() => setIsContributionModalOpen(false)}
        title="Registrar Aportación al Fondo"
      >
        <form onSubmit={onRegisterContribution} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                ID Cuenta Trabajador
              </label>
              <VortexInput
                type="number"
                required
                value={contributionForm.accountId}
                onChange={val => setContributionForm(prev => ({ ...prev, accountId: Number(val) }))}
              />
            </div>
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                
                {t('ID Trabajador')}
              </label>
              <VortexInput
                type="number"
                required
                value={contributionForm.workerId}
                onChange={val => setContributionForm(prev => ({ ...prev, workerId: Number(val) }))}
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Tipo de Aportación
              </label>
              <VortexSelect
                value={contributionForm.contributionType}
                options={CONTRIBUTION_TYPE_OPTIONS}
                onChange={val => setContributionForm(prev => ({ ...prev, contributionType: String(val) }))}
              />
            </div>
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Monto Aportación (MXN)
              </label>
              <VortexInput
                type="number"
                required
                value={contributionForm.amount}
                onChange={val => setContributionForm(prev => ({ ...prev, amount: Number(val) }))}
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Fecha de Aportación
              </label>
              <VortexInput
                type="date"
                required
                value={contributionForm.contributionDate}
                onChange={val => setContributionForm(prev => ({ ...prev, contributionDate: String(val) }))}
              />
            </div>
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Periodo de Nómina
              </label>
              <VortexInput
                required
                value={contributionForm.payrollPeriodCode || ''}
                onChange={val => setContributionForm(prev => ({ ...prev, payrollPeriodCode: String(val) }))}
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              
              {t('Notas / Observaciones')}
            </label>
            <VortexTextarea
              rows={2}
              value={contributionForm.notes || ''}
              onChange={val => setContributionForm(prev => ({ ...prev, notes: String(val) }))}
            />
          </div>

          <div className="flex justify-end gap-2 pt-4 border-t" style={{ borderColor: tokens.borderDefault }}>
            <VortexButton variant="secondary" onClick={() => setIsContributionModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" disabled={actionLoading}>
              {actionLoading ? <VortexSpinner size="sm" /> : 'Registrar Aportación'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
