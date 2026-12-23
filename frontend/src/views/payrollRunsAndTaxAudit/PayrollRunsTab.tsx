import React from 'react';
import {
  VortexButton,
  VortexBlockShell,
  VortexStatusBadge,
  VortexEmptyState,
  VortexSpinner,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import {
  PayrollRunHeaderDto,
  PayrollRunReceiptDto,
  CalculatePayrollRunPayload,
  AuthorizePayrollRunPayload,
  DispersePayrollRunPayload,
} from '../../types/modular-engine';
import { getReceiptsColumns } from './payrollRunsColumns';
import {
  Sliders,
  CheckCircle2,
  Send,
} from 'lucide-react';

export interface PayrollRunsTabProps {
  payrollRuns: PayrollRunHeaderDto[];
  selectedRun: PayrollRunHeaderDto | null;
  setSelectedRun: (run: PayrollRunHeaderDto | null) => void;
  loadReceipts: (runId: number) => void;
  setShowCreateRunModal: (show: boolean) => void;
  setShowCalculateRunModal: (show: boolean) => void;
  setCalcRunForm: React.Dispatch<React.SetStateAction<CalculatePayrollRunPayload>>;
  setShowAuthorizeRunModal: (show: boolean) => void;
  setAuthRunForm: React.Dispatch<React.SetStateAction<AuthorizePayrollRunPayload>>;
  setShowDisperseRunModal: (show: boolean) => void;
  setDisperseRunForm: React.Dispatch<React.SetStateAction<DispersePayrollRunPayload>>;
  loadingReceipts: boolean;
  receipts: PayrollRunReceiptDto[];
  handleStampReceipt: (receiptId: number) => void;
  userName?: string;
}

export const PayrollRunsTab: React.FC<PayrollRunsTabProps> = ({
  payrollRuns,
  selectedRun,
  setSelectedRun,
  loadReceipts,
  setShowCreateRunModal,
  setShowCalculateRunModal,
  setCalcRunForm,
  setShowAuthorizeRunModal,
  setAuthRunForm,
  setShowDisperseRunModal,
  setDisperseRunForm,
  loadingReceipts,
  receipts,
  handleStampReceipt,
  userName = '',
}) => {
  const { t } = useVortexI18n();
  const receiptColumns = getReceiptsColumns(handleStampReceipt);

  return (
    <div className="grid grid-cols-1 gap-6 lg:grid-cols-3">
      <div className="lg:col-span-1">
        <VortexBlockShell businessRulesKey="payroll" title={t('Corridas de Nómina')} subtitle="Seleccione un periodo para ver recibos">
          <div className="divide-y divide-[var(--vtx-borderDefault)]">
            {payrollRuns.length === 0 ? (
              <VortexEmptyState
                title="Sin corridas registradas"
                description="Genere una corrida ordinaria o extraordinaria para comenzar."
                actionLabel="Crear Corrida"
                onAction={() => setShowCreateRunModal(true)}
              />
            ) : (
              payrollRuns.map((run) => (
                <div
                  key={run.id}
                  onClick={() => {
                    setSelectedRun(run);
                    loadReceipts(run.id);
                  }}
                  className={`cursor-pointer p-4 transition-colors hover:bg-[var(--vtx-bgElevated)] ${
                    selectedRun?.id === run.id ? 'bg-[var(--vtx-bgSubtle)]' : ''
                  }`}
                >
                  <div className="flex items-center justify-between">
                    <span className="font-semibold text-[var(--vtx-textPrimary)]">{run.folio}</span>
                    <VortexStatusBadge
                      status={
                        run.status === 'Dispersado'
                          ? 'OK'
                          : run.status === 'Autorizado' || run.status === 'Timbrado'
                          ? 'AUTORIZADO'
                          : run.status === 'Calculado'
                          ? 'SLA_WARN'
                          : 'INFO'
                      }
                      labelOverride={run.status}
                    />
                  </div>
                  <div className="mt-1 text-sm font-medium text-[var(--vtx-textPrimary)]">
                    {run.description}
                  </div>
                  <div className="mt-2 flex items-center justify-between text-xs text-[var(--vtx-textSecondary)]">
                    <span>
                      {run.startDate} &mdash; {run.endDate}
                    </span>
                    <span className="font-bold text-[var(--vtx-textPrimary)]">
                      ${run.totalNetPayable.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                    </span>
                  </div>
                  <div className="mt-2 flex items-center justify-between text-xs text-[var(--vtx-textMuted)]">
                    <span>{run.totalEmployees} colaboradores</span>
                    <span>ISN: ${run.totalStatePayrollTax.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
                  </div>
                </div>
              ))
            )}
          </div>
        </VortexBlockShell>
      </div>

      <div className="lg:col-span-2 space-y-6">
        {selectedRun ? (
          <>
            <VortexBlockShell
              title={`Detalle de Corrida: ${selectedRun.folio}`}
              subtitle={`${selectedRun.description} | Periodo ${selectedRun.periodNumber}-${selectedRun.fiscalYear}`}
              headerExtra={
                <div className="flex flex-wrap gap-2">
                  {selectedRun.status === 'Borrador' && (
                    <VortexButton
                      variant="secondary"
                      size="sm"
                      onClick={() => {
                        setCalcRunForm({ runHeaderId: selectedRun.id, stateCode: 'NL', umaValue: 108.57 });
                        setShowCalculateRunModal(true);
                      }}
                      icon={Sliders}
                    >
                      Calcular
                    </VortexButton>
                  )}
                  {selectedRun.status === 'Calculado' && (
                    <VortexButton
                      variant="primary"
                      size="sm"
                      onClick={() => {
                        setAuthRunForm({
                          runHeaderId: selectedRun.id,
                          authorizedBy: userName,
                          authorizationNotes: '',
                        });
                        setShowAuthorizeRunModal(true);
                      }}
                      icon={CheckCircle2}
                    >
                      
                      {t('Autorizar')}
                    </VortexButton>
                  )}
                  {selectedRun.status === 'Autorizado' && (
                    <VortexButton
                      variant="primary"
                      size="sm"
                      onClick={() => {
                        setDisperseRunForm({
                          runHeaderId: selectedRun.id,
                          bankingDispersalReference: '',
                        });
                        setShowDisperseRunModal(true);
                      }}
                      icon={Send}
                    >
                      
                      {t('Dispersar SPEI')}
                    </VortexButton>
                  )}
                </div>
              }
            >
              <div className="grid grid-cols-2 gap-4 rounded-lg bg-[var(--vtx-bgSubtle)] p-4 sm:grid-cols-4">
                <div>
                  <div className="text-xs text-[var(--vtx-textSecondary)]">Total Percepciones</div>
                  <div className="text-base font-bold text-[var(--vtx-textPrimary)]">
                    ${selectedRun.totalGrossSalary.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                  </div>
                </div>
                <div>
                  <div className="text-xs text-[var(--vtx-textSecondary)]">Retenciones ISR/IMSS</div>
                  <div className="text-base font-bold text-[var(--vtx-semanticWarnText)]">
                    ${(selectedRun.totalIsrWithheld + selectedRun.totalImssWorkerWithheld).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                  </div>
                </div>
                <div>
                  <div className="text-xs text-[var(--vtx-textSecondary)]">{t('Neto a Pagar')}</div>
                  <div className="text-base font-bold text-[var(--vtx-semanticOkText)]">
                    ${selectedRun.totalNetPayable.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                  </div>
                </div>
                <div>
                  <div className="text-xs text-[var(--vtx-textSecondary)]">Dispersión Bancaria</div>
                  <div className="text-xs font-semibold text-[var(--vtx-textPrimary)] truncate">
                    {selectedRun.bankingDispersalReference || 'Pendiente'}
                  </div>
                </div>
              </div>
            </VortexBlockShell>

            <VortexBlockShell
              title={t('Lista de Raya y Recibos Individuales')}
              subtitle={`${receipts.length} recibos procesados`}
            >
              {loadingReceipts ? (
                <div className="flex h-40 items-center justify-center">
                  <VortexSpinner />
                </div>
              ) : (
                <VortexDataTable<PayrollRunReceiptDto>
                  data={receipts}
                  rowKey="id"
                  emptyText="Sin recibos generados. Ejecute el cálculo de la corrida para desglosar sueldos y retenciones."
                  columns={receiptColumns}
                />
              )}
            </VortexBlockShell>
          </>
        ) : (
          <VortexEmptyState
            title="Seleccione una corrida"
            description="Haga clic en una corrida de nómina para consultar la lista de raya y opciones de timbrado."
          />
        )}
      </div>
    </div>
  );
};
