import {
  VortexTabs,
  VortexBlockShell,
  VortexDataTable,
  VortexEmptyState,
 useVortexI18n, } from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import { Archive, Lock, Clock, Gauge, MapPin } from 'lucide-react';
import type {
  IsoArchiveLocationDto,
  IsoUncontrolledCopyLogDto,
  IsoDocumentPermissionDto,
  QualityDeliveryEstimateDto,
  VolumetricParameterDto,
  DeliveryLocationQualityDto,
} from '../../types/modular-engine';
import type { IsoQualityTabId } from './types';

interface IsoQualityTabsProps {
  activeTab: IsoQualityTabId;
  setActiveTab: (tab: IsoQualityTabId) => void;
  searchQuery: string;

  archiveLocations: IsoArchiveLocationDto[];
  uncontrolledCopies: IsoUncontrolledCopyLogDto[];
  permissions: IsoDocumentPermissionDto[];
  deliveryEstimates: QualityDeliveryEstimateDto[];
  volumetricParams: VolumetricParameterDto[];
  deliveryLocations: DeliveryLocationQualityDto[];

  archiveLocationColumns: VortexDataTableColumn<IsoArchiveLocationDto>[];
  uncontrolledCopyColumns: VortexDataTableColumn<IsoUncontrolledCopyLogDto>[];
  permissionColumns: VortexDataTableColumn<IsoDocumentPermissionDto>[];
  deliveryEstimateColumns: VortexDataTableColumn<QualityDeliveryEstimateDto>[];
  volumetricParamColumns: VortexDataTableColumn<VolumetricParameterDto>[];
  deliveryLocationColumns: VortexDataTableColumn<DeliveryLocationQualityDto>[];

  onOpenNewVault: () => void;
  onOpenGrantPerm: () => void;
  onOpenEstimate: () => void;
  onOpenVolumetric: () => void;
  onOpenLocation: () => void;
}

