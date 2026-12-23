import React from 'react';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import { lazyNamedView } from './lazyView';
const AssignmentOrdersView = lazyNamedView(() => import('../views/AssignmentOrdersView'), 'AssignmentOrdersView');
const BorderCrossingAndProfitabilityView = lazyNamedView(() => import('../views/BorderCrossingAndProfitabilityView'), 'BorderCrossingAndProfitabilityView');
const CarHaulerLogisticsView = lazyNamedView(() => import('../views/CarHaulerLogisticsView'), 'CarHaulerLogisticsView');
const DistributionNetworkView = lazyNamedView(() => import('../views/DistributionNetworkView'), 'DistributionNetworkView');
const DriverTravelExpensesView = lazyNamedView(() => import('../views/DriverTravelExpensesView'), 'DriverTravelExpensesView');
const FixedAssetsTrackingView = lazyNamedView(() => import('../views/FixedAssetsTrackingView'), 'FixedAssetsTrackingView');
const FleetAccessoryAndEquipmentView = lazyNamedView(() => import('../views/FleetAccessoryAndEquipmentView'), 'FleetAccessoryAndEquipmentView');
const FleetPreventiveMaintenanceView = lazyNamedView(() => import('../views/FleetPreventiveMaintenanceView'), 'FleetPreventiveMaintenanceView');
const FreightOrderManagementView = lazyNamedView(() => import('../views/FreightOrderManagementView'), 'FreightOrderManagementView');
const InternationalDispatchView = lazyNamedView(() => import('../views/InternationalDispatchView'), 'InternationalDispatchView');
const InternationalDrayageView = lazyNamedView(() => import('../views/InternationalDrayageView'), 'InternationalDrayageView');
const OperationalTrackingView = lazyNamedView(() => import('../views/OperationalTrackingView'), 'OperationalTrackingView');
const PettyCashAndExpensesView = lazyNamedView(() => import('../views/PettyCashAndExpensesView'), 'PettyCashAndExpensesView');
const PhysicalInspectionView = lazyNamedView(() => import('../views/PhysicalInspectionView'), 'PhysicalInspectionView');
const PodDocumentControlView = lazyNamedView(() => import('../views/PodDocumentControlView'), 'PodDocumentControlView');
const PreTripInspectionView = lazyNamedView(() => import('../views/PreTripInspectionView'), 'PreTripInspectionView');
const ProcurementWorkflowView = lazyNamedView(() => import('../views/ProcurementWorkflowView'), 'ProcurementWorkflowView');
const ShippingOrderManagementView = lazyNamedView(() => import('../views/ShippingOrderManagementView'), 'ShippingOrderManagementView');
const TelemetryAndGeofencingView = lazyNamedView(() => import('../views/TelemetryAndGeofencingView'), 'TelemetryAndGeofencingView');
const ThirdPartyCarrierView = lazyNamedView(() => import('../views/ThirdPartyCarrierView'), 'ThirdPartyCarrierView');
const TrailerMaintenanceView = lazyNamedView(() => import('../views/TrailerMaintenanceView'), 'TrailerMaintenanceView');
const TripAdvanceView = lazyNamedView(() => import('../views/TripAdvanceView'), 'TripAdvanceView');
const TripOperationalIncidentsView = lazyNamedView(() => import('../views/TripOperationalIncidentsView'), 'TripOperationalIncidentsView');
const TripTrackingView = lazyNamedView(() => import('../views/TripTrackingView'), 'TripTrackingView');
const YardDockGateControlView = lazyNamedView(() => import('../views/YardDockGateControlView'), 'YardDockGateControlView');
const YardManagementView = lazyNamedView(() => import('../views/YardManagementView'), 'YardManagementView');

