import React from 'react';
import {
  CommercialLitigationCase,
  PrecautionaryEmbargoAsset,
  RestructuredDebtAgreement,
  PromissoryNoteInstallment,
  UncollectibleDebtWriteOff,
} from '../../types/modular-engine';
import { LegalDebtCollectionTabId } from './types';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import { Search, Plus } from 'lucide-react';

interface LegalDebtCollectionTabsProps {
  activeTab: LegalDebtCollectionTabId;
  companyId: number;
  filteredCases: CommercialLitigationCase[];
  litigationColumns: VortexDataTableColumn<CommercialLitigationCase>[];
  embargoes: PrecautionaryEmbargoAsset[];
  embargoColumns: VortexDataTableColumn<PrecautionaryEmbargoAsset>[];
  agreements: RestructuredDebtAgreement[];
  agreementColumns: VortexDataTableColumn<RestructuredDebtAgreement>[];
  selectedAgreement: RestructuredDebtAgreement | null;
  installments: PromissoryNoteInstallment[];
  installmentColumns: VortexDataTableColumn<PromissoryNoteInstallment>[];
  writeOffs: UncollectibleDebtWriteOff[];
  writeOffColumns: VortexDataTableColumn<UncollectibleDebtWriteOff>[];
  searchTerm: string;
  setSearchTerm: (term: string) => void;
  stageFilter: string;
  setStageFilter: (stage: string) => void;
  activeBrowserKey: string;
  setActiveBrowserKey: (key: string) => void;
  setShowCaseModal: (open: boolean) => void;
  setShowAgreementModal: (open: boolean) => void;
  setShowWriteOffModal: (open: boolean) => void;
  selectAgreement: (agr: RestructuredDebtAgreement) => Promise<void>;
}

