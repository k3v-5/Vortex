import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import { formatCurrency } from './pettyCashColumns';
import { usePettyCashState } from './usePettyCashState';
import { usePettyCashOperations } from './usePettyCashOperations';
import { computeVatAmount } from '../../utils/fiscalTaxRates';

type PettyCashState = ReturnType<typeof usePettyCashState>;
type PettyCashOperations = ReturnType<typeof usePettyCashOperations>;

interface PettyCashFundModalsProps {
  state: PettyCashState;
  operations: PettyCashOperations;
}

export const PettyCashFundModals: React.FC<PettyCashFundModalsProps> = ({ state, operations }) => {
  const { t } = useVortexI18n();
  return (
    <>
      {state.showFundModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowFundModal(false)}
          title={<>Crear Fondo Fijo de Caja Chica</>}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={operations.handleCreateFund} className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Código del Fondo *"
                required
                value={state.fundForm.fundCode}
                onChange={(val) => state.setFundForm({ ...state.fundForm, fundCode: val.toUpperCase() })}
                placeholder="CC-MTY-01"
              />
              <VortexInput
                label="Límite Asignado (MXN) *"
                type="number"
                required
                min={1000}
                value={state.fundForm.assignedLimitAmount}
                onChange={(val) => state.setFundForm({ ...state.fundForm, assignedLimitAmount: Number(val) })}
              />
            </div>

            <VortexInput
              label="Nombre Descriptivo del Fondo *"
              required
              value={state.fundForm.fundName}
              onChange={(val) => state.setFundForm({ ...state.fundForm, fundName: val })}
              placeholder={t('Caja Chica Patio Monterrey Central')}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Custodio Responsable *"
                required
                value={state.fundForm.custodianFullName}
                onChange={(val) => state.setFundForm({ ...state.fundForm, custodianFullName: val })}
                placeholder="Lic. María Elena Ramos"
              />
              <VortexInput
                label="Código Patio / Sucursal"
                value={state.fundForm.operatingYardCode}
                onChange={(val) => state.setFundForm({ ...state.fundForm, operatingYardCode: val })}
                placeholder="PATIO-MTY-01"
              />
            </div>

            <VortexInput
              label="Cuenta Mayor Contable *"
              required
              value={state.fundForm.generalLedgerAccount}
              onChange={(val) => state.setFundForm({ ...state.fundForm, generalLedgerAccount: val })}
              placeholder="1105-01-001"
            />

            <VortexTextarea
              label={t('Notas / Observaciones')}
              value={state.fundForm.notes}
              onChange={(val) => state.setFundForm({ ...state.fundForm, notes: val })}
              rows={2}
            />

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="ghost"
                onClick={() => state.setShowFundModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Crear Fondo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.showTransactionModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowTransactionModal(false)}
          title={<>Registrar Movimiento de Caja Chica</>}
          subtitle={<>Captura de comprobante de gasto menor o vale provisional de efectivo</>}
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={operations.handleRegisterTransaction} className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label="Fondo de Caja Chica *"
                value={state.txForm.pettyCashFundId}
                onChange={(val) => state.setTxForm({ ...state.txForm, pettyCashFundId: Number(val) })}
                options={state.funds.map(f => ({
                  value: f.id,
                  label: `${f.fundName} (${f.fundCode}) - Disp: ${formatCurrency(f.currentBalance)}`
                }))}
              />
              <VortexSelect
                label="Tipo de Movimiento *"
                value={state.txForm.transactionType}
                onChange={(val) => state.setTxForm({ ...state.txForm, transactionType: String(val) })}
                options={[
                  { value: 'GASTO_COMPROBADO', label: 'Gasto Comprobado (Factura / Nota)' },
                  { value: 'VALE_PROVISIONAL', label: 'Vale Provisional de Caja' },
                  { value: 'DEVOLUCION_EFECTIVO', label: 'Devolución de Efectivo' }
                ]}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label="Concepto de Gasto *"
                value={state.txForm.expenseCategoryId || ''}
                onChange={(val) => state.setTxForm({ ...state.txForm, expenseCategoryId: Number(val) })}
                options={state.categories.map(c => ({
                  value: c.id,
                  label: `${c.categoryName} (${c.categoryCode})`
                }))}
              />
              <VortexInput
                label="Beneficiario / Responsable *"
                required
                value={state.txForm.beneficiaryName}
                onChange={(val) => state.setTxForm({ ...state.txForm, beneficiaryName: val })}
                placeholder="Juan Pérez (Operador) / Taller de Patio"
              />
            </div>

            <VortexInput
              label="Descripción del Concepto *"
              required
              value={state.txForm.conceptDescription}
              onChange={(val) => state.setTxForm({ ...state.txForm, conceptDescription: val })}
              placeholder={t('Compra de abrazaderas y mangueras para tractocamión TR-101 en patio')}
            />

            <div className="p-3 bg-[var(--vtx-bgSubtle)] border border-[var(--vtx-borderDefault)] rounded-xl space-y-2">
              <span className="font-bold text-[var(--vtx-textPrimary)] text-[11px] block">Detalle de Comprobante Fiscal (CFDI 4.0 / SAT)</span>
              <div className="grid grid-cols-2 gap-3">
                <VortexInput
                  label="RFC Emisor Proveedor"
                  value={state.txForm.supplierRfc}
                  onChange={(val) => state.setTxForm({ ...state.txForm, supplierRfc: val.toUpperCase() })}
                  placeholder="FMA980211XYZ"
                />
                <VortexInput
                  label={t('Razón Social Proveedor')}
                  value={state.txForm.supplierName}
                  onChange={(val) => state.setTxForm({ ...state.txForm, supplierName: val })}
                  placeholder="Ferretería y Refacciones del Norte SA"
                />
              </div>
              <div className="grid grid-cols-2 gap-3">
                <VortexInput
                  label="Folio / Ticket Interno"
                  value={state.txForm.proofTicketFolio}
                  onChange={(val) => state.setTxForm({ ...state.txForm, proofTicketFolio: val })}
                  placeholder="TCK-994812"
                />
                <VortexInput
                  label="UUID SAT (36 caracteres)"
                  value={state.txForm.cfdiUuid}
                  onChange={(val) => state.setTxForm({ ...state.txForm, cfdiUuid: val })}
                  placeholder="6BA7B810-9DAD-11D1-80B4-00C04FD430C8"
                />
              </div>
            </div>

            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                label="Subtotal (MXN) *"
                type="number"
                step={0.01}
                required
                value={state.txForm.subtotal}
                onChange={(val) => {
                  const sub = Number(val);
                  const tax = computeVatAmount(sub);
                  const tot = sub + tax - (state.txForm.retainedTaxAmount || 0);
                  state.setTxForm({ ...state.txForm, subtotal: sub, taxAmount: tax, totalAmount: tot });
                }}
              />
              <VortexInput
                label="IVA 16% (MXN)"
                type="number"
                step={0.01}
                value={state.txForm.taxAmount}
                onChange={(val) => {
                  const tax = Number(val);
                  const tot = state.txForm.subtotal + tax - (state.txForm.retainedTaxAmount || 0);
                  state.setTxForm({ ...state.txForm, taxAmount: tax, totalAmount: tot });
                }}
              />
              <VortexInput
                label="Importe Total (MXN) *"
                type="number"
                step={0.01}
                required
                value={state.txForm.totalAmount}
                onChange={(val) => state.setTxForm({ ...state.txForm, totalAmount: Number(val) })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Unidad Económica (Si aplica)"
                value={state.txForm.unitEconomicNumber}
                onChange={(val) => state.setTxForm({ ...state.txForm, unitEconomicNumber: val.toUpperCase() })}
                placeholder="TRACTO-101"
              />
              <VortexInput
                label="Orden de Trabajo (Si aplica)"
                type="number"
                value={state.txForm.workOrderId || ''}
                onChange={(val) => state.setTxForm({
                  ...state.txForm,
                  workOrderId: val ? Number(val) : undefined,
                  requiresWorkOrder: !!val
                })}
                placeholder={t('Folio OT')}
              />
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="ghost"
                onClick={() => state.setShowTransactionModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Guardar Comprobante
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.showCategoryModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowCategoryModal(false)}
          title={<>Crear Concepto de Gasto Menor</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={operations.handleCreateCategory} className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Código *"
                required
                value={state.categoryForm.categoryCode}
                onChange={(val) => state.setCategoryForm({ ...state.categoryForm, categoryCode: val.toUpperCase() })}
                placeholder="GAS-MAN-01"
              />
              <VortexInput
                label="Monto Máximo (MXN) *"
                type="number"
                required
                min={100}
                value={state.categoryForm.maximumAmountAllowed}
                onChange={(val) => state.setCategoryForm({ ...state.categoryForm, maximumAmountAllowed: Number(val) })}
              />
            </div>

            <VortexInput
              label="Nombre del Concepto *"
              required
              value={state.categoryForm.categoryName}
              onChange={(val) => state.setCategoryForm({ ...state.categoryForm, categoryName: val })}
              placeholder={t('Maniobras Imprevistas de Patio y Estiba')}
            />

            <VortexInput
              label="Cuenta Mayor Contable *"
              required
              value={state.categoryForm.generalLedgerAccount}
              onChange={(val) => state.setCategoryForm({ ...state.categoryForm, generalLedgerAccount: val })}
              placeholder="6001-05-001"
            />

            <div className="space-y-2 pt-2">
              <VortexCheckbox
                label="Requiere Factura CFDI SAT obligatoria"
                checked={state.categoryForm.requiresCfdiProof}
                onChange={(checked) => state.setCategoryForm({ ...state.categoryForm, requiresCfdiProof: checked })}
              />
              <VortexCheckbox
                label="Requiere Autorización Previa de Gerencia"
                checked={state.categoryForm.requiresManagerAuthorization}
                onChange={(checked) => state.setCategoryForm({ ...state.categoryForm, requiresManagerAuthorization: checked })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => state.setShowCategoryModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Crear Concepto
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
