import React from 'react';
import {
  VortexButton,
  VortexBlockShell,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import { SoilTerrainTypeDto } from './types';
import { PlusCircle } from 'lucide-react';

interface SoilAndTerrainTabProps {
  soilTypes: SoilTerrainTypeDto[];
  soilTypeColumns: VortexDataTableColumn<SoilTerrainTypeDto>[];
  onOpenSoilModal: () => void;
}

export const SoilAndTerrainTab: React.FC<SoilAndTerrainTabProps> = ({
  soilTypes,
  soilTypeColumns,
  onOpenSoilModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell
      title={t('Catálogo de Tipos de Suelo y Resistencia de Rodamiento')}
      subtitle={t('Coeficientes de fricción, impacto en desgaste de neumáticos y requerimientos de tracción')}
      headerExtra={
        <VortexButton
          variant="primary"
          size="sm"
          icon={PlusCircle}
          onClick={onOpenSoilModal}
        >
          Nuevo Tipo de Suelo
        </VortexButton>
      }
    >
      <VortexDataTable
        columns={soilTypeColumns}
        data={soilTypes}
        emptyMessage="No hay tipos de suelo registrados."
      />
    </VortexBlockShell>
  );
};
