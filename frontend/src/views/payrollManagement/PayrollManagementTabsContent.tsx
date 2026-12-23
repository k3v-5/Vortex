import React, { useMemo } from 'react';
import { DollarSign, Plus, CheckCircle2, TrendingUp } from 'lucide-react';
import { VortexButton, VortexDataTable, VortexSelect } from '../../components/vortex';
import {
  PayrollEnginePeriodDto,
  PayrollEngineReceiptDto,
  PayrollEnginePerceptionCatalogDto,
  PayrollEngineDeductionCatalogDto,
  PayrollEngineGrossNetSimulationResponse,
  PayrollPeriodType,
} from '../../types/modular-engine';
import { PayrollManagementTabId } from './types';
import { getPeriodColumns, getReceiptColumns } from './payrollManagementColumns';
import { PayrollManagementCalculatorAndDispersionTab } from './PayrollManagementCalculatorAndDispersionTab';

export interface PayrollManagementTabsContentProps {
  activeTab: PayrollManagementTabId;
  periods: PayrollEnginePeriodDto[];
  selectedPeriodId: number | null;
  receipts: PayrollEngineReceiptDto[];
  perceptions: PayrollEnginePerceptionCatalogDto[];
  deductions: PayrollEngineDeductionCatalogDto[];
  simTargetAmount: number;
  setSimTargetAmount: (val: number) => void;
  simIsNetTarget: boolean;
  setSimIsNetTarget: (val: boolean) => void;
  simPeriodType: PayrollPeriodType;
  setSimPeriodType: (val: PayrollPeriodType) => void;
  simSeniority: number;
  setSimSeniority: (val: number) => void;
  simCalculating: boolean;
  simResult: PayrollEngineGrossNetSimulationResponse | null;
  onOpenNewPeriodModal: () => void;
  onOpenNewReceiptModal: () => void;
  onOpenAuthorizeModal: (periodId: number) => void;
  onViewReceipts: (periodId: number) => void;
  onViewReceiptDetail: (receipt: PayrollEngineReceiptDto) => void;
  onPeriodChange: (periodId: number) => void;
  onStampReceipt: (receiptId: number) => void;
  onStampAll: () => void;
  onSimulateGrossNet: (e: React.FormEvent) => void;
  onGenerateLayout: (bankName: string) => void;
}

