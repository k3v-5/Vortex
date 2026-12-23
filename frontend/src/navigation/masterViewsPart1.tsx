import React from 'react';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import { lazyNamedView } from './lazyView';
const CompanySupportConsoleView = lazyNamedView(() => import('../views/CompanySupportConsoleView'), 'CompanySupportConsoleView');
const FirstMilePickupView = lazyNamedView(() => import('../views/FirstMilePickupView'), 'FirstMilePickupView');
const FleetMasterAndEnterpriseView = lazyNamedView(() => import('../views/FleetMasterAndEnterpriseView'), 'FleetMasterAndEnterpriseView');
const HumanResourcesView = lazyNamedView(() => import('../views/HumanResourcesView'), 'HumanResourcesView');
const PodControlView = lazyNamedView(() => import('../views/PodControlView'), 'PodControlView');
const ProcurementManagementView = lazyNamedView(() => import('../views/ProcurementManagementView'), 'ProcurementManagementView');
const PurchaseOrdersView = lazyNamedView(() => import('../views/PurchaseOrdersView'), 'PurchaseOrdersView');
const ReeferColdChainView = lazyNamedView(() => import('../views/ReeferColdChainView'), 'ReeferColdChainView');
const RouteOperationsView = lazyNamedView(() => import('../views/RouteOperationsView'), 'RouteOperationsView');
const TollAndManeuverView = lazyNamedView(() => import('../views/TollAndManeuverView'), 'TollAndManeuverView');
const TollBoothAndIaveView = lazyNamedView(() => import('../views/TollBoothAndIaveView'), 'TollBoothAndIaveView');
const TollBoothsAndTagsView = lazyNamedView(() => import('../views/TollBoothsAndTagsView'), 'TollBoothsAndTagsView');
const TravelExpensesView = lazyNamedView(() => import('../views/TravelExpensesView'), 'TravelExpensesView');
const VendorContraReceiptView = lazyNamedView(() => import('../views/VendorContraReceiptView'), 'VendorContraReceiptView');
const VendorInvoicingView = lazyNamedView(() => import('../views/VendorInvoicingView'), 'VendorInvoicingView');
const VendorPortalView = lazyNamedView(() => import('../views/VendorPortalView'), 'VendorPortalView');

const WarehouseInventoryView = lazyNamedView(() => import('../views/WarehouseInventoryView'), 'WarehouseInventoryView');
const YardBayOperationsView = lazyNamedView(() => import('../views/YardBayOperationsView'), 'YardBayOperationsView');

export function renderMasterViewPart1(
  currentView: string,
  companyId: number,
  _setCurrentView: (view: string) => void
): React.ReactNode | null {
  switch (currentView) {

    case 'company-support-console':
      return (
      <PermissionGuard screenKey="Master.TenantBusinessRuleBrowser">
      <CompanySupportConsoleView />
      </PermissionGuard>
      );
    case 'purchase-orders':
    case 'abc-orden-compra':
    case 'Workshop.PurchaseOrderBrowser':
      return (
      <PermissionGuard screenKey="Workshop.PurchaseOrderBrowser">
      <PurchaseOrdersView companyId={companyId} />
      </PermissionGuard>
      );
    case 'fleet-master':
    case 'units':
    case 'Fleet.UnitBrowser':
      return (
      <PermissionGuard screenKey="Fleet.UnitBrowser">
      <FleetMasterAndEnterpriseView companyId={companyId} />
      </PermissionGuard>
      );
    case 'trailers':
    case 'Fleet.TrailerBrowser':
      return (
      <PermissionGuard screenKey="Fleet.TrailerBrowser">
      <FleetMasterAndEnterpriseView companyId={companyId} />
      </PermissionGuard>
      );
    case 'routes':
    case 'Fleet.RouteBrowser':
      return (
      <PermissionGuard screenKey="Fleet.RouteBrowser">
      <FleetMasterAndEnterpriseView companyId={companyId} />
      </PermissionGuard>
      );
    case 'procurement-management':
    case 'compras-abastecimiento':
    case 'requisiciones-compras':
    case 'ordenes-compra':
      return (
      <PermissionGuard screenKey="Master.PurchaseOrderLookup">
      <ProcurementManagementView />
      </PermissionGuard>
      );
    case 'travel-expenses':
    case 'viaticos-ruta':
    case 'anticipos-gastos':
      return (
      <PermissionGuard screenKey="Master.TravelexpenseadvanceManagement">
      <TravelExpensesView />
      </PermissionGuard>
      );
    case 'pod-control':
    case 'mesa-control-pod':
    case 'evidencias-entrega':
    case 'remisiones-selladas':
      return (
      <PermissionGuard screenKey="Master.PodControlManagement">
      <PodControlView companyId={companyId} />
      </PermissionGuard>
      );
    case 'vendor-invoicing':
    case 'boveda-fiscal-cxp':
    case 'cxp-boveda':
    case 'facturacion-proveedores':
      return (
      <PermissionGuard screenKey="Master.VendortaxinvoiceBrowser">
      <VendorInvoicingView />
      </PermissionGuard>
      );
    case 'route-operations':
    case 'rutas-operativas':
    case 'geocercas-monitoreo':
    case 'tiempos-transito':
      return (
      <PermissionGuard screenKey="Master.OperationalrouteManagement">
      <RouteOperationsView />
      </PermissionGuard>
      );
    case 'toll-booths-iave':
    case 'casetas-iave':
    case 'conciliacion-casetas':
    case 'tags-iave':
    case 'casetas-concesionarias':
      return (
      <PermissionGuard screenKey="Master.TollboothmasterManagement">
      <TollBoothAndIaveView companyId={companyId} />
      </PermissionGuard>
      );
    case 'vendor-portal':
      return (
      <PermissionGuard screenKey="Master.DockappointmentManagement">
      <VendorPortalView companyId={companyId} />
      </PermissionGuard>
      );
    case 'tolls-and-maneuvers':
      return (
      <PermissionGuard screenKey="Master.TollboothManagement">
      <TollAndManeuverView companyId={companyId} />
      </PermissionGuard>
      );
    case 'reefer-cold-chain':
      return (
      <PermissionGuard screenKey="Master.ReeferunitassetManagement">
      <ReeferColdChainView />
      </PermissionGuard>
      );
    case 'warehouse-inventory':
    case 'warehouse-operations':
      return (
      <PermissionGuard screenKey="Master.WarehousestoreManagement">
      <WarehouseInventoryView companyId={companyId} />
      </PermissionGuard>
      );
    case 'vendor-contra-receipts':
      return (
      <PermissionGuard screenKey="Master.VendorcontrareceiptManagement">
      <VendorContraReceiptView />
      </PermissionGuard>
      );
    case 'first-mile-pickups':
      return (
      <PermissionGuard screenKey="Master.FirstMilePickupManagement">
      <FirstMilePickupView companyId={companyId} />
      </PermissionGuard>
      );
    case 'yard-bay-operations':
      return (
      <PermissionGuard screenKey="Master.YardBayOperationsManagement">
      <YardBayOperationsView companyId={companyId} />
      </PermissionGuard>
      );
    case 'toll-booths-iave-tags':
      return (
      <PermissionGuard screenKey="Master.TollBoothsAndTagsManagement">
      <TollBoothsAndTagsView />
      </PermissionGuard>
      );
    case 'human-resources-vacations-incidents':
      return (
      <PermissionGuard screenKey="Master.HumanResourcesManagement">
      <HumanResourcesView companyId={companyId} />
      </PermissionGuard>
      );
    default:
      return null;
  }
}
