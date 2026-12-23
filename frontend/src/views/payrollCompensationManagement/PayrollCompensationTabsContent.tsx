import React from 'react';
import {
  VortexButton,
  VortexBlockShell,
  VortexStatusBadge,
  VortexEmptyState,
  VortexCopyChip,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { usePayrollCompensationOperations } from './usePayrollCompensationOperations';
import {
  buildBonusReceiptColumns,
  buildSeveranceColumns,
  buildScheduledDeductionColumns,
  alimonyColumns,
  fonacotColumns,
} from './payrollCompensationColumns';
import {
  Award,
  DollarSign,
  Scale,
  CheckCircle2,
  UploadCloud,
  FileText,
  BadgeCheck,
  PlusCircle,
  Shield,
  Layers,
} from 'lucide-react';

interface PayrollCompensationTabsContentProps {
  ops: ReturnType<typeof usePayrollCompensationOperations>;
}

export const PayrollCompensationTabsContent: React.FC<PayrollCompensationTabsContentProps> = ({ ops }) => {
  const { t } = useVortexI18n();
  const {
    activeTab,
    bonusBatches,
    selectedBatch,
    setSelectedBatch,
    receipts,
    loadingReceipts,
    loadReceipts,
    settlements,
    deductions,
    alimonyList,
    fonacotCredits,
    setShowCalcBonusModal,
    setSelectedReceipt,
    setAdjustReceiptForm,
    setShowAdjustReceiptModal,
    setShowCalcSeveranceModal,
    setSelectedSettlement,
    setShowApproveSeveranceModal,
    setShowDisperseSeveranceModal,
    setShowAlimonyModal,
    setSelectedDeduction,
    setDeductionBalanceForm,
    setShowDeductionBalanceModal,
    setShowFonacotModal,
    handleAuthorizeBatch,
    handleStampBatch,
  } = ops;

  if (activeTab === 'bonuses') {
    return (
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <h2 className="text-lg font-semibold text-[var(--vtx-textPrimary)] flex items-center gap-2">
            <Award className="w-5 h-5 text-[var(--vtx-accentPrimary)]" />
            Lotes de Aguinaldo Fiscal y Previsión Social
          </h2>
          <VortexButton variant="primary" onClick={() => setShowCalcBonusModal(true)}>
            <PlusCircle className="w-4 h-4 mr-2" />
            Calcular Lote Anual
          </VortexButton>
        </div>

        {bonusBatches.length === 0 ? (
          <VortexEmptyState
            title={t('No hay lotes de aguinaldo calculados')}
            description="Haga clic en 'Calcular Lote Anual' para generar la proyección fiscal conforme a LFT y el Art. 93 Fracc. XIV."
            actionLabel="Calcular Lote"
            onAction={() => setShowCalcBonusModal(true)}
          />
        ) : (
          <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
            <div className="lg:col-span-1 space-y-3">
              <h3 className="text-sm font-medium text-[var(--vtx-textSecondary)]">Lotes Registrados</h3>
              {bonusBatches.map((b) => (
                <div
                  key={b.id}
                  onClick={() => {
                    setSelectedBatch(b);
                    loadReceipts(b.id);
                  }}
                  className={`p-4 rounded-lg border cursor-pointer transition-all ${
                    selectedBatch?.id === b.id
                      ? 'border-[var(--vtx-accentPrimary)] bg-[var(--vtx-bgSubtle)]'
                      : 'border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] hover:border-[var(--vtx-borderDefault)]'
                  }`}
                >
                  <div className="flex items-center justify-between">
                    <span className="font-semibold text-sm text-[var(--vtx-textPrimary)]">{b.batchFolio}</span>
                    <VortexStatusBadge
                      status={b.status === 'StampedCfdi' ? 'ok' : b.status === 'Authorized' ? 'neutral' : 'warn'}
                      labelOverride={b.status}
                    />
                  </div>
                  <div className="text-xs text-[var(--vtx-textSecondary)] mt-1">
                    Ejercicio: <span className="font-medium text-[var(--vtx-textPrimary)]">{b.fiscalYear}</span> | Colaboradores: {b.totalEmployees}
                  </div>
                  <div className="text-xs text-[var(--vtx-textSecondary)] mt-1">
                    Total Neto: <span className="font-semibold text-[var(--vtx-accentPrimary)]">${b.totalNetAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
                  </div>
                  {b.cfdiTimbreUuid && (
                    <div className="mt-2 pt-2 border-t border-[var(--vtx-borderDefault)] flex items-center justify-between text-[11px] text-[var(--vtx-textSecondary)]">
                      <span>{t('UUID SAT')}</span>
                      <VortexCopyChip value={b.cfdiTimbreUuid} />
                    </div>
                  )}
                </div>
              ))}
            </div>

            <div className="lg:col-span-2">
              {selectedBatch ? (
                <VortexBlockShell title={`Detalle de Lote: ${selectedBatch.batchFolio}`}>
                  <div className="space-y-4">
                    <div className="grid grid-cols-2 sm:grid-cols-4 gap-3 p-3 rounded-lg bg-[var(--vtx-bgCanvas)] text-xs">
                      <div>
                        <div className="text-[var(--vtx-textSecondary)]">Total Bruto</div>
                        <div className="font-semibold text-sm text-[var(--vtx-textPrimary)]">
                          ${selectedBatch.totalGrossAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                        </div>
                      </div>
                      <div>
                        <div className="text-[var(--vtx-textSecondary)]">Exento UMA (Art. 93)</div>
                        <div className="font-semibold text-sm text-[var(--vtx-semanticOkText)]">
                          ${selectedBatch.totalExemptAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                        </div>
                      </div>
                      <div>
                        <div className="text-[var(--vtx-textSecondary)]">Retención ISR (Art. 174)</div>
                        <div className="font-semibold text-sm text-[var(--vtx-semanticCritText)]">
                          ${selectedBatch.totalIsrWithheld.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                        </div>
                      </div>
                      <div>
                        <div className="text-[var(--vtx-textSecondary)]">Monto Neto Dispersión</div>
                        <div className="font-bold text-sm text-[var(--vtx-accentPrimary)]">
                          ${selectedBatch.totalNetAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                        </div>
                      </div>
                    </div>

                    <div className="flex flex-wrap items-center gap-2">
                      {selectedBatch.status === 'Calculated' && (
                        <VortexButton variant="primary" onClick={() => handleAuthorizeBatch(selectedBatch.id)}>
                          <CheckCircle2 className="w-4 h-4 mr-2" />
                          Autorizar Lote
                        </VortexButton>
                      )}
                      {selectedBatch.status === 'Authorized' && (
                        <VortexButton variant="cryo" onClick={() => handleStampBatch(selectedBatch.id)}>
                          <BadgeCheck className="w-4 h-4 mr-2" />
                          Timbrar Lote SAT (CFDI 4.0)
                        </VortexButton>
                      )}
                      {selectedBatch.provisionAccountingVoucher && (
                        <div className="text-xs text-[var(--vtx-textSecondary)] flex items-center gap-1">
                          <FileText className="w-3.5 h-3.5 text-[var(--vtx-accentPrimary)]" />
                          Póliza: <span className="font-medium text-[var(--vtx-textPrimary)]">{selectedBatch.provisionAccountingVoucher}</span>
                        </div>
                      )}
                    </div>

                    <VortexDataTable
                      data={receipts}
                      rowKey="id"
                      emptyText={loadingReceipts ? 'Cargando recibos...' : 'Sin recibos registrados.'}
                      columns={buildBonusReceiptColumns(selectedBatch, (r) => {
                        setSelectedReceipt(r);
                        setAdjustReceiptForm({ amount: 0, reason: '' });
                        setShowAdjustReceiptModal(true);
                      })}
                    />
                  </div>
                </VortexBlockShell>
              ) : (
                <VortexEmptyState
                  title="Seleccione un lote"
                  description="Seleccione un lote de la lista izquierda para visualizar su desglose individual de recibos."
                />
              )}
            </div>
          </div>
        )}
      </div>
    );
  }

  if (activeTab === 'severance') {
    return (
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <h2 className="text-lg font-semibold text-[var(--vtx-textPrimary)] flex items-center gap-2">
            <Scale className="w-5 h-5 text-[var(--vtx-accentPrimary)]" />
            Mesa de Dictamen, Ratificación y Liquidación de Finiquitos Laborales
          </h2>
          <VortexButton variant="primary" onClick={() => setShowCalcSeveranceModal(true)}>
            <PlusCircle className="w-4 h-4 mr-2" />
            Nuevo Finiquito
          </VortexButton>
        </div>

        <VortexDataTable
          data={settlements}
          rowKey="id"
          columns={buildSeveranceColumns(
            (s) => {
              setSelectedSettlement(s);
              setShowApproveSeveranceModal(true);
            },
            (s) => {
              setSelectedSettlement(s);
              setShowDisperseSeveranceModal(true);
            }
          )}
        />
      </div>
    );
  }

  if (activeTab === 'deductions') {
    return (
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <h2 className="text-lg font-semibold text-[var(--vtx-textPrimary)] flex items-center gap-2">
            <DollarSign className="w-5 h-5 text-[var(--vtx-accentPrimary)]" />
            Descuentos Programados y Recaudaciones Periódicas en Nómina
          </h2>
        </div>

        <VortexDataTable
          data={deductions}
          rowKey="id"
          columns={buildScheduledDeductionColumns((d) => {
            setSelectedDeduction(d);
            setDeductionBalanceForm({ newBalance: d.balanceRemaining, scheduledPeriodAmount: d.scheduledPeriodAmount });
            setShowDeductionBalanceModal(true);
          })}
        />
      </div>
    );
  }

  if (activeTab === 'alimony') {
    return (
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <h2 className="text-lg font-semibold text-[var(--vtx-textPrimary)] flex items-center gap-2">
            <Shield className="w-5 h-5 text-[var(--vtx-accentPrimary)]" />
            Retenciones Judiciales de Pensión Alimenticia
          </h2>
          <VortexButton variant="primary" onClick={() => setShowAlimonyModal(true)}>
            <PlusCircle className="w-4 h-4 mr-2" />
            Registrar Oficio Judicial
          </VortexButton>
        </div>

        <VortexDataTable data={alimonyList} rowKey="id" columns={alimonyColumns} />
      </div>
    );
  }

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <h2 className="text-lg font-semibold text-[var(--vtx-textPrimary)] flex items-center gap-2">
          <Layers className="w-5 h-5 text-[var(--vtx-accentPrimary)]" />
          Cédula de Retenciones de Créditos FONACOT
        </h2>
        <div className="flex items-center gap-2">
          <VortexButton variant="secondary" onClick={() => setShowFonacotModal(true)}>
            <UploadCloud className="w-4 h-4 mr-2" />
            Cargar Layout Oficial FONACOT
          </VortexButton>
        </div>
      </div>

      <VortexDataTable data={fonacotCredits} rowKey="id" columns={fonacotColumns} />
    </div>
  );
};
