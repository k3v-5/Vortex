import React from 'react';
import { Activity, Sliders, Building, Plus, MapPin } from 'lucide-react';
import { VortexButton, VortexDataTable } from '../../components/vortex';
import {
  PredictiveUnitServiceProjectionDto,
  PredictiveMaintenancePlanDto,
  MaintenanceWorkshopDto,
} from '../../types/modular-engine';
import { projectionColumns } from './predictiveMaintenanceColumns';

interface PredictiveMaintenancePlansTabProps {
  projections: PredictiveUnitServiceProjectionDto[];
  plans: PredictiveMaintenancePlanDto[];
  workshops: MaintenanceWorkshopDto[];
  onOpenPlanModal: () => void;
  onOpenWorkshopModal: () => void;
}

export const PredictiveMaintenancePlansTab: React.FC<PredictiveMaintenancePlansTabProps> = ({
  projections,
  plans,
  workshops,
  onOpenPlanModal,
  onOpenWorkshopModal,
}) => {
  return (
    <div className="space-y-6">
      <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl overflow-hidden shadow-sm p-5 space-y-4">
        <div>
          <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
            <Activity className="h-5 w-5 text-[var(--vtx-semanticCryoText)]" />
            Proyección Predictiva de Servicios por Unidad
          </h3>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Cálculo automático de kilómetros restantes antes de vencimiento según telemetría ECM en tiempo real.
          </p>
        </div>

        <VortexDataTable
          columns={projectionColumns}
          data={projections}
          emptyText="No hay proyecciones de servicio activas."
          rowKey="unitId"
        />
      </div>

      <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl overflow-hidden shadow-sm p-5 space-y-4">
        <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-2">
          <div>
            <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
              <Sliders className="h-5 w-5 text-[var(--vtx-semanticCryoText)]" />
              Catálogo de Planes Preventivos & Políticas de Taller
            </h3>
            <p className="text-xs text-[var(--vtx-textMuted)]">
              Configuración de intervalos de kilometraje, horas de motor y umbrales de pre-alerta.
            </p>
          </div>
          <VortexButton
            onClick={onOpenPlanModal}
            variant="primary"
            icon={Plus}
          >
            Nuevo Plan
          </VortexButton>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          {plans.map((pl) => (
            <div key={pl.id} className="border border-[var(--vtx-borderDefault)] rounded-lg p-4 space-y-2 bg-[var(--vtx-bgElevated)]">
              <div className="flex justify-between items-center">
                <span className="text-xs font-bold text-[var(--vtx-semanticCryoText)]">{pl.planCode}</span>
                <span className="text-xs font-semibold px-2 py-0.5 bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] rounded">
                  {pl.serviceType}
                </span>
              </div>
              <h4 className="font-bold text-[var(--vtx-textPrimary)]">{pl.planName}</h4>
              <p className="text-xs text-[var(--vtx-textSecondary)]">Familia: {pl.vehicleModelFamily}</p>
              <div className="grid grid-cols-2 gap-2 text-xs text-[var(--vtx-textSecondary)] pt-2 border-t border-[var(--vtx-borderDefault)]">
                <div>
                  <span className="text-[var(--vtx-textMuted)]">Intervalo km:</span> {pl.intervalKm.toLocaleString()} km
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)]">Intervalo hrs:</span> {pl.intervalHours.toLocaleString()} hrs
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)]">Pre-alerta km:</span> {pl.advanceWarningKm.toLocaleString()} km
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)]">Tolerancia gracia:</span> {pl.graceExcessKmAllowed.toLocaleString()} km
                </div>
              </div>
              {pl.checklistSummary && (
                <p className="text-xs text-[var(--vtx-textMuted)] italic pt-1">{pl.checklistSummary}</p>
              )}
            </div>
          ))}
        </div>
      </div>

      <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl overflow-hidden shadow-sm p-5 space-y-4">
        <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-2">
          <div>
            <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
              <Building className="h-5 w-5 text-[var(--vtx-semanticCryoText)]" />
              Talleres Mecánicos Propios & Centros Externos
            </h3>
            <p className="text-xs text-[var(--vtx-textMuted)]">
              Infraestructura de bahías de servicio, tarifas de mano de obra y convenios de patio.
            </p>
          </div>
          <VortexButton
            onClick={onOpenWorkshopModal}
            variant="primary"
            icon={Plus}
          >
            Nuevo Taller
          </VortexButton>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          {workshops.map((ws) => (
            <div key={ws.id} className="border border-[var(--vtx-borderDefault)] rounded-lg p-4 space-y-2 bg-[var(--vtx-bgElevated)]">
              <div className="flex justify-between items-center">
                <span className="text-xs font-bold text-[var(--vtx-semanticCryoText)]">{ws.workshopCode}</span>
                <span className={`text-xs font-semibold px-2 py-0.5 rounded ${
                  ws.workshopType === 'PROPIO_PATIO'
                    ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
                    : 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
                }`}>
                  {ws.workshopType}
                </span>
              </div>
              <h4 className="font-bold text-[var(--vtx-textPrimary)]">{ws.workshopName}</h4>
              <p className="text-xs text-[var(--vtx-textSecondary)] flex items-center gap-1">
                <MapPin className="h-3.5 w-3.5 text-[var(--vtx-textMuted)]" />
                {ws.yardLocation || ws.address || 'Sin dirección registrada'}
              </p>
              <div className="grid grid-cols-2 gap-2 text-xs text-[var(--vtx-textSecondary)] pt-2 border-t border-[var(--vtx-borderDefault)]">
                <div>
                  <span className="text-[var(--vtx-textMuted)]">Bahías:</span> {ws.capacityBays}
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)]">Tarifa MO/hr:</span> ${ws.hourlyLaborRate.toFixed(2)}
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)]">Encargado:</span> {ws.managerName || 'N/A'}
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)]">Teléfono:</span> {ws.contactPhone || 'N/A'}
                </div>
              </div>
            </div>
          ))}
        </div>
      </div>
    </div>
  );
};
