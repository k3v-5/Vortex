import React from 'react';
import { VortexModal, VortexButton, VortexInput, VortexSelect, VortexTextarea, useVortexI18n } from '../../components/vortex';
import type {
  CustomerIncidentNotificationDto,
  CreateCustomerIncidentNotificationDto,
  AcknowledgeCustomerNotificationDto,
  CreateCustomerSlaIncidentDto,
  CreateTripIncidentTypeCatalogDto,
} from '../../types/modular-engine';

export interface TripNotificationsAndSlaModalsProps {
  showNotifModal: boolean;
  setShowNotifModal: (open: boolean) => void;
  notifForm: CreateCustomerIncidentNotificationDto;
  setNotifForm: React.Dispatch<React.SetStateAction<CreateCustomerIncidentNotificationDto>>;
  handleSendNotification: (e: React.FormEvent) => Promise<void>;

  showAckModal: boolean;
  setShowAckModal: (open: boolean) => void;
  selectedNotification: CustomerIncidentNotificationDto | null;
  ackForm: AcknowledgeCustomerNotificationDto;
  setAckForm: React.Dispatch<React.SetStateAction<AcknowledgeCustomerNotificationDto>>;
  handleAcknowledgeNotification: (e: React.FormEvent) => Promise<void>;

  showSlaModal: boolean;
  setShowSlaModal: (open: boolean) => void;
  slaForm: CreateCustomerSlaIncidentDto;
  setSlaForm: React.Dispatch<React.SetStateAction<CreateCustomerSlaIncidentDto>>;
  handleCreateSla: (e: React.FormEvent) => Promise<void>;

  showTypeModal: boolean;
  setShowTypeModal: (open: boolean) => void;
  typeForm: CreateTripIncidentTypeCatalogDto;
  setTypeForm: React.Dispatch<React.SetStateAction<CreateTripIncidentTypeCatalogDto>>;
  handleCreateType: (e: React.FormEvent) => Promise<void>;
}

