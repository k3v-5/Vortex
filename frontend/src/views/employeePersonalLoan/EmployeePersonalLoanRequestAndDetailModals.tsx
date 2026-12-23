import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import {
  EmployeePersonalLoanDto,
  LoanAgreementTypeDto,
  PersonalLoanInstallmentDto,
  SimulatedLoanScheduleResultDto,
  CreatePersonalLoanRequestDto,
} from './employeePersonalLoanTypes';
import { Calculator, ShieldCheck, X } from 'lucide-react';
import { getInstallmentColumns, ColumnActions } from './employeePersonalLoanColumns';

interface RequestAndDetailModalsProps {
  showNewLoanModal: boolean;
  setShowNewLoanModal: (val: boolean) => void;
  newLoanForm: CreatePersonalLoanRequestDto;
  setNewLoanForm: React.Dispatch<React.SetStateAction<CreatePersonalLoanRequestDto>>;
  agreements: LoanAgreementTypeDto[];
  handleSimulate: () => void;
  simulationResult: SimulatedLoanScheduleResultDto | null;
  handleCreateLoan: (e: React.FormEvent) => void;

  showDetailModal: boolean;
  setShowDetailModal: (val: boolean) => void;
  selectedLoan: EmployeePersonalLoanDto | null;
  selectedInstallments: PersonalLoanInstallmentDto[];
  columnActions: ColumnActions;

  selectedInstallmentId: number | null;
  setSelectedInstallmentId: (val: number | null) => void;
  paymentAmount: number;
  setPaymentAmount: (val: number) => void;
  payrollFolio: string;
  setPayrollFolio: (val: string) => void;
  handleRecordPayment: (id: number) => void;
}

