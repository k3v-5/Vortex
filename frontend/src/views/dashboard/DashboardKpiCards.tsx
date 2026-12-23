import React from 'react';
import { useVortexTheme, VortexKpiCard, useVortexI18n } from '../../components/vortex';

export const DashboardKpiCards: React.FC = () => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="KPI-ORDERS"
        tokens={tokens}
        title="Viajes Activos"
        value="148"
        unit="Viajes"
        delta="En tránsito y patios"
        deltaStatus="ok"
        spark={[45, 60, 75, 85, 95, 100]}
      />

      <VortexKpiCard
        code="KPI-FLEET"
        tokens={tokens}
        title={t('Disponibilidad de Flota')}
        value="96.4%"
        unit="Operatividad"
        delta="128 unidades activas"
        deltaStatus="ok"
        spark={[40, 55, 70, 82, 92, 100]}
      />

      <VortexKpiCard
        code="KPI-ONTIME"
        tokens={tokens}
        title={t('Entregas a Tiempo')}
        value="98.2%"
        unit="Tasa SLA"
        delta="+1.4% vs mes anterior"
        deltaStatus="cryo"
        spark={[85, 88, 91, 94, 96, 98]}
      />

      <VortexKpiCard
        code="KPI-REVENUE"
        tokens={tokens}
        title={t('Facturación Mensual')}
        value="2.4M"
        unit="MXN"
        delta="CFDI 4.0 Timbrado"
        deltaStatus="ok"
        spark={[80, 85, 90, 95, 98, 100]}
      />
    </div>
  );
};