export function renderFleetViewPart1(
  currentView: string,
  companyId: number,
  _setCurrentView: (view: string) => void
): React.ReactNode | null {
  switch (currentView) {
    case 'assignment-orders':
    case 'ordenes-asignacion':
    case 'abc-orden-asignacion':
    case 'Fleet.AssignmentOrderBrowser':
      return (
      <PermissionGuard screenKey="Fleet.AssignmentOrderBrowser">
      <AssignmentOrdersView companyId={companyId} />
      </PermissionGuard>
      );
    case 'telemetry':
    case 'Fleet.VehicleTelemetryBrowser':
      return (
      <PermissionGuard screenKey="Fleet.VehicleTelemetryBrowser">
      <TelemetryAndGeofencingView />
      </PermissionGuard>
      );
    case 'border-crossing':
      return (
      <PermissionGuard screenKey="Fleet.BordercrossingtransferManagement">
      <BorderCrossingAndProfitabilityView />
      </PermissionGuard>
      );
    case 'fixed-assets-and-fleet-tracking':
    case 'fixed-assets-tracking':
    case 'activos-fijos-telemetria':
    case 'rastreo-activos':
    case 'depreciacion-unidades':
      return (
      <PermissionGuard screenKey="Fleet.FixedAssetsTrackingManagement">
      <FixedAssetsTrackingView />
      </PermissionGuard>
      );
    case 'yard-management':
    case 'yard-management-system-docks-and-maneuvers':
    case 'patios-demoras':
    case 'control-patios':
    case 'patios-maniobras':
    case 'vales-maniobras':
    case 'yms':
      return (
      <PermissionGuard screenKey="Fleet.YardgateeventManagement">
      <YardManagementView />
      </PermissionGuard>
      );
    case 'fleet-maintenance':
    case 'advanced-preventive-maintenance-scheduling-and-billing':
    case 'mantenimiento-preventivo':
    case 'pronostico-preventivo':
    case 'calendario-preventivo':
    case 'avisos-previos-fallas':
    case 'facturacion-mtto-terceros':
      return (
      <PermissionGuard screenKey="Fleet.FleetPreventiveMaintenanceManagement">
      <FleetPreventiveMaintenanceView />
      </PermissionGuard>
      );
    case 'physical-inspections':
    case 'inspecciones-nom068':
    case 'inspeccion-fisicomecanica':
      return (
      <PermissionGuard screenKey="Fleet.Nom068physicalmechanicalinspectionManagement">
      <PhysicalInspectionView />
      </PermissionGuard>
      );
    case 'trip-tracking':
    case 'torre-control':
    case 'seguimiento-viajes':
    case 'monitoreo-satelital':
      return (
      <PermissionGuard screenKey="Fleet.TripTrackingManagement">
      <TripTrackingView companyId={companyId} />
      </PermissionGuard>
      );
    case 'shipping-orders':
    case 'pedidos-carga':
    case 'asignacion-trafico-pedidos':
    case 'pedidos-maquinaria':
    case 'pedidos-documentos-edi':
      return (
      <PermissionGuard screenKey="Fleet.CustomershippingorderManagement">
      <ShippingOrderManagementView />
      </PermissionGuard>
      );
    case 'trailer-maintenance':
    case 'mantenimiento-remolques':
    case 'dollys-remolques':
    case 'termografos-reefer':
      return (
      <PermissionGuard screenKey="Fleet.TrailerMaintenanceManagement">
      <TrailerMaintenanceView />
      </PermissionGuard>
      );
    case 'car-hauler-logistics':
    case 'madrinas-fvl':
    case 'trazabilidad-vin':
    case 'danos-aiag':
    case 'prebitacora-madrina':
      return (
      <PermissionGuard screenKey="Fleet.CarHaulerLogisticsManagement">
      <CarHaulerLogisticsView />
      </PermissionGuard>
      );
    case 'fleet-accessories':
    case 'accesorios-flota':
    case 'accesorios-tracto':
    case 'accesorios-caja':
    case 'accesorios-unidad':
    case 'equipamiento-especial':
      return (
      <PermissionGuard screenKey="Fleet.FleetAccessoryAndEquipmentManagement">
      <FleetAccessoryAndEquipmentView />
      </PermissionGuard>
      );
    case 'trip-advances':
      return (
      <PermissionGuard screenKey="Fleet.TripadvancerequestManagement">
      <TripAdvanceView />
      </PermissionGuard>
      );
    case 'international-drayage':
      return (
      <PermissionGuard screenKey="Fleet.DrayagetransfertripManagement">
      <InternationalDrayageView />
      </PermissionGuard>
      );
    case 'third-party-carriers':
      return (
      <PermissionGuard screenKey="Fleet.ThirdpartycarrierManagement">
      <ThirdPartyCarrierView />
      </PermissionGuard>
      );
    case 'procurement-workflow':
    case 'purchase-orders-workflow':
    case 'compras-ordenes':
      return (
      <PermissionGuard screenKey="Fleet.ProcurementWorkflowManagement">
      <ProcurementWorkflowView companyId={companyId} />
      </PermissionGuard>
      );
    case 'operational-tracking':
    case 'tracking-operational':
    case 'torre-control-bitacoras':
    case 'seguimiento-bitacora':
      return (
      <PermissionGuard screenKey="Fleet.TriptrackinglogentryLookup">
      <OperationalTrackingView companyId={companyId} />
      </PermissionGuard>
      );
    case 'driver-travel-expenses':
    case 'driver-travel-expenses-and-viaticos':
    case 'comprobacion-viaticos':
    case 'anticipos-operadores':
      return (
      <PermissionGuard screenKey="Fleet.DrivertraveladvanceLookup">
      <DriverTravelExpensesView companyId={companyId} />
      </PermissionGuard>
      );
    case 'yard-docks-and-gate-control':
    case 'yard-control':
    case 'control-patios-casetas':
    case 'casetas-andenes':
      return (
      <PermissionGuard screenKey="Fleet.YardmaneuverassignmentManagement">
      <YardDockGateControlView />
      </PermissionGuard>
      );
    case 'pod-and-document-control':
    case 'pod-documents':
    case 'mesa-control-documental':
    case 'evidencias-pod':
      return (
      <PermissionGuard screenKey="Fleet.TripdocumentpackageManagement">
      <PodDocumentControlView />
      </PermissionGuard>
      );
    case 'distribution-network-and-dealers':
    case 'distribution-network':
    case 'red-distribucion':
    case 'cedis-distribuidores':
      return (
      <PermissionGuard screenKey="Fleet.DistributionNetworkManagement">
      <DistributionNetworkView />
      </PermissionGuard>
      );
    case 'trip-incidents':
      return (
      <PermissionGuard screenKey="Fleet.TripOperationalIncidentsManagement">
      <TripOperationalIncidentsView companyId={companyId} />
      </PermissionGuard>
      );
    case 'pre-trip-inspection-safety-checklist':
      return (
      <PermissionGuard screenKey="Fleet.PreTripInspectionManagement">
      <PreTripInspectionView companyId={companyId} />
      </PermissionGuard>
      );
    case 'petty-cash-and-operating-funds':
      return (
      <PermissionGuard screenKey="Fleet.OperationalcashmovementManagement">
      <PettyCashAndExpensesView />
      </PermissionGuard>
      );
    case 'international-dispatch-and-customs-crossing':
      return (
      <PermissionGuard screenKey="Fleet.TransfercustomscrossingManagement">
      <InternationalDispatchView companyId={companyId} />
      </PermissionGuard>
      );
    case 'customer-freight-orders-and-bookings':
      return (
      <PermissionGuard screenKey="Fleet.CustomerfreightorderManagement">
      <FreightOrderManagementView companyId={companyId} />
      </PermissionGuard>
      );
    default:
      return null;
  }
}
