import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import type { CreateFreightOrderDto, FreightCargoType } from '../../types/modular-engine';

interface FreightOrderCreateModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateFreightOrderDto;
  setForm: React.Dispatch<React.SetStateAction<CreateFreightOrderDto>>;
  onSubmit: (e?: React.SyntheticEvent) => Promise<void>;
  loading: boolean;
}

export const FreightOrderCreateModal: React.FC<FreightOrderCreateModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
  loading,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={<>Registrar Solicitud de Pedido de Carga (Booking)</>}
      maxWidthClass="max-w-2xl"
    >
      <div className="space-y-4 text-xs">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Referencia de Booking:"
            required
            value={form.bookingReference || ''}
            onChange={(val) => setForm({ ...form, bookingReference: val })}
          />
          <VortexInput
            label="Orden de Compra Cliente:"
            value={form.customerPurchaseOrder || ''}
            onChange={(val) => setForm({ ...form, customerPurchaseOrder: val })}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Cliente / Razón Social:"
            required
            value={form.customerName}
            onChange={(val) => setForm({ ...form, customerName: val })}
          />
          <VortexSelect
            label="Tipo de Carga:"
            value={form.cargoType}
            onChange={(val) => setForm({ ...form, cargoType: val as FreightCargoType })}
            options={[
              { value: 'GeneralSeca', label: 'Carga General Seca' },
              { value: 'RefrigeradaPerecedera', label: 'Refrigerada / Perecedera' },
              { value: 'PeligrosaHazMat', label: 'Peligrosa HazMat' },
              { value: 'ContenedorMaritimo', label: 'Contenedor Marítimo' },
              { value: 'GranelAgricolaOIndustrial', label: 'Granel Agrícola o Industrial' },
              { value: 'AutomotrizPartes', label: 'Automotriz y Partes' },
            ]}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Origen (Planta / CEDIS):"
            required
            value={form.originLocationName}
            onChange={(val) => setForm({ ...form, originLocationName: val })}
          />
          <VortexInput
            label={t('Destino:')}
            required
            value={form.destinationLocationName}
            onChange={(val) => setForm({ ...form, destinationLocationName: val })}
          />
        </div>

        <div className="grid grid-cols-3 gap-3">
          <VortexInput
            label="Peso Total (kg):"
            type="number"
            required
            min={1}
            value={form.totalWeightKg}
            onChange={(val) => setForm({ ...form, totalWeightKg: Number(val) })}
          />
          <VortexInput
            label="Piezas / Bultos:"
            type="number"
            required
            min={1}
            value={form.totalPieces}
            onChange={(val) => setForm({ ...form, totalPieces: Number(val) })}
          />
          <VortexInput
            label="Km Estimados:"
            type="number"
            required
            min={1}
            value={form.estimatedKm}
            onChange={(val) => setForm({ ...form, estimatedKm: Number(val) })}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Tarifa Flete (Subtotal MXN):"
            type="number"
            required
            min={1}
            value={form.freightRateAmount}
            onChange={(val) => setForm({ ...form, freightRateAmount: Number(val) })}
          />
          <VortexInput
            label="Convenio Comercial:"
            value={form.commercialAgreementName || ''}
            onChange={(val) => setForm({ ...form, commercialAgreementName: val })}
          />
        </div>

        <VortexTextarea
          label="Notas Operativas:"
          rows={2}
          value={form.notes || ''}
          onChange={(val) => setForm({ ...form, notes: val })}
        />

        <div className="flex justify-end gap-2 pt-3 border-t">
          <VortexButton
            variant="secondary"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            onClick={onSubmit}
            loading={loading} disabled={loading}
          >
            Guardar Pedido
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
};
