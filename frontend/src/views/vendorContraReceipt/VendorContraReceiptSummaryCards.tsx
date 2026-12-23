import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { VendorContraReceiptDashboardSummaryDto } from '../../types/modular-engine';
import { formatCurrency } from './vendorContraReceiptColumns';

interface VendorContraReceiptSummaryCardsProps {
  dashboard: VendorContraReceiptDashboardSummaryDto | null;
}

export const VendorContraReceiptSummaryCards: React.FC<VendorContraReceiptSummaryCardsProps> = ({ dashboard }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-5 gap-4">
      <VortexKpiCard
        code="VCR-ACT"
        title={t('Contra-Recibos Activos')}
        value={dashboard?.totalActiveContraReceipts ?? 0}
        delta="En revisión o autorizados"
        deltaStatus="cryo"
      />

      <VortexKpiCard
        code="VCR-BAL"
        title={t('Cartera CxP Pendiente')}
        value={formatCurrency(dashboard?.totalPayableBalanceAmount)}
        delta="Por liquidar a proveedores"
        deltaStatus="warn"
      />

      <VortexKpiCard
        code="VCR-CFDI"
        title={t('CFDIs en Bóveda')}
        value={dashboard?.totalValidatedCfdisThisMonth ?? 0}
        delta="Validados ante el SAT"
        deltaStatus="ok"
      />

      <VortexKpiCard
        code="VCR-EFOS"
        title={t('Alertas EFOS 69-B')}
        value={dashboard?.totalEfosAlertsDetected ?? 0}
        delta="Riesgo fiscal detectado"
        deltaStatus={(dashboard?.totalEfosAlertsDetected || 0) > 0 ? 'crit' : 'ok'}
      />

      <VortexKpiCard
        code="VCR-DIOT"
        title={t('IVA DIOT Acreditable')}
        value={formatCurrency(dashboard?.totalDiotVatCreditableAmount)}
        delta={`${dashboard?.totalDiotRecordsCurrentPeriod ?? 0} operaciones`}
        deltaStatus="cryo"
      />
    </div>
  );
};
