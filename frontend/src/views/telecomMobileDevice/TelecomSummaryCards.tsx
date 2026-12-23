import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { TelecomSummaryDto } from './types';

interface TelecomSummaryCardsProps {
  summary: TelecomSummaryDto | null;
}

export const TelecomSummaryCards: React.FC<TelecomSummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="TEL-01"
        title={t('Cuentas & Planes Activos')}
        value={summary ? `${summary.totalAccounts} Ctas / ${summary.totalActivePlans} Planes` : '0 / 0'}
        unit="contratos corporativos"
        delta="+100%"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="TEL-02"
        title="Terminales en Inventario"
        value={summary ? summary.totalDevicesInStock : 0}
        unit={summary ? `${summary.totalDevicesAssigned} asignadas a personal` : '0 asignadas'}
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="TEL-03"
        title={t('Chips SIM & Asignaciones')}
        value={summary ? summary.totalActiveSimCards : 0}
        unit={summary ? `${summary.totalActiveAssignments} asignaciones activas` : '0 asignaciones'}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="TEL-04"
        title={t('Apps Móviles & Seguridad IMEI')}
        value={summary ? summary.totalRegisteredAppUsers : 0}
        unit="operadores enrolados"
        deltaStatus="warn"
      />
    </div>
  );
};
