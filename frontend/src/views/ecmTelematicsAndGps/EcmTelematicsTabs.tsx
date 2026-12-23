import {
  VortexTabs,
  VortexInput,
  VortexButton,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import {
  Gauge,
  Activity,
  Radio,
  ShieldCheck,
  Navigation,
  Search,
  Plus,
  AlertTriangle,
  MapPin,
} from 'lucide-react';
import {
  EcmDownloadAuditRecordDto,
  EcmCriticalEngineEventDto,
  GpsExternalDeviceHardwareDto,
  GpsDeviceReplacementRequestDto,
  LatestAssetPositionDto,
  HistoricalPositionPointDto,
} from '../../types/modular-engine';
import {
  getDownloadColumns,
  getEventColumns,
} from './ecmTelematicsColumns';
import {
  getHardwareColumns,
  getReplacementColumns,
} from './ecmTelematicsHardwareColumns';
import { EcmTelematicsTabId } from './useEcmTelematicsState';

interface EcmTelematicsTabsProps {
  activeTab: EcmTelematicsTabId;
  onChangeTab: (id: EcmTelematicsTabId) => void;
  filterSearch: string;
  setFilterSearch: (val: string) => void;
  downloads: EcmDownloadAuditRecordDto[];
  events: EcmCriticalEngineEventDto[];
  hardwares: GpsExternalDeviceHardwareDto[];
  replacements: GpsDeviceReplacementRequestDto[];
  filteredDownloads: EcmDownloadAuditRecordDto[];
  filteredEvents: EcmCriticalEngineEventDto[];
  filteredHardwares: GpsExternalDeviceHardwareDto[];
  filteredReplacements: GpsDeviceReplacementRequestDto[];
  latestPositions: LatestAssetPositionDto[];
  selectedUnitTrail: HistoricalPositionPointDto[];
  selectedUnitIdForTrail: number;
  onSelectUnitForTrail: (unitId: number) => void;
  onOpenDownloadModal: () => void;
  onOpenEventModal: () => void;
  onOpenHardwareModal: () => void;
  onOpenReplacementModal: () => void;
  onOpenReview: (d: EcmDownloadAuditRecordDto) => void;
  onOpenCostAuth: (d: EcmDownloadAuditRecordDto) => void;
  onOpenResolveEvent: (e: EcmCriticalEngineEventDto) => void;
  onUpdateHardwareStatus: (id: number, status: string) => Promise<void>;
  onOpenAuthReplacement: (r: GpsDeviceReplacementRequestDto) => void;
  onOpenInstallReplacement: (r: GpsDeviceReplacementRequestDto) => void;
}

export function EcmTelematicsTabs({
  activeTab,
  onChangeTab,
  filterSearch,
  setFilterSearch,
  downloads,
  events,
  hardwares,
  replacements,
  filteredDownloads,
  filteredEvents,
  filteredHardwares,
  filteredReplacements,
  latestPositions,
  selectedUnitTrail,
  selectedUnitIdForTrail,
  onSelectUnitForTrail,
  onOpenDownloadModal,
  onOpenEventModal,
  onOpenHardwareModal,
  onOpenReplacementModal,
  onOpenReview,
  onOpenCostAuth,
  onOpenResolveEvent,
  onUpdateHardwareStatus,
  onOpenAuthReplacement,
  onOpenInstallReplacement,
}: EcmTelematicsTabsProps) {
  const { t } = useVortexI18n();
  const tabsConfig = [
    { id: 'downloads', label: 'Descargas ECM & Conciliación', icon: Gauge, badge: downloads.length },
    { id: 'events', label: 'Eventos Críticos & Telemetría CAN', icon: Activity, badge: events.length },
    { id: 'hardware', label: 'Hardware GPS & Módems Externos', icon: Radio, badge: hardwares.length },
    { id: 'replacements', label: 'Reposición de Hardware y Firma de Auditoría', icon: ShieldCheck, badge: replacements.length },
    { id: 'mapping', label: 'Cartografía Satelital & Rastreo en Vivo', icon: Navigation },
  ];

  const downloadColumns = getDownloadColumns(onOpenReview, onOpenCostAuth);
  const eventColumns = getEventColumns(onOpenResolveEvent);
  const hardwareColumns = getHardwareColumns(onUpdateHardwareStatus);
  const replacementColumns = getReplacementColumns(onOpenAuthReplacement, onOpenInstallReplacement);

  return (
    <div className="space-y-4">
      <VortexTabs
        tabs={tabsConfig}
        activeTab={activeTab}
        onChangeTab={(id) => onChangeTab(id as EcmTelematicsTabId)}
      />

      <div className="flex flex-col md:flex-row justify-between items-center gap-3 bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
        <div className="w-full md:w-96">
          <VortexInput
            placeholder={t('Buscar por unidad, operador, folio, marca...')}
            value={filterSearch}
            onChange={setFilterSearch}
            leadingIcon={Search}
          />
        </div>

        <div className="flex items-center gap-2 w-full md:w-auto">
          {activeTab === 'downloads' && (
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={onOpenDownloadModal}
            >
              Registrar Extracción ECM
            </VortexButton>
          )}

          {activeTab === 'events' && (
            <VortexButton
              variant="primary"
              icon={AlertTriangle}
              onClick={onOpenEventModal}
            >
              Registrar Evento Crítico
            </VortexButton>
          )}

          {activeTab === 'hardware' && (
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={onOpenHardwareModal}
            >
              Asignar Módem / SIM
            </VortexButton>
          )}

          {activeTab === 'replacements' && (
            <VortexButton
              variant="danger"
              icon={Plus}
              onClick={onOpenReplacementModal}
            >
              Solicitar Reposición
            </VortexButton>
          )}
        </div>
      </div>

      <div>
        {activeTab === 'downloads' && (
          <VortexDataTable
            data={filteredDownloads}
            columns={downloadColumns}
            emptyMessage="No hay registros de descargas telemáticas que coincidan con la búsqueda."
          />
        )}

        {activeTab === 'events' && (
          <VortexDataTable
            data={filteredEvents}
            columns={eventColumns}
            emptyMessage="No hay eventos telemáticos críticos registrados."
          />
        )}

        {activeTab === 'hardware' && (
          <VortexDataTable
            data={filteredHardwares}
            columns={hardwareColumns}
            emptyMessage="No hay dispositivos telemáticos registrados en catálogo."
          />
        )}

        {activeTab === 'replacements' && (
          <VortexDataTable
            data={filteredReplacements}
            columns={replacementColumns}
            emptyMessage="No hay solicitudes de reposición de hardware satelital registradas."
          />
        )}

        {activeTab === 'mapping' && (
          <div className="space-y-6">
            <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
              <div className="border border-[var(--vtx-borderStrong)] rounded-xl p-4 space-y-3 bg-[var(--vtx-bgElevated)]">
                <h3 className="font-bold text-[var(--vtx-textPrimary)] text-sm">Flota Monitoreada en Tiempo Real</h3>
                <div className="space-y-2 max-h-[420px] overflow-y-auto">
                  {latestPositions.map((pos) => (
                    <div
                      key={pos.unitId}
                      onClick={() => onSelectUnitForTrail(pos.unitId)}
                      className={`p-3 rounded-lg border text-sm cursor-pointer transition-colors ${
                        selectedUnitIdForTrail === pos.unitId
                          ? 'bg-[var(--vtx-semanticCryoBg)] border-[var(--vtx-semanticCryoBorder)] text-[var(--vtx-textPrimary)]'
                          : 'bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)] text-[var(--vtx-textSecondary)]'
                      }`}
                    >
                      <div className="flex justify-between items-center mb-1">
                        <span className="font-bold text-[var(--vtx-textPrimary)]">{pos.unitEconomicNumber}</span>
                        <span
                          className={`px-2 py-0.5 rounded text-[10px] font-bold ${
                            pos.ignitionOn ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]' : 'bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textMuted)]'
                          }`}
                        >
                          {pos.ignitionOn ? `${pos.speedKmH} km/h` : 'Motor Apagado'}
                        </span>
                      </div>
                      <p className="text-xs text-[var(--vtx-textMuted)] truncate">{pos.locationName}</p>
                      <div className="flex justify-between items-center text-[11px] text-[var(--vtx-textMuted)] mt-1">
                        <span>{pos.providerName}</span>
                        <span>{new Date(pos.lastReportUtc).toLocaleTimeString()}</span>
                      </div>
                    </div>
                  ))}
                </div>
              </div>

              <div className="lg:col-span-2 border border-[var(--vtx-borderStrong)] rounded-xl p-6 bg-[var(--vtx-bgSurface)] text-[var(--vtx-textPrimary)] flex flex-col justify-between min-h-[450px]">
                <div>
                  <div className="flex justify-between items-center mb-4">
                    <div className="flex items-center space-x-2">
                      <MapPin className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
                      <h4 className="font-bold text-base">
                        Corredor Satelital - Unidad T-{selectedUnitIdForTrail}
                      </h4>
                    </div>
                    <span className="text-xs bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)] px-3 py-1 rounded-full">
                      {selectedUnitTrail.length} puntos de telemetría registrados
                    </span>
                  </div>
                  <p className="text-xs text-[var(--vtx-textMuted)]">
                    Ruta México - Laredo (Autopista 85D / Carretera 57). Trazabilidad de geocercas seguras, eventos CAN y consumo instantáneo.
                  </p>
                </div>

                <div className="border border-[var(--vtx-borderStrong)] bg-[var(--vtx-bgElevated)] rounded-xl p-4 space-y-4 my-4">
                  <div className="flex justify-between text-xs text-[var(--vtx-textMuted)] font-mono">
                    <span>ORIGEN: Monterrey Terminal</span>
                    <span>DESTINO: Nuevo Laredo World Trade Bridge</span>
                  </div>
                  <div className="h-2 bg-[var(--vtx-bgSubtle)] rounded-full overflow-hidden relative">
                    <div className="h-full bg-[var(--vtx-accentPrimary)] w-3/4"></div>
                  </div>
                  <div className="grid grid-cols-3 gap-2 text-center text-xs">
                    <div className="p-2 bg-[var(--vtx-bgElevated)] rounded">
                      <span className="text-[var(--vtx-textMuted)] block text-[10px]">Última Coordenada</span>
                      <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">
                        {selectedUnitTrail[selectedUnitTrail.length - 1]?.latitude.toFixed(4) ?? '25.6866'},{' '}
                        {selectedUnitTrail[selectedUnitTrail.length - 1]?.longitude.toFixed(4) ?? '-100.3161'}
                      </span>
                    </div>
                    <div className="p-2 bg-[var(--vtx-bgElevated)] rounded">
                      <span className="text-[var(--vtx-textMuted)] block text-[10px]">Velocidad Promedio</span>
                      <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">76.4 km/h</span>
                    </div>
                    <div className="p-2 bg-[var(--vtx-bgElevated)] rounded">
                      <span className="text-[var(--vtx-textMuted)] block text-[10px]">Geocerca Segura</span>
                      <span className="font-semibold text-[var(--vtx-semanticOkText)]">Activa (CANACAR)</span>
                    </div>
                  </div>
                </div>

                <div className="flex justify-between items-center text-xs text-[var(--vtx-textMuted)] border-t border-[var(--vtx-borderDefault)] pt-3">
                  <span>Transmisión vía satélite Iridium / 4G LTE</span>
                  <span>Actualización cada 30 segundos</span>
                </div>
              </div>
            </div>
          </div>
        )}
      </div>
    </div>
  );
}
