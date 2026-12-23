import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import {
  VortexModal,
  VortexInput,
  VortexCheckbox,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  TripDispatchAuthorizationDto,
  CreateTripDispatchAuthorizationDto,
  AuthorizeTripDispatchDto,
  ReleaseTripDispatchDto,
} from '../../types/modular-engine';

interface TripDispatchCoreModalsProps {
  showCreateModal: boolean;
  onCloseCreate: () => void;
  createForm: CreateTripDispatchAuthorizationDto;
  setCreateForm: React.Dispatch<React.SetStateAction<CreateTripDispatchAuthorizationDto>>;
  onSubmitCreate: (e: React.FormEvent) => void;

  showAuthorizeModal: boolean;
  onCloseAuthorize: () => void;
  authForm: AuthorizeTripDispatchDto;
  setAuthForm: React.Dispatch<React.SetStateAction<AuthorizeTripDispatchDto>>;
  onSubmitAuthorize: (e: React.FormEvent) => void;

  showReleaseModal: boolean;
  onCloseRelease: () => void;
  releaseForm: ReleaseTripDispatchDto;
  setReleaseForm: React.Dispatch<React.SetStateAction<ReleaseTripDispatchDto>>;
  onSubmitRelease: (e: React.FormEvent) => void;

  showDetailModal: boolean;
  onCloseDetail: () => void;
  selectedDispatch: TripDispatchAuthorizationDto | null;
}

