import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell,
  VortexStatusBadge,
  VortexDataTable, useVortexI18n,
} from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import type { WeighingScaleTicketDto, MaterialCollectionOrderDto } from '../../types/modular-engine';

interface IndustrialMachineryTabScaleAndCollectionsProps {
  activeTab: 'ventas_bascula' | 'pedidos_recoleccion';
  selectedCompanyId: number;
  recentTickets: WeighingScaleTicketDto[];
  pendingCollections: MaterialCollectionOrderDto[];
  onOpenNewTicket: () => void;
  onOpenNewCollection: () => void;
}

export const IndustrialMachineryTabScaleAndCollections: React.FC<IndustrialMachineryTabScaleAndCollectionsProps> = ({
  activeTab,
  selectedCompanyId,
  recentTickets,
  pendingCollections,
  onOpenNewTicket,
  onOpenNewCollection,
}) => {
  const { t: vt } = useVortexI18n();
  return (
    <>
      {activeTab === 'ventas_bascula' && (
        <div className="space-y-6">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">Tickets de Pesaje Fiscal y Venta a Granel</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">Control de peso tara, peso bruto, peso neto y cálculo de importes.</p>
            </div>
            <VortexButton variant="cryo" onClick={onOpenNewTicket} icon={Plus}>
              Capturar Pesaje
            </VortexButton>
          </div>

          <VortexBlockShell title="Últimos Pesajes Registrados en Báscula">
            <VortexDataTable
              data={recentTickets}
              emptyMessage="No hay tickets de pesaje registrados recientemente."
              columns={[
                {
                  key: 'ticketFolio',
                  header: 'Folio',
                  render: (t) => <span className="font-mono font-medium text-[var(--vtx-semanticCryoText)]">{t.ticketFolio}</span>,
                },
                {
                  key: 'plates',
                  header: 'Placas / Operador',
                  render: (t) => (
                    <div>
                      <div className="font-semibold text-[var(--vtx-textPrimary)]">{t.vehiclePlates}</div>
                      <div className="text-xs text-[var(--vtx-textMuted)]">{t.driverName}</div>
                    </div>
                  ),
                },
                {
                  key: 'client',
                  header: 'Cliente',
                  render: (t) => <span className="text-[var(--vtx-textPrimary)]">{t.clientBusinessName || 'Venta de Contado'}</span>,
                },
                {
                  key: 'product',
                  header: 'Producto',
                  render: (t) => <span className="text-[var(--vtx-textSecondary)]">{t.productName}</span>,
                },
                {
                  key: 'grossWeightKg',
                  header: 'Peso Bruto',
                  align: 'right',
                  render: (t) => <span className="text-[var(--vtx-textMuted)]">{t.grossWeightKg.toLocaleString()} kg</span>,
                },
                {
                  key: 'tareWeightKg',
                  header: 'Tara',
                  align: 'right',
                  render: (t) => <span className="text-[var(--vtx-textMuted)]">{t.tareWeightKg.toLocaleString()} kg</span>,
                },
                {
                  key: 'netWeightKg',
                  header: 'Neto',
                  align: 'right',
                  render: (t) => <span className="font-semibold text-[var(--vtx-semanticOkText)]">{t.netWeightKg.toLocaleString()} kg</span>,
                },
                {
                  key: 'totalAmount',
                  header: 'Total',
                  align: 'right',
                  render: (t) => <span className="font-bold text-[var(--vtx-textPrimary)]">${t.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
                },
                {
                  key: 'status',
                  header: 'Estatus',
                  align: 'center',
                  render: (t) => (
                    <VortexStatusBadge
                      status={t.status === 'COMPLETO' ? 'ON_TIME' : 'SLA_WARN'}
                      labelOverride={t.status}
                    />
                  ),
                },
              ]}
            />
          </VortexBlockShell>

          <VortexBlockShell title={vt('Navegador Universal de Báscula')}>
            <DynamicBrowserGrid browserKey="registro-venta-bascula-grid" companyId={selectedCompanyId} />
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'pedidos_recoleccion' && (
        <div className="space-y-6">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">Programación de Recolecciones de Residuos</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">Rutas, órdenes y control de carga de materiales reciclables o desechos industriales.</p>
            </div>
            <VortexButton variant="cryo" onClick={onOpenNewCollection} icon={Plus}>
              Nueva Orden de Recolección
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {pendingCollections.map((c) => (
              <div key={c.id} className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-lg p-4 space-y-3">
                <div className="flex items-center justify-between">
                  <span className="font-mono text-[var(--vtx-semanticCryoText)] font-bold text-sm">{c.collectionFolio}</span>
                  <VortexStatusBadge
                    status={c.status === 'PROGRAMADA' ? 'ON_TIME' : (c.status === 'EN_RUTA' ? 'SLA_WARN' : 'SETTLED_EPOD')}
                    labelOverride={c.status}
                  />
                </div>
                <div>
                  <h3 className="text-sm font-semibold text-[var(--vtx-textPrimary)]">{c.clientName}</h3>
                  <p className="text-xs text-[var(--vtx-textMuted)] line-clamp-2 mt-1">{c.collectionAddress}</p>
                </div>
                <div className="grid grid-cols-2 gap-2 text-xs border-t border-[var(--vtx-borderStrong)] pt-2">
                  <div>
                    <span className="text-[var(--vtx-textMuted)]">Fecha:</span>
                    <span className="text-[var(--vtx-textSecondary)] ml-1 font-medium">{c.scheduledDate.split('T')[0]}</span>
                  </div>
                  <div className="text-right">
                    <span className="text-[var(--vtx-textMuted)]">Peso Est.:</span>
                    <span className="text-[var(--vtx-semanticOkText)] ml-1 font-semibold">{c.estimatedWeightKg.toLocaleString()} kg</span>
                  </div>
                </div>
              </div>
            ))}
          </div>

          <VortexBlockShell title={vt('Grilla Tabular de Recolecciones')}>
            <DynamicBrowserGrid browserKey="recolecciones-pedido-grid" companyId={selectedCompanyId} />
          </VortexBlockShell>
        </div>
      )}
    </>
  );
};
