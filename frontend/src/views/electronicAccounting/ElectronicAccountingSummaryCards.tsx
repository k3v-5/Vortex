import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { ElectronicAccountingSummaryDto } from './types';

interface SummaryCardsProps {
  summary: ElectronicAccountingSummaryDto | null;
  affectableAccountsCount: number;
  totalVouchersCount: number;
  balancedVouchersCount: number;
  totalDebits: number;
  xmlBatchesCount: number;
}

export const ElectronicAccountingSummaryCards: React.FC<SummaryCardsProps> = ({
  summary,
  affectableAccountsCount,
  totalVouchersCount,
  balancedVouchersCount,
  totalDebits,
  xmlBatchesCount,
}) => {
  const { t } = useVortexI18n();
  const debitsValue = (summary?.totalDebitsYear ?? totalDebits) / 1000;

  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="CTA-01"
        title={t('Cuentas Afectables')}
        value={summary?.affectableAccounts ?? affectableAccountsCount}
        unit="cuentas"
        delta="Catálogo SAT"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="POL-02"
        title="Pólizas Cuadradas"
        value={summary?.totalVouchers ?? totalVouchersCount}
        unit="pólizas"
        delta={`${balancedVouchersCount} cuadradas`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="CAR-03"
        title={t('Cargos del Ejercicio')}
        value={`$${debitsValue.toLocaleString('es-MX', { minimumFractionDigits: 1, maximumFractionDigits: 1 })}k`}
        unit="MXN"
        delta="Vigente"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="SAT-04"
        title={t('Lotes XML SAT')}
        value={summary?.xmlBatchesGenerated ?? xmlBatchesCount}
        unit="lotes"
        delta="Anexo 24"
        deltaStatus="cryo"
      />
    </div>
  );
};
