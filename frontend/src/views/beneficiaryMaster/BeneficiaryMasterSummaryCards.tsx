import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { BeneficiaryKpis } from './types';

interface BeneficiaryMasterSummaryCardsProps {
  tokens: any;
  kpis: BeneficiaryKpis;
}

export const BeneficiaryMasterSummaryCards: React.FC<BeneficiaryMasterSummaryCardsProps> = ({
  tokens,
  kpis,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4 mb-6">
      <VortexKpiCard
        code="KPI-BEN-TOTAL"
        tokens={tokens}
        title={t('Beneficiarios Registrados')}
        value={kpis.total.toString()}
        unit="Activos"
        delta={`${kpis.active} activos`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-BEN-CARRIERS"
        tokens={tokens}
        title={t('Líneas y Socios Fleteros')}
        value={kpis.carriers.toString()}
        unit="Tercerizados"
        delta="Permisionarios"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-BEN-CLABE"
        tokens={tokens}
        title={t('Cuentas CLABE Validadas')}
        value={kpis.verifiedAccounts.toString()}
        unit="Cuentas"
        delta="Dispersión SPEI"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-BEN-SAT"
        tokens={tokens}
        title={t('Cumplimiento Fiscal SAT')}
        value={kpis.satCompliant.toString()}
        unit="Opinión 32-D"
        delta="Positiva vigente"
        deltaStatus="ok"
      />
    </div>
  );
};
