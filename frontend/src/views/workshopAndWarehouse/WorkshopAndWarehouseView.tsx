import React, { useMemo } from 'react';
import {
  VortexButton,
  VortexKpiCard,
  VortexTabs,
  VortexSpinner,
  VortexInput,
  VortexSelect,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { useAuth } from '../../contexts/AuthContext';
import {
  PlusCircle,
  RefreshCw,
  Wrench,
  Package,
  Layers,
  MapPin,
} from 'lucide-react';
import type { WorkshopAndWarehouseViewProps, WorkshopTabKey } from './types';
import { useWorkshopAndWarehouseForms } from './useWorkshopAndWarehouseForms';
import { useWorkshopAndWarehouseOperations } from './useWorkshopAndWarehouseOperations';
import { WorkOrdersTab } from './WorkOrdersTab';
import { RequisitionsTab } from './RequisitionsTab';
import { MechanicsTab } from './MechanicsTab';
import { LocationsTab } from './LocationsTab';
import { CatalogPartsTab } from './CatalogPartsTab';
import { KitsTab } from './KitsTab';
import { WorkshopAndWarehouseModals } from './WorkshopAndWarehouseModals';

export const WorkshopAndWarehouseView: React.FC<WorkshopAndWarehouseViewProps> = ({
  companyId: propCompanyId,
}) => {
  const { t } = useVortexI18n();
  const { user, activeCompanyId, availableCompanies, switchCompany } = useAuth();
  const companyId = propCompanyId || activeCompanyId || 1;

  const companyOptions = useMemo(() => {
    return availableCompanies.map((c) => ({
      value: String(c.id),
      label: c.name,
    }));
  }, [availableCompanies]);

  const forms = useWorkshopAndWarehouseForms();
  const operations = useWorkshopAndWarehouseOperations({
    companyId,
    userName: user?.fullName || user?.username || 'Usuario',
    forms,
  });

  const tabsConfig = [
    { id: 'ordenes', label: 'Órdenes de Trabajo' },
    { id: 'refacciones', label: 'Despacho Refacciones' },
    { id: 'operarios', label: 'Mano de Obra Mecánica' },
    { id: 'bodegas', label: 'Bodegas y Gavetas' },
    { id: 'productos', label: 'Catálogo de Partes y SKU' },
    { id: 'kits', label: 'Kits Preventivos' },
  ];

  return (
    <div className="p-6 space-y-6">
      <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4">
        <div>
          <h1 className="text-2xl font-bold tracking-tight text-[var(--vtx-textPrimary)]">
            Taller de Mantenimiento & Control de Refacciones
          </h1>
          <p className="text-sm text-[var(--vtx-textMuted)]">
            Control de órdenes mecánicas, requisición y kardex de partes, mano de obra de operarios, bodegas y kits preventivos.
          </p>
        </div>
        <div className="flex flex-wrap items-center gap-3">
          {companyOptions.length > 1 && (
            <div className="w-56">
              <VortexSelect
                label=""
                value={String(companyId)}
                onChange={(val) => switchCompany(Number(val))}
                options={companyOptions}
              />
            </div>
          )}
          <VortexButton
            variant="secondary"
            size="sm"
            icon={RefreshCw}
            onClick={operations.loadData}
          >
            
            {t('Actualizar')}
          </VortexButton>
          {forms.activeTab === 'ordenes' && (
            <VortexButton
              variant="primary"
              size="sm"
              icon={PlusCircle}
              onClick={() => forms.setShowOrderModal(true)}
            >
              
              {t('Nueva Orden de Trabajo')}
            </VortexButton>
          )}
          {forms.activeTab === 'refacciones' && forms.selectedWorkOrderId > 0 && (
            <VortexButton
              variant="primary"
              size="sm"
              icon={PlusCircle}
              onClick={() => {
                forms.setRequisitionForm((prev) => ({
                  ...prev,
                  workOrderId: forms.selectedWorkOrderId,
                }));
                forms.setShowRequisitionModal(true);
              }}
            >
              Requisitar Refacción
            </VortexButton>
          )}
          {forms.activeTab === 'operarios' && forms.selectedWorkOrderId > 0 && (
            <VortexButton
              variant="primary"
              size="sm"
              icon={Wrench}
              onClick={() => {
                forms.setLaborForm((prev) => ({
                  ...prev,
                  workOrderId: forms.selectedWorkOrderId,
                }));
                forms.setShowLaborModal(true);
              }}
            >
              Registrar Mano de Obra
            </VortexButton>
          )}
          {forms.activeTab === 'bodegas' && (
            <VortexButton
              variant="primary"
              size="sm"
              icon={MapPin}
              onClick={() => forms.setShowLocationModal(true)}
            >
              Nueva Ubicación Bodega
            </VortexButton>
          )}
          {forms.activeTab === 'productos' && (
            <VortexButton
              variant="primary"
              size="sm"
              icon={Package}
              onClick={() => forms.setShowProductModal(true)}
            >
              Nueva Refacción / SKU
            </VortexButton>
          )}
          {forms.activeTab === 'kits' && (
            <VortexButton
              variant="primary"
              size="sm"
              icon={Layers}
              onClick={() => forms.setShowKitModal(true)}
            >
              Nuevo Kit Preventivo
            </VortexButton>
          )}
        </div>
      </div>

      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
        <VortexKpiCard
          code="ORDENES_ACTIVAS"
          title="Órdenes de Trabajo Activas"
          value={operations.kpis?.activeWorkOrdersCount ?? 0}
          delta="En proceso en taller"
          deltaStatus="cryo"
        />
        <VortexKpiCard
          code="COSTO_MTTO"
          title={t('Costo Total Mantenimiento')}
          value={
            operations.kpis?.totalMaintenanceCostMonth
              ? `$${operations.kpis.totalMaintenanceCostMonth.toLocaleString('es-MX', {
                  minimumFractionDigits: 2,
                })}`
              : '$0.00'
          }
          delta="Cerradas este mes"
          deltaStatus="ok"
        />
        <VortexKpiCard
          code="STOCK_CRITICO"
          title={t('Alertas Stock Crítico')}
          value={operations.kpis?.lowStockCriticalAlertsCount ?? 0}
          delta="Bajo mínimo normativo"
          deltaStatus={
            operations.kpis && operations.kpis.lowStockCriticalAlertsCount > 0 ? 'warn' : 'ok'
          }
        />
        <VortexKpiCard
          code="HORAS_OPERARIO"
          title={t('Horas Hombre Invertidas')}
          value={operations.kpis?.totalMechanicLaborHoursMonth ?? 0}
          unit="hrs"
          delta="Productividad taller"
          deltaStatus="cryo"
        />
        <VortexKpiCard
          code="KITS_DISP"
          title={t('Kits Preventivos')}
          value={operations.kpis?.availableKitsCount ?? 0}
          delta="Servicios estandarizados"
          deltaStatus="ok"
        />
      </div>

      {operations.error && (
        <VortexErrorState
          title={t('Error en Taller y Almacén')}
          message={operations.error}
          onRetry={operations.loadData}
        />
      )}

      <VortexTabs
        tabs={tabsConfig}
        activeTab={forms.activeTab}
        onChange={(tabId) => forms.setActiveTab(tabId as WorkshopTabKey)}
      />

      {operations.loading ? (
        <div className="flex justify-center items-center py-20">
          <VortexSpinner size="lg" />
        </div>
      ) : (
        <div className="space-y-4">
          <div className="max-w-md">
            <VortexInput
              placeholder={t('Buscar por folio, unidad, descripción o código...')}
              value={forms.searchTerm}
              onChange={(val) => forms.setSearchTerm(val)}
            />
          </div>

          {forms.activeTab === 'ordenes' && (
            <WorkOrdersTab
              workOrders={operations.workOrders}
              searchTerm={forms.searchTerm}
              onSelectWorkOrder={operations.handleSelectWorkOrder}
              onCompleteOrder={(order) => {
                forms.setSelectedOrderToComplete(order);
                forms.setShowCompleteModal(true);
              }}
            />
          )}

          {forms.activeTab === 'refacciones' && (
            <RequisitionsTab
              partRequisitions={operations.partRequisitions}
              selectedWorkOrderId={forms.selectedWorkOrderId}
              onDispatchPart={(req) => operations.handleDispatchPart(req.id, req.quantityRequested)}
            />
          )}

          {forms.activeTab === 'operarios' && (
            <MechanicsTab
              mechanicActions={operations.mechanicActions}
              selectedWorkOrderId={forms.selectedWorkOrderId}
            />
          )}

          {forms.activeTab === 'bodegas' && (
            <LocationsTab
              warehouseLocations={operations.warehouseLocations}
              searchTerm={forms.searchTerm}
            />
          )}

          {forms.activeTab === 'productos' && (
            <CatalogPartsTab
              catalogParts={operations.catalogParts}
              searchTerm={forms.searchTerm}
            />
          )}

          {forms.activeTab === 'kits' && (
            <KitsTab
              maintenanceKits={operations.maintenanceKits}
              searchTerm={forms.searchTerm}
            />
          )}
        </div>
      )}

      <WorkshopAndWarehouseModals forms={forms} operations={operations} />
    </div>
  );
};
