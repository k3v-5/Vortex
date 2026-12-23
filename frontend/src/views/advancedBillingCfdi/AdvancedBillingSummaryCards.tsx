import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { AdvancedBillingSummaryKpisDto } from '../../types/modular-engine';

interface AdvancedBillingSummaryCardsProps {
  kpis: AdvancedBillingSummaryKpisDto | null;
}

export const AdvancedBillingSummaryCards: React.FC<AdvancedBillingSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
      <VortexKpiCard
        code="BIL-01"
        title="Prefacturas por Timbrar"
        value={kpis ? kpis.totalPrefacturasCount : 0}
        delta={kpis ? `$${kpis.totalPrefacturasAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}` : '$0.00'}
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="BIL-02"
        title={t('Facturación Timbrada')}
        value={kpis ? kpis.stampedInvoicesCount : 0}
        delta={kpis ? `$${kpis.stampedInvoicesAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}` : '$0.00'}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="BIL-03"
        title="Saldo Insoluto CxC"
        value={kpis ? `$${kpis.outstandingBalanceAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}` : '$0.00'}
        delta="Cuentas por cobrar"
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="BIL-04"
        title={t('Cancelaciones SAT')}
        value={kpis ? kpis.cancellationsSatCount : 0}
        delta="Con Acuse Fiscal"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="BIL-05"
        title={t('Bóveda Fiscal Digital')}
        value={kpis ? kpis.vaultDocumentsCount : 0}
        delta="Integridad Verificada"
        deltaStatus="ok"
      />
    </div>
  );
};
