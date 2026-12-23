import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { TripAdvanceState } from './useTripAdvanceState';

interface TripAdvanceRequestModalsProps {
  state: TripAdvanceState;
  onCreateRequest: (e: React.FormEvent) => Promise<void>;
  onAuthorize: (e: React.FormEvent) => Promise<void>;
  onDisburse: (e: React.FormEvent) => Promise<void>;
}

export const TripAdvanceRequestModals: React.FC<TripAdvanceRequestModalsProps> = ({
  state,
  onCreateRequest,
  onAuthorize,
  onDisburse,
}) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && state.authForm.authorizedBy !== sessionAuthorizer) {
      state.setAuthForm({ ...state.authForm, authorizedBy: sessionAuthorizer });
    }
  }, [sessionAuthorizer, state.authForm.authorizedBy]);

  return (
    <>
      {/* Modal Crear Solicitud */}
      {state.showCreateRequestModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowCreateRequestModal(false)}
          title="Nueva Solicitud de Anticipo de Viaje"
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={onCreateRequest} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Folio Asignación</label>
                <VortexInput
                  value={state.newRequest.assignmentOrderFolio}
                  onChange={(val) => state.setNewRequest({ ...state.newRequest, assignmentOrderFolio: val })}
                  placeholder="OA-2026-0001"
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">ID Asignación</label>
                <VortexInput
                  type="number"
                  value={String(state.newRequest.assignmentOrderId || '')}
                  onChange={(val) => state.setNewRequest({ ...state.newRequest, assignmentOrderId: Number(val) || 0 })}
                  required
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">{t('Nombre Operador')}</label>
                <VortexInput
                  value={state.newRequest.operatorName}
                  onChange={(val) => state.setNewRequest({ ...state.newRequest, operatorName: val })}
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">{t('ID Operador')}</label>
                <VortexInput
                  type="number"
                  value={String(state.newRequest.operatorEmployeeId || '')}
                  onChange={(val) => state.setNewRequest({ ...state.newRequest, operatorEmployeeId: Number(val) || 0 })}
                  required
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">{t('Unidad Económica')}</label>
                <VortexInput
                  value={state.newRequest.unitEconomicNumber}
                  onChange={(val) => state.setNewRequest({ ...state.newRequest, unitEconomicNumber: val })}
                  placeholder="TR-101"
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">{t('Ruta')}</label>
                <VortexInput
                  value={state.newRequest.routeName}
                  onChange={(val) => state.setNewRequest({ ...state.newRequest, routeName: val })}
                  placeholder="Monterrey - Nuevo Laredo"
                  required
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">{t('Moneda')}</label>
                <VortexSelect
                  value={state.newRequest.currency}
                  onChange={(val) => state.setNewRequest({ ...state.newRequest, currency: val })}
                  options={[
                    { value: 'MXN', label: 'Pesos Mexicanos (MXN)' },
                    { value: 'USD', label: 'Dólares Americanos (USD)' },
                  ]}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">{t('Tipo de Cambio')}</label>
                <VortexInput
                  type="number"
                  step="0.0001"
                  value={String(state.newRequest.exchangeRate)}
                  onChange={(val) => state.setNewRequest({ ...state.newRequest, exchangeRate: Number(val) || 1 })}
                />
              </div>
            </div>

            <div className="border-t border-[var(--vtx-borderDefault)] pt-3">
              <h4 className="text-xs font-bold text-[var(--vtx-textPrimary)] uppercase mb-2">Desglose de Conceptos de Viáticos</h4>
              <div className="grid grid-cols-3 gap-3">
                <div>
                  <label className="block text-xs text-[var(--vtx-textSecondary)] mb-1">Casetas Efectivo</label>
                  <VortexInput
                    type="number"
                    step="0.01"
                    value={String(state.newRequest.tollCashAmount)}
                    onChange={(val) => state.setNewRequest({ ...state.newRequest, tollCashAmount: Number(val) || 0 })}
                  />
                </div>
                <div>
                  <label className="block text-xs text-[var(--vtx-textSecondary)] mb-1">Combustible Emerg.</label>
                  <VortexInput
                    type="number"
                    step="0.01"
                    value={String(state.newRequest.emergencyFuelAmount)}
                    onChange={(val) => state.setNewRequest({ ...state.newRequest, emergencyFuelAmount: Number(val) || 0 })}
                  />
                </div>
                <div>
                  <label className="block text-xs text-[var(--vtx-textSecondary)] mb-1">Alimentos / Hosp.</label>
                  <VortexInput
                    type="number"
                    step="0.01"
                    value={String(state.newRequest.mealsAndLodgingAmount)}
                    onChange={(val) => state.setNewRequest({ ...state.newRequest, mealsAndLodgingAmount: Number(val) || 0 })}
                  />
                </div>
                <div>
                  <label className="block text-xs text-[var(--vtx-textSecondary)] mb-1">Maniobras Menores</label>
                  <VortexInput
                    type="number"
                    step="0.01"
                    value={String(state.newRequest.minorManeuversAmount)}
                    onChange={(val) => state.setNewRequest({ ...state.newRequest, minorManeuversAmount: Number(val) || 0 })}
                  />
                </div>
                <div>
                  <label className="block text-xs text-[var(--vtx-textSecondary)] mb-1">Reparación Llantas</label>
                  <VortexInput
                    type="number"
                    step="0.01"
                    value={String(state.newRequest.mechanicalTireRepairAmount)}
                    onChange={(val) => state.setNewRequest({ ...state.newRequest, mechanicalTireRepairAmount: Number(val) || 0 })}
                  />
                </div>
                <div>
                  <label className="block text-xs text-[var(--vtx-textSecondary)] mb-1">Permisos Tránsito</label>
                  <VortexInput
                    type="number"
                    step="0.01"
                    value={String(state.newRequest.cityTransitPermitsAmount)}
                    onChange={(val) => state.setNewRequest({ ...state.newRequest, cityTransitPermitsAmount: Number(val) || 0 })}
                  />
                </div>
              </div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">{t('Observaciones')}</label>
              <VortexTextarea
                value={state.newRequest.observations || ''}
                onChange={(val) => state.setNewRequest({ ...state.newRequest, observations: val })}
                rows={2}
                placeholder={t('Motivo o instrucciones de viaje...')}
              />
            </div>

            <div className="flex justify-end gap-2 pt-2">
              <VortexButton variant="secondary" onClick={() => state.setShowCreateRequestModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Guardar Solicitud
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {/* Modal Autorizar */}
      {state.showAuthModal && state.selectedAdvance && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowAuthModal(false)}
          title={`Autorización de Anticipo ${state.selectedAdvance.advanceFolio}`}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onAuthorize} className="space-y-4">
            <div>
              <p className="text-xs text-[var(--vtx-textSecondary)] mb-3">
                Monto Solicitado: <strong>${state.selectedAdvance.totalRequestedAmount.toFixed(2)} {state.selectedAdvance.currency}</strong>
              </p>
              {state.selectedAdvance.requiresDualAuthorization && (
                <div className="p-2 mb-3 bg-[var(--vtx-semanticCryoBg)] border border-[var(--vtx-semanticCryoBorder)] rounded text-xs text-[var(--vtx-semanticCryoText)]">
                  ⚠️ Este anticipo supera el umbral corporativo y requiere doble autorización.
                </div>
              )}
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Monto a Autorizar</label>
              <VortexInput
                type="number"
                step="0.01"
                value={String(state.authForm.authorizedAmount)}
                onChange={(val) => state.setAuthForm({ ...state.authForm, authorizedAmount: Number(val) || 0 })}
                required
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">{t('Autorizado Por')}</label>
              <VortexInput
                readOnly
                disabled
                value={sessionAuthorizer}
                required
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">{t('Comentarios')}</label>
              <VortexTextarea
                value={state.authForm.comments || ''}
                onChange={(val) => state.setAuthForm({ ...state.authForm, comments: val })}
                rows={2}
              />
            </div>

            <div className="flex justify-end gap-2 pt-2">
              <VortexButton variant="secondary" onClick={() => state.setShowAuthModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Aprobar Anticipo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {/* Modal Dispersar */}
      {state.showDisburseModal && state.selectedAdvance && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowDisburseModal(false)}
          title={`Registrar Dispersión ${state.selectedAdvance.advanceFolio}`}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onDisburse} className="space-y-4">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">{t('Método de Dispersión')}</label>
              <VortexSelect
                value={state.disburseForm.disbursementMethod}
                onChange={(val) => state.setDisburseForm({ ...state.disburseForm, disbursementMethod: val })}
                options={[
                  { value: 'TARJETA_VIATICOS', label: 'Tarjeta Corporativa de Viáticos (Edenred / SiVale)' },
                  { value: 'SPEI_TRANSFER', label: 'Transferencia Electrónica Interbancaria (SPEI)' },
                  { value: 'VALES_COMBUSTIBLE', label: 'Monedero Electrónico Combustible' },
                  { value: 'EFECTIVO_CAJA_CHICA', label: 'Efectivo Caja Chica' },
                ]}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Banco / Proveedor</label>
                <VortexInput
                  value={state.disburseForm.providerOrBankName}
                  onChange={(val) => state.setDisburseForm({ ...state.disburseForm, providerOrBankName: val })}
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">{t('Monto a Dispersar')}</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  value={String(state.disburseForm.disbursedAmount)}
                  onChange={(val) => state.setDisburseForm({ ...state.disburseForm, disbursedAmount: Number(val) || 0 })}
                  required
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">CLABE / Tarjeta Destino</label>
              <VortexInput
                value={state.disburseForm.recipientClabeOrCard}
                onChange={(val) => state.setDisburseForm({ ...state.disburseForm, recipientClabeOrCard: val })}
                placeholder={t('18 dígitos o 16 de tarjeta')}
                required
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Folio de Rastreo Bancario (SPEI / Tracking)</label>
              <VortexInput
                value={state.disburseForm.transactionTrackingFolio || ''}
                onChange={(val) => state.setDisburseForm({ ...state.disburseForm, transactionTrackingFolio: val })}
                placeholder={t('Clave de rastreo Banxico...')}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Dispersado Por</label>
              <VortexInput
                value={state.disburseForm.disbursedBy}
                onChange={(val) => state.setDisburseForm({ ...state.disburseForm, disbursedBy: val })}
                required
              />
            </div>

            <div className="flex justify-end gap-2 pt-2">
              <VortexButton variant="secondary" onClick={() => state.setShowDisburseModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Aplicar Dispersión
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
