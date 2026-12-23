import React, { useMemo } from 'react';
import { useAuth } from '../contexts/AuthContext';
import {
  VortexBlockShell,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexDataTable,
  VortexTabs,
  VortexErrorState,
 useVortexI18n, } from '../components/vortex';
import {
  Truck,
  Package,
  Layers,
  AlertTriangle,
  Clock,
  Plus,
  RefreshCw,
} from 'lucide-react';

import { useFirstMilePickupState } from './firstMilePickup/useFirstMilePickupState';
import { useFirstMilePickupOperations } from './firstMilePickup/useFirstMilePickupOperations';
import { FirstMilePickupSummaryCards } from './firstMilePickup/FirstMilePickupSummaryCards';
import { FirstMilePickupCreateOrderModal } from './firstMilePickup/FirstMilePickupCreateOrderModal';
import { FirstMilePickupOrderModals } from './firstMilePickup/FirstMilePickupOrderModals';
import { FirstMilePickupCrossDockModals } from './firstMilePickup/FirstMilePickupCrossDockModals';
import { FirstMilePickupCrossDockTab } from './firstMilePickup/FirstMilePickupCrossDockTab';
import { FirstMilePickupTariffsTab } from './firstMilePickup/FirstMilePickupTariffsTab';
import {
  getOrdersColumns,
  getPackagesColumns,
} from './firstMilePickup/firstMilePickupColumns';
import type { FirstMilePickupOrderDto } from '../types/modular-engine';

export interface FirstMilePickupViewProps {
  companyId?: number;
}

