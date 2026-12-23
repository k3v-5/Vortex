import React from 'react';
import {
  TripInTransitModificationDto,
  CreateTripInTransitModificationRequest,
  ReopenTripRequest,
} from '../../types/modular-engine';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';

export interface TripInTransitModModalsProps {
  isModModalOpen: boolean;
  onCloseMod: () => void;
  modForm: CreateTripInTransitModificationRequest;
  setModForm: React.Dispatch<React.SetStateAction<CreateTripInTransitModificationRequest>>;
  onSubmitMod: (e: React.FormEvent) => void;

  isAuthModalOpen: boolean;
  onCloseAuth: () => void;
  selectedModForAuth: TripInTransitModificationDto | null;
  authReason: string;
  setAuthReason: (val: string) => void;
  onAuthorize: (approve: boolean) => void;

  isReopenModalOpen: boolean;
  onCloseReopen: () => void;
  reopenForm: ReopenTripRequest;
  setReopenForm: React.Dispatch<React.SetStateAction<ReopenTripRequest>>;
  onSubmitReopen: (e: React.FormEvent) => void;

  loading: boolean;
}

export const TripInTransitModModals: React.FC<TripInTransitModModalsProps> = ({
  isModModalOpen,
  onCloseMod,
  modForm,
  setModForm,
  onSubmitMod,
  isAuthModalOpen,
  onCloseAuth,
  selectedModForAuth,
  authReason,
  setAuthReason,
  onAuthorize,
  isReopenModalOpen,
  onCloseReopen,
  reopenForm,
  setReopenForm,
  onSubmitReopen,
  loading,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {isModModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={onCloseMod}
          title={<>Solicitar Modificación de Recursos en Tránsito</>}
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={onSubmitMod} className="p-6 space-y-4">
            <div className="grid grid-cols-2 gap-4 text-xs">
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Folio / Carta Porte</label>
                <VortexInput
                  value={modForm.waybillNumber}
                  onChange={(val) => setModForm({ ...modForm, waybillNumber: val })}
                  required
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Tipo de Modificación</label>
                <VortexSelect
                  value={modForm.modificationType}
                  onChange={(val) => setModForm({ ...modForm, modificationType: val as any })}
                  options={[
                    { value: 'TRACTOR_SWAP', label: 'Cambio de Tractocamión' },
                    { value: 'TRAILER_SWAP', label: 'Cambio de Semirremolque / Caja' },
                    { value: 'OPERATOR_REASSIGNMENT', label: 'Reasignación de Operador' },
                    { value: 'ROUTE_DIVERSION', label: 'Desvío de Ruta Operativa' },
                  ]}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4 text-xs bg-[var(--vtx-bgSurface)] p-3 rounded-lg border border-[var(--vtx-borderStrong)]">
              <div>
                <span className="font-semibold text-[var(--vtx-textMuted)] block mb-2">Recurso Original</span>
                <label className="block text-[11px] text-[var(--vtx-textMuted)]">Tracto Actual</label>
                <div className="mb-2">
                  <VortexInput
                    value={modForm.previousTractorCode || ''}
                    onChange={(val) => setModForm({ ...modForm, previousTractorCode: val })}
                  />
                </div>
                <label className="block text-[11px] text-[var(--vtx-textMuted)]">Remolque Actual</label>
                <div className="mb-2">
                  <VortexInput
                    value={modForm.previousTrailerCode || ''}
                    onChange={(val) => setModForm({ ...modForm, previousTrailerCode: val })}
                  />
                </div>
                <label className="block text-[11px] text-[var(--vtx-textMuted)]">Operador Actual</label>
                <VortexInput
                  value={modForm.previousOperatorName || ''}
                  onChange={(val) => setModForm({ ...modForm, previousOperatorName: val })}
                />
              </div>
              <div>
                <span className="font-semibold text-[var(--vtx-semanticOkText)] block mb-2">Nuevo Recurso Reemplazo</span>
                <label className="block text-[11px] text-[var(--vtx-textMuted)]">Nuevo Tracto (Código)</label>
                <div className="mb-2">
                  <VortexInput
                    value={modForm.newTractorCode || ''}
                    onChange={(val) => setModForm({ ...modForm, newTractorCode: val })}
                  />
                </div>
                <label className="block text-[11px] text-[var(--vtx-textMuted)]">Nuevo Remolque (Código)</label>
                <div className="mb-2">
                  <VortexInput
                    value={modForm.newTrailerCode || ''}
                    onChange={(val) => setModForm({ ...modForm, newTrailerCode: val })}
                  />
                </div>
                <label className="block text-[11px] text-[var(--vtx-textMuted)]">Nuevo Operador (Nombre)</label>
                <VortexInput
                  value={modForm.newOperatorName || ''}
                  onChange={(val) => setModForm({ ...modForm, newOperatorName: val })}
                />
              </div>
            </div>

            <div className="text-xs">
              <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Motivo / Justificación Operativa</label>
              <VortexTextarea
                value={modForm.reason}
                onChange={(val) => setModForm({ ...modForm, reason: val })}
                rows={2}
                placeholder={t('Detalle la falla mecánica, evento de ruta o instrucción de tráfico...')}
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-4 text-xs bg-[var(--vtx-bgSurface)] p-3 rounded-lg border border-[var(--vtx-borderStrong)]">
              <VortexCheckbox
                checked={modForm.hasCustomsClearance || false}
                onChange={(checked) => setModForm({ ...modForm, hasCustomsClearance: checked })}
                label="¿Despacho aduanal concluido? (Requisito Obligatorio Seguridad)"
              />
              <VortexCheckbox
                checked={modForm.isUnderActiveGpsEscort || false}
                onChange={(checked) => setModForm({ ...modForm, isUnderActiveGpsEscort: checked })}
                label="¿Bajo custodia armada / GPS activa?"
              />
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="secondary"
                onClick={onCloseMod}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
              >
                {loading ? 'Firmando...' : 'Registrar y Generar Firma Control'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {isAuthModalOpen && selectedModForAuth && (
        <VortexModal
          isOpen={true}
          onClose={onCloseAuth}
          title={<>Firma de Supervisor de Tráfico</>}
          maxWidthClass="max-w-lg"
        >
          <div className="p-6 space-y-4 text-xs">
            <div className="bg-[var(--vtx-bgSurface)] p-3 rounded-lg border border-[var(--vtx-borderStrong)] space-y-1">
              <span className="text-[var(--vtx-textMuted)]">{t('Viaje:')} <strong className="text-[var(--vtx-textPrimary)]">{selectedModForAuth.waybillNumber}</strong></span>
              <span className="block text-[var(--vtx-textMuted)]">{t('Tipo:')} <strong className="text-[var(--vtx-semanticCryoText)]">{selectedModForAuth.modificationType}</strong></span>
              <span className="block text-[var(--vtx-textMuted)]">Motivo: <span className="text-[var(--vtx-textPrimary)]">{selectedModForAuth.reason}</span></span>
              <span className="block font-mono text-[10px] text-[var(--vtx-textMuted)]">Digest: {selectedModForAuth.auditDigestSha256}</span>
            </div>

            <div>
              <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Motivo de Rechazo (si se deniega)</label>
              <VortexTextarea
                value={authReason}
                onChange={(val) => setAuthReason(val)}
                rows={2}
                placeholder={t('Especifique causa en caso de rechazar...')}
              />
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="danger"
                onClick={() => onAuthorize(false)}
                loading={loading} disabled={loading}
              >
                ⛔ Rechazar
              </VortexButton>
              <VortexButton
                variant="primary"
                onClick={() => onAuthorize(true)}
                loading={loading} disabled={loading}
              >
                ✓ Aprobar y Aplicar a Asignación
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {isReopenModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={onCloseReopen}
          title={<>Reapertura de Viaje Finalizado</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSubmitReopen} className="p-6 space-y-4 text-xs">
            <div>
              <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">{t('Folio de Viaje')}</label>
              <VortexInput
                value={reopenForm.waybillNumber}
                onChange={(val) => setReopenForm({ ...reopenForm, waybillNumber: val })}
                required
              />
            </div>
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Días de Finalizado</label>
                <VortexInput
                  type="number"
                  value={String(reopenForm.daysSinceCompletion ?? '')}
                  onChange={(val) => setReopenForm({ ...reopenForm, daysSinceCompletion: Number(val) })}
                />
                <span className="text-[10px] text-[var(--vtx-textMuted)]">Máx: 7d Estándar / 1d Especializada</span>
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Liquidado / Facturado</label>
                <VortexSelect
                  value={reopenForm.isSettledOrInvoiced ? '1' : '0'}
                  onChange={(val) => setReopenForm({ ...reopenForm, isSettledOrInvoiced: val === '1' })}
                  options={[
                    { value: '0', label: 'No (Abierto a ajuste)' },
                    { value: '1', label: 'Sí (Bloqueo fiscal)' },
                  ]}
                />
              </div>
            </div>
            <div>
              <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Justificación Técnica Obligatoria</label>
              <VortexTextarea
                value={reopenForm.reason}
                onChange={(val) => setReopenForm({ ...reopenForm, reason: val })}
                rows={2}
                required
              />
            </div>
            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="secondary"
                onClick={onCloseReopen}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
              >
                Confirmar Reapertura
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
