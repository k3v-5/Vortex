import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { GeneralLedgerStatsDto } from '../../types/modular-engine';

interface GeneralLedgerSummaryCardsProps {
  stats: GeneralLedgerStatsDto | null;
}

export const GeneralLedgerSummaryCards: React.FC<GeneralLedgerSummaryCardsProps> = ({ stats }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-6 gap-4 my-6">
      <VortexKpiCard
        code="GL-ENTRIES"
        title="Pólizas Registradas"
        value={stats ? stats.totalJournalEntries : '...'}
        delta="Histórico general"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="GL-DEBITS"
        title={t('Cargos Totales (Debe)')}
        value={`$${stats ? stats.totalDebits.toLocaleString('es-MX', { minimumFractionDigits: 2 }) : '0.00'}`}
        delta="Afectaciones activas"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="GL-CREDITS"
        title={t('Abonos Totales (Haber)')}
        value={`$${stats ? stats.totalCredits.toLocaleString('es-MX', { minimumFractionDigits: 2 }) : '0.00'}`}
        delta="Afectaciones activas"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="GL-BALANCE"
        title={t('Cuadre de Pólizas')}
        value={stats ? `${stats.balancedEntriesPercentage}%` : '100%'}
        delta="Partida doble rigurosa"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="GL-PERIODS"
        title="Periodos Abiertos / Cerrados"
        value={stats ? `${stats.openPeriodsCount} / ${stats.closedPeriodsCount}` : '...'}
        delta="Candados por módulo"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="GL-DIOT"
        title={t('Base Erogaciones DIOT')}
        value={`$${stats ? stats.diotMonthlyTotal.toLocaleString('es-MX', { minimumFractionDigits: 2 }) : '0.00'}`}
        delta="Layout A-29 SAT"
        deltaStatus="cryo"
      />
    </div>
  );
};
