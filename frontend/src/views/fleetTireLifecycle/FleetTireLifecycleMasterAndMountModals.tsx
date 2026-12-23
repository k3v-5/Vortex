import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import {
  FleetTireMasterDto,
  CreateOrUpdateTirePayload,
  AssignTirePayload,
} from '../../types/modular-engine';

export interface FleetTireLifecycleMasterAndMountModalsProps {
  showTireModal: boolean;
  onCloseTireModal: () => void;
  selectedTire: FleetTireMasterDto | null;
  tireForm: CreateOrUpdateTirePayload;
  setTireForm: (form: CreateOrUpdateTirePayload) => void;
  onSaveTire: (e: React.FormEvent) => void;

  showMountModal: boolean;
  onCloseMountModal: () => void;
  mountForm: AssignTirePayload;
  setMountForm: (form: AssignTirePayload) => void;
  onMountTire: (e: React.FormEvent) => void;
}

export function FleetTireLifecycleMasterAndMountModals({
  showTireModal,
  onCloseTireModal,
  selectedTire,
  tireForm,
  setTireForm,
  onSaveTire,
  showMountModal,
  onCloseMountModal,
  mountForm,
  setMountForm,
  onMountTire,
}: FleetTireLifecycleMasterAndMountModalsProps) {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showTireModal}
        onClose={onCloseTireModal}
        title={selectedTire ? 'Editar Maestro de Neumático' : 'Registrar Nuevo Neumático de Flota'}
      >
        <form onSubmit={onSaveTire} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Código de Neumático"
              required
              value={tireForm.tireCode}
              onChange={(val) => setTireForm({ ...tireForm, tireCode: val })}
            />
            <VortexInput
              label={t('Número de Serie')}
              required
              value={tireForm.serialNumber}
              onChange={(val) => setTireForm({ ...tireForm, serialNumber: val })}
            />
          </div>

          <div className="grid grid-cols-3 gap-3">
            <VortexInput
              label="Código DOT"
              required
              value={tireForm.dotCode}
              onChange={(val) => setTireForm({ ...tireForm, dotCode: val })}
            />
            <VortexInput
              label={t('Marca')}
              required
              value={tireForm.brand}
              onChange={(val) => setTireForm({ ...tireForm, brand: val })}
            />
            <VortexInput
              label={t('Modelo')}
              required
              value={tireForm.model}
              onChange={(val) => setTireForm({ ...tireForm, model: val })}
            />
          </div>

          <div className="grid grid-cols-3 gap-3">
            <VortexInput
              label="Medida"
              required
              value={tireForm.size}
              onChange={(val) => setTireForm({ ...tireForm, size: val })}
            />
            <VortexSelect
              label="Eje Recomendado"
              value={tireForm.recommendedAxleType}
              onChange={(val) => setTireForm({ ...tireForm, recommendedAxleType: val })}
              options={[
                { value: 'DIRECCION', label: 'Dirección' },
                { value: 'TRACCION', label: 'Tracción' },
                { value: 'REMOLQUE', label: 'Remolque' },
              ]}
            />
            <VortexInput
              label="Profundidad Inicial (mm)"
              type="number"
              step="0.1"
              required
              value={String(tireForm.initialTreadDepthMm)}
              onChange={(val) => setTireForm({ ...tireForm, initialTreadDepthMm: parseFloat(val) || 0 })}
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Presión Calibración (PSI)"
              type="number"
              required
              value={String(tireForm.targetPressurePsi)}
              onChange={(val) => setTireForm({ ...tireForm, targetPressurePsi: parseFloat(val) || 0 })}
            />
            <VortexInput
              label="Costo Compra (MXN)"
              type="number"
              step="0.01"
              required
              value={String(tireForm.purchaseCost)}
              onChange={(val) => setTireForm({ ...tireForm, purchaseCost: parseFloat(val) || 0 })}
            />
          </div>

          <VortexInput
            label="Almacén / Ubicación"
            required
            value={tireForm.warehouseLocation}
            onChange={(val) => setTireForm({ ...tireForm, warehouseLocation: val })}
          />

          <div className="flex justify-end gap-2 pt-3">
            <VortexButton variant="secondary" onClick={onCloseTireModal}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" type="submit">Guardar Neumático</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showMountModal}
        onClose={onCloseMountModal}
        title={t('Montar Neumático en Unidad Vehicular')}
      >
        <form onSubmit={onMountTire} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label={t('No. Económico Unidad')}
              required
              placeholder="Ej. T-501, R-102"
              value={mountForm.unitEconomicNumber}
              onChange={(val) => setMountForm({ ...mountForm, unitEconomicNumber: val })}
            />
            <VortexSelect
              label="Tipo de Unidad"
              value={mountForm.unitType}
              onChange={(val) => setMountForm({ ...mountForm, unitType: val })}
              options={[
                { value: 'TRACTOCAMION', label: 'Tractocamión' },
                { value: 'REMOLQUE', label: 'Remolque (Caja Seca / Refrigerada)' },
                { value: 'DOLLY', label: 'Dolly H-Full' },
              ]}
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <VortexSelect
              label="Posición de la Rueda"
              value={mountForm.wheelPosition}
              onChange={(val) => setMountForm({ ...mountForm, wheelPosition: val })}
              options={[
                { value: 'DI', label: 'DI - Dirección Izquierda' },
                { value: 'DD', label: 'DD - Dirección Derecha' },
                { value: 'T1EI', label: 'T1EI - Tracción 1 Exterior Izq' },
                { value: 'T1II', label: 'T1II - Tracción 1 Interior Izq' },
                { value: 'T1ID', label: 'T1ID - Tracción 1 Interior Der' },
                { value: 'T1ED', label: 'T1ED - Tracción 1 Exterior Der' },
                { value: 'T2EI', label: 'T2EI - Tracción 2 Exterior Izq' },
                { value: 'T2II', label: 'T2II - Tracción 2 Interior Izq' },
                { value: 'T2ID', label: 'T2ID - Tracción 2 Interior Der' },
                { value: 'T2ED', label: 'T2ED - Tracción 2 Exterior Der' },
              ]}
            />
            <VortexInput
              label="Odómetro al Montaje (km)"
              type="number"
              required
              value={String(mountForm.mountOdometerKm)}
              onChange={(val) => setMountForm({ ...mountForm, mountOdometerKm: parseFloat(val) || 0 })}
            />
          </div>

          <VortexInput
            label="Técnico / Mecánico Responsable"
            required
            placeholder="Nombre del técnico responsable del torque"
            value={mountForm.mountedByWorkerName}
            onChange={(val) => setMountForm({ ...mountForm, mountedByWorkerName: val })}
          />

          <div className="flex justify-end gap-2 pt-3">
            <VortexButton variant="secondary" onClick={onCloseMountModal}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" type="submit">Confirmar Montaje</VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
}
