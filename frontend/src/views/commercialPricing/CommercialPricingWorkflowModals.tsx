import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexTextarea,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import { CommercialPricingQuotationDto } from '../../types/modular-engine';

interface CommercialPricingWorkflowModalsProps {
  tokens: any;
  loading: boolean;
  selectedQuotation: CommercialPricingQuotationDto | null;
  showDetailModal: boolean;
  setShowDetailModal: (val: boolean) => void;
  showAuthModal: boolean;
  setShowAuthModal: (val: boolean) => void;
  showRejectModal: boolean;
  setShowRejectModal: (val: boolean) => void;
  showConvertModal: boolean;
  setShowConvertModal: (val: boolean) => void;
  authNotes: string;
  setAuthNotes: (val: string) => void;
  isSecondLevel: boolean;
  setIsSecondLevel: (val: boolean) => void;
  rejectReason: string;
  setRejectReason: (val: string) => void;
  onAuthorize: () => void;
  onReject: () => void;
  onConvertToAgreement: () => void;
}

export const CommercialPricingWorkflowModals: React.FC<CommercialPricingWorkflowModalsProps> = ({
  tokens,
  loading,
  selectedQuotation,
  showDetailModal,
  setShowDetailModal,
  showAuthModal,
  setShowAuthModal,
  showRejectModal,
  setShowRejectModal,
  showConvertModal,
  setShowConvertModal,
  authNotes,
  setAuthNotes,
  isSecondLevel,
  setIsSecondLevel,
  rejectReason,
  setRejectReason,
  onAuthorize,
  onReject,
  onConvertToAgreement,
}) => {
  const { t } = useVortexI18n();
  if (!selectedQuotation) return null;

  return (
    <>
      {/* Modal: Detalle */}
      {showDetailModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowDetailModal(false)}
          title={`Cotización ${selectedQuotation.quotationFolio}`}
          maxWidthClass="max-w-2xl"
        >
          <div className="space-y-3 text-sm">
            <div
              className="grid grid-cols-2 gap-3 p-3 rounded-lg text-xs border"
              style={{
                backgroundColor: tokens.bgElevated,
                borderColor: tokens.borderDefault,
              }}
            >
              <div>
                <span className="font-semibold" style={{ color: tokens.textSecondary }}>{t('Cliente:')}</span>{' '}
                <span style={{ color: tokens.textPrimary }}>{selectedQuotation.customerName}</span>
              </div>
              <div>
                <span className="font-semibold" style={{ color: tokens.textSecondary }}>{t('Código:')}</span>{' '}
                <span style={{ color: tokens.textPrimary }}>{selectedQuotation.customerCode}</span>
              </div>
              <div>
                <span className="font-semibold" style={{ color: tokens.textSecondary }}>{t('Origen:')}</span>{' '}
                <span style={{ color: tokens.textPrimary }}>{selectedQuotation.originLocationName}</span>
              </div>
              <div>
                <span className="font-semibold" style={{ color: tokens.textSecondary }}>{t('Destino:')}</span>{' '}
                <span style={{ color: tokens.textPrimary }}>{selectedQuotation.destinationLocationName}</span>
              </div>
              <div>
                <span className="font-semibold" style={{ color: tokens.textSecondary }}>Distancia:</span>{' '}
                <span style={{ color: tokens.textPrimary }}>{selectedQuotation.distanceKm} KM</span>
              </div>
              <div>
                <span className="font-semibold" style={{ color: tokens.textSecondary }}>{t('Equipo:')}</span>{' '}
                <span style={{ color: tokens.textPrimary }}>{selectedQuotation.vehicleConfigurationType}</span>
              </div>
            </div>

            <div
              className="p-3 rounded-lg text-xs font-mono space-y-1 border"
              style={{
                backgroundColor: tokens.bgSubtle,
                borderColor: tokens.borderDefault,
              }}
            >
              <div className="flex justify-between">
                <span style={{ color: tokens.textSecondary }}>Flete Total Ofertado:</span>
                <span className="font-bold" style={{ color: tokens.accentPrimary }}>
                  ${selectedQuotation.totalFreightOffered.toLocaleString('es-MX', { minimumFractionDigits: 2 })}{' '}
                  {selectedQuotation.currency}
                </span>
              </div>
              <div className="flex justify-between" style={{ color: tokens.textMuted }}>
                <span>Costo Estimado:</span>
                <span>${selectedQuotation.estimatedTotalCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
              </div>
              <div className="flex justify-between font-bold" style={{ color: tokens.semanticOkText }}>
                <span>Margen Cotizado:</span>
                <span>{selectedQuotation.quotedMarginPercent.toFixed(2)}%</span>
              </div>
            </div>

            <div
              className="p-3 rounded-lg text-xs space-y-1 border"
              style={{
                backgroundColor: tokens.bgElevated,
                borderColor: tokens.borderDefault,
              }}
            >
              <span className="text-[10px] uppercase font-bold" style={{ color: tokens.accentPrimary }}>
                Firma Criptográfica Control de Integridad:
              </span>
              <p className="font-mono break-all text-[11px]" style={{ color: tokens.semanticOkText }}>
                {selectedQuotation.digitalSecurityHashSha256}
              </p>
            </div>

            {selectedQuotation.termsAndConditionsNotes && (
              <div className="text-xs border-t pt-2" style={{ borderColor: tokens.borderDefault, color: tokens.textMuted }}>
                <span className="font-semibold" style={{ color: tokens.textSecondary }}>Notas y Condiciones:</span>{' '}
                {selectedQuotation.termsAndConditionsNotes}
              </div>
            )}
          </div>

          <div className="flex justify-end pt-3 border-t mt-3" style={{ borderColor: tokens.borderDefault }}>
            <VortexButton variant="secondary" onClick={() => setShowDetailModal(false)}>
              
              {t('Cerrar')}
            </VortexButton>
          </div>
        </VortexModal>
      )}

      {/* Modal: Autorizar */}
      {showAuthModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAuthModal(false)}
          title={t('Autorizar Cotización')}
          maxWidthClass="max-w-md"
        >
          <div className="space-y-4">
            <p className="text-sm" style={{ color: tokens.textSecondary }}>
              Autorizar margen de <strong>{selectedQuotation.quotedMarginPercent.toFixed(2)}%</strong> para la cotización{' '}
              <strong className="font-mono">{selectedQuotation.quotationFolio}</strong> ({selectedQuotation.customerName}).
            </p>

            <div
              className="p-3 rounded-lg text-xs border"
              style={{
                backgroundColor: tokens.bgElevated,
                borderColor: tokens.borderDefault,
              }}
            >
              <VortexCheckbox
                label="Validación Dual: Cuenta con Visto Bueno de Dirección Comercial y Finanzas"
                checked={isSecondLevel}
                onChange={(checked) => setIsSecondLevel(checked)}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                
                {t('Notas de Autorización')}
              </label>
              <VortexTextarea
                value={authNotes}
                onChange={(val) => setAuthNotes(val)}
                rows={3}
              />
            </div>

            <div className="flex justify-end space-x-2 pt-3 border-t" style={{ borderColor: tokens.borderDefault }}>
              <VortexButton variant="secondary" onClick={() => setShowAuthModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                onClick={onAuthorize}
                loading={loading} disabled={loading}
              >
                {loading ? 'Procesando...' : 'Confirmar Autorización'}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {/* Modal: Rechazar */}
      {showRejectModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowRejectModal(false)}
          title="Rechazar Cotización"
          maxWidthClass="max-w-md"
        >
          <div className="space-y-4">
            <p className="text-sm" style={{ color: tokens.textSecondary }}>
              Registrar rechazo formal de la cotización <strong className="font-mono">{selectedQuotation.quotationFolio}</strong>.
            </p>

            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Motivo del Rechazo
              </label>
              <VortexTextarea
                value={rejectReason}
                onChange={(val) => setRejectReason(val)}
                rows={3}
              />
            </div>

            <div className="flex justify-end space-x-2 pt-3 border-t" style={{ borderColor: tokens.borderDefault }}>
              <VortexButton variant="secondary" onClick={() => setShowRejectModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                onClick={onReject}
                loading={loading} disabled={loading}
              >
                {loading ? 'Rechazando...' : 'Rechazar Oferta'}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {/* Modal: Convertir */}
      {showConvertModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowConvertModal(false)}
          title={t('Convertir a Convenio de Ruta')}
          maxWidthClass="max-w-md"
        >
          <div className="space-y-4">
            <p className="text-sm" style={{ color: tokens.textSecondary }}>
              La cotización aprobada <strong className="font-mono">{selectedQuotation.quotationFolio}</strong> será formalizada como tarifa contractual para futuros despachos operativos.
            </p>

            <div
              className="p-3 text-xs rounded-lg space-y-1 border"
              style={{
                backgroundColor: tokens.bgElevated,
                borderColor: tokens.borderDefault,
              }}
            >
              <div>
                <strong>{t('Cliente:')}</strong> {selectedQuotation.customerName}
              </div>
              <div>
                <strong>{t('Ruta:')}</strong> {selectedQuotation.originLocationName} → {selectedQuotation.destinationLocationName}
              </div>
              <div>
                <strong>Tarifa Pactada:</strong> ${selectedQuotation.totalFreightOffered.toLocaleString('es-MX')} {selectedQuotation.currency}
              </div>
            </div>

            <div className="flex justify-end space-x-2 pt-3 border-t" style={{ borderColor: tokens.borderDefault }}>
              <VortexButton variant="secondary" onClick={() => setShowConvertModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                onClick={onConvertToAgreement}
                loading={loading} disabled={loading}
              >
                {loading ? 'Generando Convenio...' : 'Confirmar Conversión'}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
