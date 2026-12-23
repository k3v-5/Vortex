import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import { TravelExpenseVoucherAuditState } from './useTravelExpenseVoucherAuditState';

interface TravelExpenseVoucherAuditModalsProps {
  state: TravelExpenseVoucherAuditState;
  onCreateVoucher: (e: React.FormEvent) => Promise<void>;
  onAddDetail: (e: React.FormEvent) => Promise<void>;
}

export const TravelExpenseVoucherAuditModals: React.FC<TravelExpenseVoucherAuditModalsProps> = ({
  state,
  onCreateVoucher,
  onAddDetail,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={state.isNewVoucherModalOpen}
        onClose={() => state.setIsNewVoucherModalOpen(false)}
        title="Nueva Solicitud de Viáticos de Viaje"
      >
        <form onSubmit={onCreateVoucher} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Operador / Empleado
              </label>
              <VortexInput
                required
                value={state.newVoucherForm.employeeFullName}
                onChange={(val) =>
                  state.setNewVoucherForm({ ...state.newVoucherForm, employeeFullName: val })
                }
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Código Empleado
              </label>
              <VortexInput
                required
                value={state.newVoucherForm.employeeCode}
                onChange={(val) =>
                  state.setNewVoucherForm({ ...state.newVoucherForm, employeeCode: val })
                }
              />
            </div>
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                
                {t('Folio de Viaje')}
              </label>
              <VortexInput
                required
                value={state.newVoucherForm.tripFolio}
                onChange={(val) =>
                  state.setNewVoucherForm({ ...state.newVoucherForm, tripFolio: val })
                }
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Unidad / Tracto
              </label>
              <VortexInput
                required
                value={state.newVoucherForm.vehicleCode}
                onChange={(val) =>
                  state.setNewVoucherForm({ ...state.newVoucherForm, vehicleCode: val })
                }
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Destino y Ruta
            </label>
            <VortexInput
              required
              value={state.newVoucherForm.destination}
              onChange={(val) =>
                state.setNewVoucherForm({ ...state.newVoucherForm, destination: val })
              }
            />
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Importe Solicitado ($ MXN)
              </label>
              <VortexInput
                type="number"
                step="0.01"
                required
                value={String(state.newVoucherForm.requestedAmount)}
                onChange={(val) =>
                  state.setNewVoucherForm({
                    ...state.newVoucherForm,
                    requestedAmount: parseFloat(val) || 0,
                  })
                }
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Fecha Estimada Retorno
              </label>
              <VortexInput
                type="date"
                value={state.newVoucherForm.returnDate}
                onChange={(val) =>
                  state.setNewVoucherForm({ ...state.newVoucherForm, returnDate: val })
                }
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Propósito y Justificación del Viaje
            </label>
            <VortexTextarea
              rows={2}
              required
              value={state.newVoucherForm.purpose}
              onChange={(val) =>
                state.setNewVoucherForm({ ...state.newVoucherForm, purpose: val })
              }
            />
          </div>

          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => state.setIsNewVoucherModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Generar Solicitud
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={state.isAddDetailModalOpen}
        onClose={() => state.setIsAddDetailModalOpen(false)}
        title="Registrar Partida de Gasto / Factura SAT"
      >
        <form onSubmit={onAddDetail} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Tipo de Comprobante
              </label>
              <VortexSelect
                value={state.newDetailForm.documentType}
                onChange={(val) =>
                  state.setNewDetailForm({ ...state.newDetailForm, documentType: val })
                }
                options={[
                  { value: 'FACTURA_SAT', label: 'Factura Electrónica SAT (CFDI 4.0)' },
                  { value: 'TICKET', label: 'Ticket de Caseta / Peaje' },
                  { value: 'COMPROBANTE_SIMPLIFICADO', label: 'Nota de Remisión / Comprobante Simple' },
                ]}
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Categoría de Gasto
              </label>
              <VortexSelect
                value={state.newDetailForm.expenseCategory}
                onChange={(val) =>
                  state.setNewDetailForm({ ...state.newDetailForm, expenseCategory: val })
                }
                options={[
                  { value: 'COMBUSTIBLE', label: 'Combustible (Diésel / Gasolina)' },
                  { value: 'CASETA_PEAJE', label: 'Casetas de Peaje / Tag' },
                  { value: 'ALIMENTOS', label: 'Alimentos y Viáticos Operador' },
                  { value: 'HOSPEDAJE', label: 'Hospedaje y Alojamiento' },
                  { value: 'MANTENIMIENTO_EMERGENCIA', label: 'Mantenimiento de Emergencia en Ruta' },
                  { value: 'MANIOBRAS', label: 'Maniobras y Desenganche' },
                ]}
              />
            </div>
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Folio Comprobante
              </label>
              <VortexInput
                required
                value={state.newDetailForm.documentFolio}
                onChange={(val) =>
                  state.setNewDetailForm({ ...state.newDetailForm, documentFolio: val })
                }
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                
                {t('Serie')}
              </label>
              <VortexInput
                value={state.newDetailForm.documentSeries}
                onChange={(val) =>
                  state.setNewDetailForm({ ...state.newDetailForm, documentSeries: val })
                }
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Fecha del Comprobante
              </label>
              <VortexInput
                type="date"
                required
                value={state.newDetailForm.documentDate}
                onChange={(val) =>
                  state.setNewDetailForm({ ...state.newDetailForm, documentDate: val })
                }
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              UUID Fiscal SAT (36 caracteres)
            </label>
            <VortexInput
              placeholder="XXXXXXXX-XXXX-XXXX-XXXX-XXXXXXXXXXXX"
              value={state.newDetailForm.fiscalUuid}
              onChange={(val) =>
                state.setNewDetailForm({ ...state.newDetailForm, fiscalUuid: val })
              }
            />
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                RFC Emisor Proveedor
              </label>
              <VortexInput
                value={state.newDetailForm.supplierRfc}
                onChange={(val) =>
                  state.setNewDetailForm({ ...state.newDetailForm, supplierRfc: val })
                }
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Nombre / Razón Social Emisor
              </label>
              <VortexInput
                value={state.newDetailForm.supplierName}
                onChange={(val) =>
                  state.setNewDetailForm({ ...state.newDetailForm, supplierName: val })
                }
              />
            </div>
          </div>

          <div className="grid grid-cols-2 sm:grid-cols-4 gap-3 bg-[var(--vtx-bgElevated)] p-3 rounded-lg border border-[var(--vtx-borderDefault)]">
            <div>
              <label className="block text-[11px] font-medium text-[var(--vtx-textSecondary)] mb-1">
                
                {t('Subtotal ($)')}
              </label>
              <VortexInput
                type="number"
                step="0.01"
                required
                value={String(state.newDetailForm.subtotalAmount)}
                onChange={(val) => {
                  const sub = parseFloat(val) || 0;
                  const vat = +(sub * (state.newDetailForm.vatPercentage / 100)).toFixed(2);
                  state.setNewDetailForm({
                    ...state.newDetailForm,
                    subtotalAmount: sub,
                    vatAmount: vat,
                    netTotalAmount: +(sub + vat).toFixed(2),
                  });
                }}
              />
            </div>

            <div>
              <label className="block text-[11px] font-medium text-[var(--vtx-textSecondary)] mb-1">
                IVA ($)
              </label>
              <VortexInput
                type="number"
                step="0.01"
                value={String(state.newDetailForm.vatAmount)}
                onChange={(val) => {
                  const vat = parseFloat(val) || 0;
                  state.setNewDetailForm({
                    ...state.newDetailForm,
                    vatAmount: vat,
                    netTotalAmount: +(state.newDetailForm.subtotalAmount + vat).toFixed(2),
                  });
                }}
              />
            </div>

            <div>
              <label className="block text-[11px] font-medium text-[var(--vtx-textSecondary)] mb-1">
                IVA Ret. ($)
              </label>
              <VortexInput
                type="number"
                step="0.01"
                value={String(state.newDetailForm.vatRetainedAmount)}
                onChange={(val) =>
                  state.setNewDetailForm({
                    ...state.newDetailForm,
                    vatRetainedAmount: parseFloat(val) || 0,
                  })
                }
              />
            </div>

            <div>
              <label className="block text-[11px] font-medium text-[var(--vtx-textSecondary)] mb-1">
                Total Neto ($)
              </label>
              <VortexInput
                type="number"
                step="0.01"
                required
                value={String(state.newDetailForm.netTotalAmount)}
                onChange={(val) =>
                  state.setNewDetailForm({
                    ...state.newDetailForm,
                    netTotalAmount: parseFloat(val) || 0,
                  })
                }
              />
            </div>
          </div>

          <div>
            <VortexCheckbox
              label="Gasto Deducible para ISR conforme al Artículo 28 LISR"
              checked={state.newDetailForm.isTaxDeductible}
              onChange={(checked) =>
                state.setNewDetailForm({ ...state.newDetailForm, isTaxDeductible: checked })
              }
            />
          </div>

          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => state.setIsAddDetailModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              
              {t('Guardar Partida')}
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
