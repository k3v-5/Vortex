import React, { useMemo } from 'react';
import {
  VendorTaxInvoiceDto,
} from '../../types/modular-engine';
import {
  VortexTabs,
  VortexInput,
  VortexSelect,
  VortexButton,
  VortexDataTable,
  VortexDataTableColumn,
 useVortexI18n, } from '../../components/vortex';
import {
  Receipt,
  ShieldAlert,
  Truck,
  Key,
  Layers,
  CheckCircle2,
  XCircle,
} from 'lucide-react';
import { VendorInvoicingState, InvoicingTabType } from './useVendorInvoicingState';

interface VendorInvoicingTabsProps {
  state: VendorInvoicingState;
  vaultColumns: VortexDataTableColumn<VendorTaxInvoiceDto>[];
  batchPostColumns: VortexDataTableColumn<VendorTaxInvoiceDto>[];
}

export const VendorInvoicingTabs: React.FC<VendorInvoicingTabsProps> = ({
  state,
  vaultColumns,
  batchPostColumns,
}) => {
  const { t } = useVortexI18n();
  const {
    activeTab,
    setActiveTab,
    invoices,
    searchTerm,
    setSearchTerm,
    categoryFilter,
    setCategoryFilter,
    satStatusFilter,
    setSatStatusFilter,
    approvalStatusFilter,
    setApprovalStatusFilter,
    selectedInvoiceIds,
    setSelectedInvoiceIds,
    setSelectedInvoice,
    setApprovalForm,
    setShowApprovalModal,
    setCarrierComplementForm,
    setShowCarrierComplementModal,
    setShowBatchPostModal,
  } = state;

  const filteredInvoices = useMemo(() => {
    return invoices.filter((inv) => {
      const matchesSearch =
        inv.internalFolio.toLowerCase().includes(searchTerm.toLowerCase()) ||
        inv.invoiceFolio.toLowerCase().includes(searchTerm.toLowerCase()) ||
        inv.fiscalUuid.toLowerCase().includes(searchTerm.toLowerCase()) ||
        inv.vendorLegalName.toLowerCase().includes(searchTerm.toLowerCase()) ||
        inv.vendorRfc.toLowerCase().includes(searchTerm.toLowerCase());

      const matchesApproval = approvalStatusFilter ? inv.approvalStatus === approvalStatusFilter : true;
      return matchesSearch && matchesApproval;
    });
  }, [invoices, searchTerm, approvalStatusFilter]);

  const pendingApprovalInvoices = useMemo(
    () => invoices.filter((inv) => inv.approvalStatus === 'PendienteRevision' || inv.approvalStatus === 'EnAprobacion'),
    [invoices]
  );

  const carrierInvoices = useMemo(
    () =>
      invoices.filter(
        (inv) =>
          inv.expenseCategory === 'FletePermisionarioTercero' ||
          inv.expenseCategory === 'ManiobrasYPensiones' ||
          inv.carrierComplements.length > 0
      ),
    [invoices]
  );

  const selectAllApproved = () => {
    const approvedIds = filteredInvoices
      .filter((i) => i.approvalStatus === 'Aprobada' && !i.accountingJournalEntryFolio)
      .map((i) => i.id);
    setSelectedInvoiceIds(approvedIds);
  };

  const tabItems = useMemo(
    () => [
      { id: 'vault', label: `Bóveda Fiscal CFDI (${filteredInvoices.length})`, icon: Receipt },
      { id: 'approvals', label: `Bandeja de Autorización (${pendingApprovalInvoices.length})`, icon: Key },
      { id: 'batchPosting', label: 'Contabilización Masiva CXP', icon: Layers },
      { id: 'carrierComplements', label: `Complementos Carta Porte (${carrierInvoices.length})`, icon: Truck },
      { id: 'auditAndCancellation', label: 'Auditoría 69-B & Cancelaciones', icon: ShieldAlert },
    ],
    [filteredInvoices.length, pendingApprovalInvoices.length, carrierInvoices.length]
  );

  return (
    <div className="space-y-4">
      <VortexTabs
        tabs={tabItems}
        activeTab={activeTab}
        onChange={(tabId) => setActiveTab(tabId as InvoicingTabType)}
      />

      {activeTab === 'vault' && (
        <div className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-4 gap-3 bg-[var(--vtx-bgSurface)] p-3 rounded-2xl border border-[var(--vtx-borderDefault)]">
            <VortexInput
              label="Buscar por folio, UUID, proveedor o RFC"
              value={searchTerm}
              onChange={setSearchTerm}
              placeholder={t('Escriba para filtrar...')}
            />
            <VortexSelect
              label="Categoría de Gasto"
              value={categoryFilter}
              onChange={setCategoryFilter}
              options={[
                { value: '', label: 'Todas las categorías' },
                { value: 'CombustibleDiesel', label: 'Combustible Diesel' },
                { value: 'RefaccionesTaller', label: 'Refacciones Taller' },
                { value: 'FletePermisionarioTercero', label: 'Flete Permisionario Tercero' },
                { value: 'ManiobrasYPensiones', label: 'Maniobras y Pensiones' },
                { value: 'CasetasPeajeIAVE', label: 'Casetas Peaje IAVE' },
                { value: 'ServiciosAdministrativos', label: 'Servicios Administrativos' },
              ]}
            />
            <VortexSelect
              label={t('Estatus SAT')}
              value={satStatusFilter}
              onChange={setSatStatusFilter}
              options={[
                { value: '', label: 'Todos los estatus SAT' },
                { value: 'Vigente', label: 'Vigente' },
                { value: 'Cancelado', label: 'Cancelado' },
                { value: 'PendienteValidacion', label: 'Pendiente Validación' },
                { value: 'RechazadoListaNegra69B', label: 'Rechazado Lista Negra 69-B' },
              ]}
            />
            <VortexSelect
              label="Estatus Aprobación CXP"
              value={approvalStatusFilter}
              onChange={setApprovalStatusFilter}
              options={[
                { value: '', label: 'Todos los estatus' },
                { value: 'PendienteRevision', label: 'Pendiente Revisión' },
                { value: 'EnAprobacion', label: 'En Aprobación' },
                { value: 'Aprobada', label: 'Aprobada' },
                { value: 'Contabilizada', label: 'Contabilizada' },
                { value: 'Rechazada', label: 'Rechazada' },
              ]}
            />
          </div>

          <VortexDataTable
            columns={vaultColumns}
            data={filteredInvoices}
            emptyMessage="No se encontraron facturas con los filtros seleccionados."
          />
        </div>
      )}

      {activeTab === 'approvals' && (
        <div className="space-y-4">
          <div className="bg-[var(--vtx-bgSurface)] p-4 rounded-2xl border border-[var(--vtx-borderDefault)] flex items-center justify-between">
            <div>
              <h2 className="text-sm font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
                <Key className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span>Bandeja de Autorización Multidimensional CXP</span>
              </h2>
            </div>
            <span className="text-xs font-mono px-3 py-1 bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)] rounded-xl">
              {pendingApprovalInvoices.length} Facturas por Autorizar
            </span>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {pendingApprovalInvoices.length === 0 ? (
              <div className="col-span-full p-8 text-center text-[var(--vtx-textMuted)] bg-[var(--vtx-bgSurface)] rounded-2xl border border-[var(--vtx-borderDefault)]">
                ✓ No hay facturas pendientes de autorización en este momento.
              </div>
            ) : (
              pendingApprovalInvoices.map((inv) => (
                <div key={inv.id} className="p-4 rounded-2xl bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] space-y-3">
                  <div className="flex items-start justify-between">
                    <div>
                      <span className="font-mono text-sm font-bold text-[var(--vtx-textPrimary)]">{inv.internalFolio}</span>
                      <div className="text-xs text-[var(--vtx-textMuted)]">{inv.vendorLegalName}</div>
                    </div>
                    <span className="text-xs font-mono font-bold text-[var(--vtx-semanticOkText)]">
                      ${inv.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                    </span>
                  </div>

                  <div className="text-[11px] text-[var(--vtx-textMuted)] space-y-1">
                    <div>UUID: <span className="font-mono text-[var(--vtx-semanticCryoText)]">{inv.fiscalUuid.substring(0, 16)}...</span></div>
                    <div>{t('Categoría:')} <span className="text-[var(--vtx-textPrimary)]">{inv.expenseCategory}</span></div>
                    {inv.purchaseOrderFolio && (
                      <div>OC Vinculada: <span className="font-mono text-[var(--vtx-semanticWarnText)]">{inv.purchaseOrderFolio}</span></div>
                    )}
                  </div>

                  <div className="pt-2 border-t border-[var(--vtx-borderDefault)] flex items-center justify-between">
                    <span className="text-[10px] text-[var(--vtx-textMuted)]">{new Date(inv.issuedAtUtc).toLocaleDateString('es-MX')}</span>
                    <VortexButton
                      size="sm"
                      variant="primary"
                      icon={Key}
                      onClick={() => {
                        setSelectedInvoice(inv);
                        setApprovalForm((prev) => ({ ...prev, invoiceId: inv.id }));
                        setShowApprovalModal(true);
                      }}
                    >
                      Autorizar CXP
                    </VortexButton>
                  </div>
                </div>
              ))
            )}
          </div>
        </div>
      )}

      {activeTab === 'batchPosting' && (
        <div className="space-y-4">
          <div className="bg-[var(--vtx-bgSurface)] p-4 rounded-2xl border border-[var(--vtx-borderDefault)] flex items-center justify-between">
            <div className="space-y-1">
              <h2 className="text-sm font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
                <Layers className="w-4 h-4 text-[var(--vtx-semanticOkText)]" />
                <span>Contabilización en Lote a Pólizas de Diario CXP</span>
              </h2>
            </div>
            <div className="flex gap-2">
              <VortexButton
                size="sm"
                variant="secondary"
                icon={CheckCircle2}
                onClick={selectAllApproved}
              >
                Seleccionar Aprobadas
              </VortexButton>
              <VortexButton
                size="sm"
                variant="success"
                icon={Layers}
                disabled={selectedInvoiceIds.length === 0}
                onClick={() => setShowBatchPostModal(true)}
              >
                Contabilizar ({selectedInvoiceIds.length})
              </VortexButton>
            </div>
          </div>

          <VortexDataTable
            columns={batchPostColumns}
            data={filteredInvoices}
            emptyMessage="No hay facturas aprobadas pendientes de contabilización."
          />
        </div>
      )}

      {activeTab === 'carrierComplements' && (
        <div className="space-y-4">
          <div className="bg-[var(--vtx-bgSurface)] p-4 rounded-2xl border border-[var(--vtx-borderDefault)]">
            <h2 className="text-sm font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
              <Truck className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
              <span>Complementos Carta Porte de Transportistas Terceros</span>
            </h2>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            {carrierInvoices.length === 0 ? (
              <div className="col-span-full p-8 text-center text-[var(--vtx-textMuted)] bg-[var(--vtx-bgSurface)] rounded-2xl border border-[var(--vtx-borderDefault)]">
                No hay facturas de fletistas terceros registradas.
              </div>
            ) : (
              carrierInvoices.map((inv) => (
                <div key={inv.id} className="p-4 rounded-2xl bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] space-y-3">
                  <div className="flex items-start justify-between">
                    <div>
                      <span className="font-mono font-bold text-[var(--vtx-textPrimary)] text-sm">{inv.internalFolio}</span>
                      <div className="text-xs text-[var(--vtx-textSecondary)]">{inv.vendorLegalName}</div>
                    </div>
                    <span className="text-xs font-mono font-bold text-[var(--vtx-textPrimary)]">
                      ${inv.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                    </span>
                  </div>

                  <div className="space-y-1 text-xs">
                    {inv.carrierComplements.length === 0 ? (
                      <div className="p-2 rounded-xl bg-[var(--vtx-semanticWarnBg)] border border-[var(--vtx-semanticWarnBorder)] text-[var(--vtx-semanticWarnText)] text-[11px]">
                        ⚠ Pendiente de complementar Carta Porte (Permiso SCT, Placas y Licencia).
                      </div>
                    ) : (
                      inv.carrierComplements.map((c) => (
                        <div key={c.id} className="p-2.5 rounded-xl bg-[var(--vtx-bgCanvas)] border border-[var(--vtx-borderDefault)] space-y-1">
                          <div className="flex justify-between font-mono text-[11px] text-[var(--vtx-semanticCryoText)]">
                            <span>{t('Placas:')} {c.vehicleTractorPlate}</span>
                            <span>SCT: {c.carrierPermitNumberSct}</span>
                          </div>
                          <div className="text-[11px] text-[var(--vtx-textSecondary)]">{t('Operador:')} {c.driverFullName}</div>
                          <div className="text-[10px] text-[var(--vtx-textMuted)]">
                            
                            {t('Ruta:')} {c.originLocationAddress} ➔ {c.destinationLocationAddress} ({c.totalDistanceKm} km)
                          </div>
                        </div>
                      ))
                    )}
                  </div>

                  <div className="flex justify-end pt-2 border-t border-[var(--vtx-borderDefault)]">
                    <VortexButton
                      size="sm"
                      variant="primary"
                      icon={Truck}
                      onClick={() => {
                        setSelectedInvoice(inv);
                        setCarrierComplementForm((prev) => ({ ...prev, invoiceId: inv.id }));
                        setShowCarrierComplementModal(true);
                      }}
                    >
                      {inv.carrierComplements.length > 0 ? 'Actualizar Carta Porte' : 'Vincular Carta Porte'}
                    </VortexButton>
                  </div>
                </div>
              ))
            )}
          </div>
        </div>
      )}

      {activeTab === 'auditAndCancellation' && (
        <div className="space-y-4">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div className="p-4 rounded-2xl bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] space-y-3">
              <h3 className="text-xs font-bold text-[var(--vtx-textPrimary)] uppercase tracking-wider flex items-center gap-2">
                <ShieldAlert className="w-4 h-4 text-[var(--vtx-semanticWarnText)]" />
                <span>Estatus de Proveedores en Lista 69-B</span>
              </h3>
              <div className="space-y-2 text-xs max-h-96 overflow-y-auto">
                {invoices.map((inv) => (
                  <div key={inv.id} className="p-2.5 rounded-xl bg-[var(--vtx-bgCanvas)] border border-[var(--vtx-borderDefault)] flex items-center justify-between">
                    <div>
                      <div className="font-medium text-[var(--vtx-textPrimary)]">{inv.vendorLegalName}</div>
                      <div className="font-mono text-[10px] text-[var(--vtx-textMuted)]">{t('RFC:')} {inv.vendorRfc}</div>
                    </div>
                    <span
                      className={`px-2 py-0.5 rounded-full text-[10px] font-bold border ${
                        inv.blacklist69BStatus === 'Limpio'
                          ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border-[var(--vtx-semanticOkBorder)]'
                          : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border-[var(--vtx-semanticCritBorder)]'
                      }`}
                    >
                      {inv.blacklist69BStatus}
                    </span>
                  </div>
                ))}
              </div>
            </div>

            <div className="p-4 rounded-2xl bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] space-y-3">
              <h3 className="text-xs font-bold text-[var(--vtx-textPrimary)] uppercase tracking-wider flex items-center gap-2">
                <XCircle className="w-4 h-4 text-[var(--vtx-semanticCritText)]" />
                <span>Motivos de Cancelación SAT (Códigos 01-04)</span>
              </h3>
              <div className="p-3 bg-[var(--vtx-bgCanvas)] rounded-xl border border-[var(--vtx-borderDefault)] text-[11px] text-[var(--vtx-textSecondary)] space-y-1.5">
                <div><strong className="text-[var(--vtx-semanticCryoText)] font-mono">01:</strong> Comprobante emitido con errores con relación. Requiere UUID sustituto.</div>
                <div><strong className="text-[var(--vtx-semanticCryoText)] font-mono">02:</strong> Comprobante emitido con errores sin relación.</div>
                <div><strong className="text-[var(--vtx-semanticCryoText)] font-mono">03:</strong> No se llevó a cabo la operación.</div>
                <div><strong className="text-[var(--vtx-semanticCryoText)] font-mono">04:</strong> Operación nominativa relacionada en una factura global.</div>
              </div>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};