export const TripDispatchCoreModals: React.FC<TripDispatchCoreModalsProps> = ({
  showCreateModal,
  onCloseCreate,
  createForm,
  setCreateForm,
  onSubmitCreate,
  showAuthorizeModal,
  onCloseAuthorize,
  authForm,
  setAuthForm,
  onSubmitAuthorize,
  showReleaseModal,
  onCloseRelease,
  releaseForm,
  setReleaseForm,
  onSubmitRelease,
  showDetailModal,
  onCloseDetail,
  selectedDispatch,
}) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && authForm.authorizerUser !== sessionAuthorizer) {
      setAuthForm(prev => ({ ...prev, authorizerUser: sessionAuthorizer }));
    }
  }, [sessionAuthorizer, authForm.authorizerUser]);

  return (
    <>
      {showCreateModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseCreate}
          title={<>Registrar Bitácora de Despacho</>}
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={onSubmitCreate} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                  Folio Pedido de Carga
                </label>
                <VortexInput
                  required
                  value={createForm.freightOrderFolio}
                  onChange={(val) => setCreateForm(prev => ({ ...prev, freightOrderFolio: val }))}
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                  Folio Asignación
                </label>
                <VortexInput
                  required
                  value={createForm.assignmentOrderFolio}
                  onChange={(val) => setCreateForm(prev => ({ ...prev, assignmentOrderFolio: val }))}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                  Tracto (No. Económico)
                </label>
                <VortexInput
                  required
                  value={createForm.tractorUnitCode}
                  onChange={(val) => setCreateForm(prev => ({ ...prev, tractorUnitCode: val }))}
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                  Remolque 1
                </label>
                <VortexInput
                  required
                  value={createForm.trailer1Code}
                  onChange={(val) => setCreateForm(prev => ({ ...prev, trailer1Code: val }))}
                />
              </div>
            </div>

            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                
                {t('Nombre del Operador')}
              </label>
              <VortexInput
                required
                value={createForm.driverFullName}
                onChange={(val) => setCreateForm(prev => ({ ...prev, driverFullName: val }))}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                  Origen de Ruta
                </label>
                <VortexInput
                  required
                  value={createForm.routeOrigin}
                  onChange={(val) => setCreateForm(prev => ({ ...prev, routeOrigin: val }))}
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                  Destino de Ruta
                </label>
                <VortexInput
                  required
                  value={createForm.routeDestination}
                  onChange={(val) => setCreateForm(prev => ({ ...prev, routeDestination: val }))}
                />
              </div>
            </div>

            <div className="p-3 bg-[var(--vtx-bgElevated)] border rounded-lg space-y-2">
              <VortexCheckbox
                label="Carta Porte 3.1 Timbrada ante SAT"
                checked={createForm.cartaPorteInvoiced}
                onChange={(checked) => setCreateForm(prev => ({ ...prev, cartaPorteInvoiced: checked }))}
              />
              {createForm.cartaPorteInvoiced && (
                <div>
                  <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                    
                    {t('UUID Fiscal SAT')}
                  </label>
                  <VortexInput
                    value={createForm.cartaPorteFiscalUuid || ''}
                    onChange={(val) => setCreateForm(prev => ({ ...prev, cartaPorteFiscalUuid: val }))}
                    placeholder={t('Ej. AAAA1111-2222-3333-4444-555566667777')}
                  />
                </div>
              )}
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                  Sello de Seguridad 1 (ISO 17712)
                </label>
                <VortexInput
                  value={createForm.securitySealNumber1 || ''}
                  onChange={(val) => setCreateForm(prev => ({ ...prev, securitySealNumber1: val }))}
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                  Sello de Seguridad 2
                </label>
                <VortexInput
                  value={createForm.securitySealNumber2 || ''}
                  onChange={(val) => setCreateForm(prev => ({ ...prev, securitySealNumber2: val }))}
                />
              </div>
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton variant="secondary" size="sm" onClick={onCloseCreate}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" size="sm" type="submit">
                Crear Despacho
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showAuthorizeModal && selectedDispatch && (
        <VortexModal
          isOpen={true}
          onClose={onCloseAuthorize}
          title={<>{t('Autorizar Despacho')} {selectedDispatch.dispatchFolio}</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSubmitAuthorize} className="space-y-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                
                {t('Usuario Autorizador')}
              </label>
              <VortexInput
                required
                readOnly
                disabled
                value={sessionAuthorizer}
              />
            </div>

            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                Sello de Seguridad Verificado
              </label>
              <VortexInput
                value={authForm.securitySealNumber1 || ''}
                onChange={(val) => setAuthForm(prev => ({ ...prev, securitySealNumber1: val }))}
              />
            </div>

            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                
                {t('Notas de Autorización')}
              </label>
              <VortexTextarea
                value={authForm.notes || ''}
                onChange={(val) => setAuthForm(prev => ({ ...prev, notes: val }))}
                rows={2}
              />
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton variant="secondary" size="sm" onClick={onCloseAuthorize}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" size="sm" type="submit">
                
                {t('Confirmar Autorización')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showReleaseModal && selectedDispatch && (
        <VortexModal
          isOpen={true}
          onClose={onCloseRelease}
          title={<>Salida de Caseta: {selectedDispatch.dispatchFolio}</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSubmitRelease} className="space-y-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                Oficial de Caseta
              </label>
              <VortexInput
                required
                value={releaseForm.gateOfficerUser}
                onChange={(val) => setReleaseForm(prev => ({ ...prev, gateOfficerUser: val }))}
              />
            </div>

            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                Odómetro de Salida (Km)
              </label>
              <VortexInput
                type="number"
                required
                value={String(releaseForm.departureOdometerKm || '')}
                onChange={(val) =>
                  setReleaseForm(prev => ({ ...prev, departureOdometerKm: Number(val) }))
                }
              />
            </div>

            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                Sello de Seguridad Físico Verificado
              </label>
              <VortexInput
                required
                value={releaseForm.securitySealVerified}
                onChange={(val) =>
                  setReleaseForm(prev => ({ ...prev, securitySealVerified: val }))
                }
              />
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton variant="secondary" size="sm" onClick={onCloseRelease}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" size="sm" type="submit">
                Confirmar Salida
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showDetailModal && selectedDispatch && (
        <VortexModal
          isOpen={true}
          onClose={onCloseDetail}
          title={<>Expediente de Despacho: {selectedDispatch.dispatchFolio}</>}
          subtitle={<>Trazabilidad y firma criptográfica Control</>}
          maxWidthClass="max-w-2xl"
        >
          <div className="space-y-4">
            <div className="grid grid-cols-2 gap-4 text-xs">
              <div className="p-3 bg-[var(--vtx-bgElevated)] border rounded-lg space-y-1.5">
                <span className="font-bold text-[var(--vtx-textSecondary)] block text-sm">Información de Ruta</span>
                <div>
                  <span className="text-[var(--vtx-textMuted)]">Pedido:</span>{' '}
                  <strong className="text-[var(--vtx-textPrimary)]">{selectedDispatch.freightOrderFolio}</strong>
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)]">Asignación:</span>{' '}
                  <strong className="text-[var(--vtx-textPrimary)]">{selectedDispatch.assignmentOrderFolio}</strong>
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)]">{t('Origen:')}</span>{' '}
                  <strong className="text-[var(--vtx-textPrimary)]">{selectedDispatch.routeOrigin}</strong>
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)]">{t('Destino:')}</span>{' '}
                  <strong className="text-[var(--vtx-textPrimary)]">{selectedDispatch.routeDestination}</strong>
                </div>
              </div>

              <div className="p-3 bg-[var(--vtx-bgElevated)] border rounded-lg space-y-1.5">
                <span className="font-bold text-[var(--vtx-textSecondary)] block text-sm">Equipo Asignado</span>
                <div>
                  <span className="text-[var(--vtx-textMuted)]">{t('Operador:')}</span>{' '}
                  <strong className="text-[var(--vtx-textPrimary)]">{selectedDispatch.driverFullName}</strong>
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)]">Tractocamión:</span>{' '}
                  <strong className="text-[var(--vtx-textPrimary)]">{selectedDispatch.tractorUnitCode}</strong>
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)]">Remolque 1:</span>{' '}
                  <strong className="text-[var(--vtx-textPrimary)]">{selectedDispatch.trailer1Code}</strong>
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)]">Sello 1:</span>{' '}
                  <strong className="text-[var(--vtx-textPrimary)]">
                    {selectedDispatch.securitySealNumber1 || 'N/A'}
                  </strong>
                </div>
              </div>
            </div>

            <div className="p-3 bg-[var(--vtx-bgElevated)] border rounded-lg space-y-1.5 text-xs">
              <span className="font-bold text-[var(--vtx-textSecondary)] block text-sm">
                Firma Criptográfica Control (Inviolabilidad SAT)
              </span>
              <div className="font-mono text-[var(--vtx-textPrimary)] break-all p-2 bg-[var(--vtx-bgSurface)] rounded border">
                {selectedDispatch.digitalSignatureSha256 || 'Pendiente de firma de autorización'}
              </div>
            </div>

            <div className="flex justify-end pt-3 border-t">
              <VortexButton variant="secondary" size="sm" onClick={onCloseDetail}>
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
