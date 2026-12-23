import React from 'react';
import {
  Receipt,
  FileText,
  CalendarCheck2,
  Layers,
  Plus,
  CheckCircle2,
} from 'lucide-react';
import {
  useVortexTheme,
  useVortexI18n,
  VortexTabs,
  VortexSelect,
  VortexButton,
  VortexDataTable,
  VortexStatusBadge,
} from '../../components/vortex';
import {
  VendorInvoiceItem,
  VendorContraReciboDto,
  VendorPaymentScheduleItem,
} from '../../types/modular-engine';
import { AccountsPayableState, AccountsPayableTab } from './useAccountsPayableState';

export interface AccountsPayableTabsProps {
  state: AccountsPayableState;
  invoiceColumns: any[];
  scheduleColumns: any[];
}

export const AccountsPayableTabs: React.FC<AccountsPayableTabsProps> = ({
  state,
  invoiceColumns,
  scheduleColumns,
}) => {
  const { tokens } = useVortexTheme();
  const { t } = useVortexI18n();

  const {
    activeTab,
    setActiveTab,
    invoices,
    contrarecibos,
    schedules,
    statusFilter,
    setStatusFilter,
    setShowContraReciboModal,
    setShowScheduleModal,
    setSelectedContraReciboForAuth,
    setShowAuthorizeModal,
  } = state;

  const tabsConfig = [
    {
      id: 'invoices',
      label: t('accountsPayable.tabs.invoices', 'Facturas de Proveedores (CFDI 4.0)'),
      icon: Receipt,
      count: invoices.length,
    },
    {
      id: 'contrarecibos',
      label: t('accountsPayable.tabs.contrarecibos', 'Control de Contra-Recibos'),
      icon: FileText,
      count: contrarecibos.length,
    },
    {
      id: 'schedules',
      label: t('accountsPayable.tabs.schedules', 'Lotes de Dispersión SPEI'),
      icon: CalendarCheck2,
      count: schedules.length,
    },
  ];

  return (
    <div className="space-y-4">
      <VortexTabs
        tabs={tabsConfig}
        activeTab={activeTab}
        onChangeTab={(id) => setActiveTab(id as AccountsPayableTab)}
      />

      {activeTab === 'invoices' && (
        <div className="space-y-4">
          <div
            className="flex flex-col sm:flex-row items-center justify-between gap-3 p-3.5 rounded-[6px] border"
            style={{
              backgroundColor: tokens.bgSurface,
              borderColor: tokens.borderDefault,
            }}
          >
            <div className="flex items-center gap-2 text-xs" style={{ color: tokens.textSecondary }}>
              <span>{t('common.filterByStatus', 'Filtrar por Estatus:')}</span>
              <VortexSelect
                value={statusFilter}
                onChange={(val) => setStatusFilter(val)}
                options={[
                  { value: 'ALL', label: t('common.allStatuses', 'Todos los Estatus') },
                  { value: 'VALIDADA_SAT', label: 'Validada SAT' },
                  { value: 'EN_CONTRARECIBO', label: 'En Contra-Recibo' },
                  { value: 'RECHAZADA_DISCREPANCIA', label: 'Discrepancia (Rechazada)' },
                  { value: 'PAGADA', label: 'Pagada / Liquidada' },
                ]}
              />
            </div>

            <VortexButton
              variant="primary"
              icon={Layers}
              size="sm"
              onClick={() => setShowContraReciboModal(true)}
            >
              {t('accountsPayable.generateContrarecibo', 'Generar Contra-Recibo')}
            </VortexButton>
          </div>

          <VortexDataTable<VendorInvoiceItem>
            data={invoices}
            rowKey={(inv) => inv.id}
            emptyMessage={t('accountsPayable.noInvoices', 'No se encontraron facturas que coincidan con el filtro seleccionado.')}
            columns={invoiceColumns}
          />
        </div>
      )}

      {activeTab === 'contrarecibos' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <h3 className="text-sm font-semibold flex items-center gap-2" style={{ color: tokens.textPrimary }}>
              <FileText className="w-4 h-4" style={{ color: tokens.accentPrimary }} />
              {t('accountsPayable.issuedContrarecibos', 'Contra-Recibos Emitidos Pendientes de Pago')}
            </h3>
            <VortexButton
              variant="primary"
              icon={Plus}
              size="sm"
              onClick={() => setShowContraReciboModal(true)}
            >
              {t('accountsPayable.issueContrarecibo', '+ Emitir Contra-Recibo')}
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {contrarecibos.length === 0 ? (
              <div
                className="col-span-full p-8 text-center rounded-[6px] border text-xs"
                style={{
                  backgroundColor: tokens.bgSurface,
                  borderColor: tokens.borderDefault,
                  color: tokens.textSecondary,
                }}
              >
                {t('accountsPayable.noContrarecibos', 'No hay contra-recibos emitidos para esta empresa.')}
              </div>
            ) : (
              contrarecibos.map((cr: VendorContraReciboDto) => (
                <div
                  key={cr.id}
                  className="border rounded-[6px] p-4 flex flex-col justify-between space-y-3"
                  style={{
                    backgroundColor: tokens.bgSurface,
                    borderColor: tokens.borderDefault,
                  }}
                >
                  <div>
                    <div className="flex items-start justify-between gap-2 mb-2">
                      <div>
                        <span
                          className="text-xs font-mono font-bold px-2 py-0.5 rounded-[4px]"
                          style={{
                            backgroundColor: tokens.bgElevated,
                            color: tokens.accentPrimary,
                            border: `1px solid ${tokens.borderDefault}`,
                          }}
                        >
                          {cr.folio}
                        </span>
                        <h4 className="font-semibold text-sm mt-2" style={{ color: tokens.textPrimary }}>
                          {cr.vendorLegalName}
                        </h4>
                        <span className="text-xs font-mono" style={{ color: tokens.textSecondary }}>
                          {cr.vendorRfc}
                        </span>
                      </div>
                      <VortexStatusBadge
                        status={cr.status}
                        size="sm"
                      />
                    </div>

                    <div
                      className="p-3 rounded-[6px] border space-y-1 text-xs"
                      style={{
                        backgroundColor: tokens.bgElevated,
                        borderColor: tokens.borderDefault,
                      }}
                    >
                      <div className="flex justify-between" style={{ color: tokens.textSecondary }}>
                        <span>{t('accountsPayable.invoicesCovered', 'Facturas Amparadas:')}</span>
                        <strong style={{ color: tokens.textPrimary }}>{cr.totalInvoicesCount} factura(s)</strong>
                      </div>
                      <div className="flex justify-between" style={{ color: tokens.textSecondary }}>
                        <span>{t('accountsPayable.receivedDate', 'Fecha Recepción:')}</span>
                        <span className="font-mono" style={{ color: tokens.textPrimary }}>
                          {new Date(cr.receptionDateUtc).toLocaleDateString()}
                        </span>
                      </div>
                      <div className="flex justify-between" style={{ color: tokens.textSecondary }}>
                        <span>{t('accountsPayable.scheduledPayment', 'Pago Programado:')}</span>
                        <span className="font-mono font-semibold" style={{ color: tokens.semanticOkText }}>
                          {new Date(cr.scheduledPaymentDateUtc).toLocaleDateString()}
                        </span>
                      </div>
                      <div
                        className="flex justify-between pt-1 border-t text-xs"
                        style={{ borderColor: tokens.borderDefault }}
                      >
                        <span style={{ color: tokens.textSecondary }}>{t('accountsPayable.totalAmount', 'Importe Total:')}</span>
                        <strong className="font-mono text-sm" style={{ color: tokens.textPrimary }}>
                          ${cr.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN
                        </strong>
                      </div>
                    </div>

                    {cr.items && cr.items.length > 0 && (
                      <div className="mt-3">
                        <span className="text-[11px] font-semibold uppercase" style={{ color: tokens.textSecondary }}>
                          {t('accountsPayable.invoicesCovered', 'Facturas Amparadas:')}
                        </span>
                        <div className="space-y-1 mt-1">
                          {cr.items.map((it) => (
                            <div
                              key={it.id}
                              className="text-xs p-1.5 rounded flex justify-between items-center font-mono"
                              style={{
                                backgroundColor: tokens.bgElevated,
                                color: tokens.textPrimary,
                              }}
                            >
                              <span>{it.invoiceSeries ? `${it.invoiceSeries}-${it.invoiceFolio}` : it.invoiceFolio}</span>
                              <span className="font-semibold" style={{ color: tokens.accentPrimary }}>
                                ${it.amountToPay.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                              </span>
                            </div>
                          ))}
                        </div>
                      </div>
                    )}
                  </div>

                  <div
                    className="pt-3 border-t flex items-center justify-between text-xs"
                    style={{ borderColor: tokens.borderDefault }}
                  >
                    <span style={{ color: tokens.textSecondary }}>
                      {cr.authorizedBy ? `Auth: ${cr.authorizedBy}` : `Rec: ${cr.receivedBy}`}
                    </span>
                    {cr.status === 'EMITIDO' && (
                      <VortexButton
                        variant="primary"
                        size="xs"
                        icon={CheckCircle2}
                        onClick={() => {
                          setSelectedContraReciboForAuth(cr);
                          setShowAuthorizeModal(true);
                        }}
                      >
                        {t('accountsPayable.authorizePayment', 'Autorizar Pago')}
                      </VortexButton>
                    )}
                  </div>
                </div>
              ))
            )}
          </div>
        </div>
      )}

      {activeTab === 'schedules' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <h3 className="text-sm font-semibold flex items-center gap-2" style={{ color: tokens.textPrimary }}>
              <CalendarCheck2 className="w-4 h-4" style={{ color: tokens.accentPrimary }} />
              {t('accountsPayable.speiBatches', 'Lotes de Dispersión SPEI')}
            </h3>
            <VortexButton
              variant="primary"
              icon={Plus}
              size="sm"
              onClick={() => setShowScheduleModal(true)}
            >
              {t('accountsPayable.scheduleSpei', '+ Programar Lote SPEI')}
            </VortexButton>
          </div>

          <VortexDataTable<VendorPaymentScheduleItem>
            data={schedules}
            rowKey={(sch) => sch.id}
            emptyMessage={t('accountsPayable.noSchedules', 'No hay lotes de dispersión programados para esta empresa.')}
            columns={scheduleColumns}
          />
        </div>
      )}
    </div>
  );
};
