import React from 'react';
import {
  Search,
  CheckCircle2,
  DollarSign,
  Link as LinkIcon,
  Layers,
  ArrowRightLeft,
  Calendar,
  FileCheck,
} from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell,
  VortexTabs,
  VortexEnterpriseDataGrid,
  VortexSpinner,
  VortexEmptyState,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import type { VortexThemeTokens } from '../../components/vortex';
import type { VortexGridColumnConfig } from '../../components/vortex/VortexEnterpriseDataGrid';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import { LookupPicker } from '../../components/modular/LookupPicker';
import type { VendorPayableInvoiceDto } from '../../types/modular-engine';
import type { VendorAccountsPayableState } from './useVendorAccountsPayableState';

interface VendorAccountsPayableTabsProps {
  state: VendorAccountsPayableState;
  tokens: VortexThemeTokens;
  columns: VortexGridColumnConfig<VendorPayableInvoiceDto>[];
  companyId: number;
}

export const VendorAccountsPayableTabs: React.FC<VendorAccountsPayableTabsProps> = ({
  state,
  tokens,
  columns,
  companyId,
}) => {
  const { t } = useVortexI18n();
  const {
    activeTab,
    setActiveTab,
    invoices,
    loading,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    agingSummary,
    setSelectedInvoice,
    setLinkTripForm,
    setIsLinkTripOpen,
    setMatchPoForm,
    setIsMatchPoOpen,
    setPaymentForm,
    setIsApplyPaymentOpen,
    setNettingForm,
    setIsNettingOpen,
  } = state;

  return (
    <>
      <VortexTabs
        activeTab={activeTab}
        onChange={(k) => setActiveTab(k as typeof activeTab)}
        tabs={[
          { id: 'invoices', label: 'Catálogo de Facturas CXP', icon: FileCheck },
          { id: 'matching', label: 'Conciliación 3-Way & Viajes', icon: LinkIcon },
          { id: 'payments', label: 'Aplicación de Pagos y Neteo', icon: DollarSign },
          { id: 'aging', label: 'Antigüedad de Saldos', icon: Calendar },
          { id: 'browsers', label: 'Reportes y Consultas Dinámicas', icon: Layers },
          { id: 'lookups', label: 'Selectores de Catálogo', icon: Search },
        ]}
      />

      {activeTab === 'invoices' && (
        <VortexBlockShell businessRulesKey="fleet" title={t('Facturas de Proveedores Registradas')} tokens={tokens}>
          <div className="flex flex-col sm:flex-row gap-4 mb-4">
            <div className="flex-1">
              <VortexInput
                placeholder={t('Buscar por folio, RFC o proveedor...')}
                value={searchTerm}
                onChange={(val) => setSearchTerm(val)}
                icon={Search}
              />
            </div>
            <VortexSelect
              value={statusFilter}
              onChange={(val) => setStatusFilter(val)}
              options={[
                { value: '', label: 'Todos los Estatus' },
                { value: 'REGISTERED', label: 'Registrada' },
                { value: 'VALIDATED', label: 'Validada' },
                { value: 'AUTHORIZED', label: 'Autorizada' },
                { value: 'PARTIALLY_PAID', label: 'Pago Parcial' },
                { value: 'PAID', label: 'Pagada' },
                { value: 'REJECTED', label: 'Rechazada' },
              ]}
            />
          </div>

          {loading ? (
            <div className="py-12 flex justify-center">
              <VortexSpinner size="lg" />
            </div>
          ) : invoices.length === 0 ? (
            <VortexEmptyState
              title={t('No se encontraron facturas')}
              description="No hay facturas de proveedor registradas para los filtros seleccionados."
            />
          ) : (
            <VortexEnterpriseDataGrid
              columns={columns}
              data={invoices}
              rowKey="id"
              tokens={tokens}
            />
          )}
        </VortexBlockShell>
      )}

      {activeTab === 'matching' && (
        <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
          <VortexBlockShell title={t('Asociación a Viajes y Fletes de Terceros')} tokens={tokens}>
            <p className="text-sm mb-4" style={{ color: tokens.textMuted }}>
              Vincule facturas de permisionarios o gastos de diésel foráneo contra órdenes de asignación de flota.
            </p>
            <div className="space-y-4">
              {invoices.filter((i) => i.currentBalance > 0).slice(0, 5).map((inv) => (
                <div key={inv.id} className="p-4 rounded-lg border flex justify-between items-center" style={{ borderColor: tokens.borderDefault }}>
                  <div>
                    <div className="font-semibold text-sm" style={{ color: tokens.textPrimary }}>
                      {inv.invoiceSeries}-{inv.invoiceFolio} &middot; {inv.vendorName}
                    </div>
                    <div className="text-xs" style={{ color: tokens.textMuted }}>
                      Saldo: ${inv.currentBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {inv.currency}
                      {inv.linkedTripsCount > 0 && ` &middot; ${inv.linkedTripsCount} viaje(s) asociado(s)`}
                    </div>
                  </div>
                  <VortexButton
                    size="sm"
                    variant="secondary"
                    onClick={() => {
                      setSelectedInvoice(inv);
                      setLinkTripForm((prev) => ({ ...prev, invoiceId: inv.id, allocatedAmount: inv.currentBalance }));
                      setIsLinkTripOpen(true);
                    }}
                  >
                    <LinkIcon className="w-3.5 h-3.5 mr-1.5" />
                    Asociar Viaje
                  </VortexButton>
                </div>
              ))}
            </div>
          </VortexBlockShell>

          <VortexBlockShell title={t('3-Way Match contra Órdenes de Compra')} tokens={tokens}>
            <p className="text-sm mb-4" style={{ color: tokens.textMuted }}>
              Conciliación tripartita de Factura vs Orden de Compra y Recepción de Almacén de Refacciones.
            </p>
            <div className="space-y-4">
              {invoices.filter((i) => i.currentBalance > 0).slice(0, 5).map((inv) => (
                <div key={inv.id} className="p-4 rounded-lg border flex justify-between items-center" style={{ borderColor: tokens.borderDefault }}>
                  <div>
                    <div className="font-semibold text-sm" style={{ color: tokens.textPrimary }}>
                      {inv.invoiceSeries}-{inv.invoiceFolio} &middot; {inv.vendorName}
                    </div>
                    <div className="text-xs" style={{ color: tokens.textMuted }}>
                      Monto: ${inv.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                      {inv.matchedOrdersCount > 0 && ` &middot; OC Conciliada`}
                    </div>
                  </div>
                  <VortexButton
                    size="sm"
                    variant="secondary"
                    onClick={() => {
                      setSelectedInvoice(inv);
                      setMatchPoForm((prev) => ({ ...prev, invoiceId: inv.id, matchedAmount: inv.totalAmount }));
                      setIsMatchPoOpen(true);
                    }}
                  >
                    <CheckCircle2 className="w-3.5 h-3.5 mr-1.5" />
                    Conciliar OC
                  </VortexButton>
                </div>
              ))}
            </div>
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'payments' && (
        <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
          <VortexBlockShell title={t('Dispersión y Aplicación de Pagos')} tokens={tokens}>
            <p className="text-sm mb-4" style={{ color: tokens.textMuted }}>
              Amortice saldos pendientes de facturas de proveedores mediante transferencia bancaria o cheques.
            </p>
            <div className="space-y-4">
              {invoices.filter((i) => i.currentBalance > 0).slice(0, 5).map((inv) => (
                <div key={inv.id} className="p-4 rounded-lg border flex justify-between items-center" style={{ borderColor: tokens.borderDefault }}>
                  <div>
                    <div className="font-semibold text-sm" style={{ color: tokens.textPrimary }}>
                      {inv.invoiceFolio} &middot; {inv.vendorName}
                    </div>
                    <div className="text-xs font-mono font-bold" style={{ color: tokens.semanticWarnText }}>
                      Saldo: ${inv.currentBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                    </div>
                  </div>
                  <VortexButton
                    size="sm"
                    variant="primary"
                    onClick={() => {
                      setSelectedInvoice(inv);
                      setPaymentForm((prev) => ({ ...prev, invoiceId: inv.id, appliedAmount: inv.currentBalance }));
                      setIsApplyPaymentOpen(true);
                    }}
                  >
                    <DollarSign className="w-3.5 h-3.5 mr-1.5" />
                    Aplicar Pago
                  </VortexButton>
                </div>
              ))}
            </div>
          </VortexBlockShell>

          <VortexBlockShell title={t('Neteo y Compensación de Cartera (CXC vs CXP)')} tokens={tokens}>
            <p className="text-sm mb-4" style={{ color: tokens.textMuted }}>
              Compense saldos recíprocos entre facturas de clientes (fletes) y proveedores de insumos/servicios.
            </p>
            <div className="space-y-4">
              {invoices.filter((i) => i.currentBalance > 0).slice(0, 5).map((inv) => (
                <div key={inv.id} className="p-4 rounded-lg border flex justify-between items-center" style={{ borderColor: tokens.borderDefault }}>
                  <div>
                    <div className="font-semibold text-sm" style={{ color: tokens.textPrimary }}>
                      {inv.invoiceFolio} &middot; {inv.vendorName}
                    </div>
                    <div className="text-xs" style={{ color: tokens.textMuted }}>
                      Saldo CXP disponible: ${inv.currentBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                    </div>
                  </div>
                  <VortexButton
                    size="sm"
                    variant="secondary"
                    onClick={() => {
                      setSelectedInvoice(inv);
                      setNettingForm((prev) => ({
                        ...prev,
                        vendorPayableInvoiceId: inv.id,
                        nettingAmount: inv.currentBalance,
                        customerRfc: inv.vendorRfc,
                        customerName: inv.vendorName,
                      }));
                      setIsNettingOpen(true);
                    }}
                  >
                    <ArrowRightLeft className="w-3.5 h-3.5 mr-1.5" />
                    Netear Cartera
                  </VortexButton>
                </div>
              ))}
            </div>
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'aging' && agingSummary && (
        <div className="space-y-6">
          <VortexBlockShell title={t('Antigüedad de Pasivos y Vencimientos')} tokens={tokens}>
            <div className="grid grid-cols-1 sm:grid-cols-5 gap-4 my-4">
              <div className="p-4 rounded-lg border text-center" style={{ borderColor: tokens.borderDefault }}>
                <div className="text-xs" style={{ color: tokens.textMuted }}>Al Corriente (No Vencido)</div>
                <div className="text-lg font-bold font-mono mt-1" style={{ color: tokens.semanticOkText }}>
                  ${agingSummary.currentNotDueAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </div>
              </div>
              <div className="p-4 rounded-lg border text-center" style={{ borderColor: tokens.borderDefault }}>
                <div className="text-xs" style={{ color: tokens.textMuted }}>Vencido 1 a 30 Días</div>
                <div className="text-lg font-bold font-mono mt-1" style={{ color: tokens.semanticWarnText }}>
                  ${agingSummary.overdue1To30Days.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </div>
              </div>
              <div className="p-4 rounded-lg border text-center" style={{ borderColor: tokens.borderDefault }}>
                <div className="text-xs" style={{ color: tokens.textMuted }}>Vencido 31 a 60 Días</div>
                <div className="text-lg font-bold font-mono mt-1" style={{ color: tokens.semanticWarnText }}>
                  ${agingSummary.overdue31To60Days.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </div>
              </div>
              <div className="p-4 rounded-lg border text-center" style={{ borderColor: tokens.borderDefault }}>
                <div className="text-xs" style={{ color: tokens.textMuted }}>Vencido 61 a 90 Días</div>
                <div className="text-lg font-bold font-mono mt-1" style={{ color: tokens.semanticCritText }}>
                  ${agingSummary.overdue61To90Days.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </div>
              </div>
              <div className="p-4 rounded-lg border text-center" style={{ borderColor: tokens.borderDefault }}>
                <div className="text-xs" style={{ color: tokens.textMuted }}>Vencido Más de 90 Días</div>
                <div className="text-lg font-bold font-mono mt-1" style={{ color: tokens.semanticCritText }}>
                  ${agingSummary.overdueMoreThan90Days.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </div>
              </div>
            </div>
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'browsers' && (
        <div className="space-y-6">
          <VortexBlockShell title="Reportes Modulares de Cuentas por Pagar" tokens={tokens}>
            <DynamicBrowserGrid
              browserKey="brw-facturas-cxp"
              companyId={companyId}
            />
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'lookups' && (
        <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
          <VortexBlockShell title="Selector de Facturas CXP" tokens={tokens}>
            <LookupPicker
              lookupKey="pick-facturas-cxp"
              companyId={companyId}
              label="Factura CXP Pendiente"
              onSelect={() => {}}
            />
          </VortexBlockShell>
          <VortexBlockShell title="Selector de Neteo Cliente-Proveedor" tokens={tokens}>
            <LookupPicker
              lookupKey="pick-factura-neteo-cliente-proveedor"
              companyId={companyId}
              label="Factura para Compensación de Cartera"
              onSelect={() => {}}
            />
          </VortexBlockShell>
        </div>
      )}
    </>
  );
};
