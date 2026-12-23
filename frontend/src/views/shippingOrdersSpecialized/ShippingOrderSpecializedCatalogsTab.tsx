import React from 'react';
import {
  VortexBlockShell,
  VortexButton,
  useVortexTheme,
 useVortexI18n, } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import { LookupPicker } from '../../components/modular/LookupPicker';
import { specializedCatalogBrowsers } from './shippingOrderSpecializedConstants';

export interface ShippingOrderSpecializedCatalogsTabProps {
  activeBrowserKey: string;
  onSelectBrowserKey: (key: string) => void;
}

export const ShippingOrderSpecializedCatalogsTab: React.FC<ShippingOrderSpecializedCatalogsTabProps> = ({
  activeBrowserKey,
  onSelectBrowserKey,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 24 }}>
      <VortexBlockShell
        title={t('Explorador Universal de Catálogos y Navegadores Tabulares')}
        subtitle={t('Consultas directas a los motores genéricos de datos para auditoría y selección operativa de pedidos')}
      >
        <div style={{ display: 'flex', flexWrap: 'wrap', gap: 12, marginBottom: 16 }}>
          {specializedCatalogBrowsers.map((b) => (
            <VortexButton
              key={b.key}
              variant={activeBrowserKey === b.key ? 'primary' : 'secondary'}
              size="sm"
              onClick={() => onSelectBrowserKey(b.key)}
            >
              {b.label}
            </VortexButton>
          ))}
        </div>

        <div style={{ marginTop: 8 }}>
          <DynamicBrowserGrid browserKey={activeBrowserKey} />
        </div>
      </VortexBlockShell>

      <VortexBlockShell
        title="Selectores Emergentes de Referencia (Lookups)"
        subtitle={t('Comprobación interactiva de los selectores modulares registrados')}
      >
        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(300px, 1fr))', gap: 16 }}>
          <div>
            <label style={{ display: 'block', fontSize: 13, fontWeight: 600, color: tokens.textSecondary, marginBottom: 6 }}>
              Selector de Importes de Pedido
            </label>
            <LookupPicker lookupKey="pick-importes-pedido" onSelect={() => {}} />
          </div>
          <div>
            <label style={{ display: 'block', fontSize: 13, fontWeight: 600, color: tokens.textSecondary, marginBottom: 6 }}>
              Selector de Carga COFEPRIS
            </label>
            <LookupPicker lookupKey="pick-orden-pedido-carga-sector-cofepris" onSelect={() => {}} />
          </div>
          <div>
            <label style={{ display: 'block', fontSize: 13, fontWeight: 600, color: tokens.textSecondary, marginBottom: 6 }}>
              Selector de Mercancía Internacional
            </label>
            <LookupPicker lookupKey="pick-orden-pedido-mercancia-internacional" onSelect={() => {}} />
          </div>
          <div>
            <label style={{ display: 'block', fontSize: 13, fontWeight: 600, color: tokens.textSecondary, marginBottom: 6 }}>
              Selector de Pipas Especializadas
            </label>
            <LookupPicker lookupKey="pick-pipas-pedido-especializado" onSelect={() => {}} />
          </div>
        </div>
      </VortexBlockShell>
    </div>
  );
};
