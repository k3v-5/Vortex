import React, { useMemo } from 'react';
import {
  VortexTabs,
  VortexInput,
  VortexSelect,
  VortexButton,
  VortexDataTable, useVortexI18n,
} from '../../components/vortex';
import {
  FileText,
  Truck,
  Building,
  XCircle,
  Zap,
  Settings,
  Search,
  RefreshCw,
  PlusCircle,
} from 'lucide-react';
import type { FreightBillingState, FreightBillingTab } from './useFreightBillingState';
import type { FreightBillingOperations } from './useFreightBillingOperations';
import {
  getInvoicesColumns,
  getPendingTripsColumns,
  getCancellationsColumns,
} from './freightBillingColumns';

interface FreightBillingTabsProps {
  state: FreightBillingState;
  ops: FreightBillingOperations;
}

export const FreightBillingTabs: React.FC<FreightBillingTabsProps> = ({ state, ops }) => {
  const { t: vt } = useVortexI18n();
  const invoicesColumns = useMemo(() => getInvoicesColumns(state, ops), [state, ops]);
  const pendingTripsColumns = useMemo(() => getPendingTripsColumns(state), [state]);
  const cancellationsColumns = useMemo(() => getCancellationsColumns(), []);

  return (
    <>
      <VortexTabs
        tabs={[
          { id: 'invoices', label: 'Mesa de Facturación & Timbrado', icon: FileText, badge: `${state.invoices.length}` },
          { id: 'mass-billing', label: 'Emisión Masiva de Viajes', icon: Truck, badge: `${state.pendingTrips.length}` },
          { id: 'addendas', label: 'Addendas Comerciales Clientes', icon: Building, badge: `${state.addendaDefs.length}` },
          { id: 'cancellations', label: 'Mesa de Cancelación SAT', icon: XCircle },
          { id: 'pac-monitor', label: 'Monitor & Auditoría PAC', icon: Zap },
          { id: 'config', label: 'Configuración Fiscal & CSD', icon: Settings },
        ]}
        activeTab={state.activeTab}
        onChange={(t) => state.setActiveTab(t as FreightBillingTab)}
      />

      <div className="mt-4">
        {state.activeTab === 'invoices' && (
          <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-4">
            <div className="flex flex-col md:flex-row justify-between items-center gap-3 pb-4 border-b border-[var(--vtx-borderDefault)]">
              <div className="flex flex-wrap items-center gap-3 w-full md:w-auto">
                <div className="w-full md:w-80">
                  <VortexInput
                    icon={Search}
                    placeholder={vt('Buscar por folio, cliente, RFC o UUID...')}
                    value={state.searchTerm}
                    onChange={(val) => state.setSearchTerm(val)}
                  />
                </div>
                <div className="w-48">
                  <VortexSelect
                    value={state.statusFilter}
                    onChange={(val) => state.setStatusFilter(val)}
                    options={[
                      { value: 'TODOS', label: 'Todos los Estatus' },
                      { value: 'Draft', label: 'Borrador' },
                      { value: 'Stamped', label: 'Timbrado' },
                      { value: 'Cancelled', label: 'Cancelado' },
                    ]}
                  />
                </div>
                <VortexButton
                  variant="secondary"
                  size="sm"
                  onClick={ops.loadData}
                  icon={RefreshCw}
                >
                  
                  {vt('Actualizar')}
                </VortexButton>
              </div>

              <div className="flex items-center gap-2">
                <VortexButton
                  variant="primary"
                  size="sm"
                  onClick={() => state.setNewInvoiceModalOpen(true)}
                  icon={PlusCircle}
                >
                  Nueva Factura Manual
                </VortexButton>
              </div>
            </div>

            <div className="mt-4">
              <VortexDataTable
                columns={invoicesColumns}
                data={state.invoices}
                emptyText="No hay facturas registradas para esta empresa y filtros."
              />
            </div>
          </div>
        )}

        {state.activeTab === 'mass-billing' && (
          <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-4">
            <div className="flex justify-between items-center pb-4 border-b border-[var(--vtx-borderDefault)]">
              <div>
                <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Viajes Entregados Listos para Facturación Masiva</h3>
                <p className="text-xs text-[var(--vtx-textMuted)]">Seleccione uno o más viajes para agruparlos en una sola factura de flete con Carta Porte 3.1</p>
              </div>

              <div className="flex items-center gap-3">
                <span className="text-xs font-bold text-[var(--vtx-textSecondary)]">
                  {state.selectedTripIds.length} viajes seleccionados
                </span>
                <VortexButton
                  variant="primary"
                  size="sm"
                  onClick={() => state.setNewInvoiceModalOpen(true)}
                  disabled={state.selectedTripIds.length === 0}
                  icon={Truck}
                >
                  Emitir Factura Consolidada
                </VortexButton>
              </div>
            </div>

            <div className="mt-4">
              <VortexDataTable
                columns={pendingTripsColumns}
                data={state.pendingTrips}
                emptyText="No hay viajes pendientes de facturar en este momento."
              />
            </div>
          </div>
        )}

        {state.activeTab === 'addendas' && (
          <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-4">
            <div className="flex justify-between items-center pb-4 border-b border-[var(--vtx-borderDefault)]">
              <div>
                <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Catálogo de Addendas Comerciales Corporativas</h3>
                <p className="text-xs text-[var(--vtx-textMuted)]">Estructuras XML obligatorias para clientes automotrices (Nissan, GM) y retail (Walmart, Soriana)</p>
              </div>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-4 mt-4">
              {state.addendaDefs.map((def) => (
                <div key={def.id} className="p-4 rounded-xl border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgElevated)]/50 shadow-sm">
                  <div className="flex justify-between items-start">
                    <div>
                      <span className="text-xs font-bold text-[var(--vtx-semanticCryoText)] bg-[var(--vtx-semanticCryoBg)] px-2 py-0.5 rounded uppercase">
                        {def.addendaType}
                      </span>
                      <h4 className="text-sm font-black text-[var(--vtx-textPrimary)] mt-2">{def.customerName}</h4>
                      <p className="text-xs text-[var(--vtx-textMuted)] mt-0.5">Código Proveedor: <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{def.vendorCode}</span></p>
                    </div>
                    <span className="text-xs font-bold px-2 py-0.5 rounded bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
                      {def.isActive ? 'ACTIVA' : 'INACTIVA'}
                    </span>
                  </div>

                  <div className="mt-3 pt-3 border-t border-[var(--vtx-borderDefault)] grid grid-cols-2 gap-2 text-xs">
                    <div>
                      <span className="text-[var(--vtx-textMuted)] block text-[10px] uppercase font-bold">GLN Cliente</span>
                      <span className="font-mono text-[var(--vtx-textSecondary)]">{def.customerGln || 'N/A'}</span>
                    </div>
                    <div>
                      <span className="text-[var(--vtx-textMuted)] block text-[10px] uppercase font-bold">CEDIS Tienda Default</span>
                      <span className="font-mono text-[var(--vtx-textSecondary)]">{def.storeCedisCode || 'N/A'}</span>
                    </div>
                  </div>

                  <div className="mt-3 text-xs bg-[var(--vtx-bgSurface)] p-2.5 rounded border border-[var(--vtx-borderDefault)]">
                    <span className="text-[10px] font-bold text-[var(--vtx-textMuted)] uppercase block mb-1">Plantilla de Estructura XML</span>
                    <pre className="font-mono text-[11px] text-[var(--vtx-textSecondary)] overflow-x-auto whitespace-pre-wrap">
                      {def.xmlSchemaTemplate}
                    </pre>
                  </div>
                </div>
              ))}
            </div>
          </div>
        )}

        {state.activeTab === 'cancellations' && (
          <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-4">
            <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)] mb-1">Mesa de Cancelación SAT y Gobernanza Fiscal</h3>
            <p className="text-xs text-[var(--vtx-textMuted)] mb-4">
              Administración de solicitudes de cancelación con motivos SAT oficiales (01 con sustitución, 02 sin relación, 03 no operación, 04 global).
            </p>

            <div className="mt-4">
              <VortexDataTable
                columns={cancellationsColumns}
                data={state.invoices.filter((i) => i.status === 'Cancelled')}
                emptyText="No hay facturas canceladas en el período seleccionado."
              />
            </div>
          </div>
        )}

        {state.activeTab === 'pac-monitor' && (
          <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-4">
            <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)] mb-1">Monitor de Conectividad PAC & Failover de Contingencia</h3>
            <p className="text-xs text-[var(--vtx-textMuted)] mb-4">
              Trazabilidad en tiempo real de timbrados, latencia y switch de PAC secundario ante caídas o timeouts.
            </p>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div className="p-4 rounded-xl border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgElevated)]/50">
                <span className="text-xs font-bold text-[var(--vtx-textMuted)] uppercase">PAC Primario Configurado</span>
                <div className="flex justify-between items-center mt-2">
                  <h4 className="text-lg font-black text-[var(--vtx-textPrimary)]">{state.config?.primaryPacProvider || 'Edicom'}</h4>
                  <span className="px-2 py-0.5 text-xs font-bold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] rounded">EN LÍNEA</span>
                </div>
                <p className="text-xs font-mono text-[var(--vtx-textSecondary)] mt-1">{state.config?.primaryPacUrl}</p>
                <div className="mt-3 text-xs text-[var(--vtx-textMuted)] flex justify-between">
                  <span>Latencia actual: <strong className="text-[var(--vtx-textPrimary)] font-mono">820 ms</strong></span>
                  <span>Disponibilidad: <strong className="text-[var(--vtx-semanticOkText)]">99.98%</strong></span>
                </div>
              </div>

              <div className="p-4 rounded-xl border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgElevated)]/50">
                <span className="text-xs font-bold text-[var(--vtx-textMuted)] uppercase">PAC Secundario (Contingencia / Failover)</span>
                <div className="flex justify-between items-center mt-2">
                  <h4 className="text-lg font-black text-[var(--vtx-textPrimary)]">{state.config?.secondaryPacProvider || 'Diverza'}</h4>
                  <span className="px-2 py-0.5 text-xs font-bold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] rounded">STANDBY</span>
                </div>
                <p className="text-xs font-mono text-[var(--vtx-textSecondary)] mt-1">{state.config?.secondaryPacUrl}</p>
                <div className="mt-3 text-xs text-[var(--vtx-textMuted)] flex justify-between">
                  <span>Failover automático: <strong className="text-[var(--vtx-textPrimary)]">{state.config?.enableAutomaticFailover ? 'Habilitado' : 'Deshabilitado'}</strong></span>
                  <span>Tolerancia: <strong className="text-[var(--vtx-textPrimary)] font-mono">{state.config?.pacTimeoutSeconds || 5}s</strong></span>
                </div>
              </div>
            </div>
          </div>
        )}

        {state.activeTab === 'config' && state.config && (
          <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-4">
            <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)] mb-1">Parámetros Fiscales y Certificados Digitales (CSD)</h3>
            <p className="text-xs text-[var(--vtx-textMuted)] mb-4">
              Configuración de series, folio inicial, certificados de sello digital y políticas de control SAT.
            </p>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div className="space-y-3">
                <VortexInput
                  label="Serie por Defecto"
                  value={state.config.defaultSeries}
                  onChange={(val) => state.setConfig({ ...state.config!, defaultSeries: val })}
                />

                <VortexInput
                  label="Siguiente Folio Consecutivo"
                  type="number"
                  value={state.config.nextFolio}
                  disabled
                />

                <VortexInput
                  label="Número de Certificado CSD"
                  value={state.config.certificateNumber}
                  disabled
                />
              </div>

              <div className="space-y-3">
                <VortexSelect
                  label="Método de Pago SAT Predeterminado"
                  value={state.config.defaultPaymentMethod}
                  onChange={(val) => state.setConfig({ ...state.config!, defaultPaymentMethod: val })}
                  options={[
                    { value: 'PPD', label: 'PPD - Pago en Parcialidades o Diferido' },
                    { value: 'PUE', label: 'PUE - Pago en una Sola Exhibición' },
                  ]}
                />

                <VortexSelect
                  label="Forma de Pago SAT Predeterminada"
                  value={state.config.defaultPaymentForm}
                  onChange={(val) => state.setConfig({ ...state.config!, defaultPaymentForm: val })}
                  options={[
                    { value: '99', label: '99 - Por Definir' },
                    { value: '03', label: '03 - Transferencia Electrónica de Fondos' },
                  ]}
                />

                <div className="pt-2">
                  <VortexButton
                    variant="primary"
                    size="sm"
                    onClick={ops.handleSaveConfig}
                    loading={state.loading}
                  >
                    Guardar Configuración Fiscal
                  </VortexButton>
                </div>
              </div>
            </div>
          </div>
        )}
      </div>
    </>
  );
};
