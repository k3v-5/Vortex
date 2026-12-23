import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexButton,
  VortexFileInput,
 useVortexI18n, } from '../../components/vortex';
import { usePayrollCompensationOperations } from './usePayrollCompensationOperations';

interface PayrollCompensationDeductionsAndFonacotModalsProps {
  ops: ReturnType<typeof usePayrollCompensationOperations>;
}

export const PayrollCompensationDeductionsAndFonacotModals: React.FC<PayrollCompensationDeductionsAndFonacotModalsProps> = ({ ops }) => {
  const { t } = useVortexI18n();
  const {
    showAlimonyModal,
    setShowAlimonyModal,
    alimonyForm,
    setAlimonyForm,
    handleCreateAlimony,
    showDeductionBalanceModal,
    setShowDeductionBalanceModal,
    selectedDeduction,
    deductionBalanceForm,
    setDeductionBalanceForm,
    handleUpdateDeductionBalance,
    showFonacotModal,
    setShowFonacotModal,
    fonacotBatchNumber,
    setFonacotBatchNumber,
    fonacotImportFile,
    setFonacotImportFile,
    fonacotImportError,
    setFonacotImportError,
    handleImportFonacot,
  } = ops;

  return (
    <>
      <VortexModal
        isOpen={showAlimonyModal}
        onClose={() => setShowAlimonyModal(false)}
        title="Registro de Pensión Alimenticia Judicial"
        maxWidthClass="max-w-4xl"
      >
        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4 text-xs">
          <div>
            <label className="block text-[var(--vtx-textSecondary)] mb-1">{t('Nombre Colaborador')}</label>
            <VortexInput
              value={alimonyForm.employeeName}
              onChange={(val) => setAlimonyForm({ ...alimonyForm, employeeName: val })}
            />
          </div>
          <div>
            <label className="block text-[var(--vtx-textSecondary)] mb-1">Clave de Empleado</label>
            <VortexInput
              value={alimonyForm.employeeNumber}
              onChange={(val) => setAlimonyForm({ ...alimonyForm, employeeNumber: val })}
            />
          </div>
          <div>
            <label className="block text-[var(--vtx-textSecondary)] mb-1">Juzgado Familiar</label>
            <VortexInput
              value={alimonyForm.judicialCourtNumber}
              onChange={(val) => setAlimonyForm({ ...alimonyForm, judicialCourtNumber: val })}
            />
          </div>
          <div>
            <label className="block text-[var(--vtx-textSecondary)] mb-1">Expediente Judicial</label>
            <VortexInput
              value={alimonyForm.courtCaseNumber}
              onChange={(val) => setAlimonyForm({ ...alimonyForm, courtCaseNumber: val })}
            />
          </div>
          <div>
            <label className="block text-[var(--vtx-textSecondary)] mb-1">Nombre Beneficiaria(o)</label>
            <VortexInput
              value={alimonyForm.beneficiaryName}
              onChange={(val) => setAlimonyForm({ ...alimonyForm, beneficiaryName: val })}
            />
          </div>
          <div>
            <label className="block text-[var(--vtx-textSecondary)] mb-1">Banco Dispersión</label>
            <VortexInput
              value={alimonyForm.beneficiaryBankName}
              onChange={(val) => setAlimonyForm({ ...alimonyForm, beneficiaryBankName: val })}
            />
          </div>
          <div>
            <label className="block text-[var(--vtx-textSecondary)] mb-1">{t('CLABE Interbancaria (18 dígitos)')}</label>
            <VortexInput
              maxLength={18}
              value={alimonyForm.beneficiaryClabe}
              onChange={(val) => setAlimonyForm({ ...alimonyForm, beneficiaryClabe: val })}
              className="font-mono"
            />
          </div>
          <div>
            <label className="block text-[var(--vtx-textSecondary)] mb-1">Porcentaje / Monto</label>
            <VortexInput
              type="number"
              value={alimonyForm.percentageOrAmount}
              onChange={(val) => setAlimonyForm({ ...alimonyForm, percentageOrAmount: parseFloat(val) || 0 })}
            />
          </div>
        </div>
        <div className="flex justify-end gap-2 pt-4">
          <VortexButton variant="secondary" onClick={() => setShowAlimonyModal(false)}>{t('Cancelar')}</VortexButton>
          <VortexButton variant="primary" onClick={handleCreateAlimony}>Registrar Retención</VortexButton>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={showDeductionBalanceModal}
        onClose={() => setShowDeductionBalanceModal(false)}
        title={`Ajustar Saldo: ${selectedDeduction?.deductionCode || ''}`}
        maxWidthClass="max-w-2xl"
      >
        <div className="space-y-4 text-xs">
          <div>
            <label className="block text-[var(--vtx-textSecondary)] mb-1">Nuevo Saldo Pendiente ($ MXN)</label>
            <VortexInput
              type="number"
              value={deductionBalanceForm.newBalance}
              onChange={(val) => setDeductionBalanceForm({ ...deductionBalanceForm, newBalance: parseFloat(val) || 0 })}
            />
          </div>
          <div>
            <label className="block text-[var(--vtx-textSecondary)] mb-1">Cuota por Período ($ MXN)</label>
            <VortexInput
              type="number"
              value={deductionBalanceForm.scheduledPeriodAmount}
              onChange={(val) => setDeductionBalanceForm({ ...deductionBalanceForm, scheduledPeriodAmount: parseFloat(val) || 0 })}
            />
          </div>
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" onClick={() => setShowDeductionBalanceModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" onClick={handleUpdateDeductionBalance}>Guardar Saldo</VortexButton>
          </div>
        </div>
      </VortexModal>

      {showFonacotModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowFonacotModal(false)}
          title={t('Importar Layout Oficial FONACOT')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleImportFonacot} className="space-y-4">
            <VortexInput
              label="Número de Lote"
              required
              value={fonacotBatchNumber}
              onChange={(val) => setFonacotBatchNumber(val)}
              placeholder={t('Lote oficial emitido por FONACOT')}
            />
            <VortexFileInput
              label="Archivo CSV"
              accept=".csv,text/csv"
              file={fonacotImportFile}
              onFileChange={(file) => {
                setFonacotImportFile(file);
                setFonacotImportError('');
              }}
              required
              hint="Columnas: creditNumber, fonacotWorkerId, rfc, employeeName, employeeId, monthlyRetentionFee, termMonths, installmentsPaid, totalDebt."
            />
            {fonacotImportError && <p className="text-xs text-[var(--vtx-semanticCritText)]">{fonacotImportError}</p>}
            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton type="button" variant="secondary" onClick={() => setShowFonacotModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary" disabled={!fonacotImportFile}>
                Importar
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
