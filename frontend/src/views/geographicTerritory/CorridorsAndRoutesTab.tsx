import React from 'react';
import {
  VortexButton,
  VortexBlockShell,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import { LogisticsCorridorDto } from './types';
import { PlusCircle } from 'lucide-react';

interface CorridorsAndRoutesTabProps {
  corridors: LogisticsCorridorDto[];
  corridorColumns: VortexDataTableColumn<LogisticsCorridorDto>[];
  onOpenCorridorModal: () => void;
}

export const CorridorsAndRoutesTab: React.FC<CorridorsAndRoutesTabProps> = ({
  corridors,
  corridorColumns,
  onOpenCorridorModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell
      title={t('Corredores Logísticos Troncales y Clasificación Carretera SCT')}
      subtitle="Validación de distancias oficiales, casetas de peaje, pesos y dimensiones (Full / Sencillo) y cambio controlado de ruta"
      headerExtra={
        <VortexButton
          variant="primary"
          size="sm"
          icon={PlusCircle}
          onClick={onOpenCorridorModal}
        >
          Nuevo Corredor
        </VortexButton>
      }
    >
      <VortexDataTable
        columns={corridorColumns}
        data={corridors}
        emptyMessage="No hay corredores logísticos registrados."
      />
    </VortexBlockShell>
  );
};
