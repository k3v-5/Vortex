import React from 'react';
import {
  Wallet,
  Receipt,
  Building,
  Layers,
  Search,
} from 'lucide-react';
import {
  VortexTabs,
  VortexBlockShell,
  VortexSelect,
  VortexButton,
  VortexInput,
 useVortexI18n, } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import { LookupPicker } from '../../components/modular/LookupPicker';
import {
  DriverTravelAdvanceDto,
  TravelExpenseProofDto,
  CreatePartnerDeductionPayload,
} from '../../types/modular-engine';
import { DriverTravelExpensesTab } from './useDriverTravelExpensesState';
import { DriverTravelExpensesAdvancesTab } from './DriverTravelExpensesAdvancesTab';
import { DriverTravelExpensesProofsTab } from './DriverTravelExpensesProofsTab';

interface DriverTravelExpensesTabsProps {
  activeTab: DriverTravelExpensesTab;
  setActiveTab: (tab: DriverTravelExpensesTab) => void;
  statusFilter: string;
  setStatusFilter: (v: string) => void;
  loading: boolean;
  advances: DriverTravelAdvanceDto[];
  pendingProofs: TravelExpenseProofDto[];
  companyId: number;

  onOpenCreateAdvance: () => void;
  onOpenConsolidate: () => void;
  onViewAdvanceDetail: (id: number) => void;
  onOpenAuthorize: (adv: DriverTravelAdvanceDto) => void;
  onOpenDisburse: (adv: DriverTravelAdvanceDto) => void;
  onOpenAddProof: (advId: number) => void;
  onOpenLiquidate: (advId: number) => void;
  onOpenAuditProof: (prf: TravelExpenseProofDto) => void;

  targetAdvanceId: number | null;
  setTargetAdvanceId: (id: number | null) => void;
  deductionForm: CreatePartnerDeductionPayload;
  setDeductionForm: React.Dispatch<React.SetStateAction<CreatePartnerDeductionPayload>>;
  onCreateDeduction: (e: React.FormEvent) => void;

  selectedBrowserKey: string;
  setSelectedBrowserKey: (v: string) => void;
  selectedLookupKey: string;
  setSelectedLookupKey: (v: string) => void;
  lookupResult: string;
  setLookupResult: (v: string) => void;
}

