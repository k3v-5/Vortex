import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import { Download } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexDataTable, useVortexI18n,
} from '../../components/vortex';
import { formatCurrency } from './pettyCashColumns';
import { getEligibleExpenseColumns } from './pettyCashSecondaryColumns';
import { usePettyCashState } from './usePettyCashState';
import { usePettyCashOperations } from './usePettyCashOperations';

type PettyCashState = ReturnType<typeof usePettyCashState>;
type PettyCashOperations = ReturnType<typeof usePettyCashOperations>;

interface PettyCashReplenishModalsProps {
  state: PettyCashState;
  operations: PettyCashOperations;
}

export const PettyCashReplenishModals: React.FC<PettyCashReplenishModalsProps> = ({ state, operations }) => {
  const { t: vt } = useVortexI18n();
  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && state.disburseForm.authorizedBy !== sessionAuthorizer) {
      state.setDisburseForm({ ...state.disburseForm, authorizedBy: sessionAuthorizer });
    }
  }, [sessionAuthorizer, state.disburseForm.authorizedBy]);

  const eligibleTransactions = state.transactions.filter(t =>
    t.pettyCashFundId === state.replenishForm.pettyCashFundId &&
    (t.status === 'COMPROBADO' || t.status === 'AUTORIZADO') &&
    !t.replenishmentId
  );

  const eligibleExpenseColumns = getEligibleExpenseColumns(state.replenishForm.selectedTxIds);

  return (
    <>
      {state.showReplenishModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowReplenishModal(false)}
          title={<>Solicitar Reposición de Fondo Fijo</>}
          subtitle={<>Seleccione los comprobantes aprobados para integrar la remesa de reposición</>}
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={operations.handleRequestReplenishment} className="space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label="Fondo de Caja Chica *"
                value={state.replenishForm.pettyCashFundId}
                onChange={(val) => state.setReplenishForm({ ...state.replenishForm, pettyCashFundId: Number(val), selectedTxIds: [] })}
                options={state.funds.map(f => ({ value: f.id, label: `${f.fundName} (${f.fundCode})` }))}
              />
              <VortexInput
                label="Solicitante Responsable *"
                required
                value={state.replenishForm.requestedBy}
                onChange={(val) => state.setReplenishForm({ ...state.replenishForm, requestedBy: val })}
              />
            </div>

            <div>
              <div className="flex justify-between items-center mb-2">
                <span className="font-bold text-[var(--vtx-textPrimary)]">
                  Comprobantes Aprobados Elegibles ({eligibleTransactions.length})
                </span>
                <VortexButton
                  type="button"
                  variant="ghost"
                  size="xs"
                  onClick={() => {
                    if (state.replenishForm.selectedTxIds.length === eligibleTransactions.length) {
                      state.setReplenishForm({ ...state.replenishForm, selectedTxIds: [] });
                    } else {
                      state.setReplenishForm({ ...state.replenishForm, selectedTxIds: eligibleTransactions.map(t => t.id) });
                    }
                  }}
                >
                  {state.replenishForm.selectedTxIds.length === eligibleTransactions.length ? 'Deseleccionar todos' : 'Seleccionar todos'}
                </VortexButton>
              </div>

              <div className="border border-[var(--vtx-borderDefault)] rounded-xl overflow-hidden max-h-56 overflow-y-auto">
                <VortexDataTable
                  data={eligibleTransactions}
                  columns={eligibleExpenseColumns}
                  keyExtractor={t => t.id}
                  onRowClick={(t) => {
                    const isSelected = state.replenishForm.selectedTxIds.includes(t.id);
                    state.setReplenishForm({
                      ...state.replenishForm,
                      selectedTxIds: isSelected
                        ? state.replenishForm.selectedTxIds.filter(id => id !== t.id)
                        : [...state.replenishForm.selectedTxIds, t.id]
                    });
                  }}
                  emptyMessage="No hay comprobantes pendientes de reposición para este fondo."
                />
              </div>

              <div className="flex justify-between items-center p-3 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] mt-2">
                <span className="font-semibold text-[var(--vtx-textSecondary)]">
                  Total a Reponer ({state.replenishForm.selectedTxIds.length} comprobantes):
                </span>
                <span className="text-base font-bold text-[var(--vtx-semanticOkText)] font-mono">
                  {formatCurrency(
                    eligibleTransactions
                      .filter(t => state.replenishForm.selectedTxIds.includes(t.id))
                      .reduce((acc, curr) => acc + curr.totalAmount, 0)
                  )}
                </span>
              </div>
            </div>

            <VortexTextarea
              label={vt('Notas / Justificación')}
              value={state.replenishForm.notes}
              onChange={(val) => state.setReplenishForm({ ...state.replenishForm, notes: val })}
              rows={2}
            />

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => state.setShowReplenishModal(false)}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                disabled={state.replenishForm.selectedTxIds.length === 0}
              >
                Enviar a Tesorería
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.showDisburseModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowDisburseModal(false)}
          title={<>Dispersar Reposición Bancaria</>}
          subtitle={<>Liquidación y transferencia de fondos al custodio de caja chica</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={operations.handleDisburseReplenishment} className="space-y-3 text-xs">
            <VortexInput
              label="Autorizador de Tesorería *"
              required
              readOnly
              disabled
              value={sessionAuthorizer}
            />

            <VortexInput
              label="Referencia Bancaria / SPEI *"
              required
              value={state.disburseForm.bankDisbursementReference}
              onChange={(val) => state.setDisburseForm({ ...state.disburseForm, bankDisbursementReference: val })}
              placeholder="SPEI-BBVA-994821"
            />

            <VortexInput
              label="Folio Póliza Contable de Egreso"
              value={state.disburseForm.accountingVoucherNumber}
              onChange={(val) => state.setDisburseForm({ ...state.disburseForm, accountingVoucherNumber: val })}
              placeholder="POL-EG-2026-0091"
            />

            <VortexTextarea
              label="Notas de Liquidación"
              value={state.disburseForm.notes}
              onChange={(val) => state.setDisburseForm({ ...state.disburseForm, notes: val })}
              rows={2}
            />

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => state.setShowDisburseModal(false)}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                
                {vt('Confirmar Dispersión')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.showLayoutModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowLayoutModal(false)}
          title={<>Layout Bancario de Reposición</>}
          subtitle={<>Generación de archivo de dispersión para banca electrónica</>}
          maxWidthClass="max-w-xl"
        >
          <div className="space-y-4 text-xs">
            <div>
              <label className="block text-[var(--vtx-textSecondary)] font-semibold mb-1">Banco Emisor de Dispersión</label>
              <div className="grid grid-cols-3 gap-2">
                {(['BANORTE', 'BBVA', 'SANTANDER'] as const).map((b) => (
                  <VortexButton
                    key={b}
                    type="button"
                    variant={state.layoutBank === b ? 'primary' : 'secondary'}
                    onClick={() => state.setLayoutBank(b)}
                  >
                    {b}
                  </VortexButton>
                ))}
              </div>
            </div>

            <div className="flex justify-end">
              <VortexButton
                type="button"
                variant="primary"
                icon={Download}
                onClick={operations.handleGenerateBankLayout}
              >
                Generar Layout {state.layoutBank}
              </VortexButton>
            </div>

            {state.layoutResult && (
              <div className="space-y-3 p-3 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)]">
                <div className="flex justify-between text-[var(--vtx-textSecondary)]">
                  <span className="font-semibold">Token de Control:</span>
                  <span className="font-mono text-[var(--vtx-semanticCryoText)] font-bold">{state.layoutResult.layoutToken}</span>
                </div>
                <div className="flex justify-between text-[var(--vtx-textSecondary)]">
                  <span>Partidas Incluidas:</span>
                  <span className="font-bold">{state.layoutResult.recordCount}</span>
                </div>
                <div className="flex justify-between text-[var(--vtx-textSecondary)]">
                  <span>Total a Dispersar:</span>
                  <span className="font-bold text-[var(--vtx-semanticOkText)]">{formatCurrency(state.layoutResult.totalDisbursed)}</span>
                </div>
                <div>
                  <VortexTextarea
                    label="Estructura del Archivo Generado:"
                    readOnly
                    rows={5}
                    value={state.layoutResult.layoutContent}
                  />
                </div>
              </div>
            )}

            <div className="flex justify-end pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => state.setShowLayoutModal(false)}
              >
                
                {vt('Cerrar')}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