export const EmployeePersonalLoanRequestAndDetailModals: React.FC<RequestAndDetailModalsProps> = ({
  showNewLoanModal,
  setShowNewLoanModal,
  newLoanForm,
  setNewLoanForm,
  agreements,
  handleSimulate,
  simulationResult,
  handleCreateLoan,
  showDetailModal,
  setShowDetailModal,
  selectedLoan,
  selectedInstallments,
  columnActions,
  selectedInstallmentId,
  setSelectedInstallmentId,
  paymentAmount,
  setPaymentAmount,
  payrollFolio,
  setPayrollFolio,
  handleRecordPayment,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showNewLoanModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowNewLoanModal(false)}
          title="Nueva Solicitud de Préstamo & Pagaré"
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={handleCreateLoan} className="space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Nombre del Colaborador"
                required
                value={newLoanForm.employeeFullName}
                onChange={(val) => setNewLoanForm({ ...newLoanForm, employeeFullName: val })}
              />
              <VortexInput
                label="Puesto Operativo"
                required
                value={newLoanForm.employeePosition}
                onChange={(val) => setNewLoanForm({ ...newLoanForm, employeePosition: val })}
              />
              <VortexInput
                label={t('Salario Diario ($)')}
                type="number"
                step="0.01"
                required
                value={newLoanForm.employeeDailySalary}
                onChange={(val) => setNewLoanForm({ ...newLoanForm, employeeDailySalary: Number(val) })}
              />
              <VortexSelect
                label="Tipo de Convenio"
                value={newLoanForm.loanAgreementTypeId}
                onChange={(val) => setNewLoanForm({ ...newLoanForm, loanAgreementTypeId: Number(val) })}
                options={agreements.map((a) => ({
                  value: a.id,
                  label: `${a.conceptName} (${a.defaultAnnualInterestRatePercentage}% anual, máx $${a.maxAmount})`,
                }))}
              />
              <VortexInput
                label="Capital Solicitado ($)"
                type="number"
                step="100"
                required
                value={newLoanForm.principalAmount}
                onChange={(val) => setNewLoanForm({ ...newLoanForm, principalAmount: Number(val) })}
              />
              <VortexInput
                label="Número de Quincenas / Cuotas"
                type="number"
                min={1}
                max={104}
                required
                value={newLoanForm.totalInstallments}
                onChange={(val) => setNewLoanForm({ ...newLoanForm, totalInstallments: Number(val) })}
              />
            </div>

            <VortexInput
              label="Destino / Justificación del Préstamo"
              placeholder={t('Ej. Apoyo escolar, reparación de vivienda, gastos familiares...')}
              value={newLoanForm.purposeNotes || ''}
              onChange={(val) => setNewLoanForm({ ...newLoanForm, purposeNotes: val })}
            />

            <div className="flex justify-end">
              <VortexButton
                variant="secondary"
                size="xs"
                icon={Calculator}
                onClick={handleSimulate}
              >
                Simular Corrida Financiera
              </VortexButton>
            </div>

            {simulationResult && (
              <div className="p-3.5 bg-[var(--vtx-semanticCryoBg)] border border-[var(--vtx-semanticCryoBorder)] rounded-xl space-y-2 text-xs">
                <div className="flex justify-between items-center font-bold text-[var(--vtx-textPrimary)]">
                  <span>Corrida Financiera Simulada</span>
                  <span className="text-sm text-[var(--vtx-semanticCryoText)]">
                    Cuota Periódica: ${simulationResult.installmentAmount.toFixed(2)}
                  </span>
                </div>
                <div className="grid grid-cols-3 gap-2 text-[var(--vtx-textSecondary)]">
                  <div>Capital: ${simulationResult.principalAmount.toFixed(2)}</div>
                  <div>Interés Total: ${simulationResult.totalInterestAmount.toFixed(2)}</div>
                  <div>Total a Pagar: ${simulationResult.totalAmountPayable.toFixed(2)}</div>
                </div>

                <div
                  className={`p-2 rounded text-[11px] font-semibold flex items-center gap-1.5 ${
                    simulationResult.isWithinDebtCapacity
                      ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
                      : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]'
                  }`}
                >
                  <ShieldCheck className="w-4 h-4 shrink-0" />
                  <span>
                    {simulationResult.isWithinDebtCapacity
                      ? `Apegado a LFT Art. 110: Cuota dentro del límite de capacidad (${simulationResult.employeeDebtCapacityPercentage}% neto).`
                      : `Atención: La cuota periódica excede la deducción recomendada ($${simulationResult.maxAllowedPeriodicDeduction.toFixed(2)}).`}
                  </span>
                </div>
              </div>
            )}

            <div className="flex justify-end gap-2 border-t border-[var(--vtx-borderStrong)] pt-3">
              <VortexButton
                variant="secondary"
                onClick={() => setShowNewLoanModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Confirmar y Emitir Pagaré
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showDetailModal && selectedLoan && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowDetailModal(false)}
          title={`Tabla de Amortización y Pagaré (${selectedLoan.promissoryNoteNumber})`}
          maxWidthClass="max-w-3xl"
        >
          <div className="grid grid-cols-2 sm:grid-cols-4 gap-2 text-xs bg-[var(--vtx-bgElevated)] p-3 rounded-xl border border-[var(--vtx-borderStrong)] mb-3">
            <div>
              <span className="text-[var(--vtx-textMuted)] block text-[10px]">{t('Colaborador:')}</span>
              <span className="font-bold text-[var(--vtx-textPrimary)]">{selectedLoan.employeeFullName}</span>
            </div>
            <div>
              <span className="text-[var(--vtx-textMuted)] block text-[10px]">Capital:</span>
              <span className="font-bold text-[var(--vtx-textPrimary)]">${selectedLoan.principalAmount.toLocaleString('es-MX')}</span>
            </div>
            <div>
              <span className="text-[var(--vtx-textMuted)] block text-[10px]">Amortizado:</span>
              <span className="font-bold text-[var(--vtx-semanticOkText)]">${selectedLoan.totalAmountRepaid.toLocaleString('es-MX')}</span>
            </div>
            <div>
              <span className="text-[var(--vtx-textMuted)] block text-[10px]">Saldo Insoluto:</span>
              <span className="font-bold text-[var(--vtx-semanticCritText)]">${selectedLoan.outstandingBalance.toLocaleString('es-MX')}</span>
            </div>
          </div>

          {selectedLoan.promissoryNoteSignedHash && (
            <div className="p-2.5 bg-[var(--vtx-bgElevated)] rounded-lg text-[10px] font-mono text-[var(--vtx-textSecondary)] break-all border border-[var(--vtx-borderStrong)] flex items-center gap-2 mb-3">
              <ShieldCheck className="w-4 h-4 text-[var(--vtx-semanticOkText)] shrink-0" />
              <span>Hash Digital Control Pagaré: {selectedLoan.promissoryNoteSignedHash}</span>
            </div>
          )}

          <VortexDataTable
            data={selectedInstallments}
            columns={getInstallmentColumns(columnActions)}
            emptyMessage="No hay cuotas registradas para este préstamo."
          />

          {selectedInstallmentId && (
            <div className="p-3 bg-[var(--vtx-semanticCryoBg)] border border-[var(--vtx-semanticCryoBorder)] rounded-xl space-y-2 text-xs mt-4">
              <div className="flex justify-between items-center font-bold text-[var(--vtx-textPrimary)]">
                <span>Registrar Abono en Cuota #{selectedInstallmentId}</span>
                <VortexButton variant="ghost" size="xs" icon={X} onClick={() => setSelectedInstallmentId(null)}>✕</VortexButton>
              </div>
              <div className="grid grid-cols-2 gap-2">
                <VortexInput
                  label="Monto Abono ($)"
                  type="number"
                  step="0.01"
                  value={paymentAmount}
                  onChange={(val) => setPaymentAmount(Number(val))}
                />
                <VortexInput
                  label="Folio Recibo Nómina"
                  placeholder="NOM-2026-Q..."
                  value={payrollFolio}
                  onChange={setPayrollFolio}
                />
              </div>
              <div className="flex justify-end pt-1">
                <VortexButton
                  variant="success"
                  size="xs"
                  onClick={() => handleRecordPayment(selectedInstallmentId)}
                >
                  Confirmar Abono
                </VortexButton>
              </div>
            </div>
          )}
        </VortexModal>
      )}
    </>
  );
};
