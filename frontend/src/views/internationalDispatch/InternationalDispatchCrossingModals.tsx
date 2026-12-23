import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  Truck as TruckIcon,
  Clock as ClockIcon,
  ArrowRight as ArrowRightIcon,
  RefreshCw as RefreshCwIcon,
} from 'lucide-react';
import type { useInternationalDispatchState } from './useInternationalDispatchState';
import type { useInternationalDispatchOperations } from './useInternationalDispatchOperations';
import type {
  TransferCrossingType,
  TransferCrossingStatus,
  SatCustomsInspectionResult,
  CbpInspectionStatus,
} from '../../types/modular-engine';

export interface InternationalDispatchCrossingModalsProps {
  state: ReturnType<typeof useInternationalDispatchState>;
  ops: ReturnType<typeof useInternationalDispatchOperations>;
}

export const InternationalDispatchCrossingModals: React.FC<InternationalDispatchCrossingModalsProps> = ({ state, ops }) => {
  const { t } = useVortexI18n();
  const {
    loading,
    showCreateCrossingModal,
    setShowCreateCrossingModal,
    showUpdateStatusModal,
    setShowUpdateStatusModal,
    showAddCheckpointModal,
    setShowAddCheckpointModal,
    crossingForm,
    setCrossingForm,
    statusForm,
    setStatusForm,
    checkpointForm,
    setCheckpointForm,
  } = state;

  const {
    handleCreateCrossing,
    handleUpdateStatus,
    handleAddCheckpoint,
  } = ops;

  return (
    <>
      {showCreateCrossingModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateCrossingModal(false)}
          title={<span className="flex items-center gap-2"><TruckIcon className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />Programación de Cruce Internacional Transfer</span>}
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={handleCreateCrossing} className="p-5 space-y-4 text-xs">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <VortexSelect
                label="Sentido del Cruce"
                value={crossingForm.crossingType}
                onChange={(val) => setCrossingForm({ ...crossingForm, crossingType: val as TransferCrossingType })}
                options={[
                  { value: 'ExportacionMexUsa', label: 'Exportación (México → USA)' },
                  { value: 'ImportacionUsaMex', label: 'Importación (USA → México)' },
                  { value: 'RetornoVacioBobtail', label: 'Retorno en Vacío (Bobtail)' },
                  { value: 'RetornoVacioRemolque', label: 'Retorno en Vacío (Remolque)' },
                ]}
              />

              <VortexSelect
                label="Puente Fronterizo"
                value={crossingForm.customsBridgeName}
                onChange={(val) => setCrossingForm({ ...crossingForm, customsBridgeName: String(val) })}
                options={[
                  { value: 'Puente del Comercio Mundial (Nuevo Laredo / Laredo TX)', label: 'Puente del Comercio Mundial (Nuevo Laredo / Laredo TX)' },
                  { value: 'Puente Colombia - Solidaridad (Anáhuac NL / Laredo TX)', label: 'Puente Colombia - Solidaridad (Anáhuac NL / Laredo TX)' },
                  { value: 'Puente Internacional Pharr - Reynosa', label: 'Puente Internacional Pharr - Reynosa' },
                  { value: 'Puente Internacional Zaragoza (Cd. Juárez / El Paso)', label: 'Puente Internacional Zaragoza (Cd. Juárez / El Paso)' },
                ]}
              />

              <VortexInput
                label="Tractocamión Transfer"
                required
                placeholder="ej. TR-01"
                value={crossingForm.tractorUnitCode || ''}
                onChange={(val) => setCrossingForm({ ...crossingForm, tractorUnitCode: val })}
              />

              <VortexInput
                label="Remolque Principal"
                required
                placeholder="ej. REM-101"
                value={crossingForm.trailer1Code || ''}
                onChange={(val) => setCrossingForm({ ...crossingForm, trailer1Code: val })}
              />

              <VortexInput
                label="Operador Transfer"
                required
                placeholder="Nombre completo"
                value={crossingForm.transferDriverFullName || ''}
                onChange={(val) => setCrossingForm({ ...crossingForm, transferDriverFullName: val })}
              />

              <VortexInput
                label="Gafete Único ANAM (GUT)"
                placeholder="ej. GUT-NL-2026-0012"
                value={crossingForm.driverGafeteUnico || ''}
                onChange={(val) => setCrossingForm({ ...crossingForm, driverGafeteUnico: val })}
              />

              <VortexInput
                label="FAST Card ID (Seguridad / Visa B1)"
                placeholder="ej. FAST-987654321"
                value={crossingForm.driverFastCardId || ''}
                onChange={(val) => setCrossingForm({ ...crossingForm, driverFastCardId: val })}
              />

              <VortexInput
                label="Sello ISO 17712 (Bolt Seal)"
                placeholder="ej. SEAL-CTPAT-998811"
                value={crossingForm.securitySealNumber || ''}
                onChange={(val) => setCrossingForm({ ...crossingForm, securitySealNumber: val })}
              />

              <VortexInput
                label="DODA / PITA (Código QR)"
                placeholder="DODA|240|26|24|..."
                value={crossingForm.dodaQrBarcode || ''}
                onChange={(val) => setCrossingForm({ ...crossingForm, dodaQrBarcode: val })}
              />

              <VortexInput
                label="Pedimento Aduanal SAT"
                placeholder="26-24-3456-7001234"
                value={crossingForm.mexicanCustomsPedimentoNumber || ''}
                onChange={(val) => setCrossingForm({ ...crossingForm, mexicanCustomsPedimentoNumber: val })}
              />

              <VortexInput
                type="number"
                min="0"
                step="0.01"
                label="Costo de Cruce (USD)"
                value={String(crossingForm.crossingCost)}
                onChange={(val) => setCrossingForm({ ...crossingForm, crossingCost: Number(val) })}
              />

              <VortexInput
                label="Cliente / Mercancía"
                placeholder="ej. Ternium / Acero"
                value={crossingForm.customerName || ''}
                onChange={(val) => setCrossingForm({ ...crossingForm, customerName: val })}
              />
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="ghost"
                onClick={() => setShowCreateCrossingModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
                icon={loading ? RefreshCwIcon : undefined}
              >
                Guardar y Programar
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showUpdateStatusModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowUpdateStatusModal(false)}
          title={<span className="flex items-center gap-2"><ArrowRightIcon className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />Actualización de Estatus Operativo</span>}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleUpdateStatus} className="p-5 space-y-4 text-xs">
            <VortexSelect
              label="Nuevo Estatus del Cruce"
              value={statusForm.newStatus}
              onChange={(val) => setStatusForm({ ...statusForm, newStatus: val as TransferCrossingStatus })}
              options={[
                { value: 'Programado', label: 'Programado' },
                { value: 'EnTransitoPuente', label: 'En Tránsito Puente Internacional' },
                { value: 'EnInspeccionAduanal', label: 'En Inspección Fiscal (SAT / CBP)' },
                { value: 'CruzoCompletado', label: 'Cruzó Completado (Entregado)' },
                { value: 'CruceEnFalso', label: 'Cruce en Falso (Dry Run)' },
                { value: 'Cancelado', label: 'Cancelado' },
              ]}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label="Semáforo SAT"
                value={statusForm.satResult}
                onChange={(val) => setStatusForm({ ...statusForm, satResult: val as SatCustomsInspectionResult })}
                options={[
                  { value: 'NoAplica', label: 'No Aplica' },
                  { value: 'PendienteModulacion', label: 'Pendiente Modulación' },
                  { value: 'VerdeDesaduanamientoLibre', label: 'Verde (Desaduanamiento Libre)' },
                  { value: 'RojoReconocimientoAduanero', label: 'Rojo (Reconocimiento Aduanero)' },
                ]}
              />

              <VortexSelect
                label="Inspección CBP USA"
                value={statusForm.cbpStatus}
                onChange={(val) => setStatusForm({ ...statusForm, cbpStatus: val as CbpInspectionStatus })}
                options={[
                  { value: 'NoAplica', label: 'No Aplica' },
                  { value: 'PendienteInspeccion', label: 'Pendiente Inspección' },
                  { value: 'ClearedDirect', label: 'Cleared Direct' },
                  { value: 'SecondaryNonIntrusiveScan', label: 'Escaneo Rayos X / Gamma NII' },
                  { value: 'SecondaryAgricultureUsda', label: 'Inspección USDA Agrícola' },
                ]}
              />
            </div>

            <VortexInput
              type="number"
              min="0"
              label="Tiempo de Espera en Puente (Minutos)"
              value={String(statusForm.bridgeWaitTimeMinutes)}
              onChange={(val) => setStatusForm({ ...statusForm, bridgeWaitTimeMinutes: Number(val) })}
            />

            <VortexTextarea
              label={t('Observaciones')}
              rows={2}
              value={statusForm.observations || ''}
              onChange={(val) => setStatusForm({ ...statusForm, observations: val })}
              placeholder={t('Detalles del cruce, demoras o estatus de inspección...')}
            />

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="ghost"
                onClick={() => setShowUpdateStatusModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
                icon={loading ? RefreshCwIcon : undefined}
              >
                
                {t('Actualizar')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showAddCheckpointModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAddCheckpointModal(false)}
          title={<span className="flex items-center gap-2"><ClockIcon className="w-4 h-4 text-[var(--vtx-semanticWarnText)]" />Registrar Punto de Control (Checkpoint)</span>}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleAddCheckpoint} className="p-5 space-y-4 text-xs">
            <VortexSelect
              label="Etapa de Control"
              value={checkpointForm.checkpointStage}
              onChange={(val) => setCheckpointForm({ ...checkpointForm, checkpointStage: String(val) })}
              options={[
                { value: 'SalidaPatioOrigen', label: 'Salida de Patio de Carga' },
                { value: 'LlegadaGaritaMexicana', label: 'Llegada a Garita Fiscal Mexicana' },
                { value: 'ModulacionSAT', label: 'Modulación DODA / Semáforo SAT' },
                { value: 'PuenteInternacional', label: 'Sobre Puente Internacional' },
                { value: 'InspeccionCBPGaritaUsa', label: 'Inspección Garita CBP USA' },
                { value: 'LlegadaBodegaDestino', label: 'Llegada a Bodega Destino USA' },
              ]}
            />

            <VortexInput
              label="Ubicación / Garita"
              required
              value={checkpointForm.locationName || ''}
              onChange={(val) => setCheckpointForm({ ...checkpointForm, locationName: val })}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label="Semáforo SAT"
                value={checkpointForm.satResult}
                onChange={(val) => setCheckpointForm({ ...checkpointForm, satResult: val as SatCustomsInspectionResult })}
                options={[
                  { value: 'NoAplica', label: 'No Aplica' },
                  { value: 'VerdeDesaduanamientoLibre', label: 'Verde (Libre)' },
                  { value: 'RojoReconocimientoAduanero', label: 'Rojo (Reconocimiento)' },
                ]}
              />

              <VortexSelect
                label="Estatus CBP"
                value={checkpointForm.cbpResult}
                onChange={(val) => setCheckpointForm({ ...checkpointForm, cbpResult: val as CbpInspectionStatus })}
                options={[
                  { value: 'NoAplica', label: 'No Aplica' },
                  { value: 'ClearedDirect', label: 'Cleared Direct' },
                  { value: 'SecondaryNonIntrusiveScan', label: 'Rayos Gamma NII' },
                  { value: 'SecondaryAgricultureUsda', label: 'USDA Agrícola' },
                ]}
              />
            </div>

            <VortexTextarea
              label={t('Observaciones')}
              rows={2}
              value={checkpointForm.observations || ''}
              onChange={(val) => setCheckpointForm({ ...checkpointForm, observations: val })}
            />

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="ghost"
                onClick={() => setShowAddCheckpointModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
                icon={loading ? RefreshCwIcon : undefined}
              >
                Registrar Checkpoint
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
