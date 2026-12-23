import React, { useId } from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  SavingsLoanDto,
  DisburseSavingsLoanDto,
  SavingsLoanPaymentDto,
  RecordSavingsLoanPaymentDto,
} from './employeeSavingsFundTypes';

interface DisbursementAndPaymentModalsProps {
  loading: boolean;
  selectedLoan: SavingsLoanDto | null;
  selectedLoanForPayments: SavingsLoanDto | null;
  loanPayments: SavingsLoanPaymentDto[];
  showDisburseLoanModal: boolean;
  setShowDisburseLoanModal: (show: boolean) => void;
  disburseForm: DisburseSavingsLoanDto;
  setDisburseForm: React.Dispatch<React.SetStateAction<DisburseSavingsLoanDto>>;
  handleDisburseLoan: (e: React.FormEvent) => Promise<void>;
  showRecordPaymentModal: boolean;
  setShowRecordPaymentModal: (show: boolean) => void;
  paymentForm: RecordSavingsLoanPaymentDto;
  setPaymentForm: React.Dispatch<React.SetStateAction<RecordSavingsLoanPaymentDto>>;
  handleRecordPayment: (e: React.FormEvent) => Promise<void>;
  showLoanPaymentsModal: boolean;
  setShowLoanPaymentsModal: (show: boolean) => void;
}

