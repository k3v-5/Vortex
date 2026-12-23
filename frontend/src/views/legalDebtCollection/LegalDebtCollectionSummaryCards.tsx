import React from 'react';
import { LegalDebtCollectionKpis } from '../../types/modular-engine';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';

interface LegalDebtCollectionSummaryCardsProps {
  kpis: LegalDebtCollectionKpis;
}

export const LegalDebtCollectionSummaryCards: React.FC<LegalDebtCollectionSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-4 lg:grid-cols-8 gap-3">
      <VortexKpiCard
        code="LEGAL-01"
        title={t('Cartera Litigiosa')}
        value={`$${(kpis.totalDebtInLitigationMxn / 1000000).toFixed(2)}M`}
        delta="Capital en demanda"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="LEGAL-02"
        title={t('Mora > 90 Días')}
        value={`$${(kpis.totalOverdueDebtAbove90DaysMxn / 1000000).toFixed(2)}M`}
        delta="Mora crítica"
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="LEGAL-03"
        title={t('Demandas Activas')}
        value={String(kpis.activeLitigationCasesCount)}
        delta="Expedientes en juzgado"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="LEGAL-04"
        title={t('Embargos Trabados')}
        value={String(kpis.activePrecautionaryEmbargoesCount)}
        delta="Aseguramiento precautorio"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="LEGAL-05"
        title={t('Convenios Vigentes')}
        value={String(kpis.activeDebtAgreementsCount)}
        delta="Reestructuración activa"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="LEGAL-06"
        title={t('Monto Recuperado')}
        value={`$${(kpis.totalRecoveredLitigationAmountMxn / 1000000).toFixed(2)}M`}
        delta="Cobro efectivo"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="LEGAL-07"
        title="Quebrantos Fiscales"
        value={`$${(kpis.totalWrittenOffAmountMxn / 1000).toFixed(0)}k`}
        delta="Castigo LISR Art 27"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="LEGAL-08"
        title="Tasa Recuperación"
        value={`${kpis.litigationRecoveryRatePercentage.toFixed(1)}%`}
        delta="Éxito judicial"
        deltaStatus="ok"
      />
    </div>
  );
};
