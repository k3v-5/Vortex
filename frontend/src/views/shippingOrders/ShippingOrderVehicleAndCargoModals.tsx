import React from 'react';
import { VortexModal, VortexInput, VortexCheckbox, VortexButton, useVortexI18n } from '../../components/vortex';
import { AssignVehicleRequest, CreateCargoItemRequest, ShippingOrderDto } from '../../types/modular-engine';

export interface ShippingOrderAssignModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  selectedOrder: ShippingOrderDto | null;
  form: AssignVehicleRequest;
  setForm: (form: AssignVehicleRequest) => void;
  loading: boolean;
}

export const ShippingOrderAssignModal: React.FC<ShippingOrderAssignModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  selectedOrder,
  form,
  setForm,
  loading,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen || !selectedOrder) return null;

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={`Asignación Vehicular: ${selectedOrder.folio}`}
      maxWidthClass="max-w-xl"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-xs">
        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Económico Tractor"
            required
            value={form.tractorEconomicNumber}
            onChange={(val) => setForm({ ...form, tractorEconomicNumber: val })}
          />
          <VortexInput
            label="Económico Remolque"
            required
            value={form.trailerEconomicNumber}
            onChange={(val) => setForm({ ...form, trailerEconomicNumber: val })}
          />
        </div>

        <VortexInput
          label={t('Operador Asignado')}
          required
          value={form.driverFullName}
          onChange={(val) => setForm({ ...form, driverFullName: val })}
        />

        <div className="grid grid-cols-3 gap-3 p-3 rounded-xl bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)]">
          <VortexCheckbox
            label="📡 GPS Activo"
            checked={form.tractorHasActiveGps}
            onChange={(checked) => setForm({ ...form, tractorHasActiveGps: checked })}
          />
          <VortexCheckbox
            label="🛡️ Unidad Seguridad"
            checked={form.tractorIsCtpatCertified}
            onChange={(checked) => setForm({ ...form, tractorIsCtpatCertified: checked })}
          />
          <VortexCheckbox
            label="🛡️ Chofer Seguridad"
            checked={form.driverIsCtpatCertified}
            onChange={(checked) => setForm({ ...form, driverIsCtpatCertified: checked })}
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
            {loading ? 'Validando...' : 'Confirmar Asignación'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

export interface ShippingOrderCargoItemModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  form: CreateCargoItemRequest;
  setForm: (form: CreateCargoItemRequest) => void;
  loading: boolean;
}

export const ShippingOrderCargoItemModal: React.FC<ShippingOrderCargoItemModalProps> = ({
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
      title={t('Agregar Mercancía / Partida SAT Carta Porte')}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-xs">
        <VortexInput
          label="Descripción del Producto"
          required
          value={form.productName}
          onChange={(val) => setForm({ ...form, productName: val })}
        />

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Clave SAT Prod/Serv (8 dígitos)"
            required
            maxLength={8}
            value={form.satProductServiceCode}
            onChange={(val) => setForm({ ...form, satProductServiceCode: val })}
          />
          <VortexInput
            label="Clave Embalaje SAT"
            required
            value={form.satPackagingCode}
            onChange={(val) => setForm({ ...form, satPackagingCode: val })}
          />
        </div>

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label={t('Cantidad')}
            type="number"
            required
            value={form.quantity}
            onChange={(val) => setForm({ ...form, quantity: parseFloat(val) || 0 })}
          />
          <VortexInput
            label="Peso en Kg"
            type="number"
            required
            value={form.weightKg}
            onChange={(val) => setForm({ ...form, weightKg: parseFloat(val) || 0 })}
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
            
            {t('Guardar Partida')}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
