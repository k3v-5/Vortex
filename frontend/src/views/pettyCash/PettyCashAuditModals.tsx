import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexDataTable, useVortexI18n,
} from '../../components/vortex';
import { formatCurrency } from './pettyCashColumns';
import { statementMovementColumns } from './pettyCashSecondaryColumns';
import { usePettyCashState } from './usePettyCashState';
import { usePettyCashOperations } from './usePettyCashOperations';

type PettyCashState = ReturnType<typeof usePettyCashState>;
type PettyCashOperations = ReturnType<typeof usePettyCashOperations>;

interface PettyCashAuditModalsProps {
  state: PettyCashState;
  operations: PettyCashOperations;
}

export const PettyCashAuditModals: React.FC<PettyCashAuditModalsProps> = ({ state, operations }) => {
  const { t } = useVortexI18n();
  return (
    <>
      {state.showAuditModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowAuditModal(false)}
          title={<>Ejecutar Arqueo Físico de Caja</>}
          subtitle={<>Confronta de efectivo y documentos en poder del custodio</>}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={operations.handleExecuteAudit} className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label="Fondo de Caja Chica *"
                value={state.auditForm.pettyCashFundId}
                onChange={(val) => state.setAuditForm({ ...state.auditForm, pettyCashFundId: Number(val) })}
                options={state.funds.map(f => ({ value: f.id, label: `${f.fundName} (${f.fundCode})` }))}
              />
              <VortexInput
                label="Auditor Responsable *"
                required
                value={state.auditForm.auditorName}
                onChange={(val) => state.setAuditForm({ ...state.auditForm, auditorName: val })}
              />
            </div>

            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                label="Efectivo Contado *"
                type="number"
                step="0.01"
                required
                value={state.auditForm.cashCountedAmount}
                onChange={(val) => state.setAuditForm({ ...state.auditForm, cashCountedAmount: Number(val) })}
              />
              <VortexInput
                label="Vales Provisionales *"
                type="number"
                step="0.01"
                required
                value={state.auditForm.pendingVouchersAmount}
                onChange={(val) => state.setAuditForm({ ...state.auditForm, pendingVouchersAmount: Number(val) })}
              />
              <VortexInput
                label="Facturas / Notas *"
                type="number"
                step="0.01"
                required
                value={state.auditForm.pendingInvoicesAmount}
                onChange={(val) => state.setAuditForm({ ...state.auditForm, pendingInvoicesAmount: Number(val) })}
              />
            </div>

            <div className="p-3 bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)] rounded-xl space-y-1">
              <div className="flex justify-between text-xs">
                <span className="text-[var(--vtx-textMuted)]">Total Físico Auditado:</span>
                <span className="font-bold text-[var(--vtx-textPrimary)] font-mono">
                  {formatCurrency(state.auditForm.cashCountedAmount + state.auditForm.pendingVouchersAmount + state.auditForm.pendingInvoicesAmount)}
                </span>
              </div>
              <div className="flex justify-between text-xs">
                <span className="text-[var(--vtx-textMuted)]">Límite / Techo del Fondo:</span>
                <span className="font-mono text-[var(--vtx-textSecondary)]">
                  {formatCurrency(state.funds.find(f => f.id === state.auditForm.pettyCashFundId)?.assignedLimitAmount || 0)}
                </span>
              </div>
            </div>

            <VortexTextarea
              label="Notas de Auditoría"
              value={state.auditForm.notes}
              onChange={(val) => state.setAuditForm({ ...state.auditForm, notes: val })}
              rows={2}
            />

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => state.setShowAuditModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Certificar Arqueo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.selectedTxDetail && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setSelectedTxDetail(null)}
          title={<>Detalle de Comprobante</>}
          maxWidthClass="max-w-lg"
        >
          <div className="space-y-3 text-xs text-[var(--vtx-textSecondary)]">
            <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-xl space-y-1.5">
              <div className="flex justify-between">
                <span className="text-[var(--vtx-textMuted)]">{t('Tipo:')}</span>
                <span className="font-semibold text-[var(--vtx-textPrimary)]">{state.selectedTxDetail.transactionType}</span>
              </div>
              <div className="flex justify-between">
                <span className="text-[var(--vtx-textMuted)]">Estado:</span>
                <span className="font-semibold text-[var(--vtx-semanticOkText)]">{state.selectedTxDetail.status}</span>
              </div>
              <div className="flex justify-between">
                <span className="text-[var(--vtx-textMuted)]">Fecha:</span>
                <span>{new Date(state.selectedTxDetail.transactionDateUtc).toLocaleString('es-MX')}</span>
              </div>
              <div className="flex justify-between">
                <span className="text-[var(--vtx-textMuted)]">Caja Chica:</span>
                <span className="font-medium text-[var(--vtx-textPrimary)]">{state.selectedTxDetail.fundName}</span>
              </div>
            </div>

            <div>
              <span className="text-[var(--vtx-textMuted)] block mb-0.5">{t('Concepto:')}</span>
              <div className="font-medium text-[var(--vtx-textPrimary)]">{state.selectedTxDetail.conceptDescription}</div>
            </div>

            <div className="grid grid-cols-2 gap-2">
              <div>
                <span className="text-[var(--vtx-textMuted)] block mb-0.5">{t('Beneficiario:')}</span>
                <span className="font-medium text-[var(--vtx-textPrimary)]">{state.selectedTxDetail.beneficiaryName}</span>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)] block mb-0.5">{t('Proveedor:')}</span>
                <span className="font-medium text-[var(--vtx-textPrimary)]">{state.selectedTxDetail.supplierName || 'N/A'}</span>
              </div>
            </div>

            {state.selectedTxDetail.cfdiUuid && (
              <div className="p-2.5 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-lg font-mono text-[11px] text-[var(--vtx-semanticOkText)]">
                <span className="font-bold block text-[10px] uppercase text-[var(--vtx-semanticOkText)]">CFDI SAT UUID Validado</span>
                {state.selectedTxDetail.cfdiUuid}
              </div>
            )}

            <div className="border-t border-[var(--vtx-borderDefault)] pt-2 space-y-1">
              <div className="flex justify-between">
                <span className="text-[var(--vtx-textMuted)]">{t('Subtotal:')}</span>
                <span>{formatCurrency(state.selectedTxDetail.subtotal)}</span>
              </div>
              <div className="flex justify-between">
                <span className="text-[var(--vtx-textMuted)]">IVA Trasladado:</span>
                <span>{formatCurrency(state.selectedTxDetail.taxAmount)}</span>
              </div>
              <div className="flex justify-between font-bold text-sm text-[var(--vtx-textPrimary)] pt-1 border-t border-[var(--vtx-borderDefault)]">
                <span>Importe Total:</span>
                <span className="text-[var(--vtx-semanticOkText)]">{formatCurrency(state.selectedTxDetail.totalAmount)}</span>
              </div>
            </div>
          </div>

          <div className="mt-5 flex justify-end">
            <VortexButton
              variant="secondary"
              onClick={() => state.setSelectedTxDetail(null)}
            >
              
              {t('Cerrar')}
            </VortexButton>
          </div>
        </VortexModal>
      )}

      {state.showStatementModal && state.statementData && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowStatementModal(false)}
          title={<>Estado de Cuenta del Fondo Fijo</>}
          subtitle={<>{t('Custodio:')} {state.statementData.custodianName}</>}
          maxWidthClass="max-w-2xl"
        >
          <div className="grid grid-cols-2 sm:grid-cols-4 gap-3 mb-5">
            <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)]">
              <span className="text-[11px] text-[var(--vtx-textMuted)] block">Límite Asignado</span>
              <span className="text-sm font-bold text-[var(--vtx-textPrimary)]">{formatCurrency(state.statementData.assignedLimit)}</span>
            </div>
            <div className="p-3 bg-[var(--vtx-semanticOkBg)] rounded-xl border border-[var(--vtx-semanticOkBorder)]">
              <span className="text-[11px] text-[var(--vtx-semanticOkText)] block">Saldo en Efectivo</span>
              <span className="text-sm font-bold text-[var(--vtx-semanticOkText)]">{formatCurrency(state.statementData.currentBalance)}</span>
            </div>
            <div className="p-3 bg-[var(--vtx-semanticWarnBg)] rounded-xl border border-[var(--vtx-semanticWarnBorder)]">
              <span className="text-[11px] text-[var(--vtx-semanticWarnText)] block">Vales Pendientes</span>
              <span className="text-sm font-bold text-[var(--vtx-semanticWarnText)]">{formatCurrency(state.statementData.pendingVouchersTotal)}</span>
            </div>
            <div className="p-3 bg-[var(--vtx-semanticCryoBg)] rounded-xl border border-[var(--vtx-semanticCryoBorder)]">
              <span className="text-[11px] text-[var(--vtx-semanticCryoText)] block">{t('En Reposición')}</span>
              <span className="text-sm font-bold text-[var(--vtx-semanticCryoText)]">{formatCurrency(state.statementData.inReplenishmentTotal)}</span>
            </div>
          </div>

          <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] mb-4 flex justify-between items-center">
            <span className="text-xs font-medium text-[var(--vtx-textSecondary)]">Capacidad Disponible de Gasto:</span>
            <span className="text-base font-bold text-[var(--vtx-semanticOkText)]">{formatCurrency(state.statementData.availableToSpend)}</span>
          </div>

          <h4 className="font-semibold text-xs text-[var(--vtx-textSecondary)] uppercase tracking-wider mb-2">Movimientos Recientes</h4>
          <div className="border border-[var(--vtx-borderDefault)] rounded-xl overflow-hidden mb-4">
            <VortexDataTable
              data={state.statementData.recentMovements}
              columns={statementMovementColumns}
              keyExtractor={(m) => m.id}
              emptyMessage="Sin movimientos recientes"
            />
          </div>

          <div className="flex justify-end">
            <VortexButton
              variant="secondary"
              onClick={() => state.setShowStatementModal(false)}
            >
              
              {t('Cerrar')}
            </VortexButton>
          </div>
        </VortexModal>
      )}
    </>
  );
};
