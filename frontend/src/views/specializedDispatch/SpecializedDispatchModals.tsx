import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
  useVortexTheme,
 useVortexI18n, } from '../../components/vortex';
import type { useSpecializedDispatchState } from './useSpecializedDispatchState';
import type { useSpecializedDispatchOperations } from './useSpecializedDispatchOperations';

export interface SpecializedDispatchModalsProps {
  state: ReturnType<typeof useSpecializedDispatchState>;
  ops: ReturnType<typeof useSpecializedDispatchOperations>;
}

export const SpecializedDispatchModals: React.FC<SpecializedDispatchModalsProps> = ({ state, ops }) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const {
    showDispatchModal,
    setShowDispatchModal,
    dispatchForm,
    setDispatchForm,
    showReturnModal,
    setShowReturnModal,
    returnForm,
    setReturnForm,
    showAuthorizeReturnModal,
    setShowAuthorizeReturnModal,
    authReturnId,
    setAuthReturnId,
    authReturnForm,
    setAuthReturnForm,
    showSpecialRouteModal,
    setShowSpecialRouteModal,
    routeForm,
    setRouteForm,
    actionLoading,
  } = state;

  const {
    handleCreateDispatch,
    handleCreateReturn,
    handleAuthorizeReturn,
    handleCreateSpecialRoute,
  } = ops;

  return (
    <>
      {showDispatchModal && (
        <VortexModal
          isOpen={showDispatchModal}
          onClose={() => setShowDispatchModal(false)}
          title="Programar Despacho Operativo Especializado"
          tokens={tokens}
        >
          <form onSubmit={handleCreateDispatch} className="flex flex-col gap-4">
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <VortexInput
                label="Referencia de Viaje"
                type="text"
                required
                value={dispatchForm.tripReference}
                onChange={(val) => setDispatchForm({ ...dispatchForm, tripReference: val })}
                placeholder="Ej. VIAJE-EXP-2026-09"
              />

              <VortexSelect
                label="Tipo de Despacho"
                value={dispatchForm.dispatchType}
                onChange={(val) => setDispatchForm({ ...dispatchForm, dispatchType: val })}
                options={[
                  { value: 'AGRUPACION', label: 'Agrupación Multiparada' },
                  { value: 'ACUERDO', label: 'Acuerdo Comercial Especial' },
                  { value: 'EXPRESS', label: 'Servicio Express / Paquetería' },
                  { value: 'MAQUINARIA', label: 'Maquinaria Pesada' },
                  { value: 'CONTENEDOR', label: 'Portacontenedores' },
                ]}
              />

              <VortexInput
                label={t('Cliente')}
                type="text"
                required
                value={dispatchForm.customerName}
                onChange={(val) => setDispatchForm({ ...dispatchForm, customerName: val })}
                placeholder="Nombre de empresa cliente"
              />

              <VortexInput
                label={t('No. Económico Unidad')}
                type="text"
                value={dispatchForm.unitEconomicNumber || ''}
                onChange={(val) => setDispatchForm({ ...dispatchForm, unitEconomicNumber: val })}
                placeholder="Ej. TR-104"
              />

              <VortexInput
                label="Origen de Carga"
                type="text"
                required
                value={dispatchForm.originLocation}
                onChange={(val) => setDispatchForm({ ...dispatchForm, originLocation: val })}
                placeholder={t('Ciudad o instalación de salida')}
              />

              <VortexInput
                label="Destino de Entrega"
                type="text"
                required
                value={dispatchForm.destinationLocation}
                onChange={(val) => setDispatchForm({ ...dispatchForm, destinationLocation: val })}
                placeholder={t('Ciudad o instalación de llegada')}
              />
            </div>

            <div className="flex justify-end gap-2 pt-4 border-t" style={{ borderColor: tokens.borderDefault }}>
              <VortexButton variant="ghost" onClick={() => setShowDispatchModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit" loading={actionLoading} disabled={actionLoading}>
                {actionLoading ? 'Programando...' : 'Programar Despacho'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showReturnModal && (
        <VortexModal
          isOpen={showReturnModal}
          onClose={() => setShowReturnModal(false)}
          title="Programar Retorno Operativo y Logística Inversa"
          tokens={tokens}
        >
          <form onSubmit={handleCreateReturn} className="flex flex-col gap-4">
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <VortexInput
                label="Viaje de Origen"
                type="text"
                required
                value={returnForm.originalTripReference}
                onChange={(val) => setReturnForm({ ...returnForm, originalTripReference: val })}
                placeholder="Ej. VIAJE-ORIG-4401"
              />

              <VortexSelect
                label="Tipo de Retorno"
                value={returnForm.returnType}
                onChange={(val) => setReturnForm({ ...returnForm, returnType: val })}
                options={[
                  { value: 'MERCANCIA', label: 'Devolución de Mercancía' },
                  { value: 'VACIO', label: 'Retorno de Unidad Vacía' },
                  { value: 'EMPAQUE', label: 'Retorno de Contenedor / Empaque' },
                  { value: 'RECHAZO_PARCIAL', label: 'Rechazo Parcial en Destino' },
                ]}
              />

              <VortexInput
                label={t('Cliente')}
                type="text"
                required
                value={returnForm.customerName}
                onChange={(val) => setReturnForm({ ...returnForm, customerName: val })}
                placeholder={t('Cliente remitente')}
              />

              <VortexInput
                label="Convenio / Acuerdo Retorno"
                type="text"
                value={returnForm.agreementNumber || ''}
                onChange={(val) => setReturnForm({ ...returnForm, agreementNumber: val })}
                placeholder={t('Ej. CONV-RET-880')}
              />

              <VortexInput
                label="Origen de Recolección"
                type="text"
                required
                value={returnForm.originLocation}
                onChange={(val) => setReturnForm({ ...returnForm, originLocation: val })}
                placeholder="Patio de recolección"
              />

              <VortexInput
                label="Destino de Devolución"
                type="text"
                required
                value={returnForm.destinationLocation}
                onChange={(val) => setReturnForm({ ...returnForm, destinationLocation: val })}
                placeholder={t('Base o planta destino')}
              />

              <VortexInput
                label="Tramos Invertidos"
                type="number"
                min="1"
                value={returnForm.invertedSegmentsCount}
                onChange={(val) => setReturnForm({ ...returnForm, invertedSegmentsCount: parseInt(val) || 1 })}
              />

              <VortexInput
                label={t('Distancia Total (km)')}
                type="number"
                min="0"
                value={returnForm.totalDistanceKm}
                onChange={(val) => setReturnForm({ ...returnForm, totalDistanceKm: parseFloat(val) || 0 })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-4 border-t" style={{ borderColor: tokens.borderDefault }}>
              <VortexButton variant="ghost" onClick={() => setShowReturnModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit" loading={actionLoading} disabled={actionLoading}>
                {actionLoading ? 'Registrando...' : 'Registrar Retorno'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showAuthorizeReturnModal && (
        <VortexModal
          isOpen={showAuthorizeReturnModal}
          onClose={() => setShowAuthorizeReturnModal(false)}
          title={t('Autorización de Retorno por Supervisor')}
          tokens={tokens}
        >
          <form onSubmit={handleAuthorizeReturn} className="flex flex-col gap-4">
            <VortexInput
              label="ID de Orden de Retorno"
              type="number"
              min="1"
              required
              value={authReturnId}
              onChange={(val) => setAuthReturnId(parseInt(val) || 1)}
            />

            <VortexInput
              label="Código de Autorización de Supervisor"
              type="text"
              required
              value={authReturnForm.authorizationCode}
              onChange={(val) => setAuthReturnForm({ ...authReturnForm, authorizationCode: val })}
              placeholder="Ej. SUP-AUTH-9921"
            />

            <VortexTextarea
              label="Notas y Observaciones"
              rows={3}
              value={authReturnForm.notes || ''}
              onChange={(val) => setAuthReturnForm({ ...authReturnForm, notes: val })}
              placeholder={t('Motivo de aprobación o acuerdos con cliente')}
            />

            <div className="flex justify-end gap-2 pt-4 border-t" style={{ borderColor: tokens.borderDefault }}>
              <VortexButton variant="ghost" onClick={() => setShowAuthorizeReturnModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit" loading={actionLoading} disabled={actionLoading}>
                {actionLoading ? 'Autorizando...' : 'Autorizar Retorno'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showSpecialRouteModal && (
        <VortexModal
          isOpen={showSpecialRouteModal}
          onClose={() => setShowSpecialRouteModal(false)}
          title={t('Alta de Ruta Especial y Parámetros Diesel')}
          tokens={tokens}
        >
          <form onSubmit={handleCreateSpecialRoute} className="flex flex-col gap-4">
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <VortexInput
                label="Código de Ruta"
                type="text"
                required
                value={routeForm.routeCode}
                onChange={(val) => setRouteForm({ ...routeForm, routeCode: val })}
                placeholder="Ej. RTE-ESP-MTY-LAR"
              />

              <VortexInput
                label="Nombre de la Ruta"
                type="text"
                required
                value={routeForm.routeName}
                onChange={(val) => setRouteForm({ ...routeForm, routeName: val })}
                placeholder="Ej. Monterrey - Colombia Express"
              />

              <VortexInput
                label={t('Ciudad Destino')}
                type="text"
                required
                value={routeForm.destinationCity}
                onChange={(val) => setRouteForm({ ...routeForm, destinationCity: val })}
                placeholder={t('Ciudad destino')}
              />

              <VortexInput
                label="Kilómetros Totales"
                type="number"
                min="1"
                required
                value={routeForm.totalKilometers}
                onChange={(val) => setRouteForm({ ...routeForm, totalKilometers: parseFloat(val) || 1 })}
              />

              <VortexInput
                label="Peajes Estimados ($ MXN)"
                type="number"
                min="0"
                value={routeForm.estimatedTollCost}
                onChange={(val) => setRouteForm({ ...routeForm, estimatedTollCost: parseFloat(val) || 0 })}
              />

              <VortexInput
                label="Rendimiento Benchmark (km/L)"
                type="number"
                step="0.1"
                min="0.5"
                value={routeForm.defaultFuelEfficiencyBenchmark}
                onChange={(val) => setRouteForm({ ...routeForm, defaultFuelEfficiencyBenchmark: parseFloat(val) || 2.5 })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-4 border-t" style={{ borderColor: tokens.borderDefault }}>
              <VortexButton variant="ghost" onClick={() => setShowSpecialRouteModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit" loading={actionLoading} disabled={actionLoading}>
                {actionLoading ? 'Registrando...' : 'Registrar Ruta Especial'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
