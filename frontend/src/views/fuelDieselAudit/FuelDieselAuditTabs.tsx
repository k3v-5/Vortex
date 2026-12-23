import React from 'react';
import {
  QrCode,
  Fuel,
  Gauge,
  FileCheck,
  CreditCard,
  Search,
  Plus,
} from 'lucide-react';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTabs,
  VortexDataTable,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import type {
  FuelVoucherSummary,
  FuelDispensationSummary,
  FuelEcmPerformanceAudit,
  ExternalFuelCardTransaction,
} from '../../types/modular-engine';
import type { FuelDieselAuditState, FuelDieselAuditTab } from './useFuelDieselAuditState';
import { getVoucherColumns, getDispensationColumns } from './fuelDieselAuditColumns';
import {
  getEcmColumns,
  getReconciliationGridColumns,
  getExternalCardColumns,
} from './fuelDieselAuditSecondaryColumns';

interface FuelDieselAuditTabsProps {
  state: FuelDieselAuditState;
}

export const FuelDieselAuditTabs: React.FC<FuelDieselAuditTabsProps> = ({ state }) => {
  const { t } = useVortexI18n();
  const voucherCols = getVoucherColumns(state);
  const dispensationCols = getDispensationColumns();
  const ecmCols = getEcmColumns(state);
  const reconCols = getReconciliationGridColumns(state);
  const externalCardCols = getExternalCardColumns();

  return (
    <>
      <VortexTabs
        activeTab={state.activeTab}
        onChange={(tabId) => state.setActiveTab(tabId as FuelDieselAuditTab)}
        tabs={[
          { id: 'vales', label: `Vales Electrónicos (${state.vouchers.length})`, icon: QrCode },
          { id: 'despachos', label: `Despachos y Bombas (${state.dispensations.length})`, icon: Fuel },
          { id: 'ecm', label: `Auditoría ECM & Ordeña (${state.ecmAudits.length})`, icon: Gauge },
          { id: 'conciliacion', label: 'Conciliación Facturas CXP', icon: FileCheck },
          { id: 'precios_tar', label: `Precios TAR & Monederos (${state.terminalPricings.length})`, icon: CreditCard },
        ]}
      />

      {state.activeTab === 'vales' && (
        <div className="bg-[var(--vtx-bgSurface)] rounded-2xl shadow-sm border border-[var(--vtx-borderDefault)] p-6 space-y-4">
          <div className="flex flex-col md:flex-row justify-between items-center gap-3">
            <div className="flex items-center gap-3 w-full md:w-auto">
              <div className="w-full md:w-80">
                <VortexInput
                  leadingIcon={Search}
                  placeholder={t('Buscar por folio, placa u operador...')}
                  value={state.searchTerm}
                  onChange={(val) => state.setSearchTerm(val)}
                />
              </div>

              <VortexSelect
                value={state.statusFilter}
                onChange={(val) => state.setStatusFilter(val)}
                options={[
                  { value: '', label: 'Todos los Estatus' },
                  { value: 'EMITIDO', label: 'EMITIDO' },
                  { value: 'PENDIENTE_AUTORIZACION', label: 'PENDIENTE AUTORIZACIÓN' },
                  { value: 'DESPACHADO', label: 'DESPACHADO' },
                  { value: 'CONCILIADO', label: 'CONCILIADO' },
                  { value: 'CANCELADO', label: 'CANCELADO' },
                ]}
              />
            </div>

            <VortexButton
              variant="primary"
              onClick={() => {
                state.setVoucherForm((prev) => ({
                  ...prev,
                  companyId: state.selectedCompanyId,
                  dualApprovalGranted: false,
                }));
                state.setShowVoucherModal(true);
              }}
            >
              <Plus className="w-4 h-4 mr-2" />
              Emitir Vale de Combustible
            </VortexButton>
          </div>

          <VortexDataTable
            data={state.vouchers.filter(
              (v) =>
                (!state.statusFilter || v.status === state.statusFilter) &&
                (v.voucherFolio.toLowerCase().includes(state.searchTerm.toLowerCase()) ||
                  v.tractorPlate.toLowerCase().includes(state.searchTerm.toLowerCase()) ||
                  v.driverFullName.toLowerCase().includes(state.searchTerm.toLowerCase()))
            )}
            columns={voucherCols}
            keyExtractor={(v: FuelVoucherSummary) => String(v.id)}
            emptyMessage="No se encontraron vales de combustible registrados."
          />
        </div>
      )}

      {state.activeTab === 'despachos' && (
        <div className="bg-[var(--vtx-bgSurface)] rounded-2xl shadow-sm border border-[var(--vtx-borderDefault)] p-6 space-y-4">
          <div className="flex justify-between items-center">
            <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Despachos Físicos en Bomba y Registro Criptográfico</h2>
            <div className="text-xs text-[var(--vtx-textMuted)] font-medium">
              Total Cargas: <span className="font-bold text-[var(--vtx-textSecondary)]">{state.dispensations.length}</span>
            </div>
          </div>

          <VortexDataTable
            data={state.dispensations}
            columns={dispensationCols}
            keyExtractor={(d: FuelDispensationSummary) => String(d.id)}
            emptyMessage="No hay despachos de combustible registrados aún."
          />
        </div>
      )}

      {state.activeTab === 'ecm' && (
        <div className="bg-[var(--vtx-bgSurface)] rounded-2xl shadow-sm border border-[var(--vtx-borderDefault)] p-6 space-y-4">
          <div className="flex flex-col md:flex-row justify-between items-center gap-3">
            <div className="flex items-center gap-3">
              <VortexCheckbox
                checked={state.onlyAnomaliesFilter}
                onChange={(checked) => state.setOnlyAnomaliesFilter(checked)}
                label="Ver sólo anomalías de ordeña"
              />
            </div>

            <VortexButton
              variant="secondary"
              onClick={() => {
                state.setEcmForm((prev) => ({ ...prev, companyId: state.selectedCompanyId }));
                state.setShowEcmAuditModal(true);
              }}
            >
              <Plus className="w-4 h-4 text-[var(--vtx-semanticWarnText)] mr-2" />
              Auditar Rendimiento ECM
            </VortexButton>
          </div>

          <VortexDataTable
            data={state.ecmAudits.filter((a) => !state.onlyAnomaliesFilter || a.anomalyClassification !== 'NORMAL')}
            columns={ecmCols}
            keyExtractor={(a: FuelEcmPerformanceAudit) => String(a.id)}
            emptyMessage="No hay registros de auditoría ECM para mostrar."
          />
        </div>
      )}

      {state.activeTab === 'conciliacion' && (
        <div className="bg-[var(--vtx-bgSurface)] rounded-2xl shadow-sm border border-[var(--vtx-borderDefault)] p-6 space-y-6">
          <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4">
            <div>
              <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Cruce de Combustible con Facturación Fiscal CXP</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Seleccione las cargas físicas para asociarlas y cuadrarlas contra la factura fiscal del proveedor
              </p>
            </div>

            <VortexButton
              variant="primary"
              onClick={() => {
                const pendingIds = state.dispensations
                  .filter((d) => !d.isReconciledWithVendorInvoice)
                  .map((d) => d.id);
                state.setSelectedDispensationsForRecon(pendingIds);
                const sumTotal = state.dispensations
                  .filter((d) => !d.isReconciledWithVendorInvoice)
                  .reduce((acc, curr) => acc + curr.totalAmountMxn, 0);

                state.setReconcileForm({
                  companyId: state.selectedCompanyId,
                  vendorInvoiceId: 881,
                  vendorInvoiceFolio: 'CFDI-DIESEL-202610-001',
                  fuelDispensationIds: pendingIds,
                  invoiceTotalAmount: sumTotal > 0 ? sumTotal : 10780,
                  reconciledByUsername: 'AUDITOR_CXP',
                });
                state.setShowReconcileModal(true);
              }}
            >
              <FileCheck className="w-4 h-4 mr-2" />
              Conciliar Lote con Factura
            </VortexButton>
          </div>

          {state.reconciliationResult && (
            <div className="p-3 bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)] rounded-xl text-xs flex items-center justify-between">
              <span>{state.reconciliationResult.statusSummary}</span>
              <span className="font-bold">{t('Factura:')} {state.reconciliationResult.vendorInvoiceFolio}</span>
            </div>
          )}

          <VortexDataTable
            data={state.dispensations}
            columns={reconCols}
            keyExtractor={(d: FuelDispensationSummary) => String(d.id)}
            emptyMessage="No hay despachos de combustible para conciliar."
          />
        </div>
      )}

      {state.activeTab === 'precios_tar' && (
        <div className="space-y-6">
          <div className="bg-[var(--vtx-bgSurface)] rounded-2xl shadow-sm border border-[var(--vtx-borderDefault)] p-6 space-y-4">
            <div className="flex justify-between items-center">
              <div>
                <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Precios Oficiales de Combustible por Terminal TAR</h2>
                <p className="text-xs text-[var(--vtx-textMuted)]">Parámetros de Costeo Base, IEPS e IVA por Zona de Distribución</p>
              </div>

              <VortexButton
                variant="primary"
                onClick={() => {
                  state.setPricingForm((prev) => ({ ...prev, companyId: state.selectedCompanyId }));
                  state.setShowPricingModal(true);
                }}
              >
                <Plus className="w-4 h-4 mr-2" />
                Actualizar Precio TAR
              </VortexButton>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
              {state.terminalPricings.map((p) => (
                <div key={p.id} className="p-4 rounded-xl border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgElevated)] flex flex-col justify-between">
                  <div>
                    <div className="flex justify-between items-center text-xs text-[var(--vtx-textMuted)] font-semibold uppercase">
                      <span>{p.terminalZoneCode}</span>
                      <span className="bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] px-2 py-0.5 rounded font-bold">{p.fuelBrand}</span>
                    </div>
                    <div className="mt-1 font-bold text-[var(--vtx-textPrimary)]">{p.terminalZoneName}</div>
                  </div>
                  <div className="mt-4 pt-3 border-t border-[var(--vtx-borderDefault)] flex justify-between items-end">
                    <div className="text-xs text-[var(--vtx-textMuted)]">
                      Base sin imp.: ${p.basePricePerLiterExTax.toFixed(2)}
                    </div>
                    <div className="text-xl font-extrabold text-[var(--vtx-textPrimary)]">
                      ${p.finalPumpPriceWithTax.toFixed(2)}/L
                    </div>
                  </div>
                </div>
              ))}
            </div>
          </div>

          <div className="bg-[var(--vtx-bgSurface)] rounded-2xl shadow-sm border border-[var(--vtx-borderDefault)] p-6 space-y-4">
            <div className="flex justify-between items-center">
              <div>
                <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Monederos Electrónicos Externos (Edenred / Efectivale)</h2>
                <p className="text-xs text-[var(--vtx-textMuted)]">Transacciones foráneas registradas y autorizadas vía tarjeta de combustible</p>
              </div>
              <span className="text-xs font-semibold text-[var(--vtx-textMuted)] bg-[var(--vtx-bgElevated)] px-3 py-1 rounded-lg">
                {state.externalCards.length} Transacciones
              </span>
            </div>

            <VortexDataTable
              data={state.externalCards}
              columns={externalCardCols}
              keyExtractor={(c: ExternalFuelCardTransaction) => String(c.id)}
              emptyMessage="No hay transacciones de monederos registradas."
            />
          </div>
        </div>
      )}
    </>
  );
};
