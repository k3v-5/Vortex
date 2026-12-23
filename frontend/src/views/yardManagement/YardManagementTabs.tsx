import React from 'react';
import {
  Warehouse,
  Truck,
  ArrowRightLeft,
  FileText,
  ShieldCheck,
  LogIn,
  MapPin,
  ClipboardList,
  Plus,
} from 'lucide-react';
import { YardManagementState } from './useYardManagementState';
import { ColumnHandlers } from './yardManagementColumns';
import {
  VortexButton,
  VortexBlockShell,
  VortexStatusBadge,
  VortexTabs,
  VortexEnterpriseDataGrid,
  VortexDataGridColumn,
  VortexSpinner,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import {
  YardTerminalDto,
  YardParkingBaySlotDto,
  YardVehicleStayRecordDto,
  YardInternalMoveOrderDto,
  YardManeuverVoucherDto,
} from '../../types/modular-engine';

interface YardManagementTabsProps {
  state: YardManagementState;
  columnHandlers: ColumnHandlers;
  terminalColumns: VortexDataGridColumn<YardTerminalDto>[];
  bayColumns: VortexDataGridColumn<YardParkingBaySlotDto>[];
  stayColumns: VortexDataGridColumn<YardVehicleStayRecordDto>[];
  moveColumns: VortexDataGridColumn<YardInternalMoveOrderDto>[];
  voucherColumns: VortexDataGridColumn<YardManeuverVoucherDto>[];
}

export const YardManagementTabs: React.FC<YardManagementTabsProps> = ({
  state,
  columnHandlers,
  terminalColumns,
  bayColumns,
  stayColumns,
  moveColumns,
  voucherColumns,
}) => {
  const { t } = useVortexI18n();
  const {
    activeTab,
    setActiveTab,
    terminals,
    baySlots,
    vehicleStays,
    moveOrders,
    vouchers,
    reconciliations,
    isLoadingData,
    activeBrowserKey,
    setActiveBrowserKey,
    setIsTerminalModalOpen,
    setIsEntryModalOpen,
    setIsMoveModalOpen,
    setMoveForm,
    setIsVoucherModalOpen,
    setErrorMessage,
  } = state;

  return (
    <VortexBlockShell businessRulesKey="fleet" blockId="blk-yms-main" title={t('Centro Operativo de Patios (YMS) y Maniobras')}>
      <div className="p-4 border-b border-[var(--vtx-borderDefault)]">
        <VortexTabs
          activeTab={activeTab}
          onChange={(tab) => {
            setActiveTab(tab);
            setActiveBrowserKey(null);
          }}
          tabs={[
            { id: 'terminals', label: 'Terminales de Patio', icon: Warehouse },
            { id: 'bays', label: 'Bahías y Cajones', icon: MapPin },
            { id: 'stays', label: 'Estancias y Accesos', icon: Truck },
            { id: 'moves', label: 'Movimientos Internos', icon: ArrowRightLeft },
            { id: 'maneuvers', label: 'Vales y Conciliación SAT', icon: FileText },
            { id: 'browsers', label: 'Reportes y Browsers', icon: ClipboardList },
          ]}
        />
      </div>

      {activeTab === 'terminals' && (
        <div className="p-6 space-y-4">
          <div className="flex justify-between items-center">
            <h2 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
              Catálogo de Patios y Terminales Logísticas
            </h2>
            <VortexButton
              variant="cryo"
              size="sm"
              onClick={() => setIsTerminalModalOpen(true)}
            >
              <Plus className="w-4 h-4 mr-1.5" />
              Nueva Terminal
            </VortexButton>
          </div>

          {isLoadingData ? (
            <div className="py-12 flex justify-center"><VortexSpinner /></div>
          ) : (
            <VortexEnterpriseDataGrid
              data={terminals}
              columns={terminalColumns}
              rowKey="id"
            />
          )}
        </div>
      )}

      {activeTab === 'bays' && (
        <div className="p-6 space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
                Matriz de Bahías y Cajones de Estacionamiento
              </h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Monitoreo en tiempo real de disponibilidad, tomas eléctricas Reefer 440V y asignación
              </p>
            </div>
          </div>

          {isLoadingData ? (
            <div className="py-12 flex justify-center"><VortexSpinner /></div>
          ) : (
            <VortexEnterpriseDataGrid
              data={baySlots}
              columns={bayColumns}
              rowKey="id"
            />
          )}
        </div>
      )}

      {activeTab === 'stays' && (
        <div className="p-6 space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
                Bitácora de Estancias, Sellos Seguridad y Salidas de Patio
              </h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Registro de ingreso con odómetro y combustible, control de estadías y pases de salida
              </p>
            </div>
            <VortexButton
              variant="cryo"
              size="sm"
              onClick={() => setIsEntryModalOpen(true)}
            >
              <LogIn className="w-4 h-4 mr-1.5" />
              Registrar Entrada
            </VortexButton>
          </div>

          {isLoadingData ? (
            <div className="py-12 flex justify-center"><VortexSpinner /></div>
          ) : (
            <VortexEnterpriseDataGrid
              data={vehicleStays}
              columns={stayColumns}
              rowKey="id"
            />
          )}
        </div>
      )}

      {activeTab === 'moves' && (
        <div className="p-6 space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
                Órdenes de Reubicación y Movimiento Interno
              </h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Asignación a choferes/maniobristas de patio entre andenes de carga, descarga y guarda
              </p>
            </div>
            <VortexButton
              variant="cryo"
              size="sm"
              onClick={() => {
                if (vehicleStays.length === 0) {
                  setErrorMessage('No hay estancias activas para mover.');
                  return;
                }
                setMoveForm({
                  stayRecordId: vehicleStays[0]?.id || 0,
                  targetSlotNumber: '',
                  yardDriverEmployeeName: columnHandlers.userName || '',
                  moveReason: '',
                  priority: 'NORMAL',
                  remarks: '',
                });
                setIsMoveModalOpen(true);
              }}
            >
              <Plus className="w-4 h-4 mr-1.5" />
              Solicitar Movimiento
            </VortexButton>
          </div>

          {isLoadingData ? (
            <div className="py-12 flex justify-center"><VortexSpinner /></div>
          ) : (
            <VortexEnterpriseDataGrid
              data={moveOrders}
              columns={moveColumns}
              rowKey="id"
            />
          )}
        </div>
      )}

      {activeTab === 'maneuvers' && (
        <div className="p-6 space-y-6">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
                Vales de Maniobra de Carga/Descarga y Conciliación Fiscal
              </h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Generación de vales con firma de Autorización y conciliación estricta contra UUID del SAT
              </p>
            </div>
            <VortexButton
              variant="cryo"
              size="sm"
              onClick={() => setIsVoucherModalOpen(true)}
            >
              <Plus className="w-4 h-4 mr-1.5" />
              Emitir Vale de Maniobra
            </VortexButton>
          </div>

          {isLoadingData ? (
            <div className="py-12 flex justify-center"><VortexSpinner /></div>
          ) : (
            <VortexEnterpriseDataGrid
              data={vouchers}
              columns={voucherColumns}
              rowKey="id"
            />
          )}

          {reconciliations.length > 0 && (
            <div className="mt-6 pt-6 border-t border-[var(--vtx-borderDefault)]">
              <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)] mb-3 flex items-center space-x-2">
                <ShieldCheck className="w-4 h-4 text-[var(--vtx-semanticOkText)]" />
                <span>Historial de Conciliaciones con Facturas SAT (Tolerancia Cero)</span>
              </h3>
              <VortexDataTable
                data={reconciliations}
                columns={[
                  {
                    key: 'voucherFolio',
                    header: 'Vale',
                    render: (r) => <span className="font-bold">{r.voucherFolio}</span>,
                  },
                  {
                    key: 'vendorTaxIdRfc',
                    header: 'RFC Proveedor',
                    render: (r) => r.vendorTaxIdRfc,
                  },
                  {
                    key: 'invoiceUuid',
                    header: 'UUID SAT',
                    render: (r) => <span className="font-mono">{r.invoiceUuid}</span>,
                  },
                  {
                    key: 'invoicedAmount',
                    header: 'Importe Facturado',
                    align: 'right',
                    render: (r) => <span className="font-semibold">${r.invoicedAmount.toFixed(2)}</span>,
                  },
                  {
                    key: 'varianceAmount',
                    header: 'Diferencia',
                    align: 'right',
                    render: (r) => <span className="text-[var(--vtx-semanticOkText)] font-semibold">${r.varianceAmount.toFixed(2)}</span>,
                  },
                  {
                    key: 'status',
                    header: 'Estatus',
                    align: 'center',
                    render: (r) => <VortexStatusBadge status="APPROVED" labelOverride={r.reconciliationStatus} />,
                  },
                  {
                    key: 'digitalToken',
                    header: 'Token Firma Digital',
                    render: (r) => <span className="font-mono text-[10px] text-[var(--vtx-textMuted)] truncate max-w-[140px] block">{r.digitalToken}</span>,
                  },
                ]}
              />
            </div>
          )}
        </div>
      )}

      {activeTab === 'browsers' && (
        <div className="p-6 space-y-6">
          <div>
            <h2 className="text-base font-semibold text-[var(--vtx-textPrimary)] mb-1">
              Browsers Dinámicos y Reportes de Patio
            </h2>
            <p className="text-xs text-[var(--vtx-textMuted)]">
              Consultas operativas, inventario y movimientos de patio en tiempo real.
            </p>
          </div>

          <div className="grid grid-cols-2 md:grid-cols-4 gap-3">
            {[
              { key: 'brw-default-patios', title: 'Directorio de Patios', desc: 'Catálogo y ubicación de patios' },
              { key: 'brw-servicios-patios', title: 'Servicios de Patio', desc: 'Servicios operativos y maniobras' },
              { key: 'brw-reporte-patios', title: 'Ocupación y Estancias', desc: 'Control de tiempos y estadías' },
              { key: 'brw-reporte-general-patio-inventario', title: 'Inventario General', desc: 'Stock físico de remolques y cajas' },
              { key: 'brw-salidas-patio', title: 'Salidas de Patio', desc: 'Registro de despacho y salida' },
              { key: 'brw-reporte-movimientos-patios', title: 'Reporte de Movimientos', desc: 'Histórico de movimientos internos' },
              { key: 'brw-monitoreo-servicios-patio', title: 'Monitoreo en Vivo', desc: 'Estatus operativo en tiempo real' },
              { key: 'brw-facturas-proveedor-maniobras', title: 'Conciliación Maniobras', desc: 'Revisión y liquidación de proveedores' },
            ].map((b) => (
              <VortexButton
                key={b.key}
                variant={activeBrowserKey === b.key ? 'primary' : 'secondary'}
                size="sm"
                className="!flex !flex-col !items-start !justify-start !h-auto p-3 text-left w-full"
                onClick={() => setActiveBrowserKey(b.key)}
              >
                <div className="font-semibold text-xs">{b.title}</div>
                <div className="text-[10px] opacity-75 font-mono mt-0.5">{b.desc}</div>
              </VortexButton>
            ))}
          </div>

          {activeBrowserKey && (
            <div className="mt-4 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <DynamicBrowserGrid browserKey={activeBrowserKey} />
            </div>
          )}
        </div>
      )}
    </VortexBlockShell>
  );
};
