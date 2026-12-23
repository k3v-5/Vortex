import React, { useMemo } from 'react';
import {
  Receipt,
  Link,
  FolderLock,
  ShieldCheck,
  Settings,
  Search,
  Upload,
  Plus,
} from 'lucide-react';
import {
  VortexTabs,
  VortexInput,
  VortexSelect,
  VortexDataTable,
  VortexButton,
  VortexSpinner,
 useVortexI18n, } from '../../components/vortex';
import type {
  BillingInvoiceMasterDto,
  BillingOrderLinkDto,
  BillingVaultDocumentDto,
  BillingCancellationRecordDto,
  BillingConceptGroupDto,
  BillingClientFrequencyConfigDto,
} from '../../types/modular-engine';
import type { AdvancedBillingCfdiTabId } from './types';
import {
  createInvoiceColumns,
  pendingOrderColumns,
  vaultDocColumns,
  cancellationColumns,
  conceptGroupColumns,
  clientFrequencyColumns,
  type InvoiceColumnsCallbacks,
} from './advancedBillingColumns';

interface AdvancedBillingTabsProps extends InvoiceColumnsCallbacks {
  activeTab: AdvancedBillingCfdiTabId;
  setActiveTab: (tab: AdvancedBillingCfdiTabId) => void;
  isLoading: boolean;
  searchFilter: string;
  setSearchFilter: (val: string) => void;
  statusFilter: string;
  setStatusFilter: (val: string) => void;
  filteredInvoices: BillingInvoiceMasterDto[];
  pendingOrders: BillingOrderLinkDto[];
  vaultDocs: BillingVaultDocumentDto[];
  cancellations: BillingCancellationRecordDto[];
  conceptGroups: BillingConceptGroupDto[];
  clientFrequencies: BillingClientFrequencyConfigDto[];
  setIsUploadVaultModalOpen: (open: boolean) => void;
  setIsNewGroupModalOpen: (open: boolean) => void;
  setIsNewFrequencyModalOpen: (open: boolean) => void;
}

