import React from 'react';
import {
  VortexBlockShell,
  VortexSpinner,
  VortexEmptyState,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { DistributionCenterDto } from '../../types/modular-engine';
import { getCenterColumns } from './distributionNetworkColumns';

interface DistributionNetworkCentersTabProps {
  loading: boolean;
  centers: DistributionCenterDto[];
  onOpenDetail: (centerId: number) => void;
}

export const DistributionNetworkCentersTab: React.FC<DistributionNetworkCentersTabProps> = ({
  loading,
  centers,
  onOpenDetail,
}) => {
  const { t } = useVortexI18n();
  const centerColumns = getCenterColumns(onOpenDetail);

  return (
    <VortexBlockShell
      businessRulesKey="fleet"
      title={t('Catálogo Operativo de Distribución')}
      subtitle={t('Monitoreo de concesionarios autorizados, almacenes y terminales de carga')}
    >
      {loading ? (
        <div className="py-12 flex justify-center">
          <VortexSpinner size="lg" />
        </div>
      ) : centers.length === 0 ? (
        <VortexEmptyState
          title={t('No hay centros de distribución registrados')}
          description="Haga clic en 'Nuevo Centro' para dar de alta la primera instalación logística."
        />
      ) : (
        <VortexDataTable
          data={centers}
          columns={centerColumns}
        />
      )}
    </VortexBlockShell>
  );
};
