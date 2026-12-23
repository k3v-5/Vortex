import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell,
  VortexSpinner,
  VortexStatusBadge,
 useVortexI18n, } from '../../components/vortex';
import { CrmActivityScheduleDto } from '../../types/modular-engine';

interface CommercialCrmActivitiesTabProps {
  activities: CrmActivityScheduleDto[];
  isLoadingData: boolean;
  onOpenNewActivityModal: () => void;
}

export const CommercialCrmActivitiesTab: React.FC<CommercialCrmActivitiesTabProps> = ({
  activities,
  isLoadingData,
  onOpenNewActivityModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">
          Calendario de Actividades Comerciales y Visitas
        </h2>
        <VortexButton variant="primary" size="sm" onClick={onOpenNewActivityModal}>
          <Plus className="w-3.5 h-3.5 mr-1" />
          Agendar Actividad
        </VortexButton>
      </div>

      <VortexBlockShell title={t('Compromisos y Seguimiento de Oportunidades')}>
        {isLoadingData ? (
          <div className="py-12 flex justify-center">
            <VortexSpinner />
          </div>
        ) : activities.length === 0 ? (
          <div className="text-center py-12 text-xs text-[var(--vtx-textMuted)]">
            No hay actividades agendadas.
          </div>
        ) : (
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-3">
            {activities.map((a) => (
              <div
                key={a.id}
                className="p-3 bg-[var(--vtx-bgSurface)] bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] shadow-sm"
              >
                <div className="flex justify-between items-start">
                  <span className="text-[10px] font-bold uppercase tracking-wider text-[var(--vtx-semanticCryoText)]">
                    {a.activityType}
                  </span>
                  <VortexStatusBadge
                    status={a.activityStatus}
                    labelOverride={a.activityStatus}
                  />
                </div>
                <div className="font-semibold text-xs text-[var(--vtx-textPrimary)] mt-1">
                  {a.subject}
                </div>
                <div className="text-[11px] text-[var(--vtx-textMuted)] mt-0.5">
                  {a.accountName} - {a.executiveName}
                </div>
                <p className="text-xs text-[var(--vtx-textSecondary)] mt-2 line-clamp-2">
                  {a.description}
                </p>
                <div className="mt-3 pt-2 border-t border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] flex justify-between items-center text-[11px] font-mono text-[var(--vtx-textMuted)]">
                  <span>{new Date(a.scheduledStartUtc).toLocaleString()}</span>
                </div>
              </div>
            ))}
          </div>
        )}
      </VortexBlockShell>
    </div>
  );
};