export const DriverTravelExpensesTabs: React.FC<DriverTravelExpensesTabsProps> = ({
  activeTab,
  setActiveTab,
  statusFilter,
  setStatusFilter,
  loading,
  advances,
  pendingProofs,
  companyId,
  onOpenCreateAdvance,
  onOpenConsolidate,
  onViewAdvanceDetail,
  onOpenAuthorize,
  onOpenDisburse,
  onOpenAddProof,
  onOpenLiquidate,
  onOpenAuditProof,
  targetAdvanceId,
  setTargetAdvanceId,
  deductionForm,
  setDeductionForm,
  onCreateDeduction,
  selectedBrowserKey,
  setSelectedBrowserKey,
  selectedLookupKey,
  setSelectedLookupKey,
  lookupResult,
  setLookupResult,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexTabs
        activeTab={activeTab}
        onChange={(tabId: string) => setActiveTab(tabId as DriverTravelExpensesTab)}
        tabs={[
          { id: 'advances', label: 'Anticipos y Viáticos en Ruta', icon: Wallet, badge: advances.length },
          { id: 'proofs', label: 'Mesa de Auditoría Comprobantes', icon: Receipt, badge: pendingProofs.length },
          { id: 'partner-deductions', label: 'Deducciones Socios / Permisionarios', icon: Building },
          { id: 'allowance-rates', label: 'Tabuladores y Topes de Viáticos', icon: Layers },
          { id: 'browsers-lookups', label: 'Consultas y Selectores de Bitácora', icon: Search }
        ]}
      />

      {activeTab === 'advances' && (
        <DriverTravelExpensesAdvancesTab
          statusFilter={statusFilter}
          setStatusFilter={setStatusFilter}
          loading={loading}
          advances={advances}
          onOpenCreateAdvance={onOpenCreateAdvance}
          onOpenConsolidate={onOpenConsolidate}
          onViewAdvanceDetail={onViewAdvanceDetail}
          onOpenAuthorize={onOpenAuthorize}
          onOpenDisburse={onOpenDisburse}
          onOpenAddProof={onOpenAddProof}
          onOpenLiquidate={onOpenLiquidate}
        />
      )}

      {activeTab === 'proofs' && (
        <DriverTravelExpensesProofsTab
          pendingProofs={pendingProofs}
          onOpenAuditProof={onOpenAuditProof}
        />
      )}

      {activeTab === 'partner-deductions' && (
        <VortexBlockShell
          title={t('Deducciones y Conciliación de Gastos con Socios Permisionarios')}
          subtitle={t('Imputación de anticipos, casetas electrónicas y gastos operativos a liquidaciones de aliados de transporte')}
        >
          <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div className="md:col-span-1 border border-[var(--vtx-borderDefault)] rounded-lg p-5 bg-[var(--vtx-bgSurface)] space-y-4">
              <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)] flex items-center gap-2">
                <Building className="w-5 h-5 text-[var(--vtx-accentPrimary)]" />
                Registrar Deducción a Socio
              </h3>
              <p className="text-xs text-[var(--vtx-textSecondary)]">
                Aplica cargos de viáticos o consumos en ruta a la cuenta de liquidación del socio permisionario.
              </p>
              <form onSubmit={onCreateDeduction} className="space-y-3">
                <VortexInput
                  label="ID Anticipo Viático"
                  type="number"
                  value={targetAdvanceId || ''}
                  onChange={(val) => setTargetAdvanceId(Number(val))}
                  required
                  placeholder={t('Folio de Viático')}
                />
                <VortexInput
                  label="Socio / Permisionario"
                  type="text"
                  value={deductionForm.partnerName}
                  onChange={(val) => setDeductionForm({ ...deductionForm, partnerName: val })}
                  required
                />
                <VortexInput
                  label="Monto a Deducir ($)"
                  type="number"
                  step="0.01"
                  value={deductionForm.deductionAmount}
                  onChange={(val) => setDeductionForm({ ...deductionForm, deductionAmount: Number(val) })}
                  required
                />
                <VortexInput
                  label="Concepto o Causa"
                  type="text"
                  value={deductionForm.deductionReason}
                  onChange={(val) => setDeductionForm({ ...deductionForm, deductionReason: val })}
                  required
                />
                <VortexButton type="submit" variant="primary" className="w-full" loading={loading} disabled={loading}>
                  Imputar a Liquidación de Socio
                </VortexButton>
              </form>
            </div>

            <div className="md:col-span-2 space-y-4">
              <h4 className="text-sm font-semibold text-[var(--vtx-textPrimary)]">
                Políticas de Conciliación con Flota Permisionaria
              </h4>
              <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                <div className="p-4 rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)]">
                  <div className="text-xs font-semibold text-[var(--vtx-accentPrimary)] mb-1">Casetas y Telepeaje IAVE</div>
                  <p className="text-xs text-[var(--vtx-textSecondary)]">
                    Los cruces por casetas de cobro se concilian contra el tag asignado al permisionario y se descuentan de la liquidación del flete.
                  </p>
                </div>
                <div className="p-4 rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)]">
                  <div className="text-xs font-semibold text-[var(--vtx-accentPrimary)] mb-1">Diésel en Estaciones Propias</div>
                  <p className="text-xs text-[var(--vtx-textSecondary)]">
                    Despachos en patio con vales internos se vinculan directamente al folio de flete del socio con precio pactado de convenio.
                  </p>
                </div>
              </div>
            </div>
          </div>
        </VortexBlockShell>
      )}

      {activeTab === 'allowance-rates' && (
        <VortexBlockShell
          title="Tabuladores de Viáticos y Topes por Categoría de Unidad"
          subtitle={t('Límites diarios autorizados por ruta, tipo de tractocamión y pernocta para operadores de carretera')}
        >
          <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div className="p-5 rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] space-y-3">
              <div className="flex items-center justify-between">
                <span className="font-semibold text-[var(--vtx-textPrimary)]">Sencillo Foráneo (T3-S2)</span>
                <span className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">{t('Activo')}</span>
              </div>
              <div className="text-xs text-[var(--vtx-textSecondary)] space-y-1">
                <div>Alimentos Diario: <strong className="text-[var(--vtx-textPrimary)]">$500.00</strong></div>
                <div>Hospedaje Diario: <strong className="text-[var(--vtx-textPrimary)]">$1,000.00</strong></div>
                <div>Maniobras Autorizadas: <strong className="text-[var(--vtx-textPrimary)]">$400.00</strong></div>
                <div>Validación CFDI: <strong className="text-[var(--vtx-semanticOkText)]">Estricta</strong></div>
              </div>
            </div>

            <div className="p-5 rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] space-y-3">
              <div className="flex items-center justify-between">
                <span className="font-semibold text-[var(--vtx-textPrimary)]">Full / Articulado (T3-S2-R4)</span>
                <span className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">{t('Activo')}</span>
              </div>
              <div className="text-xs text-[var(--vtx-textSecondary)] space-y-1">
                <div>Alimentos Diario: <strong className="text-[var(--vtx-textPrimary)]">$600.00</strong></div>
                <div>Hospedaje Diario: <strong className="text-[var(--vtx-textPrimary)]">$1,000.00</strong></div>
                <div>Maniobras Autorizadas: <strong className="text-[var(--vtx-textPrimary)]">$650.00</strong></div>
                <div>Validación CFDI: <strong className="text-[var(--vtx-semanticOkText)]">Estricta</strong></div>
              </div>
            </div>

            <div className="p-5 rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] space-y-3">
              <div className="flex items-center justify-between">
                <span className="font-semibold text-[var(--vtx-textPrimary)]">Nodriza / Madrina Traslado</span>
                <span className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">{t('Activo')}</span>
              </div>
              <div className="text-xs text-[var(--vtx-textSecondary)] space-y-1">
                <div>Alimentos Diario: <strong className="text-[var(--vtx-textPrimary)]">$550.00</strong></div>
                <div>Hospedaje Diario: <strong className="text-[var(--vtx-textPrimary)]">$1,100.00</strong></div>
                <div>Amarre y Protección: <strong className="text-[var(--vtx-textPrimary)]">$500.00</strong></div>
                <div>Validación CFDI: <strong className="text-[var(--vtx-semanticOkText)]">Estricta</strong></div>
              </div>
            </div>
          </div>
        </VortexBlockShell>
      )}

      {activeTab === 'browsers-lookups' && (
        <VortexBlockShell
          title={t('Consultas Tabulares y Búsquedas Rápidas de Viáticos')}
          subtitle={t('Consultas parametrizadas y selectores unificados de viáticos y comprobación')}
        >
          <div className="space-y-6">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4 p-4 rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)]">
              <div>
                <VortexSelect
                  label="Reportes y Tablas de Viáticos"
                  value={selectedBrowserKey}
                  onChange={(val) => setSelectedBrowserKey(val)}
                  options={[
                    { value: 'brw-viaticos-pendientes-comprobar', label: 'Monitor de Viáticos Pendientes de Comprobar' },
                    { value: 'brw-revision-comprobantes-viaticos', label: 'Mesa de Auditoría de Comprobantes Fiscales' },
                    { value: 'brw-reporte-depositos-viaticos', label: 'Reporte de Depósitos Bancarios a Operadores' },
                    { value: 'brw-resumen-saldos-viaticos', label: 'Resumen Analítico de Saldos de Viaje' },
                  ]}
                />
              </div>

              <div>
                <div className="flex gap-2 items-end">
                  <div className="flex-1">
                    <VortexSelect
                      label="Selector Rápido de Registros"
                      value={selectedLookupKey}
                      onChange={(val) => setSelectedLookupKey(val)}
                      options={[
                        { value: 'pick-solicitudes-viaticos', label: 'Solicitudes Activas de Viáticos' },
                        { value: 'pick-solicitud-viaticos-madrinas', label: 'Viáticos Especiales para Madrinas' },
                        { value: 'pick-solicitud-viaticos-unir', label: 'Viáticos a Fusionar / Consolidar' },
                        { value: 'pick-conceptos-gastos-viaticos', label: 'Conceptos de Gasto de Viáticos' },
                        { value: 'pick-conceptos-gastos', label: 'Catálogo General de Conceptos' },
                        { value: 'pick-gastos-viaje', label: 'Gastos Operativos en Ruta' },
                        { value: 'pick-comprobacion-gastos-viaticos-cxp', label: 'Comprobantes y Facturas CxP' },
                        { value: 'pick-depositos-bitacora', label: 'Depósitos Bancarios en Bitácora' },
                        { value: 'pick-liquidacion-socio-gastos', label: 'Deducciones y Gastos de Socios' },
                      ]}
                    />
                  </div>
                  <LookupPicker
                    lookupKey={selectedLookupKey}
                    onSelect={(row: any) => setLookupResult(JSON.stringify(row, null, 2))}
                    placeholder={t('Abrir Selector')}
                  />
                </div>
              </div>
            </div>

            {lookupResult && (
              <div className="p-4 rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)]">
                <span className="text-xs font-semibold text-[var(--vtx-accentPrimary)] block mb-1">Resultado de Selección:</span>
                <pre className="text-xs font-mono text-[var(--vtx-textSecondary)] overflow-x-auto">{lookupResult}</pre>
              </div>
            )}

            <div className="border border-[var(--vtx-borderDefault)] rounded-lg p-2 bg-[var(--vtx-bgSurface)]">
              <DynamicBrowserGrid browserKey={selectedBrowserKey} companyId={companyId} />
            </div>
          </div>
        </VortexBlockShell>
      )}
    </>
  );
};
