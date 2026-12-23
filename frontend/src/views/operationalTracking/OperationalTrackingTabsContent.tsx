import React from 'react';
import {
  Navigation,
  Thermometer,
  AlertTriangle,
  Plus,
  ShieldAlert,
  ArrowRight,
  Eye,
} from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell,
  VortexStatusBadge,
  VortexSpinner,
  VortexDataTable,
  VortexDataTableColumn,
  VortexSelect,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import { LookupPicker } from '../../components/modular/LookupPicker';
import { TripLogDto } from '../../types/modular-engine';
import { OperationalTrackingTab } from './types';

interface OperationalTrackingTabsContentProps {
  activeTab: OperationalTrackingTab;
  companyId: number;
  loading: boolean;
  trips: TripLogDto[];
  tripColumns: VortexDataTableColumn<TripLogDto>[];
  statusFilter: string;
  setStatusFilter: (val: string) => void;
  refrigeratedOnly: boolean;
  setRefrigeratedOnly: (val: boolean) => void;
  selectedBrowserKey: string;
  setSelectedBrowserKey: (val: string) => void;
  selectedLookupKey: string;
  setSelectedLookupKey: (val: string) => void;
  lookupResult: string;
  setLookupResult: (val: string) => void;
  onViewDetail: (tripId: number) => void;
  onOpenCheckpointModal: (tripId: number) => void;
  onOpenObservationModal: (tripId: number) => void;
  onOpenDeviationModal: (tripId: number) => void;
}

