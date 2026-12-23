import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexButton,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import {
  CreateOrUpdateTeamCrewPayload,
  CreateOrUpdateDollyLinkPayload,
} from './types';

interface IntermodalSecondaryModalsProps {
  showTeamCrewModal: boolean;
  setShowTeamCrewModal: (show: boolean) => void;
  teamCrewForm: CreateOrUpdateTeamCrewPayload;
  setTeamCrewForm: React.Dispatch<React.SetStateAction<CreateOrUpdateTeamCrewPayload>>;
  handleTeamCrewSubmit: (e: React.FormEvent) => Promise<void>;

  showDollyModal: boolean;
  setShowDollyModal: (show: boolean) => void;
  dollyLinkForm: CreateOrUpdateDollyLinkPayload;
  setDollyLinkForm: React.Dispatch<React.SetStateAction<CreateOrUpdateDollyLinkPayload>>;
  handleDollyLinkSubmit: (e: React.FormEvent) => Promise<void>;
}

export const IntermodalSecondaryModals: React.FC<IntermodalSecondaryModalsProps> = ({
  showTeamCrewModal,
  setShowTeamCrewModal,
  teamCrewForm,
  setTeamCrewForm,
  handleTeamCrewSubmit,
  showDollyModal,
  setShowDollyModal,
  dollyLinkForm,
  setDollyLinkForm,
  handleDollyLinkSubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showTeamCrewModal}
        onClose={() => setShowTeamCrewModal(false)}
        title={t('Configurar Cuadrilla Team Drivers (Doble Operador)')}
      >
        <form onSubmit={handleTeamCrewSubmit} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Código del Equipo"
              required
              placeholder="TEAM-001"
              value={teamCrewForm.teamCode}
              onChange={(val) => setTeamCrewForm({ ...teamCrewForm, teamCode: val })}
            />
            <VortexInput
              label="Tracto Asignado"
              required
              placeholder="TR-5001"
              value={teamCrewForm.assignedTractorEconomicNumber}
              onChange={(val) =>
                setTeamCrewForm({ ...teamCrewForm, assignedTractorEconomicNumber: val })
              }
            />
          </div>

          <VortexInput
            label="Nombre de la Cuadrilla"
            required
            placeholder="Ruta Laredo Express Nocturna"
            value={teamCrewForm.teamName}
            onChange={(val) => setTeamCrewForm({ ...teamCrewForm, teamName: val })}
          />

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Nombre Operador Titular"
              required
              placeholder="Nombre completo"
              value={teamCrewForm.primaryDriverName}
              onChange={(val) => setTeamCrewForm({ ...teamCrewForm, primaryDriverName: val })}
            />
            <VortexInput
              label="Nombre Segundo Operador"
              required
              placeholder="Nombre completo"
              value={teamCrewForm.secondaryDriverName}
              onChange={(val) => setTeamCrewForm({ ...teamCrewForm, secondaryDriverName: val })}
            />
          </div>

          <div className="flex items-center gap-4 pt-2">
            <VortexCheckbox
              checked={teamCrewForm.isCertifiedFastC_TPAT}
              onChange={(checked) =>
                setTeamCrewForm({ ...teamCrewForm, isCertifiedFastC_TPAT: checked })
              }
              label="Certificación FAST / Seguridad"
            />
            <VortexCheckbox
              checked={teamCrewForm.isCertifiedHazmat}
              onChange={(checked) =>
                setTeamCrewForm({ ...teamCrewForm, isCertifiedHazmat: checked })
              }
              label="Certificación Hazmat"
            />
          </div>

          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={() => setShowTeamCrewModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Cuadrilla
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showDollyModal}
        onClose={() => setShowDollyModal(false)}
        title="Registrar Configuración Doble Semirremolque (Full/Dolly)"
      >
        <form onSubmit={handleDollyLinkSubmit} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Código de Configuración"
              required
              placeholder="FULL-001"
              value={dollyLinkForm.configurationCode}
              onChange={(val) => setDollyLinkForm({ ...dollyLinkForm, configurationCode: val })}
            />
            <VortexInput
              label="Económico del Dolly"
              required
              placeholder="DLY-101"
              value={dollyLinkForm.dollyEconomicNumber}
              onChange={(val) => setDollyLinkForm({ ...dollyLinkForm, dollyEconomicNumber: val })}
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Remolque Delantero (Lead)"
              required
              placeholder="REM-2001"
              value={dollyLinkForm.leadTrailerEconomicNumber}
              onChange={(val) =>
                setDollyLinkForm({ ...dollyLinkForm, leadTrailerEconomicNumber: val })
              }
            />
            <VortexInput
              label="Remolque Trasero (Rear)"
              required
              placeholder="REM-2002"
              value={dollyLinkForm.rearTrailerEconomicNumber}
              onChange={(val) =>
                setDollyLinkForm({ ...dollyLinkForm, rearTrailerEconomicNumber: val })
              }
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              type="number"
              step="0.1"
              label="Peso Total (Ton, máx 75.5)"
              required
              value={String(dollyLinkForm.totalCombinationWeightTons)}
              onChange={(val) =>
                setDollyLinkForm({
                  ...dollyLinkForm,
                  totalCombinationWeightTons: parseFloat(val) || 0,
                })
              }
            />
            <VortexInput
              type="number"
              step="0.1"
              label="Longitud Total (m, máx 31.0)"
              required
              value={String(dollyLinkForm.totalCombinationLengthMeters)}
              onChange={(val) =>
                setDollyLinkForm({
                  ...dollyLinkForm,
                  totalCombinationLengthMeters: parseFloat(val) || 0,
                })
              }
            />
          </div>

          <VortexInput
            label="Folio de Permiso SCT"
            required
            value={dollyLinkForm.sctFullPermitFolio}
            onChange={(val) => setDollyLinkForm({ ...dollyLinkForm, sctFullPermitFolio: val })}
          />

          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={() => setShowDollyModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Configuración
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
