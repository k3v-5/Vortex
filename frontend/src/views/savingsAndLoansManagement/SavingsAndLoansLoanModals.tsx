import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import {
  useVortexTheme,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
  VortexSpinner,
  VortexDataTable,
  type VortexDataTableColumn,
 useVortexI18n, } from '../../components/vortex';
import {
  LOAN_TYPE_OPTIONS,
  RESOLUTION_OPTIONS,
  PAYMENT_METHOD_OPTIONS,
  type ApplySavingsLoanRequest,
  type AuthorizeSavingsLoanRequest,
  type RegisterLoanPaymentRequest,
  type SavingsPeriodDto,
  type SavingsAndLoansPaymentDto,
} from './savingsAndLoansTypes';

interface SavingsAndLoansLoanModalsProps {
  periods: SavingsPeriodDto[];
  actionLoading: boolean;
  // Apply modal
  isLoanApplyModalOpen: boolean;
  setIsLoanApplyModalOpen: (open: boolean) => void;
  loanApplyForm: ApplySavingsLoanRequest;
  setLoanApplyForm: React.Dispatch<React.SetStateAction<ApplySavingsLoanRequest>>;
  onApplyLoan: (e: React.FormEvent) => void;
  // Auth modal
  isLoanAuthModalOpen: boolean;
  setIsLoanAuthModalOpen: (open: boolean) => void;
  loanAuthForm: AuthorizeSavingsLoanRequest;
  setLoanAuthForm: React.Dispatch<React.SetStateAction<AuthorizeSavingsLoanRequest>>;
  onAuthorizeLoan: (e: React.FormEvent) => void;
  // Payment modal
  isLoanPaymentModalOpen: boolean;
  setIsLoanPaymentModalOpen: (open: boolean) => void;
  loanPaymentForm: RegisterLoanPaymentRequest;
  setLoanPaymentForm: React.Dispatch<React.SetStateAction<RegisterLoanPaymentRequest>>;
  onRegisterLoanPayment: (e: React.FormEvent) => void;
  // Payment History modal
  isPaymentHistoryModalOpen: boolean;
  setIsPaymentHistoryModalOpen: (open: boolean) => void;
  loanPayments: SavingsAndLoansPaymentDto[];
  paymentColumns: VortexDataTableColumn<SavingsAndLoansPaymentDto>[];
}

