import React from 'react';
import {
  Users,
  Truck,
  CheckCircle2,
  FileCheck,
  AlertTriangle,
  Compass,
  Navigation,
  Clock,
  ShieldCheck,
  Plus,
  Radio,
} from 'lucide-react';
import {
  useVortexTheme,
  VortexBlockShell,
  VortexButton,
  VortexStatusBadge,
  VortexTabs,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import { CustomerPortalDataState, CustomerPortalOperations } from './customerPortalTypes';
import { CustomerPortalShipmentCards } from './CustomerPortalShipmentCards';

interface CustomerPortalTabsProps {
  state: CustomerPortalDataState;
  operations: CustomerPortalOperations;
}

export const CustomerPortalTabs: React.FC<CustomerPortalTabsProps> = ({ state, operations }) => {
  const { t } = useVortexI18n();
  const { colorMode } = useVortexTheme();
  const isDark = colorMode === 'dark';

  const {
    activeTab,
    setActiveTab,
    shipments,
    recentPositions,
    evidences,
    alerts,
    portalAccounts,
  } = state;

  const {
    setIsShipmentModalOpen,
    setIsGpsModalOpen,
    setIsCheckpointModalOpen,
    setIsEvidenceModalOpen,
    setIsAccountModalOpen,
    setIsResolveAlertModalOpen,
    setSelectedAlert,
    setEvidenceForm,
  } = operations;

  const tabsConfig = [
    { id: 'monitoreo_embarques', label: 'Monitoreo de Embarques', icon: Truck },
    { id: 'mapa_gps_vivo', label: 'Rastreo Satelital GPS', icon: Compass },
    { id: 'bitacora_logistica', label: 'Bitácora y Checkpoints', icon: Clock },
    { id: 'evidencias_pod', label: 'Evidencias Digitales POD', icon: FileCheck },
    { id: 'portal_cuentas', label: 'Cuentas de Extranet', icon: Users },
    { id: 'seguridad_suat', label: 'Seguridad y Alertas SUAT', icon: ShieldCheck },
  ];

  return (
    <div className="space-y-6">
      <VortexTabs
        tabs={tabsConfig}
        activeTab={activeTab}
        onChange={(tabId: string) => setActiveTab(tabId)}
      />

      {activeTab === 'monitoreo_embarques' && (
        <div className="space-y-6">
          <VortexBlockShell
            businessRulesKey="commercial"
            title={t('Explorador de Embarques y Fletes en Tránsito')}
            subtitle={t('Consulta integral de pedidos con origen, destino, unidad económica, operador y hora estimada de llegada (ETA).')}
            headerExtra={
              <VortexButton
                variant="secondary"
                icon={Plus}
                onClick={() => setIsShipmentModalOpen(true)}
              >
                Registrar Embarque
              </VortexButton>
            }
          >
            <DynamicBrowserGrid browserKey="seguimiento-pedidos-grid" />
          </VortexBlockShell>

          <CustomerPortalShipmentCards
            shipments={shipments}
            isDark={isDark}
            onAttachPod={(shipmentId, customerId) => {
              setEvidenceForm((prev: any) => ({ ...prev, shipmentId, customerId }));
              setIsEvidenceModalOpen(true);
            }}
          />
        </div>
      )}

      {activeTab === 'mapa_gps_vivo' && (
        <div className="space-y-6">
          <VortexBlockShell
            title="Telemetría y Posicionamiento Satelital en Tiempo Real"
            subtitle={t('Localización cartográfica de tractocamiones y semirremolques mediante proveedores AVL homologados.')}
            headerExtra={
              <VortexButton
                variant="secondary"
                icon={Radio}
                onClick={() => setIsGpsModalOpen(true)}
              >
                Emitir Reporte GPS
              </VortexButton>
            }
          >
            <div className="space-y-6">
              <DynamicBrowserGrid browserKey="posicion-activos-grid" />

              <div className={`p-4 rounded-xl border ${isDark ? 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]' : 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]'}`}>
                <h3 className="text-base font-semibold mb-3 flex items-center gap-2">
                  <Navigation className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                  Últimos Reportes de Telemetría Recibidos
                </h3>
                <VortexDataTable
                  data={recentPositions}
                  emptyMessage="No hay reportes de telemetría recientes."
                  columns={[
                    {
                      key: 'vehicleUnitEconomic',
                      header: 'Unidad',
                      render: (pos) => <span className="font-mono font-medium">{pos.vehicleUnitEconomic}</span>,
                    },
                    {
                      key: 'coords',
                      header: 'Coordenadas',
                      render: (pos) => <span className="font-mono">{pos.latitude.toFixed(4)}, {pos.longitude.toFixed(4)}</span>,
                    },
                    {
                      key: 'speedKmh',
                      header: 'Velocidad',
                      render: (pos) => <span className="font-semibold text-[var(--vtx-semanticOkText)]">{pos.speedKmh} km/h</span>,
                    },
                    {
                      key: 'address',
                      header: 'Ubicación Geocodificada',
                      render: (pos) => <span className="max-w-xs truncate">{pos.geocodedAddress || pos.nearestLocationName}</span>,
                    },
                    {
                      key: 'provider',
                      header: 'Dispositivo',
                      render: (pos) => (
                        <span className="px-2 py-0.5 rounded text-[10px] bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] font-mono">
                          {pos.telematicsProvider}
                        </span>
                      ),
                    },
                    {
                      key: 'timestamp',
                      header: 'Hora Reporte',
                      render: (pos) => <span className="text-[var(--vtx-textMuted)] text-xs">{new Date(pos.timestampUtc).toLocaleTimeString()}</span>,
                    },
                  ]}
                />
              </div>
            </div>
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'bitacora_logistica' && (
        <div className="space-y-6">
          <VortexBlockShell
            title={t('Bitácora Logística y Control de Checkpoints')}
            subtitle="Trazabilidad cronológica de eventos de patio, casetas de peaje, inspecciones y tiempos de cruce fronterizo."
            headerExtra={
              <VortexButton
                variant="secondary"
                icon={Clock}
                onClick={() => setIsCheckpointModalOpen(true)}
              >
                Nuevo Checkpoint
              </VortexButton>
            }
          >
            <DynamicBrowserGrid browserKey="eventos-bitacora-grid" />
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'evidencias_pod' && (
        <div className="space-y-6">
          <VortexBlockShell
            title={t('Bóveda Digital de Evidencias de Entrega (POD)')}
            subtitle={t('Comprobantes digitales firmados por el receptor, sellos de almacén y registro fotográfico de descarga con folio de control.')}
            headerExtra={
              <VortexButton
                variant="primary"
                icon={Plus}
                onClick={() => setIsEvidenceModalOpen(true)}
              >
                Cargar Evidencia POD
              </VortexButton>
            }
          >
            <VortexDataTable
              data={evidences}
              emptyMessage="No se han cargado evidencias POD para los fletes seleccionados."
              columns={[
                {
                  key: 'shipmentId',
                  header: 'Embarque',
                  render: (evi) => <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">ID #{evi.shipmentId}</span>,
                },
                {
                  key: 'docType',
                  header: 'Tipo de Documento',
                  render: (evi) => <span className="font-medium">{evi.documentType}</span>,
                },
                {
                  key: 'fileName',
                  header: 'Archivo / Extensión',
                  render: (evi) => {
                    const ext = evi.originalFileName ? evi.originalFileName.split('.').pop()?.toUpperCase() : 'DOC';
                    return (
                      <div className="space-y-0.5">
                        <p className="font-medium truncate max-w-xs">{evi.originalFileName}</p>
                        <p className="text-[10px] text-[var(--vtx-textMuted)] font-mono">{ext} · {(evi.fileSizeBytes / 1024).toFixed(1)} KB</p>
                      </div>
                    );
                  },
                },
                {
                  key: 'sha256',
                  header: 'Folio de Control',
                  render: (evi) => (
                    <span className="font-mono text-[10px] text-[var(--vtx-textMuted)] block max-w-xs truncate" title={evi.fileSha256Hash}>
                      {evi.fileSha256Hash ? `${evi.fileSha256Hash.substring(0, 16)}...` : 'N/A'}
                    </span>
                  ),
                },
                {
                  key: 'receivedBy',
                  header: 'Recibido Por',
                  render: (evi) => evi.receivedByPersonName || 'No especificado',
                },
                {
                  key: 'status',
                  header: 'Validación',
                  render: (evi) => (
                    <VortexStatusBadge
                      status={evi.isValidatedByAudit ? 'VERIFICADO' : 'PENDIENTE_VALIDACION'}
                    />
                  ),
                },
              ]}
            />
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'portal_cuentas' && (
        <div className="space-y-6">
          <VortexBlockShell
            title={t('Directorio de Cuentas de Acceso Extranet')}
            subtitle={t('Gestión de usuarios externos para clientes corporativos con permisos de visualización de pedidos y descarga documental.')}
            headerExtra={
              <VortexButton
                variant="primary"
                icon={Plus}
                onClick={() => setIsAccountModalOpen(true)}
              >
                Crear Usuario Extranet
              </VortexButton>
            }
          >
            <VortexDataTable
              data={portalAccounts}
              emptyMessage="No hay usuarios extranet registrados."
              columns={[
                {
                  key: 'username',
                  header: 'Usuario',
                  render: (acc) => <span className="font-semibold font-mono">{acc.username}</span>,
                },
                {
                  key: 'customerName',
                  header: 'Cliente / Razón Social',
                  render: (acc) => <span className="font-medium">{acc.customerName}</span>,
                },
                {
                  key: 'contactName',
                  header: 'Contacto',
                  render: (acc) => acc.contactName,
                },
                {
                  key: 'email',
                  header: 'Correo Electrónico',
                  render: (acc) => <span className="text-[var(--vtx-textMuted)]">{acc.email}</span>,
                },
                {
                  key: 'modules',
                  header: 'Módulos Habilitados',
                  render: (acc) => (
                    <span className="px-2 py-0.5 rounded text-[10px] bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] font-mono">
                      {acc.allowedModules}
                    </span>
                  ),
                },
                {
                  key: 'status',
                  header: 'Estatus',
                  render: (acc) => (
                    <span className={`px-2 py-0.5 rounded text-[10px] font-semibold ${acc.isActive ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]' : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'}`}>
                      {acc.isActive ? 'ACTIVO' : 'SUSPENDIDO'}
                    </span>
                  ),
                },
              ]}
            />
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'seguridad_suat' && (
        <div className="space-y-6">
          <VortexBlockShell
            title={t('Consola de Seguridad Logística SUAT y Alertas de Desvío')}
            subtitle={t('Detección de paradas no autorizadas, pérdida de señal satelital y desvío de geocercas contractuales.')}
          >
            <div className="space-y-4">
              {alerts.length === 0 ? (
                <div className="text-center py-8 text-[var(--vtx-textMuted)] text-sm">
                  <CheckCircle2 className="w-10 h-10 text-[var(--vtx-semanticOkText)] mx-auto mb-2" />
                  No existen alertas de seguridad pendientes. Todas las unidades operan en corredor seguro.
                </div>
              ) : (
                alerts.map((alt) => (
                  <div
                    key={alt.id}
                    className={`p-4 rounded-xl border flex flex-col md:flex-row md:items-center md:justify-between gap-4 ${
                      alt.severity === 'CRITICA'
                        ? 'bg-[var(--vtx-semanticCritBg)] border-[var(--vtx-semanticCritBorder)]'
                        : 'bg-[var(--vtx-semanticWarnBg)] border-[var(--vtx-semanticWarnBorder)]'
                    }`}
                  >
                    <div className="space-y-1">
                      <div className="flex items-center gap-2">
                        <AlertTriangle className={`w-4 h-4 ${alt.severity === 'CRITICA' ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-semanticWarnText)]'}`} />
                        <span className="font-bold text-sm">{alt.alertType}</span>
                        <span className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-bgSurface)] font-mono font-semibold">
                          {alt.shipmentFolio} - {alt.vehicleUnitEconomic}
                        </span>
                      </div>
                      <p className="text-xs text-[var(--vtx-textSecondary)]">{alt.locationDescription}</p>
                      <p className="text-[10px] text-[var(--vtx-textMuted)]">Disparada: {new Date(alt.triggeredAtUtc).toLocaleString()}</p>
                    </div>
                    <div>
                      <VortexButton
                        variant="secondary"
                        onClick={() => {
                          setSelectedAlert(alt);
                          setIsResolveAlertModalOpen(true);
                        }}
                      >
                        Atender y Resolver
                      </VortexButton>
                    </div>
                  </div>
                ))
              )}
            </div>
          </VortexBlockShell>
        </div>
      )}
    </div>
  );
};