export const LegalDebtCollectionTabs: React.FC<LegalDebtCollectionTabsProps> = ({
  activeTab,
  companyId,
  filteredCases,
  litigationColumns,
  embargoes,
  embargoColumns,
  agreements,
  agreementColumns,
  selectedAgreement,
  installments,
  installmentColumns,
  writeOffs,
  writeOffColumns,
  searchTerm,
  setSearchTerm,
  stageFilter,
  setStageFilter,
  activeBrowserKey,
  setActiveBrowserKey,
  setShowCaseModal,
  setShowAgreementModal,
  setShowWriteOffModal,
  selectAgreement,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {activeTab === 'litigations' && (
        <div className="space-y-4">
          <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4 bg-[var(--vtx-bgElevated)] p-4 rounded-lg border border-[var(--vtx-borderStrong)]">
            <div className="flex flex-wrap items-center gap-3">
              <div className="w-64">
                <VortexInput
                  placeholder={t('Buscar por cliente, folio, expediente...')}
                  value={searchTerm}
                  onChange={(val) => setSearchTerm(val)}
                  leadingIcon={Search}
                />
              </div>

              <div className="w-56">
                <VortexSelect
                  value={stageFilter}
                  onChange={(val) => setStageFilter(val)}
                  options={[
                    { value: '', label: 'Todas las etapas' },
                    { value: 'DemandDrafted', label: 'Demanda Redactada' },
                    { value: 'FiledInCourt', label: 'Radicada en Juzgado' },
                    { value: 'NotificationServed', label: 'Emplazamiento Notificado' },
                    { value: 'EmbargoExecuted', label: 'Embargo Ejecutado' },
                    { value: 'HearingScheduled', label: 'Audiencia Fijada' },
                    { value: 'SentenceAwarded', label: 'Sentencia Dictada' },
                    { value: 'JudicialSettlement', label: 'Convenio Judicial' },
                    { value: 'ClosedRecovered', label: 'Cobrada / Liquidada' },
                  ]}
                />
              </div>
            </div>

            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowCaseModal(true)}
            >
              Radicar Nueva Demanda
            </VortexButton>
          </div>

          <VortexDataTable
            data={filteredCases}
            columns={litigationColumns}
            emptyText="No se encontraron expedientes judiciales en la consulta."
          />
        </div>
      )}

      {activeTab === 'embargoes' && (
        <div className="space-y-4">
          <div className="bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderStrong)] overflow-hidden shadow">
            <div className="p-4 bg-[var(--vtx-bgSurface)] border-b border-[var(--vtx-borderStrong)] flex justify-between items-center">
              <div>
                <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Bienes y Cuentas Bajo Mandamiento Judicial de Aseguramiento</h3>
                <p className="text-xs text-[var(--vtx-textMuted)]">Embargos trabados para garantizar el cobro del adeudo mercantil.</p>
              </div>
            </div>

            <VortexDataTable
              data={embargoes}
              columns={embargoColumns}
              emptyText="No hay bienes asegurados ni embargos precautorios registrados."
            />
          </div>
        </div>
      )}

      {activeTab === 'agreements' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center bg-[var(--vtx-bgElevated)] p-4 rounded-lg border border-[var(--vtx-borderStrong)]">
            <div>
              <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Convenios Transaccionales de Pago Ratificados</h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">Reestructuración de adeudos morosos mediante calendario de cuotas y pagarés mercantiles.</p>
            </div>
            <VortexButton
              variant="primary"
              onClick={() => setShowAgreementModal(true)}
            >
              🤝 Pactar Nuevo Convenio
            </VortexButton>
          </div>

          <VortexDataTable
            data={agreements}
            columns={agreementColumns}
            onRowClick={(a) => selectAgreement(a)}
            emptyText="No se encontraron convenios registrados."
          />
        </div>
      )}

      {activeTab === 'installments' && (
        <div className="space-y-4">
          <div className="bg-[var(--vtx-bgElevated)] p-4 rounded-lg border border-[var(--vtx-borderStrong)] flex flex-col md:flex-row justify-between items-start md:items-center gap-4">
            <div>
              <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">
                Pagarés Mercantiles y Cuotas Programadas
                {selectedAgreement ? ` — Convenio ${selectedAgreement.agreementFolio} (${selectedAgreement.customerName})` : ''}
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Títulos de crédito avalados (Art. 170 LGTOC) con amortización por depósito bancario y entrega física de pagaré al deudor.
              </p>
            </div>
            {selectedAgreement && (
              <div className="text-xs bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)] px-3 py-1.5 rounded-lg">
                Convenio Seleccionado: <strong className="font-mono">{selectedAgreement.agreementFolio}</strong>
              </div>
            )}
          </div>

          <VortexDataTable
            data={installments}
            columns={installmentColumns}
            emptyText="Selecciona un convenio en la pestaña anterior para visualizar su desglose de pagarés."
          />
        </div>
      )}

      {activeTab === 'writeoffs' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center bg-[var(--vtx-bgElevated)] p-4 rounded-lg border border-[var(--vtx-borderStrong)]">
            <div>
              <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Castigo de Cartera Incobrable y Quebrantos Fiscales</h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Deducción fiscal conforme al Art. 27 Fracción XV de la Ley del Impuesto sobre la Renta (LISR) por notoria imposibilidad práctica de cobro.
              </p>
            </div>
            <VortexButton
              variant="danger"
              onClick={() => setShowWriteOffModal(true)}
            >
              📉 Autorizar Quebranto Fiscal
            </VortexButton>
          </div>

          <VortexDataTable
            data={writeOffs}
            columns={writeOffColumns}
            emptyText="No hay registros de quebranto fiscal ni castigos de cartera incobrable."
          />
        </div>
      )}

      {activeTab === 'browsers' && (
        <div className="space-y-4">
          <div className="flex flex-wrap gap-2 bg-[var(--vtx-bgElevated)] p-3 rounded-lg border border-[var(--vtx-borderStrong)]">
            <VortexButton
              variant={activeBrowserKey === 'browser-demandas-mercantiles' ? 'primary' : 'secondary'}
              size="sm"
              onClick={() => setActiveBrowserKey('browser-demandas-mercantiles')}
            >
              Demandas Mercantiles
            </VortexButton>

            <VortexButton
              variant={activeBrowserKey === 'browser-reporte-saldo-vencido-cobrado' ? 'primary' : 'secondary'}
              size="sm"
              onClick={() => setActiveBrowserKey('browser-reporte-saldo-vencido-cobrado')}
            >
              Saldo Vencido Cobrado
            </VortexButton>

            <VortexButton
              variant={activeBrowserKey === 'browser-saldos-cliente-morosidad' ? 'primary' : 'secondary'}
              size="sm"
              onClick={() => setActiveBrowserKey('browser-saldos-cliente-morosidad')}
            >
              Morosidad de Clientes
            </VortexButton>

            <VortexButton
              variant={activeBrowserKey === 'browser-saldos-facturas-insolutas' ? 'primary' : 'secondary'}
              size="sm"
              onClick={() => setActiveBrowserKey('browser-saldos-facturas-insolutas')}
            >
              Facturas Insolutas
            </VortexButton>

            <VortexButton
              variant={activeBrowserKey === 'browser-autorizar-convenios' ? 'primary' : 'secondary'}
              size="sm"
              onClick={() => setActiveBrowserKey('browser-autorizar-convenios')}
            >
              Autorización de Convenios
            </VortexButton>

            <VortexButton
              variant={activeBrowserKey === 'browser-embargos-precautorios' ? 'primary' : 'secondary'}
              size="sm"
              onClick={() => setActiveBrowserKey('browser-embargos-precautorios')}
            >
              Embargos Precautorios
            </VortexButton>
          </div>

          <div className="bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)] shadow">
            <DynamicBrowserGrid
              browserKey={activeBrowserKey}
              companyId={companyId}
              onRowClick={() => {}}
            />
          </div>
        </div>
      )}
    </>
  );
};
