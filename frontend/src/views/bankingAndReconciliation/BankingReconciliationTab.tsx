import React from 'react';
import { Scale, Plus, UploadCloud, Sparkles, Lock, Layers, CheckCircle2 } from 'lucide-react';
import { VortexButton, VortexDataTable } from '../../components/vortex';
import {
  BankReconciliationPeriodDto,
  BankStatementImportItemDto,
  AutoReconciliationExecutionResultDto,
} from '../../types/modular-engine';
import { formatCurrency, statementColumns } from './bankingColumns';

interface BankingReconciliationTabProps {
  periods: BankReconciliationPeriodDto[];
  selectedPeriod: BankReconciliationPeriodDto | null;
  statementItems: BankStatementImportItemDto[];
  autoRecResult: AutoReconciliationExecutionResultDto | null;
  onSelectPeriod: (p: BankReconciliationPeriodDto) => void;
  onOpenPeriodModal: () => void;
  onOpenImportModal: () => void;
  onOpenClosePeriodModal: () => void;
  onAutoReconcile: () => void;
}

export const BankingReconciliationTab: React.FC<BankingReconciliationTabProps> = ({
  periods,
  selectedPeriod,
  statementItems,
  autoRecResult,
  onSelectPeriod,
  onOpenPeriodModal,
  onOpenImportModal,
  onOpenClosePeriodModal,
  onAutoReconcile,
}) => {
  return (
    <div className="space-y-6">
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div>
          <h2 className="text-base font-semibold text-[var(--vtx-textPrimary)] flex items-center gap-2">
            <Scale className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
            Consola de Conciliación Bancaria Mensual (Cotejo de Extracto vs Libros)
          </h2>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Conciliación de saldos y partidas en tránsito conforme a estándares contables SAT y NIF C-1
          </p>
        </div>
        <div className="flex flex-wrap gap-2">
          <VortexButton
            variant="secondary"
            size="sm"
            icon={Plus}
            onClick={onOpenPeriodModal}
          >
            Abrir Periodo
          </VortexButton>
          {selectedPeriod && (
            <>
              <VortexButton
                variant="secondary"
                size="sm"
                icon={UploadCloud}
                onClick={onOpenImportModal}
              >
                Importar Extracto
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                icon={Sparkles}
                onClick={onAutoReconcile}
              >
                Auto-Conciliar
              </VortexButton>
              <VortexButton
                variant="cryo"
                size="sm"
                icon={Lock}
                onClick={onOpenClosePeriodModal}
              >
                Cerrar Periodo
              </VortexButton>
            </>
          )}
        </div>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
        {periods.map((p) => (
          <div
            key={p.id}
            onClick={() => onSelectPeriod(p)}
            className={`p-4 rounded-xl border cursor-pointer transition-all ${
              selectedPeriod?.id === p.id
                ? 'bg-[var(--vtx-semanticCryoBg)] border-[var(--vtx-semanticCryoBorder)] ring-2 ring-[var(--vtx-accentPrimary)]'
                : 'bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)] hover:border-[var(--vtx-borderStrong)]'
            }`}
          >
            <div className="flex justify-between items-start">
              <div>
                <span className="text-xs font-bold text-[var(--vtx-semanticCryoText)] font-mono">
                  {p.year} - MES {p.month.toString().padStart(2, '0')}
                </span>
                <h4 className="font-semibold text-[var(--vtx-textPrimary)] text-sm mt-0.5">{p.accountAlias}</h4>
              </div>
              <span
                className={`text-xs px-2 py-0.5 rounded-full font-bold ${
                  p.status === 'CERRADA_DEFINITIVA'
                    ? 'bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)]'
                    : 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
                }`}
              >
                {p.status}
              </span>
            </div>

            <div className="grid grid-cols-2 gap-2 mt-3 text-xs border-t border-[var(--vtx-borderStrong)] pt-3">
              <div>
                <span className="text-[var(--vtx-textMuted)] block text-xs">Saldo Banco</span>
                <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">
                  {formatCurrency(p.statementClosingBalance)}
                </span>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)] block text-xs">Saldo Mayor</span>
                <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">
                  {formatCurrency(p.ledgerClosingBalance)}
                </span>
              </div>
            </div>

            <div className="mt-2.5 pt-2 border-t border-[var(--vtx-borderStrong)] flex justify-between items-center text-xs">
              <span className="text-[var(--vtx-textMuted)]">Discrepancia:</span>
              <span
                className={`font-mono font-bold ${
                  Math.abs(p.reconciliationDiscrepancy) <= 0.05
                    ? 'text-[var(--vtx-semanticOkText)]'
                    : 'text-[var(--vtx-semanticCritText)]'
                }`}
              >
                {formatCurrency(p.reconciliationDiscrepancy)}
              </span>
            </div>
          </div>
        ))}
      </div>

      {selectedPeriod && (
        <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-xl p-5 space-y-4">
          <div className="flex justify-between items-center">
            <h3 className="font-semibold text-sm text-[var(--vtx-textPrimary)] flex items-center gap-2">
              <Layers className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
              Extracto Bancario Importado vs Libros (Periodo {selectedPeriod.year}/{selectedPeriod.month})
            </h3>
            <span className="text-xs text-[var(--vtx-textMuted)]">
              {statementItems.length} partidas registradas
            </span>
          </div>

          {autoRecResult && (
            <div className="bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] p-3 rounded-lg text-xs text-[var(--vtx-semanticOkText)] flex items-center gap-2">
              <CheckCircle2 className="w-4 h-4 text-[var(--vtx-semanticOkText)] shrink-0" />
              <span>{autoRecResult.summaryMessage}</span>
            </div>
          )}

          <VortexDataTable
            columns={statementColumns}
            data={statementItems}
            emptyMessage="No se encontraron partidas importadas para este periodo."
          />
        </div>
      )}
    </div>
  );
};