export const EmployeeSavingsFundDisbursementAndPaymentModals: React.FC<DisbursementAndPaymentModalsProps> = ({
  loading,
  selectedLoan,
  selectedLoanForPayments,
  loanPayments,
  showDisburseLoanModal,
  setShowDisburseLoanModal,
  disburseForm,
  setDisburseForm,
  handleDisburseLoan,
  showRecordPaymentModal,
  setShowRecordPaymentModal,
  paymentForm,
  setPaymentForm,
  handleRecordPayment,
  showLoanPaymentsModal,
  setShowLoanPaymentsModal,
}) => {
  const { t } = useVortexI18n();
  const modalDisburseMethod = useId();
  const modalDisburseFolio = useId();

  const modalPaymentPrincipal = useId();
  const modalPaymentInterest = useId();
  const modalPaymentSource = useId();
  const modalPaymentPayroll = useId();

  return (
    <>
      {showDisburseLoanModal && selectedLoan && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowDisburseLoanModal(false)}
          title={t('Dispersión de Fondos de Préstamo')}
          maxWidthClass="max-w-md"
        >
          <div className="space-y-3">
            <p className="text-xs text-[var(--vtx-textMuted)]">
              Autorización completa obtenida. Proceda con la transferencia bancaria o entrega de fondos.
            </p>
            <form onSubmit={handleDisburseLoan} className="space-y-3">
              <VortexSelect
                id={modalDisburseMethod}
                label={t('Método de Dispersión')}
                value={disburseForm.disbursementMethod}
                onChange={(val) => setDisburseForm({ ...disburseForm, disbursementMethod: val })}
                options={[
                  { value: 'SPEI_BANCARIO', label: 'SPEI Bancario' },
                  { value: 'CHEQUE', label: 'Cheque Nominativo' },
                ]}
              />
              <VortexInput
                id={modalDisburseFolio}
                label="Clave de Rastreo / Folio Cheque"
                type="text"
                required
                value={disburseForm.bankAccountOrFolio || ''}
                onChange={(val) => setDisburseForm({ ...disburseForm, bankAccountOrFolio: val })}
              />
              <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderStrong)]">
                <VortexButton
                  variant="secondary"
                  onClick={() => setShowDisburseLoanModal(false)}
                >
                  
                  {t('Cancelar')}
                </VortexButton>
                <VortexButton
                  type="submit"
                  variant="primary"
                  loading={loading} disabled={loading}
                >
                  
                  {t('Confirmar Dispersión')}
                </VortexButton>
              </div>
            </form>
          </div>
        </VortexModal>
      )}

      {showRecordPaymentModal && selectedLoan && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowRecordPaymentModal(false)}
          title={t('Amortización de Préstamo')}
          maxWidthClass="max-w-md"
        >
          <div className="space-y-3">
            <div className="text-xs text-[var(--vtx-textMuted)]">
              Préstamo {selectedLoan.loanFolio} | Saldo Insoluto: <strong className="text-[var(--vtx-semanticCritText)]">${selectedLoan.outstandingBalance.toLocaleString('es-MX')}</strong>
            </div>
            <form onSubmit={handleRecordPayment} className="space-y-3">
              <div className="grid grid-cols-2 gap-3">
                <VortexInput
                  id={modalPaymentPrincipal}
                  label="Capital ($)"
                  type="number"
                  step="50"
                  required
                  value={paymentForm.principalAmount}
                  onChange={(val) => setPaymentForm({ ...paymentForm, principalAmount: Number(val) })}
                />
                <VortexInput
                  id={modalPaymentInterest}
                  label="Interés ($)"
                  type="number"
                  step="10"
                  required
                  value={paymentForm.interestAmount}
                  onChange={(val) => setPaymentForm({ ...paymentForm, interestAmount: Number(val) })}
                />
              </div>
              <VortexSelect
                id={modalPaymentSource}
                label="Canal de Pago"
                value={paymentForm.paymentSource}
                onChange={(val) => setPaymentForm({ ...paymentForm, paymentSource: val })}
                options={[
                  { value: 'DESCUENTO_NOMINA', label: 'Descuento Quincenal Nómina' },
                  { value: 'DESCUENTO_LIQUIDACION', label: 'Descuento Liquidación de Viaje' },
                  { value: 'DEPOSITO_SPEI', label: 'Depósito Directo SPEI' },
                ]}
              />
              <VortexInput
                id={modalPaymentPayroll}
                label="Folio de Nómina / Depósito"
                type="text"
                value={paymentForm.payrollFolio || paymentForm.bankDepositReference || ''}
                onChange={(val) => setPaymentForm({ ...paymentForm, payrollFolio: val })}
              />
              <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderStrong)]">
                <VortexButton
                  variant="secondary"
                  onClick={() => setShowRecordPaymentModal(false)}
                >
                  
                  {t('Cancelar')}
                </VortexButton>
                <VortexButton
                  type="submit"
                  variant="primary"
                  loading={loading} disabled={loading}
                >
                  Registrar Abono
                </VortexButton>
              </div>
            </form>
          </div>
        </VortexModal>
      )}

      {showLoanPaymentsModal && selectedLoanForPayments && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowLoanPaymentsModal(false)}
          title={t('Historial de Amortizaciones')}
          subtitle={selectedLoanForPayments.loanFolio}
          maxWidthClass="max-w-2xl"
        >
          <div className="space-y-4">
            <div className="divide-y divide-[var(--vtx-borderDefault)] border border-[var(--vtx-borderStrong)] rounded-xl overflow-hidden bg-[var(--vtx-bgSurface)]">
              {loanPayments.map((p) => (
                <div key={p.id} className="p-3.5 flex items-center justify-between text-xs">
                  <div>
                    <div className="font-mono text-[var(--vtx-semanticOkText)] font-semibold">{p.paymentFolio}</div>
                    <div className="text-[var(--vtx-textMuted)]">{new Date(p.paymentDateUtc).toLocaleDateString('es-MX')} | {p.paymentSource}</div>
                  </div>
                  <div className="text-right">
                    <div className="text-sm font-bold text-[var(--vtx-textPrimary)]">${p.totalPaymentAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</div>
                    <div className="text-[var(--vtx-textMuted)]">Cap: ${p.principalAmount} | Int: ${p.interestAmount} | Saldo: ${p.balanceAfterPayment}</div>
                  </div>
                </div>
              ))}
              {loanPayments.length === 0 && (
                <div className="p-6 text-center text-[var(--vtx-textMuted)] text-xs">
                  No se han registrado amortizaciones para este préstamo.
                </div>
              )}
            </div>
            <div className="flex justify-end pt-2">
              <VortexButton
                variant="secondary"
                onClick={() => setShowLoanPaymentsModal(false)}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
