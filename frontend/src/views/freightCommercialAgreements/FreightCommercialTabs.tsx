import React from 'react';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';

interface FreightCommercialTabsProps {
  activeTab: string;
  selectedCompanyId: number;
  gridRefreshKey: number;
}

export const FreightCommercialTabs: React.FC<FreightCommercialTabsProps> = ({
  activeTab,
  selectedCompanyId,
  gridRefreshKey,
}) => {
  return (
    <>
      {activeTab === 'convenios' && (
        <div className="space-y-4">
          <DynamicBrowserGrid
            browserKey="convenios-venta-grid"
            companyId={selectedCompanyId}
            key={`convenios-${gridRefreshKey}`}
          />
        </div>
      )}

      {activeTab === 'productos_folios' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between pb-2 border-b border-[var(--vtx-borderDefault)]">
            <div>
              <h3 className="text-sm font-semibold text-[var(--vtx-textPrimary)]">
                Productos, Mercancías y Desglose Tarifario
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Consulte el catálogo de cargas autorizadas bajo convenio con sus respectivas especificaciones de temperatura y tarifas unitarias.
              </p>
            </div>
          </div>
          <DynamicBrowserGrid
            browserKey="convenio-productos-grid"
            companyId={selectedCompanyId}
            key={`productos-${gridRefreshKey}`}
          />
        </div>
      )}

      {activeTab === 'depositos' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between pb-2 border-b border-[var(--vtx-borderDefault)]">
            <div>
              <h3 className="text-sm font-semibold text-[var(--vtx-textPrimary)]">
                Depósitos de Clientes en Garantía y Anticipos
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Registro de saldos a favor recibidos en cuentas bancarias para respaldo de viajes y aseguramiento de crédito.
              </p>
            </div>
          </div>
          <DynamicBrowserGrid
            browserKey="depositos-clientes-grid"
            companyId={selectedCompanyId}
            key={`depositos-${gridRefreshKey}`}
          />
        </div>
      )}

      {activeTab === 'devoluciones' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between pb-2 border-b border-[var(--vtx-borderDefault)]">
            <div>
              <h3 className="text-sm font-semibold text-[var(--vtx-textPrimary)]">
                Devoluciones de Depósitos en Garantía
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Trazabilidad de reembolsos a cuentas CLABE del cliente por terminación de contrato o cancelación de operaciones.
              </p>
            </div>
          </div>
          <DynamicBrowserGrid
            browserKey="devoluciones-depositos-grid"
            companyId={selectedCompanyId}
            key={`devoluciones-${gridRefreshKey}`}
          />
        </div>
      )}

      {activeTab === 'notas_credito' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between pb-2 border-b border-[var(--vtx-borderDefault)]">
            <div>
              <h3 className="text-sm font-semibold text-[var(--vtx-textPrimary)]">
                Notas de Crédito y Bonificaciones Comerciales
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Emisión y control de notas de crédito aplicables a saldos de fletes con cálculo de impuestos y doble autorización.
              </p>
            </div>
          </div>
          <DynamicBrowserGrid
            browserKey="notas-credito-comerciales-grid"
            companyId={selectedCompanyId}
            key={`notas-${gridRefreshKey}`}
          />
        </div>
      )}

      {activeTab === 'aplicaciones_pago' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between pb-2 border-b border-[var(--vtx-borderDefault)]">
            <div>
              <h3 className="text-sm font-semibold text-[var(--vtx-textPrimary)]">
                Mesa de Aplicaciones de Pago a Facturas
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Historial de amortizaciones de depósitos y compensaciones de notas de crédito contra saldos insolutos de facturas.
              </p>
            </div>
          </div>
          <DynamicBrowserGrid
            browserKey="aplicaciones-pago-facturas-grid"
            companyId={selectedCompanyId}
            key={`aplicaciones-${gridRefreshKey}`}
          />
        </div>
      )}
    </>
  );
};
