import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import { TripAdvanceState } from './useTripAdvanceState';

interface TripAdvanceVoucherModalsProps {
  state: TripAdvanceState;
  onCreateVoucher: (e: React.FormEvent) => Promise<void>;
  onReviewVoucher: (e: React.FormEvent) => Promise<void>;
  onCreatePreset: (e: React.FormEvent) => Promise<void>;
}

export const TripAdvanceVoucherModals: React.FC<TripAdvanceVoucherModalsProps> = ({
  state,
  onCreateVoucher,
  onReviewVoucher,
  onCreatePreset,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {/* Modal Registrar Comprobante */}
      {state.showCreateVoucherModal && state.selectedAdvance && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowCreateVoucherModal(false)}
          title={`Registrar Comprobante / Gasto (${state.selectedAdvance.advanceFolio})`}
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={onCreateVoucher} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Categoría de Gasto</label>
                <VortexSelect
                  value={state.voucherForm.expenseCategory}
                  onChange={(val) => state.setVoucherForm({ ...state.voucherForm, expenseCategory: val })}
                  options={[
                    { value: 'ALIMENTOS', label: 'Alimentos (LISR Art. 28 Tope $750/día)' },
                    { value: 'HOSPEDAJE', label: 'Hospedaje (Con CFDI SAT)' },
                    { value: 'CASETAS_TAG', label: 'Casetas TAG / Telepeaje' },
                    { value: 'CASETAS_EFECTIVO', label: 'Casetas Efectivo (Comprobante CAPUFE)' },
                    { value: 'DIESEL_EMERGENCIA', label: 'Combustible / Diésel Emergencia' },
                    { value: 'MANIOBRAS_CARGA', label: 'Maniobras y Báscula' },
                    { value: 'REPARACION_LLANTA', label: 'Vulcanizadora / Talachas en Ruta' },
                    { value: 'OTROS_GASTOS', label: 'Otros Gastos Menores' },
                  ]}
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Tipo de Comprobante</label>
                <VortexSelect
                  value={state.voucherForm.isFiscalCfdi ? 'CFDI' : 'NOTA'}
                  onChange={(val) => state.setVoucherForm({ ...state.voucherForm, isFiscalCfdi: val === 'CFDI' })}
                  options={[
                    { value: 'CFDI', label: 'Factura Electrónica CFDI 4.0' },
                    { value: 'NOTA', label: 'Nota de Venta / Ticket Simple' },
                  ]}
                />
              </div>
            </div>

            {state.voucherForm.isFiscalCfdi && (
              <div className="p-3 bg-[var(--vtx-semanticCryoBg)] border border-[var(--vtx-semanticCryoBorder)] rounded-lg space-y-3">
                <div>
                  <label className="block text-xs font-semibold text-[var(--vtx-semanticCryoText)] uppercase mb-1">Folio Fiscal UUID SAT (36 Caracteres)</label>
                  <VortexInput
                    value={state.voucherForm.cfdiUuid || ''}
                    onChange={(val) => state.setVoucherForm({ ...state.voucherForm, cfdiUuid: val })}
                    placeholder="xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx"
                    required
                  />
                </div>
                <div className="grid grid-cols-2 gap-3">
                  <div>
                    <label className="block text-xs font-semibold text-[var(--vtx-semanticCryoText)] uppercase mb-1">{t('RFC Emisor')}</label>
                    <VortexInput
                      value={state.voucherForm.vendorRfc || ''}
                      onChange={(val) => state.setVoucherForm({ ...state.voucherForm, vendorRfc: val.toUpperCase() })}
                      required
                    />
                  </div>
                  <div>
                    <label className="block text-xs font-semibold text-[var(--vtx-semanticCryoText)] uppercase mb-1">Folio Serie Factura</label>
                    <VortexInput
                      value={state.voucherForm.invoiceFolio || ''}
                      onChange={(val) => state.setVoucherForm({ ...state.voucherForm, invoiceFolio: val })}
                    />
                  </div>
                </div>
              </div>
            )}

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Razón Social / Proveedor</label>
                <VortexInput
                  value={state.voucherForm.vendorBusinessName || ''}
                  onChange={(val) => state.setVoucherForm({ ...state.voucherForm, vendorBusinessName: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Fecha Comprobante</label>
                <VortexInput
                  type="date"
                  value={state.voucherForm.expenseDateUtc.split('T')[0]}
                  onChange={(val) => state.setVoucherForm({ ...state.voucherForm, expenseDateUtc: val })}
                  required
                />
              </div>
            </div>

            <div className="grid grid-cols-3 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">{t('Subtotal')}</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  value={String(state.voucherForm.subtotalAmount)}
                  onChange={(val) => {
                    const sub = Number(val) || 0;
                    state.setVoucherForm({
                      ...state.voucherForm,
                      subtotalAmount: sub,
                      totalAmount: sub + state.voucherForm.vatAmount + state.voucherForm.iepsAmount - state.voucherForm.retentionAmount,
                    });
                  }}
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">{t('IVA (16%)')}</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  value={String(state.voucherForm.vatAmount)}
                  onChange={(val) => {
                    const vat = Number(val) || 0;
                    state.setVoucherForm({
                      ...state.voucherForm,
                      vatAmount: vat,
                      totalAmount: state.voucherForm.subtotalAmount + vat + state.voucherForm.iepsAmount - state.voucherForm.retentionAmount,
                    });
                  }}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">{t('Total')}</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  value={String(state.voucherForm.totalAmount)}
                  onChange={(val) => state.setVoucherForm({ ...state.voucherForm, totalAmount: Number(val) || 0 })}
                  required
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">{t('Notas / Justificación')}</label>
              <VortexTextarea
                value={state.voucherForm.notes || ''}
                onChange={(val) => state.setVoucherForm({ ...state.voucherForm, notes: val })}
                rows={2}
              />
            </div>

            <div className="flex justify-end gap-2 pt-2">
              <VortexButton variant="secondary" onClick={() => state.setShowCreateVoucherModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Registrar Comprobante
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {/* Modal Auditar Comprobante */}
      {state.showReviewVoucherModal && state.selectedVoucherForReview && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowReviewVoucherModal(false)}
          title={`Auditoría Fiscal de Comprobante (${state.selectedVoucherForReview.expenseCategory})`}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onReviewVoucher} className="space-y-4">
            <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg text-xs space-y-1">
              <div>Importe: <strong>${state.selectedVoucherForReview.totalAmount.toFixed(2)} {state.selectedVoucherForReview.currency}</strong></div>
              <div>{t('Proveedor:')} {state.selectedVoucherForReview.vendorBusinessName || 'N/A'} ({state.selectedVoucherForReview.vendorRfc || 'Sin RFC'})</div>
              <div>UUID: {state.selectedVoucherForReview.cfdiUuid || 'Comprobante no fiscal'}</div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Resolución de Auditoría</label>
              <VortexSelect
                value={state.reviewForm.reviewStatus}
                onChange={(val) => state.setReviewForm({ ...state.reviewForm, reviewStatus: val })}
                options={[
                  { value: 'APROBADO_AUDITORIA', label: 'Aprobado para deducción y liquidación' },
                  { value: 'OBJETADO_RECHAZADO', label: 'Objetado / Rechazado (No cumple requisitos)' },
                ]}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Auditor Dictaminador</label>
              <VortexInput
                value={state.reviewForm.reviewedBy}
                onChange={(val) => state.setReviewForm({ ...state.reviewForm, reviewedBy: val })}
                required
              />
            </div>

            {state.reviewForm.reviewStatus === 'OBJETADO_RECHAZADO' && (
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-semanticCritText)] uppercase mb-1">Motivo de Objeción</label>
                <VortexTextarea
                  value={state.reviewForm.objectionReason || ''}
                  onChange={(val) => state.setReviewForm({ ...state.reviewForm, objectionReason: val })}
                  rows={2}
                  required
                />
              </div>
            )}

            <div className="flex justify-end gap-2 pt-2">
              <VortexButton variant="secondary" onClick={() => state.setShowReviewVoucherModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                
                {t('Guardar Dictamen')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {/* Modal Crear Tarifa Sugerida */}
      {state.showCreatePresetModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowCreatePresetModal(false)}
          title="Nueva Tarifa Preestablecida de Ruta"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onCreatePreset} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Código Tarifa</label>
                <VortexInput
                  value={state.presetForm.presetCode}
                  onChange={(val) => state.setPresetForm({ ...state.presetForm, presetCode: val })}
                  placeholder="MTY-NLD-T3"
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">{t('Configuración Vehicular')}</label>
                <VortexSelect
                  value={state.presetForm.vehicleConfiguration}
                  onChange={(val) => state.setPresetForm({ ...state.presetForm, vehicleConfiguration: val })}
                  options={[
                    { value: 'T3-S2', label: 'Tractocamión 3 Ejes + Semirremolque 2 Ejes' },
                    { value: 'T3-S3', label: 'Tractocamión 3 Ejes + Semirremolque 3 Ejes' },
                    { value: 'T3-S2-R4', label: 'Doble Semirremolque (Full / T3-S2-R4)' },
                    { value: 'C2', label: 'Camión Rabón (C2)' },
                  ]}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">{t('Origen')}</label>
                <VortexInput
                  value={state.presetForm.routeOrigin}
                  onChange={(val) => state.setPresetForm({ ...state.presetForm, routeOrigin: val })}
                  placeholder="Monterrey, NL"
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">{t('Destino')}</label>
                <VortexInput
                  value={state.presetForm.routeDestination}
                  onChange={(val) => state.setPresetForm({ ...state.presetForm, routeDestination: val })}
                  placeholder="Nuevo Laredo, TAMPS"
                  required
                />
              </div>
            </div>

            <div className="grid grid-cols-3 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Casetas</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  value={String(state.presetForm.suggestedTollsCash)}
                  onChange={(val) => state.setPresetForm({ ...state.presetForm, suggestedTollsCash: Number(val) || 0 })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Diésel Emerg.</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  value={String(state.presetForm.suggestedEmergencyFuel)}
                  onChange={(val) => state.setPresetForm({ ...state.presetForm, suggestedEmergencyFuel: Number(val) || 0 })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Alimentos</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  value={String(state.presetForm.suggestedMealsAndLodging)}
                  onChange={(val) => state.setPresetForm({ ...state.presetForm, suggestedMealsAndLodging: Number(val) || 0 })}
                />
              </div>
            </div>

            <div className="flex justify-end gap-2 pt-2">
              <VortexButton variant="secondary" onClick={() => state.setShowCreatePresetModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Guardar Tarifa
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
