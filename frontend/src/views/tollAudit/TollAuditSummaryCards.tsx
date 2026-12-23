import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { TollAuditKpisDto } from '../../types/modular-engine';

interface TollAuditSummaryCardsProps {
  kpis: TollAuditKpisDto | null;
}

export const TollAuditSummaryCards: React.FC<TollAuditSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="KPI-TOA-01"
        title={t('Casetas Registradas')}
        value={kpis?.totalBooths ?? 0}
        unit="casetas"
        delta="Tarifas por clase de ejes"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-TOA-02"
        title="TAGs Activos"
        value={kpis?.activeTags ?? 0}
        unit="tags"
        delta="IAVE, PASE, TeleVía"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-TOA-03"
        title={t('Cruces del Mes')}
        value={kpis?.totalCrossingsMonth ?? 0}
        unit="cruces"
        delta="Transacciones registradas"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-TOA-04"
        title={t('Gasto del Mes')}
        value={`$${(kpis?.totalChargedMonth ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit="MXN"
        delta="Importe total cobrado"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-TOA-05"
        title={t('Conciliados OK')}
        value={kpis?.reconciledCrossings ?? 0}
        unit="cruces"
        delta="Viajes & GPS verificados"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-TOA-06"
        title="Discrepancias"
        value={kpis?.pendingDiscrepancies ?? 0}
        unit="alertas"
        delta={`$${(kpis?.financialImpactDiscrepancies ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        deltaStatus={(kpis?.pendingDiscrepancies ?? 0) > 0 ? 'crit' : 'ok'}
      />
    </div>
  );
};
