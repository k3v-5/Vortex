import React from 'react';
import {
  Plus,
  Search,
  Lock,
  Unlock,
  Download,
} from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell,
  VortexEnterpriseDataGrid,
  VortexSpinner,
  VortexEmptyState,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import { LookupPicker } from '../../components/modular/LookupPicker';
import {
  ElectronicAccountingTabType,
  ElectronicAccountDto,
  ElectronicJournalVoucherDto,
  ElectronicAccountingPeriodDto,
  ElectronicTrialBalanceReportDto,
  ElectronicSatXmlBatchDto,
} from './types';
import {
  getAccountColumns,
  getVoucherColumns,
  getTrialBalanceColumns,
  getSatXmlColumns,
} from './electronicAccountingColumns';

interface TabsContentProps {
  activeTab: ElectronicAccountingTabType;
  loading: boolean;
  selectedFiscalYear: number;
  selectedPeriodNumber: number;
  searchFilter: string;
  setSearchFilter: (val: string) => void;
  voucherTypeFilter: string;
  setVoucherTypeFilter: (val: string) => void;
  filteredAccounts: ElectronicAccountDto[];
  filteredVouchers: ElectronicJournalVoucherDto[];
  periods: ElectronicAccountingPeriodDto[];
  trialBalance: ElectronicTrialBalanceReportDto | null;
  xmlBatches: ElectronicSatXmlBatchDto[];
  setIsAccountModalOpen: (open: boolean) => void;
  setIsVoucherModalOpen: (open: boolean) => void;
  setIsXmlModalOpen: (open: boolean) => void;
  setSelectedVoucherDetail: (v: ElectronicJournalVoucherDto | null) => void;
  handleChangePeriodStatus: (status: string, periodNumber: number) => Promise<void>;
  downloadXmlContent: (content: string, fileName: string) => void;
}

