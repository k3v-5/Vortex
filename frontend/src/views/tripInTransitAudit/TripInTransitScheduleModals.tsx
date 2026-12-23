import React from 'react';
import {
  CreateTripScheduleAdjustmentRequest,
  CancelRealArrivalRequest,
  ReleaseTripResourceRequest,
  TripInTransitModificationDto,
} from '../../types/modular-engine';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';

export interface TripInTransitScheduleModalsProps {
  isScheduleModalOpen: boolean;
  onCloseSchedule: () => void;
  scheduleForm: CreateTripScheduleAdjustmentRequest;
  setScheduleForm: React.Dispatch<React.SetStateAction<CreateTripScheduleAdjustmentRequest>>;
  onSubmitSchedule: (e: React.FormEvent) => void;

  isCancelArrivalModalOpen: boolean;
  onCloseCancelArrival: () => void;
  cancelArrivalForm: CancelRealArrivalRequest;
  setCancelArrivalForm: React.Dispatch<React.SetStateAction<CancelRealArrivalRequest>>;
  onSubmitCancelArrival: (e: React.FormEvent) => void;

  isReleaseModalOpen: boolean;
  onCloseRelease: () => void;
  releaseForm: ReleaseTripResourceRequest;
  setReleaseForm: React.Dispatch<React.SetStateAction<ReleaseTripResourceRequest>>;
  onSubmitRelease: (e: React.FormEvent) => void;

  isBitacoraViewerOpen: boolean;
  onCloseBitacoraViewer: () => void;
  selectedWaybillForViewer: string;
  latestModification?: TripInTransitModificationDto;

  loading: boolean;
}

