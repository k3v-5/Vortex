import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { ShieldCheck } from 'lucide-react';
import {
  CreateSavingsContributionRequest,
  CreateSavingsPeriodCycleRequest,
  EnrollAllEmployeesToSavingsCycleRequest,
  RequestSavingsLoanApplication,
  SavingsLoanApplicationDto,
  TripartiteApproveLoanRequest,
  RecordLoanPaymentRequest,
} from './employeeSavingsAndCafeteriaTypes';

interface EmployeeSavingsModalsProps {
  showContributionModal: boolean;
  setShowContributionModal: (show: boolean) => void;
  contributionForm: CreateSavingsContributionRequest;
  setContributionForm: React.Dispatch<React.SetStateAction<CreateSavingsContributionRequest>>;
  handleCreateContribution: (e: React.FormEvent) => Promise<void>;

  showCycleModal: boolean;
  setShowCycleModal: (show: boolean) => void;
  cycleForm: CreateSavingsPeriodCycleRequest;
  setCycleForm: React.Dispatch<React.SetStateAction<CreateSavingsPeriodCycleRequest>>;
  handleCreateCycle: (e: React.FormEvent) => Promise<void>;

  showEnrollAllModal: boolean;
  setShowEnrollAllModal: (show: boolean) => void;
  enrollForm: EnrollAllEmployeesToSavingsCycleRequest;
  setEnrollForm: React.Dispatch<React.SetStateAction<EnrollAllEmployeesToSavingsCycleRequest>>;
  handleEnrollAll: (e: React.FormEvent) => Promise<void>;

  showLoanModal: boolean;
  setShowLoanModal: (show: boolean) => void;
  loanForm: RequestSavingsLoanApplication;
  setLoanForm: React.Dispatch<React.SetStateAction<RequestSavingsLoanApplication>>;
  handleRequestLoan: (e: React.FormEvent) => Promise<void>;

  showApproveLoanModal: boolean;
  setShowApproveLoanModal: (show: boolean) => void;
  selectedLoan: SavingsLoanApplicationDto | null;
  approveLoanForm: TripartiteApproveLoanRequest;
  setApproveLoanForm: React.Dispatch<React.SetStateAction<TripartiteApproveLoanRequest>>;
  handleApproveLoan: (e: React.FormEvent) => Promise<void>;

  showPaymentModal: boolean;
  setShowPaymentModal: (show: boolean) => void;
  paymentForm: RecordLoanPaymentRequest;
  setPaymentForm: React.Dispatch<React.SetStateAction<RecordLoanPaymentRequest>>;
  handleRecordPayment: (e: React.FormEvent) => Promise<void>;
}

