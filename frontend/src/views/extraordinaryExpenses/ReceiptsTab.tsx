import React from 'react';
import { Receipt } from 'lucide-react';
import type { ExpenseSettlementReceiptDto } from './types';
import { VortexButton, useVortexI18n } from '../../components/vortex';

interface ReceiptsTabProps {
  receipts: ExpenseSettlementReceiptDto[];
  onOpenGenerateReceiptModal: () => void;
}

export const ReceiptsTab: React.FC<ReceiptsTabProps> = ({
  receipts,
  onOpenGenerateReceiptModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="bg-[var(--vtx-bgElevated)] rounded-b-xl border border-t-0 border-[var(--vtx-borderDefault)] shadow-sm p-6 space-y-4">
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3 bg-[var(--vtx-bgSubtle)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
        <div>
          <h3 className="text-base font-bold text-[var(--vtx-textPrimary)]">Recibos de Comprobación y Liquidación de Gastos</h3>
          <p className="text-xs text-[var(--vtx-textSecondary)] mt-0.5">
            Generación y consulta de recibos de liquidación con sello criptográfico inmutable Control.
          </p>
        </div>

        <VortexButton
          variant="primary"
          icon={Receipt}
          onClick={onOpenGenerateReceiptModal}
        >
          Generar Recibo de Liquidación
        </VortexButton>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
        {receipts.length === 0 ? (
          <div className="col-span-full py-8 text-center text-[var(--vtx-textMuted)]">
            No hay recibos de liquidación generados aún.
          </div>
        ) : (
          receipts.map((rec) => (
            <div key={rec.id} className="p-5 bg-[var(--vtx-bgSubtle)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm space-y-3">
              <div className="flex items-center justify-between">
                <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{rec.receiptFolio}</span>
                <span className="px-2 py-0.5 text-xs font-semibold rounded-full bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
                  {rec.status}
                </span>
              </div>

              <div className="text-sm">
                <div className="text-xs text-[var(--vtx-textMuted)]">{t('Operador')}</div>
                <div className="font-semibold text-[var(--vtx-textPrimary)]">{rec.driverFullName}</div>
              </div>

              <div className="grid grid-cols-2 gap-2 text-xs bg-[var(--vtx-bgElevated)] p-3 rounded-lg border border-[var(--vtx-borderDefault)]">
                <div>
                  <div className="text-[var(--vtx-textMuted)]">Percepciones:</div>
                  <div className="font-semibold text-[var(--vtx-semanticOkText)]">${rec.totalExpensesPerception.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</div>
                </div>
                <div>
                  <div className="text-[var(--vtx-textMuted)]">Deducciones:</div>
                  <div className="font-semibold text-[var(--vtx-semanticCritText)]">${rec.totalDeductions.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</div>
                </div>
                <div className="col-span-2 pt-1 border-t border-[var(--vtx-borderDefault)] flex items-center justify-between">
                  <span className="font-bold text-[var(--vtx-textSecondary)]">Neto Liquidado:</span>
                  <span className="font-extrabold text-[var(--vtx-textPrimary)]">${rec.netSettlementAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
                </div>
              </div>

              <div className="text-xs text-[var(--vtx-textSecondary)]">
                <div>Fecha: {new Date(rec.settlementDateUtc).toLocaleDateString('es-MX')}</div>
                <div>Generado por: {rec.generatedByUser}</div>
                {rec.receiptHashSha256 && (
                  <div className="truncate font-mono text-[10px] text-[var(--vtx-semanticOkText)] mt-1" title={rec.receiptHashSha256}>
                    Sello: {rec.receiptHashSha256.substring(0, 24)}...
                  </div>
                )}
              </div>
            </div>
          ))
        )}
      </div>
    </div>
  );
};