export function IsoQualityTabs({
  activeTab,
  setActiveTab,
  searchQuery,
  archiveLocations,
  uncontrolledCopies,
  permissions,
  deliveryEstimates,
  volumetricParams,
  deliveryLocations,
  archiveLocationColumns,
  uncontrolledCopyColumns,
  permissionColumns,
  deliveryEstimateColumns,
  volumetricParamColumns,
  deliveryLocationColumns,
  onOpenNewVault,
  onOpenGrantPerm,
  onOpenEstimate,
  onOpenVolumetric,
  onOpenLocation,
}: IsoQualityTabsProps) {
  const { t } = useVortexI18n();
  const tabs = [
    { id: 'boveda', label: 'Bóvedas & Custodia ISO', icon: Archive },
    { id: 'permisos', label: 'Matriz de Permisos SGC', icon: Lock },
    { id: 'sla', label: 'Aseguramiento SLA de Entrega', icon: Clock },
    { id: 'volumetrico', label: 'Controles Volumétricos', icon: Gauge },
    { id: 'geocercas', label: 'Localidades & Geocercas', icon: MapPin },
  ];

  return (
    <div className="space-y-6">
      <VortexTabs
        tabs={tabs}
        activeTab={activeTab}
        onChange={(tabId: any) => setActiveTab(tabId)}
      />

      {activeTab === 'boveda' && (
        <div className="space-y-6">
          <VortexBlockShell
            title={t('Bóvedas y Ubicaciones Físicas y Digitales de Archivo')}
            subtitle="ISO 9001:2015 § 7.5.3"
          >
            <VortexDataTable
              columns={archiveLocationColumns}
              data={archiveLocations.filter(
                (b) =>
                  !searchQuery ||
                  b.locationCode.toLowerCase().includes(searchQuery.toLowerCase()) ||
                  b.locationName.toLowerCase().includes(searchQuery.toLowerCase())
              )}
              rowKey="id"
              emptyMessage={t('No hay bóvedas registradas')}
            />
            {archiveLocations.length === 0 && (
              <VortexEmptyState
                title={t('No hay bóvedas registradas')}
                description="Comience registrando las ubicaciones de custodia física o almacenes de expedientes digitales."
                actionLabel="Crear Bóveda"
                onAction={onOpenNewVault}
              />
            )}
          </VortexBlockShell>

          <VortexBlockShell
            title={t('Bitácora de Copias Impresas No Controladas y Trazabilidad con Marca de Agua')}
            subtitle="Seguridad & Firmas Control"
          >
            <VortexDataTable
              columns={uncontrolledCopyColumns}
              data={uncontrolledCopies}
              rowKey="id"
              emptyMessage="No se han emitido copias impresas no controladas recientemente."
            />
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'permisos' && (
        <VortexBlockShell
          title={t('Matriz de Permisos de Seguridad y Privilegios en SGC')}
          subtitle={t('Acceso & Liberación')}
        >
          <VortexDataTable
            columns={permissionColumns}
            data={permissions.filter(
              (p) =>
                !searchQuery ||
                p.userLogin.toLowerCase().includes(searchQuery.toLowerCase()) ||
                p.userFullName.toLowerCase().includes(searchQuery.toLowerCase())
            )}
            rowKey="id"
            emptyMessage="No hay permisos otorgados"
          />
          {permissions.length === 0 && (
            <VortexEmptyState
              title="No hay permisos otorgados"
              description="Configure los privilegios de los usuarios y roles para la consulta y aprobación documental."
              actionLabel="Otorgar Permiso"
              onAction={onOpenGrantPerm}
            />
          )}
        </VortexBlockShell>
      )}

      {activeTab === 'sla' && (
        <VortexBlockShell
          title={t('Aseguramiento de Calidad y Monitoreo de Fechas SLA de Entrega')}
          subtitle="SLA & Tolerancias"
        >
          <VortexDataTable
            columns={deliveryEstimateColumns}
            data={deliveryEstimates.filter(
              (d) =>
                !searchQuery ||
                d.orderFolio.toLowerCase().includes(searchQuery.toLowerCase()) ||
                d.clientName.toLowerCase().includes(searchQuery.toLowerCase())
            )}
            rowKey="id"
            emptyMessage={t('No hay estimaciones de entrega registradas')}
          />
          {deliveryEstimates.length === 0 && (
            <VortexEmptyState
              title={t('No hay estimaciones de entrega registradas')}
              description="Ejecute estimaciones con IA y GPS para calcular ventanas SLA de llegada y mitigar desvíos."
              actionLabel="Estimar Fecha SLA"
              onAction={onOpenEstimate}
            />
          )}
        </VortexBlockShell>
      )}

      {activeTab === 'volumetrico' && (
        <VortexBlockShell
          title="Parámetros Volumétricos, Expansión Térmica y Calibración de Tanques"
          subtitle="NOM-005 / CRE / SAT"
        >
          <VortexDataTable
            columns={volumetricParamColumns}
            data={volumetricParams.filter(
              (v) =>
                !searchQuery ||
                v.parameterCode.toLowerCase().includes(searchQuery.toLowerCase()) ||
                v.tankEquipmentType.toLowerCase().includes(searchQuery.toLowerCase()) ||
                v.calibrationCertificateFolio.toLowerCase().includes(searchQuery.toLowerCase())
            )}
            rowKey="id"
            emptyMessage="No hay parámetros volumétricos registrados"
          />
          {volumetricParams.length === 0 && (
            <VortexEmptyState
              title="No hay parámetros volumétricos registrados"
              description="Registre calibraciones metrológicas y tolerancias térmicas de expansión para autotanques y pipas."
              actionLabel="Registrar Parámetro"
              onAction={onOpenVolumetric}
            />
          )}
        </VortexBlockShell>
      )}

      {activeTab === 'geocercas' && (
        <VortexBlockShell
          title={t('Localidades de Pedido, Puntos de Descarga Homologados y Geocercas')}
          subtitle="Seguridad Operativa / Seguridad"
        >
          <VortexDataTable
            columns={deliveryLocationColumns}
            data={deliveryLocations.filter(
              (l) =>
                !searchQuery ||
                l.locationCode.toLowerCase().includes(searchQuery.toLowerCase()) ||
                l.locationName.toLowerCase().includes(searchQuery.toLowerCase()) ||
                l.fullAddress.toLowerCase().includes(searchQuery.toLowerCase())
            )}
            rowKey="id"
            emptyMessage={t('No hay localidades ni geocercas registradas')}
          />
          {deliveryLocations.length === 0 && (
            <VortexEmptyState
              title={t('No hay localidades ni geocercas registradas')}
              description="Homologue los puntos de entrega y plantas de clientes con protocolos de seguridad e inspección."
              actionLabel="Registrar Localidad"
              onAction={onOpenLocation}
            />
          )}
        </VortexBlockShell>
      )}
    </div>
  );
}
