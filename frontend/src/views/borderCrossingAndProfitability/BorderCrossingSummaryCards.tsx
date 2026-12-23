import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { ProfitabilityExecutiveSummary, BorderCrossingTransferItem } from './types';

interface BorderCrossingSummaryCardsProps {
  profitabilitySummary: ProfitabilityExecutiveSummary | null;
  transfers: BorderCrossingTransferItem[];
  dryRunTransfers: BorderCrossingTransferItem[];
}

export const BorderCrossingSummaryCards: React.FC<BorderCrossingSummaryCardsProps> = ({
  profitabilitySummary,
  transfers,
  dryRunTransfers,
}) => {
  const { t } = useVortexI18n();
  const avgMargin = profitabilitySummary?.averageMarginPercent ?? 0;
  const totalGrossProfit = profitabilitySummary?.totalGrossProfitMxn ?? 0;

  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="BC-01"
        title="Viajes Evaluados"
        value={profitabilitySummary?.totalTripsAnalyzed ?? transfers.length}
        delta="Operaciones analizadas"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="BC-02"
        title={t('Margen Bruto Promedio')}
        value={`${avgMargin.toFixed(1)}%`}
        delta="Meta institucional >= 20.0%"
        deltaStatus={avgMargin >= 20 ? 'ok' : 'warn'}
      />
      <VortexKpiCard
        code="BC-03"
        title={t('Movimientos en Falso')}
        value={dryRunTransfers.length}
        delta="Falsos fletes reportados"
        deltaStatus={dryRunTransfers.length > 0 ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="BC-04"
        title="Utilidad Acumulada"
        value={`$${totalGrossProfit.toLocaleString('es-MX', { minimumFractionDigits: 0, maximumFractionDigits: 0 })} MXN`}
        delta="Utilidad bruta consolidada"
        deltaStatus="ok"
      />
    </div>
  );
};
