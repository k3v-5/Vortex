import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { ExpenseVoucherSummaryKpisDto } from '../../types/modular-engine';

interface TravelExpenseVoucherAuditSummaryCardsProps {
  kpis: ExpenseVoucherSummaryKpisDto | null;
}

export const TravelExpenseVoucherAuditSummaryCards: React.FC<TravelExpenseVoucherAuditSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
      <VortexKpiCard
        code="EXP-01"
        title="Solicitudes Activas"
        value={kpis?.totalActiveRequests || 0}
        delta="En ruta / proceso"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="EXP-02"
        title="Pendiente Comprobar"
        value={kpis?.pendingVerificationCount || 0}
        delta="Dispersado a operadores"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="EXP-03"
        title={t('En Auditoría Contable')}
        value={kpis?.pendingAccountingAuditCount || 0}
        delta="Revisión fiscal SAT"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="EXP-04"
        title={t('Dispersado Mensual')}
        value={`$${(kpis?.totalDisbursedMonth || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta="Anticipos acumulados"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="EXP-05"
        title="Saldo a Reembolsar"
        value={`$${(kpis?.totalRefundBalance || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta="Saldos netos pendientes"
        deltaStatus="crit"
      />
    </div>
  );
};
