import React from 'react';
import { VortexButton, VortexSelect, useVortexI18n } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import {
  PettyCashFundDto,
  CreatePettyCashMovementPayload,
  PettyCashTabType
} from './types';

interface PettyCashReplenishmentsAndBrowsersTabsProps {
  activeTab: PettyCashTabType;
  funds: PettyCashFundDto[];
  companyId: number;
  browserSelection: string;
  setBrowserSelection: (val: string) => void;
  setMovementForm: (form: CreatePettyCashMovementPayload) => void;
  setShowMovementModal: (show: boolean) => void;
}

export const PettyCashReplenishmentsAndBrowsersTabs: React.FC<PettyCashReplenishmentsAndBrowsersTabsProps> = ({
  activeTab,
  funds,
  companyId,
  browserSelection,
  setBrowserSelection,
  setMovementForm,
  setShowMovementModal
}) => {
  const { t } = useVortexI18n();
  if (activeTab === 'replenishments') {
    return (
      <div className="space-y-6">
        <div className="p-5 rounded-xl border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)]">
          <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)] mb-1">
            Fixed Fund Replenishment & Cash Counts
          </h3>
          <p className="text-sm text-[var(--vtx-textSecondary)] mb-4">
            Fixed funds requiring immediate bank replenishment after falling below minimum operating thresholds.
          </p>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            {funds.map(f => {
              const usedAmount = f.assignedAmount - f.currentBalance;
              const percentUsed = f.assignedAmount > 0 ? (usedAmount / f.assignedAmount) * 100 : 0;
              const needsReplenish = percentUsed >= 70;

              return (
                <div
                  key={f.id}
                  className={`p-4 rounded-xl border ${
                    needsReplenish
                      ? 'border-[var(--vtx-semanticWarnBorder)] bg-[var(--vtx-semanticWarnBg)]'
                      : 'border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSubtle)]/20'
                  } flex flex-col justify-between`}
                >
                  <div>
                    <div className="flex items-center justify-between">
                      <span className="font-mono font-bold text-sm text-[var(--vtx-accentPrimary)]">
                        {f.fundCode} • {f.terminalOrHub}
                      </span>
                      <span className={`text-xs px-2 py-0.5 rounded font-semibold ${
                        needsReplenish ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]' : 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
                      }`}>
                        {needsReplenish ? 'REPLENISHMENT REQUIRED' : 'HEALTHY BALANCE'}
                      </span>
                    </div>

                    <div className="mt-3 grid grid-cols-3 gap-2 text-center text-xs">
                      <div className="p-2 rounded bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)]">
                        <span className="text-[var(--vtx-textMuted)] block">Allocated</span>
                        <span className="font-bold text-[var(--vtx-textPrimary)] font-mono">
                          ${f.assignedAmount.toLocaleString('es-MX')}
                        </span>
                      </div>
                      <div className="p-2 rounded bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)]">
                        <span className="text-[var(--vtx-textMuted)] block">Available</span>
                        <span className="font-bold text-[var(--vtx-semanticOkText)] font-mono">
                          ${f.currentBalance.toLocaleString('es-MX')}
                        </span>
                      </div>
                      <div className="p-2 rounded bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)]">
                        <span className="text-[var(--vtx-textMuted)] block">To Replenish</span>
                        <span className="font-bold text-[var(--vtx-semanticWarnText)] font-mono">
                          ${usedAmount.toLocaleString('es-MX')}
                        </span>
                      </div>
                    </div>
                  </div>

                  <div className="mt-4 pt-3 border-t border-[var(--vtx-borderDefault)] flex items-center justify-between">
                    <span className="text-xs text-[var(--vtx-textMuted)]">
                      
                      {t('Custodio:')} {f.custodianEmployeeName}
                    </span>

                    <VortexButton
                      variant={needsReplenish ? 'primary' : 'secondary'}
                      size="sm"
                      onClick={() => {
                        setMovementForm({
                          fundId: f.id,
                          movementType: 'REPOSICION_FONDO',
                          movementDate: new Date().toISOString().substring(0, 10),
                          requestingEmployeeId: f.custodianEmployeeId,
                          requestingEmployeeName: f.custodianEmployeeName,
                          subtotalAmount: usedAmount,
                          taxesAmount: 0,
                          totalAmount: usedAmount,
                          beneficiaryOrPayee: `Reposición de Fondo ${f.fundCode}`,
                          conceptReason: `Póliza de cheque / transferencia para reposición de caja chica ${f.fundCode}`,
                          referenceFolio: `POL-${Date.now().toString().slice(-5)}`,
                          notes: 'Generado desde el monitor de reposiciones'
                        });
                        setShowMovementModal(true);
                      }}
                    >
                      Create Replenishment Voucher
                    </VortexButton>
                  </div>
                </div>
              );
            })}
          </div>
        </div>
      </div>
    );
  }

  if (activeTab === 'browsers') {
    return (
      <div className="space-y-4">
        <div className="flex flex-col sm:flex-row gap-3 items-center justify-between">
          <div className="flex items-center gap-2">
            <span className="text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase">Seleccionar Grilla:</span>
            <VortexSelect
              value={browserSelection}
              onChange={val => setBrowserSelection(String(val))}
              options={[
                { value: 'brw-edo-cta-caja-chica', label: 'Estado de Cuenta de Caja Chica' },
                { value: 'brw-movimiento-caja-chica-sol', label: 'Solicitudes de Movimiento de Caja Chica' },
                { value: 'brw-movimiento-caja-chica-confirma', label: 'Confirmaciones de Movimiento' },
                { value: 'brw-reporte-de-comprobacion-caja-chica', label: 'Reporte de Comprobación de Caja Chica' },
                { value: 'brw-autorizar-gasto-extraordinario', label: 'Autorización de Gastos de Ruta' },
                { value: 'brw-reporte-gastos-extraordinarios-timbres', label: 'Gastos Extraordinarios y Timbrado SAT CFDI' }
              ]}
            />
          </div>
        </div>

        <div className="rounded-xl border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] p-4 shadow-sm">
          <DynamicBrowserGrid browserKey={browserSelection} companyId={companyId} />
        </div>
      </div>
    );
  }

  return null;
};
