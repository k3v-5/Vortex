import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import {
  EcmDownloadAuditRecordDto,
  RegisterEcmDownloadRequest,
  ReviewEcmAuditRequest,
  AuthorizeExtractionCostRequest,
} from '../../types/modular-engine';

interface EcmTelematicsDownloadModalsProps {
  showDownloadModal: boolean;
  onCloseDownloadModal: () => void;
  downloadForm: RegisterEcmDownloadRequest;
  setDownloadForm: (f: RegisterEcmDownloadRequest) => void;
  onSubmitDownload: () => Promise<void>;

  showReviewModal: boolean;
  onCloseReviewModal: () => void;
  selectedDownload: EcmDownloadAuditRecordDto | null;
  reviewForm: ReviewEcmAuditRequest;
  setReviewForm: (f: ReviewEcmAuditRequest) => void;
  onSubmitReview: () => Promise<void>;

  showCostAuthModal: boolean;
  onCloseCostAuthModal: () => void;
  costAuthForm: AuthorizeExtractionCostRequest;
  setCostAuthForm: (f: AuthorizeExtractionCostRequest) => void;
  onSubmitCostAuth: () => Promise<void>;
}

export function EcmTelematicsDownloadModals({
  showDownloadModal,
  onCloseDownloadModal,
  downloadForm,
  setDownloadForm,
  onSubmitDownload,
  showReviewModal,
  onCloseReviewModal,
  selectedDownload,
  reviewForm,
  setReviewForm,
  onSubmitReview,
  showCostAuthModal,
  onCloseCostAuthModal,
  costAuthForm,
  setCostAuthForm,
  onSubmitCostAuth,
}: EcmTelematicsDownloadModalsProps) {
  const { t } = useVortexI18n();
  return (
    <>
      {showDownloadModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseDownloadModal}
          title="Registrar Extracción de Computadora ECM"
          maxWidthClass="max-w-xl"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mb-4">
            Captura de odómetros y litros de combustible para conciliación actuarial y determinación de deducción.
          </p>

          <div className="grid grid-cols-2 gap-3 text-sm">
            <VortexInput
              label="Unidad (ID)"
              type="number"
              value={downloadForm.unitId}
              onChange={(val) => setDownloadForm({ ...downloadForm, unitId: Number(val) })}
            />

            <VortexInput
              label="Operador (ID)"
              type="number"
              value={downloadForm.driverId}
              onChange={(val) => setDownloadForm({ ...downloadForm, driverId: Number(val) })}
            />

            <VortexSelect
              label="Marca Motor ECM"
              value={downloadForm.engineBrand}
              onChange={(val) => setDownloadForm({ ...downloadForm, engineBrand: val })}
              options={[
                { value: 'CUMMINS_INSITE', label: 'Cummins Insite X15' },
                { value: 'DETROIT_DDEC', label: 'Detroit Diesel DDEC DD15' },
                { value: 'VOLVO_VCF', label: 'Volvo D13 VCF' },
                { value: 'PACCAR_DAVIE', label: 'Paccar MX-13 Davie' },
              ]}
            />

            <VortexInput
              label="Costo Unitario Diésel ($/L)"
              type="number"
              step="0.01"
              value={downloadForm.unitCostPerLiter}
              onChange={(val) => setDownloadForm({ ...downloadForm, unitCostPerLiter: Number(val) })}
            />

            <VortexInput
              label="Odómetro ECM (Km)"
              type="number"
              value={downloadForm.ecmOdometrosKm}
              onChange={(val) => setDownloadForm({ ...downloadForm, ecmOdometrosKm: Number(val) })}
            />

            <VortexInput
              label="Odómetro GPS (Km)"
              type="number"
              value={downloadForm.gpsOdometrosKm}
              onChange={(val) => setDownloadForm({ ...downloadForm, gpsOdometrosKm: Number(val) })}
            />

            <VortexInput
              label="Litros Consumidos ECM"
              type="number"
              value={downloadForm.totalFuelConsumedLiters}
              onChange={(val) => setDownloadForm({ ...downloadForm, totalFuelConsumedLiters: Number(val) })}
            />

            <VortexInput
              label="Litros Despachados Bomba"
              type="number"
              value={downloadForm.fuelPumpDispensedLiters}
              onChange={(val) => setDownloadForm({ ...downloadForm, fuelPumpDispensedLiters: Number(val) })}
            />

            <VortexInput
              label="Costo Viático Extracción ($)"
              type="number"
              value={downloadForm.extractionCost}
              onChange={(val) => setDownloadForm({ ...downloadForm, extractionCost: Number(val) })}
            />

            <div className="flex items-center pt-6">
              <VortexCheckbox
                label="Responsabilizar a Chofer"
                checked={downloadForm.driverResponsible}
                onChange={(checked) => setDownloadForm({ ...downloadForm, driverResponsible: checked })}
              />
            </div>
          </div>

          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)] mt-4">
            <VortexButton
              variant="secondary"
              onClick={onCloseDownloadModal}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              variant="primary"
              onClick={onSubmitDownload}
            >
              Guardar y Conciliar
            </VortexButton>
          </div>
        </VortexModal>
      )}

      {showReviewModal && selectedDownload && (
        <VortexModal
          isOpen={true}
          onClose={onCloseReviewModal}
          title={`Dictaminar Auditoría ECM ${selectedDownload.downloadFolio}`}
          maxWidthClass="max-w-md"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mb-4">
            
            {t('Unidad')} {selectedDownload.unitEconomicNumber} | Operador {selectedDownload.driverFullName} | Desvío{' '}
            {selectedDownload.odometerDeviationPercentage.toFixed(2)}%
          </p>

          <div className="space-y-3 text-sm">
            <VortexSelect
              label="Estatus del Dictamen"
              value={reviewForm.decisionStatus}
              onChange={(val) => setReviewForm({ ...reviewForm, decisionStatus: val })}
              options={[
                { value: 'Conciliated', label: 'Conciliado (Sin deducción)' },
                { value: 'AuthorizedDeduction', label: 'Autorizar Deducción al Operador' },
                { value: 'Disputed', label: 'En Disputa / Aclaración Técnica' },
                { value: 'AbsorbedByCompany', label: 'Absorbido por la Empresa' },
              ]}
            />

            <VortexInput
              label="Importe Final de Deducción ($)"
              type="number"
              value={reviewForm.finalDeductionAmount}
              onChange={(val) => setReviewForm({ ...reviewForm, finalDeductionAmount: Number(val) })}
            />

            <VortexTextarea
              label="Notas Justificativas"
              value={reviewForm.reviewNotes}
              onChange={(val) => setReviewForm({ ...reviewForm, reviewNotes: val })}
              rows={3}
            />
          </div>

          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)] mt-4">
            <VortexButton
              variant="secondary"
              onClick={onCloseReviewModal}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              variant="primary"
              onClick={onSubmitReview}
            >
              Confirmar Dictamen
            </VortexButton>
          </div>
        </VortexModal>
      )}

      {showCostAuthModal && selectedDownload && (
        <VortexModal
          isOpen={true}
          onClose={onCloseCostAuthModal}
          title={t('Autorizar Viático de Extracción ECM')}
          maxWidthClass="max-w-md"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mb-4">
            Costo de ${selectedDownload.extractionCost.toFixed(2)} MXN para {selectedDownload.downloadFolio} ({selectedDownload.unitEconomicNumber})
          </p>

          <div className="space-y-3 text-sm">
            <VortexCheckbox
              label="Aprobar pago de viático a técnico"
              checked={costAuthForm.isAuthorized}
              onChange={(checked) => setCostAuthForm({ ...costAuthForm, isAuthorized: checked })}
            />

            <VortexTextarea
              label="Notas de Aprobación"
              value={costAuthForm.authorizationNotes}
              onChange={(val) => setCostAuthForm({ ...costAuthForm, authorizationNotes: val })}
              rows={3}
            />
          </div>

          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)] mt-4">
            <VortexButton
              variant="secondary"
              onClick={onCloseCostAuthModal}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              variant="primary"
              onClick={onSubmitCostAuth}
            >
              Registrar Autorización
            </VortexButton>
          </div>
        </VortexModal>
      )}
    </>
  );
}
