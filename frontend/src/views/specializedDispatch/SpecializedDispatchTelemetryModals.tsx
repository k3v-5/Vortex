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

export interface SpecializedDispatchTelemetryModalsProps {
  state: ReturnType<typeof useSpecializedDispatchState>;
  ops: ReturnType<typeof useSpecializedDispatchOperations>;
}

export const SpecializedDispatchTelemetryModals: React.FC<SpecializedDispatchTelemetryModalsProps> = ({ state, ops }) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const {
    showTelemetryModal,
    setShowTelemetryModal,
    telemetryForm,
    setTelemetryForm,
    showReallocationModal,
    setShowReallocationModal,
    reallocationForm,
    setReallocationForm,
    showRetentionHoldModal,
    setShowRetentionHoldModal,
    retentionForm,
    setRetentionForm,
    showReleaseHoldModal,
    setShowReleaseHoldModal,
    releaseHoldId,
    setReleaseHoldId,
    releaseHoldForm,
    setReleaseHoldForm,
    actionLoading,
  } = state;

  const {
    handleSyncTelemetry,
    handleReallocateBase,
    handleRegisterRetention,
    handleReleaseHold,
  } = ops;

  return (
    <>
      {showTelemetryModal && (
        <VortexModal
          isOpen={showTelemetryModal}
          onClose={() => setShowTelemetryModal(false)}
          title="Sincronización Satelital MyScania"
          tokens={tokens}
        >
          <form onSubmit={handleSyncTelemetry} className="flex flex-col gap-4">
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <VortexInput
                label={t('No. Económico')}
                type="text"
                required
                value={telemetryForm.unitEconomicNumber}
                onChange={(val) => setTelemetryForm({ ...telemetryForm, unitEconomicNumber: val })}
                placeholder="Ej. TR-204"
              />

              <VortexInput
                label="Número de Serie / VIN"
                type="text"
                required
                value={telemetryForm.vin}
                onChange={(val) => setTelemetryForm({ ...telemetryForm, vin: val })}
                placeholder={t('Ej. 3V9TR204XMC991024')}
              />

              <VortexInput
                label={t('Odómetro (km)')}
                type="number"
                min="0"
                value={telemetryForm.odometerKm}
                onChange={(val) => setTelemetryForm({ ...telemetryForm, odometerKm: parseFloat(val) || 0 })}
              />

              <VortexInput
                label="Combustible (%)"
                type="number"
                min="0"
                max="100"
                step="0.1"
                value={telemetryForm.fuelLevelPercentage}
                onChange={(val) => setTelemetryForm({ ...telemetryForm, fuelLevelPercentage: parseFloat(val) || 0 })}
              />

              <VortexInput
                label="Horas Motor"
                type="number"
                min="0"
                value={telemetryForm.engineHours}
                onChange={(val) => setTelemetryForm({ ...telemetryForm, engineHours: parseFloat(val) || 0 })}
              />

              <VortexInput
                label="Fallas Activas DTC"
                type="number"
                min="0"
                value={telemetryForm.activeDtcFaultsCount}
                onChange={(val) => setTelemetryForm({ ...telemetryForm, activeDtcFaultsCount: parseInt(val) || 0 })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-4 border-t" style={{ borderColor: tokens.borderDefault }}>
              <VortexButton variant="ghost" onClick={() => setShowTelemetryModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit" loading={actionLoading} disabled={actionLoading}>
                {actionLoading ? 'Sincronizando...' : 'Sincronizar'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showReallocationModal && (
        <VortexModal
          isOpen={showReallocationModal}
          onClose={() => setShowReallocationModal(false)}
          title="Reasignación de Unidad por Base Operativa"
          tokens={tokens}
        >
          <form onSubmit={handleReallocateBase} className="flex flex-col gap-4">
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <VortexInput
                label={t('No. Económico')}
                type="text"
                required
                value={reallocationForm.unitEconomicNumber}
                onChange={(val) => setReallocationForm({ ...reallocationForm, unitEconomicNumber: val })}
                placeholder="Ej. TR-305"
              />

              <VortexSelect
                label="Base Destino"
                value={reallocationForm.targetBaseName}
                onChange={(val) => setReallocationForm({
                  ...reallocationForm,
                  targetBaseName: val,
                  targetBaseId: val === 'Base Laredo Norte' ? 2 : 3,
                })}
                options={[
                  { value: 'Base Laredo Norte', label: 'Base Laredo Norte' },
                  { value: 'Base Querétaro Bajío', label: 'Base Querétaro Bajío' },
                  { value: 'Base Guadalajara Occidente', label: 'Base Guadalajara Occidente' },
                  { value: 'Base Monterrey Central', label: 'Base Monterrey Central' },
                ]}
              />
            </div>

            <VortexTextarea
              label="Motivo de Reubicación"
              rows={2}
              value={reallocationForm.reason || ''}
              onChange={(val) => setReallocationForm({ ...reallocationForm, reason: val })}
              placeholder={t('Explicación de la reasignación de patio')}
            />

            <div className="flex justify-end gap-2 pt-4 border-t" style={{ borderColor: tokens.borderDefault }}>
              <VortexButton variant="ghost" onClick={() => setShowReallocationModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit" loading={actionLoading} disabled={actionLoading}>
                {actionLoading ? 'Reasignando...' : 'Confirmar Reasignación'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showRetentionHoldModal && (
        <VortexModal
          isOpen={showRetentionHoldModal}
          onClose={() => setShowRetentionHoldModal(false)}
          title="Registro de Retención de Unidad en Cliente"
          tokens={tokens}
        >
          <form onSubmit={handleRegisterRetention} className="flex flex-col gap-4">
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <VortexInput
                label={t('No. Económico')}
                type="text"
                required
                value={retentionForm.unitEconomicNumber}
                onChange={(val) => setRetentionForm({ ...retentionForm, unitEconomicNumber: val })}
                placeholder="Ej. TR-412"
              />

              <VortexInput
                label={t('Cliente')}
                type="text"
                required
                value={retentionForm.customerName}
                onChange={(val) => setRetentionForm({ ...retentionForm, customerName: val })}
                placeholder="Nombre del cliente"
              />

              <VortexInput
                label="Instalación / Patio"
                type="text"
                required
                value={retentionForm.destinationFacility}
                onChange={(val) => setRetentionForm({ ...retentionForm, destinationFacility: val })}
                placeholder={t('Ej. Patio Ramos Arizpe Puerta 4')}
              />

              <VortexInput
                label="Horas en Sitio"
                type="number"
                min="1"
                step="0.5"
                value={retentionForm.hoursOnSite}
                onChange={(val) => setRetentionForm({ ...retentionForm, hoursOnSite: parseFloat(val) || 1 })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-4 border-t" style={{ borderColor: tokens.borderDefault }}>
              <VortexButton variant="ghost" onClick={() => setShowRetentionHoldModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit" loading={actionLoading} disabled={actionLoading}>
                {actionLoading ? 'Registrando...' : 'Registrar Retención'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showReleaseHoldModal && (
        <VortexModal
          isOpen={showReleaseHoldModal}
          onClose={() => setShowReleaseHoldModal(false)}
          title={t('Liberación de Unidad en Patio de Cliente')}
          tokens={tokens}
        >
          <form onSubmit={handleReleaseHold} className="flex flex-col gap-4">
            <VortexInput
              label="ID de Registro de Retención"
              type="number"
              min="1"
              required
              value={releaseHoldId}
              onChange={(val) => setReleaseHoldId(parseInt(val) || 1)}
            />

            <VortexTextarea
              label="Notas de Salida / Sellos de Entrega"
              rows={3}
              required
              value={releaseHoldForm.releaseNotes}
              onChange={(val) => setReleaseHoldForm({ releaseNotes: val })}
              placeholder={t('Detalle de maniobra concluida, sellos firmados o remisión sellada')}
            />

            <div className="flex justify-end gap-2 pt-4 border-t" style={{ borderColor: tokens.borderDefault }}>
              <VortexButton variant="ghost" onClick={() => setShowReleaseHoldModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit" loading={actionLoading} disabled={actionLoading}>
                {actionLoading ? 'Liberando...' : 'Confirmar Liberación'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
