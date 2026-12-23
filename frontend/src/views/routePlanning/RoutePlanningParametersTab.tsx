import React from 'react';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
} from '../../components/vortex';
import {
  MasterRouteDto,
  SaveRouteOperationalParametersCommand,
} from '../../types/modular-engine';

interface RoutePlanningParametersTabProps {
  selectedRouteId: number | null;
  routes: MasterRouteDto[];
  paramForm: SaveRouteOperationalParametersCommand;
  loading: boolean;
  onSelectRoute: (id: number) => void;
  onChangeParamForm: (form: SaveRouteOperationalParametersCommand) => void;
  onSubmit: (e: React.FormEvent) => void;
}

export const RoutePlanningParametersTab: React.FC<RoutePlanningParametersTabProps> = ({
  selectedRouteId,
  routes,
  paramForm,
  loading,
  onSelectRoute,
  onChangeParamForm,
  onSubmit,
}) => {
  return (
    <div className="mt-6 bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-6">
      <div className="border-b border-[var(--vtx-borderDefault)] pb-4 mb-6 flex justify-between items-center">
        <div>
          <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Parámetros Operativos, Restricciones y Geocercas</h2>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Configuración defensiva de seguridad vial y protocolo de tránsito por ruta maestra
          </p>
        </div>
        <div className="flex items-center gap-3">
          <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase">Seleccionar Ruta:</label>
          <VortexSelect
            value={selectedRouteId || ''}
            options={routes.map((r) => ({ value: r.id, label: `${r.routeCode} - ${r.routeName}` }))}
            onChange={(val) => onSelectRoute(Number(val))}
          />
        </div>
      </div>

      <form onSubmit={onSubmit} className="grid grid-cols-1 md:grid-cols-2 gap-6">
        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Tipo de Parámetro / Matriz</label>
          <VortexInput
            value={paramForm.parameterType}
            onChange={(val) => onChangeParamForm({ ...paramForm, parameterType: String(val) })}
            required
          />
        </div>

        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Tipo de Activo / Vehículo</label>
          <VortexInput
            value={paramForm.vehicleAssetType}
            onChange={(val) => onChangeParamForm({ ...paramForm, vehicleAssetType: String(val) })}
            required
          />
        </div>

        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Radio Geocerca Paradas (Metros)</label>
          <VortexInput
            type="number"
            value={paramForm.gpsGeofenceRadiusMeters}
            onChange={(val) => onChangeParamForm({ ...paramForm, gpsGeofenceRadiusMeters: Number(val) })}
            min={50}
            max={1000}
            required
          />
        </div>

        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Paradas Máximas Autorizadas</label>
          <VortexInput
            type="number"
            value={paramForm.maxAllowedStops}
            onChange={(val) => onChangeParamForm({ ...paramForm, maxAllowedStops: Number(val) })}
            min={0}
            required
          />
        </div>

        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Puntos de Control / Checkpoints Obligatorios</label>
          <VortexInput
            type="number"
            value={paramForm.mandatoryCheckpointsCount}
            onChange={(val) => onChangeParamForm({ ...paramForm, mandatoryCheckpointsCount: Number(val) })}
            min={0}
            required
          />
        </div>

        <div className="flex flex-col gap-4 justify-center bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
          <VortexCheckbox
            label="Permitir Tránsito Nocturno (22:00 a 05:00 hrs)"
            checked={paramForm.allowNightDriving}
            onChange={(checked) => onChangeParamForm({ ...paramForm, allowNightDriving: checked })}
          />

          <VortexCheckbox
            label="Permite Materiales Peligrosos (HazMat)"
            checked={paramForm.isHazardousMaterialAllowed}
            onChange={(checked) => onChangeParamForm({ ...paramForm, isHazardousMaterialAllowed: checked })}
          />
        </div>

        <div className="md:col-span-2 flex justify-end">
          <VortexButton
            type="submit"
            variant="primary"
            loading={loading} disabled={loading}
          >
            Guardar Parámetros de Ruta
          </VortexButton>
        </div>
      </form>
    </div>
  );
};
