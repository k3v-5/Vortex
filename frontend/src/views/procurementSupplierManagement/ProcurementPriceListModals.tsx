import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';
import type {
  ProcurementSupplierPriceListDto,
  CreateOrUpdateSupplierPriceListRequest,
  CreateOrUpdatePriceListItemRequest,
} from '../../types/modular-engine';

interface PriceListModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateOrUpdateSupplierPriceListRequest;
  setForm: (form: CreateOrUpdateSupplierPriceListRequest) => void;
  onSubmit: (e: React.FormEvent) => void;
  actionLoading: boolean;
}

export const PriceListModal: React.FC<PriceListModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
  actionLoading,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal isOpen={isOpen} onClose={onClose} title={t('Crear Lista de Precios de Compra')}>
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Código de Lista"
            type="text"
            required
            value={form.listCode}
            onChange={(val) => setForm({ ...form, listCode: val })}
          />
          <VortexSelect
            label={t('Moneda')}
            value={form.currency}
            onChange={(val) => setForm({ ...form, currency: val })}
            options={[
              { value: 'MXN', label: 'Pesos Mexicanos (MXN)' },
              { value: 'USD', label: 'Dólares Americanos (USD)' },
            ]}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label={t('Razón Social Proveedor')}
            type="text"
            required
            value={form.supplierName}
            onChange={(val) => setForm({ ...form, supplierName: val })}
          />
          <VortexInput
            label={t('RFC Proveedor')}
            type="text"
            required
            value={form.supplierRfc}
            onChange={(val) => setForm({ ...form, supplierRfc: val.toUpperCase() })}
          />
        </div>

        <div className="grid grid-cols-3 gap-3">
          <VortexInput
            label="Inicio Vigencia"
            type="date"
            required
            value={form.startDate}
            onChange={(val) => setForm({ ...form, startDate: val })}
          />
          <VortexInput
            label="Fin Vigencia"
            type="date"
            required
            value={form.endDate}
            onChange={(val) => setForm({ ...form, endDate: val })}
          />
          <VortexInput
            label="Descuento Base (%)"
            type="number"
            step="0.5"
            min="0"
            max="50"
            value={String(form.defaultDiscountPercent)}
            onChange={(val) => setForm({ ...form, defaultDiscountPercent: Number(val) })}
          />
        </div>

        <VortexTextarea
          label="Notas / Condiciones Comerciales"
          rows={2}
          value={form.notes || ''}
          onChange={(val) => setForm({ ...form, notes: val })}
        />

        <div className="flex justify-end gap-2 pt-2">
          <VortexButton variant="secondary" size="sm" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" size="sm" type="submit" loading={actionLoading} disabled={actionLoading}>
            {actionLoading ? 'Guardando...' : 'Guardar Lista'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface PriceListItemModalProps {
  isOpen: boolean;
  onClose: () => void;
  selectedPriceList: ProcurementSupplierPriceListDto | null;
  form: CreateOrUpdatePriceListItemRequest;
  setForm: (form: CreateOrUpdatePriceListItemRequest) => void;
  onSubmit: (e: React.FormEvent) => void;
  actionLoading: boolean;
}

export const PriceListItemModal: React.FC<PriceListItemModalProps> = ({
  isOpen,
  onClose,
  selectedPriceList,
  form,
  setForm,
  onSubmit,
  actionLoading,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={selectedPriceList ? `Agregar Artículo a ${selectedPriceList.listCode}` : 'Nuevo Artículo de Lista'}
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Código Insumo"
            type="text"
            required
            value={form.supplyItemCode}
            onChange={(val) => setForm({ ...form, supplyItemCode: val })}
          />
          <VortexInput
            label="No. Parte Fabricante"
            type="text"
            value={form.manufacturerPartNumber || ''}
            onChange={(val) => setForm({ ...form, manufacturerPartNumber: val })}
          />
        </div>

        <VortexInput
          label="Descripción del Insumo / Pieza"
          type="text"
          required
          value={form.supplyItemName}
          onChange={(val) => setForm({ ...form, supplyItemName: val })}
        />

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Precio Base de Lista ($)"
            type="number"
            step="0.01"
            min="0.01"
            required
            value={String(form.baseListPrice)}
            onChange={(val) => setForm({ ...form, baseListPrice: Number(val) })}
          />
          <VortexInput
            label="Descuento Pactado (%)"
            type="number"
            step="0.5"
            min="0"
            max="50"
            value={String(form.discountPercent)}
            onChange={(val) => setForm({ ...form, discountPercent: Number(val) })}
          />
        </div>

        <div className="flex justify-end gap-2 pt-2">
          <VortexButton variant="secondary" size="sm" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" size="sm" type="submit" loading={actionLoading} disabled={actionLoading}>
            {actionLoading ? 'Guardando...' : 'Agregar Artículo'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
