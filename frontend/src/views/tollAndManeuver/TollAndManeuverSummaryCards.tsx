import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import {
  TollAndManeuverSummaryDto,
  TollCrossingTransactionDto,
  LoadingUnloadingManeuverVoucherDto,
} from '../../types/modular-engine';

interface TollAndManeuverSummaryCardsProps {
  summary: TollAndManeuverSummaryDto | null;
  boothsCount: number;
  tagsCount: number;
  crossings: TollCrossingTransactionDto[];
  maneuvers: LoadingUnloadingManeuverVoucherDto[];
}

export const TollAndManeuverSummaryCards: React.FC<TollAndManeuverSummaryCardsProps> = ({
  summary,
  boothsCount,
  tagsCount,
  crossings,
  maneuvers,
}) => {
  const { t } = useVortexI18n();
  const unauthorizedCount =
    summary?.unauthorizedCrossingsCount ??
    crossings.filter((c) => c.auditStatus === 'CRUCE_NO_AUTORIZADO').length;

  const tollTotal =
    summary?.monthlyTollExpenseAmount ??
    crossings.reduce((acc, c) => acc + c.chargedAmount, 0);

  const maneuverTotal =
    summary?.monthlyManeuverExpenseAmount ??
    maneuvers.reduce((acc, m) => acc + m.totalAmount, 0);

  return (
    <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="KPI-TAM-01"
        title={t('Casetas & Tags Activos')}
        value={summary?.activeTollBoothsCount ?? boothsCount}
        unit="casetas"
        delta={`${summary?.activeTagsCount ?? tagsCount} tags`}
        deltaStatus="ok"
      />

      <VortexKpiCard
        code="KPI-TAM-02"
        title={t('Cruces del Mes & Gasto Peajes')}
        value={summary?.monthlyCrossingsCount ?? crossings.length}
        unit="cruces"
        delta={`$${tollTotal.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        deltaStatus="ok"
      />

      <VortexKpiCard
        code="KPI-TAM-03"
        title="Vales Maniobras & Intermodal"
        value={summary?.monthlyManeuversCount ?? maneuvers.length}
        unit="vales"
        delta={`$${maneuverTotal.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        deltaStatus="ok"
      />

      <VortexKpiCard
        code="KPI-TAM-04"
        title={t('Alertas Desvío / Ejes')}
        value={unauthorizedCount}
        unit="alertas"
        delta={`$${(summary?.axleDiscrepancyAmount ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        deltaStatus={unauthorizedCount > 0 ? 'crit' : 'ok'}
      />
    </div>
  );
};
