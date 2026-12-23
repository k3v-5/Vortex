import React from 'react';
import { FolderPlus } from 'lucide-react';
import { DocumentAttachmentGroupDto } from '../../types/modular-engine';
import { VortexBlockShell, VortexButton, useVortexI18n } from '../../components/vortex';

interface PodDocumentControlGroupsTabProps {
  groups: DocumentAttachmentGroupDto[];
  onOpenNewGroupModal: () => void;
}

export const PodDocumentControlGroupsTab: React.FC<PodDocumentControlGroupsTabProps> = ({
  groups,
  onOpenNewGroupModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell
      title={t('Catálogo de Clasificación de Adjuntos')}
      subtitle={t('Estructuración de tipos de evidencia y ámbitos de aplicación')}
      headerExtra={
        <VortexButton
          variant="primary"
          onClick={onOpenNewGroupModal}
          icon={FolderPlus}
        >
          Nuevo Grupo
        </VortexButton>
      }
    >
      {groups.length === 0 ? (
        <div className="p-8 text-center text-xs text-[var(--vtx-textMuted)] border border-dashed border-[var(--vtx-borderDefault)] rounded-lg">
          No hay grupos de adjuntos configurados.
        </div>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
          {groups.map((g) => (
            <div
              key={g.id}
              className="p-4 rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgCanvas)]"
            >
              <div className="flex items-center justify-between pb-2 border-b border-[var(--vtx-borderDefault)]">
                <span className="font-bold text-[var(--vtx-textPrimary)]">{g.groupName}</span>
                <span className="text-xs font-mono px-2 py-0.5 rounded bg-[var(--vtx-bgSubtle)] border border-[var(--vtx-borderDefault)]">
                  {g.groupCode}
                </span>
              </div>
              <div className="mt-3 text-xs text-[var(--vtx-textSecondary)] space-y-1">
                <div>
                  <span className="font-semibold text-[var(--vtx-textPrimary)]">Ámbito:</span>{' '}
                  {g.appliesTo}
                </div>
                <div>
                  <span className="font-semibold text-[var(--vtx-textPrimary)]">{t('Descripción:')}</span>{' '}
                  {g.description || 'Sin descripción'}
                </div>
              </div>
            </div>
          ))}
        </div>
      )}
    </VortexBlockShell>
  );
};
