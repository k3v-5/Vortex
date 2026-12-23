import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { FuelSummaryKpiDto } from '../../types/modular-engine';

interface FuelAndDieselSummaryCardsProps {
  summary: FuelSummaryKpiDto | null;
}

export const FuelAndDieselSummaryCards: React.FC<FuelAndDieselSummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-6 gap-3">
      <VortexKpiCard
        code="KPI-COMB-01"
        title="Vales Emitidos"
        value={summary?.totalVouchersIssued || 0}
        unit="VALES"
        delta={`${summary?.pendingApprovalCount || 0} por autorizar`}
        deltaStatus={summary?.pendingApprovalCount ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-COMB-02"
        title={t('Litros Autorizados')}
        value={(summary?.totalLitersAuthorized || 0).toLocaleString()}
        unit="LITROS"
        delta="Presupuesto combustible"
      />
      <VortexKpiCard
        code="KPI-COMB-03"
        title={t('Cargas Registradas')}
        value={summary?.totalChargesRecorded || 0}
        unit="CARGAS"
        delta={`${summary?.unmatchedChargesCount || 0} sin vale`}
        deltaStatus={summary?.unmatchedChargesCount ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-COMB-04"
        title={t('Monto Facturado')}
        value={`$${(summary?.totalAmountCharged || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit="MXN"
        delta="Consumo acumulado"
      />
      <VortexKpiCard
        code="KPI-COMB-05"
        title={t('Cargas Conciliadas')}
        value={summary?.reconciledChargesCount || 0}
        unit="TOTAL"
        delta={`${summary?.dispersedChargesCount || 0} dispersadas`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-COMB-06"
        title="Varianza Neta"
        value={`${(summary?.totalLitersVariance || 0).toFixed(1)} L`}
        unit="DIFERENCIA"
        delta={(summary?.totalLitersVariance || 0) > 0 ? 'Excedente en ruta' : 'Sin desvío'}
        deltaStatus={(summary?.totalLitersVariance || 0) > 50 ? 'crit' : 'ok'}
      />
    </div>
  );
};
