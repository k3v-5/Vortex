import React from 'react';
import { VortexBlockShell, VortexDataTable, useVortexI18n } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import { ManueverChargeTariffDto } from '../../types/modular-engine';

interface CommercialPricingRoutesAndTariffsTabsProps {
  activeTab: string;
  manuevers: ManueverChargeTariffDto[];
}

export const CommercialPricingRoutesAndTariffsTabs: React.FC<CommercialPricingRoutesAndTariffsTabsProps> = ({
  activeTab,
  manuevers,
}) => {
  const { t } = useVortexI18n();
  if (activeTab === 'tramos_rutas') {
    return (
      <div className="space-y-6">
        <VortexBlockShell
          title={t('Matriz de Rutas y Tarifas Pactadas por Convenio')}
          subtitle={t('Detalle de tramos origen-destino, cuotas por kilómetro, horas libres de carga/descarga y costo de estadías.')}
        >
          <DynamicBrowserGrid browserKey="convenio-detalle-ruta-grid" />
        </VortexBlockShell>
      </div>
    );
  }

  if (activeTab === 'matriz_km_tarifas') {
    return (
      <div className="space-y-6">
        <VortexBlockShell
          title={t('Matriz Tarifaria Dinámica por Rango Kilométrico')}
          subtitle={t('Estructura de referencia de costo por kilómetro según rango de distancia y configuración vehicular (sencillo, full, etc).')}
        >
          <DynamicBrowserGrid browserKey="pricing-tarifa-xkm-grid" />
        </VortexBlockShell>
      </div>
    );
  }

  if (activeTab === 'tarifario_maniobras') {
    return (
      <div className="space-y-6">
        <VortexBlockShell
          title="Tarifario Oficial de Maniobras, Cargas y Estiba"
          subtitle={t('Catálogo de cuotas fijas y adicionales por tonelada para maniobras en andén, traspaleo y revisiones aduanales.')}
        >
          <VortexDataTable
            data={manuevers}
            emptyMessage="No hay cuotas de maniobras registradas."
            columns={[
              {
                key: 'manueverCode',
                header: 'Código',
                render: (m) => <span className="font-mono font-medium">{m.manueverCode}</span>,
              },
              {
                key: 'manueverName',
                header: 'Nombre de Maniobra',
                render: (m) => <span className="font-semibold">{m.manueverName}</span>,
              },
              {
                key: 'serviceType',
                header: 'Tipo de Servicio',
                render: (m) => m.serviceType,
              },
              {
                key: 'baseFee',
                header: 'Cuota Base ($)',
                align: 'right',
                render: (m) => <span className="font-bold text-[var(--vtx-semanticOkText)]">${m.baseFee.toLocaleString()}</span>,
              },
              {
                key: 'extraTonFee',
                header: 'Ton Adicional ($)',
                align: 'right',
                render: (m) => `$${m.extraTonFee}`,
              },
              {
                key: 'nightShiftSurchargePercent',
                header: 'Horario Nocturno (%)',
                align: 'center',
                render: (m) => `+${m.nightShiftSurchargePercent}%`,
              },
              {
                key: 'requiresSupervisor',
                header: 'Supervisor',
                align: 'center',
                render: (m) =>
                  m.requiresSupervisor ? (
                    <span className="text-[var(--vtx-semanticWarnText)] font-medium">{t('Requerido')}</span>
                  ) : (
                    <span className="text-[var(--vtx-textMuted)]">{t('No')}</span>
                  ),
              },
            ]}
          />
        </VortexBlockShell>
      </div>
    );
  }

  return null;
};
