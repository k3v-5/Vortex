import React from 'react';
import { VortexDataTable } from '../../components/vortex';
import { BillingFrequencyRuleDto } from '../../types/modular-engine';
import { getBillingRulesColumns } from './collectionsAndAgingColumns';

interface CollectionsAndAgingAddendasAndRulesTabsProps {
  tokens: any;
  activeTab: 'addendas' | 'billingRules';
  billingRules: BillingFrequencyRuleDto[];
}

export const CollectionsAndAgingAddendasAndRulesTabs: React.FC<
  CollectionsAndAgingAddendasAndRulesTabsProps
> = ({ tokens, activeTab, billingRules }) => {
  const columns = getBillingRulesColumns(tokens);

  if (activeTab === 'addendas') {
    return (
      <div
        className="p-6 rounded-2xl space-y-4"
        style={{
          background: tokens.bgElevated,
          border: `1px solid ${tokens.borderDefault}`,
        }}
      >
        <div style={{ borderBottom: `1px solid ${tokens.borderDefault}`, paddingBottom: '1rem' }}>
          <h3 className="text-base font-black" style={{ color: tokens.textPrimary }}>
            Addendas Comerciales Retail Masivas (Walmart, Liverpool, Soriana, FEMSA)
          </h3>
          <p className="text-xs mt-1" style={{ color: tokens.textMuted }}>
            Especificaciones dinámicas y layouts comerciales de retail autorizados.
          </p>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
          <div
            className="p-4 rounded-xl"
            style={{ background: tokens.bgSurface, border: `1px solid ${tokens.borderDefault}` }}
          >
            <h4 className="font-bold text-sm" style={{ color: tokens.textPrimary }}>Walmart México</h4>
            <p className="text-xs mt-1" style={{ color: tokens.textMuted }}>
              Requiere GLN Emisor/Receptor, OC y Cita Cedis obligatoria.
            </p>
          </div>
          <div
            className="p-4 rounded-xl"
            style={{ background: tokens.bgSurface, border: `1px solid ${tokens.borderDefault}` }}
          >
            <h4 className="font-bold text-sm" style={{ color: tokens.textPrimary }}>Liverpool</h4>
            <p className="text-xs mt-1" style={{ color: tokens.textMuted }}>
              Requiere Número de Departamento y Clave de Proveedor Liverpool.
            </p>
          </div>
          <div
            className="p-4 rounded-xl"
            style={{ background: tokens.bgSurface, border: `1px solid ${tokens.borderDefault}` }}
          >
            <h4 className="font-bold text-sm" style={{ color: tokens.textPrimary }}>Soriana Híper</h4>
            <p className="text-xs mt-1" style={{ color: tokens.textMuted }}>
              Requiere Código de Tienda, Folio de Pedido y Remisión Sellada.
            </p>
          </div>
          <div
            className="p-4 rounded-xl"
            style={{ background: tokens.bgSurface, border: `1px solid ${tokens.borderDefault}` }}
          >
            <h4 className="font-bold text-sm" style={{ color: tokens.textPrimary }}>Coca-Cola FEMSA</h4>
            <p className="text-xs mt-1" style={{ color: tokens.textMuted }}>
              Requiere Número de Contrato Maestro y Código de Planta Embotelladora.
            </p>
          </div>
        </div>
      </div>
    );
  }

  if (activeTab === 'billingRules') {
    return (
      <div
        className="p-6 rounded-2xl space-y-4"
        style={{
          background: tokens.bgElevated,
          border: `1px solid ${tokens.borderDefault}`,
        }}
      >
        <div>
          <h3 className="text-base font-black" style={{ color: tokens.textPrimary }}>
            Reglas de Frecuencia de Facturación Consolidada por Cliente
          </h3>
          <p className="text-xs mt-1" style={{ color: tokens.textMuted }}>
            Configuración automática para consolidar múltiples remisiones y viajes en facturas periódicas.
          </p>
        </div>

        <VortexDataTable
          columns={columns}
          data={billingRules}
          emptyMessage="No hay reglas de consolidación registradas."
        />
      </div>
    );
  }

  return null;
};
