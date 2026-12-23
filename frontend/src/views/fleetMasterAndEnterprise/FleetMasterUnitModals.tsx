import React from 'react';
import {
  Gauge,
  ShieldCheck,
  FileCheck2,
  Sparkles,
  PlusCircle,
} from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { FleetMasterState } from './useFleetMasterState';
import { FleetMasterOperations } from './useFleetMasterOperations';

export interface FleetMasterUnitModalsProps {
  state: FleetMasterState;
  operations: FleetMasterOperations;
}

export const FleetMasterUnitModals: React.FC<FleetMasterUnitModalsProps> = ({ state, operations }) => {
  const { t } = useVortexI18n();
  return (
    <>
      {/* Unit Detail Modal */}
      {state.showUnitDetailModal && state.selectedUnitDetails && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowUnitDetailModal(false)}
          title={`Expediente de Unidad: ${state.selectedUnitDetails.economicNumber}`}
          subtitle={`VIN: ${state.selectedUnitDetails.vin} | Placas: ${state.selectedUnitDetails.plate}`}
          maxWidthClass="max-w-3xl"
        >
          <div className="space-y-4">
            <div className="p-4 rounded-xl border bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]">
              <h4 className="text-xs font-bold uppercase mb-3 flex items-center gap-2 text-[var(--vtx-textPrimary)]">
                <Gauge className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                1. Especificaciones Mecánicas y Chasis
              </h4>
              <div className="grid grid-cols-2 sm:grid-cols-3 gap-3 text-xs">
                <div>
                  <span className="block text-[11px] text-[var(--vtx-textMuted)]">Marca Motor:</span>
                  <span className="font-semibold text-[var(--vtx-textPrimary)]">{state.selectedUnitDetails.specification?.engineBrand}</span>
                </div>
                <div>
                  <span className="block text-[11px] text-[var(--vtx-textMuted)]">Modelo Motor:</span>
                  <span className="font-semibold text-[var(--vtx-textPrimary)]">{state.selectedUnitDetails.specification?.engineModel}</span>
                </div>
                <div>
                  <span className="block text-[11px] text-[var(--vtx-textMuted)]">Configuración SCT:</span>
                  <span className="font-semibold text-[var(--vtx-textPrimary)]">{state.selectedUnitDetails.specification?.sctVehicleConfiguration}</span>
                </div>
                <div>
                  <span className="block text-[11px] text-[var(--vtx-textMuted)]">Capacidad Tanque:</span>
                  <span className="font-semibold text-[var(--vtx-textPrimary)]">{state.selectedUnitDetails.specification?.fuelTankCapacityLiters} L</span>
                </div>
                <div>
                  <span className="block text-[11px] text-[var(--vtx-textMuted)]">Peso Bruto Vehicular:</span>
                  <span className="font-semibold text-[var(--vtx-textPrimary)]">{state.selectedUnitDetails.specification?.grossVehicleWeightKg?.toLocaleString('es-MX')} kg</span>
                </div>
                <div>
                  <span className="block text-[11px] text-[var(--vtx-textMuted)]">Transmisión:</span>
                  <span className="font-semibold text-[var(--vtx-textPrimary)]">{state.selectedUnitDetails.specification?.transmissionType}</span>
                </div>
              </div>
            </div>

            <div className="p-4 rounded-xl border bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]">
              <h4 className="text-xs font-bold uppercase mb-3 flex items-center gap-2 text-[var(--vtx-textPrimary)]">
                <ShieldCheck className="w-4 h-4 text-[var(--vtx-semanticOkText)]" />
                2. Pólizas de Seguro (Civil, Carga, Ambiental)
              </h4>
              <div className="grid grid-cols-1 sm:grid-cols-3 gap-3 text-xs">
                <div className="p-2.5 rounded border bg-[var(--vtx-bgCanvas)] border-[var(--vtx-borderDefault)]">
                  <span className="block text-[11px] text-[var(--vtx-textMuted)]">Responsabilidad Civil:</span>
                  <span className="font-bold block text-[var(--vtx-textPrimary)]">{state.selectedUnitDetails.insurance?.civilInsuranceCompany}</span>
                  <span className="font-mono text-[11px] text-[var(--vtx-textSecondary)]">{state.selectedUnitDetails.insurance?.civilPolicyNumber}</span>
                </div>
                <div className="p-2.5 rounded border bg-[var(--vtx-bgCanvas)] border-[var(--vtx-borderDefault)]">
                  <span className="block text-[11px] text-[var(--vtx-textMuted)]">Seguro de Carga:</span>
                  <span className="font-bold block text-[var(--vtx-textPrimary)]">{state.selectedUnitDetails.insurance?.cargoInsuranceCompany || 'No Asignado'}</span>
                  <span className="font-mono text-[11px] text-[var(--vtx-textSecondary)]">{state.selectedUnitDetails.insurance?.cargoPolicyNumber || '-'}</span>
                </div>
                <div className="p-2.5 rounded border bg-[var(--vtx-bgCanvas)] border-[var(--vtx-borderDefault)]">
                  <span className="block text-[11px] text-[var(--vtx-textMuted)]">Póliza Ecológica:</span>
                  <span className="font-bold block text-[var(--vtx-textPrimary)]">{state.selectedUnitDetails.insurance?.environmentalInsuranceCompany || 'No Asignado'}</span>
                  <span className="font-mono text-[11px] text-[var(--vtx-textSecondary)]">{state.selectedUnitDetails.insurance?.environmentalPolicyNumber || '-'}</span>
                </div>
              </div>
            </div>

            <div className="p-4 rounded-xl border bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]">
              <h4 className="text-xs font-bold uppercase mb-3 flex items-center gap-2 text-[var(--vtx-textPrimary)]">
                <FileCheck2 className="w-4 h-4 text-[var(--vtx-semanticWarnText)]" />
                3. Permisos Federales e Inspecciones SCT
              </h4>
              <div className="grid grid-cols-2 sm:grid-cols-3 gap-3 text-xs">
                <div>
                  <span className="block text-[11px] text-[var(--vtx-textMuted)]">No. Permiso SCT:</span>
                  <span className="font-semibold text-[var(--vtx-textPrimary)]">{state.selectedUnitDetails.sctInspection?.sctPermitNumber || 'SCT-FED-00101'}</span>
                </div>
                <div>
                  <span className="block text-[11px] text-[var(--vtx-textMuted)]">Inspección Mecánica:</span>
                  <span className="font-semibold text-[var(--vtx-textPrimary)]">
                    {state.selectedUnitDetails.sctInspection?.mechanicalInspectionExpiryDate
                      ? new Date(state.selectedUnitDetails.sctInspection.mechanicalInspectionExpiryDate).toLocaleDateString('es-MX')
                      : 'Vigente'}
                  </span>
                </div>
                <div>
                  <span className="block text-[11px] text-[var(--vtx-textMuted)]">Inspección Ambiental:</span>
                  <span className="font-semibold text-[var(--vtx-textPrimary)]">
                    {state.selectedUnitDetails.sctInspection?.environmentalInspectionExpiryDate
                      ? new Date(state.selectedUnitDetails.sctInspection.environmentalInspectionExpiryDate).toLocaleDateString('es-MX')
                      : 'Vigente'}
                  </span>
                </div>
              </div>
            </div>

            <div className="p-4 rounded-xl border bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]">
              <h4 className="text-xs font-bold uppercase mb-3 flex items-center gap-2 text-[var(--vtx-textPrimary)]">
                <Sparkles className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                4. Telemetría y Rastreo Satelital GPS
              </h4>
              <div className="grid grid-cols-2 sm:grid-cols-3 gap-3 text-xs">
                <div>
                  <span className="block text-[11px] text-[var(--vtx-textMuted)]">Proveedor GPS:</span>
                  <span className="font-semibold text-[var(--vtx-textPrimary)]">{state.selectedUnitDetails.telemetry?.gpsProvider || 'N/A'}</span>
                </div>
                <div>
                  <span className="block text-[11px] text-[var(--vtx-textMuted)]">ID Dispositivo:</span>
                  <span className="font-semibold font-mono text-[var(--vtx-semanticCryoText)]">{state.selectedUnitDetails.telemetry?.gpsDeviceId || 'Sin Asignar'}</span>
                </div>
                <div>
                  <span className="block text-[11px] text-[var(--vtx-textMuted)]">Odómetro Actual:</span>
                  <span className="font-semibold font-mono text-[var(--vtx-textPrimary)]">
                    {state.selectedUnitDetails.telemetry?.currentOdometerKm?.toLocaleString('es-MX') || 0} km
                  </span>
                </div>
              </div>
            </div>

            <div className="flex justify-end pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="ghost"
                size="sm"
                onClick={() => state.setShowUnitDetailModal(false)}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {/* Readiness Modal */}
      {state.showReadinessModal && state.readinessResult && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowReadinessModal(false)}
          title={`Validación de Despacho: ${state.readinessResult.economicNumber}`}
          maxWidthClass="max-w-lg"
        >
          <div className="space-y-4">
            <div
              className={`p-4 rounded-xl border ${
                state.readinessResult.isReady
                  ? 'bg-[var(--vtx-semanticOkBg)] border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]'
                  : 'bg-[var(--vtx-semanticCritBg)] border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)]'
              }`}
            >
              <span className="font-bold block mb-1">
                {state.readinessResult.isReady ? 'UNIDAD APROBADA PARA DESPACHO' : 'DESPACHO BLOQUEADO POR POLÍTICA'}
              </span>
              <p className="text-xs">{state.readinessResult.message}</p>
            </div>

            {state.readinessResult.issues.length > 0 && (
              <div className="space-y-2">
                <span className="text-xs font-bold uppercase text-[var(--vtx-textPrimary)]">
                  Incidencias de Cumplimiento Detectadas:
                </span>
                <ul className="space-y-1">
                  {state.readinessResult.issues.map((issue, idx) => (
                    <li key={idx} className="text-xs flex items-start gap-1.5 text-[var(--vtx-semanticCritText)]">
                      <span>•</span>
                      <span>{issue}</span>
                    </li>
                  ))}
                </ul>
              </div>
            )}

            <div className="flex justify-end pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="ghost"
                size="sm"
                onClick={() => state.setShowReadinessModal(false)}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {/* Create Unit Modal */}
      {state.showCreateUnitModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowCreateUnitModal(false)}
          title="Registrar Unidad Vehicular"
          subtitle={t('Alta canónica de tractocamión, semirremolque o dolly con especificaciones mecánicas, pólizas y telemetría.')}
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={operations.handleCreateUnit} className="space-y-4">
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-3 text-xs">
              <div>
                <VortexInput
                  label={t('No. Económico')}
                  size="sm"
                  required
                  placeholder="ej. T-104"
                  value={state.newUnit.economicNumber}
                  onChange={(val) => state.setNewUnit({ ...state.newUnit, economicNumber: val.toUpperCase() })}
                />
              </div>
              <div>
                <VortexInput
                  label="Placas de Circulación"
                  size="sm"
                  required
                  placeholder="ej. 88-XY-1A"
                  value={state.newUnit.plate}
                  onChange={(val) => state.setNewUnit({ ...state.newUnit, plate: val.toUpperCase() })}
                />
              </div>
              <div>
                <VortexInput
                  label="Número de Serie (VIN 17 caracteres)"
                  size="sm"
                  required
                  placeholder="3AKJHHDR5LS982145"
                  value={state.newUnit.vin}
                  onChange={(val) => state.setNewUnit({ ...state.newUnit, vin: val.toUpperCase() })}
                />
              </div>
              <div>
                <VortexInput
                  label="Marca y Línea"
                  size="sm"
                  required
                  value={state.newUnit.brand}
                  onChange={(val) => state.setNewUnit({ ...state.newUnit, brand: val })}
                />
              </div>
              <div>
                <VortexInput
                  label="Año Modelo"
                  size="sm"
                  type="number"
                  required
                  value={state.newUnit.modelYear}
                  onChange={(val) => state.setNewUnit({ ...state.newUnit, modelYear: parseInt(val, 10) || 2024 })}
                />
              </div>
              <div>
                <VortexSelect
                  label="Tipo de Unidad"
                  size="sm"
                  value={state.newUnit.unitType}
                  onChange={(val) => state.setNewUnit({ ...state.newUnit, unitType: val })}
                  options={[
                    { value: 'TRACTOCAMION', label: 'Tractocamión (T3S2)' },
                    { value: 'REMOLQUE', label: 'Semirremolque Caja Seca / Ref' },
                    { value: 'DOLLY', label: 'Dolly Convertidor' },
                    { value: 'TORTON', label: 'TORTON Rígido 3 Ejes' },
                  ]}
                />
              </div>
            </div>

            <div className="pt-3 border-t border-[var(--vtx-borderDefault)]">
              <h4 className="text-xs font-bold uppercase mb-2 text-[var(--vtx-textPrimary)]">
                Especificaciones de Aseguramiento
              </h4>
              <div className="grid grid-cols-1 sm:grid-cols-2 gap-3 text-xs">
                <div>
                  <VortexInput
                    label="Aseguradora Responsabilidad Civil"
                    size="sm"
                    value={state.newUnit.civilInsuranceCompany}
                    onChange={(val) => state.setNewUnit({ ...state.newUnit, civilInsuranceCompany: val })}
                  />
                </div>
                <div>
                  <VortexInput
                    label="No. Póliza Civil"
                    size="sm"
                    value={state.newUnit.civilPolicyNumber}
                    onChange={(val) => state.setNewUnit({ ...state.newUnit, civilPolicyNumber: val })}
                  />
                </div>
              </div>
            </div>

            <div className="pt-3 border-t border-[var(--vtx-borderDefault)]">
              <h4 className="text-xs font-bold uppercase mb-2 text-[var(--vtx-textPrimary)]">
                Telemetría y Rastreo Satelital
              </h4>
              <div className="grid grid-cols-1 sm:grid-cols-2 gap-3 text-xs">
                <div>
                  <VortexInput
                    label="Proveedor GPS Telemetría"
                    size="sm"
                    value={state.newUnit.gpsProvider}
                    onChange={(val) => state.setNewUnit({ ...state.newUnit, gpsProvider: val })}
                  />
                </div>
                <div>
                  <VortexInput
                    label="Odómetro Inicial (km)"
                    size="sm"
                    type="number"
                    value={state.newUnit.currentOdometerKm}
                    onChange={(val) => state.setNewUnit({ ...state.newUnit, currentOdometerKm: parseFloat(val) || 0 })}
                  />
                </div>
              </div>
            </div>

            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="ghost"
                size="sm"
                onClick={() => state.setShowCreateUnitModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                size="sm"
                icon={PlusCircle}
              >
                Guardar Unidad
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
