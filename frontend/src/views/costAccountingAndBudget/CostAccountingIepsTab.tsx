import React, { useMemo } from 'react';
import {
  VortexBlockShell,
  VortexButton,
  VortexSpinner,
  VortexEmptyState,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { PlusCircle } from 'lucide-react';
import { TaxFuelIepsCostParameterDto } from '../../types/modular-engine';
import { getTaxFuelIepsColumns } from './costAccountingColumns';

interface CostAccountingIepsTabProps {
  loading: boolean;
  taxFuelIeps: TaxFuelIepsCostParameterDto[];
  onNewIeps: () => void;
}

export const CostAccountingIepsTab: React.FC<CostAccountingIepsTabProps> = ({
  loading,
  taxFuelIeps,
  onNewIeps,
}) => {
  const { t } = useVortexI18n();
  const columns = useMemo(() => getTaxFuelIepsColumns(), []);

  return (
    <VortexBlockShell
      title="Parámetros y Estímulos Fiscales de IEPS Combustible"
      subtitle={t('Decretos oficiales SHCP, estímulo fiscal por litro y cuota neta efectiva acreditable en diesel/gasolina')}
      headerExtra={
        <VortexButton
          variant="primary"
          size="sm"
          onClick={onNewIeps}
        >
          <PlusCircle className="w-4 h-4 mr-1.5" />
          Nuevo Decreto IEPS
        </VortexButton>
      }
    >
      {loading ? (
        <div className="p-12 flex justify-center">
          <VortexSpinner size="lg" />
        </div>
      ) : taxFuelIeps.length === 0 ? (
        <VortexEmptyState
          title="No hay parámetros de IEPS registrados"
          description="Registre los decretos semanales de IEPS para calcular el crédito fiscal de combustible de la flota."
          actionLabel="Registrar Decreto"
          onAction={onNewIeps}
        />
      ) : (
        <VortexDataTable
          columns={columns}
          data={taxFuelIeps}
          rowKey="id"
        />
      )}
    </VortexBlockShell>
  );
};
