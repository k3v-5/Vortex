import React from 'react';
import { Plus } from 'lucide-react';
import { VortexBlockShell, VortexButton, useVortexI18n } from '../../components/vortex';
import type {
  PayrollProvisionDto,
  PayrollProvisionEntryDto,
} from '../../types/modular-engine';

export interface ProvisionsTabProps {
  provisions: PayrollProvisionDto[];
  provisionEntries: PayrollProvisionEntryDto[];
  onPostMonthlyProvision: () => void;
}

export const ProvisionsTab: React.FC<ProvisionsTabProps> = ({
  provisions,
  provisionEntries,
  onPostMonthlyProvision,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-6">
      <VortexBlockShell code="PTU-PROV" title={t('Catálogo de Provisiones de Pasivos Laborales y PTU')}>
        <div className="p-4 space-y-4">
          <div className="flex items-center justify-between">
            <p className="text-xs text-[color:var(--vtx-textMuted)]">
              Configuración de tasas y cuentas contables para provisión mensual de obligaciones laborales.
            </p>
            <VortexButton
              variant="cryo"
              size="sm"
              onClick={onPostMonthlyProvision}
            >
              <Plus className="w-3.5 h-3.5 mr-1" /> Devengar Provisión Mensual
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
            {provisions.map((p) => (
              <div
                key={p.id}
                className="p-4 rounded-xl border border-[color:var(--vtx-borderDefault)] bg-[color:var(--vtx-bgElevated)] space-y-2 text-xs"
              >
                <div className="flex items-center justify-between">
                  <span className="font-mono font-bold text-[color:var(--vtx-textPrimary)]">{p.provisionCode}</span>
                  <span className="text-[10px] px-2 py-0.5 rounded-full font-semibold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">
                    {(p.percentageRate * 100).toFixed(2)}% Mensual
                  </span>
                </div>

                <div className="text-sm font-bold text-[color:var(--vtx-textPrimary)]">{p.provisionName}</div>

                <div className="grid grid-cols-2 gap-2 pt-2 border-t border-[color:var(--vtx-borderDefault)] text-[11px]">
                  <div>
                    <span className="text-[color:var(--vtx-textMuted)]">Cargo (Gasto):</span>
                    <div className="font-mono font-medium text-[color:var(--vtx-textPrimary)]">{p.debitAccountingAccount}</div>
                  </div>
                  <div>
                    <span className="text-[color:var(--vtx-textMuted)]">Abono (Pasivo):</span>
                    <div className="font-mono font-medium text-[color:var(--vtx-textPrimary)]">{p.creditAccountingAccount}</div>
                  </div>
                </div>
              </div>
            ))}
          </div>
        </div>
      </VortexBlockShell>

      <VortexBlockShell code="PTU-ENTRIES" title={t('Bitácora de Provisiones Devengadas por Mes')}>
        <div className="p-4">
          <div className="divide-y divide-[color:var(--vtx-borderDefault)]">
            {provisionEntries.map((e) => (
              <div key={e.id} className="py-2.5 flex items-center justify-between text-xs">
                <div>
                  <div className="font-mono font-bold text-[color:var(--vtx-textPrimary)]">{e.entryFolio}</div>
                  <div className="text-[11px] text-[color:var(--vtx-textMuted)]">Mes {e.month} &bull; {e.costCenterCode} &bull; {e.departmentName}</div>
                </div>
                <div className="text-right">
                  <div className="font-bold text-[color:var(--vtx-textPrimary)] font-mono">
                    ${e.provisionAmountCalculated.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                  </div>
                  <div className="text-[11px] text-[color:var(--vtx-textMuted)] font-mono">
                    Acum: ${e.accumulatedYearToDateAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                  </div>
                </div>
              </div>
            ))}
          </div>
        </div>
      </VortexBlockShell>
    </div>
  );
};
