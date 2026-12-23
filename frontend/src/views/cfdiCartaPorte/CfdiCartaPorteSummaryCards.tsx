import React from 'react';
import type { VortexThemeTokens } from '../../components/vortex';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';

interface SummaryCardsProps {
  tokens: VortexThemeTokens;
  totalStamped: number;
  totalAmountBilled: number;
  totalInstructions: number;
  totalDamages: number;
}

export const CfdiCartaPorteSummaryCards: React.FC<SummaryCardsProps> = ({
  tokens,
  totalStamped,
  totalAmountBilled,
  totalInstructions,
  totalDamages,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="KPI-CP-STAMPED"
        tokens={tokens}
        title={t('Documentos Timbrados')}
        value={totalStamped.toString()}
        unit="CFDI SAT"
        delta="Validados PAC"
        deltaStatus="ok"
        spark={[30, 45, 60, 75, 85, 95]}
      />

      <VortexKpiCard
        code="KPI-CP-REVENUE"
        tokens={tokens}
        title={t('Facturación Carta Porte')}
        value={`$${(totalAmountBilled / 1000).toFixed(1)}k`}
        unit="MXN Total"
        delta="Ingreso e impuestos"
        deltaStatus="ok"
        spark={[50, 65, 78, 85, 92, 100]}
      />

      <VortexKpiCard
        code="KPI-CP-INSTR"
        tokens={tokens}
        title={t('Cartas de Instrucciones')}
        value={totalInstructions.toString()}
        unit="Directivas"
        delta="Rutas autorizadas"
        deltaStatus="cryo"
        spark={[20, 35, 45, 60, 70, 80]}
      />

      <VortexKpiCard
        code="KPI-CP-DAMAGES"
        tokens={tokens}
        title="Siniestros en Tránsito"
        value={totalDamages.toString()}
        unit="Registros"
        delta="Pólizas asignadas"
        deltaStatus={totalDamages > 0 ? 'warn' : 'ok'}
        spark={[10, 15, 20, 25, 30, 25]}
      />
    </div>
  );
};
