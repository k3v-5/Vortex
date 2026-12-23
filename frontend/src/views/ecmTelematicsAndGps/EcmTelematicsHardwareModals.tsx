import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import {
  GpsDeviceReplacementRequestDto,
  RegisterExternalGpsHardwareRequest,
  RequestHardwareReplacementRequest,
  AuthorizeHardwareReplacementRequest,
  ConfirmHardwareInstallationRequest,
} from '../../types/modular-engine';
import { ShieldCheck } from 'lucide-react';

interface EcmTelematicsHardwareModalsProps {
  showHardwareModal: boolean;
  onCloseHardwareModal: () => void;
  hardwareForm: RegisterExternalGpsHardwareRequest;
  setHardwareForm: (f: RegisterExternalGpsHardwareRequest) => void;
  onSubmitHardware: () => Promise<void>;

  showReplacementModal: boolean;
  onCloseReplacementModal: () => void;
  replacementForm: RequestHardwareReplacementRequest;
  setReplacementForm: (f: RequestHardwareReplacementRequest) => void;
  onSubmitReplacement: () => Promise<void>;

  showAuthReplacementModal: boolean;
  onCloseAuthReplacementModal: () => void;
  selectedReplacement: GpsDeviceReplacementRequestDto | null;
  authReplacementForm: AuthorizeHardwareReplacementRequest;
  setAuthReplacementForm: (f: AuthorizeHardwareReplacementRequest) => void;
  onSubmitAuthReplacement: () => Promise<void>;

  showInstallModal: boolean;
  onCloseInstallModal: () => void;
  installForm: ConfirmHardwareInstallationRequest;
  setInstallForm: (f: ConfirmHardwareInstallationRequest) => void;
  onSubmitInstall: () => Promise<void>;
}

