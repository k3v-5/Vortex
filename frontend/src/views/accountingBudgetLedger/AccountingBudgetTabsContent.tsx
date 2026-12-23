import React from 'react';
import {
  Search,
  Plus,
  RefreshCw,
  Sliders,
  FileText
} from 'lucide-react';
import {
  VortexButton,
  VortexInput,
  VortexDataTable, useVortexI18n } from '../../components/vortex';
import {
  AccountingAnnualBudgetDto,
  AccountingPeriodBalanceRecordDto,
  CompanyAccountingParameterRecordDto,
  EmployerContributionAccountMappingDto,
  SatElectronicAccountingXmlSubmissionDto,
  JournalPolicyRegenerationBatchDto
} from '../../types/modular-engine';
import { AccountingBudgetTabKey } from './types';
import {
  getBudgetColumns,
  getPeriodColumns,
  getXmlColumns,
  getBatchColumns
} from './accountingBudgetColumns';

interface AccountingBudgetTabsContentProps {
  activeTab: AccountingBudgetTabKey;
  searchTerm: string;
  setSearchTerm: (term: string) => void;
  filteredBudgets: AccountingAnnualBudgetDto[];
  periods: AccountingPeriodBalanceRecordDto[];
  parameters: CompanyAccountingParameterRecordDto[];
  contributionMappings: EmployerContributionAccountMappingDto[];
  xmlSubmissions: SatElectronicAccountingXmlSubmissionDto[];
  regenerationBatches: JournalPolicyRegenerationBatchDto[];
  onOpenBudgetModal: () => void;
  onOpenPeriodModal: () => void;
  onOpenXmlModal: () => void;
  onOpenBatchModal: () => void;
  onOpenMappingModal: () => void;
  onPreviewXml: (item: SatElectronicAccountingXmlSubmissionDto) => void;
}

