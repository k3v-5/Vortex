import React from 'react';
import { CheckCircle2 } from 'lucide-react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { TravelExpensesState } from './useTravelExpensesState';
import {
  TravelExpenseCategory,
  ExpenseDocumentType,
} from '../../types/modular-engine';

interface TravelExpensesVoucherModalsProps {
  state: TravelExpensesState;
  onRegisterVoucher: (e: React.FormEvent) => Promise<void>;
  onLiquidateAdvance: (e: React.FormEvent) => Promise<void>;
}

export const TravelExpensesVoucherModals: React.FC<TravelExpensesVoucherModalsProps> = ({
  state,
  onRegisterVoucher,
  onLiquidateAdvance,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {state.isVoucherModalOpen && state.selectedAdvance && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setIsVoucherModalOpen(false)}
          title={`Registrar Comprobante - ${state.selectedAdvance.folio}`}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onRegisterVoucher} className="space-y-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Concepto de Gasto</label>
              <VortexInput
                required
                value={state.voucherForm.expenseConceptName}
                onChange={(val) =>
                  state.setVoucherForm({ ...state.voucherForm, expenseConceptName: val })
                }
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">{t('Categoría')}</label>
                <VortexSelect
                  value={String(state.voucherForm.category)}
                  onChange={(val) =>
                    state.setVoucherForm({ ...state.voucherForm, category: parseInt(val) })
                  }
                  options={[
                    { value: String(TravelExpenseCategory.Combustible), label: 'Combustible' },
                    { value: String(TravelExpenseCategory.CasetasPeaje), label: 'Casetas Peaje' },
                    { value: String(TravelExpenseCategory.AlimentosHospedaje), label: 'Alimentos / Hotel' },
                    { value: String(TravelExpenseCategory.ManiobrasCarga), label: 'Maniobras' },
                    { value: String(TravelExpenseCategory.PensionesPatio), label: 'Pensión Patio' },
                    { value: String(TravelExpenseCategory.Otros), label: 'Otros' },
                  ]}
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">{t('Tipo de Documento')}</label>
                <VortexSelect
                  value={String(state.voucherForm.documentType)}
                  onChange={(val) =>
                    state.setVoucherForm({ ...state.voucherForm, documentType: parseInt(val) })
                  }
                  options={[
                    { value: String(ExpenseDocumentType.CfdiFactura), label: 'Factura CFDI 4.0' },
                    { value: String(ExpenseDocumentType.TicketFiscal), label: 'Ticket Fiscal' },
                    { value: String(ExpenseDocumentType.ReciboSinComprobante), label: 'Recibo Simple' },
                  ]}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">{t('RFC Proveedor')}</label>
                <VortexInput
                  value={state.voucherForm.vendorRfc}
                  onChange={(val) =>
                    state.setVoucherForm({ ...state.voucherForm, vendorRfc: val })
                  }
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Folio / Ticket</label>
                <VortexInput
                  value={state.voucherForm.documentFolio}
                  onChange={(val) =>
                    state.setVoucherForm({ ...state.voucherForm, documentFolio: val })
                  }
                />
              </div>
            </div>

            {state.voucherForm.documentType === ExpenseDocumentType.CfdiFactura && (
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">UUID SAT (Folio Fiscal Digital)</label>
                <VortexInput
                  value={state.voucherForm.fiscalUuid}
                  onChange={(val) =>
                    state.setVoucherForm({ ...state.voucherForm, fiscalUuid: val })
                  }
                  placeholder="xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx"
                />
              </div>
            )}

            <div className="grid grid-cols-3 gap-3">
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">{t('Subtotal')}</label>
                <VortexInput
                  type="number"
                  step={0.01}
                  value={String(state.voucherForm.subtotalAmount)}
                  onChange={(val) => {
                    const sub = parseFloat(val) || 0;
                    state.setVoucherForm({
                      ...state.voucherForm,
                      subtotalAmount: sub,
                      totalAmount: sub + state.voucherForm.taxAmount,
                    });
                  }}
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">IVA 16%</label>
                <VortexInput
                  type="number"
                  step={0.01}
                  value={String(state.voucherForm.taxAmount)}
                  onChange={(val) => {
                    const tax = parseFloat(val) || 0;
                    state.setVoucherForm({
                      ...state.voucherForm,
                      taxAmount: tax,
                      totalAmount: state.voucherForm.subtotalAmount + tax,
                    });
                  }}
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Total (MXN)</label>
                <VortexInput
                  type="number"
                  step={0.01}
                  value={String(state.voucherForm.totalAmount)}
                  onChange={(val) =>
                    state.setVoucherForm({
                      ...state.voucherForm,
                      totalAmount: parseFloat(val) || 0,
                    })
                  }
                />
              </div>
            </div>

            <div className="pt-2">
              <VortexCheckbox
                label="Comprobante Deducible conforme a la LISR"
                checked={state.voucherForm.isDeductible}
                onChange={(checked) =>
                  state.setVoucherForm({ ...state.voucherForm, isDeductible: checked })
                }
              />
            </div>

            {!state.voucherForm.isDeductible && (
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Causa de No Deducibilidad</label>
                <VortexInput
                  required
                  value={state.voucherForm.nonDeductibleReason || ''}
                  onChange={(val) =>
                    state.setVoucherForm({ ...state.voucherForm, nonDeductibleReason: val })
                  }
                  placeholder={t('Ej. Sin factura fiscal / ticket de caseta extraviado')}
                />
              </div>
            )}

            <div className="flex justify-end gap-3 pt-4 border-t">
              <VortexButton
                type="button"
                variant="secondary"
                size="sm"
                onClick={() => state.setIsVoucherModalOpen(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="success" size="sm">
                Guardar Comprobante
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.isLiquidateModalOpen && state.selectedAdvance && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setIsLiquidateModalOpen(false)}
          title={`Liquidación Final - ${state.selectedAdvance.folio}`}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onLiquidateAdvance} className="space-y-4">
            <div className="bg-[var(--vtx-bgElevated)] p-4 rounded-lg space-y-2 border border-[var(--vtx-borderDefault)] text-sm">
              <div className="flex justify-between">
                <span className="text-[var(--vtx-textMuted)]">Total Dispersado:</span>
                <span className="font-semibold text-[var(--vtx-semanticCryoText)]">
                  ${state.selectedAdvance.disbursedAmount.toFixed(2)}
                </span>
              </div>
              <div className="flex justify-between">
                <span className="text-[var(--vtx-textMuted)]">Gastos Comprobados:</span>
                <span className="font-semibold text-[var(--vtx-semanticOkText)]">
                  ${state.selectedAdvance.totalVoucherExpenses.toFixed(2)}
                </span>
              </div>
              <div className="flex justify-between pt-2 border-t font-bold">
                <span>Saldo de Liquidación:</span>
                <span
                  className={
                    state.selectedAdvance.balanceDifference >= 0
                      ? 'text-[var(--vtx-semanticOkText)]'
                      : 'text-[var(--vtx-semanticCritText)]'
                  }
                >
                  ${state.selectedAdvance.balanceDifference.toFixed(2)}{' '}
                  {state.selectedAdvance.balanceDifference >= 0
                    ? '(A favor Empresa)'
                    : '(A favor Operador)'}
                </span>
              </div>
            </div>

            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Fecha de Retorno Efectivo</label>
              <VortexInput
                type="date"
                required
                value={state.liquidateForm.actualReturnDateUtc}
                onChange={(val) =>
                  state.setLiquidateForm({ ...state.liquidateForm, actualReturnDateUtc: val })
                }
              />
            </div>

            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Auditor de Liquidación</label>
              <VortexInput
                required
                value={state.liquidateForm.liquidatedBy}
                onChange={(val) =>
                  state.setLiquidateForm({ ...state.liquidateForm, liquidatedBy: val })
                }
              />
            </div>

            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Notas de Cierre</label>
              <VortexTextarea
                rows={2}
                value={state.liquidateForm.notes || ''}
                onChange={(val) =>
                  state.setLiquidateForm({ ...state.liquidateForm, notes: val })
                }
              />
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t">
              <VortexButton
                type="button"
                variant="secondary"
                size="sm"
                onClick={() => state.setIsLiquidateModalOpen(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="success" size="sm">
                <CheckCircle2 className="w-4 h-4 mr-2" />
                Cerrar y Liquidar
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
