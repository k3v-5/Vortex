import React from 'react';
import { Users, Clock, Receipt, Search, Building, Check } from 'lucide-react';
import {
  useVortexTheme,
  VortexTabs,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
  VortexCheckbox,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { CustomerCreditState, CustomerCreditOperations } from './customerCreditTypes';
import { getCustomerCreditColumns } from './customerCreditColumns';
import { getCustomerAgingColumns } from './customerAgingColumns';
import { getCustomerPaymentColumns } from './customerPaymentColumns';
import {
  CustomerSummary,
  CustomerAgingReportItem,
  CustomerPaymentApplicationItem,
} from '../../types/modular-engine';

interface CustomerCreditTabsProps {
  state: CustomerCreditState;
  operations: CustomerCreditOperations;
}

export const CustomerCreditTabs: React.FC<CustomerCreditTabsProps> = ({ state, operations }) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const {
    activeTab,
    setActiveTab,
    customers,
    searchFilter,
    setSearchFilter,
    onlyBlockedFilter,
    setOnlyBlockedFilter,
    agingReports,
    paymentApplications,
    handleSearch,
    loading,
  } = state;

  const {
    setSelectedCustomerForBlock,
    setShowBlockModal,
    handleViewCustomerInvoices,
    pendingInvoicesForPay,
    payCustomerId,
    payInvoiceId,
    setPayInvoiceId,
    payAmount,
    setPayAmount,
    payMethod,
    setPayMethod,
    payReference,
    setPayReference,
    payNotes,
    setPayNotes,
    handleCustomerSelectForPayment,
    handleApplyPayment,
  } = operations;

  const tabsConfig = [
    {
      id: 'customers',
      label: 'Cartera y Límites de Crédito',
      icon: Users,
      count: customers.length,
    },
    {
      id: 'aging',
      label: 'Antigüedad de Saldos (30/60/90+ Días)',
      icon: Clock,
      count: agingReports.length,
    },
    {
      id: 'payments',
      label: 'Cobranza y Aplicación de Pagos',
      icon: Receipt,
      count: paymentApplications.length,
    },
  ];

  const creditColumns = getCustomerCreditColumns({
    tokens,
    setSelectedCustomerForBlock,
    setShowBlockModal,
    handleViewCustomerInvoices,
  });

  const agingColumns = getCustomerAgingColumns({ tokens });
  const paymentColumns = getCustomerPaymentColumns({ tokens });

  return (
    <div className="space-y-4">
      <VortexTabs
        tabs={tabsConfig}
        activeTab={activeTab}
        onChangeTab={(id) => setActiveTab(id as any)}
      />

      {activeTab === 'customers' && (
        <div className="space-y-4">
          <div
            className="flex flex-col sm:flex-row justify-between items-center gap-4 p-3.5 rounded-[6px] border"
            style={{
              backgroundColor: tokens.bgSurface,
              borderColor: tokens.borderDefault,
            }}
          >
            <div className="flex items-center gap-3 w-full sm:w-auto">
              <div className="w-full sm:w-80">
                <VortexInput
                  leadingIcon={Search}
                  placeholder={t('Buscar por razón social, RFC o código...')}
                  value={searchFilter}
                  onChange={(val) => setSearchFilter(val)}
                  onKeyDown={(e) => e.key === 'Enter' && handleSearch()}
                />
              </div>
              <VortexButton variant="secondary" size="sm" onClick={handleSearch}>
                
                {t('Buscar')}
              </VortexButton>
            </div>

            <VortexCheckbox
              checked={onlyBlockedFilter}
              onChange={(checked) => {
                setOnlyBlockedFilter(checked);
                setTimeout(handleSearch, 50);
              }}
              label="Mostrar únicamente cuentas con Parada de Crédito"
            />
          </div>

          <VortexDataTable<CustomerSummary>
            data={customers}
            rowKey="id"
            emptyMessage="No se encontraron clientes comerciales que coincidan con la búsqueda."
            columns={creditColumns}
          />
        </div>
      )}

      {activeTab === 'aging' && (
        <div className="space-y-4">
          <div
            className="p-3.5 rounded-[6px] border flex items-start gap-3 text-xs"
            style={{
              backgroundColor: tokens.bgElevated,
              borderColor: tokens.borderDefault,
            }}
          >
            <Building className="h-5 w-5 mt-0.5 shrink-0 text-[var(--vtx-semanticCryoText)]" />
            <div style={{ color: tokens.textPrimary }}>
              <p className="font-semibold">
                Monitoreo Dinámico de Antigüedad de Saldos por Empresa:
              </p>
              <p className="text-[11px] mt-0.5" style={{ color: tokens.textSecondary }}>
                Cálculo automatizado de cartera al corriente y vencida por cubos de edad (1 a 30, 31 a 60, 61 a 90 y &gt;90 días). Las recomendaciones de política sugieren gestión de cobranza preventiva, bloqueo de carta porte o escalamiento jurídico inmediato.
              </p>
            </div>
          </div>

          <VortexDataTable<CustomerAgingReportItem>
            data={agingReports}
            rowKey="customerId"
            emptyMessage="No se registran saldos pendientes en la cartera activa."
            columns={agingColumns}
          />
        </div>
      )}

      {activeTab === 'payments' && (
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
          <div
            className="lg:col-span-1 p-4 rounded-[6px] border space-y-4"
            style={{
              backgroundColor: tokens.bgSurface,
              borderColor: tokens.borderDefault,
            }}
          >
            <h3
              className="font-semibold text-sm flex items-center gap-2 border-b pb-3"
              style={{
                borderColor: tokens.borderDefault,
                color: tokens.textPrimary,
              }}
            >
              <Receipt className="h-4 w-4" style={{ color: tokens.accentPrimary }} />
              Aplicar Cobro y Generar Recibo
            </h3>

            <form onSubmit={handleApplyPayment} className="space-y-4 text-xs">
              <div>
                <label className="block font-medium mb-1" style={{ color: tokens.textPrimary }}>
                  Cliente Receptor
                </label>
                <VortexSelect
                  value={payCustomerId.toString()}
                  onChange={(val) => handleCustomerSelectForPayment(Number(val))}
                  options={[
                    { value: '0', label: 'Seleccione un cliente...' },
                    ...customers.map((c) => ({
                      value: c.id.toString(),
                      label: `${c.customerCode} - ${c.legalName}`,
                    })),
                  ]}
                  required
                />
              </div>

              <div>
                <label className="block font-medium mb-1" style={{ color: tokens.textPrimary }}>
                  Factura con Saldo Pendiente
                </label>
                <VortexSelect
                  value={payInvoiceId.toString()}
                  onChange={(val) => {
                    const iid = Number(val);
                    setPayInvoiceId(iid);
                    const selected = pendingInvoicesForPay.find((inv) => inv.invoiceId === iid);
                    if (selected) setPayAmount(selected.pendingBalance);
                  }}
                  options={
                    pendingInvoicesForPay.length === 0
                      ? [{ value: '0', label: 'Sin facturas pendientes para esta cuenta' }]
                      : pendingInvoicesForPay.map((inv) => ({
                          value: inv.invoiceId.toString(),
                          label: `${inv.folio} (Saldo: $${inv.pendingBalance.toLocaleString('en-US', { minimumFractionDigits: 2 })})`,
                        }))
                  }
                  disabled={pendingInvoicesForPay.length === 0}
                  required
                />
              </div>

              <div>
                <label className="block font-medium mb-1" style={{ color: tokens.textPrimary }}>
                  Importe a Aplicar (MXN)
                </label>
                <VortexInput
                  type="number"
                  step="0.01"
                  min="0.01"
                  value={payAmount.toString()}
                  onChange={(val) => setPayAmount(parseFloat(val) || 0)}
                  className="font-bold font-mono"
                  required
                />
              </div>

              <div className="grid grid-cols-2 gap-3">
                <div>
                  <label className="block font-medium mb-1" style={{ color: tokens.textPrimary }}>
                    Forma de Pago SAT
                  </label>
                  <VortexSelect
                    value={payMethod}
                    onChange={(val) => setPayMethod(val)}
                    options={[
                      { value: '03', label: '03 Transferencia electrónica (SPEI)' },
                      { value: '01', label: '01 Efectivo' },
                      { value: '04', label: '04 Tarjeta de crédito' },
                      { value: '17', label: '17 Compensación' },
                    ]}
                  />
                </div>
                <div>
                  <label className="block font-medium mb-1" style={{ color: tokens.textPrimary }}>
                    Referencia / Clave SPEI
                  </label>
                  <VortexInput
                    value={payReference}
                    placeholder="Ej. SPEI-882201"
                    onChange={(val) => setPayReference(val)}
                    className="font-mono"
                  />
                </div>
              </div>

              <div>
                <label className="block font-medium mb-1" style={{ color: tokens.textPrimary }}>
                  Notas de Auditoría / Justificación
                </label>
                <VortexTextarea
                  value={payNotes}
                  onChange={(val) => setPayNotes(val)}
                  placeholder="Notas de aplicación contable o referencia bancaria de tesorería..."
                  rows={2}
                />
              </div>

              <VortexButton
                variant="primary"
                size="md"
                icon={Check}
                onClick={handleApplyPayment}
                loading={loading} disabled={loading || pendingInvoicesForPay.length === 0}
              >
                Aplicar Cobro
              </VortexButton>
            </form>
          </div>

          <div
            className="lg:col-span-2 rounded-[6px] border overflow-hidden flex flex-col"
            style={{
              backgroundColor: tokens.bgSurface,
              borderColor: tokens.borderDefault,
            }}
          >
            <div
              className="p-3 border-b flex justify-between items-center text-xs font-semibold"
              style={{
                backgroundColor: tokens.bgElevated,
                borderColor: tokens.borderDefault,
                color: tokens.textPrimary,
              }}
            >
              Libro de Aplicaciones y Recibos de Cobro ({paymentApplications.length})
            </div>
            <div className="overflow-x-auto flex-1">
              <VortexDataTable<CustomerPaymentApplicationItem>
                data={paymentApplications}
                rowKey="id"
                emptyMessage="No se han registrado aplicaciones de cobro o recibos contables."
                columns={paymentColumns}
              />
            </div>
          </div>
        </div>
      )}
    </div>
  );
};
