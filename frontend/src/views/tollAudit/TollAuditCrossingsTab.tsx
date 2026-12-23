import React from 'react';
import {
  VortexButton,
  VortexDataTable,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { TollCrossingEventDto } from '../../types/modular-engine';
import { TollAuditState } from './useTollAuditState';
import { getCrossingColumns } from './tollAuditColumns';

interface TollAuditCrossingsTabProps {
  state: TollAuditState;
  onRefresh: () => void;
  onOpenReconcileCrossing: (c: TollCrossingEventDto) => void;
}

export const TollAuditCrossingsTab: React.FC<TollAuditCrossingsTabProps> = ({
  state,
  onRefresh,
  onOpenReconcileCrossing,
}) => {
  const { t } = useVortexI18n();
  const {
    crossings,
    filterEconomicNumber,
    setFilterEconomicNumber,
    filterCrossingStatus,
    setFilterCrossingStatus,
    setShowImportModal,
  } = state;

  const crossingColumns = React.useMemo(
    () => getCrossingColumns(onOpenReconcileCrossing),
    [onOpenReconcileCrossing]
  );

  return (
    <div className="space-y-4">
      <div className="flex flex-col md:flex-row justify-between items-center gap-4">
        <div className="flex items-center gap-3 w-full md:w-auto">
          <VortexInput
            placeholder={t('Filtrar por No. Económico...')}
            value={filterEconomicNumber}
            onChange={(val) => setFilterEconomicNumber(val)}
          />
          <VortexSelect
            value={filterCrossingStatus}
            onChange={(val) => setFilterCrossingStatus(val)}
            options={[
              { value: '', label: 'Todos los Estatus' },
              { value: 'Pending', label: 'Pendientes de Conciliar' },
              { value: 'Reconciled', label: 'Conciliados (Match GPS)' },
              { value: 'DiscrepancyAxles', label: 'Discrepancia de Ejes' },
              { value: 'UnauthorizedCrossing', label: 'Caseta No Autorizada' },
              { value: 'InClarification', label: 'En Aclaración' },
              { value: 'DeductedFromDriver', label: 'Deducido a Operador' },
              { value: 'DeductedFromSubcontractor', label: 'Deducido a Permisionario' },
            ]}
          />
          <VortexButton
            variant="secondary"
            onClick={onRefresh}
          >
            
            {t('Filtrar')}
          </VortexButton>
        </div>

        <div className="flex gap-2">
          <VortexButton
            variant="primary"
            onClick={() => setShowImportModal(true)}
          >
            Importar Cruces (Layout Concesionaria)
          </VortexButton>
        </div>
      </div>

      <VortexDataTable<TollCrossingEventDto>
        columns={crossingColumns}
        data={crossings}
        emptyText="No se encontraron cruces electrónicos registrados para los filtros aplicados."
      />
    </div>
  );
};
