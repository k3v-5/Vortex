import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { TripCashAdvanceState } from './useTripCashAdvanceState';

interface TripCashAdvanceModalsProps {
  state: TripCashAdvanceState;
  onRequestAdvance: (e: React.FormEvent) => Promise<void>;
  onAuthorizeAdvance: (approve: boolean) => Promise<void>;
}

export const TripCashAdvanceModals: React.FC<TripCashAdvanceModalsProps> = ({
  state,
  onRequestAdvance,
  onAuthorizeAdvance,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {/* Modal Nuevo Anticipo a Operador */}
      {state.isNewAdvanceModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setIsNewAdvanceModalOpen(false)}
          title="Solicitud de Anticipo Operativo de Viaje"
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={onRequestAdvance} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">ID Orden de Asignación</label>
                <VortexInput
                  type="number"
                  required
                  value={String(state.advanceForm.assignmentOrderId || '')}
                  onChange={(val) => state.setAdvanceForm({ ...state.advanceForm, assignmentOrderId: Number(val) })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Referencia de Viaje / Ruta</label>
                <VortexInput
                  required
                  value={state.advanceForm.tripReference}
                  onChange={(val) => state.setAdvanceForm({ ...state.advanceForm, tripReference: val })}
                  placeholder="VIAJE-2026-XXXX"
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('ID Operador')}</label>
                <VortexInput
                  type="number"
                  required
                  value={String(state.advanceForm.operatorId || '')}
                  onChange={(val) => state.setAdvanceForm({ ...state.advanceForm, operatorId: Number(val) })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Nombre Completo del Operador</label>
                <VortexInput
                  required
                  value={state.advanceForm.operatorName}
                  onChange={(val) => state.setAdvanceForm({ ...state.advanceForm, operatorName: val })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Importe Solicitado</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  required
                  value={String(state.advanceForm.amount || '')}
                  onChange={(val) => state.setAdvanceForm({ ...state.advanceForm, amount: Number(val) })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Método Dispersión</label>
                <VortexSelect
                  value={state.advanceForm.disbursementMethod}
                  onChange={(val) => state.setAdvanceForm({ ...state.advanceForm, disbursementMethod: val })}
                  options={[
                    { value: 'SPEI', label: 'SPEI (Transferencia Interbancaria)' },
                    { value: 'CARD', label: 'Tarjeta Viáticos / Monedero Edenred' },
                    { value: 'CASH', label: 'Efectivo en Caja de Patio' },
                  ]}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('Banco Receptor')}</label>
                <VortexInput
                  value={state.advanceForm.recipientBank || ''}
                  onChange={(val) => state.setAdvanceForm({ ...state.advanceForm, recipientBank: val })}
                  placeholder="BBVA / Santander / Banorte"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Cuenta / CLABE</label>
                <VortexInput
                  value={state.advanceForm.recipientAccount || ''}
                  onChange={(val) => state.setAdvanceForm({ ...state.advanceForm, recipientAccount: val })}
                  placeholder={t('18 dígitos o 16 de tarjeta')}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Flete Estimado Total</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  value={String(state.advanceForm.estimatedFreightAmount || '')}
                  onChange={(val) => state.setAdvanceForm({ ...state.advanceForm, estimatedFreightAmount: Number(val) })}
                  placeholder={t('Base para validación de tope %')}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('Moneda')}</label>
                <VortexSelect
                  value={state.advanceForm.currency}
                  onChange={(val) => state.setAdvanceForm({ ...state.advanceForm, currency: val })}
                  options={[
                    { value: 'MXN', label: 'MXN - Peso Mexicano' },
                    { value: 'USD', label: 'USD - Dólar Americano' },
                  ]}
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Observaciones / Justificación de Ruta</label>
              <VortexTextarea
                rows={2}
                value={state.advanceForm.notes || ''}
                onChange={(val) => state.setAdvanceForm({ ...state.advanceForm, notes: val })}
              />
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => state.setIsNewAdvanceModalOpen(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Registrar Solicitud
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {/* Modal Autorizar / Rechazar */}
      {state.isAuthorizeAdvanceModalOpen && state.selectedAdvanceForAuth && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setIsAuthorizeAdvanceModalOpen(false)}
          title={`Dictamen de Anticipo: ${state.selectedAdvanceForAuth.advanceNumber}`}
          maxWidthClass="max-w-md"
        >
          <div className="space-y-4">
            <div className="bg-[var(--vtx-bgElevated)] p-3 rounded text-sm space-y-1">
              <div><strong>{t('Operador:')}</strong> {state.selectedAdvanceForAuth.operatorName}</div>
              <div><strong>Importe:</strong> ${state.selectedAdvanceForAuth.amount.toLocaleString()} {state.selectedAdvanceForAuth.currency}</div>
              <div><strong>{t('Viaje:')}</strong> {state.selectedAdvanceForAuth.tripReference}</div>
              <div><strong>Método:</strong> {state.selectedAdvanceForAuth.disbursementMethod} ({state.selectedAdvanceForAuth.recipientBank || 'N/A'})</div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Motivo / Observaciones (Requerido para Rechazo)</label>
              <VortexTextarea
                rows={3}
                value={state.authReason}
                onChange={(val) => state.setAuthReason(val)}
                placeholder={t('Indique justificación operativa...')}
              />
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => state.setIsAuthorizeAdvanceModalOpen(false)}
              >
                
                {t('Cerrar')}
              </VortexButton>
              <VortexButton
                variant="danger"
                onClick={() => onAuthorizeAdvance(false)}
              >
                
                {t('Rechazar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                onClick={() => onAuthorizeAdvance(true)}
              >
                Aprobar Anticipo
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {/* Modal Vale Digital */}
      {state.isVoucherModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setIsVoucherModalOpen(false)}
          title="Vale Digital de Anticipo Operativo"
          maxWidthClass="max-w-2xl"
        >
          <div className="space-y-4">
            <pre className="p-4 bg-[var(--vtx-bgSurface)] text-[var(--vtx-semanticOkText)] font-mono text-xs rounded-lg overflow-x-auto whitespace-pre-wrap leading-relaxed">
              {state.voucherText}
            </pre>
            <div className="flex justify-end pt-2 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => state.setIsVoucherModalOpen(false)}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