export const OperationalTrackingTabsContent: React.FC<OperationalTrackingTabsContentProps> = ({
  activeTab,
  companyId,
  loading,
  trips,
  tripColumns,
  statusFilter,
  setStatusFilter,
  refrigeratedOnly,
  setRefrigeratedOnly,
  selectedBrowserKey,
  setSelectedBrowserKey,
  selectedLookupKey,
  setSelectedLookupKey,
  lookupResult,
  setLookupResult,
  onViewDetail,
  onOpenCheckpointModal,
  onOpenObservationModal,
  onOpenDeviationModal,
}) => {
  const { t: vt } = useVortexI18n();
  if (activeTab === 'active-trips') {
    return (
      <div className="space-y-4">
        <VortexBlockShell title={vt('Filtros de Búsqueda y Selección Operativa')}>
          <div className="flex flex-wrap items-center justify-between gap-4 p-4">
            <div className="flex flex-wrap items-center gap-3">
              <span className="text-xs font-semibold uppercase tracking-wider text-[var(--vtx-textMuted)]">
                Filtrar Estatus:
              </span>
              {['TODOS', 'EN_TRANSITO', 'PROGRAMADO', 'CARGANDO', 'DESCARGANDO', 'DETENIDO', 'FINALIZADO'].map((st) => (
                <VortexButton
                  key={st}
                  size="xs"
                  variant={statusFilter === st ? 'primary' : 'secondary'}
                  onClick={() => setStatusFilter(st)}
                >
                  {st}
                </VortexButton>
              ))}
            </div>

            <div className="flex items-center gap-3">
              <VortexCheckbox
                label="Solo Carga Refrigerada (Thermos)"
                checked={refrigeratedOnly}
                onChange={(checked) => setRefrigeratedOnly(checked)}
              />
            </div>
          </div>
        </VortexBlockShell>

        <VortexBlockShell title={vt('Bitácoras y Despachos en Seguimiento')}>
          {loading ? (
            <div className="flex justify-center p-12">
              <VortexSpinner size="lg" />
            </div>
          ) : (
            <VortexDataTable<TripLogDto>
              data={trips}
              columns={tripColumns}
              keyExtractor={(item) => String(item.id)}
              emptyMessage="No se encontraron bitácoras activas bajo los criterios actuales."
            />
          )}
        </VortexBlockShell>
      </div>
    );
  }

  if (activeTab === 'reefer-telemetry') {
    const reeferTrips = trips.filter((t) => t.isRefrigerated);
    return (
      <div className="space-y-4">
        <VortexBlockShell
          title={vt('Monitoreo Especializado de Cajas Refrigeradas (Thermos)')}
          subtitle={vt('Lectura en tiempo real de sensores térmicos, setpoints autorizados y alertas de pérdida de frío')}
        >
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4 p-4">
            {reeferTrips.length === 0 ? (
              <div className="col-span-full py-8 text-center text-sm text-[var(--vtx-textMuted)]">
                No hay unidades refrigeradas en tránsito actualmente.
              </div>
            ) : (
              reeferTrips.map((trip) => (
                <div
                  key={trip.id}
                  className={`p-4 rounded-xl border ${
                    trip.isTemperatureAlarmActive
                      ? 'bg-[var(--vtx-semanticCritBg)] border-[var(--vtx-semanticCritBorder)]'
                      : 'bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]'
                  } space-y-3`}
                >
                  <div className="flex items-center justify-between">
                    <div className="flex items-center gap-2">
                      <Thermometer className={`w-5 h-5 ${trip.isTemperatureAlarmActive ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-semanticOkText)]'}`} />
                      <span className="font-bold text-sm text-[var(--vtx-textPrimary)]">{trip.unitEconomicNumber}</span>
                    </div>
                    <VortexStatusBadge status={trip.isTemperatureAlarmActive ? 'ALERTA TÉRMICA' : 'TEMPERATURA OK'} />
                  </div>

                  <div className="grid grid-cols-2 gap-2 pt-2 border-t border-[var(--vtx-borderStrong)]">
                    <div>
                      <div className="text-[10px] text-[var(--vtx-textMuted)]">Temp. Actual</div>
                      <div className={`text-xl font-black ${trip.isTemperatureAlarmActive ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-semanticOkText)]'}`}>
                        {trip.currentTemperatureCelsius !== undefined ? `${trip.currentTemperatureCelsius}°C` : 'N/D'}
                      </div>
                    </div>
                    <div>
                      <div className="text-[10px] text-[var(--vtx-textMuted)]">Setpoint Objetivo</div>
                      <div className="text-xl font-bold text-[var(--vtx-textPrimary)]">
                        {trip.reeferSetpointCelsius !== undefined ? `${trip.reeferSetpointCelsius}°C` : '--'}
                      </div>
                    </div>
                  </div>

                  <div className="text-xs text-[var(--vtx-textMuted)] space-y-1 pt-1">
                    <div>
                      
                      {vt('Ruta:')} <span className="text-[var(--vtx-textSecondary)] font-medium">{trip.routeName}</span>
                    </div>
                    <div>
                      
                      {vt('Operador:')} <span className="text-[var(--vtx-textSecondary)] font-medium">{trip.operatorName}</span>
                    </div>
                    <div>
                      
                      {vt('Remolque:')} <span className="text-[var(--vtx-textSecondary)] font-medium">{trip.trailer1Plate || 'N/A'}</span>
                    </div>
                  </div>

                  <div className="pt-2 flex justify-end">
                    <VortexButton variant="ghost" size="sm" onClick={() => onViewDetail(trip.id)} icon={Eye}>
                      Ver Telemetría
                    </VortexButton>
                  </div>
                </div>
              ))
            )}
          </div>
        </VortexBlockShell>
      </div>
    );
  }

  if (activeTab === 'checkpoints-events') {
    return (
      <div className="space-y-4">
        <VortexBlockShell
          title={vt('Gestión de Escalas, Puntos de Control y Arribos')}
          subtitle={vt('Bitácora secuencial de checkpoints para unidades en ruta activa')}
        >
          <div className="p-4 space-y-4">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              {trips.slice(0, 6).map((trip) => (
                <div
                  key={trip.id}
                  className="p-4 rounded-xl border border-[var(--vtx-borderStrong)] bg-[var(--vtx-bgElevated)] space-y-3"
                >
                  <div className="flex items-center justify-between">
                    <div>
                      <div className="font-bold text-sm text-[var(--vtx-textPrimary)]">
                        Viaje #{trip.id} — {trip.unitEconomicNumber}
                      </div>
                      <div className="text-xs text-[var(--vtx-textMuted)]">
                        {trip.originName} → {trip.destinationName}
                      </div>
                    </div>
                    <VortexButton size="sm" variant="primary" onClick={() => onOpenCheckpointModal(trip.id)} icon={Plus}>
                      Nueva Escala
                    </VortexButton>
                  </div>

                  <div className="text-xs text-[var(--vtx-textSecondary)] flex items-center justify-between pt-2 border-t border-[var(--vtx-borderStrong)]">
                    <span>
                      Odómetro actual: <strong>{(trip.currentOdometerKm ?? trip.initialOdometerKm).toLocaleString()} km</strong>
                    </span>
                    <VortexButton variant="ghost" size="xs" onClick={() => onViewDetail(trip.id)} icon={ArrowRight}>
                      Ver paradas registradas
                    </VortexButton>
                  </div>
                </div>
              ))}
            </div>
          </div>
        </VortexBlockShell>
      </div>
    );
  }

  if (activeTab === 'incidents-deviations') {
    return (
      <div className="space-y-4">
        <VortexBlockShell
          title={vt('Centro de Incidencias Operativas y Desvíos de Trayectoria')}
          subtitle="Registro preventivo y correctivo para contingencias en carretera"
        >
          <div className="p-4 space-y-4">
            <div className="flex items-center justify-between pb-3 border-b border-[var(--vtx-borderStrong)]">
              <div className="text-sm font-semibold text-[var(--vtx-textPrimary)]">
                Registro de Eventualidades y Novedades en Ruta
              </div>
              <div className="flex items-center gap-2">
                <VortexButton
                  size="sm"
                  variant="ghost"
                  onClick={() => trips.length > 0 && onOpenObservationModal(trips[0].id)}
                  icon={AlertTriangle}
                >
                  Nueva Observación
                </VortexButton>
                <VortexButton
                  size="sm"
                  variant="primary"
                  onClick={() => trips.length > 0 && onOpenDeviationModal(trips[0].id)}
                  icon={Navigation}
                >
                  Reportar Desvío
                </VortexButton>
              </div>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
              <div className="p-4 rounded-xl border border-[var(--vtx-borderStrong)] bg-[var(--vtx-bgElevated)] space-y-2">
                <div className="flex items-center gap-2 text-[var(--vtx-semanticWarnText)] font-bold text-sm">
                  <AlertTriangle className="w-4 h-4" />
                  <span>Incidencias de Tráfico / Clima</span>
                </div>
                <p className="text-xs text-[var(--vtx-textMuted)]">
                  Reportes de congestionamiento, cortes carreteros o clima adverso que afecten la hora estimada de llegada.
                </p>
              </div>

              <div className="p-4 rounded-xl border border-[var(--vtx-borderStrong)] bg-[var(--vtx-bgElevated)] space-y-2">
                <div className="flex items-center gap-2 text-[var(--vtx-semanticWarnText)] font-bold text-sm">
                  <Navigation className="w-4 h-4" />
                  <span>Desvíos de Ruta Autorizados</span>
                </div>
                <p className="text-xs text-[var(--vtx-textMuted)]">
                  Auditoría de desvíos aprobados por jefatura de tráfico con justificación operativa o contingencia de seguridad.
                </p>
              </div>

              <div className="p-4 rounded-xl border border-[var(--vtx-borderStrong)] bg-[var(--vtx-bgElevated)] space-y-2">
                <div className="flex items-center gap-2 text-[var(--vtx-semanticCritText)] font-bold text-sm">
                  <ShieldAlert className="w-4 h-4" />
                  <span>Rutas Truncadas</span>
                </div>
                <p className="text-xs text-[var(--vtx-textMuted)]">
                  Bitácora de viajes cancelados o interrumpidos por causas de fuerza mayor o fallas mecánicas de gravedad.
                </p>
              </div>
            </div>
          </div>
        </VortexBlockShell>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      <VortexBlockShell
        title={vt('Navegadores Dinámicos de Seguimiento Operativo')}
        subtitle={vt('Consultas tabulares unificadas de telemetría, asignaciones y eventos de ruta')}
      >
        <div className="p-4 space-y-4">
          <div className="flex flex-wrap gap-2 pb-3 border-b border-[var(--vtx-borderStrong)]">
            {[
              { key: 'detalle-seguimiento', label: 'Detalle Seguimiento' },
              { key: 'detalle-seguimiento-bitacora', label: 'Bitácoras de Seguimiento' },
              { key: 'detalle-observaciones-seguimiento', label: 'Observaciones de Ruta' },
              { key: 'brw-seguimiento-num-serie', label: 'Seguimiento por N° Serie' },
              { key: 'brw-reporte-seguimiento-maquinaria', label: 'Seguimiento Maquinaria' },
              { key: 'brw-mod-rutas-asignacion', label: 'Modificación de Rutas' },
              { key: 'frm-mapa-ruta-cliente-gmv4-seguimiento', label: 'Telemetría Mapa GM' },
            ].map((item) => (
              <VortexButton
                key={item.key}
                size="xs"
                variant={selectedBrowserKey === item.key ? 'primary' : 'secondary'}
                onClick={() => setSelectedBrowserKey(item.key)}
              >
                {item.label}
              </VortexButton>
            ))}
          </div>

          <div className="min-h-[400px]">
            <DynamicBrowserGrid browserKey={selectedBrowserKey} companyId={companyId} />
          </div>
        </div>
      </VortexBlockShell>

      <VortexBlockShell
        title="Selectores Unificados de Bitácoras & Seguimiento"
        subtitle="Prueba e interacción de componentes modulares de búsqueda asistida"
      >
        <div className="p-4 space-y-4">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <VortexSelect
                label="Catálogo de Selector Activo:"
                value={selectedLookupKey}
                onChange={(val) => setSelectedLookupKey(val)}
                options={[
                  { value: 'pick-seguimiento-bitacora', label: 'Bitácoras de Seguimiento (pick-seguimiento-bitacora)' },
                  { value: 'pick-seguimiento-viaje2', label: 'Viajes en Tránsito (pick-seguimiento-viaje2)' },
                  { value: 'pick-seguimiento-recoleccion', label: 'Órdenes de Recolección (pick-seguimiento-recoleccion)' },
                  { value: 'pick-comentarios-bitacora-seguimiento', label: 'Comentarios de Bitácora (pick-comentarios-bitacora-seguimiento)' },
                  { value: 'pick-estatus-bitacora-seguimiento-logistica', label: 'Estatus Logístico (pick-estatus-bitacora-seguimiento-logistica)' },
                  { value: 'pick-bitacora-fin-ruta', label: 'Causales Fin de Ruta (pick-bitacora-fin-ruta)' },
                  { value: 'pick-motivo-ruta-truncada', label: 'Motivos Ruta Truncada (pick-motivo-ruta-truncada)' },
                ]}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Componente LookupPicker:
              </label>
              <LookupPicker
                lookupKey={selectedLookupKey}
                companyId={companyId}
                placeholder={`Seleccionar elemento de ${selectedLookupKey}...`}
                onSelect={(item) => setLookupResult(JSON.stringify(item, null, 2))}
              />
            </div>
          </div>

          {lookupResult && (
            <div className="p-3 rounded-lg bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)]">
              <div className="text-[10px] font-semibold text-[var(--vtx-textMuted)] uppercase mb-1">
                
                {vt('Elemento Seleccionado:')}
              </div>
              <pre className="text-xs text-[var(--vtx-semanticOkText)] font-mono overflow-x-auto">{lookupResult}</pre>
            </div>
          )}
        </div>
      </VortexBlockShell>
    </div>
  );
};
