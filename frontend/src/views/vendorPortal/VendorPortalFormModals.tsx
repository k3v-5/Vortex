import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import { VendorPortalState } from './useVendorPortalState';
import { VendorPortalOperations } from './useVendorPortalOperations';

interface VendorPortalFormModalsProps {
  state: VendorPortalState;
  operations: VendorPortalOperations;
}

export const VendorPortalFormModals: React.FC<VendorPortalFormModalsProps> = ({
  state,
  operations,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {state.showAppointmentModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowAppointmentModal(false)}
          title={t('Agendar Cita en Muelle (Dock Scheduling)')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={operations.handleScheduleAppointment} className="space-y-3">
            <VortexSelect
              label="Tipo de Cita"
              value={state.appointmentPayload.appointmentType}
              onChange={(val) =>
                state.setAppointmentPayload({
                  ...state.appointmentPayload,
                  appointmentType: val,
                })
              }
              options={[
                {
                  value: 'ENTREGA_PROVEEDOR',
                  label: 'Entrega de Mercancía / Refacciones (Proveedor)',
                },
                { value: 'DESCARGA_TRANSFER', label: 'Descarga Transfer de Caja Seca' },
                { value: 'RECOLECCION_CARGA', label: 'Recolección de Embarque' },
              ]}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Inicio Programado"
                type="datetime-local"
                value={state.appointmentPayload.scheduledStartUtc}
                onChange={(val) =>
                  state.setAppointmentPayload({
                    ...state.appointmentPayload,
                    scheduledStartUtc: val,
                  })
                }
                required
              />
              <VortexInput
                label="Fin Programado"
                type="datetime-local"
                value={state.appointmentPayload.scheduledEndUtc}
                onChange={(val) =>
                  state.setAppointmentPayload({
                    ...state.appointmentPayload,
                    scheduledEndUtc: val,
                  })
                }
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Muelle Asignado"
                type="text"
                value={state.appointmentPayload.assignedDockDoor}
                onChange={(val) =>
                  state.setAppointmentPayload({
                    ...state.appointmentPayload,
                    assignedDockDoor: val,
                  })
                }
                required
              />
              <VortexInput
                label="Placas Unidad"
                type="text"
                value={state.appointmentPayload.vehiclePlates}
                onChange={(val) =>
                  state.setAppointmentPayload({
                    ...state.appointmentPayload,
                    vehiclePlates: val,
                  })
                }
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Operador')}
                type="text"
                value={state.appointmentPayload.driverName}
                onChange={(val) =>
                  state.setAppointmentPayload({
                    ...state.appointmentPayload,
                    driverName: val,
                  })
                }
                required
              />
              <VortexInput
                label="Teléfono Contacto"
                type="text"
                value={state.appointmentPayload.driverPhone}
                onChange={(val) =>
                  state.setAppointmentPayload({
                    ...state.appointmentPayload,
                    driverPhone: val,
                  })
                }
              />
            </div>

            <VortexInput
              label="Descripción de la Carga"
              type="text"
              value={state.appointmentPayload.cargoDescription}
              onChange={(val) =>
                state.setAppointmentPayload({
                  ...state.appointmentPayload,
                  cargoDescription: val,
                })
              }
              required
            />

            <div className="flex justify-end gap-3 pt-3">
              <VortexButton
                variant="secondary"
                onClick={() => state.setShowAppointmentModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary">
                Confirmar Slot
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.showPreInvoiceModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowPreInvoiceModal(false)}
          title={t('Cargar Factura XML / PDF para Pre-Validación')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={operations.handleSubmitPreInvoice} className="space-y-3">
            <VortexInput
              label="Folio Fiscal (UUID SAT - 36 caracteres)"
              type="text"
              value={state.preInvoicePayload.uuid}
              onChange={(val) =>
                state.setPreInvoicePayload({ ...state.preInvoicePayload, uuid: val })
              }
              required
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Serie')}
                type="text"
                value={state.preInvoicePayload.serie}
                onChange={(val) =>
                  state.setPreInvoicePayload({ ...state.preInvoicePayload, serie: val })
                }
              />
              <VortexInput
                label={t('Folio')}
                type="text"
                value={state.preInvoicePayload.folioFactura}
                onChange={(val) =>
                  state.setPreInvoicePayload({
                    ...state.preInvoicePayload,
                    folioFactura: val,
                  })
                }
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Total Facturado"
                type="number"
                value={String(state.preInvoicePayload.total)}
                onChange={(val) =>
                  state.setPreInvoicePayload({
                    ...state.preInvoicePayload,
                    total: Number(val),
                  })
                }
                required
              />
              <VortexSelect
                label={t('Moneda')}
                value={state.preInvoicePayload.currency}
                onChange={(val) =>
                  state.setPreInvoicePayload({ ...state.preInvoicePayload, currency: val })
                }
                options={[
                  { value: 'MXN', label: 'MXN - Pesos Mexicanos' },
                  { value: 'USD', label: 'USD - Dólares Americanos' },
                ]}
              />
            </div>

            <VortexInput
              label="Evidencia POD (Proof of Delivery / Firma Destinatario)"
              type="text"
              value={state.preInvoicePayload.podEvidenceUrl || ''}
              onChange={(val) =>
                state.setPreInvoicePayload({
                  ...state.preInvoicePayload,
                  podEvidenceUrl: val,
                })
              }
              placeholder="https://storage.vortex.com/pods/pod.pdf"
            />

            <div className="flex justify-end gap-3 pt-3">
              <VortexButton
                variant="secondary"
                onClick={() => state.setShowPreInvoiceModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary">
                Pre-Validar SAT & 3-Way
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.selectedSubmissionForObs && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setSelectedSubmissionForObs(null)}
          title={`Bitácora de Observaciones - ${state.selectedSubmissionForObs.folio}`}
          maxWidthClass="max-w-lg"
        >
          <div className="space-y-4">
            <div className="max-h-48 overflow-y-auto space-y-2 border border-[var(--vtx-borderDefault)] p-3 rounded-lg text-xs">
              {state.selectedSubmissionForObs.observations?.map((obs) => (
                <div key={obs.id} className="p-2 bg-[var(--vtx-bgSurface)] rounded border border-[var(--vtx-borderDefault)]">
                  <div className="flex justify-between font-semibold text-[var(--vtx-textPrimary)]">
                    <span>{obs.subject}</span>
                    <span className="text-[var(--vtx-textMuted)]">{obs.createdByRole}</span>
                  </div>
                  <p className="mt-1 text-[var(--vtx-textSecondary)]">{obs.comment}</p>
                </div>
              ))}
              {(!state.selectedSubmissionForObs.observations ||
                state.selectedSubmissionForObs.observations.length === 0) && (
                <p className="text-[var(--vtx-textMuted)] text-center py-2">
                  Sin observaciones registradas.
                </p>
              )}
            </div>

            <form onSubmit={operations.handleAddObservation} className="space-y-3">
              <VortexInput
                label="Asunto"
                type="text"
                value={state.observationPayload.subject}
                onChange={(val) =>
                  state.setObservationPayload({
                    ...state.observationPayload,
                    subject: val,
                  })
                }
                required
              />

              <VortexTextarea
                label="Comentario u Observación"
                value={state.observationPayload.comment}
                onChange={(val) =>
                  state.setObservationPayload({
                    ...state.observationPayload,
                    comment: val,
                  })
                }
                rows={3}
                required
              />

              <div className="flex justify-end gap-3 pt-3">
                <VortexButton
                  variant="secondary"
                  onClick={() => state.setSelectedSubmissionForObs(null)}
                >
                  
                  {t('Cerrar')}
                </VortexButton>
                <VortexButton type="submit" variant="primary">
                  Guardar Observación
                </VortexButton>
              </div>
            </form>
          </div>
        </VortexModal>
      )}
    </>
  );
};
