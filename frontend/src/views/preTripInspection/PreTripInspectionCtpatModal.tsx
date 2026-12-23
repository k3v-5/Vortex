import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import { RegisterSecurity17PointInspectionDto } from '../../types/modular-engine';

interface PreTripInspectionCtpatModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  ctpatForm: RegisterSecurity17PointInspectionDto;
  setCtpatForm: React.Dispatch<React.SetStateAction<RegisterSecurity17PointInspectionDto>>;
}

export const PreTripInspectionCtpatModal: React.FC<PreTripInspectionCtpatModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  ctpatForm,
  setCtpatForm,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={t('Inspección de Seguridad Seguridad 17 Puntos (Remolque / Contenedor)')}
      maxWidthClass="max-w-2xl"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <VortexInput
            label="No. Económico Remolque / Caja *"
            required
            value={ctpatForm.trailerEconomicNumber}
            onChange={val => setCtpatForm({ ...ctpatForm, trailerEconomicNumber: val })}
          />

          <VortexInput
            label="Inspector Certificado Seguridad *"
            required
            value={ctpatForm.inspectorName}
            onChange={val => setCtpatForm({ ...ctpatForm, inspectorName: val })}
          />

          <VortexInput
            label="No. Sello Perno ISO 17712 *"
            required
            value={ctpatForm.securitySealNumber}
            onChange={val => setCtpatForm({ ...ctpatForm, securitySealNumber: val })}
          />

          <div className="flex items-center pt-5">
            <VortexCheckbox
              label="Sello de Alta Seguridad Intacto y Verificado"
              checked={ctpatForm.securitySealIntact}
              onChange={checked => setCtpatForm({ ...ctpatForm, securitySealIntact: checked })}
            />
          </div>
        </div>

        <div className="p-3 bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] rounded-lg">
          <VortexCheckbox
            label="¡Alerta! Se detectó anomalía de estructura o compartimento oculto en el remolque"
            checked={ctpatForm.hiddenCompartmentsDetected}
            onChange={checked => setCtpatForm({ ...ctpatForm, hiddenCompartmentsDetected: checked })}
          />
        </div>

        <div className="flex justify-end gap-3 pt-3 border-t">
          <VortexButton
            type="button"
            variant="secondary"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            type="submit"
            variant="primary"
          >
            Dictaminar Inspección Seguridad
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
