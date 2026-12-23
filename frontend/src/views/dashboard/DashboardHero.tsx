import React from 'react';
import {
  Truck,
  Layers,
  Search,
  ArrowUpRight,
  Cpu,
  Wrench,
} from 'lucide-react';
import { useVortexTheme, VortexButton, useVortexI18n } from '../../components/vortex';

interface DashboardHeroProps {
  onNavigate: (view: string) => void;
}

export const DashboardHero: React.FC<DashboardHeroProps> = ({ onNavigate }) => {
  const { t } = useVortexI18n();
  const { tokens, colorMode } = useVortexTheme();

  return (
    <div
      style={{
        backgroundColor: tokens.bgSurface,
        borderColor: tokens.borderDefault,
      }}
      className="p-6 rounded-xl border shadow-sm relative overflow-hidden"
    >
      <div
        style={{
          background:
            colorMode === 'dark'
              ? `radial-gradient(circle at top right, color-mix(in srgb, ${tokens.accentPrimary} 18%, transparent), transparent 65%)`
              : `radial-gradient(circle at top right, color-mix(in srgb, ${tokens.accentPrimary} 10%, transparent), transparent 65%)`,
        }}
        className="absolute inset-0 pointer-events-none"
      />

      <div className="max-w-3xl relative z-10">
        <div
          style={{
            backgroundColor: tokens.semanticCryoBg,
            borderColor: tokens.semanticCryoBorder,
            color: tokens.semanticCryoText,
          }}
          className="inline-flex items-center gap-2 px-3 py-1 rounded-full border text-xs font-bold mb-3"
        >
          <Cpu className="w-3.5 h-3.5" />
          <span>{t('Plataforma Empresarial de Operaciones y Logística')}</span>
        </div>

        <h1
          style={{ color: tokens.textPrimary }}
          className="text-2xl lg:text-3xl font-extrabold tracking-tight"
        >
          Vortex ERP &mdash; Consola Central de Operaciones
        </h1>
        <p
          style={{ color: tokens.textSecondary }}
          className="text-sm mt-2 leading-relaxed"
        >
          Sistema integral para despacho de flota, mantenimiento en taller, facturación electrónica CFDI 4.0 con Carta Porte, liquidación financiera de viajes y gestión multi-empresa.
        </p>

        <div className="flex flex-wrap items-center gap-3 mt-5">
          <VortexButton
            tokens={tokens}
            variant="primary"
            size="md"
            icon={Truck}
            onClick={() => onNavigate('assignment-orders')}
          >
            Despacho de Flota
            <ArrowUpRight className="w-3.5 h-3.5 ml-0.5" />
          </VortexButton>

          <VortexButton
            tokens={tokens}
            variant="cryo"
            size="md"
            icon={Wrench}
            onClick={() => onNavigate('work-orders')}
          >
            Taller y Mantenimiento
          </VortexButton>

          <VortexButton
            tokens={tokens}
            variant="secondary"
            size="md"
            icon={Layers}
            onClick={() => onNavigate('browsers')}
          >
            Explorador de Navegadores
          </VortexButton>

          <VortexButton
            tokens={tokens}
            variant="secondary"
            size="md"
            icon={Search}
            onClick={() => onNavigate('lookups')}
          >
            Catálogos y Lookups
          </VortexButton>
        </div>
      </div>
    </div>
  );
};
