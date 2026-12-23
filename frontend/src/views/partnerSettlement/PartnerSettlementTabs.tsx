import {
  FileSpreadsheet,
  CheckCircle,
  Download,
} from 'lucide-react';
import {
  VortexDataTable,
  VortexInput,
  VortexSelect,
  VortexButton,
  VortexDataTableColumn,
 useVortexI18n, } from '../../components/vortex';
import {
  SpecializedPartnerSettlementDto,
  AllyCarrierSettlementDto,
  YardMovementSettlementDto,
  TieDownCrewSettlementDto,
  PartnerSettlementAuditLogDto,
} from '../../types/modular-engine';
import { PartnerSettlementState } from './usePartnerSettlementState';

export interface PartnerSettlementTabsProps {
  state: PartnerSettlementState;
  partnerColumns: VortexDataTableColumn<SpecializedPartnerSettlementDto>[];
  allyColumns: VortexDataTableColumn<AllyCarrierSettlementDto>[];
  yardColumns: VortexDataTableColumn<YardMovementSettlementDto>[];
  tieDownColumns: VortexDataTableColumn<TieDownCrewSettlementDto>[];
  auditColumns: VortexDataTableColumn<PartnerSettlementAuditLogDto>[];
  onGenerateTreasuryLayout: () => void;
  onDownloadLayoutFile: () => void;
}

