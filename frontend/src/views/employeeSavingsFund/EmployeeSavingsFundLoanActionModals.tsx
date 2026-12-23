import React, { useId } from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  EmployeeSavingsAccountDto,
  SavingsFundCycleDto,
  SavingsLoanDto,
  RequestSavingsLoanDto,
  AuthorizeSavingsLoanDto,
} from './employeeSavingsFundTypes';

interface LoanActionModalsProps {
  loading: boolean;
  accounts: EmployeeSavingsAccountDto[];
  cycles: SavingsFundCycleDto[];
  selectedLoan: SavingsLoanDto | null;
  showRequestLoanModal: boolean;
  setShowRequestLoanModal: (show: boolean) => void;
  loanForm: RequestSavingsLoanDto;
  setLoanForm: React.Dispatch<React.SetStateAction<RequestSavingsLoanDto>>;
  handleRequestLoan: (e: React.FormEvent) => Promise<void>;
  showAuthorizeLoanModal: boolean;
  setShowAuthorizeLoanModal: (show: boolean) => void;
  authForm: AuthorizeSavingsLoanDto;
  setAuthForm: React.Dispatch<React.SetStateAction<AuthorizeSavingsLoanDto>>;
  handleAuthorizeLoan: (e: React.FormEvent) => Promise<void>;
}

