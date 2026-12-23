import React from 'react';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import { lazyNamedView } from './lazyView';
const CommercialAgreementsAndPricingView = lazyNamedView(() => import('../views/CommercialAgreementsAndPricingView'), 'CommercialAgreementsAndPricingView');
const CommercialAgreementsView = lazyNamedView(() => import('../views/CommercialAgreementsView'), 'CommercialAgreementsView');
const CommercialChannelsExecutivesReturnsView = lazyNamedView(() => import('../views/CommercialChannelsExecutivesReturnsView'), 'CommercialChannelsExecutivesReturnsView');
const CommercialCrmView = lazyNamedView(() => import('../views/CommercialCrmView'), 'CommercialCrmView');
const CommercialPortalView = lazyNamedView(() => import('../views/CommercialPortalView'), 'CommercialPortalView');
const CommercialPricingAgreementsView = lazyNamedView(() => import('../views/CommercialPricingAgreementsView'), 'CommercialPricingAgreementsView');
const CommercialPricingView = lazyNamedView(() => import('../views/CommercialPricingView'), 'CommercialPricingView');
const CustomerAgreementView = lazyNamedView(() => import('../views/CustomerAgreementView'), 'CustomerAgreementView');
const CustomerPortalAndFreightTrackingView = lazyNamedView(() => import('../views/CustomerPortalAndFreightTrackingView'), 'CustomerPortalAndFreightTrackingView');
const DealerNetworkAndPricingView = lazyNamedView(() => import('../views/DealerNetworkAndPricingView'), 'DealerNetworkAndPricingView');
const FleetWarrantiesAndDealersView = lazyNamedView(() => import('../views/FleetWarrantiesAndDealersView'), 'FleetWarrantiesAndDealersView');
const FreightCommercialAgreementsView = lazyNamedView(() => import('../views/FreightCommercialAgreementsView'), 'FreightCommercialAgreementsView');
const ProcurementSupplierManagementView = lazyNamedView(() => import('../views/ProcurementSupplierManagementView'), 'ProcurementSupplierManagementView');

export function renderCommercialView(
  currentView: string,
  companyId: number,
  _setCurrentView: (view: string) => void
): React.ReactNode | null {
  switch (currentView) {
    case 'commercial-pricing':
      return (
      <PermissionGuard screenKey="Commercial.CommercialagreementManagement">
      <CommercialAgreementsView companyId={companyId} />
      </PermissionGuard>
      );
    case 'customer-agreements':
    case 'convenios-comerciales':
    case 'agreements':
    case 'Commercial.CommercialAgreementBrowser':
    case 'tarifas-rutas-dinamicas':
    case 'aliados-b1-fletes':
      return (
      <PermissionGuard screenKey="Commercial.CommercialAgreementBrowser">
      <CustomerAgreementView />
      </PermissionGuard>
      );
    case 'commercial-pricing-hub':
    case 'pricing-quotations':
      return (
      <PermissionGuard screenKey="Commercial.CommercialmaneuverrateManagement">
      <CommercialPricingView />
      </PermissionGuard>
      );
    case 'commercial-crm':
    case 'crm':
    case 'customers':
    case 'Commercial.CustomerBrowser':
    case 'cotizador-crm':
    case 'pricing':
    case 'convenios-venta':
    case 'pipeline-comercial':
      return (
      <PermissionGuard screenKey="Commercial.CustomerBrowser">
      <CommercialCrmView companyId={companyId} />
      </PermissionGuard>
      );
    case 'commercial-pricing-agreements':
    case 'pricing-matrix-and-customer-agreements':
    case 'pricing-agreements':
      return (
      <PermissionGuard screenKey="Commercial.CommercialpricingratematrixManagement">
      <CommercialPricingAgreementsView />
      </PermissionGuard>
      );
    case 'procurement-and-suppliers':
    case 'proveedores-adquisiciones':
    case 'listas-precios-compra':
    case 'insumos-repuestos':
    case 'requisiciones-insumos':
    case 'entradas-almacen-directas':
    case 'facturas-proveedores-sat':
      return (
      <PermissionGuard screenKey="Commercial.ProcurementSupplierManagementManagement">
      <ProcurementSupplierManagementView />
      </PermissionGuard>
      );
    case 'commercial-portal':
    case 'b2b-client-vendor-portals':
    case 'b2b-client-vendor-portals-evidence-and-commercial-compliance':
    case 'portales-b2b-comercial':
    case 'evidencias-epod-incidencias':
    case 'directorio-clientes-proveedores':
      return (
      <PermissionGuard screenKey="Commercial.B2bcommercialaccountDashboard">
      <CommercialPortalView />
      </PermissionGuard>
      );
    case 'fleet-warranties-dealers':
    case 'garantias-flota-oem':
    case 'red-distribuidores':
    case 'acuerdos-servicio-sla':
    case 'recuperacion-refacciones':
    case 'cobertura-vins':
      return (
      <PermissionGuard screenKey="Commercial.FleetoemwarrantypolicyManagement">
      <FleetWarrantiesAndDealersView companyId={companyId} />
      </PermissionGuard>
      );
    case 'dealer-network':
    case 'distribuidores':
    case 'transito-unidades':
    case 'prefactura-pedidos':
    case 'convenios-tarifas':
      return (
      <PermissionGuard screenKey="Commercial.DealerNetworkAndPricingManagement">
      <DealerNetworkAndPricingView companyId={companyId} />
      </PermissionGuard>
      );
    case 'freight-commercial-agreements':
    case 'convenios-venta-flete':
    case 'depositos-garantia':
    case 'devoluciones-depositos':
    case 'notas-credito-venta':
    case 'aplicaciones-pago-facturas':
      return (
      <PermissionGuard screenKey="Commercial.FreightCommercialAgreementsManagement">
      <FreightCommercialAgreementsView />
      </PermissionGuard>
      );
    case 'portal-clientes-tracking':
    case 'portal-clientes':
    case 'extranet-embarcadores':
    case 'rastreo-gps-activos':
    case 'bitacora-suat':
    case 'evidencias-pod-cliente':
      return (
      <PermissionGuard screenKey="Commercial.CustomerPortalAndFreightTrackingManagement">
      <CustomerPortalAndFreightTrackingView />
      </PermissionGuard>
      );
    case 'convenios-pricing':
    case 'pricing-cotizador':
    case 'acuerdos-tarifarios':
    case 'tarifas-flete-km':
    case 'tarifario-maniobras':
      return (
      <PermissionGuard screenKey="Commercial.CommercialpricingquotationManagement">
      <CommercialAgreementsAndPricingView />
      </PermissionGuard>
      );
    case 'canales-comerciales':
    case 'canales-venta':
    case 'tipos-devolucion':
    case 'relacion-ejecutivos':
    case 'reporte-comisionistas':
    case 'reporte-remesas':
    case 'control-tarjetas-combustible':
    case 'kilometros-semanales':
    case 'resumen-venta-operador':
    case 'resumen-unidades-negocio':
    case 'commercial-channels':
      return (
      <PermissionGuard screenKey="Commercial.CommercialsaleschannelManagement">
      <CommercialChannelsExecutivesReturnsView />
      </PermissionGuard>
      );
    default:
      return null;
  }
}
