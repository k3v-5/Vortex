import React from 'react';
import {
  VortexButton,
  VortexBlockShell,
  VortexDataTable,
} from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import { GeographicCoordinatesDto } from './types';
import { PlusCircle } from 'lucide-react';

interface GeocodingAndGpsTabProps {
  coordinates: GeographicCoordinatesDto[];
  coordinateColumns: VortexDataTableColumn<GeographicCoordinatesDto>[];
  onOpenCoordinatesModal: () => void;
}

export const GeocodingAndGpsTab: React.FC<GeocodingAndGpsTabProps> = ({
  coordinates,
  coordinateColumns,
  onOpenCoordinatesModal,
}) => {
  return (
    <VortexBlockShell
      title="Registro de Coordenadas Geodésicas GPS y Puntos de Interés"
      subtitle="Patios de maniobras, terminales aduanales, clientes y almacenes con verificación de geocerca"
      headerExtra={
        <VortexButton
          variant="primary"
          size="sm"
          icon={PlusCircle}
          onClick={onOpenCoordinatesModal}
        >
          Registrar Coordenadas
        </VortexButton>
      }
    >
      <VortexDataTable
        columns={coordinateColumns}
        data={coordinates}
        emptyMessage="No hay coordenadas registradas."
      />
    </VortexBlockShell>
  );
};
