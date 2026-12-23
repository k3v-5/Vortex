import React from 'react';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import { lazyNamedView } from './lazyView';
const AdvancedBillingCfdiView = lazyNamedView(() => import('../views/AdvancedBillingCfdiView'), 'AdvancedBillingCfdiView');
const AdvancedBillingMasterReconciliationView = lazyNamedView(() => import('../views/AdvancedBillingMasterReconciliationView'), 'AdvancedBillingMasterReconciliationView');
const BillingAndCartaPorteView = lazyNamedView(() => import('../views/BillingAndCartaPorteView'), 'BillingAndCartaPorteView');
const BillingAndCfdiView = lazyNamedView(() => import('../views/BillingAndCfdiView'), 'BillingAndCfdiView');
const BillingAndSatPaymentView = lazyNamedView(() => import('../views/BillingAndSatPaymentView'), 'BillingAndSatPaymentView');
const CartaPorte31View = lazyNamedView(() => import('../views/CartaPorte31View'), 'CartaPorte31View');
const CartaPorteAddendaView = lazyNamedView(() => import('../views/CartaPorteAddendaView'), 'CartaPorteAddendaView');
const CfdiCartaPorteView = lazyNamedView(() => import('../views/CfdiCartaPorteView'), 'CfdiCartaPorteView');
const CreditNoteAndRepView = lazyNamedView(() => import('../views/CreditNoteAndRepView'), 'CreditNoteAndRepView');
const CustomerPaymentRepView = lazyNamedView(() => import('../views/CustomerPaymentRepView'), 'CustomerPaymentRepView');
const FreightBillingView = lazyNamedView(() => import('../views/FreightBillingView'), 'FreightBillingView');
const OperatorCompensationView = lazyNamedView(() => import('../views/OperatorCompensationView'), 'OperatorCompensationView');

export function renderBillingView(
  currentView: string,
  companyId: number,
  _setCurrentView: (view: string) => void
): React.ReactNode | null {
  switch (currentView) {
    case 'billing':
    case 'facturacion':
    case 'invoices':
    case 'Billing.CfdiInvoiceBrowser':
      return (
      <PermissionGuard screenKey="Billing.CfdiInvoiceBrowser">
      <BillingAndCartaPorteView companyId={companyId} />
      </PermissionGuard>
      );
    case 'reporte-facturacion':
    case 'Billing.BillingReportBrowser':
      return (
      <PermissionGuard screenKey="Billing.BillingReportBrowser">
      <BillingAndCartaPorteView companyId={companyId} />
      </PermissionGuard>
      );
    case 'carta-porte-addendas':
      return (
      <PermissionGuard screenKey="Billing.CartaportedocumentManagement">
      <CartaPorteAddendaView />
      </PermissionGuard>
      );
    case 'carta-porte-31':
      return (
      <PermissionGuard screenKey="Billing.Cartaporte31comprobanteManagement">
      <CartaPorte31View companyId={companyId} />
      </PermissionGuard>
      );
    case 'billing-cfdi':
    case 'billing-cfdi40':
    case 'cfdi-sat-retentions':
      return (
      <PermissionGuard screenKey="Billing.BillingAndCfdiManagement">
      <BillingAndCfdiView companyId={companyId} />
      </PermissionGuard>
      );
    case 'customer-payment-applications':
    case 'customer-payment-rep':
    case 'complemento-pago-rep':
    case 'payment-complements':
    case 'Billing.PaymentComplementBrowser':
      return (
      <PermissionGuard screenKey="Billing.PaymentComplementBrowser">
      <CustomerPaymentRepView />
      </PermissionGuard>
      );
    case 'operator-compensation':
    case 'tabuladores-operador':
    case 'matriz-sueldo-operador':
    case 'convenios-operador':
    case 'sua-movimientos-operador':
      return (
      <PermissionGuard screenKey="Billing.OperatorwagescaleOperatorwagematrixruleManagement">
      <OperatorCompensationView companyId={companyId} />
      </PermissionGuard>
      );
    case 'freight-billing-and-stamping':
    case 'freight-billing-hub':
    case 'freight-billing':
    case 'billing-hub':
      return (
      <PermissionGuard screenKey="Billing.FreightinvoiceBrowser">
      <FreightBillingView companyId={companyId} />
      </PermissionGuard>
      );
    case 'credit-notes-rep':
    case 'credit-notes':
    case 'rep-payment-complements':
    case 'Billing.CreditNoteBrowser':
      return (
      <PermissionGuard screenKey="Billing.CreditNoteBrowser">
      <CreditNoteAndRepView companyId={companyId} />
      </PermissionGuard>
      );
    case 'cfdi-carta-porte':
    case 'carta-porte-siniestros':
    case 'cartas-porte':
      return (
      <PermissionGuard screenKey="Billing.Cartaporte31comprobanteManagement">
      <CfdiCartaPorteView companyId={companyId} />
      </PermissionGuard>
      );
    case 'advanced-billing-cfdi':
    case 'facturacion-cfdi-40':
    case 'boveda-fiscal':
    case 'prefacturacion-pedidos':
    case 'cancelaciones-sat':
      return (
      <PermissionGuard screenKey="Billing.AdvancedBillingCfdiManagement">
      <AdvancedBillingCfdiView />
      </PermissionGuard>
      );
    case 'billing-sat':
    case 'billing-sat-payments':
    case 'notas-credito-cargo':
    case 'conceptos-facturacion':
    case 'formas-pago-sat':
    case 'cancelaciones-fiscales':
      return (
      <PermissionGuard screenKey="Billing.BillingconceptcatalogitemManagement">
      <BillingAndSatPaymentView />
      </PermissionGuard>
      );
    case 'facturacion-master':
    case 'carga-xml-cfdi':
    case 'monitoreo-doctos-pendientes':
    case 'conciliacion-pagos':
    case 'notas-cargo':
    case 'frecuencia-facturacion':
      return (
      <PermissionGuard screenKey="Billing.AdvancedbillingmasterinvoiceBrowser">
      <AdvancedBillingMasterReconciliationView />
      </PermissionGuard>
      );
    default:
      return null;
  }
}
