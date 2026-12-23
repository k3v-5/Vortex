import React from 'react';
import {
  VortexTabs,
  VortexSpinner,
  VortexButton,
  VortexEmptyState,
  VortexDataTable,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import {
  Send,
  Search,
  Clock,
  DollarSign,
  TrendingUp,
  FileText,
} from 'lucide-react';
import type {
  ImssIdseTab,
  ImssIdseSummaryKpiDto,
  ImssAfiliatoryMovementDto,
  ImssIdseBatchResultDto,
  AppUserDto,
  UserAutomaticReportScheduleDto,
  UserOperationalKpiMetricDto,
  MonthlyCollectionCutoffDto,
  GenericReportExecutionDto,
} from './imssIdseAndUserSecurityTypes';
import {
  getMovementColumns,
  getBatchColumns,
  getUserColumns,
} from './imssIdseAndUserSecurityColumns';
import {
  getReportScheduleColumns,
  getCollectionCutoffColumns,
  getReportLogColumns,
} from './imssIdseAndUserSecurityReportsColumns';

interface ImssIdseAndUserSecurityTabsProps {
  activeTab: ImssIdseTab;
  setActiveTab: (tab: ImssIdseTab) => void;
  loading: boolean;
  kpis: ImssIdseSummaryKpiDto | null;
  movements: ImssAfiliatoryMovementDto[];
  selectedMovementIds: number[];
  setSelectedMovementIds: React.Dispatch<React.SetStateAction<number[]>>;
  batches: ImssIdseBatchResultDto[];
  usersList: AppUserDto[];
  userSearch: string;
  setUserSearch: (search: string) => void;
  userRoleFilter: string;
  setUserRoleFilter: (role: string) => void;
  reportSchedules: UserAutomaticReportScheduleDto[];
  operationalKpis: UserOperationalKpiMetricDto[];
  collectionCutoff: MonthlyCollectionCutoffDto[];
  reportLogs: GenericReportExecutionDto[];
  currentMovementType: string;
  onNewMovementClick: () => void;
  onGenerateBatch: (type: string) => void;
  onViewBatch: (batch: ImssIdseBatchResultDto) => void;
  onDownloadBatch: (batch: ImssIdseBatchResultDto) => void;
  onEditUser: (user: AppUserDto) => void;
  onToggleUser: (id: number) => void;
  loadAllData: () => Promise<void>;
}

export const ImssIdseAndUserSecurityTabs: React.FC<ImssIdseAndUserSecurityTabsProps> = ({
  activeTab,
  setActiveTab,
  loading,
  kpis,
  movements,
  selectedMovementIds,
  setSelectedMovementIds,
  batches,
  usersList,
  userSearch,
  setUserSearch,
  userRoleFilter,
  setUserRoleFilter,
  reportSchedules,
  operationalKpis,
  collectionCutoff,
  reportLogs,
  currentMovementType,
  onNewMovementClick,
  onGenerateBatch,
  onViewBatch,
  onDownloadBatch,
  onEditUser,
  onToggleUser,
  loadAllData,
}) => {
  const { t } = useVortexI18n();
  const tabs = [
    { id: 'altas', label: 'Altas y Reingresos (08)', count: kpis?.totalAltasPendientes },
    { id: 'bajas', label: 'Bajas de Personal (02)', count: kpis?.totalBajasPendientes },
    { id: 'modificaciones', label: 'Modificaciones Salario (07)', count: kpis?.totalModificacionesPendientes },
    { id: 'lotes', label: 'Lotes DISPMAG', count: kpis?.totalLotesGenerados },
    { id: 'usuarios', label: 'Seguridad y Usuarios', count: kpis?.totalUsuariosActivos },
    { id: 'reportes', label: 'Reportes y Métricas KPI', count: kpis?.totalReportesProgramados },
  ];

  return (
    <div className="rounded-xl border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] overflow-hidden shadow-sm">
      <div className="p-4 border-b border-[var(--vtx-borderDefault)]">
        <VortexTabs
          tabs={tabs}
          activeTab={activeTab}
          onChange={(tabId) => {
            setActiveTab(tabId as ImssIdseTab);
            setSelectedMovementIds([]);
          }}
        />
      </div>

      <div className="p-6">
        {loading ? (
          <div className="py-12 flex justify-center items-center">
            <VortexSpinner size="lg" />
          </div>
        ) : (
          <>
            {(activeTab === 'altas' || activeTab === 'bajas' || activeTab === 'modificaciones') && (
              <div className="space-y-4">
                <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-3">
                  <div className="text-sm text-[var(--vtx-textSecondary)]">
                    Movimientos listados correspondientes a Tipo <span className="font-semibold text-[var(--vtx-textPrimary)]">{currentMovementType}</span> ({activeTab.toUpperCase()}).
                  </div>
                  <div className="flex items-center gap-2">
                    <VortexButton
                      variant="primary"
                      onClick={() => onGenerateBatch(currentMovementType)}
                      disabled={selectedMovementIds.length === 0}
                      icon={Send}
                    >
                      Generar Lote DISPMAG ({selectedMovementIds.length})
                    </VortexButton>
                  </div>
                </div>

                {movements.length === 0 ? (
                  <VortexEmptyState
                    title={t('No hay movimientos pendientes')}
                    description={`No existen registros de movimientos afiliatorios tipo ${currentMovementType} pendientes de procesar.`}
                    actionLabel={`Registrar Movimiento (${currentMovementType})`}
                    onAction={onNewMovementClick}
                  />
                ) : (
                  <VortexDataTable
                    data={movements}
                    rowKey="id"
                    columns={getMovementColumns(
                      selectedMovementIds,
                      movements,
                      (checked) => {
                        if (checked) setSelectedMovementIds(movements.map((m) => m.id));
                        else setSelectedMovementIds([]);
                      },
                      (id, checked) => {
                        if (checked) setSelectedMovementIds((prev) => [...prev, id]);
                        else setSelectedMovementIds((prev) => prev.filter((item) => item !== id));
                      }
                    )}
                  />
                )}
              </div>
            )}

            {activeTab === 'lotes' && (
              <div className="space-y-4">
                <div className="text-sm text-[var(--vtx-textSecondary)]">
                  Historial de lotes formateados en layout DISPMAG (174 caracteres por línea) listos para transmisión directa al portal IMSS Desde Su Empresa (IDSE).
                </div>

                {batches.length === 0 ? (
                  <VortexEmptyState
                    title="No se han generado lotes DISPMAG"
                    description="Seleccione movimientos afiliatorios en las pestañas de Altas, Bajas o Modificaciones y presione 'Generar Lote DISPMAG'."
                  />
                ) : (
                  <VortexDataTable
                    data={batches}
                    rowKey="id"
                    columns={getBatchColumns(onViewBatch, onDownloadBatch)}
                  />
                )}
              </div>
            )}

            {activeTab === 'usuarios' && (
              <div className="space-y-4">
                <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-3">
                  <div className="flex items-center gap-2 w-full sm:w-auto">
                    <div className="flex-1 sm:w-64">
                      <VortexInput
                        placeholder={t('Buscar usuario o nombre...')}
                        value={userSearch}
                        onChange={setUserSearch}
                        onKeyDown={(e) => e.key === 'Enter' && loadAllData()}
                        leadingIcon={Search}
                      />
                    </div>
                    <div className="w-48">
                      <VortexSelect
                        value={userRoleFilter}
                        onChange={(val) => {
                          setUserRoleFilter(val);
                          loadAllData();
                        }}
                        options={[
                          { value: '', label: 'Todos los Roles' },
                          { value: 'ADMIN', label: 'ADMIN' },
                          { value: 'EJECUTIVO', label: 'EJECUTIVO' },
                          { value: 'ALMACEN', label: 'ALMACEN' },
                          { value: 'DISTRIBUIDOR', label: 'DISTRIBUIDOR' },
                          { value: 'OPERADOR', label: 'OPERADOR' },
                        ]}
                      />
                    </div>
                  </div>
                </div>

                <VortexDataTable
                  data={usersList}
                  rowKey="id"
                  columns={getUserColumns(onEditUser, onToggleUser)}
                />
              </div>
            )}

            {activeTab === 'reportes' && (
              <div className="space-y-6">
                <div>
                  <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)] mb-3 flex items-center gap-2">
                    <Clock className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" /> Reportes Automáticos Programados
                  </h3>
                  <VortexDataTable
                    data={reportSchedules}
                    rowKey="id"
                    columns={getReportScheduleColumns()}
                  />
                </div>

                <div>
                  <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)] mb-3 flex items-center gap-2">
                    <DollarSign className="w-5 h-5 text-[var(--vtx-semanticOkText)]" /> Corte Mensual de Cobranza por Ejecutivo
                  </h3>
                  <VortexDataTable
                    data={collectionCutoff}
                    rowKey="executiveUserId"
                    columns={getCollectionCutoffColumns()}
                  />
                </div>

                <div>
                  <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)] mb-3 flex items-center gap-2">
                    <TrendingUp className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" /> Métricas Operativas de Usuarios y Desempeño
                  </h3>
                  <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
                    {operationalKpis.map((k) => (
                      <div key={k.id} className="p-4 rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)]">
                        <div className="flex justify-between items-center mb-2">
                          <span className="font-semibold text-[var(--vtx-textPrimary)]">{k.username}</span>
                          <span className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">
                            {k.metricCategory}
                          </span>
                        </div>
                        <div className="space-y-1 text-xs text-[var(--vtx-textSecondary)]">
                          <div>Operaciones Atendidas: <span className="font-bold text-[var(--vtx-textPrimary)]">{k.operationsHandledCount}</span></div>
                          <div>Tiempo Promedio: <span className="font-medium text-[var(--vtx-textPrimary)]">{k.averageProcessingTimeMinutes.toFixed(1)} min</span></div>
                          <div>Cumplimiento SLA: <span className="font-bold text-[var(--vtx-semanticOkText)]">{k.slaComplianceRatePercentage.toFixed(1)}%</span></div>
                          <div className="text-[var(--vtx-textMuted)] pt-1 border-t border-[var(--vtx-borderDefault)]">Periodo: {k.evaluationPeriod}</div>
                        </div>
                      </div>
                    ))}
                  </div>
                </div>

                <div>
                  <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)] mb-3 flex items-center gap-2">
                    <FileText className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" /> Bitácora de Ejecución de Reportes Genéricos
                  </h3>
                  <VortexDataTable
                    data={reportLogs}
                    rowKey="id"
                    columns={getReportLogColumns()}
                  />
                </div>
              </div>
            )}
          </>
        )}
      </div>
    </div>
  );
};