export const ElectronicAccountingTabsContent: React.FC<TabsContentProps> = ({
  activeTab,
  loading,
  selectedFiscalYear,
  selectedPeriodNumber,
  searchFilter,
  setSearchFilter,
  voucherTypeFilter,
  setVoucherTypeFilter,
  filteredAccounts,
  filteredVouchers,
  periods,
  trialBalance,
  xmlBatches,
  setIsAccountModalOpen,
  setIsVoucherModalOpen,
  setIsXmlModalOpen,
  setSelectedVoucherDetail,
  handleChangePeriodStatus,
  downloadXmlContent,
}) => {
  const { t } = useVortexI18n();
  if (activeTab === 'chart-of-accounts') {
    return (
      <VortexBlockShell businessRulesKey="treasury" title={t('Catálogo Maestro de Cuentas Contables')}>
        <div className="flex flex-col md:flex-row justify-between items-center gap-3 mb-4">
          <div className="w-full md:w-80">
            <VortexInput
              value={searchFilter}
              onChange={(val) => setSearchFilter(val)}
              placeholder={t('Buscar por código, nombre o SAT...')}
              leadingIcon={Search}
              size="sm"
            />
          </div>
          <div className="flex items-center gap-2">
            <VortexButton variant="primary" onClick={() => setIsAccountModalOpen(true)}>
              <Plus className="h-4 w-4 mr-1.5" />
              Registrar Cuenta
            </VortexButton>
          </div>
        </div>

        {loading ? (
          <div className="p-8 flex justify-center"><VortexSpinner /></div>
        ) : filteredAccounts.length === 0 ? (
          <VortexEmptyState title="Sin cuentas contables" description="No se encontraron cuentas contables registradas para los criterios especificados." />
        ) : (
          <VortexEnterpriseDataGrid
            columns={getAccountColumns()}
            data={filteredAccounts}
          />
        )}
      </VortexBlockShell>
    );
  }

  if (activeTab === 'journal-vouchers') {
    return (
      <VortexBlockShell title={t('Emisión y Control de Pólizas Contables')}>
        <div className="flex flex-col md:flex-row justify-between items-center gap-3 mb-4">
          <div className="flex items-center gap-2 w-full md:w-auto">
            <div className="w-full md:w-72">
              <VortexInput
                value={searchFilter}
                onChange={(val) => setSearchFilter(val)}
                placeholder={t('Buscar folio, concepto...')}
                leadingIcon={Search}
                size="sm"
              />
            </div>
            <VortexSelect
              value={voucherTypeFilter}
              onChange={(val) => setVoucherTypeFilter(val)}
              ariaLabel="Tipo de Póliza"
              size="sm"
              options={[
                { value: 'ALL', label: 'Todos los Tipos' },
                { value: 'DIARIO', label: 'Diario' },
                { value: 'INGRESOS', label: 'Ingresos' },
                { value: 'EGRESOS', label: 'Egresos' },
                { value: 'ORDEN', label: 'Orden' },
              ]}
            />
          </div>
          <div className="flex items-center gap-2">
            <VortexButton variant="cryo" onClick={() => setIsVoucherModalOpen(true)}>
              <Plus className="h-4 w-4 mr-1.5" />
              Registrar Póliza
            </VortexButton>
          </div>
        </div>

        {loading ? (
          <div className="p-8 flex justify-center"><VortexSpinner /></div>
        ) : filteredVouchers.length === 0 ? (
          <VortexEmptyState title="Sin pólizas contables" description="No se encontraron pólizas registradas para este ejercicio y periodo." />
        ) : (
          <VortexEnterpriseDataGrid
            columns={getVoucherColumns(setSelectedVoucherDetail)}
            data={filteredVouchers}
          />
        )}
      </VortexBlockShell>
    );
  }

  if (activeTab === 'trial-balance') {
    return (
      <VortexBlockShell title={`Balanza de Comprobación Financiera (Ejercicio ${selectedFiscalYear} - Mes ${selectedPeriodNumber})`}>
        <div className="flex flex-col md:flex-row justify-between items-center gap-3 mb-4">
          <div className="flex items-center gap-3">
            <span className={`text-xs font-bold px-3 py-1 rounded-full ${trialBalance?.isBalanced ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]' : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]'}`}>
              {trialBalance?.isBalanced ? 'SUMAS IGUALES CUADRADAS' : 'DESCUADRE DETECTADO'}
            </span>
            <span className="text-xs text-[var(--vtx-textSecondary)]">
              Cargos Periodo: <strong className="text-[var(--vtx-textPrimary)] font-mono">${(trialBalance?.sumTotalDebits ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}</strong> |
              Abonos Periodo: <strong className="text-[var(--vtx-textPrimary)] font-mono">${(trialBalance?.sumTotalCredits ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}</strong>
            </span>
          </div>
          <div className="flex items-center gap-2">
            <VortexButton variant="primary" onClick={() => setIsXmlModalOpen(true)}>
              <Download className="h-4 w-4 mr-1.5" />
              Exportar XML SAT (Anexo 24)
            </VortexButton>
          </div>
        </div>

        {loading ? (
          <div className="p-8 flex justify-center"><VortexSpinner /></div>
        ) : !trialBalance || trialBalance.entries.length === 0 ? (
          <VortexEmptyState title="Sin movimientos de balanza" description="No hay movimientos contables registrados para este periodo." />
        ) : (
          <VortexEnterpriseDataGrid
            columns={getTrialBalanceColumns()}
            data={trialBalance.entries}
          />
        )}
      </VortexBlockShell>
    );
  }

  if (activeTab === 'accounting-periods') {
    return (
      <VortexBlockShell title={`Administración de Periodos Contables - Ejercicio ${selectedFiscalYear}`}>
        <p className="text-xs text-[var(--vtx-textSecondary)] mb-4">
          Gestión de apertura y cierre de periodos fiscales mensuales y periodo 13 de cierre. El cierre bloquea la inserción de pólizas desbalanceadas o extemporáneas según la política corporativa activa.
        </p>

        {loading ? (
          <div className="p-8 flex justify-center"><VortexSpinner /></div>
        ) : (
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {periods.map((p) => (
              <div
                key={p.periodNumber}
                className={`p-4 rounded-xl border ${p.status === 'CERRADO' ? 'bg-[var(--vtx-bgSurface)]/40 border-[var(--vtx-borderDefault)]' : 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-semanticOkBorder)] ring-1 ring-[var(--vtx-semanticOkBorder)]'}`}
              >
                <div className="flex items-center justify-between mb-2">
                  <span className="font-bold text-sm text-[var(--vtx-textPrimary)]">
                    {p.periodNumber === 13 ? 'Periodo 13 (Cierre Anual)' : `Mes ${p.periodNumber.toString().padStart(2, '0')}`}
                  </span>
                  <span className={`text-xs font-semibold px-2 py-0.5 rounded flex items-center gap-1 ${p.status === 'CERRADO' ? 'bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textMuted)]' : 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'}`}>
                    {p.status === 'CERRADO' ? <Lock className="h-3 w-3" /> : <Unlock className="h-3 w-3" />}
                    {p.status}
                  </span>
                </div>

                <div className="text-xs text-[var(--vtx-textMuted)] space-y-1 mb-3">
                  <div>Pólizas de Diario: <strong className="text-[var(--vtx-textPrimary)]">{p.journalVoucherCount}</strong></div>
                  <div>Pólizas de Ingresos: <strong className="text-[var(--vtx-textPrimary)]">{p.incomeVoucherCount}</strong></div>
                  <div>Pólizas de Egresos: <strong className="text-[var(--vtx-textPrimary)]">{p.expenseVoucherCount}</strong></div>
                  {p.closedBy && <div>Cerrado por: <span className="font-mono text-[var(--vtx-textSecondary)]">{p.closedBy}</span></div>}
                </div>

                <div className="flex items-center justify-end">
                  {p.status === 'ABIERTO' ? (
                    <VortexButton
                      variant="secondary"
                      onClick={() => handleChangePeriodStatus('CERRADO', p.periodNumber)}
                    >
                      <Lock className="h-3.5 w-3.5 mr-1" />
                      Cerrar Periodo
                    </VortexButton>
                  ) : (
                    <VortexButton
                      variant="ghost"
                      onClick={() => handleChangePeriodStatus('ABIERTO', p.periodNumber)}
                    >
                      <Unlock className="h-3.5 w-3.5 mr-1" />
                      Reabrir Periodo
                    </VortexButton>
                  )}
                </div>
              </div>
            ))}
          </div>
        )}
      </VortexBlockShell>
    );
  }

  if (activeTab === 'sat-xml') {
    return (
      <VortexBlockShell title={t('Generación y Descarga de Archivos XML SAT Anexo 24 (v1.3)')}>
        <div className="flex flex-col md:flex-row justify-between items-center gap-3 mb-4">
          <p className="text-xs text-[var(--vtx-textSecondary)]">
            Archivos estructurados conformes a la especificación técnica del SAT para Catálogo de Cuentas, Balanza de Comprobación y Pólizas del Periodo.
          </p>
          <VortexButton variant="cryo" onClick={() => setIsXmlModalOpen(true)}>
            <Plus className="h-4 w-4 mr-1.5" />
            Generar Lote XML
          </VortexButton>
        </div>

        {loading ? (
          <div className="p-8 flex justify-center"><VortexSpinner /></div>
        ) : xmlBatches.length === 0 ? (
          <VortexEmptyState title="Sin lotes XML" description="No se han generado lotes de Contabilidad Electrónica XML para este ejercicio." />
        ) : (
          <VortexEnterpriseDataGrid
            columns={getSatXmlColumns(downloadXmlContent)}
            data={xmlBatches}
          />
        )}
      </VortexBlockShell>
    );
  }

  return (
    <div className="space-y-6">
      <VortexBlockShell title={t('Explorador General de Pólizas Contables')}>
        <DynamicBrowserGrid browserKey="brw-catalogo-polizas-existentes" />
      </VortexBlockShell>

      <VortexBlockShell title={t('Libro Mayor y Cuentas Contables')}>
        <DynamicBrowserGrid browserKey="brw-auxiliar-contable" />
      </VortexBlockShell>

      <VortexBlockShell title={t('Balanza de Comprobación')}>
        <DynamicBrowserGrid browserKey="brw-reporte-balanza-comprobacion" />
      </VortexBlockShell>

      <VortexBlockShell title={t('Buscadores Rápidos de Cuentas y Pólizas')}>
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Búsqueda de Cuentas Contables
            </label>
            <LookupPicker lookupKey="pick-cuenta-contable" placeholder={t('Buscar cuenta contable...')} onSelect={() => {}} />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Búsqueda de Código Agrupador SAT
            </label>
            <LookupPicker lookupKey="pick-codigo-agrupador-sat" placeholder={t('Buscar código agrupador SAT...')} onSelect={() => {}} />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Búsqueda de Pólizas Contables
            </label>
            <LookupPicker lookupKey="pick-contabilidad-polizas" placeholder={t('Buscar póliza...')} onSelect={() => {}} />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Búsqueda de Cuentas para Asientos
            </label>
            <LookupPicker lookupKey="pick-cuenta-contable-polizas" placeholder={t('Buscar cuenta para partida...')} onSelect={() => {}} />
          </div>
        </div>
      </VortexBlockShell>
    </div>
  );
};