export const FirstMilePickupView: React.FC<FirstMilePickupViewProps> = ({ companyId: initialCompanyId }) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const state = useFirstMilePickupState(initialCompanyId);
  const ops = useFirstMilePickupOperations(state, user);

  const {
    activeTab,
    setActiveTab,
    loading,
    dashboard,
    orders,
    crossDockManifests,
    tariffs,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    setShowNewOrderModal,
    setShowCompleteModal,
    setShowIncidentModal,
    setShowNewCrossDockModal,
    setShowNewTariffModal,
    setShowDetailModal,
    setSelectedOrder,
  } = state;

  const {
    loadData,
    handleSearch,
    handleScanPackage,
    handleUpdateCrossDockStatus,
  } = ops;

  const tabs = [
    { id: 'orders', label: 'Órdenes de Recolección', icon: Truck },
    { id: 'packages', label: 'Bultos & Guías', icon: Package },
    { id: 'crossdock', label: 'Cross-Docking & Hubs', icon: Layers },
    { id: 'incidents', label: 'Incidencias & Demoras', icon: AlertTriangle },
    { id: 'tariffs', label: 'Convenios Tarifarios', icon: Clock },
  ];

  const handleViewDetail = (ord: FirstMilePickupOrderDto) => {
    setSelectedOrder(ord);
    setShowDetailModal(true);
  };

  const handleOpenCompleteModal = (ord: FirstMilePickupOrderDto) => {
    setSelectedOrder(ord);
    setShowCompleteModal(true);
  };

  const handleOpenIncidentModal = (ord: FirstMilePickupOrderDto) => {
    setSelectedOrder(ord);
    setShowIncidentModal(true);
  };

  const ordersColumns = useMemo(
    () => getOrdersColumns(handleViewDetail, handleOpenCompleteModal, handleOpenIncidentModal),
    []
  );

  const packagesColumns = useMemo(
    () => getPackagesColumns(handleScanPackage),
    [handleScanPackage]
  );

  const allPackages = useMemo(
    () =>
      orders.flatMap((o) =>
        o.packages.map((p) => ({
          ...p,
          orderFolio: o.pickupFolio,
          customerName: o.customerBusinessName,
          driverName: o.assignedDriverName || '',
        }))
      ),
    [orders]
  );

  return (
    <VortexBlockShell
      blockId="blk-firstmilepickup"
      code="MST-04"
      title={t('Recolecciones de Primera Milla, Carga LTL y Cross-Docking')}
      subtitle={t('Gobernanza Maestra e Integridad de Datos · Recolección en Origen, Escaneo de Guías, Hubs de Clasificación y POD')}
      businessRulesKey="Master.FirstMilePickup"
      showBusinessRules={true}
      headerExtra={
        <VortexButton
          variant="secondary"
          size="sm"
          icon={RefreshCw}
          loading={loading}
          onClick={loadData}
          title={t('Refrescar datos')}
        />
      }
    >
      <div className="p-4 space-y-6">
        {(state.error || state.actionError) && (
          <VortexErrorState
            title={t('Error en Recolecciones de Primera Milla')}
            message={state.error || state.actionError || ''}
            onRetry={state.error ? loadData : undefined}
          />
        )}
        <FirstMilePickupSummaryCards dashboard={dashboard} />

        <VortexTabs
          tabs={tabs}
          activeTab={activeTab}
          onChange={(id) => setActiveTab(id as any)}
        />

        <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] p-6 min-h-[400px]">
          {activeTab === 'orders' && (
            <div className="space-y-4">
              <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
                <form onSubmit={handleSearch} className="flex items-center gap-2 max-w-xl w-full">
                  <div className="flex-1">
                    <VortexInput
                      placeholder={t('Buscar por folio, cliente, RFC o dirección...')}
                      value={searchTerm}
                      onChange={(val) => setSearchTerm(val)}
                    />
                  </div>
                  <div className="w-48">
                    <VortexSelect
                      value={statusFilter}
                      onChange={(val) => setStatusFilter(val)}
                      options={[
                        { value: '', label: 'Todos los Estatus' },
                        { value: 'Scheduled', label: 'Programada' },
                        { value: 'EnRouteToOrigin', label: 'En Ruta' },
                        { value: 'AtOriginLoading', label: 'En Carga' },
                        { value: 'Completed', label: 'Completada' },
                        { value: 'IncidentDelayed', label: 'Con Incidencia' },
                        { value: 'Cancelled', label: 'Cancelada' },
                      ]}
                    />
                  </div>
                  <VortexButton type="submit" variant="secondary" loading={loading} disabled={loading}>
                    
                    {t('Filtrar')}
                  </VortexButton>
                </form>

                <VortexButton
                  variant="primary"
                  icon={Plus}
                  onClick={() => setShowNewOrderModal(true)}
                >
                  Nueva Orden de Recolección
                </VortexButton>
              </div>

              <VortexDataTable
                columns={ordersColumns}
                data={orders}
                emptyMessage="No se encontraron órdenes de recolección registradas."
              />
            </div>
          )}

          {activeTab === 'packages' && (
            <div className="space-y-4">
              <div className="flex items-center justify-between">
                <p className="text-sm text-[var(--vtx-textSecondary)]">
                  Inventario detallado de guías de encomienda y bultos amparados en las órdenes de recolección.
                </p>
              </div>

              <VortexDataTable
                columns={packagesColumns}
                data={allPackages}
                emptyMessage="No hay bultos registrados en las recolecciones activas."
              />
            </div>
          )}

          {activeTab === 'crossdock' && (
            <FirstMilePickupCrossDockTab
              crossDockManifests={crossDockManifests}
              onOpenNewModal={() => setShowNewCrossDockModal(true)}
              onUpdateStatus={handleUpdateCrossDockStatus}
            />
          )}

          {activeTab === 'incidents' && (
            <div className="space-y-4">
              <p className="text-sm text-[var(--vtx-textSecondary)]">
                Registro histórico de incidencias operativas en recolecciones (demoras de cliente, mercancía no lista, exceso de volumen).
              </p>

              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                {orders.flatMap(o => o.incidents.map(inc => ({ ...inc, orderFolio: o.pickupFolio, customerName: o.customerBusinessName }))).map((inc) => (
                  <div key={inc.id} className="border border-[var(--vtx-semanticWarnBorder)] bg-[var(--vtx-semanticWarnBg)] rounded-xl p-5 shadow-sm">
                    <div className="flex items-center justify-between pb-2 border-b border-[var(--vtx-semanticWarnBorder)]">
                      <div className="flex items-center gap-2">
                        <AlertTriangle className="w-5 h-5 text-[var(--vtx-semanticWarnText)]" />
                        <span className="font-bold text-sm text-[var(--vtx-textPrimary)]">{inc.incidentFolio}</span>
                      </div>
                      <span className="text-xs font-semibold px-2 py-0.5 rounded bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]">
                        {inc.incidentType}
                      </span>
                    </div>

                    <div className="py-3 text-xs space-y-1.5 text-[var(--vtx-textSecondary)]">
                      <p><span className="font-semibold text-[var(--vtx-textPrimary)]">Orden Recolección:</span> {inc.orderFolio} - {inc.customerName}</p>
                      <p><span className="font-semibold text-[var(--vtx-textPrimary)]">Reportado por:</span> {inc.reportedByDriverName} ({new Date(inc.reportedAtUtc).toLocaleTimeString()})</p>
                      <p><span className="font-semibold text-[var(--vtx-textPrimary)]">Tiempo de Demora:</span> {inc.delayTimeInMinutes} minutos</p>
                      <p className="bg-[var(--vtx-bgSurface)] p-2.5 rounded border border-[var(--vtx-semanticWarnBorder)] text-[var(--vtx-textPrimary)] mt-2">
                        {inc.detailedDescription}
                      </p>
                      {inc.resolutionNotes && (
                        <p className="text-xs text-[var(--vtx-semanticOkText)] bg-[var(--vtx-semanticOkBg)] p-2 rounded border border-[var(--vtx-semanticOkBorder)]">
                          <span className="font-bold">Resolución:</span> {inc.resolutionNotes}
                        </p>
                      )}
                    </div>
                  </div>
                ))}
              </div>
            </div>
          )}

          {activeTab === 'tariffs' && (
            <FirstMilePickupTariffsTab
              tariffs={tariffs}
              onOpenNewTariffModal={() => setShowNewTariffModal(true)}
            />
          )}
        </div>

        <FirstMilePickupCreateOrderModal state={state} ops={ops} />
        <FirstMilePickupOrderModals state={state} ops={ops} />
        <FirstMilePickupCrossDockModals state={state} ops={ops} />
      </div>
    </VortexBlockShell>
  );
};
