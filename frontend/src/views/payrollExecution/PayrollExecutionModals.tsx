import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexDataTable,
  VortexInput,
  VortexSelect,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import {
  usePayrollExecutionOperations,
  formatPayrollCurrency,
} from './usePayrollExecutionOperations';
import { ShieldCheck } from 'lucide-react';

interface PayrollExecutionModalsProps {
  ops: ReturnType<typeof usePayrollExecutionOperations>;
}

export const PayrollExecutionModals: React.FC<PayrollExecutionModalsProps> = ({ ops }) => {
  const { t } = useVortexI18n();
  const {
    selectedReceipt,
    setSelectedReceipt,
    showCalculateModal,
    setShowCalculateModal,
    calculatePayload,
    setCalculatePayload,
    periods,
    handleCalculateReceipt,
    showCreatePeriodModal,
    setShowCreatePeriodModal,
    periodPayload,
    setPeriodPayload,
    handleCreatePeriod,
    showCreateLoanModal,
    setShowCreateLoanModal,
    loanPayload,
    setLoanPayload,
    handleCreateLoan,
  } = ops;

  return (
    <>
      {selectedReceipt && (
        <VortexModal
          isOpen={true}
          onClose={() => setSelectedReceipt(null)}
          title={<>Desglose de Recibo de Nómina: {selectedReceipt.folio}</>}
          subtitle={<>{t('Colaborador:')} {selectedReceipt.employeeName} ({selectedReceipt.employeeNumber})</>}
          maxWidthClass="max-w-2xl"
        >
          <div className="grid grid-cols-3 gap-2 bg-[var(--vtx-bgElevated)] p-3 rounded-lg text-xs">
            <div><span className="font-semibold">{t('RFC:')}</span> {selectedReceipt.rfc}</div>
            <div><span className="font-semibold">CURP:</span> {selectedReceipt.curp}</div>
            <div><span className="font-semibold">NSS:</span> {selectedReceipt.nss}</div>
            <div><span className="font-semibold">Puesto:</span> {selectedReceipt.jobTitle}</div>
            <div><span className="font-semibold">Días Laborados:</span> {selectedReceipt.daysWorked}</div>
            <div><span className="font-semibold">Sueldo Diario:</span> {formatPayrollCurrency(selectedReceipt.dailySalary)}</div>
          </div>

          <div className="space-y-2">
            <h4 className="text-xs font-bold uppercase text-[var(--vtx-textSecondary)]">Percepciones y Deducciones</h4>
            <VortexDataTable
              data={selectedReceipt.items}
              keyExtractor={(i) => i.id}
              emptyText="No se encontraron percepciones o deducciones."
              columns={[
                {
                  key: 'itemType',
                  header: 'Tipo',
                  render: (i: any) => (
                    <span
                      className={`px-1.5 py-0.5 rounded text-[10px] font-bold ${
                        i.itemType === 'PERCEPCION' ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]' : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
                      }`}
                    >
                      {i.itemType}
                    </span>
                  ),
                },
                {
                  key: 'satCode',
                  header: 'SAT',
                  render: (i: any) => <span className="font-mono">{i.satCode}</span>,
                },
                {
                  key: 'description',
                  header: 'Concepto',
                  render: (i: any) => i.description,
                },
                {
                  key: 'amount',
                  header: 'Importe',
                  align: 'right' as const,
                  render: (i: any) => (
                    <span
                      className={`font-semibold ${
                        i.itemType === 'PERCEPCION' ? 'text-[var(--vtx-semanticOkText)]' : 'text-[var(--vtx-semanticCritText)]'
                      }`}
                    >
                      {formatPayrollCurrency(i.amount)}
                    </span>
                  ),
                },
              ]}
            />
          </div>

          <div className="border-t pt-3 flex justify-between text-sm font-bold bg-[var(--vtx-bgElevated)] p-3 rounded-lg">
            <div>Total Percepciones: <span className="text-[var(--vtx-semanticOkText)]">{formatPayrollCurrency(selectedReceipt.totalPerceptions)}</span></div>
            <div>Total Deducciones: <span className="text-[var(--vtx-semanticCritText)]">{formatPayrollCurrency(selectedReceipt.totalDeductions)}</span></div>
            <div>Neto a Pagar: <span className="text-[var(--vtx-semanticCryoText)]">{formatPayrollCurrency(selectedReceipt.netPay)}</span></div>
          </div>

          {selectedReceipt.stamp && (
            <div className="bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] p-3 rounded-lg text-xs space-y-1">
              <div className="font-bold text-[var(--vtx-semanticOkText)] flex items-center gap-1">
                <ShieldCheck className="w-4 h-4" /> Comprobante Fiscal Digital SAT (CFDI 4.0)
              </div>
              <div><span className="font-semibold">Folio Fiscal (UUID):</span> <span className="font-mono">{selectedReceipt.stamp.uuid}</span></div>
              <div><span className="font-semibold">Fecha de Certificación:</span> {new Date(selectedReceipt.stamp.stampedAtUtc).toLocaleString('es-MX')}</div>
              <div><span className="font-semibold">No. Certificado SAT:</span> <span className="font-mono">{selectedReceipt.stamp.satCertificateNumber}</span></div>
            </div>
          )}
        </VortexModal>
      )}

      {showCalculateModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCalculateModal(false)}
          title={<>{t('Calcular Recibo de Nómina')}</>}
          maxWidthClass="max-w-md"
        >
          <div className="space-y-3 text-sm">
            <VortexSelect
              label="Periodo de Nómina"
              value={calculatePayload.payrollPeriodId.toString()}
              onChange={(val) => setCalculatePayload((prev) => ({ ...prev, payrollPeriodId: Number(val) }))}
              options={periods.map((p) => ({
                value: p.id.toString(),
                label: `${p.code} (${p.periodType} • ${p.status})`,
              }))}
            />

            <VortexInput
              label="ID del Colaborador / Operador"
              type="number"
              value={calculatePayload.employeeId}
              onChange={(val) => setCalculatePayload((prev) => ({ ...prev, employeeId: Number(val) }))}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Días Laborados"
                type="number"
                step="0.5"
                value={calculatePayload.daysWorked}
                onChange={(val) => setCalculatePayload((prev) => ({ ...prev, daysWorked: Number(val) }))}
              />
              <VortexInput
                label="Kilómetros Recorridos"
                type="number"
                value={calculatePayload.kilometersTraveled}
                onChange={(val) => setCalculatePayload((prev) => ({ ...prev, kilometersTraveled: Number(val) }))}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Viajes / Cruces"
                type="number"
                value={calculatePayload.completedTrips}
                onChange={(val) => setCalculatePayload((prev) => ({ ...prev, completedTrips: Number(val) }))}
              />
              <VortexInput
                label="Cuota Préstamo ($)"
                type="number"
                value={calculatePayload.requestedLoanDeduction}
                onChange={(val) => setCalculatePayload((prev) => ({ ...prev, requestedLoanDeduction: Number(val) }))}
              />
            </div>

            <div className="pt-1">
              <VortexCheckbox
                label="Aprobó 100% de Inspecciones de Seguridad Vial (Aplica Bono)"
                checked={calculatePayload.safetyInspectionPassed}
                onChange={(checked) => setCalculatePayload((prev) => ({ ...prev, safetyInspectionPassed: checked }))}
              />
            </div>
          </div>

          <div className="flex justify-end gap-2 pt-3 border-t">
            <VortexButton variant="secondary" onClick={() => setShowCalculateModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" onClick={handleCalculateReceipt}>Ejecutar Cálculo</VortexButton>
          </div>
        </VortexModal>
      )}

      {showCreatePeriodModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreatePeriodModal(false)}
          title={<>Aperturar Periodo de Nómina</>}
          maxWidthClass="max-w-md"
        >
          <div className="space-y-3 text-sm">
            <VortexInput
              label="Código del Periodo"
              type="text"
              value={periodPayload.code}
              onChange={(val) => setPeriodPayload((prev) => ({ ...prev, code: val }))}
              placeholder="ej. SEM-2026-43"
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label="Tipo de Periodo"
                value={periodPayload.periodType}
                onChange={(val) => setPeriodPayload((prev) => ({ ...prev, periodType: val }))}
                options={[
                  { value: 'SEMANAL', label: 'SEMANAL' },
                  { value: 'QUINCENAL', label: 'QUINCENAL' },
                  { value: 'MENSUAL', label: 'MENSUAL' },
                  { value: 'EXTRAORDINARIO', label: 'EXTRAORDINARIO' },
                ]}
              />
              <VortexInput
                label="No. Periodo"
                type="number"
                value={periodPayload.periodNumber}
                onChange={(val) => setPeriodPayload((prev) => ({ ...prev, periodNumber: Number(val) }))}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Fecha Inicio')}
                type="date"
                value={periodPayload.startDate}
                onChange={(val) => setPeriodPayload((prev) => ({ ...prev, startDate: val }))}
              />
              <VortexInput
                label={t('Fecha Fin')}
                type="date"
                value={periodPayload.endDate}
                onChange={(val) => setPeriodPayload((prev) => ({ ...prev, endDate: val }))}
              />
            </div>

            <VortexInput
              label="Fecha Programada de Pago"
              type="date"
              value={periodPayload.paymentDate}
              onChange={(val) => setPeriodPayload((prev) => ({ ...prev, paymentDate: val }))}
            />
          </div>

          <div className="flex justify-end gap-2 pt-3 border-t">
            <VortexButton variant="secondary" onClick={() => setShowCreatePeriodModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" onClick={handleCreatePeriod}>Aperturar</VortexButton>
          </div>
        </VortexModal>
      )}

      {showCreateLoanModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateLoanModal(false)}
          title={<>Registrar Préstamo / Fondo de Ahorro</>}
          maxWidthClass="max-w-md"
        >
          <div className="space-y-3 text-sm">
            <VortexInput
              label="Nombre del Colaborador"
              type="text"
              value={loanPayload.employeeName}
              onChange={(val) => setLoanPayload((prev) => ({ ...prev, employeeName: val }))}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('No. Empleado')}
                type="text"
                value={loanPayload.employeeNumber}
                onChange={(val) => setLoanPayload((prev) => ({ ...prev, employeeNumber: val }))}
              />
              <VortexSelect
                label="Tipo de Crédito"
                value={loanPayload.loanType}
                onChange={(val) => setLoanPayload((prev) => ({ ...prev, loanType: val }))}
                options={[
                  { value: 'PERSONAL', label: 'PERSONAL' },
                  { value: 'CAJA_AHORRO', label: 'CAJA_AHORRO' },
                  { value: 'ANTICIPO', label: 'ANTICIPO' },
                  { value: 'HERRAMIENTAS', label: 'HERRAMIENTAS' },
                ]}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Monto Principal ($)"
                type="number"
                value={loanPayload.principalAmount}
                onChange={(val) => setLoanPayload((prev) => ({ ...prev, principalAmount: Number(val) }))}
              />
              <VortexInput
                label="Plazo (Cuotas)"
                type="number"
                value={loanPayload.totalInstallments}
                onChange={(val) => setLoanPayload((prev) => ({ ...prev, totalInstallments: Number(val) }))}
              />
            </div>

            <div className="bg-[var(--vtx-semanticCryoBg)] p-2.5 rounded-lg text-xs text-[var(--vtx-semanticCryoText)] font-medium">
              Descuento estimado por nómina:{' '}
              <span className="font-bold">
                {formatPayrollCurrency(
                  loanPayload.totalInstallments > 0
                    ? loanPayload.principalAmount / loanPayload.totalInstallments
                    : 0
                )}
              </span>
            </div>
          </div>

          <div className="flex justify-end gap-2 pt-3 border-t">
            <VortexButton variant="secondary" onClick={() => setShowCreateLoanModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" onClick={handleCreateLoan}>Registrar Préstamo</VortexButton>
          </div>
        </VortexModal>
      )}
    </>
  );
};
