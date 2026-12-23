import React from 'react';
import {
  VortexBlockShell,
  VortexEnterpriseDataGrid,
 useVortexI18n, } from '../../components/vortex';
import {
  AccountingPeriodControlDto,
  CompanyAccountingParameterDto,
} from './types';
import {
  getPeriodsColumns,
  getParamsColumns,
} from './financialStatementsColumns';

interface PeriodsAndParamsTabProps {
  periods: AccountingPeriodControlDto[];
  parameters: CompanyAccountingParameterDto[];
  onClosePeriod: (period: AccountingPeriodControlDto) => void;
  onEditParam: (param: CompanyAccountingParameterDto) => void;
}

export const PeriodsAndParamsTab: React.FC<PeriodsAndParamsTabProps> = ({
  periods,
  parameters,
  onClosePeriod,
  onEditParam,
}) => {
  const { t } = useVortexI18n();
  const periodsColumns = getPeriodsColumns(onClosePeriod);
  const paramsColumns = getParamsColumns(onEditParam);

  return (
    <div className="space-y-6">
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        <VortexBlockShell
          title={t('Control y Cierre de Periodos Contables 2026')}
          subtitle={t('Administración de apertura y cierre de meses con congelamiento de pólizas y firma digital auditada.')}
        >
          <VortexEnterpriseDataGrid
            columns={periodsColumns}
            data={periods}
            title={t('Calendario Fiscal y Estatus')}
          />
        </VortexBlockShell>

        <VortexBlockShell
          title="Parámetros Contables Corporativos por Empresa"
          subtitle={t('Configuración para cuentas de resultado, depreciación y candados de balanza fiscal.')}
        >
          <VortexEnterpriseDataGrid
            columns={paramsColumns}
            data={parameters}
            title="Reglas Contables Parametrizadas"
          />
        </VortexBlockShell>
      </div>
    </div>
  );
};
