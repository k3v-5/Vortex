import React from 'react';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import { lazyNamedView } from './lazyView';
const CrossBorderAndForeignTradeView = lazyNamedView(() => import('../views/CrossBorderAndForeignTradeView'), 'CrossBorderAndForeignTradeView');
const EcmTelematicsAndGpsView = lazyNamedView(() => import('../views/EcmTelematicsAndGpsView'), 'EcmTelematicsAndGpsView');
const EquipmentChecklistsView = lazyNamedView(() => import('../views/EquipmentChecklistsView'), 'EquipmentChecklistsView');
const ExtraordinaryExpensesAndCancellationAuditView = lazyNamedView(() => import('../views/ExtraordinaryExpensesAndCancellationAuditView'), 'ExtraordinaryExpensesAndCancellationAuditView');
const ExtraordinaryExpensesView = lazyNamedView(() => import('../views/ExtraordinaryExpensesView'), 'ExtraordinaryExpensesView');
const FiscalConfrontaView = lazyNamedView(() => import('../views/FiscalConfrontaView'), 'FiscalConfrontaView');
const FleetEquipmentTaxonomyView = lazyNamedView(() => import('../views/FleetEquipmentTaxonomyView'), 'FleetEquipmentTaxonomyView');
const FleetTeamCrewManagementView = lazyNamedView(() => import('../views/FleetTeamCrewManagementView'), 'FleetTeamCrewManagementView');
const IntermodalAndTeamDriversView = lazyNamedView(() => import('../views/IntermodalAndTeamDriversView'), 'IntermodalAndTeamDriversView');
const ItAssetsManagementView = lazyNamedView(() => import('../views/ItAssetsManagementView'), 'ItAssetsManagementView');
const PettyCashAndExpensesView = lazyNamedView(() => import('../views/PettyCashAndExpensesView'), 'PettyCashAndExpensesView');
const ProcurementAndPaymentView = lazyNamedView(() => import('../views/ProcurementAndPaymentView'), 'ProcurementAndPaymentView');
const RouteHighwayAndLocalityView = lazyNamedView(() => import('../views/RouteHighwayAndLocalityView'), 'RouteHighwayAndLocalityView');
const RoutePlanningView = lazyNamedView(() => import('../views/RoutePlanningView'), 'RoutePlanningView');
const ShippingOrderSpecializedView = lazyNamedView(() => import('../views/ShippingOrderSpecializedView'), 'ShippingOrderSpecializedView');
const SpecializedDispatchFleetTelemetryView = lazyNamedView(() => import('../views/SpecializedDispatchFleetTelemetryView'), 'SpecializedDispatchFleetTelemetryView');
const SubcontractorCarriersView = lazyNamedView(() => import('../views/SubcontractorCarriersView'), 'SubcontractorCarriersView');
const TerminalYardControlView = lazyNamedView(() => import('../views/TerminalYardControlView'), 'TerminalYardControlView');
const TireLifecycleAndRetreadView = lazyNamedView(() => import('../views/TireLifecycleAndRetreadView'), 'TireLifecycleAndRetreadView');
const TollAuditView = lazyNamedView(() => import('../views/TollAuditView'), 'TollAuditView');
const TrafficControlAndTripTrackingView = lazyNamedView(() => import('../views/TrafficControlAndTripTrackingView'), 'TrafficControlAndTripTrackingView');
const TrailerAirBrakeAndSuspensionView = lazyNamedView(() => import('../views/TrailerAirBrakeAndSuspensionView'), 'TrailerAirBrakeAndSuspensionView');
const TrailerInterchangeView = lazyNamedView(() => import('../views/TrailerInterchangeView'), 'TrailerInterchangeView');
const TravelExpenseVoucherAuditView = lazyNamedView(() => import('../views/TravelExpenseVoucherAuditView'), 'TravelExpenseVoucherAuditView');
const TripDispatchView = lazyNamedView(() => import('../views/TripDispatchView'), 'TripDispatchView');
const TripLogisticsTrackingManagementView = lazyNamedView(() => import('../views/TripLogisticsTrackingManagementView'), 'TripLogisticsTrackingManagementView');
const TripProfitabilityView = lazyNamedView(() => import('../views/TripProfitabilityView'), 'TripProfitabilityView');

