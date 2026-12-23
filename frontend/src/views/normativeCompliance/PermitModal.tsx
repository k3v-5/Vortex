import React from 'react';
import type { RegisterSctPermitRequest } from './types';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';

interface PermitModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: RegisterSctPermitRequest;
  setForm: React.Dispatch<React.SetStateAction<RegisterSctPermitRequest>>;
  onSubmit: (e: React.FormEvent) => void;
}

export const PermitModal: React.FC<PermitModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Registrar Permiso o Autorización SICT</>}
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="space-y-3">
          <VortexInput
            label="Folio Permiso"
            required
            value={form.permitFolio}
            onChange={(val) => setForm({ ...form, permitFolio: val })}
          />
          <VortexSelect
            label="Tipo de Permiso"
            value={form.permitType}
            onChange={(val) => setForm({ ...form, permitType: val })}
            options={[
              { value: 'AUTOTRANSPORTE_FEDERAL_CARGA', label: 'Autotransporte Federal de Carga General' },
              { value: 'CONECTIVIDAD_DOBLE_REMOLQUE', label: 'Conectividad de Doble Remolque (Full)' },
              { value: 'CRUCE_INTERNACIONAL_FAST', label: 'Cruce Binacional FAST' },
              { value: 'DICTAMEN_VERIFICACION_UVA', label: 'Dictamen Físico-Mecánico UVA' },
              { value: 'MATERIALES_RESIDUOS_PELIGROSOS', label: 'Materiales y Residuos Peligrosos' },
            ]}
          />
          <VortexInput
            label="Unidad / No. Económico"
            value={form.economicNumber || ''}
            onChange={(val) => setForm({ ...form, economicNumber: val })}
          />
          <VortexInput
            label="Autoridad Emisora"
            required
            value={form.issuedByAuthority}
            onChange={(val) => setForm({ ...form, issuedByAuthority: val })}
          />
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label={t('Fecha Emisión')}
              type="date"
              required
              value={form.issuedDateUtc}
              onChange={(val) => setForm({ ...form, issuedDateUtc: val })}
            />
            <VortexInput
              label="Fecha Vencimiento"
              type="date"
              required
              value={form.expirationDateUtc}
              onChange={(val) => setForm({ ...form, expirationDateUtc: val })}
            />
          </div>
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
            Registrar
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
