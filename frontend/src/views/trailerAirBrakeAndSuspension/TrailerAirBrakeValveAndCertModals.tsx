import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import {
  CreatePneumaticValveConfigRequest,
  CreateNom068CertificationRequest,
} from '../../types/modular-engine';
import { Gauge, ShieldCheck } from 'lucide-react';

interface TrailerAirBrakeValveAndCertModalsProps {
  showValveModal: boolean;
  setShowValveModal: (show: boolean) => void;
  valveForm: CreatePneumaticValveConfigRequest;
  setValveForm: React.Dispatch<React.SetStateAction<CreatePneumaticValveConfigRequest>>;
  handleCreateValve: (e: React.FormEvent) => Promise<void>;
  showCertModal: boolean;
  setShowCertModal: (show: boolean) => void;
  certForm: CreateNom068CertificationRequest;
  setCertForm: React.Dispatch<React.SetStateAction<CreateNom068CertificationRequest>>;
  handleCreateCert: (e: React.FormEvent) => Promise<void>;
  loading: boolean;
}

export function TrailerAirBrakeValveAndCertModals({
  showValveModal,
  setShowValveModal,
  valveForm,
  setValveForm,
  handleCreateValve,
  showCertModal,
  setShowCertModal,
  certForm,
  setCertForm,
  handleCreateCert,
  loading,
}: TrailerAirBrakeValveAndCertModalsProps) {
  const { t } = useVortexI18n();
  return (
    <>
      {showValveModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowValveModal(false)}
          title={
            <>
              <Gauge className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
              Configurar Válvula Neumática / Modulador ABS
            </>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateValve} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Código Válvula *"
                type="text"
                required
                placeholder="ej. VALV-REL-01"
                value={valveForm.valveCode}
                onChange={(val) => setValveForm({ ...valveForm, valveCode: val })}
              />
              <VortexSelect
                label="Tipo de Válvula *"
                value={valveForm.valveType}
                onChange={(val) => setValveForm({ ...valveForm, valveType: val })}
                options={[
                  { label: 'Válvula Relay RG-2', value: 'ValvulaRelayRG2' },
                  { label: 'Válvula de Escape Rápido QR-1', value: 'ValvulaEscapeRapido' },
                  { label: 'Modulador ABS 2S/1M', value: 'ModuladorABSTrailer' },
                  { label: 'Válvula de Nivelación de Altura', value: 'ValvulaNivelacion' },
                ]}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Fabricante"
                type="text"
                value={valveForm.manufacturer}
                onChange={(val) => setValveForm({ ...valveForm, manufacturer: val })}
              />
              <VortexInput
                label="No. de Parte"
                type="text"
                placeholder="ej. BX-102626"
                value={valveForm.partNumber}
                onChange={(val) => setValveForm({ ...valveForm, partNumber: val })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-2">
              <VortexButton
                variant="ghost"
                onClick={() => setShowValveModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
              >
                Registrar Válvula
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCertModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCertModal(false)}
          title={
            <>
              <ShieldCheck className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
              Certificación Físico-Mecánica-SCT
            </>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateCert} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="No. Remolque *"
                type="text"
                required
                value={certForm.trailerNumber}
                onChange={(val) => setCertForm({ ...certForm, trailerNumber: val })}
              />
              <VortexInput
                label="VIN Remolque *"
                type="text"
                required
                value={certForm.trailerVin}
                onChange={(val) => setCertForm({ ...certForm, trailerVin: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Placas Federales *"
                type="text"
                required
                value={certForm.plates}
                onChange={(val) => setCertForm({ ...certForm, plates: val })}
              />
              <VortexInput
                label="No. Calcomanía SCT *"
                type="text"
                required
                placeholder="ej. NOM068-2026-00441"
                value={certForm.stickerNumber}
                onChange={(val) => setCertForm({ ...certForm, stickerNumber: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Unidad Verificación SCT"
                type="text"
                value={certForm.authorizedInspectionUnit}
                onChange={(val) => setCertForm({ ...certForm, authorizedInspectionUnit: val })}
              />
              <VortexInput
                label="Licencia Técnico"
                type="text"
                value={certForm.technicianLicense}
                onChange={(val) => setCertForm({ ...certForm, technicianLicense: val })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-2">
              <VortexButton
                variant="ghost"
                onClick={() => setShowCertModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
              >
                Emitir Dictamen
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
}
