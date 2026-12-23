import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import type { CreateTireDismountRecordDto } from '../../types/modular-engine';

interface AdvancedTireRfidDismountModalProps {
  showDismountModal: boolean;
  dismountForm: CreateTireDismountRecordDto;
  setDismountForm: React.Dispatch<React.SetStateAction<CreateTireDismountRecordDto>>;
  onRegisterDismount: (e: React.FormEvent) => void;
  onCloseDismountModal: () => void;
}

export const AdvancedTireRfidDismountModal: React.FC<AdvancedTireRfidDismountModalProps> = ({
  showDismountModal,
  dismountForm,
  setDismountForm,
  onRegisterDismount,
  onCloseDismountModal,
}) => {
  const { t } = useVortexI18n();
  if (!showDismountModal) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onCloseDismountModal}
      title={t('Desmontaje y Dictamen de Destino')}
      maxWidthClass="max-w-xl"
    >
      <form onSubmit={onRegisterDismount} className="space-y-4 text-sm">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Código de Neumático"
            required
            value={dismountForm.tireCode}
            onChange={(val) => setDismountForm((prev) => ({ ...prev, tireCode: val }))}
          />
          <VortexInput
            label={t('Económico de Unidad')}
            required
            value={dismountForm.unitEconomicNumber}
            onChange={(val) => setDismountForm((prev) => ({ ...prev, unitEconomicNumber: val }))}
          />
        </div>

        <div className="grid grid-cols-3 gap-3">
          <VortexInput
            label="Posición"
            required
            value={dismountForm.positionCode}
            onChange={(val) => setDismountForm((prev) => ({ ...prev, positionCode: val }))}
          />
          <VortexInput
            label="Eje"
            type="number"
            min="1"
            max="6"
            value={String(dismountForm.axleNumber)}
            onChange={(val) => setDismountForm((prev) => ({ ...prev, axleNumber: Number(val) || 1 }))}
          />
          <VortexInput
            label="Odómetro Desmonte (km)"
            type="number"
            required
            value={String(dismountForm.dismountOdometerKm)}
            onChange={(val) => setDismountForm((prev) => ({ ...prev, dismountOdometerKm: Number(val) || 0 }))}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Milimetraje Remanente (mm)"
            type="number"
            step="0.1"
            required
            value={String(dismountForm.dismountTreadDepthMm)}
            onChange={(val) => setDismountForm((prev) => ({ ...prev, dismountTreadDepthMm: Number(val) || 0 }))}
          />
          <VortexSelect
            label="Motivo de Desmonte"
            value={dismountForm.dismountReason}
            onChange={(val) => setDismountForm((prev) => ({ ...prev, dismountReason: val }))}
            options={[
              { value: 'DESGASTE_LIMITE', label: 'Desgaste Límite de Retiro' },
              { value: 'ROTACION_PROGRAMADA', label: 'Rotación Programada de Eje' },
              { value: 'DANIO_ESTRUCTURAL', label: 'Daño Estructural / Corte' },
              { value: 'PONCHADURA_IRREPARABLE', label: 'Ponchadura Irreparable' },
              { value: 'FIN_VIDA_UTIL', label: 'Fin de Vida Útil / Scrap' },
            ]}
          />
        </div>

        <div className="p-3 bg-[color:var(--vtx-bgSubtle)] rounded-lg border border-[color:var(--vtx-borderDefault)] space-y-3">
          <VortexSelect
            label="Dictamen de Destino"
            value={dismountForm.dispositionDestination}
            onChange={(val) => setDismountForm((prev) => ({ ...prev, dispositionDestination: val }))}
            options={[
              { value: 'ENVIO_A_RENOVADO', label: 'Envío a Planta de Renovado / Recauchutado' },
              { value: 'ALMACEN_USADOS_ROTACION', label: 'Almacén de Llantas Usadas de Rotación' },
              { value: 'SCRAP_DESECHO_DEFINITIVO', label: 'Scrap / Destrucción y Baja Ecológica' },
            ]}
          />

          {dismountForm.dispositionDestination === 'SCRAP_DESECHO_DEFINITIVO' && (
            <div className="grid grid-cols-2 gap-3 pt-2 border-t border-[color:var(--vtx-borderDefault)]">
              <VortexInput
                label="Supervisor que Autoriza Scrap"
                value={dismountForm.scrapAuthorizationSupervisor || ''}
                onChange={(val) => setDismountForm((prev) => ({ ...prev, scrapAuthorizationSupervisor: val }))}
                placeholder="ej. Ing. Carlos Villalobos"
              />
              <VortexInput
                label="Folio Acta Ecológica"
                value={dismountForm.scrapDisposalCertificateFolio || ''}
                onChange={(val) => setDismountForm((prev) => ({ ...prev, scrapDisposalCertificateFolio: val }))}
                placeholder="ej. ACTA-ECOL-2026-881"
              />
            </div>
          )}
        </div>

        <VortexInput
          label="Técnico Mecánico"
          required
          value={dismountForm.dismountedByTechnician}
          onChange={(val) => setDismountForm((prev) => ({ ...prev, dismountedByTechnician: val }))}
        />

        <div className="flex justify-end gap-2 pt-3 border-t border-[color:var(--vtx-borderDefault)]">
          <VortexButton
            type="button"
            variant="secondary"
            onClick={onCloseDismountModal}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            type="submit"
            variant="primary"
          >
            Confirmar Desmontaje
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