export const PayrollManagementTabsContent: React.FC<PayrollManagementTabsContentProps> = ({
  activeTab,
  periods,
  selectedPeriodId,
  receipts,
  perceptions,
  deductions,
  simTargetAmount,
  setSimTargetAmount,
  simIsNetTarget,
  setSimIsNetTarget,
  simPeriodType,
  setSimPeriodType,
  simSeniority,
  setSimSeniority,
  simCalculating,
  simResult,
  onOpenNewPeriodModal,
  onOpenNewReceiptModal,
  onOpenAuthorizeModal,
  onViewReceipts,
  onViewReceiptDetail,
  onPeriodChange,
  onStampReceipt,
  onStampAll,
  onSimulateGrossNet,
  onGenerateLayout,
}) => {
  const periodCols = useMemo(
    () => getPeriodColumns(selectedPeriodId, onOpenAuthorizeModal, onViewReceipts),
    [selectedPeriodId, onOpenAuthorizeModal, onViewReceipts]
  );

  const receiptCols = useMemo(
    () => getReceiptColumns(onViewReceiptDetail, onStampReceipt),
    [onViewReceiptDetail, onStampReceipt]
  );

  if (activeTab === 'calculadora' || activeTab === 'dispersion') {
    return (
      <PayrollManagementCalculatorAndDispersionTab
        activeTab={activeTab}
        receipts={receipts}
        simTargetAmount={simTargetAmount}
        setSimTargetAmount={setSimTargetAmount}
        simIsNetTarget={simIsNetTarget}
        setSimIsNetTarget={setSimIsNetTarget}
        simPeriodType={simPeriodType}
        setSimPeriodType={setSimPeriodType}
        simSeniority={simSeniority}
        setSimSeniority={setSimSeniority}
        simCalculating={simCalculating}
        simResult={simResult}
        onSimulateGrossNet={onSimulateGrossNet}
        onGenerateLayout={onGenerateLayout}
      />
    );
  }

  return (
    <>
      {activeTab === 'periodos' && (
        <div className="space-y-6">
          <div className="flex items-center justify-between">
            <h2 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">Periodos de Nómina Registrados</h2>
            <VortexButton variant="primary" onClick={onOpenNewPeriodModal} icon={Plus}>
              Nuevo Periodo de Nómina
            </VortexButton>
          </div>

          <VortexDataTable
            data={periods}
            columns={periodCols}
            keyExtractor={(p: PayrollEnginePeriodDto) => p.id}
            emptyMessage="No hay periodos registrados para esta empresa en el ejercicio 2026."
          />
        </div>
      )}

      {activeTab === 'recibos' && (
        <div className="space-y-6">
          <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
            <div className="flex items-center gap-3">
              <span className="text-sm text-[var(--vtx-textMuted)]">Periodo Activo:</span>
              <div className="w-72">
                <VortexSelect
                  value={String(selectedPeriodId ?? '')}
                  onChange={(val: string) => onPeriodChange(Number(val))}
                  options={periods.map((p) => ({
                    value: String(p.id),
                    label: `${p.periodCode} (${p.periodType} - ${p.status})`,
                  }))}
                />
              </div>
            </div>

            <div className="flex items-center gap-3">
              <VortexButton variant="secondary" onClick={onOpenNewReceiptModal} icon={Plus}>
                Calcular Recibo
              </VortexButton>

              <VortexButton variant="primary" onClick={onStampAll} icon={CheckCircle2}>
                Timbrar Todo el Periodo
              </VortexButton>
            </div>
          </div>

          <VortexDataTable
            data={receipts}
            columns={receiptCols}
            keyExtractor={(r: PayrollEngineReceiptDto) => r.id}
            emptyMessage="No hay recibos calculados para el periodo seleccionado."
          />
        </div>
      )}

      {activeTab === 'conceptos' && (
        <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
          <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-xl p-5">
            <h3 className="text-md font-semibold text-[var(--vtx-textPrimary)] mb-4 flex items-center gap-2">
              <DollarSign className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
              Catálogo de Percepciones (SAT Complemento 1.2)
            </h3>
            <div className="space-y-3">
              {perceptions.map((p) => (
                <div
                  key={p.id}
                  className="p-3 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg flex items-center justify-between"
                >
                  <div>
                    <div className="font-medium text-[var(--vtx-textPrimary)] flex items-center gap-2">
                      <span className="font-mono text-[var(--vtx-semanticOkText)]">{p.code}</span>
                      <span>{p.name}</span>
                    </div>
                    <div className="text-xs text-[var(--vtx-textMuted)]">
                      Clave SAT: <span className="font-mono">{p.satKey}</span> &bull; Cuenta:{' '}
                      <span className="font-mono">{p.defaultAccountingAccount}</span>
                    </div>
                  </div>
                  <span
                    className={`text-xs px-2 py-0.5 rounded ${
                      p.isTaxable
                        ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]'
                        : 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
                    }`}
                  >
                    {p.isTaxable ? 'Gravable ISR' : 'Exento'}
                  </span>
                </div>
              ))}
            </div>
          </div>

          <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-xl p-5">
            <h3 className="text-md font-semibold text-[var(--vtx-textPrimary)] mb-4 flex items-center gap-2">
              <TrendingUp className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
              Catálogo de Deducciones (SAT Complemento 1.2)
            </h3>
            <div className="space-y-3">
              {deductions.map((d) => (
                <div
                  key={d.id}
                  className="p-3 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg flex items-center justify-between"
                >
                  <div>
                    <div className="font-medium text-[var(--vtx-textPrimary)] flex items-center gap-2">
                      <span className="font-mono text-[var(--vtx-semanticCritText)]">{d.code}</span>
                      <span>{d.name}</span>
                    </div>
                    <div className="text-xs text-[var(--vtx-textMuted)]">
                      Clave SAT: <span className="font-mono">{d.satKey}</span> &bull; Cuenta:{' '}
                      <span className="font-mono">{d.defaultAccountingAccount}</span>
                    </div>
                  </div>
                  <span className="text-xs px-2 py-0.5 bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] rounded border border-[var(--vtx-borderStrong)] font-mono">
                    {d.category}
                  </span>
                </div>
              ))}
            </div>
          </div>
        </div>
      )}
    </>
  );
};
