import React from 'react';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import { lazyNamedView } from './lazyView';
const AdvancedTireRfidView = lazyNamedView(() => import('../views/AdvancedTireRfidView'), 'AdvancedTireRfidView');
const FixedAssetAndTireView = lazyNamedView(() => import('../views/FixedAssetAndTireView'), 'FixedAssetAndTireView');
const FleetTireLifecycleView = lazyNamedView(() => import('../views/FleetTireLifecycleView'), 'FleetTireLifecycleView');
const IndustrialFormulasWarehouseAssemblyView = lazyNamedView(() => import('../views/IndustrialFormulasWarehouseAssemblyView'), 'IndustrialFormulasWarehouseAssemblyView');
const PredictiveMaintenanceView = lazyNamedView(() => import('../views/PredictiveMaintenanceView'), 'PredictiveMaintenanceView');
const TireLifecycleManagementView = lazyNamedView(() => import('../views/TireLifecycleManagementView'), 'TireLifecycleManagementView');
const TireManagementView = lazyNamedView(() => import('../views/TireManagementView'), 'TireManagementView');
const WarehousePartsRequisitionView = lazyNamedView(() => import('../views/WarehousePartsRequisitionView'), 'WarehousePartsRequisitionView');
const WorkOrdersView = lazyNamedView(() => import('../views/WorkOrdersView'), 'WorkOrdersView');
const WorkshopAndWarehouseView = lazyNamedView(() => import('../views/WorkshopAndWarehouseView'), 'WorkshopAndWarehouseView');
const WorkshopExternalServicesView = lazyNamedView(() => import('../views/WorkshopExternalServicesView'), 'WorkshopExternalServicesView');
const WorkshopManagementView = lazyNamedView(() => import('../views/WorkshopManagementView'), 'WorkshopManagementView');
const YardTireManagementView = lazyNamedView(() => import('../views/YardTireManagementView'), 'YardTireManagementView');

export function renderWorkshopView(
  currentView: string,
  companyId: number,
  _setCurrentView: (view: string) => void
): React.ReactNode | null {
  switch (currentView) {
    case 'work-orders':
    case 'ordenes-mantenimiento':
    case 'abc-orden-servicio':
    case 'Workshop.WorkOrderBrowser':
      return (
      <PermissionGuard screenKey="Workshop.WorkOrderBrowser">
      <WorkOrdersView companyId={companyId} />
      </PermissionGuard>
      );
    case 'Workshop.MaintenanceOrderBrowser':
      return (
      <PermissionGuard screenKey="Workshop.MaintenanceOrderBrowser">
      <WorkOrdersView companyId={companyId} />
      </PermissionGuard>
      );
    case 'fixed-assets-and-tires':
      return (
      <PermissionGuard screenKey="Workshop.FixedassetManagement">
      <FixedAssetAndTireView companyId={companyId} />
      </PermissionGuard>
      );
    case 'workshop-management':
    case 'taller-avanzado':
    case 'mtto-preventivo':
    case 'kiosco-taller':
      return (
      <PermissionGuard screenKey="Workshop.WorkshopstandardtaskManagement">
      <WorkshopManagementView companyId={companyId} />
      </PermissionGuard>
      );
    case 'tire-lifecycle-telemetry':
    case 'gestion-llantas-vida':
    case 'enllantamiento-milimetros':
    case 'renovado-llantas':
      return (
      <PermissionGuard screenKey="Workshop.TireLifecycleManagementManagement">
      <TireLifecycleManagementView companyId={companyId} />
      </PermissionGuard>
      );
    case 'workshop-external-services':
    case 'servicios-externos-taller':
    case 'citas-bahias-taller':
    case 'monitoreo-preventivos':
      return (
      <PermissionGuard screenKey="Workshop.ExternalrepairworkorderManagement">
      <WorkshopExternalServicesView />
      </PermissionGuard>
      );
    case 'predictive-maintenance':
      return (
      <PermissionGuard screenKey="Workshop.EcmtelematicsingestionManagement">
      <PredictiveMaintenanceView />
      </PermissionGuard>
      );
    case 'tire-management':
      return (
      <PermissionGuard screenKey="Workshop.TirepositionassignmentManagement">
      <TireManagementView companyId={companyId} />
      </PermissionGuard>
      );
    case 'warehouse-parts-requisitions':
    case 'warehouse-inventory-and-parts-requisitions':
    case 'almacen-requisiciones-refacciones':
    case 'requisiciones-refacciones':
    case 'consignaciones-traspasos':
      return (
      <PermissionGuard screenKey="Workshop.WarehousePartsRequisitionManagement">
      <WarehousePartsRequisitionView companyId={companyId} />
      </PermissionGuard>
      );
    case 'advanced-tires-rfid':
      return (
      <PermissionGuard screenKey="Workshop.AdvancedTireRfidManagement">
      <AdvancedTireRfidView companyId={companyId} />
      </PermissionGuard>
      );
    case 'yard-tire-management-telemetry':
      return (
      <PermissionGuard screenKey="Workshop.YardTireManagementManagement">
      <YardTireManagementView companyId={companyId} />
      </PermissionGuard>
      );
    case 'tires':
    case 'Workshop.TireAssetBrowser':
      return (
      <PermissionGuard screenKey="Workshop.TireAssetBrowser">
      <FleetTireLifecycleView companyId={companyId} />
      </PermissionGuard>
      );
    case 'fleet-tires':
    case 'fleet-tire-lifecycle':
    case 'tire-lifecycle-and-retread':
    case 'tire-retread':
      return (
      <PermissionGuard screenKey="Workshop.FleettireassignmentManagement">
      <FleetTireLifecycleView companyId={companyId} />
      </PermissionGuard>
      );
    case 'workshop-warehouse':
    case 'ordenes-mtto-taller':
    case 'refacciones-almacen':
    case 'bodegas-ubicaciones':
    case 'kits-preventivos':
      return (
      <PermissionGuard screenKey="Workshop.WorkshopworkorderManagement">
      <WorkshopAndWarehouseView />
      </PermissionGuard>
      );
    case 'formulas-industriales':
    case 'industrial-formulas-warehouse':
    case 'lotes-revolturas':
    case 'kits-ensamble':
    case 'reabastecimiento-almacen':
    case 'tarjetas-cgi':
    case 'formatos-etiquetas':
      return (
      <PermissionGuard screenKey="Workshop.IndustrialFormulasWarehouseAssemblyManagement">
      <IndustrialFormulasWarehouseAssemblyView companyId={companyId} />
      </PermissionGuard>
      );
    default:
      return null;
  }
}
