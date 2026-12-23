import React from 'react';
import { VortexBlockShell, useVortexI18n } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';

export const DistributionNetworkBrowsersTab: React.FC = () => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-6">
      <VortexBlockShell
        title={t('Mapeo Geográfico de Distribuidores')}
        subtitle={t('Explorador dinámico conectado a la red cartográfica y terminales')}
      >
        <DynamicBrowserGrid browserKey="BRW_MAPA_DISTRIBUIDORES" />
      </VortexBlockShell>

      <VortexBlockShell
        title={t('Localidades y Tramos Troncales')}
        subtitle={t('Configuración de cobertura territorial y corredores logísticos')}
      >
        <DynamicBrowserGrid browserKey="BRW_MAPA_LOCALIDADES" />
      </VortexBlockShell>
    </div>
  );
};
