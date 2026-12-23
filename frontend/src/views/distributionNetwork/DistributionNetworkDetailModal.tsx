import React from 'react';
import {
  MapPin,
  Clock,
  Truck,
  FileCheck2,
  Users,
} from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexSpinner,
  VortexStatusBadge,
  VortexDataTable, useVortexI18n,
} from '../../components/vortex';
import {
  DistributionFacilityDetailDto,
  ConfigureFacilityAddressPayload,
  ConfigureOperatingSchedulePayload,
} from '../../types/modular-engine';
import { portalUserColumns } from './distributionNetworkColumns';

interface DistributionNetworkDetailModalProps {
  isOpen: boolean;
  onClose: () => void;
  loadingDetail: boolean;
  centerDetail: DistributionFacilityDetailDto | null;
  onConfigureAddress: (address: ConfigureFacilityAddressPayload) => void;
  onConfigureSchedule: (schedule: ConfigureOperatingSchedulePayload) => void;
  onOpenClientModal: () => void;
  onOpenSlaModal: () => void;
  onOpenUserModal: () => void;
}

export const DistributionNetworkDetailModal: React.FC<DistributionNetworkDetailModalProps> = ({
  isOpen,
  onClose,
  loadingDetail,
  centerDetail,
  onConfigureAddress,
  onConfigureSchedule,
  onOpenClientModal,
  onOpenSlaModal,
  onOpenUserModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={
        centerDetail
          ? `Expediente: ${centerDetail.center.commercialName} (${centerDetail.center.code})`
          : 'Cargando expediente...'
      }
      maxWidthClass="max-w-4xl"
    >
      {loadingDetail || !centerDetail ? (
        <div className="py-12 flex justify-center">
          <VortexSpinner size="lg" />
        </div>
      ) : (
        <div className="space-y-6">
          <div className="flex flex-wrap items-center gap-2 pb-4 border-b border-[var(--vtx-borderStrong)]">
            <VortexButton
              variant="secondary"
              size="sm"
              icon={MapPin}
              onClick={() => {
                if (centerDetail.address) {
                  onConfigureAddress({
                    streetAndNumber: centerDetail.address.streetAndNumber,
                    exteriorNumber: centerDetail.address.exteriorNumber,
                    interiorNumber: centerDetail.address.interiorNumber,
                    neighborhood: centerDetail.address.neighborhood,
                    zipCode: centerDetail.address.zipCode,
                    city: centerDetail.address.city,
                    state: centerDetail.address.state,
                    country: centerDetail.address.country,
                    municipality: centerDetail.address.municipality,
                    latitude: centerDetail.address.latitude,
                    longitude: centerDetail.address.longitude,
                    geofenceRadiusMeters: centerDetail.address.geofenceRadiusMeters,
                    validateDeliveryCoordinates: centerDetail.address.validateDeliveryCoordinates,
                    coordinateToleranceMeters: centerDetail.address.coordinateToleranceMeters,
                  });
                }
              }}
            >
              Configurar Dirección & Geocerca
            </VortexButton>
            <VortexButton
              variant="secondary"
              size="sm"
              icon={Clock}
              onClick={() => {
                if (centerDetail.schedule) {
                  onConfigureSchedule({
                    receptionHours: centerDetail.schedule.receptionHours,
                    contactPerson: centerDetail.schedule.contactPerson,
                    phoneNumber: centerDetail.schedule.phoneNumber,
                    managerEmail: centerDetail.schedule.managerEmail,
                    secondaryEmail: centerDetail.schedule.secondaryEmail,
                    notificationAlertsEnabled: centerDetail.schedule.notificationAlertsEnabled,
                    automaticDocDeliveryEnabled: centerDetail.schedule.automaticDocDeliveryEnabled,
                    remarks: centerDetail.schedule.remarks,
                  });
                }
              }}
            >
              Horarios & Contactos
            </VortexButton>
            <VortexButton
              variant="secondary"
              size="sm"
              icon={Truck}
              onClick={onOpenClientModal}
            >
              Vincular Cliente
            </VortexButton>
            <VortexButton
              variant="secondary"
              size="sm"
              icon={FileCheck2}
              onClick={onOpenSlaModal}
            >
              Registrar Acuerdo SLA
            </VortexButton>
            <VortexButton
              variant="secondary"
              size="sm"
              icon={Users}
              onClick={onOpenUserModal}
            >
              Usuario de Portal
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4 bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
            <div>
              <span className="text-xs text-[var(--vtx-textMuted)] block">Razón Social:</span>
              <span className="text-sm font-medium text-[var(--vtx-textPrimary)]">{centerDetail.center.legalName}</span>
            </div>
            <div>
              <span className="text-xs text-[var(--vtx-textMuted)] block">RFC / Registro Fiscal:</span>
              <span className="text-sm font-mono text-[var(--vtx-semanticCryoText)]">{centerDetail.center.taxId}</span>
            </div>
            <div>
              <span className="text-xs text-[var(--vtx-textMuted)] block">Zona Geográfica:</span>
              <span className="text-sm text-[var(--vtx-textPrimary)]">{centerDetail.center.zone}</span>
            </div>
            <div>
              <span className="text-xs text-[var(--vtx-textMuted)] block">Validación SAT Carta Porte:</span>
              <span className="text-sm font-medium text-[var(--vtx-semanticOkText)]">
                {centerDetail.center.requiresSatCartaPorteValidation ? 'Requerida' : 'Opcional'}
              </span>
            </div>
          </div>

          <div className="bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
            <h4 className="text-sm font-semibold text-[var(--vtx-textPrimary)] mb-2 flex items-center gap-2">
              <MapPin className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
              Ubicación Física & Geocerca de Arribo
            </h4>
            {centerDetail.address ? (
              <div className="grid grid-cols-1 md:grid-cols-3 gap-3 text-xs">
                <div>
                  <span className="text-[var(--vtx-textMuted)] block">Calle & Número:</span>
                  <span className="text-[var(--vtx-textPrimary)] font-medium">
                    {centerDetail.address.streetAndNumber} {centerDetail.address.exteriorNumber}
                  </span>
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)] block">Colonia & C.P.:</span>
                  <span className="text-[var(--vtx-textPrimary)] font-medium">
                    {centerDetail.address.neighborhood}, C.P. {centerDetail.address.zipCode}
                  </span>
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)] block">Ciudad / Municipio / Estado:</span>
                  <span className="text-[var(--vtx-textPrimary)] font-medium">
                    {centerDetail.address.city}, {centerDetail.address.state}
                  </span>
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)] block">Coordenadas GPS:</span>
                  <span className="text-[var(--vtx-semanticCryoText)] font-mono">
                    {centerDetail.address.latitude}, {centerDetail.address.longitude}
                  </span>
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)] block">Radio de Geocerca:</span>
                  <span className="text-[var(--vtx-textPrimary)] font-medium font-mono">
                    {centerDetail.address.geofenceRadiusMeters} m
                  </span>
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)] block">Tolerancia de Desvío:</span>
                  <span className="text-[var(--vtx-textPrimary)] font-medium font-mono">
                    {centerDetail.address.coordinateToleranceMeters} m
                  </span>
                </div>
              </div>
            ) : (
              <p className="text-xs text-[var(--vtx-semanticWarnText)]">
                No se ha configurado la ubicación geográfica ni la geocerca de esta instalación.
              </p>
            )}
          </div>

          <div className="bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
            <h4 className="text-sm font-semibold text-[var(--vtx-textPrimary)] mb-2 flex items-center gap-2">
              <Clock className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
              Horarios de Operación & Enlace
            </h4>
            {centerDetail.schedule ? (
              <div className="grid grid-cols-1 md:grid-cols-3 gap-3 text-xs">
                <div>
                  <span className="text-[var(--vtx-textMuted)] block">Ventana de Recepción:</span>
                  <span className="text-[var(--vtx-textPrimary)] font-medium">
                    {centerDetail.schedule.receptionHours}
                  </span>
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)] block">Contacto Responsable:</span>
                  <span className="text-[var(--vtx-textPrimary)] font-medium">
                    {centerDetail.schedule.contactPerson} ({centerDetail.schedule.phoneNumber})
                  </span>
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)] block">Correo de Notificaciones:</span>
                  <span className="text-[var(--vtx-semanticCryoText)] font-mono">
                    {centerDetail.schedule.managerEmail}
                  </span>
                </div>
              </div>
            ) : (
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Horarios y contactos de guardia pendientes de registro.
              </p>
            )}
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div className="bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
              <h4 className="text-sm font-semibold text-[var(--vtx-textPrimary)] mb-2 flex items-center gap-2">
                <Truck className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                Clientes Vinculados ({centerDetail.clientAssignments.length})
              </h4>
              {centerDetail.clientAssignments.length === 0 ? (
                <p className="text-xs text-[var(--vtx-textMuted)]">Sin clientes asignados.</p>
              ) : (
                <ul className="divide-y divide-[var(--vtx-borderDefault)] text-xs">
                  {centerDetail.clientAssignments.map((ca) => (
                    <li key={ca.id} className="py-2 flex justify-between items-center">
                      <div>
                        <span className="font-medium text-[var(--vtx-textPrimary)]">{ca.clientName}</span>
                        <span className="text-[var(--vtx-textMuted)] block text-[11px] font-mono">
                          
                          {t('Código:')} {ca.clientCode} | Convenio: {ca.agreementCode}
                        </span>
                      </div>
                      <VortexStatusBadge
                        status={ca.isActive ? 'success' : 'neutral'}
                        labelOverride={ca.isActive ? 'Activo' : 'Pausado'}
                      />
                    </li>
                  ))}
                </ul>
              )}
            </div>

            <div className="bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
              <h4 className="text-sm font-semibold text-[var(--vtx-textPrimary)] mb-2 flex items-center gap-2">
                <FileCheck2 className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                Acuerdos SLA ({centerDetail.slaAgreements.length})
              </h4>
              {centerDetail.slaAgreements.length === 0 ? (
                <p className="text-xs text-[var(--vtx-textMuted)]">Sin acuerdos de nivel de servicio.</p>
              ) : (
                <ul className="divide-y divide-[var(--vtx-borderDefault)] text-xs">
                  {centerDetail.slaAgreements.map((sla) => (
                    <li key={sla.id} className="py-2 flex justify-between items-center">
                      <div>
                        <span className="font-medium text-[var(--vtx-textPrimary)]">{sla.serviceLevelName}</span>
                        <span className="text-[var(--vtx-textMuted)] block text-[11px] font-mono">
                          
                          {t('Folio:')} {sla.agreementFolio} | Ventana: {sla.maxUnloadingWindowMinutes} min
                        </span>
                      </div>
                      <VortexStatusBadge
                        status={sla.isActive ? 'success' : 'neutral'}
                        labelOverride={sla.isActive ? 'Vigente' : 'Inactivo'}
                      />
                    </li>
                  ))}
                </ul>
              )}
            </div>
          </div>

          <div className="bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
            <h4 className="text-sm font-semibold text-[var(--vtx-textPrimary)] mb-2 flex items-center gap-2">
              <Users className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
              Cuentas de Acceso al Portal ({centerDetail.portalUsers.length})
            </h4>
            {centerDetail.portalUsers.length === 0 ? (
              <p className="text-xs text-[var(--vtx-textMuted)]">No hay usuarios de portal registrados.</p>
            ) : (
              <VortexDataTable
                data={centerDetail.portalUsers}
                columns={portalUserColumns}
              />
            )}
          </div>
        </div>
      )}
    </VortexModal>
  );
};