export const PartnerSettlementTabs = ({
  state,
  partnerColumns,
  allyColumns,
  yardColumns,
  tieDownColumns,
  auditColumns,
  onGenerateTreasuryLayout,
  onDownloadLayoutFile,
}: PartnerSettlementTabsProps) => {
  const { t } = useVortexI18n();
  const {
    activeTab,
    searchQuery,
    setSearchQuery,
    partnerStatusFilter,
    setPartnerStatusFilter,
    partnerSettlements,
    allySettlements,
    yardSettlements,
    tieDownSettlements,
    auditLogs,
    bankCode,
    setBankCode,
    selectedSettlementIds,
    treasuryResult,
  } = state;

  return (
    <>
      {activeTab === 'partners' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row gap-3 justify-between items-center bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
            <div className="flex items-center gap-3 w-full sm:w-auto">
              <div className="w-full sm:w-64">
                <VortexInput
                  placeholder={t('Buscar socio, RFC o folio...')}
                  value={searchQuery}
                  onChange={val => setSearchQuery(val)}
                />
              </div>

              <div className="w-48">
                <VortexSelect
                  value={partnerStatusFilter}
                  onChange={val => setPartnerStatusFilter(val)}
                  options={[
                    { value: '', label: 'Todos los Estados' },
                    { value: 'PENDIENTE_AUTORIZAR', label: 'Pendientes de Autorizar' },
                    { value: 'AUTORIZADA', label: 'Autorizadas' },
                    { value: 'RECHAZADA', label: 'Rechazadas' },
                    { value: 'DISPERSADA', label: 'Dispersadas' }
                  ]}
                />
              </div>
            </div>
          </div>

          <VortexDataTable<SpecializedPartnerSettlementDto>
            data={partnerSettlements.filter(p => {
              if (!searchQuery) return true;
              const q = searchQuery.toLowerCase();
              return p.folio.toLowerCase().includes(q) || p.partnerName.toLowerCase().includes(q) || p.partnerRfc.toLowerCase().includes(q);
            })}
            columns={partnerColumns}
            keyExtractor={p => String(p.id)}
            emptyMessage="No hay liquidaciones registradas para los filtros seleccionados."
          />
        </div>
      )}

      {activeTab === 'allies' && (
        <div className="space-y-4">
          <VortexDataTable<AllyCarrierSettlementDto>
            data={allySettlements}
            columns={allyColumns}
            keyExtractor={a => String(a.id)}
            emptyMessage="No hay liquidaciones a líneas aliadas registradas."
          />
        </div>
      )}

      {activeTab === 'yard' && (
        <div className="space-y-4">
          <VortexDataTable<YardMovementSettlementDto>
            data={yardSettlements}
            columns={yardColumns}
            keyExtractor={y => String(y.id)}
            emptyMessage="No hay movimientos de patio liquidados."
          />
        </div>
      )}

      {activeTab === 'tiedown' && (
        <div className="space-y-4">
          <VortexDataTable<TieDownCrewSettlementDto>
            data={tieDownSettlements}
            columns={tieDownColumns}
            keyExtractor={t => String(t.id)}
            emptyMessage="No hay servicios de amarradores liquidados."
          />
        </div>
      )}

      {activeTab === 'treasury' && (
        <div className="space-y-6">
          <div className="bg-[var(--vtx-bgElevated)] p-6 rounded-xl border border-[var(--vtx-borderStrong)] space-y-4">
            <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
              <FileSpreadsheet className="w-5 h-5 text-[var(--vtx-accentPrimary)]" />
              Generador de Layouts Bancarios para Dispersión Masiva
            </h2>
            <p className="text-sm text-[var(--vtx-textMuted)]">
              Seleccione las liquidaciones autorizadas en la pestaña de socios para consolidar un archivo de dispersión bancaria con acuse criptográfico Control.
            </p>

            <div className="flex flex-wrap items-center gap-4 pt-2">
              <div className="w-64">
                <VortexSelect
                  label="Formato de Banco"
                  value={bankCode}
                  onChange={val => setBankCode(val)}
                  options={[
                    { value: 'BBVA', label: 'BBVA Bancomer (Layout Multipagos TXT)' },
                    { value: 'BANAMEX', label: 'Citibanamex (Layout Pagos Interbancarios)' },
                    { value: 'SANTANDER', label: 'Santander (Layout Dispersión Enlace)' },
                    { value: 'SPEI', label: 'SPEI Universal (Transferencia Inmediata)' }
                  ]}
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textMuted)] uppercase mb-1">
                  Liquidaciones Seleccionadas
                </label>
                <span className="inline-block py-2 px-4 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderStrong)] text-sm font-bold text-[var(--vtx-textPrimary)] rounded-lg">
                  {selectedSettlementIds.length} partida(s)
                </span>
              </div>

              <div className="pt-5">
                <VortexButton
                  variant="primary"
                  onClick={onGenerateTreasuryLayout}
                  disabled={selectedSettlementIds.length === 0}
                  icon={FileSpreadsheet}
                >
                  Emitir Layout de Dispersión
                </VortexButton>
              </div>
            </div>

            {treasuryResult && (
              <div className="mt-4 p-5 bg-[var(--vtx-semanticCryoBg)] border border-[var(--vtx-semanticCryoBorder)] rounded-xl space-y-3">
                <div className="flex items-center justify-between">
                  <div className="flex items-center gap-2 text-[var(--vtx-textPrimary)] font-semibold text-base">
                    <CheckCircle className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
                    Lote Generado: {treasuryResult.batchFolio}
                  </div>
                  <VortexButton
                    variant="primary"
                    size="sm"
                    onClick={onDownloadLayoutFile}
                    icon={Download}
                  >
                    
                    {t('Descargar')} {treasuryResult.fileName}
                  </VortexButton>
                </div>
                <div className="grid grid-cols-1 md:grid-cols-3 gap-3 text-xs text-[var(--vtx-textSecondary)]">
                  <div>
                    <span className="font-semibold">Registros:</span> {treasuryResult.totalRecords} transferencias
                  </div>
                  <div>
                    <span className="font-semibold">Importe Total:</span> ${treasuryResult.totalAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN
                  </div>
                  <div className="truncate">
                    <span className="font-semibold">Folio de Control:</span> {treasuryResult.digitalSignatureSha256}
                  </div>
                </div>
              </div>
            )}
          </div>
        </div>
      )}

      {activeTab === 'audit' && (
        <div className="space-y-4">
          <VortexDataTable<PartnerSettlementAuditLogDto>
            data={auditLogs}
            columns={auditColumns}
            keyExtractor={log => String(log.id)}
            emptyMessage="No hay registros de auditoría disponibles."
          />
        </div>
      )}
    </>
  );
};