export function EcmTelematicsHardwareModals({
  showHardwareModal,
  onCloseHardwareModal,
  hardwareForm,
  setHardwareForm,
  onSubmitHardware,
  showReplacementModal,
  onCloseReplacementModal,
  replacementForm,
  setReplacementForm,
  onSubmitReplacement,
  showAuthReplacementModal,
  onCloseAuthReplacementModal,
  selectedReplacement,
  authReplacementForm,
  setAuthReplacementForm,
  onSubmitAuthReplacement,
  showInstallModal,
  onCloseInstallModal,
  installForm,
  setInstallForm,
  onSubmitInstall,
}: EcmTelematicsHardwareModalsProps) {
  const { t } = useVortexI18n();
  return (
    <>
      {showHardwareModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseHardwareModal}
          title={t('Asignar Módem / Dispositivo GPS')}
          maxWidthClass="max-w-md"
        >
          <div className="grid grid-cols-2 gap-3 text-sm">
            <VortexInput
              label="Unidad (ID)"
              type="number"
              value={hardwareForm.unitId}
              onChange={(val) => setHardwareForm({ ...hardwareForm, unitId: Number(val) })}
            />

            <VortexSelect
              label={t('Proveedor')}
              value={hardwareForm.providerName}
              onChange={(val) => setHardwareForm({ ...hardwareForm, providerName: val })}
              options={[
                { value: 'SAMSARA', label: 'Samsara' },
                { value: 'OMNITRACS', label: 'Omnitracs' },
                { value: 'MOTIVE', label: 'Motive (KeepTruckin)' },
                { value: 'ENCONTRACK', label: 'Encontrack' },
                { value: 'SKYBITZ', label: 'SkyBitz' },
              ]}
            />

            <div className="col-span-2">
              <VortexInput
                label="No. de Serie"
                value={hardwareForm.serialNumber}
                onChange={(val) => setHardwareForm({ ...hardwareForm, serialNumber: val })}
              />
            </div>

            <div className="col-span-2">
              <VortexInput
                label="IMEI Módem"
                value={hardwareForm.imei}
                onChange={(val) => setHardwareForm({ ...hardwareForm, imei: val })}
              />
            </div>

            <div className="col-span-2">
              <VortexInput
                label="SIM Card ICCID"
                value={hardwareForm.simCardIccid}
                onChange={(val) => setHardwareForm({ ...hardwareForm, simCardIccid: val })}
              />
            </div>

            <VortexInput
              label="Carrier"
              value={hardwareForm.carrier}
              onChange={(val) => setHardwareForm({ ...hardwareForm, carrier: val })}
            />

            <VortexInput
              label="Renta Mensual ($)"
              type="number"
              value={hardwareForm.monthlyServiceCost}
              onChange={(val) => setHardwareForm({ ...hardwareForm, monthlyServiceCost: Number(val) })}
            />
          </div>

          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)] mt-4">
            <VortexButton
              variant="secondary"
              onClick={onCloseHardwareModal}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              variant="primary"
              onClick={onSubmitHardware}
            >
              Guardar Dispositivo
            </VortexButton>
          </div>
        </VortexModal>
      )}

      {showReplacementModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseReplacementModal}
          title="Solicitar Reposición por Falla o Siniestro"
          maxWidthClass="max-w-md"
        >
          <div className="space-y-3 text-sm">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Unidad (ID)"
                type="number"
                value={replacementForm.unitId}
                onChange={(val) => setReplacementForm({ ...replacementForm, unitId: Number(val) })}
              />
              <VortexInput
                label="ID Hardware Original"
                type="number"
                value={replacementForm.originalHardwareId}
                onChange={(val) => setReplacementForm({ ...replacementForm, originalHardwareId: Number(val) })}
              />
            </div>

            <VortexSelect
              label="Causa de la Falla o Siniestro"
              value={replacementForm.failureReason}
              onChange={(val) => setReplacementForm({ ...replacementForm, failureReason: val })}
              options={[
                { value: 'AccidentDamage', label: 'Daño por Accidente / Siniestro' },
                { value: 'VandalismRobbery', label: 'Robo / Vandalismo' },
                { value: 'HardwareDefect', label: 'Defecto Interno de Hardware' },
                { value: 'ObsolescenceUpgrade', label: 'Actualización Tecnológica 4G' },
              ]}
            />

            <VortexInput
              label="Costo Estimado de Reposición ($)"
              type="number"
              value={replacementForm.estimatedReplacementCost}
              onChange={(val) => setReplacementForm({ ...replacementForm, estimatedReplacementCost: Number(val) })}
            />

            <VortexTextarea
              label="Diagnóstico Técnico del Taller"
              value={replacementForm.workshopDiagnosisNotes}
              onChange={(val) => setReplacementForm({ ...replacementForm, workshopDiagnosisNotes: val })}
              rows={3}
              placeholder={t('Detalle la inspección física y motivo del reemplazo...')}
            />
          </div>

          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)] mt-4">
            <VortexButton
              variant="secondary"
              onClick={onCloseReplacementModal}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              variant="danger"
              onClick={onSubmitReplacement}
            >
              Enviar Solicitud
            </VortexButton>
          </div>
        </VortexModal>
      )}

      {showAuthReplacementModal && selectedReplacement && (
        <VortexModal
          isOpen={true}
          onClose={onCloseAuthReplacementModal}
          title={`Dictaminar Reposición ${selectedReplacement.replacementFolio}`}
          maxWidthClass="max-w-md"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mb-4">
            
            {t('Unidad')} {selectedReplacement.unitEconomicNumber} | Costo Estimado: ${selectedReplacement.estimatedReplacementCost.toFixed(2)} MXN
          </p>

          <div className="p-3 bg-[var(--vtx-semanticCryoBg)] border border-[var(--vtx-semanticCryoBorder)] rounded-lg text-xs text-[var(--vtx-semanticCryoText)] flex items-center space-x-2 mb-3">
            <ShieldCheck className="w-5 h-5 shrink-0 text-[var(--vtx-semanticCryoText)]" />
            <span>
              <strong>Seguridad y Trazabilidad:</strong> Se generará token criptográfico Autorización inmutable de auditoría para autorizar la reposición si el costo o motivo lo amerita.
            </span>
          </div>

          <div className="space-y-3 text-sm">
            <VortexCheckbox
              label="Aprobar adquisición e instalación de hardware"
              checked={authReplacementForm.isApproved}
              onChange={(checked) => setAuthReplacementForm({ ...authReplacementForm, isApproved: checked })}
            />

            <VortexTextarea
              label="Notas de Dictamen"
              value={authReplacementForm.rejectionOrApprovalNotes}
              onChange={(val) => setAuthReplacementForm({ ...authReplacementForm, rejectionOrApprovalNotes: val })}
              rows={3}
            />
          </div>

          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)] mt-4">
            <VortexButton
              variant="secondary"
              onClick={onCloseAuthReplacementModal}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              variant="primary"
              onClick={onSubmitAuthReplacement}
            >
              Firmar y Autorizar
            </VortexButton>
          </div>
        </VortexModal>
      )}

      {showInstallModal && selectedReplacement && (
        <VortexModal
          isOpen={true}
          onClose={onCloseInstallModal}
          title={`Confirmar Instalación de Hardware en ${selectedReplacement.unitEconomicNumber}`}
          maxWidthClass="max-w-md"
        >
          <div className="space-y-3 text-sm">
            <VortexInput
              label="Nuevo No. de Serie"
              value={installForm.newSerialNumber}
              onChange={(val) => setInstallForm({ ...installForm, newSerialNumber: val })}
            />

            <VortexInput
              label="Nuevo IMEI"
              value={installForm.newImei}
              onChange={(val) => setInstallForm({ ...installForm, newImei: val })}
            />

            <VortexTextarea
              label="Notas de Calibración e Instalación"
              value={installForm.installationNotes}
              onChange={(val) => setInstallForm({ ...installForm, installationNotes: val })}
              rows={3}
            />
          </div>

          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)] mt-4">
            <VortexButton
              variant="secondary"
              onClick={onCloseInstallModal}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              variant="success"
              onClick={onSubmitInstall}
            >
              Confirmar y Activar
            </VortexButton>
          </div>
        </VortexModal>
      )}
    </>
  );
}