export const TripNotificationsAndSlaModals: React.FC<TripNotificationsAndSlaModalsProps> = (props) => {
  const { t } = useVortexI18n();
  const {
    showNotifModal,
    setShowNotifModal,
    notifForm,
    setNotifForm,
    handleSendNotification,

    showAckModal,
    setShowAckModal,
    selectedNotification,
    ackForm,
    setAckForm,
    handleAcknowledgeNotification,

    showSlaModal,
    setShowSlaModal,
    slaForm,
    setSlaForm,
    handleCreateSla,

    showTypeModal,
    setShowTypeModal,
    typeForm,
    setTypeForm,
    handleCreateType,
  } = props;

  return (
    <>
      {showNotifModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowNotifModal(false)}
          title={t('Emitir Minuta de Notificación al Cliente')}
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={handleSendNotification} className="p-6 space-y-4">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <VortexInput
                label="Folio Incidencia"
                required
                value={notifForm.incidentFolio}
                onChange={(val) => setNotifForm({ ...notifForm, incidentFolio: val })}
              />

              <VortexSelect
                label="Canal de Envío"
                value={notifForm.notificationMethod}
                onChange={(val) => setNotifForm({ ...notifForm, notificationMethod: val })}
                options={[
                  { value: 'CORREO_AUTOMATICO', label: 'CORREO AUTOMÁTICO' },
                  { value: 'PORTAL_CLIENTE', label: 'PORTAL CLIENTE / EDI' },
                  { value: 'LLAMADA_TORRE_CONTROL', label: 'LLAMADA TORRE CONTROL' },
                  { value: 'WHATSAPP_EMERGENCIA', label: 'WHATSAPP EMERGENCIA' },
                ]}
              />

              <VortexInput
                label="Nombre Contacto Cliente"
                required
                value={notifForm.customerContactName}
                onChange={(val) => setNotifForm({ ...notifForm, customerContactName: val })}
              />

              <VortexInput
                label={t('Correo Electrónico')}
                type="email"
                required
                value={notifForm.customerContactEmail}
                onChange={(val) => setNotifForm({ ...notifForm, customerContactEmail: val })}
              />

              <VortexInput
                label="Demora en Minutos"
                type="number"
                min={1}
                required
                value={notifForm.delayImpactMinutes}
                onChange={(val) => setNotifForm({ ...notifForm, delayImpactMinutes: Number(val) })}
              />

              <div className="md:col-span-2">
                <VortexTextarea
                  label="Justificación Formal del Desfase"
                  rows={3}
                  required
                  value={notifForm.justificationReason}
                  onChange={(val) => setNotifForm({ ...notifForm, justificationReason: val })}
                  placeholder={t('Detalles que sustentan la excepción OTD...')}
                />
              </div>
            </div>

            <div className="pt-4 border-t border-[var(--vtx-borderStrong)] flex items-center justify-end gap-3">
              <VortexButton
                variant="secondary"
                onClick={() => setShowNotifModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Enviar Notificación
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showAckModal && selectedNotification && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAckModal(false)}
          title="Registrar Acuse de Cliente"
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleAcknowledgeNotification} className="p-6 space-y-4">
            <div>
              <span className="text-xs text-[var(--vtx-textMuted)]">Minuta:</span>
              <p className="font-mono font-bold text-[var(--vtx-textPrimary)]">
                {selectedNotification.notificationFolio} • {selectedNotification.customerName}
              </p>
            </div>

            <VortexSelect
              label="Resolución del Cliente"
              value={ackForm.acknowledgmentStatus}
              onChange={(val) => setAckForm({ ...ackForm, acknowledgmentStatus: val })}
              options={[
                { value: 'EXCEPCION_ACEPTADA_SIN_PENALIZACION', label: 'EXCEPCIÓN ACEPTADA SIN PENALIZACIÓN' },
                { value: 'ACUSADO_RECIBIDO', label: 'ACUSADO RECIBIDO (CON PENALIZACIÓN)' },
                { value: 'CONTROVERSIA_ABIERTA', label: 'CONTROVERSIA ABIERTA' },
              ]}
            />

            <VortexInput
              label="Contacto que Confirma Acuse"
              required
              value={ackForm.acknowledgedByContact}
              onChange={(val) => setAckForm({ ...ackForm, acknowledgedByContact: val })}
            />

            <VortexTextarea
              label="Notas / Minuta del Acuse"
              rows={3}
              value={ackForm.notes ?? ''}
              onChange={(val) => setAckForm({ ...ackForm, notes: val })}
              placeholder="Número de folio de cita nuevo o minuta telefónica..."
            />

            <div className="pt-4 border-t border-[var(--vtx-borderStrong)] flex items-center justify-end gap-3">
              <VortexButton
                variant="secondary"
                onClick={() => setShowAckModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="success"
                type="submit"
              >
                Guardar Acuse
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showSlaModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowSlaModal(false)}
          title="Registrar Acuerdo SLA por Cliente"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateSla} className="p-6 space-y-4">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div className="md:col-span-2">
                <VortexInput
                  label={t('Razón Social Cliente')}
                  required
                  value={slaForm.customerName}
                  onChange={(val) => setSlaForm({ ...slaForm, customerName: val })}
                />
              </div>

              <VortexInput
                label="Tolerancia Gracia (Min)"
                type="number"
                min={0}
                required
                value={slaForm.allowedGracePeriodMinutes}
                onChange={(val) => setSlaForm({ ...slaForm, allowedGracePeriodMinutes: Number(val) })}
              />

              <VortexInput
                label="Penalización / Hora (MXN)"
                type="number"
                min={0}
                step={0.01}
                required
                value={slaForm.penaltyPerHourExcessAmount}
                onChange={(val) => setSlaForm({ ...slaForm, penaltyPerHourExcessAmount: Number(val) })}
              />

              <VortexInput
                label="Tope Máximo Penalización"
                type="number"
                min={0}
                step={0.01}
                required
                value={slaForm.maxPenaltyCapAmount}
                onChange={(val) => setSlaForm({ ...slaForm, maxPenaltyCapAmount: Number(val) })}
              />

              <VortexSelect
                label="Acta GN Exención"
                value={slaForm.requiresPoliceReportForForceMajeure ? 'SI' : 'NO'}
                onChange={(val) => setSlaForm({ ...slaForm, requiresPoliceReportForForceMajeure: val === 'SI' })}
                options={[
                  { value: 'NO', label: 'NO • Opcional / Reporte Aseguradora' },
                  { value: 'SI', label: 'SÍ • Obligatoria para Exención' },
                ]}
              />

              <div className="md:col-span-2">
                <VortexTextarea
                  label="Descripción del Acuerdo"
                  rows={2}
                  value={slaForm.description}
                  onChange={(val) => setSlaForm({ ...slaForm, description: val })}
                />
              </div>
            </div>

            <div className="pt-4 border-t border-[var(--vtx-borderStrong)] flex items-center justify-end gap-3">
              <VortexButton
                variant="secondary"
                onClick={() => setShowSlaModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Guardar Acuerdo SLA
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showTypeModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowTypeModal(false)}
          title="Nuevo Tipo de Incidencia Operativa"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateType} className="p-6 space-y-4">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <VortexInput
                label="Clave de Tipo"
                required
                value={typeForm.typeCode}
                onChange={(val) => setTypeForm({ ...typeForm, typeCode: val })}
              />

              <VortexSelect
                label={t('Categoría')}
                value={typeForm.category}
                onChange={(val) => setTypeForm({ ...typeForm, category: val })}
                options={[
                  { value: 'MECANICA', label: 'MECANICA' },
                  { value: 'VIAL_TRAFICO', label: 'VIAL_TRAFICO' },
                  { value: 'OPERACIONAL_CLIENTE', label: 'OPERACIONAL_CLIENTE' },
                  { value: 'CLIMATICA_FUERZA_MAYOR', label: 'CLIMATICA_FUERZA_MAYOR' },
                  { value: 'SEGURIDAD_PATRIMONIAL', label: 'SEGURIDAD_PATRIMONIAL' },
                ]}
              />

              <div className="md:col-span-2">
                <VortexInput
                  label={t('Nombre Descriptivo')}
                  required
                  value={typeForm.typeName}
                  onChange={(val) => setTypeForm({ ...typeForm, typeName: val })}
                />
              </div>

              <VortexSelect
                label="Severidad por Defecto"
                value={typeForm.defaultSeverityLevel}
                onChange={(val) => setTypeForm({ ...typeForm, defaultSeverityLevel: val })}
                options={[
                  { value: 'BAJA', label: 'BAJA' },
                  { value: 'MEDIA', label: 'MEDIA' },
                  { value: 'ALTA', label: 'ALTA' },
                  { value: 'CRITICA', label: 'CRÍTICA' },
                ]}
              />

              <VortexSelect
                label="Alerta Inmediata Cliente"
                value={typeForm.requiresImmediateCustomerAlert ? 'SI' : 'NO'}
                onChange={(val) => setTypeForm({ ...typeForm, requiresImmediateCustomerAlert: val === 'SI' })}
                options={[
                  { value: 'SI', label: 'SÍ' },
                  { value: 'NO', label: 'NO' },
                ]}
              />

              <div className="md:col-span-2">
                <VortexTextarea
                  label="Protocolo / Descripción"
                  rows={2}
                  value={typeForm.description}
                  onChange={(val) => setTypeForm({ ...typeForm, description: val })}
                />
              </div>
            </div>

            <div className="pt-4 border-t border-[var(--vtx-borderStrong)] flex items-center justify-end gap-3">
              <VortexButton
                variant="secondary"
                onClick={() => setShowTypeModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Guardar Tipo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
