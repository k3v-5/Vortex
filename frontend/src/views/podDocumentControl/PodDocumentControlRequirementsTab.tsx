import React from 'react';
import { Plus } from 'lucide-react';
import { ClientDocumentRequirementDto } from '../../types/modular-engine';
import {
  VortexBlockShell,
  VortexButton,
  VortexDataTable,
  VortexDataTableColumn,
 useVortexI18n, } from '../../components/vortex';

interface PodDocumentControlRequirementsTabProps {
  requirements: ClientDocumentRequirementDto[];
  columns: VortexDataTableColumn<ClientDocumentRequirementDto>[];
  onOpenNewRequirementModal: () => void;
}

export const PodDocumentControlRequirementsTab: React.FC<PodDocumentControlRequirementsTabProps> = ({
  requirements,
  columns,
  onOpenNewRequirementModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell
      title={t('Matriz de Requisitos Documentales por Cliente')}
      subtitle={t('Checklists obligatorios y condiciones para permitir la liberación de facturación')}
      headerExtra={
        <VortexButton
          variant="primary"
          onClick={onOpenNewRequirementModal}
          icon={Plus}
        >
          Nuevo Requisito
        </VortexButton>
      }
    >
      <VortexDataTable
        data={requirements}
        columns={columns}
        emptyMessage="Configure las reglas documentales por cliente para validar la facturación."
      />
    </VortexBlockShell>
  );
};
