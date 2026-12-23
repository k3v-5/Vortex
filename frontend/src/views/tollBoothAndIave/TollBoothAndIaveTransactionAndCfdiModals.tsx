import React from 'react';
import {
  IaveTagTransactionDto,
  AuthorizeTollTransactionRequest,
  ReconcileTollWithCfdiRequest,
} from '../../types/modular-engine';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';

interface TollBoothAndIaveTransactionAndCfdiModalsProps {
  showAuthorizeModal: boolean;
  setShowAuthorizeModal: (show: boolean) => void;
  selectedTransactionForAuth: IaveTagTransactionDto | null;
  authPayload: AuthorizeTollTransactionRequest;
  setAuthPayload: React.Dispatch<React.SetStateAction<AuthorizeTollTransactionRequest>>;
  handleAuthorize: () => Promise<void>;
  loading: boolean;
  showReconcileCfdiModal: boolean;
  setShowReconcileCfdiModal: (show: boolean) => void;
  selectedTransactionForCfdi: IaveTagTransactionDto | null;
  cfdiPayload: ReconcileTollWithCfdiRequest;
  setCfdiPayload: React.Dispatch<React.SetStateAction<ReconcileTollWithCfdiRequest>>;
  handleReconcileCfdi: (e: React.FormEvent) => Promise<void>;
}

export const TollBoothAndIaveTransactionAndCfdiModals: React.FC<TollBoothAndIaveTransactionAndCfdiModalsProps> = ({
  showAuthorizeModal,
  setShowAuthorizeModal,
  selectedTransactionForAuth,
  authPayload,
  setAuthPayload,
  handleAuthorize,
  loading,
  showReconcileCfdiModal,
  setShowReconcileCfdiModal,
  selectedTransactionForCfdi,
  cfdiPayload,
  setCfdiPayload,
  handleReconcileCfdi,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showAuthorizeModal && selectedTransactionForAuth && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAuthorizeModal(false)}
          title={t('Autorizar Cruce Fuera de Ruta')}
          maxWidthClass="max-w-md"
        >
          <div className="space-y-4">
            <p className="text-sm text-[var(--vtx-textMuted)]">
              Tag: <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{selectedTransactionForAuth.tagNumber}</span> | Unidad: <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{selectedTransactionForAuth.vehicleUnitNumber}</span>
            </p>
            <VortexTextarea
              label="Notas de Autorización Operativa *"
              rows={3}
              required
              value={authPayload.authorizationNotes}
              onChange={(val) => setAuthPayload({ ...authPayload, authorizationNotes: val })}
            />
            <div className="flex justify-end gap-3">
              <VortexButton
                variant="secondary"
                onClick={() => setShowAuthorizeModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                onClick={handleAuthorize}
                loading={loading} disabled={loading}
                variant="primary"
              >
                
                {t('Confirmar Autorización')}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {showReconcileCfdiModal && selectedTransactionForCfdi && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowReconcileCfdiModal(false)}
          title={t('Conciliar Cruce con CFDI 4.0')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleReconcileCfdi} className="space-y-4">
            <VortexInput
              label="UUID SAT (36 caracteres) *"
              required
              value={cfdiPayload.cfdiUuid}
              onChange={(val) => setCfdiPayload({ ...cfdiPayload, cfdiUuid: val })}
            />
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="RFC Concesionaria *"
                required
                value={cfdiPayload.concessionaireRfc}
                onChange={(val) => setCfdiPayload({ ...cfdiPayload, concessionaireRfc: val })}
              />
              <VortexInput
                label="Monto Facturado *"
                type="number"
                step="0.01"
                required
                value={cfdiPayload.invoicedAmount.toString()}
                onChange={(val) => setCfdiPayload({ ...cfdiPayload, invoicedAmount: Number(val) || 0 })}
              />
            </div>
            <div className="flex justify-end gap-3 pt-2">
              <VortexButton
                variant="secondary"
                onClick={() => setShowReconcileCfdiModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                loading={loading} disabled={loading}
                variant="success"
              >
                Ejecutar Conciliación
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
