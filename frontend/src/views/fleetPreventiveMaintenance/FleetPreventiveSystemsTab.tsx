import React from 'react';
import { Plus } from 'lucide-react';
import {
  MechanicalSystemDto,
  PreventiveClassificationDto,
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexStatusBadge,
} from '../../components/vortex';

interface FleetPreventiveSystemsTabProps {
  systems: MechanicalSystemDto[];
  classifications: PreventiveClassificationDto[];
  onOpenSystemModal: () => void;
  onOpenClassificationModal: () => void;
}

export const FleetPreventiveSystemsTab: React.FC<FleetPreventiveSystemsTabProps> = ({
  systems,
  classifications,
  onOpenSystemModal,
  onOpenClassificationModal,
}) => {
  return (
    <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
      <div className="space-y-4">
        <div className="flex justify-between items-center">
          <div>
            <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
              Sistemas Mecánicos
            </h3>
            <p className="text-xs text-[var(--vtx-textMuted)]">Clasificación para diagnósticos y fallas J1939.</p>
          </div>
          <VortexButton
            variant="primary"
            size="sm"
            onClick={onOpenSystemModal}
          >
            <Plus className="w-4 h-4 mr-1.5" />
            Nuevo Sistema
          </VortexButton>
        </div>

        <div className="space-y-3">
          {systems.map((sys) => (
            <div
              key={sys.id}
              className="p-4 rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSurface)] flex items-start justify-between"
            >
              <div>
                <div className="flex items-center gap-2">
                  <span className="font-bold text-[var(--vtx-semanticCryoText)]">{sys.systemCode}</span>
                  <span className="font-medium text-[var(--vtx-textPrimary)]">{sys.name}</span>
                  <span className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-bgSubtle)] bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]">
                    {sys.subsystemCategory}
                  </span>
                </div>
                <p className="text-xs text-[var(--vtx-textMuted)] mt-1">{sys.description}</p>
              </div>
              <VortexStatusBadge status={sys.isActive ? 'ACTIVE' : 'INACTIVE'} labelOverride={sys.isActive ? 'Activo' : 'Inactivo'} />
            </div>
          ))}
        </div>
      </div>

      <div className="space-y-4">
        <div className="flex justify-between items-center">
          <div>
            <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
              Clasificación de Servicios Preventivos
            </h3>
            <p className="text-xs text-[var(--vtx-textMuted)]">Niveles de servicio y costos estándar.</p>
          </div>
          <VortexButton
            variant="primary"
            size="sm"
            onClick={onOpenClassificationModal}
          >
            <Plus className="w-4 h-4 mr-1.5" />
            Nueva Clasificación
          </VortexButton>
        </div>

        <div className="space-y-3">
          {classifications.map((cls) => (
            <div
              key={cls.id}
              className="p-4 rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSurface)] flex items-start justify-between"
            >
              <div>
                <div className="flex items-center gap-2">
                  <span className="font-bold text-[var(--vtx-semanticCryoText)]">{cls.classificationCode}</span>
                  <span className="font-medium text-[var(--vtx-textPrimary)]">{cls.name}</span>
                  {cls.requiresDockPit && (
                    <span className="text-[10px] px-2 py-0.5 rounded bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] font-semibold">
                      Requiere Fosa
                    </span>
                  )}
                </div>
                <p className="text-xs text-[var(--vtx-textMuted)] mt-1">{cls.description}</p>
                <div className="mt-2 text-xs flex gap-4 text-[var(--vtx-textMuted)]">
                  <span>Duración: <strong>{cls.estimatedDurationHours} horas</strong></span>
                  <span>Mano de Obra: <strong>${cls.standardLaborCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</strong></span>
                </div>
              </div>
              <VortexStatusBadge status={cls.isActive ? 'ACTIVE' : 'INACTIVE'} labelOverride={cls.isActive ? 'Activo' : 'Inactivo'} />
            </div>
          ))}
        </div>
      </div>
    </div>
  );
};
