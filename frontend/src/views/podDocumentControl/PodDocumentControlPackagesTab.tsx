import React from 'react';
import { Plus } from 'lucide-react';
import { TripDocumentPackageDto } from '../../types/modular-engine';
import {
  VortexBlockShell,
  VortexButton,
  VortexDataTable,
  VortexDataTableColumn,
 useVortexI18n, } from '../../components/vortex';

interface PodDocumentControlPackagesTabProps {
  packages: TripDocumentPackageDto[];
  columns: VortexDataTableColumn<TripDocumentPackageDto>[];
  onOpenNewPackageModal: () => void;
}

export const PodDocumentControlPackagesTab: React.FC<PodDocumentControlPackagesTabProps> = ({
  packages,
  columns,
  onOpenNewPackageModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell
      title={t('Expedientes Digitales de Entrega')}
      subtitle={t('Monitoreo de integración de remisiones, cartas de porte y soportes para facturación')}
      headerExtra={
        <VortexButton
          variant="primary"
          onClick={onOpenNewPackageModal}
          icon={Plus}
        >
          Registrar Bitácora
        </VortexButton>
      }
    >
      <VortexDataTable
        data={packages}
        columns={columns}
        emptyMessage="No hay bitácoras de viaje activas en la mesa de control documental."
      />
    </VortexBlockShell>
  );
};