export const TripInTransitScheduleModals: React.FC<TripInTransitScheduleModalsProps> = ({
  isScheduleModalOpen,
  onCloseSchedule,
  scheduleForm,
  setScheduleForm,
  onSubmitSchedule,
  isCancelArrivalModalOpen,
  onCloseCancelArrival,
  cancelArrivalForm,
  setCancelArrivalForm,
  onSubmitCancelArrival,
  isReleaseModalOpen,
  onCloseRelease,
  releaseForm,
  setReleaseForm,
  onSubmitRelease,
  isBitacoraViewerOpen,
  onCloseBitacoraViewer,
  selectedWaybillForViewer,
  latestModification,
  loading,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {isScheduleModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={onCloseSchedule}
          title={<>Ajuste de Horario de Ruta y Cita en Cliente</>}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onSubmitSchedule} className="p-6 space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">{t('Folio Viaje')}</label>
                <VortexInput
                  value={scheduleForm.waybillNumber}
                  onChange={(val) => setScheduleForm({ ...scheduleForm, waybillNumber: val })}
                  required
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Evento de Tiempo</label>
                <VortexSelect
                  value={scheduleForm.scheduleEventType}
                  onChange={(val) => setScheduleForm({ ...scheduleForm, scheduleEventType: val as any })}
                  options={[
                    { value: 'DESTINATION_ARRIVAL', label: 'Llegada a Destino / Cita' },
                    { value: 'REAL_DEPARTURE', label: 'Salida Real de Terminal' },
                    { value: 'LOADING_FINISH', label: 'Fin de Carga' },
                    { value: 'UNLOADING_FINISH', label: 'Fin de Descarga' },
                  ]}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Causa de Demora</label>
                <VortexSelect
                  value={scheduleForm.delayReasonCode}
                  onChange={(val) => setScheduleForm({ ...scheduleForm, delayReasonCode: val })}
                  options={[
                    { value: 'TRAFFIC', label: 'Tráfico / Congestionamiento' },
                    { value: 'WEATHER', label: 'Condición Climatológica Adversa' },
                    { value: 'MECHANICAL', label: 'Falla Mecánica en Ruta' },
                    { value: 'CLIENT_WAIT', label: 'Espera en Rampa de Cliente' },
                    { value: 'CUSTOMS_HOLD', label: 'Retén / Inspección Aduanal' },
                    { value: 'ACCIDENT', label: 'Siniestro Vial en Autopista' },
                  ]}
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Notificación al Cliente</label>
                <VortexSelect
                  value={scheduleForm.clientNotified ? '1' : '0'}
                  onChange={(val) => setScheduleForm({ ...scheduleForm, clientNotified: val === '1' })}
                  options={[
                    { value: '1', label: 'Sí (Notificado por Correo/EDI)' },
                    { value: '0', label: 'No (Falla de notificación)' },
                  ]}
                />
              </div>
            </div>

            <div>
              <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Justificación del Desfase de Horario</label>
              <VortexTextarea
                value={scheduleForm.justification}
                onChange={(val) => setScheduleForm({ ...scheduleForm, justification: val })}
                rows={2}
                placeholder={t('Detalle la causa para registro en bitácora...')}
                required
              />
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="secondary"
                onClick={onCloseSchedule}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
              >
                Registrar Ajuste
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {isCancelArrivalModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={onCloseCancelArrival}
          title={<>Cancelar Registro de Llegada Real</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSubmitCancelArrival} className="p-6 space-y-4 text-xs">
            <div>
              <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">{t('Folio Viaje')}</label>
              <VortexInput
                value={cancelArrivalForm.waybillNumber}
                onChange={(val) => setCancelArrivalForm({ ...cancelArrivalForm, waybillNumber: val })}
                required
              />
            </div>
            <div>
              <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Motivo de Cancelación</label>
              <VortexTextarea
                value={cancelArrivalForm.reason}
                onChange={(val) => setCancelArrivalForm({ ...cancelArrivalForm, reason: val })}
                rows={2}
                placeholder={t('Explique el error en la marcación de llegada...')}
                required
              />
            </div>
            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="secondary"
                onClick={onCloseCancelArrival}
              >
                
                {t('Cerrar')}
              </VortexButton>
              <VortexButton
                variant="danger"
                type="submit"
                loading={loading} disabled={loading}
              >
                
                {t('Confirmar Cancelación')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {isReleaseModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={onCloseRelease}
          title={<>Liberación de Recurso Sin Viaje Activo</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSubmitRelease} className="p-6 space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Tipo de Recurso</label>
                <VortexSelect
                  value={releaseForm.resourceType}
                  onChange={(val) => setReleaseForm({ ...releaseForm, resourceType: val as any })}
                  options={[
                    { value: 'TRACTOR', label: 'Tractocamión' },
                    { value: 'TRAILER', label: 'Remolque / Caja' },
                    { value: 'OPERATOR', label: 'Operador' },
                  ]}
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Código / No. Económico</label>
                <VortexInput
                  value={releaseForm.resourceCode}
                  onChange={(val) => setReleaseForm({ ...releaseForm, resourceCode: val.toUpperCase() })}
                  required
                />
              </div>
            </div>
            <div>
              <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Motivo de Liberación</label>
              <VortexTextarea
                value={releaseForm.reason}
                onChange={(val) => setReleaseForm({ ...releaseForm, reason: val })}
                rows={2}
                required
              />
            </div>
            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="secondary"
                onClick={onCloseRelease}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
              >
                Confirmar Liberación
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {isBitacoraViewerOpen && (
        <VortexModal
          isOpen={true}
          onClose={onCloseBitacoraViewer}
          title={<>Bitácora Oficial de Tráfico y Liquidación</>}
          maxWidthClass="max-w-4xl"
        >
          <div className="p-6 overflow-y-auto space-y-6 text-xs text-[var(--vtx-textSecondary)]">
            <div className="bg-[var(--vtx-bgCanvas)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] grid grid-cols-2 md:grid-cols-4 gap-4">
              <div>
                <span className="text-[var(--vtx-textMuted)] uppercase font-bold text-[10px] block">Carta Porte / Folio</span>
                <span className="text-base font-bold text-[var(--vtx-textPrimary)]">{selectedWaybillForViewer || '—'}</span>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)] uppercase font-bold text-[10px] block">Tracto / Remolque</span>
                <span className="text-sm font-semibold text-[var(--vtx-semanticOkText)]">
                  {latestModification?.newTractorCode || '—'} / {latestModification?.newTrailerCode || '—'}
                </span>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)] uppercase font-bold text-[10px] block">Operador Titular</span>
                <span className="text-sm font-semibold text-[var(--vtx-textPrimary)]">{latestModification?.newOperatorName || '—'}</span>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)] uppercase font-bold text-[10px] block">Ruta Oficial</span>
                <span className="text-sm font-semibold text-[var(--vtx-textPrimary)]">{latestModification?.newRouteName || '—'}</span>
              </div>
            </div>

            {latestModification ? (
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                <div className="bg-[var(--vtx-bgCanvas)] p-3 rounded-lg border border-[var(--vtx-borderDefault)] space-y-1">
                  <span className="font-bold text-[var(--vtx-textSecondary)] block">Última Modificación Registrada</span>
                  <p>{t('Tipo:')} <strong className="text-[var(--vtx-textPrimary)]">{latestModification.modificationType}</strong></p>
                  <p>Motivo: <strong className="text-[var(--vtx-textPrimary)]">{latestModification.reason}</strong></p>
                  <p>{t('Estatus:')} <strong className="text-[var(--vtx-textPrimary)]">{latestModification.operationalStatus}</strong></p>
                  <p>Autorizó: <strong className="text-[var(--vtx-textPrimary)]">{latestModification.authorizedBy || 'Pendiente'}</strong></p>
                </div>
                <div className="bg-[var(--vtx-bgCanvas)] p-3 rounded-lg border border-[var(--vtx-borderDefault)]">
                  <span className="font-bold text-[var(--vtx-textSecondary)] block mb-1">Firma Criptográfica Control</span>
                  <p className="font-mono text-[10px] text-[var(--vtx-semanticOkText)] break-all">
                    {latestModification.auditDigestSha256 || '—'}
                  </p>
                  <span className="text-[10px] text-[var(--vtx-textMuted)] mt-1 block">Certificación inmutable de tiempos y entrega.</span>
                </div>
              </div>
            ) : (
              <div className="text-center p-6 text-[var(--vtx-textMuted)] text-xs">
                No hay modificaciones registradas para este viaje.
              </div>
            )}

            <div className="flex justify-end pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="primary" onClick={() => window.print()}>
                
                {t('Imprimir')}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
