import React from 'react';
import {
  Radio,
  Phone,
  Plus,
} from 'lucide-react';
import {
  VortexSelect,
  VortexDataTable,
  VortexButton,
  type VortexDataTableColumn, useVortexI18n,
} from '../../components/vortex';
import {
  AccidentClaimRecordItem,
  SecurityEscortMissionItem,
  RemoteEngineCutProtocolItem,
} from '../../types/modular-engine';
import { statusFilterOptions } from './types';

interface SecurityRiskTabsContentProps {
  activeTab: 'claims' | 'escorts' | 'engineCuts';
  statusFilter: string;
  setStatusFilter: (filter: string) => void;
  claims: AccidentClaimRecordItem[];
  escorts: SecurityEscortMissionItem[];
  engineCuts: RemoteEngineCutProtocolItem[];
  claimColumns: VortexDataTableColumn<AccidentClaimRecordItem>[];
  engineCutColumns: VortexDataTableColumn<RemoteEngineCutProtocolItem>[];
  onIncrementCheckpoint: (escort: SecurityEscortMissionItem) => Promise<void>;
}

export const SecurityRiskTabsContent: React.FC<SecurityRiskTabsContentProps> = ({
  activeTab,
  statusFilter,
  setStatusFilter,
  claims,
  escorts,
  engineCuts,
  claimColumns,
  engineCutColumns,
  onIncrementCheckpoint,
}) => {
  const { t } = useVortexI18n();
  return (
    <div>
      {activeTab === 'claims' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row items-center justify-between gap-4 p-4 border-b border-[var(--vtx-borderDefault)]">
            <div className="w-full sm:w-64">
              <VortexSelect
                size="sm"
                value={statusFilter}
                options={statusFilterOptions}
                onChange={(val) => setStatusFilter(String(val))}
              />
            </div>
            <div className="text-xs text-[var(--vtx-textMuted)]">
              
              {t('Mostrando')} {claims.length} siniestros registrados
            </div>
          </div>

          <VortexDataTable
            data={claims}
            columns={claimColumns}
            emptyMessage="No hay registros de siniestros para los criterios seleccionados."
          />
        </div>
      )}

      {activeTab === 'escorts' && (
        <div className="p-6">
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {escorts.length === 0 ? (
              <div className="col-span-3 text-center py-12 text-[var(--vtx-textMuted)]">
                No hay misiones de custodia patrimonial registradas.
              </div>
            ) : (
              escorts.map((escort) => (
                <div key={escort.id} className="border border-[var(--vtx-borderDefault)] rounded-xl p-5 hover:shadow-md transition-shadow bg-[var(--vtx-bgSurface)] flex flex-col justify-between">
                  <div>
                    <div className="flex items-center justify-between">
                      <span className="font-bold text-[var(--vtx-textPrimary)] text-sm">{escort.folio}</span>
                      <span className={`px-2 py-0.5 rounded-full text-[10px] font-bold ${
                        escort.status === 'EN_TRANSITO' ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]' :
                        escort.status === 'PROGRAMADA' ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]' :
                        'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)]'
                      }`}>
                        {escort.status}
                      </span>
                    </div>

                    <div className="mt-2 text-xs font-semibold text-[var(--vtx-semanticCryoText)] flex items-center gap-1">
                      <Radio className="w-3.5 h-3.5 text-[var(--vtx-semanticCryoText)]" />
                      {escort.escortType.replace(/_/g, ' ')}
                    </div>

                    <div className="mt-3 space-y-1.5 text-xs text-[var(--vtx-textSecondary)]">
                      <div className="flex items-center justify-between">
                        <span className="text-[var(--vtx-textMuted)]">Tracto / Remolque:</span>
                        <span className="font-semibold text-[var(--vtx-textPrimary)]">{escort.tractorEconomicNumber} / {escort.trailerEconomicNumber}</span>
                      </div>
                      <div className="flex items-center justify-between">
                        <span className="text-[var(--vtx-textMuted)]">{t('Operador:')}</span>
                        <span className="font-medium text-[var(--vtx-textSecondary)]">{escort.operatorName}</span>
                      </div>
                      <div className="flex items-center justify-between">
                        <span className="text-[var(--vtx-textMuted)]">Proveedor Seguridad:</span>
                        <span className="font-medium text-[var(--vtx-textSecondary)]">{escort.securityVendorName}</span>
                      </div>
                      <div className="flex items-center justify-between">
                        <span className="text-[var(--vtx-textMuted)]">Oficial a Cargo:</span>
                        <span className="font-semibold text-[var(--vtx-textPrimary)]">{escort.leadOfficerName}</span>
                      </div>
                      <div className="flex items-center justify-between">
                        <span className="text-[var(--vtx-textMuted)]">Corredor de Riesgo:</span>
                        <span className="font-semibold text-[var(--vtx-semanticCritText)] truncate max-w-[150px]">{escort.highRiskCorridorName}</span>
                      </div>
                    </div>

                    <div className="mt-3 p-2 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderDefault)] text-xs">
                      <div className="flex items-center justify-between font-semibold">
                        <span className="text-[var(--vtx-textMuted)]">Puntos de Control Reportados:</span>
                        <span className="text-[var(--vtx-semanticCryoText)] font-bold">{escort.checkpointsReportedCount}</span>
                      </div>
                    </div>
                  </div>

                  <div className="mt-4 pt-3 border-t border-[var(--vtx-borderDefault)] flex items-center justify-between">
                    <div className="text-[11px] text-[var(--vtx-textMuted)] flex items-center gap-1">
                      <Phone className="w-3 h-3" />
                      {escort.leadOfficerPhone}
                    </div>

                    <VortexButton
                      variant="secondary"
                      size="xs"
                      onClick={() => onIncrementCheckpoint(escort)}
                    >
                      <Plus className="w-3.5 h-3.5 mr-1" />
                      +1 Checkpoint
                    </VortexButton>
                  </div>
                </div>
              ))
            )}
          </div>
        </div>
      )}

      {activeTab === 'engineCuts' && (
        <div className="p-6">
          <VortexDataTable
            data={engineCuts}
            columns={engineCutColumns}
            emptyMessage="No hay registros de paro de motor remoto en la bitácora."
          />
        </div>
      )}
    </div>
  );
};
