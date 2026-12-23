import React from 'react';
import {
  VortexBlockShell,
  VortexButton,
  VortexDataTable,
  VortexDataTableColumn,
  useVortexTheme,
} from '../../components/vortex';
import { Plus } from 'lucide-react';
import {
  PersonnelChecklistSectionDto,
  PersonnelChecklistItemDto,
} from '../../types/modular-engine';

interface CorporateGovernanceChecklistsTabProps {
  checklists: PersonnelChecklistSectionDto[];
  columns: VortexDataTableColumn<PersonnelChecklistItemDto>[];
  onOpenSectionModal: () => void;
  onOpenItemModal: () => void;
}

export const CorporateGovernanceChecklistsTab: React.FC<CorporateGovernanceChecklistsTabProps> = ({
  checklists,
  columns,
  onOpenSectionModal,
  onOpenItemModal,
}) => {
  const { tokens } = useVortexTheme();

  return (
    <div className="space-y-6">
      <div className="flex justify-between items-center">
        <h2 className="text-lg font-bold" style={{ color: tokens.textPrimary }}>
          Matriz de Checklists y Requisitos Documentales
        </h2>
        <div className="flex gap-2">
          <VortexButton
            variant="secondary"
            onClick={onOpenSectionModal}
          >
            <Plus className="w-4 h-4 mr-1.5" />
            Nueva Sección
          </VortexButton>
          <VortexButton
            variant="primary"
            onClick={onOpenItemModal}
          >
            <Plus className="w-4 h-4 mr-1.5" />
            Nuevo Requisito
          </VortexButton>
        </div>
      </div>

      <div className="space-y-4">
        {checklists.map((sec) => (
          <VortexBlockShell
            key={sec.id}
            title={`${sec.sectionCode} - ${sec.sectionName}`}
          >
            <div className="text-xs mb-3" style={{ color: tokens.textMuted }}>
              Categoría Objetivo: <strong>{sec.targetWorkerCategory}</strong> • Obligatoria: <strong>{sec.isMandatory ? 'Sí' : 'No'}</strong>
            </div>
            <VortexDataTable
              columns={columns}
              data={sec.items}
              emptyMessage="No hay requisitos documentales en esta sección."
            />
          </VortexBlockShell>
        ))}
      </div>
    </div>
  );
};