export const EmployeeSavingsModals: React.FC<EmployeeSavingsModalsProps> = ({
  showContributionModal,
  setShowContributionModal,
  contributionForm,
  setContributionForm,
  handleCreateContribution,
  showCycleModal,
  setShowCycleModal,
  cycleForm,
  setCycleForm,
  handleCreateCycle,
  showEnrollAllModal,
  setShowEnrollAllModal,
  enrollForm,
  setEnrollForm,
  handleEnrollAll,
  showLoanModal,
  setShowLoanModal,
  loanForm,
  setLoanForm,
  handleRequestLoan,
  showApproveLoanModal,
  setShowApproveLoanModal,
  selectedLoan,
  approveLoanForm,
  setApproveLoanForm,
  handleApproveLoan,
  showPaymentModal,
  setShowPaymentModal,
  paymentForm,
  setPaymentForm,
  handleRecordPayment,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showContributionModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowContributionModal(false)}
          title={t('Captura de Aportación de Caja de Ahorro')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateContribution} className="space-y-4 text-sm">
            <VortexInput
              label="Monto de Aportación Solicitado"
              type="number"
              value={contributionForm.requestedAmount}
              onChange={(val) => setContributionForm({ ...contributionForm, requestedAmount: parseFloat(val) || 0 })}
              required
            />
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Salario Mensual"
                type="number"
                value={contributionForm.monthlySalary}
                onChange={(val) => setContributionForm({ ...contributionForm, monthlySalary: parseFloat(val) || 0 })}
                required
              />
              <VortexInput
                label="UMA Diaria Vigente"
                type="number"
                step="0.01"
                value={contributionForm.umaDailyValue}
                onChange={(val) => setContributionForm({ ...contributionForm, umaDailyValue: parseFloat(val) || 0 })}
                required
              />
            </div>
            <VortexSelect
              label="Tipo de Aportación"
              value={contributionForm.contributionType}
              onChange={(val) => setContributionForm({ ...contributionForm, contributionType: val })}
              options={[
                { value: 'ORDINARIA_NOMINA', label: 'Ordinaria Nómina' },
                { value: 'VOLUNTARIA_EXTRAORDINARIA', label: 'Voluntaria Extraordinaria' },
                { value: 'APORTACION_LIQUIDACION', label: 'Aportación de Liquidación de Viaje' },
              ]}
            />
            <div className="flex justify-end space-x-3 pt-4">
              <VortexButton variant="secondary" onClick={() => setShowContributionModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary">
                Guardar Aportación
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCycleModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCycleModal(false)}
          title={t('Apertura de Ciclo Anual de Caja de Ahorro')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateCycle} className="space-y-4 text-sm">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Código de Ciclo"
                type="text"
                value={cycleForm.cycleCode}
                onChange={(val) => setCycleForm({ ...cycleForm, cycleCode: val })}
                required
              />
              <VortexInput
                label="Tasa Anual Préstamo %"
                type="number"
                step="0.1"
                value={cycleForm.annualLoanInterestRatePercentage}
                onChange={(val) => setCycleForm({ ...cycleForm, annualLoanInterestRatePercentage: parseFloat(val) || 0 })}
                required
              />
            </div>
            <VortexInput
              label={t('Nombre Descriptivo')}
              type="text"
              value={cycleForm.cycleName}
              onChange={(val) => setCycleForm({ ...cycleForm, cycleName: val })}
              required
            />
            <div className="flex justify-end space-x-3 pt-4">
              <VortexButton variant="secondary" onClick={() => setShowCycleModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary">
                Registrar Periodo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showEnrollAllModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowEnrollAllModal(false)}
          title={t('Afiliación Masiva de Trabajadores')}
          maxWidthClass="max-w-lg"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mb-4">Integra automáticamente a todos los empleados activos de la empresa al fondo de ahorro.</p>
          <form onSubmit={handleEnrollAll} className="space-y-4 text-sm">
            <VortexSelect
              label="Tipo de Deducción"
              value={enrollForm.savingsDeductionType}
              onChange={(val) => setEnrollForm({ ...enrollForm, savingsDeductionType: val })}
              options={[
                { value: 'PORCENTAJE_SUELDO', label: 'Porcentaje de Sueldo (%)' },
                { value: 'MONTO_FIJO', label: 'Cuota Fija ($)' },
              ]}
            />
            <VortexInput
              label="Valor por Defecto"
              type="number"
              value={enrollForm.savingsDeductionType === 'PORCENTAJE_SUELDO' ? enrollForm.defaultSavingsPercentage : enrollForm.defaultFixedAmount}
              onChange={(val) => {
                const numVal = parseFloat(val) || 0;
                if (enrollForm.savingsDeductionType === 'PORCENTAJE_SUELDO') {
                  setEnrollForm({ ...enrollForm, defaultSavingsPercentage: numVal });
                } else {
                  setEnrollForm({ ...enrollForm, defaultFixedAmount: numVal });
                }
              }}
              required
            />
            <div className="flex justify-end space-x-3 pt-4">
              <VortexButton variant="secondary" onClick={() => setShowEnrollAllModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary">
                Ejecutar Afiliación Masiva
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showLoanModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowLoanModal(false)}
          title="Solicitud de Préstamo Institucional"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleRequestLoan} className="space-y-4 text-sm">
            <VortexInput
              label="Monto Solicitado ($)"
              type="number"
              value={loanForm.principalAmount}
              onChange={(val) => setLoanForm({ ...loanForm, principalAmount: parseFloat(val) || 0 })}
              required
            />
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Cuotas / Parcialidades"
                type="number"
                value={loanForm.termInstallmentsCount}
                onChange={(val) => setLoanForm({ ...loanForm, termInstallmentsCount: parseInt(val) || 1 })}
                required
              />
              <VortexSelect
                label="Periodicidad"
                value={loanForm.deductionPeriodicity}
                onChange={(val) => setLoanForm({ ...loanForm, deductionPeriodicity: val })}
                options={[
                  { value: 'QUINCENAL', label: 'Quincenal' },
                  { value: 'SEMANAL', label: 'Semanal' },
                  { value: 'MENSUAL', label: 'Mensual' },
                ]}
              />
            </div>
            <div className="flex justify-end space-x-3 pt-4">
              <VortexButton variant="secondary" onClick={() => setShowLoanModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary">
                Enviar Solicitud
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showApproveLoanModal && selectedLoan && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowApproveLoanModal(false)}
          title={t('Firma y Dictamen del Comité de Caja')}
          maxWidthClass="max-w-lg"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mb-4">Préstamo {selectedLoan.loanFolio} por ${selectedLoan.requestedPrincipalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</p>
          <form onSubmit={handleApproveLoan} className="space-y-4 text-sm">
            <VortexSelect
              label="Rol de Autorización"
              value={approveLoanForm.approverRole}
              onChange={(val) => setApproveLoanForm({ ...approveLoanForm, approverRole: val })}
              options={[
                { value: 'PRESIDENTE', label: 'Presidente del Comité' },
                { value: 'TESORERO', label: 'Tesorero del Comité' },
                { value: 'COMISARIO', label: 'Comisario de Vigilancia' },
              ]}
            />
            <VortexInput
              label="Clave de Seguridad HMAC"
              type="password"
              value={approveLoanForm.secretKey}
              onChange={(val) => setApproveLoanForm({ ...approveLoanForm, secretKey: val })}
              required
            />
            <div className="flex justify-end space-x-3 pt-4">
              <VortexButton variant="secondary" onClick={() => setShowApproveLoanModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary" icon={ShieldCheck}>
                Firmar Préstamo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showPaymentModal && selectedLoan && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowPaymentModal(false)}
          title="Registro de Abono / Pago de Préstamo"
          maxWidthClass="max-w-lg"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mb-4">Préstamo {selectedLoan.loanFolio} | Saldo: ${selectedLoan.outstandingBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</p>
          <form onSubmit={handleRecordPayment} className="space-y-4 text-sm">
            <VortexInput
              label="Monto del Abono ($)"
              type="number"
              value={paymentForm.paymentAmount}
              onChange={(val) => setPaymentForm({ ...paymentForm, paymentAmount: parseFloat(val) || 0 })}
              required
            />
            <VortexSelect
              label="Canal de Pago"
              value={paymentForm.paymentSource}
              onChange={(val) => setPaymentForm({ ...paymentForm, paymentSource: val })}
              options={[
                { value: 'DESCUENTO_NOMINA', label: 'Descuento Vía Nómina' },
                { value: 'DEPOSITO_SPEI', label: 'Depósito Bancario SPEI' },
                { value: 'EFECTIVO', label: 'Efectivo en Caja' },
              ]}
            />
            <div className="flex justify-end space-x-3 pt-4">
              <VortexButton variant="secondary" onClick={() => setShowPaymentModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary">
                Aplicar Abono
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