export function renderFleetViewPart2(
  currentView: string,
  companyId: number,
  _setCurrentView: (view: string) => void
): React.ReactNode | null {
  switch (currentView) {
    case 'trip-costs-profitability':
      return (
      <PermissionGuard screenKey="Fleet.TripcostmatrixManagement">
      <TripProfitabilityView companyId={companyId} />
      </PermissionGuard>
      );
    case 'extraordinary-expenses':
      return (
      <PermissionGuard screenKey="Fleet.ExtraordinaryexpenseBrowser">
      <ExtraordinaryExpensesView />
      </PermissionGuard>
      );
    case 'trip-dispatch-and-operational-logs':
      return (
      <PermissionGuard screenKey="Fleet.TripdispatchauthorizationBrowser">
      <TripDispatchView />
      </PermissionGuard>
      );
    case 'trailer-air-brakes-suspension':
    case 'trailer-brakes-suspension':
    case 'trailer-air-brakes':
      return (
      <PermissionGuard screenKey="Fleet.TrailerAirBrakeAndSuspensionManagement">
      <TrailerAirBrakeAndSuspensionView companyId={companyId} />
      </PermissionGuard>
      );
    case 'trailer-interchange':
    case 'trailer-interchanges':
    case 'intercambio-remolques':
    case 'eir-interchanges':
      return (
      <PermissionGuard screenKey="Fleet.TrailerdamagerecordManagement">
      <TrailerInterchangeView companyId={companyId} />
      </PermissionGuard>
      );
    case 'telemetry-ecm-gps':
    case 'ecm-telematics':
    case 'ecm-gps':
    case 'telemetria-ecm':
    case 'monitoreo-gps':
      return (
      <PermissionGuard screenKey="Fleet.EcmTelematicsAndGpsManagement">
      <EcmTelematicsAndGpsView />
      </PermissionGuard>
      );
    case 'shipping-orders-pricing-and-specialized-cargo':
    case 'shipping-orders-specialized':
    case 'tarifas-cargas-pedidos':
    case 'modifica-importes-pedido':
    case 'pedidos-pendientes-facturar':
      return (
      <PermissionGuard screenKey="Fleet.CustomerfreightorderV3Browser">
      <ShippingOrderSpecializedView companyId={companyId} />
      </PermissionGuard>
      );
    case 'subcontractor-carriers':
    case 'permisionarios-terceros':
    case 'fletes-terceros':
      return (
      <PermissionGuard screenKey="Fleet.SubcontractorbankaccountManagement">
      <SubcontractorCarriersView />
      </PermissionGuard>
      );
    case 'toll-audit':
    case 'casetas-peaje':
    case 'peaje-tags':
      return (
      <PermissionGuard screenKey="Fleet.ElectronictollboothManagement">
      <TollAuditView />
      </PermissionGuard>
      );
    case 'route-planning':
    case 'rutas-tramos':
    case 'rutas-itinerarios':
      return (
      <PermissionGuard screenKey="Fleet.ClientcommercialrouteManagement">
      <RoutePlanningView companyId={companyId} />
      </PermissionGuard>
      );
    case 'petty-cash-and-extraordinary-expenses':
    case 'petty-cash':
    case 'caja-chica':
    case 'gastos-extraordinarios':
    case 'fondos-fijos':
      return (
      <PermissionGuard screenKey="Fleet.OperationalcashmovementManagement">
      <PettyCashAndExpensesView />
      </PermissionGuard>
      );
    case 'routes-and-highway-segments':
    case 'highway-segments':
    case 'rutas-y-tramos':
    case 'tramos-carreteros':
    case 'localidades-rutas':
      return (
      <PermissionGuard screenKey="Fleet.HighwaysegmentManagement">
      <RouteHighwayAndLocalityView companyId={companyId} />
      </PermissionGuard>
      );
    case 'intermodal-and-team-drivers':
    case 'intermodal':
    case 'contenedores-maritimos':
    case 'cajas-extranjeras':
    case 'team-drivers':
    case 'dolly-full':
      return (
      <PermissionGuard screenKey="Fleet.IntermodalAndTeamDriversManagement">
      <IntermodalAndTeamDriversView companyId={companyId} />
      </PermissionGuard>
      );
    case 'fleet-teams-and-crews':
    case 'fleet-teams':
    case 'team-driving':
    case 'tripulaciones-team':
      return (
      <PermissionGuard screenKey="Fleet.FleetteamcrewManagement">
      <FleetTeamCrewManagementView />
      </PermissionGuard>
      );
    case 'trip-logistics':
    case 'Fleet.TripLogisticsBrowser':
    case 'bitacoras-trafico':
    case 'monitoreo-ruta':
    case 'cuadrillas-amarre':
    case 'tramos-vacio':
    case 'conciliacion-diesel':
      return (
      <PermissionGuard screenKey="Fleet.TripLogisticsBrowser">
      <TripLogisticsTrackingManagementView companyId={companyId} />
      </PermissionGuard>
      );
    case 'travel-expense-audit':
    case 'auditoria-viaticos':
    case 'auditoria-gastos':
    case 'gastos-extraordinarios-autorizar':
    case 'viaticos-consolidado':
      return (
      <PermissionGuard screenKey="Fleet.ExtraordinaryexpenseV2Browser">
      <TravelExpenseVoucherAuditView companyId={companyId} />
      </PermissionGuard>
      );
    case 'yard-terminal-control':
    case 'yard-terminal-management-and-gate-control':
    case 'patios-terminales-caseta':
    case 'maniobras-hostler-spotting':
    case 'inspeccion-bahias-caseta':
      return (
      <PermissionGuard screenKey="Fleet.TerminalyardoperationexpenseManagement">
      <TerminalYardControlView />
      </PermissionGuard>
      );
    case 'traffic-control':
    case 'torre-control-master':
    case 'bitacora-ruta-master':
    case 'reembarques-trafico':
    case 'panel-alertas-operativas':
      return (
      <PermissionGuard screenKey="Fleet.TrafficControlAndTripTrackingManagement">
      <TrafficControlAndTripTrackingView />
      </PermissionGuard>
      );
    case 'cross-border-foreign-trade':
    case 'comercio-exterior-pedimentos':
    case 'pedimentos-aduanales':
    case 'fracciones-arancelarias':
    case 'facturacion-usa-cce':
    case 'intercambio-cajas-ctpat':
    case 'cobranza-transfronteriza':
      return (
      <PermissionGuard screenKey="Fleet.ForeigntradecustomsdeclarationManagement">
      <CrossBorderAndForeignTradeView companyId={companyId} />
      </PermissionGuard>
      );
    case 'taxonomia-flota':
    case 'fabricantes-oem':
    case 'marcas-equipos':
    case 'modelos-vehiculos':
    case 'familias-productos':
    case 'series-chasis':
    case 'tipos-carga':
    case 'rendimiento-combustible':
      return (
      <PermissionGuard screenKey="Fleet.EquipmentmanufacturerManagement">
      <FleetEquipmentTaxonomyView companyId={companyId} />
      </PermissionGuard>
      );
    case 'it-assets-management':
    case 'activos-ti':
    case 'equipos-computo':
    case 'perifericos-accesorios':
    case 'responsivas-ti':
    case 'accesorios-unidades':
    case 'facturas-activos':
    case 'boveda-archivos':
    case 'tokens-seguridad':
      return (
      <PermissionGuard screenKey="Fleet.ItAssetsManagementManagement">
      <ItAssetsManagementView />
      </PermissionGuard>
      );
    case 'equipment-checklists':
    case 'checklists-inspeccion':
    case 'checklists-ejecucion':
    case 'tareas-taller':
    case 'herramientas-taller':
    case 'contenedores-patio':
      return (
      <PermissionGuard screenKey="Fleet.EquipmentChecklistsManagement">
      <EquipmentChecklistsView companyId={companyId} />
      </PermissionGuard>
      );
    case 'fiscal-confronta':
    case 'confronta-imss':
    case 'cedulas-imss':
    case 'ajuste-anual-isr':
    case 'layouts-fiscales':
    case 'xml-cfdi-audits':
      return (
      <PermissionGuard screenKey="Fleet.FiscalConfrontaManagement">
      <FiscalConfrontaView companyId={companyId} />
      </PermissionGuard>
      );
    case 'procurement-payments':
    case 'cxp-abastecimiento':
    case 'autorizacion-compras':
    case 'programacion-pagos':
    case 'dispersion-pagos':
    case 'recepcion-almacen':
      return (
      <PermissionGuard screenKey="Fleet.ProcurementAndPaymentManagement">
      <ProcurementAndPaymentView companyId={companyId} />
      </PermissionGuard>
      );
    case 'extraordinary-expenses-audit':
    case 'gastos-extraordinarios-auditoria':
    case 'recibos-gastos-extraordinarios':
    case 'motivos-cancelacion-auditoria':
    case 'bitacora-liquidacion-eventos':
    case 'reposicion-automatica-fondos':
      return (
      <PermissionGuard screenKey="Fleet.ExtraordinaryExpensesAndCancellationAuditManagement">
      <ExtraordinaryExpensesAndCancellationAuditView companyId={companyId} />
      </PermissionGuard>
      );
    case 'despacho-especializado':
    case 'rutas-especiales':
    case 'retornos-operativos':
    case 'myscania-telemetria':
    case 'unidades-pendientes-liberar':
    case 'reasignacion-bases':
      return (
      <PermissionGuard screenKey="Fleet.SpecializedDispatchFleetTelemetryManagement">
      <SpecializedDispatchFleetTelemetryView companyId={companyId} />
      </PermissionGuard>
      );
    case 'llantas-ciclo-vida':
    case 'renovado-cascos-llantas':
    case 'asignacion-llantas':
    case 'semaforo-llantas':
    case 'inspeccion-llantas':
    case 'almacen-llantas':
      return (
      <PermissionGuard screenKey="Fleet.TireLifecycleAndRetreadManagement">
      <TireLifecycleAndRetreadView />
      </PermissionGuard>
      );
    default:
      return null;
  }
}