export const AccountingBudgetTabsContent: React.FC<AccountingBudgetTabsContentProps> = ({
  activeTab,
  searchTerm,
  setSearchTerm,
  filteredBudgets,
  periods,
  parameters,
  contributionMappings,
  xmlSubmissions,
  regenerationBatches,
  onOpenBudgetModal,
  onOpenPeriodModal,
  onOpenXmlModal,
  onOpenBatchModal,
  onOpenMappingModal,
  onPreviewXml,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {activeTab === 'budgets' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row justify-between items-center gap-3 bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] shadow-xs">
            <div className="w-full sm:w-80">
              <VortexInput
                value={searchTerm}
                onChange={(val) => setSearchTerm(val)}
                placeholder={t('Buscar cuenta o centro de costos...')}
                leadingIcon={Search}
              />
            </div>
            <VortexButton
              onClick={onOpenBudgetModal}
              variant="primary"
              icon={Plus}
            >
              Asignar Presupuesto
            </VortexButton>
          </div>

          <VortexDataTable
            columns={getBudgetColumns()}
            data={filteredBudgets}
            rowKey="id"
            emptyMessage="No hay partidas presupuestales registradas."
          />
        </div>
      )}

      {activeTab === 'periods' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] shadow-xs">
            <div>
              <h3 className="font-bold text-[var(--vtx-textPrimary)] text-sm">Control de Periodos y Candados Operativos por Módulo</h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">Bloqueo de afectaciones contables en Bancos, CxP, CxC, Facturación y Nómina</p>
            </div>
            <VortexButton
              onClick={onOpenPeriodModal}
              variant="primary"
              icon={Plus}
            >
              Actualizar Saldo / Candado
            </VortexButton>
          </div>

          <VortexDataTable
            columns={getPeriodColumns()}
            data={periods}
            rowKey="id"
            emptyMessage="No hay saldos registrados para este periodo."
          />
        </div>
      )}

      {activeTab === 'satXml' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] shadow-xs">
            <div>
              <h3 className="font-bold text-[var(--vtx-textPrimary)] text-sm">Archivos XML 1.3 SAT Anexo 24 (Balanza, Catálogo y Pólizas)</h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">Generación y timbrado de sellos criptográficos para Buzón Tributario SAT</p>
            </div>
            <VortexButton
              onClick={onOpenXmlModal}
              variant="primary"
              icon={Plus}
            >
              Generar Archivo XML 1.3
            </VortexButton>
          </div>

          <VortexDataTable
            columns={getXmlColumns(onPreviewXml)}
            data={xmlSubmissions}
            rowKey="id"
            emptyMessage="No hay archivos XML 1.3 SAT generados."
          />
        </div>
      )}

      {activeTab === 'batches' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] shadow-xs">
            <div>
              <h3 className="font-bold text-[var(--vtx-textPrimary)] text-sm">Consola de Regeneración e Importación de Pólizas Contables</h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">Reconstrucción masiva desde módulos operativos y validación estricta de partida doble</p>
            </div>
            <VortexButton
              onClick={onOpenBatchModal}
              variant="primary"
              icon={RefreshCw}
            >
              Ejecutar Lote de Pólizas
            </VortexButton>
          </div>

          <VortexDataTable
            columns={getBatchColumns()}
            data={regenerationBatches}
            rowKey="id"
            emptyMessage="No hay lotes de regeneración ejecutados."
          />
        </div>
      )}

      {activeTab === 'config' && (
        <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
          <div className="bg-[var(--vtx-bgSurface)] p-5 rounded-2xl border border-[var(--vtx-borderDefault)] shadow-xs space-y-4">
            <h3 className="font-bold text-[var(--vtx-textPrimary)] text-sm flex items-center gap-2">
              <Sliders className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
              Parámetros Contables Corporativos
            </h3>
            <div className="space-y-3">
              {parameters.map((p) => (
                <div key={p.id} className="p-3 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] text-xs space-y-1">
                  <div className="flex justify-between items-center">
                    <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{p.parameterKey}</span>
                    <span className="px-2 py-0.5 rounded text-[10px] font-bold bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)]">
                      {p.parameterGroup}
                    </span>
                  </div>
                  <div className="text-[var(--vtx-textMuted)]">{p.description}</div>
                  <div className="font-mono font-bold text-[var(--vtx-textPrimary)] pt-1">
                    Valor: <span className="text-[var(--vtx-semanticOkText)]">{p.parameterValue}</span>
                  </div>
                </div>
              ))}
            </div>
          </div>

          <div className="bg-[var(--vtx-bgSurface)] p-5 rounded-2xl border border-[var(--vtx-borderDefault)] shadow-xs space-y-4">
            <div className="flex justify-between items-center">
              <h3 className="font-bold text-[var(--vtx-textPrimary)] text-sm flex items-center gap-2">
                <FileText className="w-4 h-4 text-[var(--vtx-semanticOkText)]" />
                Mapeo Aportaciones Patronales (IMSS/INFONAVIT/ISN)
              </h3>
              <VortexButton
                size="xs"
                variant="primary"
                icon={Plus}
                onClick={onOpenMappingModal}
              >
                
                {t('Nuevo')}
              </VortexButton>
            </div>
            <div className="space-y-3">
              {contributionMappings.map((m) => (
                <div key={m.id} className="p-3 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] text-xs space-y-1">
                  <div className="flex justify-between items-center">
                    <span className="font-bold text-[var(--vtx-textPrimary)]">{m.contributionName}</span>
                    <span className="font-mono font-bold text-[var(--vtx-semanticCritText)]">{m.contributionRatePercentage}%</span>
                  </div>
                  <div className="text-[var(--vtx-textMuted)] font-mono text-[11px]">Código Nómina: {m.payrollConceptCode}</div>
                  <div className="flex justify-between text-[11px] pt-1">
                    <span className="text-[var(--vtx-semanticOkText)] font-mono">Cargo: {m.debitAccountCode}</span>
                    <span className="text-[var(--vtx-semanticCritText)] font-mono">Abono: {m.creditAccountCode}</span>
                  </div>
                </div>
              ))}
            </div>
          </div>
        </div>
      )}
    </>
  );
};