export const EmployeeSavingsFundLoanActionModals: React.FC<LoanActionModalsProps> = ({
  loading,
  accounts,
  cycles,
  selectedLoan,
  showRequestLoanModal,
  setShowRequestLoanModal,
  loanForm,
  setLoanForm,
  handleRequestLoan,
  showAuthorizeLoanModal,
  setShowAuthorizeLoanModal,
  authForm,
  setAuthForm,
  handleAuthorizeLoan,
}) => {
  const { t } = useVortexI18n();
  const modalLoanAccountId = useId();
  const modalLoanPrincipalId = useId();
  const modalLoanInstallmentsId = useId();
  const modalLoanTypeId = useId();

  const modalAuthRole = useId();
  const modalAuthUserId = useId();
  const modalAuthDecision = useId();
  const modalAuthReason = useId();

  // Dynamic interest rate from current cycle or default 12%
  const currentCycle = cycles.length > 0 ? cycles[0] : null;
  const applicableRate = currentCycle?.annualLoanInterestRatePercentage ?? 12.0;
  const rateFactor = applicableRate / 100;
  const estimatedInstallment =
    loanForm.termInstallmentsCount > 0
      ? Math.round(
          (loanForm.principalAmount * (1 + rateFactor * (loanForm.termInstallmentsCount / 24)) /
            loanForm.termInstallmentsCount) *
            100
        ) / 100
      : 0;

  return (
    <>
      {showRequestLoanModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowRequestLoanModal(false)}
          title="Solicitud y Simulación de Préstamo"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleRequestLoan} className="space-y-3">
            <VortexSelect
              id={modalLoanAccountId}
              label="Cuenta de Ahorro / Trabajador"
              value={loanForm.savingsAccountId}
              onChange={(val) => {
                const accId = Number(val);
                const acc = accounts.find((a) => a.id === accId);
                if (acc) {
                  setLoanForm({
                    ...loanForm,
                    savingsAccountId: acc.id,
                    employeeId: acc.employeeId,
                    employeeFullName: acc.employeeFullName,
                  });
                }
              }}
              options={accounts.map((a) => ({
                value: a.id,
                label: `${a.accountNumber} - ${a.employeeFullName} (Ahorro: $${a.totalAccumulatedSavings.toLocaleString('es-MX')})`,
              }))}
            />
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                id={modalLoanPrincipalId}
                label="Monto Solicitado ($)"
                type="number"
                step="1000"
                required
                value={loanForm.principalAmount}
                onChange={(val) => setLoanForm({ ...loanForm, principalAmount: Number(val) })}
              />
              <VortexSelect
                id={modalLoanInstallmentsId}
                label="Plazo (Quincenas)"
                value={loanForm.termInstallmentsCount}
                onChange={(val) => setLoanForm({ ...loanForm, termInstallmentsCount: Number(val) })}
                options={[
                  { value: 12, label: '12 quincenas (6 meses)' },
                  { value: 18, label: '18 quincenas (9 meses)' },
                  { value: 24, label: '24 quincenas (12 meses)' },
                  { value: 36, label: '36 quincenas (18 meses)' },
                ]}
              />
            </div>
            <VortexSelect
              id={modalLoanTypeId}
              label="Tipo / Motivo de Préstamo"
              value={loanForm.loanType}
              onChange={(val) => setLoanForm({ ...loanForm, loanType: val })}
              options={[
                { value: 'ORDINARIO', label: 'ORDINARIO' },
                { value: 'EMERGENCIA_MEDICA', label: 'EMERGENCIA MEDICA' },
                { value: 'ESCOLAR', label: 'ESCOLAR' },
                { value: 'MEJORA_VIVIENDA', label: 'MEJORA VIVIENDA' },
              ]}
            />
            <div className="p-3 bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderStrong)] space-y-1 text-xs">
              <div className="font-semibold text-[var(--vtx-textSecondary)]">Simulación Preliminar:</div>
              <div className="flex justify-between text-[var(--vtx-textMuted)]">
                <span>Tasa anual aplicable:</span>
                <span className="text-[var(--vtx-semanticCryoText)] font-semibold">{applicableRate}% anual</span>
              </div>
              <div className="flex justify-between text-[var(--vtx-textMuted)]">
                <span>Estimado cuota quincenal:</span>
                <span className="font-bold text-[var(--vtx-semanticOkText)]">
                  ${estimatedInstallment.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </span>
              </div>
            </div>
            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowRequestLoanModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={loading} disabled={loading}
              >
                Enviar a Comité
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showAuthorizeLoanModal && selectedLoan && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAuthorizeLoanModal(false)}
          title={t('Dictamen de Comité de Caja')}
          maxWidthClass="max-w-md"
        >
          <div className="space-y-3">
            <div className="text-xs text-[var(--vtx-textMuted)]">
              Préstamo: <strong className="text-[var(--vtx-semanticOkText)]">{selectedLoan.loanFolio}</strong> por ${selectedLoan.principalAmount.toLocaleString('es-MX')} ({selectedLoan.employeeFullName})
            </div>
            <form onSubmit={handleAuthorizeLoan} className="space-y-3">
              <VortexSelect
                id={modalAuthRole}
                label="Miembro del Comité"
                value={authForm.committeeRole}
                onChange={(val) => setAuthForm({ ...authForm, committeeRole: val })}
                options={[
                  { value: 'PRESIDENTE', label: 'PRESIDENTE' },
                  { value: 'TESORERO', label: 'TESORERO' },
                  { value: 'COMISARIO', label: 'COMISARIO' },
                ]}
              />
              <VortexInput
                id={modalAuthUserId}
                label="ID Usuario Firmante"
                type="text"
                required
                value={authForm.approverUserId}
                onChange={(val) => setAuthForm({ ...authForm, approverUserId: val })}
              />
              <VortexSelect
                id={modalAuthDecision}
                label="Decisión"
                value={authForm.decision}
                onChange={(val) => setAuthForm({ ...authForm, decision: val })}
                options={[
                  { value: 'APROBADO', label: 'APROBADO' },
                  { value: 'RECHAZADO', label: 'RECHAZADO' },
                ]}
              />
              {authForm.decision === 'RECHAZADO' && (
                <VortexTextarea
                  id={modalAuthReason}
                  label="Motivo de Rechazo"
                  rows={2}
                  value={authForm.rejectionReason || ''}
                  onChange={(val) => setAuthForm({ ...authForm, rejectionReason: val })}
                />
              )}
              <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderStrong)]">
                <VortexButton
                  variant="secondary"
                  onClick={() => setShowAuthorizeLoanModal(false)}
                >
                  
                  {t('Cancelar')}
                </VortexButton>
                <VortexButton
                  type="submit"
                  variant="primary"
                  loading={loading} disabled={loading}
                >
                  Asentar Firma
                </VortexButton>
              </div>
            </form>
          </div>
        </VortexModal>
      )}
    </>
  );
};