export const SavingsAndLoansLoanModals: React.FC<SavingsAndLoansLoanModalsProps> = ({
  periods,
  actionLoading,
  isLoanApplyModalOpen,
  setIsLoanApplyModalOpen,
  loanApplyForm,
  setLoanApplyForm,
  onApplyLoan,
  isLoanAuthModalOpen,
  setIsLoanAuthModalOpen,
  loanAuthForm,
  setLoanAuthForm,
  onAuthorizeLoan,
  isLoanPaymentModalOpen,
  setIsLoanPaymentModalOpen,
  loanPaymentForm,
  setLoanPaymentForm,
  onRegisterLoanPayment,
  isPaymentHistoryModalOpen,
  setIsPaymentHistoryModalOpen,
  loanPayments,
  paymentColumns,
}) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && loanAuthForm.authorizedBy !== sessionAuthorizer) {
      setLoanAuthForm(prev => ({ ...prev, authorizedBy: sessionAuthorizer }));
    }
  }, [sessionAuthorizer, loanAuthForm.authorizedBy]);

  const { tokens } = useVortexTheme();

  return (
    <>
      {/* Modal Solicitar Préstamo */}
      <VortexModal
        isOpen={isLoanApplyModalOpen}
        onClose={() => setIsLoanApplyModalOpen(false)}
        title="Solicitud de Préstamo con Descuento Vía Nómina"
      >
        <form onSubmit={onApplyLoan} className="space-y-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Operador / Empleado Solicitante
            </label>
            <VortexInput
              required
              value={loanApplyForm.workerFullName}
              onChange={val => setLoanApplyForm(prev => ({ ...prev, workerFullName: String(val) }))}
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Monto Principal Solicitado ($)
              </label>
              <VortexInput
                type="number"
                required
                value={loanApplyForm.principalAmount}
                onChange={val => setLoanApplyForm(prev => ({ ...prev, principalAmount: Number(val) }))}
              />
            </div>
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Plazo (Quincenas a descontar)
              </label>
              <VortexInput
                type="number"
                required
                value={loanApplyForm.numberOfInstallments}
                onChange={val => setLoanApplyForm(prev => ({ ...prev, numberOfInstallments: Number(val) }))}
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Tipo de Préstamo
              </label>
              <VortexSelect
                value={loanApplyForm.loanType}
                options={LOAN_TYPE_OPTIONS}
                onChange={val => setLoanApplyForm(prev => ({ ...prev, loanType: String(val) }))}
              />
            </div>
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Periodo de Ahorro
              </label>
              <VortexSelect
                value={String(loanApplyForm.savingsPeriodId)}
                options={periods.map(p => ({ value: String(p.id), label: p.periodCode }))}
                onChange={val => setLoanApplyForm(prev => ({ ...prev, savingsPeriodId: Number(val) }))}
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                ID Cuenta Trabajador
              </label>
              <VortexInput
                type="number"
                required
                value={loanApplyForm.accountId}
                onChange={val => setLoanApplyForm(prev => ({ ...prev, accountId: Number(val) }))}
              />
            </div>
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                
                {t('ID Trabajador')}
              </label>
              <VortexInput
                type="number"
                required
                value={loanApplyForm.workerId}
                onChange={val => setLoanApplyForm(prev => ({ ...prev, workerId: Number(val) }))}
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Motivo / Destino del Préstamo
            </label>
            <VortexTextarea
              rows={2}
              value={loanApplyForm.notes || ''}
              onChange={val => setLoanApplyForm(prev => ({ ...prev, notes: String(val) }))}
            />
          </div>

          <div className="flex justify-end gap-2 pt-4 border-t" style={{ borderColor: tokens.borderDefault }}>
            <VortexButton variant="secondary" onClick={() => setIsLoanApplyModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" disabled={actionLoading}>
              {actionLoading ? <VortexSpinner size="sm" /> : 'Solicitar Préstamo'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* Modal Dictaminar Préstamo */}
      <VortexModal
        isOpen={isLoanAuthModalOpen}
        onClose={() => setIsLoanAuthModalOpen(false)}
        title={t('Dictamen de Solicitud de Préstamo')}
      >
        <form onSubmit={onAuthorizeLoan} className="space-y-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Resolución Gerencial
            </label>
            <VortexSelect
              value={loanAuthForm.approve ? 'SI' : 'NO'}
              options={RESOLUTION_OPTIONS}
              onChange={val => setLoanAuthForm(prev => ({ ...prev, approve: val === 'SI' }))}
            />
          </div>

          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              
              {t('Autorizado Por')}
            </label>
            <VortexInput
              required
              readOnly
              disabled
              value={sessionAuthorizer}
            />
          </div>

          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Observaciones del Comité
            </label>
            <VortexTextarea
              rows={3}
              value={loanAuthForm.notes || ''}
              onChange={val => setLoanAuthForm(prev => ({ ...prev, notes: String(val) }))}
            />
          </div>

          <div className="flex justify-end gap-2 pt-4 border-t" style={{ borderColor: tokens.borderDefault }}>
            <VortexButton variant="secondary" onClick={() => setIsLoanAuthModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" disabled={actionLoading}>
              {actionLoading ? <VortexSpinner size="sm" /> : 'Aplicar Dictamen'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* Modal Registrar Abono */}
      <VortexModal
        isOpen={isLoanPaymentModalOpen}
        onClose={() => setIsLoanPaymentModalOpen(false)}
        title="Registrar Abono a Préstamo"
      >
        <form onSubmit={onRegisterLoanPayment} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Monto del Abono ($)
              </label>
              <VortexInput
                type="number"
                step={0.01}
                required
                value={loanPaymentForm.amountPaid}
                onChange={val => setLoanPaymentForm(prev => ({ ...prev, amountPaid: Number(val) }))}
              />
            </div>
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                
                {t('Método de Pago')}
              </label>
              <VortexSelect
                value={loanPaymentForm.paymentMethod}
                options={PAYMENT_METHOD_OPTIONS}
                onChange={val => setLoanPaymentForm(prev => ({ ...prev, paymentMethod: String(val) }))}
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Periodo de Nómina / Folio Referencia
            </label>
            <VortexInput
              value={loanPaymentForm.payrollPeriodCode || ''}
              onChange={val => setLoanPaymentForm(prev => ({ ...prev, payrollPeriodCode: String(val) }))}
            />
          </div>

          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              
              {t('Notas')}
            </label>
            <VortexTextarea
              rows={2}
              value={loanPaymentForm.notes || ''}
              onChange={val => setLoanPaymentForm(prev => ({ ...prev, notes: String(val) }))}
            />
          </div>

          <div className="flex justify-end gap-2 pt-4 border-t" style={{ borderColor: tokens.borderDefault }}>
            <VortexButton variant="secondary" onClick={() => setIsLoanPaymentModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" disabled={actionLoading}>
              {actionLoading ? <VortexSpinner size="sm" /> : 'Registrar Abono'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* Modal Historial de Amortizaciones */}
      <VortexModal
        isOpen={isPaymentHistoryModalOpen}
        onClose={() => setIsPaymentHistoryModalOpen(false)}
        title={t('Historial de Amortizaciones y Pagos')}
      >
        <div className="space-y-4">
          <VortexDataTable
            data={loanPayments}
            columns={paymentColumns}
            emptyMessage="Sin amortizaciones registradas"
          />

          <div className="flex justify-end pt-2">
            <VortexButton variant="secondary" onClick={() => setIsPaymentHistoryModalOpen(false)}>
              
              {t('Cerrar')}
            </VortexButton>
          </div>
        </div>
      </VortexModal>
    </>
  );
};
