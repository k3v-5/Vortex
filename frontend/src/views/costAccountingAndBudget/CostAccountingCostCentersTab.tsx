import React, { useMemo } from 'react';
import {
  VortexBlockShell,
  VortexButton,
  VortexSpinner,
  VortexEmptyState,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { PlusCircle } from 'lucide-react';
import { CostCenterDto } from '../../types/modular-engine';
import { getCostCenterColumns } from './costAccountingColumns';

interface CostAccountingCostCentersTabProps {
  loading: boolean;
  costCenters: CostCenterDto[];
  onNewCostCenter: () => void;
}

export const CostAccountingCostCentersTab: React.FC<CostAccountingCostCentersTabProps> = ({
  loading,
  costCenters,
  onNewCostCenter,
}) => {
  const { t } = useVortexI18n();
  const columns = useMemo(() => getCostCenterColumns(), []);

  return (
    <VortexBlockShell
      businessRulesKey="treasury"
      title={t('Catálogo Corporativo de Centros de Costos')}
      subtitle={t('Clasificación de unidades de negocio, sucursales y tipos de costo para asignación de pólizas y gastos')}
      headerExtra={
        <VortexButton
          variant="primary"
          size="sm"
          onClick={onNewCostCenter}
        >
          <PlusCircle className="w-4 h-4 mr-1.5" />
          Nuevo Centro de Costo
        </VortexButton>
      }
    >
      {loading ? (
        <div className="p-12 flex justify-center">
          <VortexSpinner size="lg" />
        </div>
      ) : costCenters.length === 0 ? (
        <VortexEmptyState
          title={t('No hay centros de costos registrados')}
          description="Registre centros de costo para vincular cuentas contables, gastos de viaje y órdenes de mantenimiento."
          actionLabel="Crear Primer Centro"
          onAction={onNewCostCenter}
        />
      ) : (
        <VortexDataTable
          columns={columns}
          data={costCenters}
          rowKey="id"
        />
      )}
    </VortexBlockShell>
  );
};