export const AdvancedBillingTabs: React.FC<AdvancedBillingTabsProps> = ({
  activeTab,
  setActiveTab,
  isLoading,
  searchFilter,
  setSearchFilter,
  statusFilter,
  setStatusFilter,
  filteredInvoices,
  pendingOrders,
  vaultDocs,
  cancellations,
  conceptGroups,
  clientFrequencies,
  setIsUploadVaultModalOpen,
  setIsNewGroupModalOpen,
  setIsNewFrequencyModalOpen,
  onStampInvoice,
  onOpenAddOrdersModal,
  onReleaseInvoice,
  onOpenCancelModal,
}) => {
  const { t } = useVortexI18n();
  const invoiceCols = useMemo(
    () =>
      createInvoiceColumns({
        onStampInvoice,
        onOpenAddOrdersModal,
        onReleaseInvoice,
        onOpenCancelModal,
      }),
    [onStampInvoice, onOpenAddOrdersModal, onReleaseInvoice, onOpenCancelModal]
  );

  return (
    <div className="space-y-4">
      <VortexTabs
        tabs={[
          { id: 'invoices', label: 'Maestro de Facturas CFDI 4.0', icon: Receipt },
          { id: 'preinvoicing', label: 'Pedidos Asociados a Factura', icon: Link },
          { id: 'vault', label: 'Bóveda Fiscal de Ingreso y Egreso', icon: FolderLock },
          { id: 'cancellations', label: 'Auditoría de Cancelaciones SAT', icon: ShieldCheck },
          { id: 'conceptGroups', label: 'Agrupaciones & Términos', icon: Settings },
        ]}
        activeTab={activeTab}
        onChange={(tabId) => setActiveTab(tabId as AdvancedBillingCfdiTabId)}
      />

      {isLoading ? (
        <div className="flex justify-center items-center py-24">
          <VortexSpinner size="lg" />
        </div>
      ) : (
        <>
          {activeTab === 'invoices' && (
            <div className="space-y-4">
              <div className="flex flex-col md:flex-row gap-4 items-center justify-between bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
                <div className="flex items-center gap-3 w-full md:w-auto">
                  <div className="w-full md:w-80">
                    <VortexInput
                      value={searchFilter}
                      onChange={(val) => setSearchFilter(val)}
                      placeholder={t('Buscar folio, cliente, RFC o UUID...')}
                      leadingIcon={Search}
                      size="sm"
                    />
                  </div>
                  <div className="w-48">
                    <VortexSelect
                      value={statusFilter}
                      onChange={(val) => setStatusFilter(val)}
                      options={[
                        { value: 'TODOS', label: 'Todos los Estados' },
                        { value: 'PREFACTURA', label: 'Prefacturas' },
                        { value: 'TIMBRADA', label: 'Timbradas' },
                        { value: 'CANCELADA', label: 'Canceladas' },
                      ]}
                      size="sm"
                    />
                  </div>
                </div>
                <div className="text-xs text-[var(--vtx-textMuted)]">
                  Total mostradas: <span className="font-semibold text-[var(--vtx-textPrimary)]">{filteredInvoices.length}</span> comprobantes
                </div>
              </div>

              <VortexDataTable
                columns={invoiceCols}
                data={filteredInvoices}
                rowKey="id"
                emptyMessage="Genere una nueva prefactura o ajuste los filtros de búsqueda."
              />
            </div>
          )}

          {activeTab === 'preinvoicing' && (
            <div className="space-y-4">
              <div className="flex justify-between items-center bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
                <div>
                  <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">Enlace Operativo de Pedidos a CFDI</h3>
                  <p className="text-xs text-[var(--vtx-textMuted)]">Trazabilidad de cartas porte y viajes facturados por cliente</p>
                </div>
              </div>

              <VortexDataTable
                columns={pendingOrderColumns}
                data={pendingOrders}
                rowKey="id"
                emptyMessage="Genere una prefactura e incluya los números de pedido correspondientes."
              />
            </div>
          )}

          {activeTab === 'vault' && (
            <div className="space-y-4">
              <div className="flex justify-between items-center bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
                <div>
                  <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">Bóveda Fiscal Digital de Ingreso y Egreso</h3>
                  <p className="text-xs text-[var(--vtx-textMuted)]">Repositorio inmutable de comprobantes XML con validación criptográfica</p>
                </div>
                <VortexButton
                  variant="primary"
                  onClick={() => setIsUploadVaultModalOpen(true)}
                  icon={Upload}
                >
                  Subir CFDI a Bóveda
                </VortexButton>
              </div>

              <VortexDataTable
                columns={vaultDocColumns}
                data={vaultDocs}
                rowKey="id"
                emptyMessage="Suba un archivo XML o timbra comprobantes para resguardo automático."
              />
            </div>
          )}

          {activeTab === 'cancellations' && (
            <div className="space-y-4">
              <div className="flex justify-between items-center bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
                <div>
                  <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">Registro Fiscal de Cancelaciones SAT</h3>
                  <p className="text-xs text-[var(--vtx-textMuted)]">Acuses y motivos de cancelación conforme a las directrices del Anexo 20</p>
                </div>
              </div>

              <VortexDataTable
                columns={cancellationColumns}
                data={cancellations}
                rowKey="id"
                emptyMessage="Las cancelaciones de facturas timbradas se auditarán en esta sección."
              />
            </div>
          )}

          {activeTab === 'conceptGroups' && (
            <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
              <div className="space-y-4">
                <div className="flex justify-between items-center bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
                  <div>
                    <h4 className="font-semibold text-[var(--vtx-textPrimary)]">Agrupadores de Conceptos</h4>
                    <p className="text-xs text-[var(--vtx-textMuted)]">Claves SAT 4.0 y retenciones fiscales automáticas</p>
                  </div>
                  <VortexButton
                    variant="secondary"
                    onClick={() => setIsNewGroupModalOpen(true)}
                    icon={Plus}
                  >
                    Nuevo Grupo
                  </VortexButton>
                </div>

                <VortexDataTable
                  columns={conceptGroupColumns}
                  data={conceptGroups}
                  rowKey="id"
                  emptyMessage="No se han registrado agrupadores de conceptos comerciales."
                />
              </div>

              <div className="space-y-4">
                <div className="flex justify-between items-center bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
                  <div>
                    <h4 className="font-semibold text-[var(--vtx-textPrimary)]">Frecuencias de Facturación</h4>
                    <p className="text-xs text-[var(--vtx-textMuted)]">Límites de crédito, días de corte y validación POD</p>
                  </div>
                  <VortexButton
                    variant="secondary"
                    onClick={() => setIsNewFrequencyModalOpen(true)}
                    icon={Plus}
                  >
                    Configurar Cliente
                  </VortexButton>
                </div>

                <VortexDataTable
                  columns={clientFrequencyColumns}
                  data={clientFrequencies}
                  rowKey="id"
                  emptyMessage="No se han configurado periodicidades de facturación por cliente."
                />
              </div>
            </div>
          )}
        </>
      )}
    </div>
  );
};
