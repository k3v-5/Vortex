import React, { useState } from 'react';
import {
  Package,
  Layers,
  Plus,
  Search,
  ArrowRightLeft,
  Receipt,
  FileText,
  Warehouse,
  Wrench,
  RefreshCw,
} from 'lucide-react';
import {
  useVortexTheme,
  VortexButton,
  VortexKpiCard,
  VortexTabs,
  VortexSpinner,
  VortexSelect,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { useAuth } from '../../contexts/AuthContext';
import { getActiveCompanyId } from '../../api/client';
import type { WarehousePartsTab, WarehousePartsRequisitionViewProps } from './types';
import { useWarehousePartsForms } from './useWarehousePartsForms';
import { useWarehousePartsOperations } from './useWarehousePartsOperations';
import { useWarehousePartsColumns } from './warehousePartsColumns';
import { WarehousePartsTabs } from './WarehousePartsTabs';
import { WarehousePartsModals } from './WarehousePartsModals';

export const WarehousePartsRequisitionView: React.FC<WarehousePartsRequisitionViewProps> = ({
  companyId: propCompanyId,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const { activeCompanyId } = useAuth();
  const effectiveCompanyId = propCompanyId ?? activeCompanyId ?? getActiveCompanyId();

  const [activeTab, setActiveTab] = useState<WarehousePartsTab>('parts-catalog');

  const forms = useWarehousePartsForms();
  const ops = useWarehousePartsOperations({ companyId: effectiveCompanyId, forms });
  const columns = useWarehousePartsColumns({
    handleApproveRequisition: ops.handleApproveRequisition,
    setDetailModalItem: forms.setDetailModalItem,
  });

  const tabItems = [
    { id: 'parts-catalog', label: 'Catálogo y Stocks', icon: Package },
    { id: 'requisitions', label: 'Requisiciones a Taller', icon: Wrench, badge: ops.requisitions.length },
    { id: 'movements', label: 'Entradas y Salidas', icon: Layers, badge: ops.movements.length },
    { id: 'recoveries-transfers', label: 'Material Recuperado y Traspasos', icon: ArrowRightLeft },
    { id: 'consignments', label: 'Consignaciones', icon: Receipt },
    { id: 'browsers', label: 'Consultas Dinámicas', icon: FileText },
    { id: 'lookups', label: 'Búsquedas de Catálogo', icon: Search },
  ];

  return (
    <PermissionGuard screenKey="Workshop.WarehousePartsRequisitionManagement">
      <div
        className="p-6 space-y-6 min-h-screen"
        style={{ backgroundColor: tokens.bgCanvas, color: tokens.textPrimary }}
      >
        <div
          className="flex flex-col md:flex-row md:items-center justify-between gap-4 border-b pb-5"
          style={{ borderColor: tokens.borderDefault }}
        >
          <div className="flex items-center gap-3">
            <div
              className="p-3 rounded-lg border shadow-sm"
              style={{
                backgroundColor: tokens.bgSurface,
                borderColor: tokens.borderDefault,
                color: tokens.accentPrimary,
              }}
            >
              <Warehouse className="w-7 h-7" />
            </div>
            <div>
              <h1 className="text-2xl font-bold tracking-tight">Gestión Integral de Almacenes y Requisiciones</h1>
              <p className="text-sm opacity-75">
                Control de existencias, requisiciones de taller, movimientos con serie, cores y consignaciones
              </p>
            </div>
          </div>

          <div className="flex flex-wrap items-center gap-2">
            {ops.locations.length > 0 && (
              <div className="w-60">
                <VortexSelect
                  value={ops.selectedWarehouseId ? String(ops.selectedWarehouseId) : ''}
                  onChange={(val) => ops.setSelectedWarehouseId(val ? Number(val) : undefined)}
                  options={[
                    { value: '', label: 'Todos los Almacenes' },
                    ...ops.locations.map((loc) => ({
                      value: String(loc.id),
                      label: `${loc.warehouseCode} - ${loc.warehouseName}`,
                    })),
                  ]}
                />
              </div>
            )}

            <VortexButton
              size="sm"
              variant="secondary"
              onClick={() => ops.loadData()}
              icon={RefreshCw}
            >
              
              {t('Sincronizar')}
            </VortexButton>
            <VortexButton
              size="sm"
              variant="primary"
              onClick={() => forms.setIsNewRequisitionModalOpen(true)}
              icon={Plus}
            >
              
              {t('Nueva Requisición')}
            </VortexButton>
            <VortexButton
              size="sm"
              variant="secondary"
              onClick={() => forms.setIsNewMovementModalOpen(true)}
              icon={Layers}
            >
              
              {t('Registrar Movimiento')}
            </VortexButton>
          </div>
        </div>

        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
          <VortexKpiCard
            code="ALM-01"
            title="Valuación Total de Inventario"
            value={`$${ops.kpis.totalInventoryValuation.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
            unit="MXN"
            delta="+3.4% valorizado"
            deltaStatus="ok"
            spark={[35, 42, 40, 48, 52, 58, 62]}
          />
          <VortexKpiCard
            code="ALM-02"
            title={t('Almacenes Operativos Activos')}
            value={ops.kpis.activeWarehousesCount || ops.locations.length || 0}
            unit="sucursales"
            delta="100% en línea"
            deltaStatus="ok"
            spark={[2, 2, 2, 2, 2, 2, 2]}
          />
          <VortexKpiCard
            code="ALM-03"
            title="Refacciones Bajo Stock Mínimo"
            value={ops.kpis.itemsBelowMinimumCount}
            unit="artículos"
            delta={ops.kpis.itemsBelowMinimumCount > 0 ? 'Reorden urgente' : 'Nivel óptimo'}
            deltaStatus={ops.kpis.itemsBelowMinimumCount > 0 ? 'crit' : 'ok'}
            spark={[4, 5, 3, 6, 2, 3, ops.kpis.itemsBelowMinimumCount]}
          />
          <VortexKpiCard
            code="ALM-04"
            title="Requisiciones Pendientes"
            value={ops.kpis.pendingRequisitionsCount}
            unit="órdenes"
            delta={ops.kpis.pendingRequisitionsCount > 0 ? 'Por autorizar' : 'Al día'}
            deltaStatus={ops.kpis.pendingRequisitionsCount > 0 ? 'warn' : 'ok'}
            spark={[1, 3, 2, 4, 3, 2, ops.kpis.pendingRequisitionsCount]}
          />
        </div>

        {ops.error && (
          <VortexErrorState
            title={t('Error en Almacén y Requisiciones')}
            message={ops.error}
            onRetry={ops.loadData}
          />
        )}

        <VortexTabs
          tabs={tabItems}
          activeTab={activeTab}
          onChangeTab={(tabId) => setActiveTab(tabId as WarehousePartsTab)}
        />

        {ops.loading ? (
          <div className="flex flex-col items-center justify-center p-16">
            <VortexSpinner size="lg" />
            <span className="mt-3 text-sm font-mono opacity-70">Cargando datos de almacén...</span>
          </div>
        ) : (
          <WarehousePartsTabs
            activeTab={activeTab}
            companyId={effectiveCompanyId}
            ops={ops}
            forms={forms}
            columns={columns}
          />
        )}

        <WarehousePartsModals forms={forms} ops={ops} />
      </div>
    </PermissionGuard>
  );
};
