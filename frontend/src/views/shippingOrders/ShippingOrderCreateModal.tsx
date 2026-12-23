import React from 'react';
import { VortexModal, VortexInput, VortexButton, useVortexI18n } from '../../components/vortex';
import { CreateShippingOrderRequest } from '../../types/modular-engine';

export interface ShippingOrderCreateModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  form: CreateShippingOrderRequest;
  setForm: (form: CreateShippingOrderRequest) => void;
  loading: boolean;
}

export const ShippingOrderCreateModal: React.FC<ShippingOrderCreateModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  form,
  setForm,
  loading,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title="Nuevo Pedido de Carga"
      maxWidthClass="max-w-2xl"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-xs">
        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label={t('Razón Social del Cliente')}
            required
            value={form.customerName}
            onChange={(val) => setForm({ ...form, customerName: val })}
          />
          <VortexInput
            label="Folio Convenio / Contrato"
            value={form.agreementFolio || ''}
            onChange={(val) => setForm({ ...form, agreementFolio: val })}
          />
        </div>

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Origen de Carga"
            required
            value={form.originLocationName}
            onChange={(val) => setForm({ ...form, originLocationName: val })}
          />
          <VortexInput
            label="Destino de Entrega"
            required
            value={form.destinationLocationName}
            onChange={(val) => setForm({ ...form, destinationLocationName: val })}
          />
        </div>

        <div className="grid grid-cols-3 gap-4">
          <VortexInput
            label="Cita Programada de Carga"
            type="datetime-local"
            required
            value={form.scheduledLoadingDate}
            onChange={(val) => setForm({ ...form, scheduledLoadingDate: val })}
          />
          <VortexInput
            label="Cita Entrega Estimada"
            type="datetime-local"
            required
            value={form.scheduledDeliveryDate}
            onChange={(val) => setForm({ ...form, scheduledDeliveryDate: val })}
          />
          <VortexInput
            label="Peso Total (Kg)"
            type="number"
            required
            value={form.totalWeightKg}
            onChange={(val) => setForm({ ...form, totalWeightKg: parseFloat(val) || 0 })}
          />
        </div>

        <div className="grid grid-cols-3 gap-4">
          <VortexInput
            label="Tarifa Flete (MXN)"
            type="number"
            required
            value={form.freightRateAmount}
            onChange={(val) => setForm({ ...form, freightRateAmount: parseFloat(val) || 0 })}
          />
          <VortexInput
            label="Referencia Booking"
            value={form.bookingReference || ''}
            onChange={(val) => setForm({ ...form, bookingReference: val })}
          />
          <VortexInput
            label="Número de Contenedor"
            value={form.containerNumber || ''}
            onChange={(val) => setForm({ ...form, containerNumber: val })}
          />
        </div>

        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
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
            loading={loading} disabled={loading}
          >
            {loading ? 'Generando...' : 'Crear Pedido de Carga'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
